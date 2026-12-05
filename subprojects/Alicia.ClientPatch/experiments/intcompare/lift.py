"""Translate the integer comparison branches captured from Endfield TAlpha."""

import argparse
import ctypes
import hashlib
import itertools
import random
import struct
import subprocess
from pathlib import Path


FUNCTION_RVA = 0x2849870
TABLE_RVA = 0x28499F4
DISPATCH = bytes.fromhex(
    "83 fe 05 0f 87 d1 00 00 00 48 8d 15 55 67 7b fd "
    "8b 8c b2 f4 99 84 02 48 03 ca ff e1"
)
EPILOGUE = bytes.fromhex("48 8b 5c 24 50 48 8b 74 24 58 48 83 c4 40 5f c3")
SIGNED_OPERATORS = {0x94: "==", 0x95: "!=", 0x9F: ">", 0x9D: ">=", 0x9C: "<", 0x9E: "<="}


def read_branches(code):
    dispatch_start = 0x284989B - FUNCTION_RVA
    table_start = TABLE_RVA - FUNCTION_RVA
    if len(code) < table_start + 24 or code[dispatch_start:dispatch_start + len(DISPATCH)] != DISPATCH:
        raise ValueError("Unsupported capture: expected the bounded six-way integer dispatch")

    branches = []
    for target in struct.unpack_from("<6I", code, table_start):
        offset = target - FUNCTION_RVA
        if not dispatch_start + len(DISPATCH) <= offset <= table_start - 5 - len(EPILOGUE):
            raise ValueError(f"Branch target is outside the captured code: {target:#x}")
        instructions = code[offset:offset + 5]
        if (instructions[:3] != b"\x3b\xfb\x0f" or instructions[4] != 0xC0
                or instructions[3] not in SIGNED_OPERATORS
                or code[offset + 5:offset + 5 + len(EPILOGUE)] != EPILOGUE):
            raise ValueError(f"Unsupported comparison branch at {target:#x}")
        branches.append((target, instructions))
    return branches


def generate_c(branches):
    cases = [
        f"    case {mode}: return left {SIGNED_OPERATORS[code[3]]} right; /* {address:#x} */"
        for mode, (address, code) in enumerate(branches)
    ]
    return "\n".join([
        "#include <stdint.h>", "",
        "__declspec(dllexport) int32_t intcompare(int32_t mode, int32_t left, int32_t right)",
        "{", "    switch (mode) {", *cases,
        "    default: return -1;", "    }", "}", "",
    ])


def generate_oracle(branches):
    # The adapter puts Win64 arguments in the registers used by the original cmp.
    # Only the verified cmp/setcc bytes execute, with neither IL2CPP nor the game loaded.
    lines = [".intel_syntax noprefix", ".text"]
    for mode, (_, code) in enumerate(branches):
        name = f"original_{mode}"
        instructions = ", ".join(f"{byte:#04x}" for byte in code)
        lines.extend([
            f".globl {name}", f"{name}:", "    push rdi", "    push rbx",
            "    mov edi, ecx", "    mov ebx, edx", f"    .byte {instructions}",
            "    movzx eax, al", "    pop rbx", "    pop rdi", "    ret",
        ])
    lines.extend(['.section .drectve', '.ascii " ' + " ".join(
        f"-export:original_{mode}" for mode in range(len(branches))
    ) + ' "', ""])
    return "\n".join(lines)


def build(gcc, source, output, *flags):
    subprocess.run([
        gcc, "-shared", "-Wl,--no-insert-timestamp,--image-base=0x180000000",
        *flags, str(source), "-o", str(output),
    ], check=True)


def bind(library, symbol, arity):
    function = getattr(library, symbol)
    function.argtypes = [ctypes.c_int32] * arity
    function.restype = ctypes.c_int32
    return function


def compare(lifted, original, mode, left, right):
    actual = lifted(mode, left, right)
    expected = original[mode](left, right)
    if actual != expected:
        raise ValueError(f"mode {mode}, inputs ({left}, {right}): C={actual}, x64={expected}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("capture", type=Path, help="2849870.bin from native diagnostics")
    parser.add_argument("--gcc", default="gcc")
    parser.add_argument("--out", type=Path, required=True)
    args = parser.parse_args()
    if not subprocess.check_output([args.gcc, "-dumpmachine"], text=True).startswith("x86_64-w64-mingw32"):
        parser.error("The native oracle requires x86-64 Windows GCC")

    code = args.capture.read_bytes()
    branches = read_branches(code)
    out = args.out.resolve()
    out.mkdir(parents=True, exist_ok=True)
    source = out / "intcompare.c"
    oracle = out / "oracle.S"
    mutant = out / "mutant.c"
    generated = generate_c(branches)
    source.write_text(generated, encoding="ascii", newline="\n")
    oracle.write_text(generate_oracle(branches), encoding="ascii", newline="\n")
    build(args.gcc, source, out / "intcompare.dll", "-std=c11", "-O2", "-Wall", "-Wextra", "-Werror")
    build(args.gcc, oracle, out / "oracle.dll")

    lifted = bind(ctypes.CDLL(str(out / "intcompare.dll")), "intcompare", 3)
    machine_code = ctypes.CDLL(str(out / "oracle.dll"))
    original = [bind(machine_code, f"original_{mode}", 2) for mode in range(len(branches))]
    edges = [-2**31, -2**31 + 1, -65536, -1, 0, 1, 65536, 2**31 - 2, 2**31 - 1]
    pairs = list(itertools.product(edges, repeat=2))
    rng = random.Random(0x2849870)
    for _ in range(10_000):
        left = rng.randint(-2**31, 2**31 - 1)
        right = rng.randint(-2**31, 2**31 - 1)
        pairs.extend([(left, right), (left, left)])
    for mode in range(len(branches)):
        for left, right in pairs:
            compare(lifted, original, mode, left, right)
    for invalid in (-2**31, -1, 6, 2**31 - 1):
        if lifted(invalid, 0, 0) != -1:
            raise ValueError(f"Standalone wrapper accepted unsupported mode {invalid}")

    mutant.write_text(generated.replace("case 2: return left > right;", "case 2: return left >= right;", 1),
                      encoding="ascii", newline="\n")
    build(args.gcc, mutant, out / "mutant.dll", "-std=c11", "-O2")
    changed = bind(ctypes.CDLL(str(out / "mutant.dll")), "intcompare", 3)
    try:
        compare(changed, original, 2, 0, 0)
    except ValueError as error:
        print(f"Mutation detected: {error}")
    else:
        raise ValueError("Expected the test to catch a change from > to >=")

    print(f"Capture SHA-256: {hashlib.sha256(code).hexdigest()}")
    print(f"PASS: {len(branches) * len(pairs):,} native-vs-C comparisons")
    print(f"Output: {out}")


if __name__ == "__main__":
    main()
