FUNCTION ShowEntity 22A1C00
22A1C00 mov [rsp+8],rbx
22A1C05 mov [rsp+10h],rsi
22A1C0A mov [rsp+18h],rdi
22A1C0F mov [rsp+20h],r12
22A1C14 push r13
22A1C16 push r14
22A1C18 push r15
22A1C1A sub rsp,0E0h
22A1C21 mov rbx,r9
22A1C24 mov rsi,r8
22A1C27 mov rdi,rdx
22A1C2A mov r14,rcx
22A1C2D cmp byte ptr [724D99Eh],0
22A1C34 jne near ptr 00000000022A1CF5h
22A1C3A lea rcx,[6F53E80h]
22A1C41 call 00000000007631B0h
22A1C46 lea rcx,[6E951C8h]
22A1C4D call 00000000007631B0h
22A1C52 lea rcx,[6E97108h]
22A1C59 call 00000000007631B0h
22A1C5E lea rcx,[6E97350h]
22A1C65 call 00000000007631B0h
22A1C6A lea rcx,[6E97598h]
22A1C71 call 00000000007631B0h
22A1C76 lea rcx,[6EA3CC8h]
22A1C7D call 00000000007631B0h
22A1C82 lea rcx,[6F07A48h]
22A1C89 call 00000000007631B0h
22A1C8E lea rcx,[6F0D6C0h]
22A1C95 call 00000000007631B0h
22A1C9A lea rcx,[6F3D6C8h]
22A1CA1 call 00000000007631B0h
22A1CA6 lea rcx,[6EDD248h]
22A1CAD call 00000000007631B0h
22A1CB2 lea rcx,[6E32370h]
22A1CB9 call 00000000007631B0h
22A1CBE lea rcx,[6E32C90h]
22A1CC5 call 00000000007631B0h
22A1CCA lea rcx,[6E87E18h]
22A1CD1 call 00000000007631B0h
22A1CD6 lea rcx,[6E88060h]
22A1CDD call 00000000007631B0h
22A1CE2 lea rcx,[6ECD6D0h]
22A1CE9 call 00000000007631B0h
22A1CEE mov byte ptr [724D99Eh],1
22A1CF5 xorps xmm0,xmm0
22A1CF8 xor eax,eax
22A1CFA movups [rsp+68h],xmm0
22A1CFF movups [rsp+78h],xmm0
22A1D04 mov [rsp+88h],rax
22A1D0C movups [rsp+90h],xmm0
22A1D14 mov [rsp+0A0h],rax
22A1D1C xor r12d,r12d
22A1D1F mov [rsp+38h],r12
22A1D24 xor edx,edx
22A1D26 mov ecx,1312h
22A1D2B call 00000000028468F0h
22A1D30 test al,al
22A1D32 jne near ptr 00000000022A217Bh
22A1D38 mov rcx,[6ECD6D0h]
22A1D3F call 00000000006FACF0h
22A1D44 mov r14,rax
22A1D47 mov [rsp+50h],rax
22A1D4C test rax,rax
22A1D4F je near ptr 00000000022A21A9h
22A1D55 xor edx,edx
22A1D57 mov rcx,rax
22A1D5A call 00000000007FE7D0h
22A1D5F mov [rsp+58h],r14
22A1D64 mov [r14+10h],rbx
22A1D68 lea rcx,[r14+10h]
22A1D6C mov rdx,rbx
22A1D6F call 0000000000762CD0h
22A1D74 xor r15b,r15b
22A1D77 mov [rsp+30h],r15b
22A1D7C mov rcx,[6F53E80h]
22A1D83 call 00000000006FACF0h
22A1D88 mov r13,rax
22A1D8B test rax,rax
22A1D8E je near ptr 00000000022A21A9h
22A1D94 xor edx,edx
22A1D96 mov rcx,rax
22A1D99 call 0000000001EE6A20h
22A1D9E mov [rsp+60h],r13
22A1DA3 xor r8d,r8d
22A1DA6 mov rdx,rsi
22A1DA9 mov rcx,r13
22A1DAC call 0000000001EE6F70h
22A1DB1 mov rcx,[r13+20h]
22A1DB5 test rcx,rcx
22A1DB8 je near ptr 00000000022A21A9h
22A1DBE mov rdx,[6E32C90h]
22A1DC5 call 0000000003631B70h
22A1DCA test rdi,rdi
22A1DCD je near ptr 00000000022A201Ah
22A1DD3 mov rcx,[6F07A48h]
22A1DDA cmp [rcx+0E0h],r12d
22A1DE1 jne short 00000000022A1DE8h
22A1DE3 call 00000000006E3490h
22A1DE8 xor ecx,ecx
22A1DEA call 000000000284D2C0h ; get_world
22A1DEF test rax,rax
22A1DF2 je near ptr 00000000022A21A9h
22A1DF8 cmp [rax+28h],r12
22A1DFC je short 00000000022A1E34h
22A1DFE mov rcx,[6F07A48h]
22A1E05 cmp [rcx+0E0h],r12d
22A1E0C jne short 00000000022A1E13h
22A1E0E call 00000000006E3490h
22A1E13 xor ecx,ecx
22A1E15 call 000000000284D2C0h ; get_world
22A1E1A test rax,rax
22A1E1D je near ptr 00000000022A21A9h
22A1E23 mov rax,[rax+28h]
22A1E27 test rax,rax
22A1E2A je near ptr 00000000022A21A9h
22A1E30 mov r12,[rax+30h]
22A1E34 mov r8,[6F3D6C8h]
22A1E3B mov rdx,rdi
22A1E3E lea rcx,[rsp+0B0h]
22A1E46 call 000000000325C450h
22A1E4B movups xmm0,[rsp+0B0h]
22A1E53 movups [rsp+68h],xmm0
22A1E58 movups xmm1,[rsp+0C0h]
22A1E60 movups [rsp+78h],xmm1
22A1E65 movsd xmm0,qword ptr [rsp+0D0h]
22A1E6E movsd qword ptr [rsp+88h],xmm0
22A1E77 mov qword ptr [rsp+40h],0
22A1E80 lea rbx,[rsp+68h]
22A1E85 mov [rsp+48h],rbx
22A1E8A nop word ptr [rax+rax]
22A1E90 mov rdx,[6E97350h]
22A1E97 lea rcx,[rsp+68h]
22A1E9C call 0000000003D19650h
22A1EA1 test al,al
22A1EA3 je near ptr 00000000022A1FD5h
22A1EA9 movups xmm0,[rsp+78h]
22A1EAE movups [rsp+90h],xmm0
22A1EB6 movsd xmm1,qword ptr [rsp+88h]
22A1EBF movsd qword ptr [rsp+0A0h],xmm1
22A1EC8 xor r8d,r8d
22A1ECB mov dl,1
22A1ECD lea rcx,[rsp+90h]
22A1ED5 call 00000000027091C0h ; GetLogicId
22A1EDA mov r14,rax
22A1EDD mov rsi,[r13+20h]
22A1EE1 mov rcx,[6E951C8h]
22A1EE8 call 00000000006FACF0h
22A1EED mov rdi,rax
22A1EF0 test rax,rax
22A1EF3 je near ptr 00000000022A21C4h
22A1EF9 xor edx,edx
22A1EFB mov rcx,rax
22A1EFE call 00000000007CCEB0h ; .ctor
22A1F03 mov [rdi+20h],r14
22A1F07 test rsi,rsi
22A1F0A je near ptr 00000000022A21BFh
22A1F10 mov r8,[6E32370h]
22A1F17 mov rdx,rdi
22A1F1A mov rcx,rsi
22A1F1D call 0000000003636790h
22A1F22 test r12,r12
22A1F25 je near ptr 00000000022A1E90h
22A1F2B mov qword ptr [rsp+20h],0
22A1F34 xor r9d,r9d
22A1F37 lea r8,[rsp+38h]
22A1F3C mov rdx,r14
22A1F3F mov rcx,r12
22A1F42 call 00000000025A20E0h
22A1F47 test al,al
22A1F49 je near ptr 00000000022A1E90h
22A1F4F mov rcx,[rsp+38h]
22A1F54 test rcx,rcx
22A1F57 je near ptr 00000000022A21BAh
22A1F5D xor edx,edx
22A1F5F mov rcx,[rcx+28h]
22A1F63 call 0000000004303900h
22A1F68 test al,al
22A1F6A jne near ptr 00000000022A1E90h
22A1F70 mov rax,[rsp+38h]
22A1F75 test rax,rax
22A1F78 je near ptr 00000000022A21B5h
22A1F7E mov rdi,[rax+28h]
22A1F82 mov rax,[6F0D6C0h]
22A1F89 cmp dword ptr [rax+0E0h],0
22A1F90 jne short 00000000022A1FA1h
22A1F92 mov rcx,rax
22A1F95 call 00000000006E3490h
22A1F9A mov rax,[6F0D6C0h]
22A1FA1 mov rax,[rax+0B8h]
22A1FA8 test rdi,rdi
22A1FAB je near ptr 00000000022A21AFh
22A1FB1 xor r8d,r8d
22A1FB4 mov rdx,[rax+8]
22A1FB8 mov rcx,rdi
22A1FBB call 00000000043084D0h
22A1FC0 test al,al
22A1FC2 je near ptr 00000000022A1E90h
22A1FC8 mov r15b,1
22A1FCB mov [rsp+30h],r15b
22A1FD0 jmp near ptr 00000000022A1E90h
22A1FD5 mov rdx,[6E97108h]
22A1FDC mov rcx,rbx
22A1FDF call 00000000007FE7D0h
22A1FE4 mov r14,[rsp+50h]
22A1FE9 jmp short 00000000022A201Ah
22A1FEB mov rdx,[6E97108h]
22A1FF2 mov rcx,[rsp+48h]
22A1FF7 call 00000000007FE7D0h
22A1FFC mov rcx,[rsp+40h]
22A2001 test rcx,rcx
22A2004 jne near ptr 00000000022A21CAh
22A200A mov r14,[rsp+58h]
22A200F movzx r15d,byte ptr [rsp+30h]
22A2015 mov r13,[rsp+60h]
22A201A mov rax,[6EA3CC8h]
22A2021 mov rax,[rax+20h]
22A2025 test byte ptr [rax+132h],1
22A202C jne short 00000000022A2036h
22A202E mov rcx,rax
22A2031 call 00000000006E70D0h
22A2036 mov rax,[rax+0C0h]
22A203D mov rax,[rax]
22A2040 test byte ptr [rax+132h],1
22A2047 jne short 00000000022A2051h
22A2049 mov rcx,rax
22A204C call 00000000006E70D0h
22A2051 mov rax,[rax+0B8h]
22A2058 mov rcx,[rax]
22A205B test rcx,rcx
22A205E je near ptr 00000000022A21A9h
22A2064 mov rcx,[rcx+38h]
22A2068 test rcx,rcx
22A206B je near ptr 00000000022A21A9h
22A2071 mov r8,[rcx]
22A2074 mov rax,[r8+178h]
22A207B mov r8,[r8+180h]
22A2082 mov rdx,r13
22A2085 call rax
22A2087 mov rdi,rax
22A208A cmp qword ptr [r14+10h],0
22A208F je near ptr 00000000022A211Ch
22A2095 mov rcx,[6EDD248h]
22A209C call 00000000006FACF0h
22A20A1 mov rbx,rax
22A20A4 test rax,rax
22A20A7 je near ptr 00000000022A21A9h
22A20AD xor r9d,r9d
22A20B0 mov r8,[6E87E18h]
22A20B7 mov rdx,r14
22A20BA mov rcx,rax
22A20BD call 00000000007CD9E0h
22A20C2 test rdi,rdi
22A20C5 je near ptr 00000000022A21A9h
22A20CB xor r9d,r9d
22A20CE mov r8,rbx
22A20D1 lea edx,[r9+1Fh]
22A20D5 mov rcx,rdi
22A20D8 call 000000000459AEC0h
22A20DD mov rcx,[6EDD248h]
22A20E4 call 00000000006FACF0h
22A20E9 mov rbx,rax
22A20EC test rax,rax
22A20EF je near ptr 00000000022A21A9h
22A20F5 xor r9d,r9d
22A20F8 mov r8,[6E88060h]
22A20FF mov rdx,r14
22A2102 mov rcx,rax
22A2105 call 00000000007CD9E0h
22A210A xor r9d,r9d
22A210D mov r8,rbx
22A2110 lea edx,[r9+15h]
22A2114 mov rcx,rdi
22A2117 call 000000000459AEC0h
22A211C test r15b,r15b
22A211F je short 00000000022A2159h
22A2121 mov rcx,[6F07A48h]
22A2128 cmp dword ptr [rcx+0E0h],0
22A212F jne short 00000000022A2136h
22A2131 call 00000000006E3490h
22A2136 xor ecx,ecx
22A2138 call 000000000284D2C0h ; get_world
22A213D test rax,rax
22A2140 je short 00000000022A21A9h
22A2142 mov rcx,[rax+128h]
22A2149 test rcx,rcx
22A214C je short 00000000022A21A9h
22A214E xor r8d,r8d
22A2151 xorps xmm1,xmm1
22A2154 call 0000000002653F80h
22A2159 lea r11,[rsp+0E0h]
22A2161 mov rbx,[r11+20h]
22A2165 mov rsi,[r11+28h]
22A2169 mov rdi,[r11+30h]
22A216D mov r12,[r11+38h]
22A2171 mov rsp,r11
22A2174 pop r15
22A2176 pop r14
22A2178 pop r13
22A217A ret
22A217B xor edx,edx
22A217D mov ecx,1312h
22A2182 call 00000000028467E0h
22A2187 test rax,rax
22A218A je short 00000000022A21A9h
22A218C mov [rsp+28h],r12
22A2191 mov [rsp+20h],rbx
22A2196 mov r9,rsi
22A2199 mov r8,rdi
22A219C mov rdx,r14
22A219F mov rcx,rax
22A21A2 call 00000000012FAFB0h
22A21A7 jmp short 00000000022A2159h
22A21A9 call 0000000000763330h
22A21AE nop
22A21AF call 0000000000763330h
22A21B4 nop
22A21B5 call 0000000000763330h
22A21BA call 0000000000763330h
22A21BF call 0000000000763330h
22A21C4 call 0000000000763330h
22A21C9 nop
22A21CA call 0000000000701080h
22A21CF int 3
22A21D0 mov [rsp+8],rbx
22A21D5 mov [rsp+10h],rbp
22A21DA mov [rsp+18h],rsi
22A21DF push rdi
22A21E0 sub rsp,70h
22A21E4 mov rsi,rdx
22A21E7 mov rbp,rcx
22A21EA xor edx,edx
22A21EC mov ecx,1310h
22A21F1 mov rbx,r9
22A21F4 mov rdi,r8
22A21F7 call 00000000028468F0h
22A21FC test al,al
22A21FE jne short 00000000022A2267h
22A2200 xorps xmm0,xmm0
22A2203 lea rcx,[rsp+30h]
22A2208 xor eax,eax
22A220A xor r8d,r8d
22A220D mov rdx,rsi
22A2210 mov [rsp+40h],rax
22A2215 movups [rsp+30h],xmm0
22A221A call 0000000002709400h ; .ctor
22A221F movups xmm0,[rsp+30h]
22A2224 lea rdx,[rsp+50h]
22A2229 mov r9,rbx
22A222C movsd xmm1,qword ptr [rsp+40h]
22A2232 mov r8,rdi
22A2235 mov rcx,rbp
22A2238 movaps [rsp+50h],xmm0
22A223D movsd qword ptr [rsp+60h],xmm1
22A2243 mov qword ptr [rsp+20h],0
22A224C call 00000000022A1A00h ; ShowEntity
22A2251 lea r11,[rsp+70h]
22A2256 mov rbx,[r11+10h]
22A225A mov rbp,[r11+18h]
22A225E mov rsi,[r11+20h]
22A2262 mov rsp,r11
22A2265 pop rdi
22A2266 ret
22A2267 xor edx,edx
22A2269 mov ecx,1310h
22A226E call 00000000028467E0h
22A2273 test rax,rax
22A2276 je short 00000000022A2299h
22A2278 mov qword ptr [rsp+28h],0
22A2281 mov r9,rdi
22A2284 mov r8,rsi
22A2287 mov [rsp+20h],rbx
22A228C mov rdx,rbp
22A228F mov rcx,rax
22A2292 call 000000000276DF20h
22A2297 jmp short 00000000022A2251h
22A2299 call 0000000000763330h
22A229E int 3
22A229F int 3
22A22A0 mov [rsp+10h],rbp
22A22A5 mov [rsp+18h],rsi
22A22AA mov [rsp+20h],rdi
22A22AF push r14
22A22B1 sub rsp,60h
22A22B5 cmp byte ptr [724D99Ah],0
22A22BC mov r14,r9
22A22BF mov rsi,r8
22A22C2 mov rdi,rdx
22A22C5 mov rbp,rcx
22A22C8 jne short 00000000022A22E9h
22A22CA lea rcx,[6F57D80h]
22A22D1 call 00000000007631B0h
22A22D6 lea rcx,[6EFBA60h]
22A22DD call 00000000007631B0h
22A22E2 mov byte ptr [724D99Ah],1
22A22E9 xor edx,edx
22A22EB mov [rsp+70h],rbx
22A22F0 mov ecx,130Fh
22A22F5 call 00000000028468F0h
22A22FA test al,al
22A22FC jne near ptr 00000000022A23F4h
22A2302 mov rcx,[6F57D80h]
22A2309 call 00000000006FACF0h
22A230E mov rbx,rax
22A2311 test rax,rax
22A2314 je near ptr 00000000022A246Fh
22A231A xor edx,edx
22A231C mov rcx,rax
22A231F call 0000000001EEFBE0h
22A2324 mov ecx,[rsp+90h]
22A232B mov [rbx+44h],ecx
22A232E mov dword ptr [rbx+18h],1
22A2335 mov [rbx+28h],rdi
22A2339 mov rcx,[6EFBA60h]
22A2340 call 00000000006FACF0h
22A2345 mov rdi,rax
22A2348 test rax,rax
22A234B je near ptr 00000000022A246Fh
22A2351 xor edx,edx
22A2353 mov rcx,rax
22A2356 call 00000000007CCEB0h ; .ctor
22A235B mov ecx,[rsi]
22A235D mov rdx,rdi
22A2360 mov [rdi+18h],ecx
22A2363 mov ecx,[rsi+4]
22A2366 mov [rdi+1Ch],ecx
22A2369 mov ecx,[rsi+8]
22A236C mov [rdi+20h],ecx
22A236F lea rcx,[rbx+30h]
22A2373 mov [rbx+30h],rdi
22A2377 call 0000000000762CD0h
22A237C mov rcx,[6EFBA60h]
22A2383 call 00000000006FACF0h
22A2388 mov rdi,rax
22A238B test rax,rax
22A238E je near ptr 00000000022A246Fh
22A2394 xor edx,edx
22A2396 mov rcx,rax
22A2399 call 00000000007CCEB0h ; .ctor
22A239E mov ecx,[r14]
22A23A1 mov rdx,rdi
22A23A4 mov [rdi+18h],ecx
22A23A7 mov ecx,[r14+4]
22A23AB mov [rdi+1Ch],ecx
22A23AE mov ecx,[r14+8]
22A23B2 mov [rdi+20h],ecx
22A23B5 lea rcx,[rbx+38h]
22A23B9 mov [rbx+38h],rdi
22A23BD call 0000000000762CD0h
22A23C2 mov r8,[rsp+98h]
22A23CA xor r9d,r9d
22A23CD mov rdx,rbx
22A23D0 mov rcx,rbp
22A23D3 call 00000000022A75A0h ; _SendMsgSpawnEnemyByLevelConfig
22A23D8 mov rbx,[rsp+70h]
22A23DD lea r11,[rsp+60h]
22A23E2 mov rbp,[r11+18h]
22A23E6 mov rsi,[r11+20h]
22A23EA mov rdi,[r11+28h]
22A23EE mov rsp,r11
22A23F1 pop r14
22A23F3 ret
22A23F4 xor edx,edx
22A23F6 mov ecx,130Fh
22A23FB call 00000000028467E0h
22A2400 mov r10,rax
22A2403 test rax,rax
22A2406 je short 00000000022A246Fh
22A2408 mov rax,[rsp+98h]
22A2410 lea r9,[rsp+50h]
22A2415 movsd xmm0,qword ptr [r14]
22A241A mov r8,rdi
22A241D mov ecx,[r14+8]
22A2421 mov rdx,rbp
22A2424 mov qword ptr [rsp+38h],0
22A242D mov [rsp+30h],rax
22A2432 mov eax,[rsp+90h]
22A2439 mov [rsp+48h],ecx
22A243D mov ecx,[rsi+8]
22A2440 mov [rsp+28h],eax
22A2444 lea rax,[rsp+40h]
22A2449 movsd qword ptr [rsp+40h],xmm0
22A244F movsd xmm0,qword ptr [rsi]
22A2453 mov [rsp+58h],ecx
22A2457 mov rcx,r10
22A245A mov [rsp+20h],rax
22A245F movsd qword ptr [rsp+50h],xmm0
22A2465 call 000000000277C310h
22A246A jmp near ptr 00000000022A23D8h
22A246F call 0000000000763330h
22A2474 int 3
22A2475 int 3
22A2476 int 3
22A2477 int 3
22A2478 int 3
22A2479 int 3
22A247A int 3
22A247B int 3
22A247C int 3
22A247D int 3
22A247E int 3
22A247F int 3
22A2480 mov [rsp+10h],rbp
22A2485 mov [rsp+18h],rsi
22A248A mov [rsp+20h],rdi
22A248F push r14
22A2491 sub rsp,30h
22A2495 cmp byte ptr [724D999h],0
22A249C mov rdi,r9
22A249F mov esi,r8d
22A24A2 mov rbp,rdx
22A24A5 mov r14,rcx
22A24A8 jne short 00000000022A24BDh
22A24AA lea rcx,[6F57D80h]
22A24B1 call 00000000007631B0h
22A24B6 mov byte ptr [724D999h],1
22A24BD xor edx,edx
22A24BF mov [rsp+40h],rbx
22A24C4 mov ecx,130Eh
22A24C9 call 00000000028468F0h
22A24CE test al,al
22A24D0 jne short 00000000022A252Ah
22A24D2 mov rcx,[6F57D80h]
22A24D9 call 00000000006FACF0h
22A24DE mov rbx,rax
22A24E1 test rax,rax
22A24E4 je short 00000000022A255Ch
22A24E6 xor edx,edx
22A24E8 mov rcx,rax
22A24EB call 0000000001EEFBE0h
22A24F0 xor r9d,r9d
22A24F3 mov dword ptr [rbx+18h],1
22A24FA mov r8,rdi
22A24FD mov [rbx+28h],rbp
22A2501 mov rdx,rbx
22A2504 mov [rbx+44h],esi
22A2507 mov rcx,r14
22A250A call 00000000022A75A0h ; _SendMsgSpawnEnemyByLevelConfig
22A250F mov rbx,[rsp+40h]
22A2514 mov rbp,[rsp+48h]
22A2519 mov rsi,[rsp+50h]
22A251E mov rdi,[rsp+58h]
22A2523 add rsp,30h
22A2527 pop r14
22A2529 ret
22A252A xor edx,edx
22A252C mov ecx,130Eh
22A2531 call 00000000028467E0h
22A2536 test rax,rax
22A2539 je short 00000000022A255Ch
22A253B mov qword ptr [rsp+28h],0
22A2544 mov r9d,esi
22A2547 mov r8,rbp
22A254A mov [rsp+20h],rdi
22A254F mov rdx,r14
22A2552 mov rcx,rax
22A2555 call 000000000277C200h
22A255A jmp short 00000000022A250Fh
22A255C call 0000000000763330h
22A2561 int 3
22A2562 int 3
22A2563 int 3
22A2564 int 3
22A2565 int 3
22A2566 int 3
22A2567 int 3
22A2568 int 3
22A2569 int 3
22A256A int 3
22A256B int 3
22A256C int 3
22A256D int 3
22A256E int 3
22A256F int 3
22A2570 mov [rsp+10h],rbp
22A2575 mov [rsp+18h],rsi
22A257A mov [rsp+20h],rdi
22A257F push r14
22A2581 sub rsp,70h
22A2585 cmp byte ptr [724D998h],0
22A258C mov rsi,r9
22A258F mov edi,r8d
22A2592 mov rbp,rdx
22A2595 mov r14,rcx
22A2598 jne short 00000000022A25B9h
22A259A lea rcx,[6F57D80h]
22A25A1 call 00000000007631B0h
22A25A6 lea rcx,[6EFBA60h]
22A25AD call 00000000007631B0h
22A25B2 mov byte ptr [724D998h],1
22A25B9 xor edx,edx
22A25BB mov [rsp+80h],rbx
22A25C3 mov ecx,1308h
22A25C8 call 00000000028468F0h
22A25CD test al,al
22A25CF jne near ptr 00000000022A26E8h
22A25D5 mov rcx,[6F57D80h]
22A25DC call 00000000006FACF0h
22A25E1 mov rbx,rax
22A25E4 test rax,rax
22A25E7 je near ptr 00000000022A2782h
22A25ED xor edx,edx
22A25EF mov rcx,rax
22A25F2 call 0000000001EEFBE0h
22A25F7 xor r8d,r8d
22A25FA mov dword ptr [rbx+18h],0
22A2601 mov rdx,rbp
22A2604 mov rcx,rbx
22A2607 call 0000000001EF01B0h
22A260C mov rax,[rsp+0B0h]
22A2614 mov ecx,[rsp+0A8h]
22A261B mov [rbx+48h],rax
22A261F mov [rbx+44h],ecx
22A2622 mov [rbx+40h],edi
22A2625 mov rcx,[6EFBA60h]
22A262C call 00000000006FACF0h
22A2631 mov rdi,rax
22A2634 test rax,rax
22A2637 je near ptr 00000000022A2782h
22A263D xor edx,edx
22A263F mov rcx,rax
22A2642 call 00000000007CCEB0h ; .ctor
22A2647 mov ecx,[rsi]
22A2649 mov rdx,rdi
22A264C mov [rdi+18h],ecx
22A264F mov ecx,[rsi+4]
22A2652 mov [rdi+1Ch],ecx
22A2655 mov ecx,[rsi+8]
22A2658 mov [rdi+20h],ecx
22A265B lea rcx,[rbx+30h]
22A265F mov [rbx+30h],rdi
22A2663 call 0000000000762CD0h
22A2668 mov rcx,[6EFBA60h]
22A266F call 00000000006FACF0h
22A2674 mov rdi,rax
22A2677 test rax,rax
22A267A je near ptr 00000000022A2782h
22A2680 xor edx,edx
22A2682 mov rcx,rax
22A2685 call 00000000007CCEB0h ; .ctor
22A268A mov rdx,[rsp+0A0h]
22A2692 mov ecx,[rdx]
22A2694 mov [rdi+18h],ecx
22A2697 mov ecx,[rdx+4]
22A269A mov [rdi+1Ch],ecx
22A269D mov ecx,[rdx+8]
22A26A0 mov rdx,rdi
22A26A3 mov [rdi+20h],ecx
22A26A6 lea rcx,[rbx+38h]
22A26AA mov [rbx+38h],rdi
22A26AE call 0000000000762CD0h
22A26B3 mov r8,[rsp+0B8h]
22A26BB xor r9d,r9d
22A26BE mov rdx,rbx
22A26C1 mov rcx,r14
22A26C4 call 00000000022A75A0h ; _SendMsgSpawnEnemyByLevelConfig
22A26C9 mov rbx,[rsp+80h]
22A26D1 lea r11,[rsp+70h]
22A26D6 mov rbp,[r11+18h]
22A26DA mov rsi,[r11+20h]
22A26DE mov rdi,[r11+28h]
22A26E2 mov rsp,r11
22A26E5 pop r14
22A26E7 ret
22A26E8 xor edx,edx
22A26EA mov ecx,1308h
22A26EF call 00000000028467E0h
22A26F4 mov r10,rax
22A26F7 test rax,rax
22A26FA je near ptr 00000000022A2782h
22A2700 mov rcx,[rsp+0A0h]
22A2708 mov r9d,edi
22A270B mov rax,[rsp+0B8h]
22A2713 mov r8,rbp
22A2716 mov qword ptr [rsp+48h],0
22A271F mov rdx,r14
22A2722 mov [rsp+40h],rax
22A2727 movsd xmm0,qword ptr [rcx]
22A272B mov ecx,[rcx+8]
22A272E mov rax,[rsp+0B0h]
22A2736 mov [rsp+38h],rax
22A273B mov eax,[rsp+0A8h]
22A2742 mov [rsp+30h],eax
22A2746 lea rax,[rsp+50h]
22A274B mov [rsp+58h],ecx
22A274F mov ecx,[rsi+8]
22A2752 mov [rsp+28h],rax
22A2757 lea rax,[rsp+60h]
22A275C movsd qword ptr [rsp+50h],xmm0
22A2762 movsd xmm0,qword ptr [rsi]
22A2766 mov [rsp+68h],ecx
22A276A mov rcx,r10
22A276D mov [rsp+20h],rax
22A2772 movsd qword ptr [rsp+60h],xmm0
22A2778 call 000000000277C030h
22A277D jmp near ptr 00000000022A26C9h
22A2782 call 0000000000763330h
22A2787 int 3
22A2788 int 3
22A2789 int 3
22A278A int 3
22A278B int 3
22A278C int 3
22A278D int 3
22A278E int 3
22A278F int 3
22A2790 mov [rsp+10h],rbx
22A2795 mov [rsp+18h],rsi
22A279A mov [rsp+8],rcx
22A279F push rdi
22A27A0 push r14
22A27A2 push r15
22A27A4 sub rsp,0B0h
22A27AB mov rsi,r9
22A27AE mov r14,r8
22A27B1 mov rbx,rdx
22A27B4 mov r15,rcx
22A27B7 cmp byte ptr [724D996h],0
22A27BE jne short 00000000022A2833h
22A27C0 lea rcx,[6F57B40h]
22A27C7 call 00000000007631B0h
22A27CC lea rcx,[6E0D578h]
22A27D3 call 00000000007631B0h
22A27D8 lea rcx,[6E54908h]
22A27DF call 00000000007631B0h
22A27E4 lea rcx,[6E54B50h]
22A27EB call 00000000007631B0h
22A27F0 lea rcx,[6E54D98h]
22A27F7 call 00000000007631B0h
22A27FC lea rcx,[6F3CD08h]
22A2803 call 00000000007631B0h
22A2808 lea rcx,[6F3D3C8h]
22A280F call 00000000007631B0h
22A2814 lea rcx,[6EFBA60h]
22A281B call 00000000007631B0h
22A2820 lea rcx,[6EB1AE0h]
22A2827 call 00000000007631B0h
22A282C mov byte ptr [724D996h],1
22A2833 xorps xmm0,xmm0
22A2836 xor eax,eax
22A2838 movups [rsp+90h],xmm0
22A2840 mov [rsp+0A0h],rax
22A2848 xor edx,edx
22A284A mov ecx,1307h
22A284F call 00000000028468F0h
22A2854 test al,al
22A2856 jne near ptr 00000000022A2A94h
22A285C mov rcx,[6F57B40h]
22A2863 call 00000000006FACF0h
22A2868 mov rdi,rax
22A286B test rax,rax
22A286E je near ptr 00000000022A2B1Ch
22A2874 xor edx,edx
22A2876 mov rcx,rax
22A2879 call 0000000001EEEAA0h
22A287E mov [rsp+50h],rdi
22A2883 mov dword ptr [rdi+18h],1
22A288A mov [rdi+28h],rbx
22A288E mov eax,[rsp+0F8h]
22A2895 mov [rdi+48h],eax
22A2898 mov rcx,[6EFBA60h]
22A289F call 00000000006FACF0h
22A28A4 mov rbx,rax
22A28A7 test rax,rax
22A28AA je near ptr 00000000022A2B1Ch
22A28B0 xor edx,edx
22A28B2 mov rcx,rax
22A28B5 call 00000000007CCEB0h ; .ctor
22A28BA movss xmm0,dword ptr [r14]
22A28BF movss dword ptr [rbx+18h],xmm0
22A28C4 movss xmm1,dword ptr [r14+4]
22A28CA movss dword ptr [rbx+1Ch],xmm1
22A28CF movss xmm0,dword ptr [r14+8]
22A28D5 movss dword ptr [rbx+20h],xmm0
22A28DA mov [rdi+30h],rbx
22A28DE lea rcx,[rdi+30h]
22A28E2 mov rdx,rbx
22A28E5 call 0000000000762CD0h
22A28EA mov rcx,[6EFBA60h]
22A28F1 call 00000000006FACF0h
22A28F6 mov rbx,rax
22A28F9 test rax,rax
22A28FC je near ptr 00000000022A2B1Ch
22A2902 xor edx,edx
22A2904 mov rcx,rax
22A2907 call 00000000007CCEB0h ; .ctor
22A290C movss xmm0,dword ptr [rsi]
22A2910 movss dword ptr [rbx+18h],xmm0
22A2915 movss xmm1,dword ptr [rsi+4]
22A291A movss dword ptr [rbx+1Ch],xmm1
22A291F movss xmm0,dword ptr [rsi+8]
22A2924 movss dword ptr [rbx+20h],xmm0
22A2929 mov [rdi+38h],rbx
22A292D lea rcx,[rdi+38h]
22A2931 mov rdx,rbx
22A2934 call 0000000000762CD0h
22A2939 mov rcx,[rdi+40h]
22A293D test rcx,rcx
22A2940 je near ptr 00000000022A2B1Ch
22A2946 mov rdx,[6F3D3C8h]
22A294D call 00000000033BB050h
22A2952 mov rax,[rsp+0F0h]
22A295A test rax,rax
22A295D je near ptr 00000000022A2A65h
22A2963 mov rcx,[rax+10h]
22A2967 test rcx,rcx
22A296A je near ptr 00000000022A2B1Ch
22A2970 mov rdx,[6E0D578h]
22A2977 call 0000000003AE5BA0h
22A297C test rax,rax
22A297F je near ptr 00000000022A2B1Ch
22A2985 mov r8,[6EB1AE0h]
22A298C mov rdx,rax
22A298F lea rcx,[rsp+70h]
22A2994 call 00000000031EA6C0h
22A2999 movups xmm0,[rsp+70h]
22A299E movups [rsp+90h],xmm0
22A29A6 movsd xmm1,qword ptr [rsp+80h]
22A29AF movsd qword ptr [rsp+0A0h],xmm1
22A29B8 mov qword ptr [rsp+70h],0
22A29C1 lea rbx,[rsp+90h]
22A29C9 mov [rsp+78h],rbx
22A29CE xchg ax,ax
22A29D0 mov rdx,[6E54B50h]
22A29D7 lea rcx,[rsp+90h]
22A29DF call 0000000003D39C90h
22A29E4 test al,al
22A29E6 je short 00000000022A2A28h
22A29E8 mov rsi,[rdi+40h]
22A29EC mov rcx,[rsp+0A0h]
22A29F4 test rcx,rcx
22A29F7 je near ptr 00000000022A2B28h
22A29FD mov r14,[rcx+18h]
22A2A01 xor edx,edx
22A2A03 call 00000000028565D0h
22A2A08 test rsi,rsi
22A2A0B je near ptr 00000000022A2B22h
22A2A11 mov r9,[6F3CD08h]
22A2A18 mov r8,rax
22A2A1B mov rdx,r14
22A2A1E mov rcx,rsi
22A2A21 call 00000000033B7D40h
22A2A26 jmp short 00000000022A29D0h
22A2A28 mov rdx,[6E54908h]
22A2A2F mov rcx,rbx
22A2A32 call 00000000007FE7D0h
22A2A37 jmp short 00000000022A2A65h
22A2A39 mov rdx,[6E54908h]
22A2A40 mov rcx,[rsp+78h]
22A2A45 call 00000000007FE7D0h
22A2A4A mov rcx,[rsp+70h]
22A2A4F test rcx,rcx
22A2A52 jne near ptr 00000000022A2B2Eh
22A2A58 mov r15,[rsp+0D0h]
22A2A60 mov rdi,[rsp+50h]
22A2A65 xor r9d,r9d
22A2A68 mov r8,[rsp+100h]
22A2A70 mov rdx,rdi
22A2A73 mov rcx,r15
22A2A76 call 00000000022A7750h ; _SendMsgSpawnInteractive
22A2A7B lea r11,[rsp+0B0h]
22A2A83 mov rbx,[r11+28h]
22A2A87 mov rsi,[r11+30h]
22A2A8B mov rsp,r11
22A2A8E pop r15
22A2A90 pop r14
22A2A92 pop rdi
22A2A93 ret
22A2A94 xor edx,edx
22A2A96 mov ecx,1307h
22A2A9B call 00000000028467E0h
22A2AA0 mov r10,rax
22A2AA3 test rax,rax
22A2AA6 je short 00000000022A2B1Ch
22A2AA8 movsd xmm0,qword ptr [rsi]
22A2AAC movsd qword ptr [rsp+50h],xmm0
22A2AB2 mov ecx,[rsi+8]
22A2AB5 mov [rsp+58h],ecx
22A2AB9 movsd xmm0,qword ptr [r14]
22A2ABE movsd qword ptr [rsp+70h],xmm0
22A2AC4 mov ecx,[r14+8]
22A2AC8 mov [rsp+78h],ecx
22A2ACC mov qword ptr [rsp+40h],0
22A2AD5 mov rax,[rsp+100h]
22A2ADD mov [rsp+38h],rax
22A2AE2 mov eax,[rsp+0F8h]
22A2AE9 mov [rsp+30h],eax
22A2AED mov rax,[rsp+0F0h]
22A2AF5 mov [rsp+28h],rax
22A2AFA lea rax,[rsp+50h]
22A2AFF mov [rsp+20h],rax
22A2B04 lea r9,[rsp+70h]
22A2B09 mov r8,rbx
22A2B0C mov rdx,r15
22A2B0F mov rcx,r10
22A2B12 call 000000000277BD80h
22A2B17 jmp near ptr 00000000022A2A7Bh
22A2B1C call 0000000000763330h
22A2B21 nop
22A2B22 call 0000000000763330h
22A2B27 nop
22A2B28 call 0000000000763330h
22A2B2D nop
22A2B2E call 0000000000701080h
22A2B33 int 3
22A2B34 int 3
22A2B35 int 3
22A2B36 int 3
22A2B37 int 3
22A2B38 int 3
22A2B39 int 3
22A2B3A int 3
22A2B3B int 3
22A2B3C int 3
22A2B3D int 3
22A2B3E int 3
22A2B3F int 3
22A2B40 mov [rsp+10h],rbx
22A2B45 mov [rsp+18h],rsi
22A2B4A mov [rsp+8],rcx
22A2B4F push rdi
22A2B50 push r14
22A2B52 push r15
22A2B54 sub rsp,80h
22A2B5B mov edi,r9d
22A2B5E mov rbx,r8
22A2B61 mov r14,rdx
22A2B64 mov r15,rcx
22A2B67 cmp byte ptr [724D995h],0
22A2B6E jne short 00000000022A2BD7h
22A2B70 lea rcx,[6F57B40h]
22A2B77 call 00000000007631B0h
22A2B7C lea rcx,[6E0D578h]
22A2B83 call 00000000007631B0h
22A2B88 lea rcx,[6E54908h]
22A2B8F call 00000000007631B0h
22A2B94 lea rcx,[6E54B50h]
22A2B9B call 00000000007631B0h
22A2BA0 lea rcx,[6E54D98h]
22A2BA7 call 00000000007631B0h
22A2BAC lea rcx,[6F3CD08h]
22A2BB3 call 00000000007631B0h
22A2BB8 lea rcx,[6F3D3C8h]
22A2BBF call 00000000007631B0h
22A2BC4 lea rcx,[6EB1AE0h]
22A2BCB call 00000000007631B0h
22A2BD0 mov byte ptr [724D995h],1
22A2BD7 xorps xmm0,xmm0
22A2BDA xor eax,eax
22A2BDC movups [rsp+68h],xmm0
22A2BE1 mov [rsp+78h],rax
22A2BE6 xor edx,edx
22A2BE8 mov ecx,1306h
22A2BED call 00000000028468F0h
22A2BF2 test al,al
22A2BF4 jne near ptr 00000000022A2D6Eh
22A2BFA mov rcx,[6F57B40h]
22A2C01 call 00000000006FACF0h
22A2C06 mov rsi,rax
22A2C09 test rax,rax
22A2C0C je near ptr 00000000022A2DACh
22A2C12 xor edx,edx
22A2C14 mov rcx,rax
22A2C17 call 0000000001EEEAA0h
22A2C1C mov [rsp+40h],rsi
22A2C21 mov dword ptr [rsi+18h],1
22A2C28 mov [rsi+28h],r14
22A2C2C mov [rsi+48h],edi
22A2C2F mov rcx,[rsi+40h]
22A2C33 test rcx,rcx
22A2C36 je near ptr 00000000022A2DACh
22A2C3C mov rdx,[6F3D3C8h]
22A2C43 call 00000000033BB050h
22A2C48 test rbx,rbx
22A2C4B je near ptr 00000000022A2D3Fh
22A2C51 mov rcx,[rbx+10h]
22A2C55 test rcx,rcx
22A2C58 je near ptr 00000000022A2DACh
22A2C5E mov rdx,[6E0D578h]
22A2C65 call 0000000003AE5BA0h
22A2C6A test rax,rax
22A2C6D je near ptr 00000000022A2DACh
22A2C73 mov r8,[6EB1AE0h]
22A2C7A mov rdx,rax
22A2C7D lea rcx,[rsp+50h]
22A2C82 call 00000000031EA6C0h
22A2C87 movups xmm0,[rsp+50h]
22A2C8C movups [rsp+68h],xmm0
22A2C91 movsd xmm1,qword ptr [rsp+60h]
22A2C97 movsd qword ptr [rsp+78h],xmm1
22A2C9D mov qword ptr [rsp+50h],0
22A2CA6 lea rbx,[rsp+68h]
22A2CAB mov [rsp+58h],rbx
22A2CB0 mov rdx,[6E54B50h]
22A2CB7 lea rcx,[rsp+68h]
22A2CBC call 0000000003D39C90h
22A2CC1 test al,al
22A2CC3 je short 00000000022A2D02h
22A2CC5 mov rdi,[rsi+40h]
22A2CC9 mov rcx,[rsp+78h]
22A2CCE test rcx,rcx
22A2CD1 je near ptr 00000000022A2DB8h
22A2CD7 mov r14,[rcx+18h]
22A2CDB xor edx,edx
22A2CDD call 00000000028565D0h
22A2CE2 test rdi,rdi
22A2CE5 je near ptr 00000000022A2DB2h
22A2CEB mov r9,[6F3CD08h]
22A2CF2 mov r8,rax
22A2CF5 mov rdx,r14
22A2CF8 mov rcx,rdi
22A2CFB call 00000000033B7D40h
22A2D00 jmp short 00000000022A2CB0h
22A2D02 mov rdx,[6E54908h]
22A2D09 mov rcx,rbx
22A2D0C call 00000000007FE7D0h
22A2D11 jmp short 00000000022A2D3Fh
22A2D13 mov rdx,[6E54908h]
22A2D1A mov rcx,[rsp+58h]
22A2D1F call 00000000007FE7D0h
22A2D24 mov rcx,[rsp+50h]
22A2D29 test rcx,rcx
22A2D2C jne near ptr 00000000022A2DBEh
22A2D32 mov r15,[rsp+0A0h]
22A2D3A mov rsi,[rsp+40h]
22A2D3F xor r9d,r9d
22A2D42 mov r8,[rsp+0C0h]
22A2D4A mov rdx,rsi
22A2D4D mov rcx,r15
22A2D50 call 00000000022A7750h ; _SendMsgSpawnInteractive
22A2D55 lea r11,[rsp+80h]
22A2D5D mov rbx,[r11+28h]
22A2D61 mov rsi,[r11+30h]
22A2D65 mov rsp,r11
22A2D68 pop r15
22A2D6A pop r14
22A2D6C pop rdi
22A2D6D ret
22A2D6E xor edx,edx
22A2D70 mov ecx,1306h
22A2D75 call 00000000028467E0h
22A2D7A test rax,rax
22A2D7D je short 00000000022A2DACh
22A2D7F mov qword ptr [rsp+30h],0
22A2D88 mov rcx,[rsp+0C0h]
22A2D90 mov [rsp+28h],rcx
22A2D95 mov [rsp+20h],edi
22A2D99 mov r9,rbx
22A2D9C mov r8,r14
22A2D9F mov rdx,r15
22A2DA2 mov rcx,rax
22A2DA5 call 000000000277BC60h
22A2DAA jmp short 00000000022A2D55h
22A2DAC call 0000000000763330h
22A2DB1 nop
22A2DB2 call 0000000000763330h
22A2DB7 nop
22A2DB8 call 0000000000763330h
22A2DBD nop
22A2DBE call 0000000000701080h
22A2DC3 int 3
22A2DC4 int 3
22A2DC5 int 3
22A2DC6 int 3
22A2DC7 int 3
22A2DC8 int 3
22A2DC9 int 3
22A2DCA int 3
22A2DCB int 3
22A2DCC int 3
22A2DCD int 3
22A2DCE int 3
22A2DCF int 3
22A2DD0 mov rax,rsp
22A2DD3 mov [rax+10h],rbx
22A2DD7 mov [rax+18h],rsi
22A2DDB mov [rax+20h],rdi
22A2DDF mov [rax+8],rcx
22A2DE3 push r12
22A2DE5 push r14
22A2DE7 push r15
22A2DE9 sub rsp,120h
22A2DF0 movaps [rax-28h],xmm6
22A2DF4 mov rdi,r9
22A2DF7 mov rsi,r8
22A2DFA mov rbx,rdx
22A2DFD cmp byte ptr [724D994h],0
22A2E04 jne near ptr 00000000022A2EE9h
22A2E0A lea rcx,[6F57B40h]
22A2E11 call 00000000007631B0h
22A2E16 lea rcx,[6E0CEA0h]
22A2E1D call 00000000007631B0h
22A2E22 lea rcx,[6E0BC60h]
22A2E29 call 00000000007631B0h
22A2E2E lea rcx,[6E54238h]
22A2E35 call 00000000007631B0h
22A2E3A lea rcx,[6E53488h]
22A2E41 call 00000000007631B0h
22A2E46 lea rcx,[6E536D0h]
22A2E4D call 00000000007631B0h
22A2E52 lea rcx,[6E54480h]
22A2E59 call 00000000007631B0h
22A2E5E lea rcx,[6E546C0h]
22A2E65 call 00000000007631B0h
22A2E6A lea rcx,[6E53918h]
22A2E71 call 00000000007631B0h
22A2E76 lea rcx,[6E0CF70h]
22A2E7D call 00000000007631B0h
22A2E82 lea rcx,[6E0D400h]
22A2E89 call 00000000007631B0h
22A2E8E lea rcx,[6E0D648h]
22A2E95 call 00000000007631B0h
22A2E9A lea rcx,[6E0D1B8h]
22A2EA1 call 00000000007631B0h
22A2EA6 lea rcx,[6F3CD08h]
22A2EAD call 00000000007631B0h
22A2EB2 lea rcx,[6F3D3C8h]
22A2EB9 call 00000000007631B0h
22A2EBE lea rcx,[6E1CF38h]
22A2EC5 call 00000000007631B0h
22A2ECA lea rcx,[6EFBA60h]
22A2ED1 call 00000000007631B0h
22A2ED6 lea rcx,[6EA8108h]
22A2EDD call 00000000007631B0h
22A2EE2 mov byte ptr [724D994h],1
22A2EE9 xorps xmm0,xmm0
22A2EEC xor eax,eax
22A2EEE movups [rsp+70h],xmm0
22A2EF3 movups [rsp+80h],xmm0
22A2EFB mov [rsp+90h],rax
22A2F03 xorps xmm1,xmm1
22A2F06 movups [rsp+0D0h],xmm1
22A2F0E movups [rsp+0E0h],xmm1
22A2F16 mov [rsp+0F0h],rax
22A2F1E xor edx,edx
22A2F20 mov ecx,1302h
22A2F25 call 00000000028468F0h
22A2F2A test al,al
22A2F2C jne near ptr 00000000022A336Bh
22A2F32 mov rcx,[6F57B40h]
22A2F39 call 00000000006FACF0h
22A2F3E mov r14,rax
22A2F41 test rax,rax
22A2F44 je near ptr 00000000022A33F5h
22A2F4A xor edx,edx
22A2F4C mov rcx,rax
22A2F4F call 0000000001EEEAA0h
22A2F54 mov [rsp+60h],r14
22A2F59 xor r12d,r12d
22A2F5C mov [r14+18h],r12d
22A2F60 xor r8d,r8d
22A2F63 mov rdx,rbx
22A2F66 mov rcx,r14
22A2F69 call 0000000001EEF110h
22A2F6E mov eax,[rsp+168h]
22A2F75 mov [r14+48h],eax
22A2F79 mov rcx,[6EFBA60h]
22A2F80 call 00000000006FACF0h
22A2F85 mov rbx,rax
22A2F88 test rax,rax
22A2F8B je near ptr 00000000022A33F5h
22A2F91 xor edx,edx
22A2F93 mov rcx,rax
22A2F96 call 00000000007CCEB0h ; .ctor
22A2F9B movss xmm0,dword ptr [rsi]
22A2F9F movss dword ptr [rbx+18h],xmm0
22A2FA4 movss xmm1,dword ptr [rsi+4]
22A2FA9 movss dword ptr [rbx+1Ch],xmm1
22A2FAE movss xmm0,dword ptr [rsi+8]
22A2FB3 movss dword ptr [rbx+20h],xmm0
22A2FB8 mov [r14+30h],rbx
22A2FBC lea rcx,[r14+30h]
22A2FC0 mov rdx,rbx
22A2FC3 call 0000000000762CD0h
22A2FC8 mov rcx,[6EFBA60h]
22A2FCF call 00000000006FACF0h
22A2FD4 mov rbx,rax
22A2FD7 test rax,rax
22A2FDA je near ptr 00000000022A33F5h
22A2FE0 xor edx,edx
22A2FE2 mov rcx,rax
22A2FE5 call 00000000007CCEB0h ; .ctor
22A2FEA movss xmm0,dword ptr [rdi]
22A2FEE movss dword ptr [rbx+18h],xmm0
22A2FF3 movss xmm1,dword ptr [rdi+4]
22A2FF8 movss dword ptr [rbx+1Ch],xmm1
22A2FFD movss xmm0,dword ptr [rdi+8]
22A3002 movss dword ptr [rbx+20h],xmm0
22A3007 mov [r14+38h],rbx
22A300B lea rcx,[r14+38h]
22A300F mov rdx,rbx
22A3012 call 0000000000762CD0h
22A3017 mov rcx,[r14+40h]
22A301B test rcx,rcx
22A301E je near ptr 00000000022A33F5h
22A3024 mov rdx,[6F3D3C8h]
22A302B call 00000000033BB050h
22A3030 mov rsi,[rsp+160h]
22A3038 test rsi,rsi
22A303B je near ptr 00000000022A332Dh
22A3041 mov rdx,[rsi+10h]
22A3045 test rdx,rdx
22A3048 je near ptr 00000000022A33F5h
22A304E mov r8,[6E0CEA0h]
22A3055 lea rcx,[rsp+0A8h]
22A305D call 0000000003AE3690h
22A3062 movups xmm0,[rsp+0A8h]
22A306A movups [rsp+70h],xmm0
22A306F movups xmm1,[rsp+0B8h]
22A3077 movups [rsp+80h],xmm1
22A307F movsd xmm0,qword ptr [rsp+0C8h]
22A3088 movsd qword ptr [rsp+90h],xmm0
22A3091 mov [rsp+50h],r12
22A3096 lea rbx,[rsp+70h]
22A309B mov [rsp+58h],rbx
22A30A0 mov rdx,[6E54480h]
22A30A7 lea rcx,[rsp+70h]
22A30AC call 0000000003D595B0h
22A30B1 test al,al
22A30B3 je short 00000000022A30F8h
22A30B5 movups xmm6,[rsp+80h]
22A30BD mov rdi,[r14+40h]
22A30C1 xor edx,edx
22A30C3 movdqa xmm0,xmm6
22A30C7 psrldq xmm0,8
22A30CC movq rcx,xmm0
22A30D1 call 00000000028565D0h
22A30D6 test rdi,rdi
22A30D9 je near ptr 00000000022A33FBh
22A30DF mov r9,[6F3CD08h]
22A30E6 mov r8,rax
22A30E9 movq rdx,xmm6
22A30EE mov rcx,rdi
22A30F1 call 00000000033B7D40h
22A30F6 jmp short 00000000022A30A0h
22A30F8 mov rdx,[6E54238h]
22A30FF mov rcx,rbx
22A3102 call 00000000007FE7D0h
22A3107 jmp short 00000000022A3138h
22A3109 mov rdx,[6E54238h]
22A3110 mov rcx,[rsp+58h]
22A3115 call 00000000007FE7D0h
22A311A mov rcx,[rsp+50h]
22A311F test rcx,rcx
22A3122 jne near ptr 00000000022A3401h
22A3128 xor r12d,r12d
22A312B mov rsi,[rsp+160h]
22A3133 mov r14,[rsp+60h]
22A3138 mov rdx,[rsi+18h]
22A313C test rdx,rdx
22A313F je near ptr 00000000022A33F5h
22A3145 mov r8,[6E0BC60h]
22A314C lea rcx,[rsp+0A8h]
22A3154 call 0000000003AE3690h
22A3159 movups xmm0,[rsp+0A8h]
22A3161 movups [rsp+0D0h],xmm0
22A3169 movups xmm1,[rsp+0B8h]
22A3171 movups [rsp+0E0h],xmm1
22A3179 movsd xmm0,qword ptr [rsp+0C8h]
22A3182 movsd qword ptr [rsp+0F0h],xmm0
22A318B mov [rsp+50h],r12
22A3190 lea rax,[rsp+0D0h]
22A3198 mov [rsp+58h],rax
22A319D nop dword ptr [rax]
22A31A0 mov rdx,[6E536D0h]
22A31A7 lea rcx,[rsp+0D0h]
22A31AF call 0000000003D595B0h
22A31B4 test al,al
22A31B6 je near ptr 00000000022A32F6h
22A31BC mov rax,[rsp+0E8h]
22A31C4 test rax,rax
22A31C7 je short 00000000022A31A0h
22A31C9 mov r15,[rsp+0E0h]
22A31D1 mov rdx,[rax+10h]
22A31D5 test rdx,rdx
22A31D8 je near ptr 00000000022A3412h
22A31DE mov r8,[6E0CEA0h]
22A31E5 lea rcx,[rsp+0A8h]
22A31ED call 0000000003AE3690h
22A31F2 movups xmm0,[rsp+0A8h]
22A31FA movups [rsp+70h],xmm0
22A31FF movups xmm1,[rsp+0B8h]
22A3207 movups [rsp+80h],xmm1
22A320F movsd xmm0,qword ptr [rsp+0C8h]
22A3218 movsd qword ptr [rsp+90h],xmm0
22A3221 mov [rsp+98h],r12
22A3229 lea rbx,[rsp+70h]
22A322E mov [rsp+0A0h],rbx
22A3236 nop word ptr [rax+rax]
22A3240 mov rdx,[6E54480h]
22A3247 lea rcx,[rsp+70h]
22A324C call 0000000003D595B0h
22A3251 test al,al
22A3253 je short 00000000022A32B0h
22A3255 movups xmm6,[rsp+80h]
22A325D mov rdi,[r14+40h]
22A3261 mov r9,[6E1CF38h]
22A3268 movq r8,xmm6
22A326D mov rdx,r15
22A3270 mov rcx,[6EA8108h]
22A3277 call 00000000001070F0h
22A327C mov rsi,rax
22A327F xor edx,edx
22A3281 psrldq xmm6,8
22A3286 movq rcx,xmm6
22A328B call 00000000028565D0h
22A3290 test rdi,rdi
22A3293 je near ptr 00000000022A3407h
22A3299 mov r9,[6F3CD08h]
22A32A0 mov r8,rax
22A32A3 mov rdx,rsi
22A32A6 mov rcx,rdi
22A32A9 call 00000000033B7D40h
22A32AE jmp short 00000000022A3240h
22A32B0 mov rdx,[6E54238h]
22A32B7 mov rcx,rbx
22A32BA call 00000000007FE7D0h
22A32BF jmp near ptr 00000000022A31A0h
22A32C4 mov rdx,[6E54238h]
22A32CB mov rcx,[rsp+0A0h]
22A32D3 call 00000000007FE7D0h
22A32D8 mov rcx,[rsp+98h]
22A32E0 test rcx,rcx
22A32E3 jne near ptr 00000000022A340Dh
22A32E9 xor r12d,r12d
22A32EC mov r14,[rsp+60h]
22A32F1 jmp near ptr 00000000022A31A0h
22A32F6 mov rdx,[6E53488h]
22A32FD mov rcx,[rsp+58h]
22A3302 call 00000000007FE7D0h
22A3307 jmp short 00000000022A332Dh
22A3309 mov rdx,[6E53488h]
22A3310 mov rcx,[rsp+58h]
22A3315 call 00000000007FE7D0h
22A331A mov rcx,[rsp+50h]
22A331F test rcx,rcx
22A3322 jne near ptr 00000000022A3418h
22A3328 mov r14,[rsp+60h]
22A332D xor r9d,r9d
22A3330 mov r8,[rsp+170h]
22A3338 mov rdx,r14
22A333B mov rcx,[rsp+140h]
22A3343 call 00000000022A7750h ; _SendMsgSpawnInteractive
22A3348 lea r11,[rsp+120h]
22A3350 mov rbx,[r11+28h]
22A3354 mov rsi,[r11+30h]
22A3358 mov rdi,[r11+38h]
22A335C movaps xmm6,[r11-10h]
22A3361 mov rsp,r11
22A3364 pop r15
22A3366 pop r14
22A3368 pop r12
22A336A ret
22A336B xor edx,edx
22A336D mov ecx,1302h
22A3372 call 00000000028467E0h
22A3377 mov r10,rax
22A337A test rax,rax
22A337D je short 00000000022A33F5h
22A337F movsd xmm0,qword ptr [rdi]
22A3383 movsd qword ptr [rsp+60h],xmm0
22A3389 mov ecx,[rdi+8]
22A338C mov [rsp+68h],ecx
22A3390 movsd xmm0,qword ptr [rsi]
22A3394 movsd qword ptr [rsp+50h],xmm0
22A339A mov ecx,[rsi+8]
22A339D mov [rsp+58h],ecx
22A33A1 xor r12d,r12d
22A33A4 mov [rsp+40h],r12
22A33A9 mov rax,[rsp+170h]
22A33B1 mov [rsp+38h],rax
22A33B6 mov eax,[rsp+168h]
22A33BD mov [rsp+30h],eax
22A33C1 mov rax,[rsp+160h]
22A33C9 mov [rsp+28h],rax
22A33CE lea rax,[rsp+60h]
22A33D3 mov [rsp+20h],rax
22A33D8 lea r9,[rsp+50h]
22A33DD mov r8,rbx
22A33E0 mov rdx,[rsp+140h]
22A33E8 mov rcx,r10
22A33EB call 000000000277BAB0h
22A33F0 jmp near ptr 00000000022A3348h
22A33F5 call 0000000000763330h
22A33FA nop
22A33FB call 0000000000763330h
22A3400 nop
22A3401 call 0000000000701080h
22A3406 nop
22A3407 call 0000000000763330h
22A340C nop
22A340D call 0000000000701080h
22A3412 call 0000000000763330h
22A3417 nop
22A3418 call 0000000000701080h
22A341D int 3
22A341E int 3
22A341F int 3
22A3420 mov [rsp+10h],rsi
22A3425 mov [rsp+18h],rdi
22A342A push rbp
22A342B push r14
22A342D push r15
22A342F mov rbp,rsp
22A3432 sub rsp,70h
22A3436 cmp byte ptr [724D960h],0
22A343D mov rdi,r9
22A3440 mov rsi,r8
22A3443 mov r14,rdx
22A3446 mov r15,rcx
22A3449 jne short 00000000022A348Eh
22A344B lea rcx,[6F49ED8h]
22A3452 call 00000000007631B0h
22A3457 lea rcx,[6EED058h]
22A345E call 00000000007631B0h
22A3463 lea rcx,[6EDC338h]
22A346A call 00000000007631B0h
22A346F lea rcx,[6EDC580h]
22A3476 call 00000000007631B0h
22A347B lea rcx,[6EED2A0h]
22A3482 call 00000000007631B0h
22A3487 mov byte ptr [724D960h],1
22A348E xor edx,edx
22A3490 mov [rsp+90h],rbx
22A3498 mov ecx,1223h
22A349D call 00000000028468F0h
22A34A2 test al,al
22A34A4 jne near ptr 00000000022A35F4h
22A34AA mov rcx,[6F49ED8h]
22A34B1 call 00000000006FACF0h
22A34B6 mov rbx,rax
22A34B9 test rax,rax
22A34BC je near ptr 00000000022A363Fh
22A34C2 xor edx,edx
22A34C4 mov rcx,rax
22A34C7 call 0000000001EA97D0h
22A34CC xor r8d,r8d
22A34CF mov rdx,r14
22A34D2 mov rcx,rbx
22A34D5 call 0000000001EA9C30h
22A34DA cmp byte ptr [rsi],0
22A34DD je short 00000000022A351Dh
22A34DF mov r8,[6EED2A0h]
22A34E6 lea rcx,[rbp-40h]
22A34EA mov rdx,rsi
22A34ED call 0000000003428900h
22A34F2 movsd xmm0,qword ptr [rbp-40h]
22A34F7 lea rcx,[rbp-30h]
22A34FB mov eax,[rbp-38h]
22A34FE xor edx,edx
22A3500 movsd qword ptr [rbp-30h],xmm0
22A3505 mov [rbp-28h],eax
22A3508 call 00000000022AD250h
22A350D lea rcx,[rbx+20h]
22A3511 mov [rbx+20h],rax
22A3515 mov rdx,rax
22A3518 call 0000000000762CD0h
22A351D cmp byte ptr [rdi],0
22A3520 je near ptr 00000000022A35C8h
22A3526 mov r8,[6EDC580h]
22A352D lea rcx,[rbp-10h]
22A3531 mov rdx,rdi
22A3534 call 0000000003428830h
22A3539 movups xmm0,[rbp-10h]
22A353D xor r8d,r8d
22A3540 lea rdx,[rbp-10h]
22A3544 lea rcx,[rbp-40h]
22A3548 movdqa [rbp-10h],xmm0
22A354D call 0000000005722410h
22A3552 movss xmm1,dword ptr [5A3BA34h]
22A355A movsd xmm0,qword ptr [rax]
22A355E movss xmm2,dword ptr [rax+8]
22A3563 movaps xmm3,xmm0
22A3566 shufps xmm3,xmm3,55h
22A356A movaps xmm4,xmm0
22A356D mulss xmm3,xmm1
22A3571 mulss xmm4,xmm1
22A3575 movsd qword ptr [rbp-30h],xmm0
22A357A mulss xmm2,xmm1
22A357E movaps xmm0,xmm4
22A3581 movss dword ptr [rbp-28h],xmm2
22A3586 unpcklps xmm0,xmm3
22A3589 lea rdx,[rbp-30h]
22A358D xor r8d,r8d
22A3590 movsd qword ptr [rbp-30h],xmm0
22A3595 lea rcx,[rbp-10h]
22A3599 call 0000000005722270h
22A359E movsd xmm0,qword ptr [rax]
22A35A2 lea rcx,[rbp-30h]
22A35A6 mov eax,[rax+8]
22A35A9 xor edx,edx
22A35AB movsd qword ptr [rbp-30h],xmm0
22A35B0 mov [rbp-28h],eax
22A35B3 call 00000000022AD250h
22A35B8 lea rcx,[rbx+28h]
22A35BC mov [rbx+28h],rax
22A35C0 mov rdx,rax
22A35C3 call 0000000000762CD0h
22A35C8 xor r8d,r8d
22A35CB mov rdx,rbx
22A35CE mov rcx,r15
22A35D1 call 0000000002860290h ; SendMsg
22A35D6 mov rbx,[rsp+90h]
22A35DE lea r11,[rsp+70h]
22A35E3 mov rsi,[r11+28h]
22A35E7 mov rdi,[r11+30h]
22A35EB mov rsp,r11
22A35EE pop r15
22A35F0 pop r14
22A35F2 pop rbp
22A35F3 ret
22A35F4 xor edx,edx
22A35F6 mov ecx,1223h
22A35FB call 00000000028467E0h
22A3600 test rax,rax
22A3603 je short 00000000022A363Fh
22A3605 movups xmm0,[rdi]
22A3608 mov ecx,[rdi+10h]
22A360B lea r9,[rbp-10h]
22A360F mov [rbp-20h],ecx
22A3612 mov r8,r14
22A3615 movaps [rbp-30h],xmm0
22A3619 lea rcx,[rbp-30h]
22A361D movups xmm0,[rsi]
22A3620 mov qword ptr [rsp+28h],0
22A3629 mov rdx,r15
22A362C mov [rsp+20h],rcx
22A3631 mov rcx,rax
22A3634 movaps [rbp-10h],xmm0
22A3638 call 0000000002777AD0h
22A363D jmp short 00000000022A35D6h
22A363F call 0000000000763330h
22A3644 int 3
22A3645 int 3
22A3646 int 3
22A3647 int 3
22A3648 int 3
22A3649 int 3
22A364A int 3
22A364B int 3
22A364C int 3
22A364D int 3
22A364E int 3
22A364F int 3
22A3650 mov [rsp+10h],rsi
22A3655 push rdi
22A3656 sub rsp,20h
22A365A cmp byte ptr [724D95Fh],0
22A3661 mov rdi,rdx
22A3664 mov rsi,rcx
22A3667 jne short 00000000022A367Ch
22A3669 lea rcx,[6F49ED8h]
22A3670 call 00000000007631B0h
22A3675 mov byte ptr [724D95Fh],1
22A367C xor edx,edx
22A367E mov [rsp+30h],rbx
22A3683 mov ecx,1222h
22A3688 call 00000000028468F0h
22A368D test al,al
22A368F jne short 00000000022A36DAh
22A3691 mov rcx,[6F49ED8h]
22A3698 call 00000000006FACF0h
22A369D mov rbx,rax
22A36A0 test rax,rax
22A36A3 je short 00000000022A370Bh
22A36A5 xor edx,edx
22A36A7 mov rcx,rax
22A36AA call 0000000001EA97D0h
22A36AF xor r8d,r8d
22A36B2 mov rdx,rdi
22A36B5 mov rcx,rbx
22A36B8 call 0000000001EA9C30h
22A36BD xor r8d,r8d
22A36C0 mov rdx,rbx
22A36C3 mov rcx,rsi
22A36C6 mov rbx,[rsp+30h]
22A36CB mov rsi,[rsp+38h]
22A36D0 add rsp,20h
22A36D4 pop rdi
22A36D5 jmp near ptr 0000000002860290h ; SendMsg
22A36DA xor edx,edx
22A36DC mov ecx,1222h
22A36E1 call 00000000028467E0h
22A36E6 test rax,rax
22A36E9 je short 00000000022A370Bh
22A36EB xor r9d,r9d
22A36EE mov r8,rdi
22A36F1 mov rdx,rsi
22A36F4 mov rcx,rax
22A36F7 mov rbx,[rsp+30h]
22A36FC mov rsi,[rsp+38h]
22A3701 add rsp,20h
22A3705 pop rdi
22A3706 jmp near ptr 00000000012FB340h
22A370B call 0000000000763330h
22A3710 int 3
22A3711 int 3
22A3712 int 3
22A3713 int 3
22A3714 int 3
FUNCTION DestroyEntity 229F860
229F860 mov [rsp+8],rbx
229F865 mov [rsp+10h],rsi
229F86A mov [rsp+18h],rdi
229F86F mov [rsp+20h],r14
229F874 push r15
229F876 sub rsp,0D0h
229F87D mov edi,r9d
229F880 mov r15,r8
229F883 mov rbx,rdx
229F886 mov rsi,rcx
229F889 cmp byte ptr [724D9A0h],0
229F890 jne near ptr 000000000229F92Dh
229F896 lea rcx,[6F540C0h]
229F89D call 00000000007631B0h
229F8A2 lea rcx,[6E97108h]
229F8A9 call 00000000007631B0h
229F8AE lea rcx,[6E97350h]
229F8B5 call 00000000007631B0h
229F8BA lea rcx,[6E97598h]
229F8C1 call 00000000007631B0h
229F8C6 lea rcx,[6EA3CC8h]
229F8CD call 00000000007631B0h
229F8D2 lea rcx,[6F3D6C8h]
229F8D9 call 00000000007631B0h
229F8DE lea rcx,[6EDD248h]
229F8E5 call 00000000007631B0h
229F8EA lea rcx,[6EA2CE0h]
229F8F1 call 00000000007631B0h
229F8F6 lea rcx,[6EA3848h]
229F8FD call 00000000007631B0h
229F902 lea rcx,[6E882A8h]
229F909 call 00000000007631B0h
229F90E lea rcx,[6E884F0h]
229F915 call 00000000007631B0h
229F91A lea rcx,[6ECD918h]
229F921 call 00000000007631B0h
229F926 mov byte ptr [724D9A0h],1
229F92D xorps xmm0,xmm0
229F930 xor eax,eax
229F932 movups [rsp+60h],xmm0
229F937 movups [rsp+70h],xmm0
229F93C mov [rsp+80h],rax
229F944 movups [rsp+88h],xmm0
229F94C mov [rsp+98h],rax
229F954 xor edx,edx
229F956 mov ecx,643h
229F95B call 00000000028468F0h
229F960 test al,al
229F962 jne near ptr 000000000229FC15h
229F968 mov rcx,[6ECD918h]
229F96F call 00000000006FACF0h
229F974 mov r14,rax
229F977 test rax,rax
229F97A je near ptr 000000000229FC53h
229F980 xor edx,edx
229F982 mov rcx,rax
229F985 call 00000000007FE7D0h
229F98A mov [rsp+50h],r14
229F98F mov rdx,[rsp+100h]
229F997 mov [r14+10h],rdx
229F99B lea rcx,[r14+10h]
229F99F call 0000000000762CD0h
229F9A4 mov rcx,[6F540C0h]
229F9AB call 00000000006FACF0h
229F9B0 mov rsi,rax
229F9B3 test rax,rax
229F9B6 je near ptr 000000000229FC53h
229F9BC xor edx,edx
229F9BE mov rcx,rax
229F9C1 call 0000000001EE7740h
229F9C6 mov [rsp+58h],rsi
229F9CB xor r8d,r8d
229F9CE mov rdx,r15
229F9D1 mov rcx,rsi
229F9D4 call 0000000001EE7C30h
229F9D9 mov [rsi+28h],edi
229F9DC mov rcx,[rsi+20h]
229F9E0 test rcx,rcx
229F9E3 je near ptr 000000000229FC53h
229F9E9 mov rdx,[6EA3848h]
229F9F0 call 0000000003631B70h
229F9F5 test rbx,rbx
229F9F8 je near ptr 000000000229FAF5h
229F9FE mov r8,[6F3D6C8h]
229FA05 mov rdx,rbx
229FA08 lea rcx,[rsp+0A8h]
229FA10 call 000000000325C450h
229FA15 movups xmm0,[rsp+0A8h]
229FA1D movups [rsp+60h],xmm0
229FA22 movups xmm1,[rsp+0B8h]
229FA2A movups [rsp+70h],xmm1
229FA2F movsd xmm0,qword ptr [rsp+0C8h]
229FA38 movsd qword ptr [rsp+80h],xmm0
229FA41 mov qword ptr [rsp+40h],0
229FA4A lea rbx,[rsp+60h]
229FA4F mov [rsp+48h],rbx
229FA54 mov rdx,[6E97350h]
229FA5B lea rcx,[rsp+60h]
229FA60 call 0000000003D19650h
229FA65 test al,al
229FA67 je short 000000000229FABBh
229FA69 movups xmm0,[rsp+70h]
229FA6E movups [rsp+88h],xmm0
229FA76 movsd xmm1,qword ptr [rsp+80h]
229FA7F movsd qword ptr [rsp+98h],xmm1
229FA88 mov rdi,[rsi+20h]
229FA8C xor r8d,r8d
229FA8F mov dl,1
229FA91 lea rcx,[rsp+88h]
229FA99 call 00000000027091C0h ; GetLogicId
229FA9E test rdi,rdi
229FAA1 je near ptr 000000000229FC59h
229FAA7 mov r8,[6EA2CE0h]
229FAAE mov rdx,rax
229FAB1 mov rcx,rdi
229FAB4 call 0000000003636A60h
229FAB9 jmp short 000000000229FA54h
229FABB mov rdx,[6E97108h]
229FAC2 mov rcx,rbx
229FAC5 call 00000000007FE7D0h
229FACA jmp short 000000000229FAF5h
229FACC mov rdx,[6E97108h]
229FAD3 mov rcx,[rsp+48h]
229FAD8 call 00000000007FE7D0h
229FADD mov rcx,[rsp+40h]
229FAE2 test rcx,rcx
229FAE5 jne near ptr 000000000229FC5Fh
229FAEB mov r14,[rsp+50h]
229FAF0 mov rsi,[rsp+58h]
229FAF5 mov rax,[6EA3CC8h]
229FAFC mov rax,[rax+20h]
229FB00 test byte ptr [rax+132h],1
229FB07 jne short 000000000229FB11h
229FB09 mov rcx,rax
229FB0C call 00000000006E70D0h
229FB11 mov rax,[rax+0C0h]
229FB18 mov rax,[rax]
229FB1B test byte ptr [rax+132h],1
229FB22 jne short 000000000229FB2Ch
229FB24 mov rcx,rax
229FB27 call 00000000006E70D0h
229FB2C mov rax,[rax+0B8h]
229FB33 mov rcx,[rax]
229FB36 test rcx,rcx
229FB39 je near ptr 000000000229FC53h
229FB3F mov rcx,[rcx+38h]
229FB43 test rcx,rcx
229FB46 je near ptr 000000000229FC53h
229FB4C mov r8,[rcx]
229FB4F mov rax,[r8+178h]
229FB56 mov r8,[r8+180h]
229FB5D mov rdx,rsi
229FB60 call rax
229FB62 mov rdi,rax
229FB65 cmp qword ptr [r14+10h],0
229FB6A je near ptr 000000000229FBF7h
229FB70 mov rcx,[6EDD248h]
229FB77 call 00000000006FACF0h
229FB7C mov rbx,rax
229FB7F test rax,rax
229FB82 je near ptr 000000000229FC53h
229FB88 xor r9d,r9d
229FB8B mov r8,[6E882A8h]
229FB92 mov rdx,r14
229FB95 mov rcx,rax
229FB98 call 00000000007CD9E0h
229FB9D test rdi,rdi
229FBA0 je near ptr 000000000229FC53h
229FBA6 xor r9d,r9d
229FBA9 mov r8,rbx
229FBAC lea edx,[r9+20h]
229FBB0 mov rcx,rdi
229FBB3 call 000000000459AEC0h
229FBB8 mov rcx,[6EDD248h]
229FBBF call 00000000006FACF0h
229FBC4 mov rbx,rax
229FBC7 test rax,rax
229FBCA je near ptr 000000000229FC53h
229FBD0 xor r9d,r9d
229FBD3 mov r8,[6E884F0h]
229FBDA mov rdx,r14
229FBDD mov rcx,rax
229FBE0 call 00000000007CD9E0h
229FBE5 xor r9d,r9d
229FBE8 mov r8,rbx
229FBEB lea edx,[r9+16h]
229FBEF mov rcx,rdi
229FBF2 call 000000000459AEC0h
229FBF7 lea r11,[rsp+0D0h]
229FBFF mov rbx,[r11+10h]
229FC03 mov rsi,[r11+18h]
229FC07 mov rdi,[r11+20h]
229FC0B mov r14,[r11+28h]
229FC0F mov rsp,r11
229FC12 pop r15
229FC14 ret
229FC15 xor edx,edx
229FC17 mov ecx,643h
229FC1C call 00000000028467E0h
229FC21 test rax,rax
229FC24 je short 000000000229FC53h
229FC26 mov qword ptr [rsp+30h],0
229FC2F mov rcx,[rsp+100h]
229FC37 mov [rsp+28h],rcx
229FC3C mov [rsp+20h],edi
229FC40 mov r9,r15
229FC43 mov r8,rbx
229FC46 mov rdx,rsi
229FC49 mov rcx,rax
229FC4C call 00000000027AEA70h
229FC51 jmp short 000000000229FBF7h
229FC53 call 0000000000763330h
229FC58 nop
229FC59 call 0000000000763330h
229FC5E nop
229FC5F call 0000000000701080h
229FC64 int 3
229FC65 int 3
229FC66 int 3
229FC67 int 3
229FC68 int 3
229FC69 int 3
229FC6A int 3
229FC6B int 3
229FC6C int 3
229FC6D int 3
229FC6E int 3
229FC6F int 3
229FC70 mov [rsp+8],rbx
229FC75 mov [rsp+10h],rbp
229FC7A mov [rsp+18h],rsi
229FC7F push rdi
229FC80 sub rsp,80h
229FC87 mov rsi,rdx
229FC8A mov rbp,rcx
229FC8D xor edx,edx
229FC8F mov ecx,1316h
229FC94 mov ebx,r9d
229FC97 mov rdi,r8
229FC9A call 00000000028468F0h
229FC9F test al,al
229FCA1 jne short 000000000229FD1Ah
229FCA3 xorps xmm0,xmm0
229FCA6 lea rcx,[rsp+40h]
229FCAB xor eax,eax
229FCAD xor r8d,r8d
229FCB0 mov rdx,rsi
229FCB3 mov [rsp+50h],rax
229FCB8 movups [rsp+40h],xmm0
229FCBD call 0000000002709400h ; .ctor
229FCC2 movups xmm0,[rsp+40h]
229FCC7 lea rdx,[rsp+60h]
229FCCC mov rax,[rsp+0B0h]
229FCD4 movsd xmm1,qword ptr [rsp+50h]
229FCDA mov r9d,ebx
229FCDD mov qword ptr [rsp+28h],0
229FCE6 mov r8,rdi
229FCE9 mov rcx,rbp
229FCEC movaps [rsp+60h],xmm0
229FCF1 movsd qword ptr [rsp+70h],xmm1
229FCF7 mov [rsp+20h],rax
229FCFC call 000000000229F640h ; DestroyEntity
229FD01 lea r11,[rsp+80h]
229FD09 mov rbx,[r11+10h]
229FD0D mov rbp,[r11+18h]
229FD11 mov rsi,[r11+20h]
229FD15 mov rsp,r11
229FD18 pop rdi
229FD19 ret
229FD1A xor edx,edx
229FD1C mov ecx,1316h
229FD21 call 00000000028467E0h
229FD26 test rax,rax
229FD29 je short 000000000229FD58h
229FD2B mov rcx,[rsp+0B0h]
229FD33 mov r9,rdi
229FD36 mov qword ptr [rsp+30h],0
229FD3F mov r8,rsi
229FD42 mov [rsp+28h],rcx
229FD47 mov rdx,rbp
229FD4A mov rcx,rax
229FD4D mov [rsp+20h],ebx
229FD51 call 000000000277BC60h
229FD56 jmp short 000000000229FD01h
229FD58 call 0000000000763330h
229FD5D int 3
229FD5E int 3
229FD5F int 3
229FD60 mov [rsp+10h],rbp
229FD65 mov [rsp+18h],rsi
229FD6A push rdi
229FD6B sub rsp,30h
229FD6F cmp byte ptr [724D992h],0
229FD76 mov rsi,r8
229FD79 mov rdi,rdx
229FD7C mov rbp,rcx
229FD7F jne short 000000000229FDA0h
229FD81 lea rcx,[6F45928h]
229FD88 call 00000000007631B0h
229FD8D lea rcx,[6F54540h]
229FD94 call 00000000007631B0h
229FD99 mov byte ptr [724D992h],1
229FDA0 xor edx,edx
229FDA2 mov [rsp+40h],rbx
229FDA7 mov ecx,946h
229FDAC call 00000000028468F0h
229FDB1 test al,al
229FDB3 jne near ptr 000000000229FE48h
229FDB9 mov rcx,[6F54540h]
229FDC0 call 00000000006FACF0h
229FDC5 mov rbx,rax
229FDC8 test rax,rax
229FDCB je near ptr 000000000229FE75h
229FDD1 xor edx,edx
229FDD3 mov rcx,rax
229FDD6 call 00000000007CCEB0h ; .ctor
229FDDB mov [rbx+18h],rdi
229FDDF mov dword ptr [rbx+20h],2
229FDE6 mov rcx,[6F45928h]
229FDED call 00000000006FACF0h
229FDF2 mov rdi,rax
229FDF5 test rax,rax
229FDF8 je short 000000000229FE75h
229FDFA xor edx,edx
229FDFC mov rcx,rax
229FDFF call 00000000007CCEB0h ; .ctor
229FE04 xor r8d,r8d
229FE07 mov rdx,rdi
229FE0A mov rcx,rbx
229FE0D call 0000000001DC9E80h
229FE12 xor edx,edx
229FE14 mov rcx,rbx
229FE17 call 0000000001EFD660h
229FE1C test rax,rax
229FE1F je short 000000000229FE75h
229FE21 xor r8d,r8d
229FE24 mov [rax+18h],rsi
229FE28 mov rdx,rbx
229FE2B mov rcx,rbp
229FE2E call 0000000002860290h ; SendMsg
229FE33 mov rbx,[rsp+40h]
229FE38 mov rbp,[rsp+48h]
229FE3D mov rsi,[rsp+50h]
229FE42 add rsp,30h
229FE46 pop rdi
229FE47 ret
229FE48 xor edx,edx
229FE4A mov ecx,946h
229FE4F call 00000000028467E0h
229FE54 test rax,rax
229FE57 je short 000000000229FE75h
229FE59 mov r9,rsi
229FE5C mov qword ptr [rsp+20h],0
229FE65 mov r8,rdi
229FE68 mov rdx,rbp
229FE6B mov rcx,rax
229FE6E call 000000000276DE20h
229FE73 jmp short 000000000229FE33h
229FE75 call 0000000000763330h
229FE7A int 3
229FE7B int 3
229FE7C int 3
229FE7D int 3
229FE7E int 3
229FE7F int 3
229FE80 mov [rsp+10h],rsi
229FE85 push rdi
229FE86 sub rsp,20h
229FE8A cmp byte ptr [724D993h],0
229FE91 mov rdi,rdx
229FE94 mov rsi,rcx
229FE97 jne short 000000000229FEB8h
229FE99 lea rcx,[6F45B60h]
229FEA0 call 00000000007631B0h
229FEA5 lea rcx,[6F54540h]
229FEAC call 00000000007631B0h
229FEB1 mov byte ptr [724D993h],1
229FEB8 xor edx,edx
229FEBA mov [rsp+30h],rbx
229FEBF mov ecx,7C7h
229FEC4 call 00000000028468F0h
229FEC9 test al,al
229FECB jne short 000000000229FF43h
229FECD mov rcx,[6F54540h]
229FED4 call 00000000006FACF0h
229FED9 mov rbx,rax
229FEDC test rax,rax
229FEDF je near ptr 000000000229FF74h
229FEE5 xor edx,edx
229FEE7 mov rcx,rax
229FEEA call 00000000007CCEB0h ; .ctor
229FEEF mov [rbx+18h],rdi
229FEF3 mov dword ptr [rbx+20h],1
229FEFA mov rcx,[6F45B60h]
229FF01 call 00000000006FACF0h
229FF06 mov rdi,rax
229FF09 test rax,rax
229FF0C je short 000000000229FF74h
229FF0E xor edx,edx
229FF10 mov rcx,rax
229FF13 call 00000000007CCEB0h ; .ctor
229FF18 xor r8d,r8d
229FF1B mov rdx,rdi
229FF1E mov rcx,rbx
229FF21 call 0000000001EFDBC0h
229FF26 xor r8d,r8d
229FF29 mov rdx,rbx
229FF2C mov rcx,rsi
229FF2F mov rbx,[rsp+30h]
229FF34 mov rsi,[rsp+38h]
229FF39 add rsp,20h
229FF3D pop rdi
229FF3E jmp near ptr 0000000002860290h ; SendMsg
229FF43 xor edx,edx
229FF45 mov ecx,7C7h
229FF4A call 00000000028467E0h
229FF4F test rax,rax
229FF52 je short 000000000229FF74h
229FF54 xor r9d,r9d
229FF57 mov r8,rdi
229FF5A mov rdx,rsi
229FF5D mov rcx,rax
229FF60 mov rbx,[rsp+30h]
229FF65 mov rsi,[rsp+38h]
229FF6A add rsp,20h
229FF6E pop rdi
229FF6F jmp near ptr 0000000001D9F790h
229FF74 call 0000000000763330h
229FF79 int 3
229FF7A int 3
229FF7B int 3
229FF7C int 3
229FF7D int 3
229FF7E int 3
229FF7F int 3
229FF80 push rbx
229FF82 sub rsp,20h
229FF86 cmp byte ptr [724D95Dh],0
229FF8D mov rbx,rcx
229FF90 jne short 000000000229FFBDh
229FF92 lea rcx,[6E58E40h]
229FF99 call 00000000007631B0h
229FF9E lea rcx,[6E582D8h]
229FFA5 call 00000000007631B0h
229FFAA lea rcx,[6E57770h]
229FFB1 call 00000000007631B0h
229FFB6 mov byte ptr [724D95Dh],1
229FFBD xor edx,edx
229FFBF mov ecx,121Eh
229FFC4 call 00000000028468F0h
229FFC9 xor edx,edx
229FFCB test al,al
229FFCD jne near ptr 00000000022A0068h
229FFD3 mov rcx,rbx
229FFD6 call 00000000028601A0h ; OnInit
229FFDB mov rcx,[rbx+38h]
229FFDF test rcx,rcx
229FFE2 je near ptr 00000000022A008Ah
229FFE8 mov r8d,[rcx+18h]
229FFEC inc dword ptr [rcx+1Ch]
229FFEF mov dword ptr [rcx+18h],0
229FFF6 test r8d,r8d
229FFF9 jle short 00000000022A0009h
229FFFB mov rcx,[rcx+10h]
229FFFF xor r9d,r9d
22A0002 xor edx,edx
22A0004 call 00000000044EFED0h
22A0009 mov rcx,[rbx+40h]
22A000D test rcx,rcx
22A0010 je short 00000000022A008Ah
22A0012 mov r8d,[rcx+18h]
22A0016 inc dword ptr [rcx+1Ch]
22A0019 mov dword ptr [rcx+18h],0
22A0020 test r8d,r8d
22A0023 jle short 00000000022A0033h
22A0025 mov rcx,[rcx+10h]
22A0029 xor r9d,r9d
22A002C xor edx,edx
22A002E call 00000000044EFED0h
22A0033 mov rcx,[rbx+48h]
22A0037 test rcx,rcx
22A003A je short 00000000022A008Ah
22A003C mov r8d,[rcx+18h]
22A0040 inc dword ptr [rcx+1Ch]
22A0043 mov dword ptr [rcx+18h],0
22A004A test r8d,r8d
22A004D jle short 00000000022A0062h
22A004F mov rcx,[rcx+10h]
22A0053 xor r9d,r9d
22A0056 xor edx,edx
22A0058 add rsp,20h
22A005C pop rbx
22A005D jmp near ptr 00000000044EFED0h
22A0062 add rsp,20h
22A0066 pop rbx
22A0067 ret
22A0068 mov ecx,121Eh
22A006D call 00000000028467E0h
22A0072 test rax,rax
22A0075 je short 00000000022A008Ah
22A0077 xor r8d,r8d
22A007A mov rdx,rbx
22A007D mov rcx,rax
22A0080 add rsp,20h
22A0084 pop rbx
22A0085 jmp near ptr 00000000012EFA00h
22A008A call 0000000000763330h
22A008F int 3
22A0090 mov [rsp+10h],rsi
22A0095 push rdi
22A0096 sub rsp,20h
22A009A cmp byte ptr [724D95Eh],0
22A00A1 mov rsi,rdx
22A00A4 mov rdi,rcx
22A00A7 jne short 00000000022A00BCh
22A00A9 lea rcx,[6F55080h]
22A00B0 call 00000000007631B0h
22A00B5 mov byte ptr [724D95Eh],1
22A00BC xor edx,edx
22A00BE mov [rsp+30h],rbx
22A00C3 mov ecx,121Fh
22A00C8 call 00000000028468F0h
22A00CD test al,al
22A00CF jne short 00000000022A0139h
22A00D1 mov rcx,[6F55080h]
22A00D8 call 00000000006FACF0h
22A00DD mov rbx,rax
22A00E0 test rax,rax
22A00E3 je near ptr 00000000022A016Ah
22A00E9 xor edx,edx
22A00EB mov rcx,rax
22A00EE call 0000000001ED1630h
22A00F3 xor r8d,r8d
22A00F6 mov rdx,rsi
22A00F9 mov rcx,rbx
22A00FC call 0000000001ED19A0h
22A0101 xor r8d,r8d
22A0104 mov rdx,rbx
22A0107 mov rcx,rdi
22A010A call 0000000002860290h ; SendMsg
22A010F lea rcx,[rdi+18h]
22A0113 mov qword ptr [rdi+18h],0
22A011B xor edx,edx
22A011D call 0000000000762CD0h
22A0122 xorps xmm0,xmm0
22A0125 movups [rdi+20h],xmm0
22A0129 mov rbx,[rsp+30h]
22A012E mov rsi,[rsp+38h]
22A0133 add rsp,20h
22A0137 pop rdi
22A0138 ret
22A0139 xor edx,edx
22A013B mov ecx,121Fh
22A0140 call 00000000028467E0h
22A0145 test rax,rax
22A0148 je short 00000000022A016Ah
22A014A xor r9d,r9d
22A014D mov r8,rsi
22A0150 mov rdx,rdi
22A0153 mov rcx,rax
22A0156 mov rbx,[rsp+30h]
22A015B mov rsi,[rsp+38h]
22A0160 add rsp,20h
22A0164 pop rdi
22A0165 jmp near ptr 00000000012FB340h
22A016A call 0000000000763330h
22A016F int 3
22A0170 mov [rsp+8],rbx
22A0175 mov [rsp+10h],rbp
22A017A mov [rsp+18h],rsi
22A017F push rdi
22A0180 sub rsp,70h
22A0184 mov rsi,rdx
22A0187 mov rbp,rcx
22A018A xor edx,edx
22A018C mov ecx,1317h
22A0191 mov rbx,r9
22A0194 mov rdi,r8
22A0197 call 00000000028468F0h
22A019C test al,al
22A019E jne short 00000000022A0207h
22A01A0 xorps xmm0,xmm0
22A01A3 lea rcx,[rsp+30h]
22A01A8 xor eax,eax
22A01AA xor r8d,r8d
22A01AD mov rdx,rsi
22A01B0 mov [rsp+40h],rax
22A01B5 movups [rsp+30h],xmm0
22A01BA call 0000000002709400h ; .ctor
22A01BF movups xmm0,[rsp+30h]
22A01C4 lea rdx,[rsp+50h]
22A01C9 mov r9,rbx
22A01CC movsd xmm1,qword ptr [rsp+40h]
22A01D2 mov r8,rdi
22A01D5 mov rcx,rbp
22A01D8 movaps [rsp+50h],xmm0
22A01DD movsd qword ptr [rsp+60h],xmm1
22A01E3 mov qword ptr [rsp+20h],0
22A01EC call 00000000022A05E0h ; ResetEntity
22A01F1 lea r11,[rsp+70h]
22A01F6 mov rbx,[r11+10h]
22A01FA mov rbp,[r11+18h]
22A01FE mov rsi,[r11+20h]
22A0202 mov rsp,r11
22A0205 pop rdi
22A0206 ret
22A0207 xor edx,edx
22A0209 mov ecx,1317h
22A020E call 00000000028467E0h
22A0213 test rax,rax
22A0216 je short 00000000022A0239h
22A0218 mov qword ptr [rsp+28h],0
22A0221 mov r9,rdi
22A0224 mov r8,rsi
22A0227 mov [rsp+20h],rbx
22A022C mov rdx,rbp
22A022F mov rcx,rax
22A0232 call 000000000276DF20h
22A0237 jmp short 00000000022A01F1h
22A0239 call 0000000000763330h
22A023E int 3
22A023F int 3
22A0240 mov [rsp+8],rbx
22A0245 mov [rsp+10h],rsi
22A024A mov [rsp+18h],rdi
22A024F mov [rsp+20h],r14
22A0254 push r15
22A0256 sub rsp,0C0h
22A025D mov rdi,r9
22A0260 mov r15,r8
22A0263 mov rbx,rdx
22A0266 mov rsi,rcx
22A0269 cmp byte ptr [724D9A2h],0
22A0270 jne near ptr 00000000022A0301h
22A0276 lea rcx,[6F56040h]
22A027D call 00000000007631B0h
22A0282 lea rcx,[6E97108h]
22A0289 call 00000000007631B0h
22A028E lea rcx,[6E97350h]
22A0295 call 00000000007631B0h
22A029A lea rcx,[6E97598h]
22A02A1 call 00000000007631B0h
22A02A6 lea rcx,[6EA3CC8h]
22A02AD call 00000000007631B0h
22A02B2 lea rcx,[6F3D6C8h]
22A02B9 call 00000000007631B0h
22A02BE lea rcx,[6EDD248h]
22A02C5 call 00000000007631B0h
22A02CA lea rcx,[6EA2CE0h]
22A02D1 call 00000000007631B0h
22A02D6 lea rcx,[6EA3848h]
22A02DD call 00000000007631B0h
22A02E2 lea rcx,[6E88738h]
22A02E9 call 00000000007631B0h
22A02EE lea rcx,[6ECDB60h]
22A02F5 call 00000000007631B0h
22A02FA mov byte ptr [724D9A2h],1
22A0301 xorps xmm0,xmm0
22A0304 xor eax,eax
22A0306 movups [rsp+50h],xmm0
22A030B movups [rsp+60h],xmm0
22A0310 mov [rsp+70h],rax
22A0315 movups [rsp+78h],xmm0
22A031A mov [rsp+88h],rax
22A0322 xor edx,edx
22A0324 mov ecx,1319h
22A0329 call 00000000028468F0h
22A032E test al,al
22A0330 jne near ptr 00000000022A058Dh
22A0336 mov rcx,[6ECDB60h]
22A033D call 00000000006FACF0h
22A0342 mov r14,rax
22A0345 test rax,rax
22A0348 je near ptr 00000000022A05BFh
22A034E xor edx,edx
22A0350 mov rcx,rax
22A0353 call 00000000007FE7D0h
22A0358 mov [rsp+40h],r14
22A035D mov [r14+10h],rdi
22A0361 lea rcx,[r14+10h]
22A0365 mov rdx,rdi
22A0368 call 0000000000762CD0h
22A036D mov rcx,[6F56040h]
22A0374 call 00000000006FACF0h
22A0379 mov rsi,rax
22A037C test rax,rax
22A037F je near ptr 00000000022A05BFh
22A0385 xor edx,edx
22A0387 mov rcx,rax
22A038A call 0000000001ED2060h
22A038F mov [rsp+48h],rsi
22A0394 xor r8d,r8d
22A0397 mov rdx,r15
22A039A mov rcx,rsi
22A039D call 0000000001ED2510h
22A03A2 mov rcx,[rsi+20h]
22A03A6 test rcx,rcx
22A03A9 je near ptr 00000000022A05BFh
22A03AF mov rdx,[6EA3848h]
22A03B6 call 0000000003631B70h
22A03BB test rbx,rbx
22A03BE je near ptr 00000000022A04B8h
22A03C4 mov r8,[6F3D6C8h]
22A03CB mov rdx,rbx
22A03CE lea rcx,[rsp+98h]
22A03D6 call 000000000325C450h
22A03DB movups xmm0,[rsp+98h]
22A03E3 movups [rsp+50h],xmm0
22A03E8 movups xmm1,[rsp+0A8h]
22A03F0 movups [rsp+60h],xmm1
22A03F5 movsd xmm0,qword ptr [rsp+0B8h]
22A03FE movsd qword ptr [rsp+70h],xmm0
22A0404 mov qword ptr [rsp+30h],0
22A040D lea rbx,[rsp+50h]
22A0412 mov [rsp+38h],rbx
22A0417 nop word ptr [rax+rax]
22A0420 mov rdx,[6E97350h]
22A0427 lea rcx,[rsp+50h]
22A042C call 0000000003D19650h
22A0431 test al,al
22A0433 je short 00000000022A047Eh
22A0435 movups xmm0,[rsp+60h]
22A043A movups [rsp+78h],xmm0
22A043F movsd xmm1,qword ptr [rsp+70h]
22A0445 movsd qword ptr [rsp+88h],xmm1
22A044E mov rdi,[rsi+20h]
22A0452 xor r8d,r8d
22A0455 mov dl,1
22A0457 lea rcx,[rsp+78h]
22A045C call 00000000027091C0h ; GetLogicId
22A0461 test rdi,rdi
22A0464 je near ptr 00000000022A05C5h
22A046A mov r8,[6EA2CE0h]
22A0471 mov rdx,rax
22A0474 mov rcx,rdi
22A0477 call 0000000003636A60h
22A047C jmp short 00000000022A0420h
22A047E mov rdx,[6E97108h]
22A0485 mov rcx,rbx
22A0488 call 00000000007FE7D0h
22A048D jmp short 00000000022A04B8h
22A048F mov rdx,[6E97108h]
22A0496 mov rcx,[rsp+38h]
22A049B call 00000000007FE7D0h
22A04A0 mov rcx,[rsp+30h]
22A04A5 test rcx,rcx
22A04A8 jne near ptr 00000000022A05CBh
22A04AE mov r14,[rsp+40h]
22A04B3 mov rsi,[rsp+48h]
22A04B8 mov rax,[6EA3CC8h]
22A04BF mov rax,[rax+20h]
22A04C3 test byte ptr [rax+132h],1
22A04CA jne short 00000000022A04D4h
22A04CC mov rcx,rax
22A04CF call 00000000006E70D0h
22A04D4 mov rax,[rax+0C0h]
22A04DB mov rax,[rax]
22A04DE test byte ptr [rax+132h],1
22A04E5 jne short 00000000022A04EFh
22A04E7 mov rcx,rax
22A04EA call 00000000006E70D0h
22A04EF mov rax,[rax+0B8h]
22A04F6 mov rcx,[rax]
22A04F9 test rcx,rcx
22A04FC je near ptr 00000000022A05BFh
22A0502 mov rcx,[rcx+38h]
22A0506 test rcx,rcx
22A0509 je near ptr 00000000022A05BFh
22A050F mov r8,[rcx]
22A0512 mov rax,[r8+178h]
22A0519 mov r8,[r8+180h]
22A0520 mov rdx,rsi
22A0523 call rax
22A0525 mov rdi,rax
22A0528 cmp qword ptr [r14+10h],0
22A052D je short 00000000022A056Fh
22A052F mov rcx,[6EDD248h]
22A0536 call 00000000006FACF0h
22A053B mov rbx,rax
22A053E test rax,rax
22A0541 je short 00000000022A05BFh
22A0543 xor r9d,r9d
22A0546 mov r8,[6E88738h]
22A054D mov rdx,r14
22A0550 mov rcx,rax
22A0553 call 00000000007CD9E0h
22A0558 test rdi,rdi
22A055B je short 00000000022A05BFh
22A055D xor r9d,r9d
22A0560 mov r8,rbx
22A0563 lea edx,[r9+32h]
22A0567 mov rcx,rdi
22A056A call 000000000459AEC0h
22A056F lea r11,[rsp+0C0h]
22A0577 mov rbx,[r11+10h]
22A057B mov rsi,[r11+18h]
22A057F mov rdi,[r11+20h]
22A0583 mov r14,[r11+28h]
22A0587 mov rsp,r11
22A058A pop r15
22A058C ret
22A058D xor edx,edx
22A058F mov ecx,1319h
22A0594 call 00000000028467E0h
22A0599 test rax,rax
22A059C je short 00000000022A05BFh
22A059E mov qword ptr [rsp+28h],0
22A05A7 mov [rsp+20h],rdi
22A05AC mov r9,r15
22A05AF mov r8,rbx
22A05B2 mov rdx,rsi
22A05B5 mov rcx,rax
22A05B8 call 00000000012FAFB0h
22A05BD jmp short 00000000022A056Fh
22A05BF call 0000000000763330h
22A05C4 nop
22A05C5 call 0000000000763330h
22A05CA nop
22A05CB call 0000000000701080h
22A05D0 int 3
22A05D1 int 3
22A05D2 int 3
22A05D3 int 3
22A05D4 int 3
22A05D5 int 3
22A05D6 int 3
22A05D7 int 3
22A05D8 int 3
22A05D9 int 3
22A05DA int 3
22A05DB int 3
22A05DC int 3
22A05DD int 3
22A05DE int 3
22A05DF int 3
22A05E0 mov [rsp+8],rbp
22A05E5 mov [rsp+10h],rsi
22A05EA mov [rsp+18h],rdi
22A05EF push r14
22A05F1 sub rsp,50h
22A05F5 cmp byte ptr [724D9A1h],0
22A05FC mov rsi,r9
22A05FF mov rbp,r8
22A0602 mov rdi,rdx
22A0605 mov r14,rcx
22A0608 jne short 00000000022A0635h
22A060A lea rcx,[6F0D6C0h]
22A0611 call 00000000007631B0h
22A0616 lea rcx,[6F3CDC8h]
22A061D call 00000000007631B0h
22A0622 lea rcx,[6F3D248h]
22A0629 call 00000000007631B0h
22A062E mov byte ptr [724D9A1h],1
22A0635 xor edx,edx
22A0637 mov ecx,1318h
22A063C call 00000000028468F0h
22A0641 test al,al
22A0643 jne near ptr 00000000022A0785h
22A0649 mov rax,[6F0D6C0h]
22A0650 cmp dword ptr [rax+0E0h],0
22A0657 jne short 00000000022A0668h
22A0659 mov rcx,rax
22A065C call 00000000006E3490h
22A0661 mov rax,[6F0D6C0h]
22A0668 mov rax,[rax+0B8h]
22A066F mov rcx,[rax]
22A0672 test rcx,rcx
22A0675 je near ptr 00000000022A07CCh
22A067B mov r8d,[rcx+18h]
22A067F inc dword ptr [rcx+1Ch]
22A0682 mov dword ptr [rcx+18h],0
22A0689 test r8d,r8d
22A068C jle short 00000000022A069Ch
22A068E mov rcx,[rcx+10h]
22A0692 xor r9d,r9d
22A0695 xor edx,edx
22A0697 call 00000000044EFED0h
22A069C mov rax,[6F0D6C0h]
22A06A3 mov rcx,[rax+0B8h]
22A06AA mov r10,[rcx]
22A06AD test r10,r10
22A06B0 je near ptr 00000000022A07CCh
22A06B6 mov r8,[6F3CDC8h]
22A06BD inc dword ptr [r10+1Ch]
22A06C1 mov rdx,[r10+10h]
22A06C5 movsxd rcx,dword ptr [r10+18h]
22A06C9 test rdx,rdx
22A06CC je near ptr 00000000022A07CCh
22A06D2 cmp ecx,[rdx+18h]
22A06D5 jb short 00000000022A070Ah
22A06D7 mov rax,[r8+20h]
22A06DB mov rcx,r10
22A06DE movups xmm0,[rdi]
22A06E1 movsd xmm1,qword ptr [rdi+10h]
22A06E6 mov rdx,[rax+0C0h]
22A06ED movaps [rsp+30h],xmm0
22A06F2 movsd qword ptr [rsp+40h],xmm1
22A06F8 mov r9,[rdx+58h]
22A06FC lea rdx,[rsp+30h]
22A0701 mov r8,r9
22A0704 call qword ptr [r9+8]
22A0708 jmp short 00000000022A0747h
22A070A lea eax,[rcx+1]
22A070D mov [r10+18h],eax
22A0711 cmp ecx,[rdx+18h]
22A0714 jae near ptr 00000000022A07D2h
22A071A movups xmm0,[rdi]
22A071D lea rax,[rcx+rcx*2]
22A0721 movsd xmm1,qword ptr [rdi+10h]
22A0726 movups [rdx+rax*8+20h],xmm0
22A072B movsd qword ptr [rdx+rax*8+30h],xmm1
22A0731 lea rax,[rcx*2+5]
22A0739 add rax,rcx
22A073C lea rcx,[rdx+rax*8]
22A0740 xor edx,edx
22A0742 call 0000000000762CD0h
22A0747 mov rax,[6F0D6C0h]
22A074E mov r9,rsi
22A0751 mov r8,rbp
22A0754 mov qword ptr [rsp+20h],0
22A075D mov rcx,r14
22A0760 mov rdx,[rax+0B8h]
22A0767 mov rdx,[rdx]
22A076A call 00000000022A0240h ; ResetEntity
22A076F mov rbp,[rsp+60h]
22A0774 mov rsi,[rsp+68h]
22A0779 mov rdi,[rsp+70h]
22A077E add rsp,50h
22A0782 pop r14
22A0784 ret
22A0785 xor edx,edx
22A0787 mov ecx,1318h
22A078C call 00000000028467E0h
22A0791 test rax,rax
22A0794 je short 00000000022A07CCh
22A0796 movups xmm0,[rdi]
22A0799 lea r8,[rsp+30h]
22A079E mov qword ptr [rsp+28h],0
22A07A7 movsd xmm1,qword ptr [rdi+10h]
22A07AC mov r9,rbp
22A07AF mov rdx,r14
22A07B2 movaps [rsp+30h],xmm0
22A07B7 mov rcx,rax
22A07BA movsd qword ptr [rsp+40h],xmm1
22A07C0 mov [rsp+20h],rsi
22A07C5 call 000000000277C4B0h
22A07CA jmp short 00000000022A076Fh
22A07CC call 0000000000763330h
22A07D1 int 3
22A07D2 call 0000000000763320h
22A07D7 int 3
22A07D8 int 3
22A07D9 int 3
22A07DA int 3
22A07DB int 3
22A07DC int 3
22A07DD int 3
22A07DE int 3
22A07DF int 3
22A07E0 mov [rsp+10h],rbp
22A07E5 mov [rsp+18h],rsi
22A07EA mov [rsp+20h],rdi
22A07EF push r14
22A07F1 sub rsp,30h
22A07F5 cmp byte ptr [724D990h],0
22A07FC movzx edi,r9b
22A0800 mov esi,r8d
22A0803 mov rbp,rdx
22A0806 mov r14,rcx
22A0809 jne short 00000000022A081Eh
22A080B lea rcx,[6F56280h]
22A0812 call 00000000007631B0h
22A0817 mov byte ptr [724D990h],1
22A081E xor edx,edx
22A0820 mov [rsp+40h],rbx
22A0825 mov ecx,128Ah
22A082A call 00000000028468F0h
22A082F test al,al
22A0831 jne short 00000000022A088Fh
22A0833 mov rcx,[6F56280h]
22A083A call 00000000006FACF0h
22A083F mov rbx,rax
22A0842 test rax,rax
22A0845 je short 00000000022A08C1h
22A0847 xor edx,edx
22A0849 mov rcx,rax
22A084C call 0000000001ED2A80h
22A0851 xor r8d,r8d
22A0854 mov rdx,rbp
22A0857 mov rcx,rbx
22A085A call 0000000001ED2D90h
22A085F xor r8d,r8d
22A0862 mov [rbx+20h],esi
22A0865 mov rdx,rbx
22A0868 mov [rbx+24h],dil
22A086C mov rcx,r14
22A086F call 0000000002860290h ; SendMsg
22A0874 mov rbx,[rsp+40h]
22A0879 mov rbp,[rsp+48h]
22A087E mov rsi,[rsp+50h]
22A0883 mov rdi,[rsp+58h]
22A0888 add rsp,30h
22A088C pop r14
22A088E ret
22A088F xor edx,edx
22A0891 mov ecx,128Ah
22A0896 call 00000000028467E0h
22A089B test rax,rax
22A089E je short 00000000022A08C1h
22A08A0 mov qword ptr [rsp+28h],0
22A08A9 mov r9d,esi
22A08AC mov r8,rbp
22A08AF mov [rsp+20h],dil
22A08B4 mov rdx,r14
22A08B7 mov rcx,rax
22A08BA call 000000000212B920h
22A08BF jmp short 00000000022A0874h
22A08C1 call 0000000000763330h
22A08C6 int 3
22A08C7 int 3
22A08C8 int 3
22A08C9 int 3
22A08CA int 3
22A08CB int 3
22A08CC int 3
22A08CD int 3
22A08CE int 3
22A08CF int 3
22A08D0 push rdi
22A08D2 sub rsp,20h
22A08D6 cmp byte ptr [724D964h],0
22A08DD mov rdi,rcx
22A08E0 jne short 00000000022A08F5h
22A08E2 lea rcx,[6F564C0h]
22A08E9 call 00000000007631B0h
22A08EE mov byte ptr [724D964h],1
22A08F5 xor edx,edx
22A08F7 mov [rsp+30h],rbx
22A08FC mov ecx,1226h
22A0901 call 00000000028468F0h
22A0906 test al,al
22A0908 jne short 00000000022A0940h
22A090A mov rcx,[6F564C0h]
22A0911 call 00000000006FACF0h
22A0916 mov rbx,rax
22A0919 test rax,rax
22A091C je short 00000000022A0969h
22A091E xor edx,edx
22A0920 mov rcx,rax
22A0923 call 00000000007CCEB0h ; .ctor
22A0928 xor r8d,r8d
22A092B mov rdx,rbx
22A092E mov rcx,rdi
22A0931 mov rbx,[rsp+30h]
22A0936 add rsp,20h
22A093A pop rdi
22A093B jmp near ptr 0000000002860290h ; SendMsg
22A0940 xor edx,edx
22A0942 mov ecx,1226h
22A0947 call 00000000028467E0h
22A094C test rax,rax
22A094F je short 00000000022A0969h
22A0951 xor r8d,r8d
22A0954 mov rdx,rdi
22A0957 mov rcx,rax
22A095A mov rbx,[rsp+30h]
22A095F add rsp,20h
22A0963 pop rdi
22A0964 jmp near ptr 00000000012EFA00h
22A0969 call 0000000000763330h
22A096E int 3
22A096F int 3
22A0970 mov [rsp+10h],rbx
22A0975 mov [rsp+18h],rbp
22A097A mov [rsp+20h],rsi
22A097F push r14
22A0981 sub rsp,60h
22A0985 cmp byte ptr [724D965h],0
22A098C mov rsi,r9
22A098F mov rbx,r8
22A0992 mov rbp,rdx
22A0995 mov r14,rcx
22A0998 jne short 00000000022A09ADh
22A099A lea rcx,[6F56DC0h]
22A09A1 call 00000000007631B0h
22A09A6 mov byte ptr [724D965h],1
22A09AD xor edx,edx
22A09AF mov [rsp+70h],rdi
22A09B4 mov ecx,1227h
22A09B9 call 00000000028468F0h
22A09BE test al,al
22A09C0 jne near ptr 00000000022A0ADAh
22A09C6 mov rcx,[6F56DC0h]
22A09CD call 00000000006FACF0h
22A09D2 mov rdi,rax
22A09D5 test rax,rax
22A09D8 je near ptr 00000000022A0B2Ch
22A09DE xor edx,edx
22A09E0 mov rcx,rax
22A09E3 call 00000000007CCEB0h ; .ctor
22A09E8 mov ecx,[rbx+8]
22A09EB xor edx,edx
22A09ED movsd xmm0,qword ptr [rbx]
22A09F1 mov [rsp+38h],ecx
22A09F5 lea rcx,[rsp+30h]
22A09FA mov [rdi+18h],ebp
22A09FD movsd qword ptr [rsp+30h],xmm0
22A0A03 call 00000000022AD250h
22A0A08 lea rcx,[rdi+20h]
22A0A0C mov [rdi+20h],rax
22A0A10 mov rdx,rax
22A0A13 call 0000000000762CD0h
22A0A18 movups xmm0,[rsi]
22A0A1B xor r8d,r8d
22A0A1E lea rdx,[rsp+50h]
22A0A23 lea rcx,[rsp+40h]
22A0A28 movaps [rsp+50h],xmm0
22A0A2D call 0000000005722410h
22A0A32 movss xmm1,dword ptr [5A3BA34h]
22A0A3A movsd xmm0,qword ptr [rax]
22A0A3E movss xmm2,dword ptr [rax+8]
22A0A43 movaps xmm3,xmm0
22A0A46 shufps xmm3,xmm3,55h
22A0A4A movaps xmm4,xmm0
22A0A4D mulss xmm3,xmm1
22A0A51 mulss xmm4,xmm1
22A0A55 movsd qword ptr [rsp+30h],xmm0
22A0A5B mulss xmm2,xmm1
22A0A5F movaps xmm0,xmm4
22A0A62 movss dword ptr [rsp+38h],xmm2
22A0A68 unpcklps xmm0,xmm3
22A0A6B lea rdx,[rsp+30h]
22A0A70 xor r8d,r8d
22A0A73 movsd qword ptr [rsp+30h],xmm0
22A0A79 lea rcx,[rsp+50h]
22A0A7E call 0000000005722270h
22A0A83 movsd xmm0,qword ptr [rax]
22A0A87 lea rcx,[rsp+30h]
22A0A8C mov eax,[rax+8]
22A0A8F xor edx,edx
22A0A91 movsd qword ptr [rsp+30h],xmm0
22A0A97 mov [rsp+38h],eax
22A0A9B call 00000000022AD250h
22A0AA0 lea rcx,[rdi+28h]
22A0AA4 mov [rdi+28h],rax
22A0AA8 mov rdx,rax
22A0AAB call 0000000000762CD0h
22A0AB0 xor r8d,r8d
22A0AB3 mov rdx,rdi
22A0AB6 mov rcx,r14
22A0AB9 call 0000000002860290h ; SendMsg
22A0ABE mov rdi,[rsp+70h]
22A0AC3 lea r11,[rsp+60h]
22A0AC8 mov rbx,[r11+18h]
22A0ACC mov rbp,[r11+20h]
22A0AD0 mov rsi,[r11+28h]
22A0AD4 mov rsp,r11
22A0AD7 pop r14
22A0AD9 ret
22A0ADA xor edx,edx
22A0ADC mov ecx,1227h
22A0AE1 call 00000000028467E0h
22A0AE6 test rax,rax
22A0AE9 je short 00000000022A0B2Ch
22A0AEB mov ecx,[rbx+8]
22A0AEE lea r9,[rsp+30h]
22A0AF3 movups xmm0,[rsi]
22A0AF6 mov r8,rbp
22A0AF9 mov [rsp+38h],ecx
22A0AFD movsd xmm1,qword ptr [rbx]
22A0B01 lea rcx,[rsp+50h]
22A0B06 mov qword ptr [rsp+28h],0
22A0B0F mov rdx,r14
22A0B12 mov [rsp+20h],rcx
22A0B17 mov rcx,rax
22A0B1A movaps [rsp+50h],xmm0
22A0B1F movsd qword ptr [rsp+30h],xmm1
22A0B25 call 0000000002777C50h
22A0B2A jmp short 00000000022A0ABEh
22A0B2C call 0000000000763330h
22A0B31 int 3
22A0B32 int 3
22A0B33 int 3
22A0B34 int 3
22A0B35 int 3
22A0B36 int 3
22A0B37 int 3
22A0B38 int 3
22A0B39 int 3
22A0B3A int 3
22A0B3B int 3
22A0B3C int 3
22A0B3D int 3
22A0B3E int 3
22A0B3F int 3
22A0B40 mov [rsp+10h],rbp
22A0B45 mov [rsp+18h],rsi
22A0B4A mov [rsp+20h],rdi
22A0B4F push r14
22A0B51 sub rsp,40h
22A0B55 cmp byte ptr [724D98Ah],0
22A0B5C mov rbp,r9
22A0B5F mov rdi,r8
22A0B62 mov rsi,rdx
22A0B65 mov r14,rcx
22A0B68 jne short 00000000022A0B95h
22A0B6A lea rcx,[6F58680h]
22A0B71 call 00000000007631B0h
22A0B76 lea rcx,[6F3D3C8h]
22A0B7D call 00000000007631B0h
22A0B82 lea rcx,[6F3DF08h]
22A0B89 call 00000000007631B0h
22A0B8E mov byte ptr [724D98Ah],1
22A0B95 xor edx,edx
22A0B97 mov [rsp+50h],rbx
22A0B9C mov ecx,12F4h
22A0BA1 call 00000000028468F0h
22A0BA6 test al,al
22A0BA8 jne near ptr 00000000022A0C41h
22A0BAE mov rcx,[6F58680h]
22A0BB5 call 00000000006FACF0h
22A0BBA mov rbx,rax
22A0BBD test rax,rax
22A0BC0 je near ptr 00000000022A0C7Dh
22A0BC6 xor edx,edx
22A0BC8 mov rcx,rax
22A0BCB call 0000000001ED49F0h
22A0BD0 xor r8d,r8d
22A0BD3 mov rdx,rsi
22A0BD6 mov rcx,rbx
22A0BD9 call 0000000001ED4EF0h
22A0BDE mov rcx,[rbx+28h]
22A0BE2 mov [rbx+20h],rdi
22A0BE6 test rcx,rcx
22A0BE9 je near ptr 00000000022A0C7Dh
22A0BEF mov rdx,[6F3D3C8h]
22A0BF6 call 00000000033BB050h
22A0BFB mov rcx,[rbx+28h]
22A0BFF test rcx,rcx
22A0C02 je short 00000000022A0C7Dh
22A0C04 mov r9,[6F3DF08h]
22A0C0B mov rdx,rbp
22A0C0E mov r8,[rsp+70h]
22A0C13 call 00000000033D5090h
22A0C18 xor r8d,r8d
22A0C1B mov rdx,rbx
22A0C1E mov rcx,r14
22A0C21 call 0000000002860290h ; SendMsg
22A0C26 mov rbx,[rsp+50h]
22A0C2B mov rbp,[rsp+58h]
22A0C30 mov rsi,[rsp+60h]
22A0C35 mov rdi,[rsp+68h]
22A0C3A add rsp,40h
22A0C3E pop r14
22A0C40 ret
22A0C41 xor edx,edx
22A0C43 mov ecx,12F4h
22A0C48 call 00000000028467E0h
22A0C4D test rax,rax
22A0C50 je short 00000000022A0C7Dh
22A0C52 mov rcx,[rsp+70h]
22A0C57 mov r9,rdi
22A0C5A mov qword ptr [rsp+30h],0
22A0C63 mov r8,rsi
22A0C66 mov [rsp+28h],rcx
22A0C6B mov rdx,r14
22A0C6E mov rcx,rax
22A0C71 mov [rsp+20h],rbp
22A0C76 call 000000000277B420h
22A0C7B jmp short 00000000022A0C26h
22A0C7D call 0000000000763330h
22A0C82 int 3
22A0C83 int 3
22A0C84 int 3
22A0C85 int 3
22A0C86 int 3
22A0C87 int 3
22A0C88 int 3
22A0C89 int 3
22A0C8A int 3
22A0C8B int 3
22A0C8C int 3
22A0C8D int 3
22A0C8E int 3
22A0C8F int 3
22A0C90 mov [rsp+10h],rbp
22A0C95 mov [rsp+18h],rsi
22A0C9A mov [rsp+20h],rdi
22A0C9F push r14
22A0CA1 sub rsp,40h
22A0CA5 cmp byte ptr [724D98Fh],0
22A0CAC mov rbp,r9
22A0CAF mov edi,r8d
22A0CB2 mov rsi,rdx
22A0CB5 mov r14,rcx
22A0CB8 jne short 00000000022A0CE5h
22A0CBA lea rcx,[6F588C0h]
22A0CC1 call 00000000007631B0h
22A0CC6 lea rcx,[6F3D3C8h]
22A0CCD call 00000000007631B0h
22A0CD2 lea rcx,[6F3DF08h]
22A0CD9 call 00000000007631B0h
22A0CDE mov byte ptr [724D98Fh],1
22A0CE5 xor edx,edx
22A0CE7 mov [rsp+50h],rbx
22A0CEC mov ecx,12C2h
22A0CF1 call 00000000028468F0h
22A0CF6 test al,al
22A0CF8 jne near ptr 00000000022A0D90h
22A0CFE mov rcx,[6F588C0h]
22A0D05 call 00000000006FACF0h
22A0D0A mov rbx,rax
22A0D0D test rax,rax
22A0D10 je near ptr 00000000022A0DCCh
22A0D16 xor edx,edx
22A0D18 mov rcx,rax
22A0D1B call 0000000001ED5650h
22A0D20 xor r8d,r8d
22A0D23 mov rdx,rsi
22A0D26 mov rcx,rbx
22A0D29 call 0000000001ED5BE0h
22A0D2E mov rcx,[rbx+28h]
22A0D32 mov [rbx+20h],edi
22A0D35 test rcx,rcx
22A0D38 je near ptr 00000000022A0DCCh
22A0D3E mov rdx,[6F3D3C8h]
22A0D45 call 00000000033BB050h
22A0D4A mov rcx,[rbx+28h]
22A0D4E test rcx,rcx
22A0D51 je short 00000000022A0DCCh
22A0D53 mov r9,[6F3DF08h]
22A0D5A mov rdx,rbp
22A0D5D mov r8,[rsp+70h]
22A0D62 call 00000000033D5090h
22A0D67 xor r8d,r8d
22A0D6A mov rdx,rbx
22A0D6D mov rcx,r14
22A0D70 call 0000000002860290h ; SendMsg
22A0D75 mov rbx,[rsp+50h]
22A0D7A mov rbp,[rsp+58h]
22A0D7F mov rsi,[rsp+60h]
22A0D84 mov rdi,[rsp+68h]
22A0D89 add rsp,40h
22A0D8D pop r14
22A0D8F ret
22A0D90 xor edx,edx
22A0D92 mov ecx,12C2h
22A0D97 call 00000000028467E0h
22A0D9C test rax,rax
22A0D9F je short 00000000022A0DCCh
22A0DA1 mov rcx,[rsp+70h]
22A0DA6 mov r9d,edi
22A0DA9 mov qword ptr [rsp+30h],0
22A0DB2 mov r8,rsi
22A0DB5 mov [rsp+28h],rcx
22A0DBA mov rdx,r14
22A0DBD mov rcx,rax
22A0DC0 mov [rsp+20h],rbp
22A0DC5 call 00000000027721C0h
22A0DCA jmp short 00000000022A0D75h
22A0DCC call 0000000000763330h
22A0DD1 int 3
22A0DD2 int 3
22A0DD3 int 3
22A0DD4 int 3
22A0DD5 int 3
22A0DD6 int 3
22A0DD7 int 3
22A0DD8 int 3
22A0DD9 int 3
22A0DDA int 3
22A0DDB int 3
22A0DDC int 3
22A0DDD int 3
22A0DDE int 3
22A0DDF int 3
22A0DE0 mov [rsp+10h],rsi
22A0DE5 push rdi
22A0DE6 sub rsp,20h
22A0DEA cmp byte ptr [724D961h],0
22A0DF1 mov rdi,rdx
22A0DF4 mov rsi,rcx
22A0DF7 jne short 00000000022A0E0Ch
22A0DF9 lea rcx,[6F549C0h]
22A0E00 call 00000000007631B0h
22A0E05 mov byte ptr [724D961h],1
22A0E0C xor edx,edx
22A0E0E mov [rsp+30h],rbx
22A0E13 mov ecx,63Ch
22A0E18 call 00000000028468F0h
22A0E1D test al,al
22A0E1F jne short 00000000022A0E60h
22A0E21 mov rcx,[6F549C0h]
22A0E28 call 00000000006FACF0h
22A0E2D mov rbx,rax
22A0E30 test rax,rax
22A0E33 je short 00000000022A0E91h
22A0E35 xor edx,edx
22A0E37 mov rcx,rax
22A0E3A call 00000000007CCEB0h ; .ctor
22A0E3F xor r8d,r8d
22A0E42 mov [rbx+18h],rdi
22A0E46 mov rdx,rbx
22A0E49 mov rcx,rsi
22A0E4C mov rbx,[rsp+30h]
22A0E51 mov rsi,[rsp+38h]
22A0E56 add rsp,20h
22A0E5A pop rdi
22A0E5B jmp near ptr 0000000002860290h ; SendMsg
22A0E60 xor edx,edx
22A0E62 mov ecx,63Ch
22A0E67 call 00000000028467E0h
22A0E6C test rax,rax
22A0E6F je short 00000000022A0E91h
22A0E71 xor r9d,r9d
22A0E74 mov r8,rdi
22A0E77 mov rdx,rsi
22A0E7A mov rcx,rax
22A0E7D mov rbx,[rsp+30h]
22A0E82 mov rsi,[rsp+38h]
22A0E87 add rsp,20h
22A0E8B pop rdi
22A0E8C jmp near ptr 0000000001D9F790h
22A0E91 call 0000000000763330h
22A0E96 int 3
22A0E97 int 3
22A0E98 int 3
22A0E99 int 3
22A0E9A int 3
22A0E9B int 3
22A0E9C int 3
22A0E9D int 3
22A0E9E int 3
22A0E9F int 3
22A0EA0 push rdi
22A0EA2 sub rsp,20h
22A0EA6 cmp byte ptr [724D969h],0
22A0EAD mov rdi,rcx
22A0EB0 jne short 00000000022A0EC5h
22A0EB2 lea rcx,[6F56B80h]
22A0EB9 call 00000000007631B0h
22A0EBE mov byte ptr [724D969h],1
22A0EC5 xor edx,edx
22A0EC7 mov [rsp+30h],rbx
22A0ECC mov ecx,1237h
22A0ED1 call 00000000028468F0h
22A0ED6 test al,al
22A0ED8 jne short 00000000022A0F10h
22A0EDA mov rcx,[6F56B80h]
22A0EE1 call 00000000006FACF0h
22A0EE6 mov rbx,rax
22A0EE9 test rax,rax
22A0EEC je short 00000000022A0F39h
22A0EEE xor edx,edx
22A0EF0 mov rcx,rax
22A0EF3 call 00000000007CCEB0h ; .ctor
22A0EF8 xor r8d,r8d
22A0EFB mov rdx,rbx
22A0EFE mov rcx,rdi
22A0F01 mov rbx,[rsp+30h]
22A0F06 add rsp,20h
22A0F0A pop rdi
22A0F0B jmp near ptr 0000000002860290h ; SendMsg
22A0F10 xor edx,edx
22A0F12 mov ecx,1237h
22A0F17 call 00000000028467E0h
22A0F1C test rax,rax
22A0F1F je short 00000000022A0F39h
22A0F21 xor r8d,r8d
22A0F24 mov rdx,rdi
22A0F27 mov rcx,rax
22A0F2A mov rbx,[rsp+30h]
22A0F2F add rsp,20h
22A0F33 pop rdi
22A0F34 jmp near ptr 00000000012EFA00h
22A0F39 call 0000000000763330h
22A0F3E int 3
22A0F3F int 3
22A0F40 mov [rsp+8],rbx
22A0F45 push rdi
22A0F46 sub rsp,20h
22A0F4A cmp byte ptr [724D96Ah],0
22A0F51 mov rdi,rdx
22A0F54 mov rbx,rcx
22A0F57 jne short 00000000022A0F78h
22A0F59 lea rcx,[6F4F448h]
22A0F60 call 00000000007631B0h
22A0F65 lea rcx,[6EA3CC8h]
22A0F6C call 00000000007631B0h
22A0F71 mov byte ptr [724D96Ah],1
22A0F78 xor edx,edx
22A0F7A mov ecx,0B68h
22A0F7F call 00000000028468F0h
22A0F84 test al,al
22A0F86 jne near ptr 00000000022A101Fh
22A0F8C mov rcx,[6F4F448h]
22A0F93 call 00000000006FACF0h
22A0F98 mov rbx,rax
22A0F9B test rax,rax
22A0F9E je near ptr 00000000022A104Bh
22A0FA4 xor edx,edx
22A0FA6 mov rcx,rax
22A0FA9 call 00000000007CCEB0h ; .ctor
22A0FAE mov [rbx+18h],rdi
22A0FB2 mov rcx,[6EA3CC8h]
22A0FB9 mov rax,[rcx+20h]
22A0FBD test byte ptr [rax+132h],1
22A0FC4 jne short 00000000022A0FCEh
22A0FC6 mov rcx,rax
22A0FC9 call 00000000006E70D0h
22A0FCE mov rax,[rax+0C0h]
22A0FD5 mov rax,[rax]
22A0FD8 test byte ptr [rax+132h],1
22A0FDF jne short 00000000022A0FE9h
22A0FE1 mov rcx,rax
22A0FE4 call 00000000006E70D0h
22A0FE9 mov rax,[rax+0B8h]
22A0FF0 mov rcx,[rax]
22A0FF3 test rcx,rcx
22A0FF6 je short 00000000022A1014h
22A0FF8 mov rcx,[rcx+40h]
22A0FFC test rcx,rcx
22A0FFF je short 00000000022A1014h
22A1001 mov rax,[rcx]
22A1004 mov rdx,rbx
22A1007 mov r8,[rax+180h]
22A100E call qword ptr [rax+178h]
22A1014 mov rbx,[rsp+30h]
22A1019 add rsp,20h
22A101D pop rdi
22A101E ret
22A101F xor edx,edx
22A1021 mov ecx,0B68h
22A1026 call 00000000028467E0h
22A102B test rax,rax
22A102E je short 00000000022A104Bh
22A1030 xor r9d,r9d
22A1033 mov r8,rdi
22A1036 mov rdx,rbx
22A1039 mov rcx,rax
22A103C mov rbx,[rsp+30h]
22A1041 add rsp,20h
22A1045 pop rdi
22A1046 jmp near ptr 0000000001D9F790h
22A104B call 0000000000763330h
22A1050 int 3
22A1051 int 3
22A1052 int 3
22A1053 int 3
22A1054 int 3
22A1055 int 3
22A1056 int 3
22A1057 int 3
22A1058 int 3
22A1059 int 3
22A105A int 3
22A105B int 3
22A105C int 3
22A105D int 3
22A105E int 3
22A105F int 3
22A1060 mov [rsp+10h],rsi
22A1065 push rdi
22A1066 sub rsp,20h
22A106A cmp byte ptr [724D962h],0
22A1071 mov rdi,rdx
22A1074 mov rsi,rcx
22A1077 jne short 00000000022A108Ch
22A1079 lea rcx,[6F54C00h]
22A1080 call 00000000007631B0h
22A1085 mov byte ptr [724D962h],1
22A108C xor edx,edx
22A108E mov [rsp+30h],rbx
22A1093 mov ecx,63Fh
22A1098 call 00000000028468F0h
22A109D test al,al
22A109F jne short 00000000022A10E0h
22A10A1 mov rcx,[6F54C00h]
22A10A8 call 00000000006FACF0h
22A10AD mov rbx,rax
22A10B0 test rax,rax
22A10B3 je short 00000000022A1111h
22A10B5 xor edx,edx
22A10B7 mov rcx,rax
22A10BA call 00000000007CCEB0h ; .ctor
22A10BF xor r8d,r8d
22A10C2 mov [rbx+18h],rdi
22A10C6 mov rdx,rbx
22A10C9 mov rcx,rsi
22A10CC mov rbx,[rsp+30h]
22A10D1 mov rsi,[rsp+38h]
22A10D6 add rsp,20h
22A10DA pop rdi
22A10DB jmp near ptr 0000000002860290h ; SendMsg
22A10E0 xor edx,edx
22A10E2 mov ecx,63Fh
22A10E7 call 00000000028467E0h
22A10EC test rax,rax
22A10EF je short 00000000022A1111h
22A10F1 xor r9d,r9d
