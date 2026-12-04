# Endfield TAlpha integer comparison recompilation

`Beyond.Gameplay.Actions.IntCompare.GetResult` (RVA `0x23F9520`) reads IL2CPP parameters and passes the comparison mode and two integers to `ComparerExtensions.DoCompare` (RVA `0x2849870`). The experiment translates the six integer comparison branches after the IFix check. The standalone DLL takes three `int32_t` arguments and returns `-1` for unsupported modes. IL2CPP exception handling and the IFix branch are outside its scope.

## Run

Use Python 3 and GCC for x86-64 Windows. From the `Alicia.ClientPatch` root, pass the local method capture from the collector.

```powershell
python experiments/intcompare/lift.py ../Client/AliciaDiagnostics/1796336252944/2849870.bin --gcc C:/Users/ASUS/.cargo/w64devkit/bin/gcc.exe --out target/intcompare
```

To take a new capture, request `Beyond.Gameplay|ComparerExtensions|DoCompare` and select `2849870.bin` from the same build. The translator validates the dispatch pattern, branch targets, and instructions before generating C. It targets this build's captured signature. Captures and generated DLLs stay local.

The script builds `intcompare.dll` from generated `intcompare.c`. A separate `oracle.dll` runs the original captured `cmp/setcc` instructions through a small Win64 adapter. The verifier compares boundary values, random pairs, and equal pairs. The mutation test changes `>` to `>=` and checks that the verifier catches it with zero operands.

## Live client result

On December 4, the temporary probe returned the C result for phases `1 → 0 → 1`. The gate closed and opened, and the server received the normal `is_opened=false` and `true` reports. The probe was removed after verification. Camp gates use the original comparison and Alicia handles the synchronization fix.
