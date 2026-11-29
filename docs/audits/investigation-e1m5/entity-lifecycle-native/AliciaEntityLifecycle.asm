FUNCTION ShowEntity 22A1A00
22A1A00 mov [rsp+8],rbp
22A1A05 mov [rsp+10h],rsi
22A1A0A mov [rsp+18h],rdi
22A1A0F push r14
22A1A11 sub rsp,50h
22A1A15 cmp byte ptr [724D99Dh],0
22A1A1C mov rsi,r9
22A1A1F mov rbp,r8
22A1A22 mov rdi,rdx
22A1A25 mov r14,rcx
22A1A28 jne short 00000000022A1A55h
22A1A2A lea rcx,[6F0D6C0h]
22A1A31 call 00000000007631B0h
22A1A36 lea rcx,[6F3CDC8h]
22A1A3D call 00000000007631B0h
22A1A42 lea rcx,[6F3D248h]
22A1A49 call 00000000007631B0h
22A1A4E mov byte ptr [724D99Dh],1
22A1A55 xor edx,edx
22A1A57 mov ecx,1311h
22A1A5C call 00000000028468F0h
22A1A61 test al,al
22A1A63 jne near ptr 00000000022A1BA5h
22A1A69 mov rax,[6F0D6C0h]
22A1A70 cmp dword ptr [rax+0E0h],0
22A1A77 jne short 00000000022A1A88h
22A1A79 mov rcx,rax
22A1A7C call 00000000006E3490h
22A1A81 mov rax,[6F0D6C0h]
22A1A88 mov rax,[rax+0B8h]
22A1A8F mov rcx,[rax]
22A1A92 test rcx,rcx
22A1A95 je near ptr 00000000022A1BECh
22A1A9B mov r8d,[rcx+18h]
22A1A9F inc dword ptr [rcx+1Ch]
22A1AA2 mov dword ptr [rcx+18h],0
22A1AA9 test r8d,r8d
22A1AAC jle short 00000000022A1ABCh
22A1AAE mov rcx,[rcx+10h]
22A1AB2 xor r9d,r9d
22A1AB5 xor edx,edx
22A1AB7 call 00000000044EFED0h
22A1ABC mov rax,[6F0D6C0h]
22A1AC3 mov rcx,[rax+0B8h]
22A1ACA mov r10,[rcx]
22A1ACD test r10,r10
22A1AD0 je near ptr 00000000022A1BECh
22A1AD6 mov r8,[6F3CDC8h]
22A1ADD inc dword ptr [r10+1Ch]
22A1AE1 mov rdx,[r10+10h]
22A1AE5 movsxd rcx,dword ptr [r10+18h]
22A1AE9 test rdx,rdx
22A1AEC je near ptr 00000000022A1BECh
22A1AF2 cmp ecx,[rdx+18h]
22A1AF5 jb short 00000000022A1B2Ah
22A1AF7 mov rax,[r8+20h]
22A1AFB mov rcx,r10
22A1AFE movups xmm0,[rdi]
22A1B01 movsd xmm1,qword ptr [rdi+10h]
22A1B06 mov rdx,[rax+0C0h]
22A1B0D movaps [rsp+30h],xmm0
22A1B12 movsd qword ptr [rsp+40h],xmm1
22A1B18 mov r9,[rdx+58h]
22A1B1C lea rdx,[rsp+30h]
22A1B21 mov r8,r9
22A1B24 call qword ptr [r9+8]
22A1B28 jmp short 00000000022A1B67h
22A1B2A lea eax,[rcx+1]
22A1B2D mov [r10+18h],eax
22A1B31 cmp ecx,[rdx+18h]
22A1B34 jae near ptr 00000000022A1BF2h
22A1B3A movups xmm0,[rdi]
22A1B3D lea rax,[rcx+rcx*2]
22A1B41 movsd xmm1,qword ptr [rdi+10h]
22A1B46 movups [rdx+rax*8+20h],xmm0
22A1B4B movsd qword ptr [rdx+rax*8+30h],xmm1
22A1B51 lea rax,[rcx*2+5]
22A1B59 add rax,rcx
22A1B5C lea rcx,[rdx+rax*8]
22A1B60 xor edx,edx
22A1B62 call 0000000000762CD0h
22A1B67 mov rax,[6F0D6C0h]
22A1B6E mov r9,rsi
22A1B71 mov r8,rbp
22A1B74 mov qword ptr [rsp+20h],0
22A1B7D mov rcx,r14
22A1B80 mov rdx,[rax+0B8h]
22A1B87 mov rdx,[rdx]
22A1B8A call 00000000022A1C00h ; ShowEntity
22A1B8F mov rbp,[rsp+60h]
22A1B94 mov rsi,[rsp+68h]
22A1B99 mov rdi,[rsp+70h]
22A1B9E add rsp,50h
22A1BA2 pop r14
22A1BA4 ret
22A1BA5 xor edx,edx
22A1BA7 mov ecx,1311h
22A1BAC call 00000000028467E0h
22A1BB1 test rax,rax
22A1BB4 je short 00000000022A1BECh
22A1BB6 movups xmm0,[rdi]
22A1BB9 lea r8,[rsp+30h]
22A1BBE mov qword ptr [rsp+28h],0
22A1BC7 movsd xmm1,qword ptr [rdi+10h]
22A1BCC mov r9,rbp
22A1BCF mov rdx,r14
22A1BD2 movaps [rsp+30h],xmm0
22A1BD7 mov rcx,rax
22A1BDA movsd qword ptr [rsp+40h],xmm1
22A1BE0 mov [rsp+20h],rsi
22A1BE5 call 000000000277C4B0h
22A1BEA jmp short 00000000022A1B8Fh
22A1BEC call 0000000000763330h
22A1BF1 int 3
22A1BF2 call 0000000000763320h
22A1BF7 int 3
22A1BF8 int 3
22A1BF9 int 3
22A1BFA int 3
22A1BFB int 3
22A1BFC int 3
22A1BFD int 3
22A1BFE int 3
22A1BFF int 3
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
FUNCTION ExecuteWithCallback 2432D80
2432D80 mov [rsp+10h],rbx
2432D85 push rdi
2432D86 sub rsp,90h
2432D8D cmp byte ptr [724E639h],0
2432D94 mov rdi,rdx
2432D97 mov rbx,rcx
2432D9A jne short 0000000002432DDFh
2432D9C lea rcx,[6F05EE8h]
2432DA3 call 00000000007631B0h
2432DA8 lea rcx,[6E0FA50h]
2432DAF call 00000000007631B0h
2432DB4 lea rcx,[6E0FC98h]
2432DBB call 00000000007631B0h
2432DC0 lea rcx,[6E12C80h]
2432DC7 call 00000000007631B0h
2432DCC lea rcx,[6F2ECA0h]
2432DD3 call 00000000007631B0h
2432DD8 mov byte ptr [724E639h],1
2432DDF xor edx,edx
2432DE1 mov ecx,242Dh
2432DE6 call 00000000028468F0h
2432DEB test al,al
2432DED jne near ptr 0000000002432F52h
2432DF3 mov rdx,[rbx+58h]
2432DF7 lea r8,[rsp+30h]
2432DFC xorps xmm0,xmm0
2432DFF lea rcx,[rsp+70h]
2432E04 xor eax,eax
2432E06 movaps [rsp+30h],xmm0
2432E0B mov [rsp+80h],rax
2432E13 mov r9b,1
2432E16 movsd xmm0,qword ptr [rsp+80h]
2432E1F mov rax,[6E0FC98h]
2432E26 movsd qword ptr [rsp+40h],xmm0
2432E2C mov [rsp+20h],rax
2432E31 call 0000000002DAA100h
2432E36 movups xmm0,[rsp+70h]
2432E3B xor edx,edx
2432E3D mov rcx,rbx
2432E40 movsd xmm1,qword ptr [rsp+80h]
2432E49 movups [rsp+50h],xmm0
2432E4E movsd qword ptr [rsp+60h],xmm1
2432E54 call 000000000284F420h
2432E59 xor r8d,r8d
2432E5C lea rcx,[rsp+50h]
2432E61 movzx edx,al
2432E64 call 0000000002708F90h ; GetEntity
2432E69 test rax,rax
2432E6C je near ptr 0000000002432F2Ah
2432E72 mov [rsp+0A0h],rsi
2432E7A movups xmm0,[rsp+50h]
2432E7F mov r9,[6E12C80h]
2432E86 mov r8b,1
2432E89 mov rcx,[rbx+60h]
2432E8D xor edx,edx
2432E8F movups [rsp+30h],xmm0
2432E94 movsd xmm0,qword ptr [rsp+60h]
2432E9A movsd qword ptr [rsp+0B8h],xmm0
2432EA3 call 0000000002DAA0C0h
2432EA8 mov r9,[6E0FA50h]
2432EAF mov r8b,1
2432EB2 mov rcx,[rbx+68h]
2432EB6 xor edx,edx
2432EB8 mov rsi,rax
2432EBB call 0000000002DAA210h
2432EC0 mov rcx,[6F05EE8h]
2432EC7 mov ebx,eax
2432EC9 cmp dword ptr [rcx+0E0h],0
2432ED0 jne short 0000000002432ED7h
2432ED2 call 00000000006E3490h
2432ED7 movups xmm0,[rsp+30h]
2432EDC lea rcx,[rsp+70h]
2432EE1 mov r9,rdi
2432EE4 movsd xmm1,qword ptr [rsp+0B8h]
2432EED mov r8d,ebx
2432EF0 mov rdx,rsi
2432EF3 movaps [rsp+70h],xmm0
2432EF8 movsd qword ptr [rsp+80h],xmm1
2432F01 mov qword ptr [rsp+20h],0
2432F0A call 00000000023E35B0h ; DestroyEntity
2432F0F mov rsi,[rsp+0A0h]
2432F17 mov al,1
2432F19 mov rbx,[rsp+0A8h]
2432F21 add rsp,90h
2432F28 pop rdi
2432F29 ret
2432F2A mov rdx,[6F2ECA0h]
2432F31 xor r9d,r9d
2432F34 mov r8b,10h
2432F37 mov rcx,rbx
2432F3A call 000000000284F170h
2432F3F mov al,1
2432F41 mov rbx,[rsp+0A8h]
2432F49 add rsp,90h
2432F50 pop rdi
2432F51 ret
2432F52 xor edx,edx
2432F54 mov ecx,242Dh
2432F59 call 00000000028467E0h
2432F5E test rax,rax
2432F61 je short 0000000002432F85h
2432F63 xor r9d,r9d
2432F66 mov r8,rdi
2432F69 mov rdx,rbx
2432F6C mov rcx,rax
2432F6F call 00000000012FABA0h
2432F74 mov rbx,[rsp+0A8h]
2432F7C add rsp,90h
2432F83 pop rdi
2432F84 ret
2432F85 call 0000000000763330h
2432F8A int 3
2432F8B int 3
2432F8C int 3
2432F8D int 3
2432F8E int 3
2432F8F int 3
2432F90 push rbx
2432F92 sub rsp,20h
2432F96 cmp byte ptr [724E63Ah],0
2432F9D mov rbx,rcx
2432FA0 jne short 0000000002432FE5h
2432FA2 lea rcx,[6F21520h]
2432FA9 call 00000000007631B0h
2432FAE lea rcx,[6F23DA0h]
2432FB5 call 00000000007631B0h
2432FBA lea rcx,[6F210A0h]
2432FC1 call 00000000007631B0h
2432FC6 lea rcx,[6F46678h]
2432FCD call 00000000007631B0h
2432FD2 lea rcx,[6E4FF18h]
2432FD9 call 00000000007631B0h
2432FDE mov byte ptr [724E63Ah],1
2432FE5 mov rdx,[6F21520h]
2432FEC mov rcx,[6E4FF18h]
2432FF3 call 00000000034C83D0h
2432FF8 lea rcx,[rbx+58h]
2432FFC mov [rbx+58h],rax
2433000 mov rdx,rax
2433003 call 0000000000762CD0h
2433008 mov rdx,[6F23DA0h]
243300F mov rcx,[6F46678h]
2433016 call 00000000034C8750h
243301B lea rcx,[rbx+60h]
243301F mov [rbx+60h],rax
2433023 mov rdx,rax
2433026 call 0000000000762CD0h
243302B mov rdx,[6F210A0h]
2433032 xor ecx,ecx
2433034 call 00000000034CE580h
2433039 lea rcx,[rbx+68h]
243303D mov [rbx+68h],rax
2433041 mov rdx,rax
2433044 call 0000000000762CD0h
2433049 xor edx,edx
243304B mov rcx,rbx
243304E add rsp,20h
2433052 pop rbx
2433053 jmp near ptr 00000000023D83D0h
2433058 int 3
2433059 int 3
243305A int 3
243305B int 3
243305C int 3
243305D int 3
243305E int 3
243305F int 3
2433060 mov [rsp+8],rbx
2433065 push rdi
2433066 sub rsp,20h
243306A cmp byte ptr [724E6E2h],0
2433071 mov rbx,rdx
2433074 mov rdi,rcx
2433077 jne short 000000000243308Ch
2433079 lea rcx,[6E506F0h]
2433080 call 00000000007631B0h
2433085 mov byte ptr [724E6E2h],1
243308C xor edx,edx
243308E mov ecx,24C9h
2433093 call 00000000028468F0h
2433098 test al,al
243309A jne short 00000000024330BEh
243309C mov rcx,[rbx]
243309F test rcx,rcx
24330A2 je short 00000000024330EAh
24330A4 mov r8,[6E506F0h]
24330AB mov rdx,[rdi+38h]
24330AF mov rbx,[rsp+30h]
24330B4 add rsp,20h
24330B8 pop rdi
24330B9 jmp near ptr 0000000000004AE0h
24330BE xor edx,edx
24330C0 mov ecx,24C9h
24330C5 call 00000000028467E0h
24330CA test rax,rax
24330CD je short 00000000024330EAh
24330CF xor r9d,r9d
24330D2 mov r8,rbx
24330D5 mov rdx,rdi
24330D8 mov rcx,rax
24330DB mov rbx,[rsp+30h]
24330E0 add rsp,20h
24330E4 pop rdi
24330E5 jmp near ptr 000000000282E990h
24330EA call 0000000000763330h
24330EF int 3
24330F0 mov [rsp+10h],rbx
24330F5 mov [rsp+18h],rsi
24330FA mov [rsp+8],rcx
24330FF push rdi
2433100 sub rsp,0A0h
2433107 mov rbx,rdx
243310A mov rsi,rcx
243310D cmp byte ptr [724E6E3h],0
2433114 jne short 0000000002433195h
2433116 lea rcx,[6E0CEA0h]
243311D call 00000000007631B0h
2433122 lea rcx,[6E54238h]
2433129 call 00000000007631B0h
243312E lea rcx,[6E54480h]
2433135 call 00000000007631B0h
243313A lea rcx,[6E546C0h]
2433141 call 00000000007631B0h
2433146 lea rcx,[6E0D400h]
243314D call 00000000007631B0h
2433152 lea rcx,[6E0D648h]
2433159 call 00000000007631B0h
243315E lea rcx,[6E07AA0h]
2433165 call 00000000007631B0h
243316A lea rcx,[6E0E5C8h]
2433171 call 00000000007631B0h
2433176 lea rcx,[6E6E558h]
243317D call 00000000007631B0h
2433182 lea rcx,[6E6E0C8h]
2433189 call 00000000007631B0h
243318E mov byte ptr [724E6E3h],1
2433195 xorps xmm0,xmm0
2433198 xor eax,eax
243319A movups [rsp+30h],xmm0
243319F movups [rsp+40h],xmm0
24331A4 mov [rsp+50h],rax
24331A9 xor edx,edx
24331AB mov ecx,24CAh
24331B0 call 00000000028468F0h
24331B5 test al,al
24331B7 jne near ptr 0000000002433345h
24331BD mov rcx,[rsi+20h]
24331C1 test rcx,rcx
24331C4 je near ptr 0000000002433369h
24331CA xor r8d,r8d
24331CD mov rdx,[6E6E0C8h]
24331D4 call 0000000002851330h
24331D9 mov rdi,rax
24331DC mov [rsp+0C8h],rax
24331E4 test rbx,rbx
24331E7 je near ptr 00000000024332E7h
24331ED mov rdx,[rbx+10h]
24331F1 test rdx,rdx
24331F4 je near ptr 0000000002433369h
24331FA mov r8,[6E0CEA0h]
2433201 lea rcx,[rsp+70h]
2433206 call 0000000003AE3690h
243320B movups xmm0,[rsp+70h]
2433210 movups [rsp+30h],xmm0
2433215 movups xmm1,[rsp+80h]
243321D movups [rsp+40h],xmm1
2433222 movsd xmm0,qword ptr [rsp+90h]
243322B movsd qword ptr [rsp+50h],xmm0
2433231 mov qword ptr [rsp+20h],0
243323A lea rbx,[rsp+30h]
243323F mov [rsp+28h],rbx
2433244 mov rdx,[6E54480h]
243324B lea rcx,[rsp+30h]
2433250 call 0000000003D595B0h
2433255 test al,al
2433257 je short 00000000024332A7h
2433259 movups xmm0,[rsp+40h]
243325E movups [rsp+60h],xmm0
2433263 psrldq xmm0,8
2433268 movq rcx,xmm0
243326D test rcx,rcx
2433270 je near ptr 0000000002433375h
2433276 mov rdx,[rcx]
2433279 mov rax,[rdx+208h]
2433280 mov rdx,[rdx+210h]
2433287 call rax
2433289 test rdi,rdi
243328C je near ptr 000000000243336Fh
2433292 xor r9d,r9d
2433295 mov r8,rax
2433298 mov rdx,[rsp+60h]
243329D mov rcx,rdi
24332A0 call 0000000002850D90h
24332A5 jmp short 0000000002433244h
24332A7 mov rdx,[6E54238h]
24332AE mov rcx,rbx
24332B1 call 00000000007FE7D0h
24332B6 jmp short 00000000024332E7h
24332B8 mov rdx,[6E54238h]
24332BF mov rcx,[rsp+28h]
24332C4 call 00000000007FE7D0h
24332C9 mov rcx,[rsp+20h]
24332CE test rcx,rcx
24332D1 jne near ptr 000000000243337Bh
24332D7 mov rsi,[rsp+0B0h]
24332DF mov rdi,[rsp+0C8h]
24332E7 mov rdx,[rsi]
24332EA mov rax,[rdx+1C8h]
24332F1 mov rdx,[rdx+1D0h]
24332F8 mov rcx,rsi
24332FB call rax
24332FD test rdi,rdi
2433300 je short 0000000002433369h
2433302 mov r9,[6E07AA0h]
2433309 mov r8,rax
243330C mov rdx,[6E6E558h]
2433313 mov rcx,rdi
2433316 call 0000000002D9FE90h
243331B mov r9,[6E0E5C8h]
2433322 mov r8b,1
2433325 xor edx,edx
2433327 mov rcx,[rsi+38h]
243332B call 0000000002DAA040h
2433330 lea r11,[rsp+0A0h]
2433338 mov rbx,[r11+18h]
243333C mov rsi,[r11+20h]
2433340 mov rsp,r11
2433343 pop rdi
2433344 ret
2433345 xor edx,edx
2433347 mov ecx,24CAh
243334C call 00000000028467E0h
2433351 test rax,rax
2433354 je short 0000000002433369h
2433356 xor r9d,r9d
2433359 mov r8,rbx
243335C mov rdx,rsi
243335F mov rcx,rax
2433362 call 00000000012FABA0h
2433367 jmp short 0000000002433330h
2433369 call 0000000000763330h
243336E nop
243336F call 0000000000763330h
2433374 nop
2433375 call 0000000000763330h
243337A nop
243337B call 0000000000701080h
2433380 int 3
2433381 int 3
2433382 int 3
2433383 int 3
2433384 int 3
2433385 int 3
2433386 int 3
2433387 int 3
2433388 int 3
2433389 int 3
243338A int 3
243338B int 3
243338C int 3
243338D int 3
243338E int 3
243338F int 3
2433390 push rbx
2433392 sub rsp,20h
2433396 cmp byte ptr [724E6E4h],0
243339D mov rbx,rcx
24333A0 jne short 00000000024333B5h
24333A2 lea rcx,[6F20E60h]
24333A9 call 00000000007631B0h
24333AE mov byte ptr [724E6E4h],1
24333B5 mov rdx,[6F20E60h]
24333BC mov cl,1
24333BE call 00000000034CE650h
24333C3 lea rcx,[rbx+38h]
24333C7 mov [rbx+38h],rax
24333CB mov rdx,rax
24333CE call 0000000000762CD0h
24333D3 xor edx,edx
24333D5 mov rcx,rbx
24333D8 add rsp,20h
24333DC pop rbx
24333DD jmp near ptr 000000000087C630h ; .ctor
24333E2 int 3
24333E3 int 3
24333E4 int 3
24333E5 int 3
24333E6 int 3
24333E7 int 3
24333E8 int 3
24333E9 int 3
24333EA int 3
24333EB int 3
24333EC int 3
24333ED int 3
24333EE int 3
24333EF int 3
24333F0 push rbx
24333F2 sub rsp,20h
24333F6 mov rbx,rcx
24333F9 xor edx,edx
24333FB mov ecx,24C8h
2433400 call 00000000028468F0h
2433405 test al,al
2433407 jne short 0000000002433414h
2433409 mov eax,2
243340E add rsp,20h
2433412 pop rbx
2433413 ret
2433414 xor edx,edx
2433416 mov ecx,24C8h
243341B call 00000000028467E0h
2433420 test rax,rax
2433423 je short 0000000002433438h
2433425 xor r8d,r8d
2433428 mov rdx,rbx
243342B mov rcx,rax
243342E add rsp,20h
2433432 pop rbx
2433433 jmp near ptr 00000000012F1420h
2433438 call 0000000000763330h
243343D int 3
243343E int 3
243343F int 3
2433440 push rbx
2433442 sub rsp,20h
2433446 cmp byte ptr [724E6EAh],0
243344D mov rbx,rcx
2433450 jne short 0000000002433465h
2433452 lea rcx,[6E0B470h]
2433459 call 00000000007631B0h
243345E mov byte ptr [724E6EAh],1
2433465 mov rax,[6E0B470h]
243346C lea rcx,[rbx+48h]
2433470 mov [rbx+48h],rax
2433474 mov rdx,[6E0B470h]
243347B call 0000000000762CD0h
2433480 xor edx,edx
2433482 mov rcx,rbx
2433485 add rsp,20h
2433489 pop rbx
243348A jmp near ptr 00000000007FE7D0h
243348F int 3
2433490 mov [rsp+8],rbx
2433495 mov [rsp+10h],rbp
243349A mov [rsp+18h],rsi
243349F push rdi
24334A0 sub rsp,60h
24334A4 cmp byte ptr [724E6ECh],0
24334AB mov edi,r8d
24334AE mov rsi,rdx
24334B1 mov rbx,rcx
24334B4 jne short 00000000024334C9h
24334B6 lea rcx,[6F22A08h]
24334BD call 00000000007631B0h
24334C2 mov byte ptr [724E6ECh],1
24334C9 xor ebp,ebp
24334CB xor edx,edx
24334CD mov ecx,1451h
24334D2 mov [rsp+30h],ebp
24334D6 call 00000000028468F0h
24334DB test al,al
24334DD jne short 0000000002433559h
24334DF mov rbp,[rbx+58h]
24334E3 lea rcx,[rsp+40h]
24334E8 xorps xmm0,xmm0
24334EB xor r9d,r9d
24334EE mov r8d,edi
24334F1 mov rdx,rsi
24334F4 movups [rsp+40h],xmm0
24334F9 call 0000000002273AB0h
24334FE test rbp,rbp
2433501 je near ptr 0000000002433588h
2433507 movaps xmm0,[rsp+40h]
243350C lea r8,[rsp+30h]
2433511 mov r9,[6F22A08h]
2433518 lea rdx,[rsp+50h]
243351D mov rcx,rbp
2433520 movdqa [rsp+50h],xmm0
2433526 call 0000000003AF3EC0h
243352B test al,al
243352D je short 0000000002433541h
243352F mov edx,[rsp+30h]
2433533 xor r9d,r9d
2433536 xor r8d,r8d
2433539 mov rcx,rbx
243353C call 00000000023DD130h
2433541 mov rbx,[rsp+70h]
2433546 mov rbp,[rsp+78h]
243354B mov rsi,[rsp+80h]
2433553 add rsp,60h
2433557 pop rdi
2433558 ret
2433559 xor edx,edx
243355B mov ecx,1451h
2433560 call 00000000028467E0h
2433565 test rax,rax
2433568 je short 0000000002433582h
243356A mov r9d,edi
243356D mov [rsp+20h],rbp
2433572 mov r8,rsi
2433575 mov rdx,rbx
2433578 mov rcx,rax
243357B call 00000000012EFEB0h
2433580 jmp short 0000000002433541h
2433582 call 0000000000763330h
2433587 int 3
2433588 call 0000000000763330h
243358D int 3
243358E int 3
243358F int 3
2433590 mov [rsp+8],rbx
2433595 push rdi
2433596 sub rsp,20h
243359A cmp byte ptr [724E6EDh],0
24335A1 mov rbx,rcx
24335A4 jne short 00000000024335F5h
24335A6 lea rcx,[6F01CE8h]
24335AD call 00000000007631B0h
24335B2 lea rcx,[6F01858h]
24335B9 call 00000000007631B0h
24335BE lea rcx,[6F01610h]
24335C5 call 00000000007631B0h
24335CA lea rcx,[6F448A0h]
24335D1 call 00000000007631B0h
24335D6 lea rcx,[6F46818h]
24335DD call 00000000007631B0h
24335E2 lea rcx,[6F46398h]
24335E9 call 00000000007631B0h
24335EE mov byte ptr [724E6EDh],1
24335F5 mov rcx,[6F46398h]
24335FC call 00000000006FACF0h
2433601 mov rdi,rax
2433604 test rax,rax
2433607 je near ptr 00000000024336A6h
243360D mov rdx,[6F01858h]
2433614 mov rcx,rax
2433617 call 00000000036C2EA0h
243361C lea rcx,[rbx+48h]
2433620 mov [rbx+48h],rdi
2433624 mov rdx,rdi
2433627 call 0000000000762CD0h
243362C mov rcx,[6F46818h]
2433633 call 00000000006FACF0h
2433638 mov rdi,rax
243363B test rax,rax
243363E je short 00000000024336A6h
2433640 mov rdx,[6F01CE8h]
2433647 mov rcx,rax
243364A call 00000000036C2EA0h
243364F lea rcx,[rbx+50h]
2433653 mov [rbx+50h],rdi
2433657 mov rdx,rdi
243365A call 0000000000762CD0h
243365F mov rcx,[6F448A0h]
2433666 call 00000000006FACF0h
243366B mov rdi,rax
243366E test rax,rax
2433671 je short 00000000024336A6h
2433673 mov rdx,[6F01610h]
243367A mov rcx,rax
243367D call 00000000036C2EA0h
2433682 lea rcx,[rbx+58h]
2433686 mov [rbx+58h],rdi
243368A mov rdx,rdi
243368D call 0000000000762CD0h
2433692 xor edx,edx
2433694 mov rcx,rbx
2433697 mov rbx,[rsp+30h]
243369C add rsp,20h
24336A0 pop rdi
24336A1 jmp near ptr 0000000000803280h
24336A6 call 0000000000763330h
24336AB int 3
24336AC int 3
24336AD int 3
24336AE int 3
24336AF int 3
24336B0 mov [rsp+8],rbx
24336B5 push rdi
24336B6 sub rsp,20h
24336BA cmp byte ptr [724E66Ah],0
24336C1 mov rbx,rdx
24336C4 mov rdi,rcx
24336C7 jne short 00000000024336DCh
24336C9 lea rcx,[6E506F0h]
24336D0 call 00000000007631B0h
24336D5 mov byte ptr [724E66Ah],1
24336DC xor edx,edx
24336DE mov ecx,2451h
24336E3 call 00000000028468F0h
24336E8 test al,al
24336EA jne short 000000000243370Eh
24336EC mov rcx,[rbx]
24336EF test rcx,rcx
24336F2 je short 000000000243373Ah
24336F4 mov r8,[6E506F0h]
24336FB mov rdx,[rdi+50h]
24336FF mov rbx,[rsp+30h]
2433704 add rsp,20h
2433708 pop rdi
2433709 jmp near ptr 0000000000004AE0h
243370E xor edx,edx
2433710 mov ecx,2451h
2433715 call 00000000028467E0h
243371A test rax,rax
243371D je short 000000000243373Ah
243371F xor r9d,r9d
2433722 mov r8,rbx
2433725 mov rdx,rdi
2433728 mov rcx,rax
243372B mov rbx,[rsp+30h]
2433730 add rsp,20h
2433734 pop rdi
2433735 jmp near ptr 000000000282E990h
243373A call 0000000000763330h
243373F int 3
2433740 push rbx
2433742 sub rsp,80h
2433749 cmp byte ptr [724E66Bh],0
2433750 mov rbx,rcx
2433753 movaps [rsp+70h],xmm6
2433758 movaps xmm6,xmm1
243375B jne short 000000000243377Ch
243375D lea rcx,[6F05EE8h]
2433764 call 00000000007631B0h
2433769 lea rcx,[6E0FC98h]
2433770 call 00000000007631B0h
2433775 mov byte ptr [724E66Bh],1
243377C xor edx,edx
243377E mov ecx,2452h
2433783 call 00000000028468F0h
2433788 test al,al
243378A jne near ptr 0000000002433825h
2433790 mov rdx,[rbx+50h]
2433794 lea r8,[rsp+30h]
2433799 xorps xmm0,xmm0
243379C lea rcx,[rsp+50h]
24337A1 xor eax,eax
24337A3 movaps [rsp+30h],xmm0
24337A8 mov [rsp+60h],rax
24337AD mov r9b,1
24337B0 movsd xmm0,qword ptr [rsp+60h]
24337B6 mov rax,[6E0FC98h]
24337BD movsd qword ptr [rsp+40h],xmm0
24337C3 mov [rsp+20h],rax
24337C8 call 0000000002DAA100h
24337CD xor edx,edx
24337CF mov rcx,rbx
24337D2 call 000000000284F420h
24337D7 mov rcx,[6F05EE8h]
24337DE movzx ebx,al
24337E1 cmp dword ptr [rcx+0E0h],0
24337E8 jne short 00000000024337EFh
24337EA call 00000000006E3490h
24337EF movups xmm0,[rsp+50h]
24337F4 lea rcx,[rsp+30h]
24337F9 xor r8d,r8d
24337FC movsd xmm1,qword ptr [rsp+60h]
2433802 movzx edx,bl
2433805 movaps [rsp+30h],xmm0
243380A movsd qword ptr [rsp+40h],xmm1
2433810 call 00000000023E51B0h ; NpcPatrolPause
2433815 mov al,1
2433817 movaps xmm6,[rsp+70h]
243381C add rsp,80h
2433823 pop rbx
2433824 ret
2433825 xor edx,edx
2433827 mov ecx,2452h
243382C call 00000000028467E0h
2433831 test rax,rax
2433834 je short 0000000002433854h
2433836 xor r9d,r9d
2433839 movaps xmm2,xmm6
243383C mov rdx,rbx
243383F mov rcx,rax
2433842 movaps xmm6,[rsp+70h]
2433847 add rsp,80h
243384E pop rbx
243384F jmp near ptr 0000000002119440h
2433854 call 0000000000763330h
2433859 int 3
243385A int 3
243385B int 3
243385C int 3
243385D int 3
243385E int 3
243385F int 3
2433860 mov [rsp+8],rbx
2433865 push rdi
2433866 sub rsp,30h
243386A cmp byte ptr [724E66Ch],0
2433871 mov rdi,rdx
2433874 mov rbx,rcx
2433877 jne short 000000000243388Ch
2433879 lea rcx,[6DF3E58h]
2433880 call 00000000007631B0h
2433885 mov byte ptr [724E66Ch],1
243388C xor edx,edx
243388E mov ecx,2453h
2433893 call 00000000028468F0h
2433898 test al,al
243389A jne short 00000000024338C7h
243389C mov rax,[6DF3E58h]
24338A3 mov r9,[rbx+60h]
24338A7 mov r8,[rbx+58h]
24338AB mov rdx,[rbx+50h]
24338AF mov rcx,[rdi]
24338B2 mov [rsp+20h],rax
24338B7 call 0000000002C47EB0h
24338BC mov rbx,[rsp+40h]
24338C1 add rsp,30h
24338C5 pop rdi
24338C6 ret
24338C7 xor edx,edx
24338C9 mov ecx,2453h
24338CE call 00000000028467E0h
24338D3 test rax,rax
24338D6 je short 00000000024338F3h
24338D8 xor r9d,r9d
24338DB mov r8,rdi
24338DE mov rdx,rbx
24338E1 mov rcx,rax
24338E4 mov rbx,[rsp+40h]
24338E9 add rsp,30h
24338ED pop rdi
24338EE jmp near ptr 000000000282E990h
24338F3 call 0000000000763330h
24338F8 int 3
24338F9 int 3
24338FA int 3
24338FB int 3
24338FC int 3
24338FD int 3
24338FE int 3
24338FF int 3
2433900 push rbx
2433902 sub rsp,80h
2433909 cmp byte ptr [724E66Dh],0
2433910 mov rbx,rcx
2433913 movaps [rsp+70h],xmm6
2433918 movaps xmm6,xmm1
243391B jne short 0000000002433954h
243391D lea rcx,[6F05EE8h]
2433924 call 00000000007631B0h
2433929 lea rcx,[6E0E5C8h]
2433930 call 00000000007631B0h
2433935 lea rcx,[6E0FC98h]
243393C call 00000000007631B0h
2433941 lea rcx,[6E10C90h]
2433948 call 00000000007631B0h
243394D mov byte ptr [724E66Dh],1
2433954 xor edx,edx
2433956 mov ecx,2454h
243395B call 00000000028468F0h
2433960 test al,al
2433962 jne near ptr 0000000002433A59h
2433968 mov [rsp+90h],rsi
2433970 mov [rsp+98h],rdi
2433978 mov rdx,[rbx+50h]
243397C lea r8,[rsp+30h]
2433981 xorps xmm0,xmm0
2433984 lea rcx,[rsp+50h]
2433989 xor eax,eax
243398B movaps [rsp+30h],xmm0
2433990 mov [rsp+60h],rax
2433995 mov r9b,1
2433998 movsd xmm0,qword ptr [rsp+60h]
243399E mov rax,[6E0FC98h]
24339A5 movsd qword ptr [rsp+40h],xmm0
24339AB mov [rsp+20h],rax
24339B0 call 0000000002DAA100h
24339B5 mov r9,[6E10C90h]
24339BC mov r8b,1
24339BF mov rcx,[rbx+58h]
24339C3 xor edx,edx
24339C5 call 0000000002DAA210h
24339CA mov r9,[6E0E5C8h]
24339D1 mov r8b,1
24339D4 mov rcx,[rbx+60h]
24339D8 xor edx,edx
24339DA mov edi,eax
24339DC call 0000000002DAA040h
24339E1 xor edx,edx
24339E3 mov rcx,rbx
24339E6 movzx esi,al
24339E9 call 000000000284F420h
24339EE mov rcx,[6F05EE8h]
24339F5 movzx ebx,al
24339F8 cmp dword ptr [rcx+0E0h],0
24339FF jne short 0000000002433A06h
2433A01 call 00000000006E3490h
2433A06 movups xmm0,[rsp+50h]
2433A0B lea rcx,[rsp+30h]
2433A10 movzx r9d,bl
2433A14 movsd xmm1,qword ptr [rsp+60h]
2433A1A movzx r8d,sil
2433A1E mov edx,edi
2433A20 movaps [rsp+30h],xmm0
2433A25 movsd qword ptr [rsp+40h],xmm1
2433A2B mov qword ptr [rsp+20h],0
2433A34 call 00000000023E5330h ; NpcPatrolStart
2433A39 mov rdi,[rsp+98h]
2433A41 mov al,1
2433A43 mov rsi,[rsp+90h]
2433A4B movaps xmm6,[rsp+70h]
2433A50 add rsp,80h
2433A57 pop rbx
2433A58 ret
2433A59 xor edx,edx
2433A5B mov ecx,2454h
2433A60 call 00000000028467E0h
2433A65 test rax,rax
2433A68 je short 0000000002433A88h
2433A6A xor r9d,r9d
2433A6D movaps xmm2,xmm6
2433A70 mov rdx,rbx
2433A73 mov rcx,rax
2433A76 movaps xmm6,[rsp+70h]
2433A7B add rsp,80h
2433A82 pop rbx
2433A83 jmp near ptr 0000000002119440h
2433A88 call 0000000000763330h
2433A8D int 3
2433A8E int 3
2433A8F int 3
2433A90 push rbx
2433A92 sub rsp,20h
2433A96 cmp byte ptr [724E66Eh],0
2433A9D mov rbx,rcx
2433AA0 jne short 0000000002433AC1h
2433AA2 lea rcx,[6F222A0h]
2433AA9 call 00000000007631B0h
2433AAE lea rcx,[6F20E60h]
2433AB5 call 00000000007631B0h
2433ABA mov byte ptr [724E66Eh],1
2433AC1 mov rdx,[6F222A0h]
2433AC8 mov ecx,0FFFFFFFFh
2433ACD call 00000000034CE580h
2433AD2 lea rcx,[rbx+58h]
2433AD6 mov [rbx+58h],rax
2433ADA mov rdx,rax
2433ADD call 0000000000762CD0h
2433AE2 mov rdx,[6F20E60h]
2433AE9 xor ecx,ecx
2433AEB call 00000000034CE650h
2433AF0 lea rcx,[rbx+60h]
2433AF4 mov [rbx+60h],rax
2433AF8 mov rdx,rax
2433AFB call 0000000000762CD0h
2433B00 xor edx,edx
2433B02 mov rcx,rbx
2433B05 add rsp,20h
2433B09 pop rbx
2433B0A jmp near ptr 00000000023D83D0h
2433B0F int 3
2433B10 mov [rsp+8],rbx
2433B15 push rdi
2433B16 sub rsp,20h
2433B1A cmp byte ptr [724E66Fh],0
2433B21 mov rbx,rdx
2433B24 mov rdi,rcx
2433B27 jne short 0000000002433B3Ch
2433B29 lea rcx,[6E506F0h]
2433B30 call 00000000007631B0h
2433B35 mov byte ptr [724E66Fh],1
2433B3C xor edx,edx
2433B3E mov ecx,2455h
2433B43 call 00000000028468F0h
2433B48 test al,al
2433B4A jne short 0000000002433B6Eh
2433B4C mov rcx,[rbx]
2433B4F test rcx,rcx
2433B52 je short 0000000002433B9Ah
2433B54 mov r8,[6E506F0h]
2433B5B mov rdx,[rdi+50h]
2433B5F mov rbx,[rsp+30h]
2433B64 add rsp,20h
2433B68 pop rdi
2433B69 jmp near ptr 0000000000004AE0h
2433B6E xor edx,edx
2433B70 mov ecx,2455h
2433B75 call 00000000028467E0h
2433B7A test rax,rax
2433B7D je short 0000000002433B9Ah
2433B7F xor r9d,r9d
2433B82 mov r8,rbx
2433B85 mov rdx,rdi
2433B88 mov rcx,rax
2433B8B mov rbx,[rsp+30h]
2433B90 add rsp,20h
2433B94 pop rdi
2433B95 jmp near ptr 000000000282E990h
2433B9A call 0000000000763330h
2433B9F int 3
2433BA0 push rbx
2433BA2 sub rsp,0A0h
2433BA9 cmp byte ptr [724E670h],0
2433BB0 mov rbx,rcx
2433BB3 movaps [rsp+90h],xmm6
2433BBB movaps xmm6,xmm1
2433BBE jne short 0000000002433C03h
2433BC0 lea rcx,[6F05EE8h]
2433BC7 call 00000000007631B0h
2433BCC lea rcx,[6E0E5C8h]
2433BD3 call 00000000007631B0h
2433BD8 lea rcx,[6E0F378h]
2433BDF call 00000000007631B0h
2433BE4 lea rcx,[6E0FC98h]
2433BEB call 00000000007631B0h
2433BF0 lea rcx,[6E105B8h]
2433BF7 call 00000000007631B0h
2433BFC mov byte ptr [724E670h],1
2433C03 xor edx,edx
2433C05 mov ecx,2456h
2433C0A call 00000000028468F0h
2433C0F test al,al
2433C11 jne near ptr 0000000002433D2Fh
2433C17 mov [rsp+0B0h],rdi
2433C1F mov rdx,[rbx+50h]
2433C23 lea r8,[rsp+50h]
2433C28 xorps xmm0,xmm0
2433C2B lea rcx,[rsp+70h]
2433C30 xor eax,eax
2433C32 movaps [rsp+50h],xmm0
2433C37 mov [rsp+80h],rax
2433C3F mov r9b,1
2433C42 movsd xmm0,qword ptr [rsp+80h]
2433C4B mov rax,[6E0FC98h]
2433C52 movsd qword ptr [rsp+60h],xmm0
2433C58 mov [rsp+20h],rax
2433C5D call 0000000002DAA100h
2433C62 mov rax,[6E105B8h]
2433C69 lea r8,[rsp+30h]
2433C6E mov rdx,[rbx+58h]
2433C72 lea rcx,[rsp+50h]
2433C77 xorps xmm0,xmm0
2433C7A mov [rsp+20h],rax
2433C7F mov r9b,1
2433C82 movdqa [rsp+30h],xmm0
2433C88 call 0000000002DAA190h
2433C8D mov r9,[6E0F378h]
2433C94 mov r8b,1
2433C97 mov rcx,[rbx+60h]
2433C9B xor edx,edx
2433C9D call 0000000002DAA210h
2433CA2 mov r9,[6E0E5C8h]
2433CA9 mov r8b,1
2433CAC mov rcx,[rbx+68h]
2433CB0 xor edx,edx
2433CB2 mov edi,eax
2433CB4 call 0000000002DAA040h
2433CB9 mov rcx,[6F05EE8h]
2433CC0 movzx ebx,al
2433CC3 cmp dword ptr [rcx+0E0h],0
2433CCA jne short 0000000002433CD1h
2433CCC call 00000000006E3490h
2433CD1 movaps xmm0,[rsp+50h]
2433CD6 lea rdx,[rsp+50h]
2433CDB movups xmm1,[rsp+70h]
2433CE0 lea rcx,[rsp+30h]
2433CE5 movzx r9d,bl
2433CE9 movdqa [rsp+50h],xmm0
2433CEF mov r8d,edi
2433CF2 movsd xmm0,qword ptr [rsp+80h]
2433CFB movsd qword ptr [rsp+40h],xmm0
2433D01 movaps [rsp+30h],xmm1
2433D06 mov qword ptr [rsp+20h],0
2433D0F call 00000000023E5530h ; NpcPlayMontage
2433D14 mov rdi,[rsp+0B0h]
2433D1C mov al,1
2433D1E movaps xmm6,[rsp+90h]
2433D26 add rsp,0A0h
2433D2D pop rbx
2433D2E ret
2433D2F xor edx,edx
2433D31 mov ecx,2456h
2433D36 call 00000000028467E0h
2433D3B test rax,rax
2433D3E je short 0000000002433D61h
2433D40 xor r9d,r9d
2433D43 movaps xmm2,xmm6
2433D46 mov rdx,rbx
2433D49 mov rcx,rax
2433D4C movaps xmm6,[rsp+90h]
2433D54 add rsp,0A0h
2433D5B pop rbx
2433D5C jmp near ptr 0000000002119440h
2433D61 call 0000000000763330h
2433D66 int 3
2433D67 int 3
2433D68 int 3
2433D69 int 3
2433D6A int 3
2433D6B int 3
2433D6C int 3
2433D6D int 3
2433D6E int 3
2433D6F int 3
2433D70 push rbx
2433D72 sub rsp,20h
2433D76 cmp byte ptr [724E671h],0
2433D7D mov rbx,rcx
2433D80 jne short 0000000002433D95h
2433D82 lea rcx,[6F20E60h]
2433D89 call 00000000007631B0h
2433D8E mov byte ptr [724E671h],1
2433D95 mov rdx,[6F20E60h]
2433D9C xor ecx,ecx
2433D9E call 00000000034CE650h
2433DA3 lea rcx,[rbx+68h]
2433DA7 mov [rbx+68h],rax
2433DAB mov rdx,rax
2433DAE call 0000000000762CD0h
2433DB3 xor edx,edx
2433DB5 mov rcx,rbx
2433DB8 add rsp,20h
2433DBC pop rbx
2433DBD jmp near ptr 00000000023D83D0h
2433DC2 int 3
2433DC3 int 3
2433DC4 int 3
2433DC5 int 3
2433DC6 int 3
2433DC7 int 3
2433DC8 int 3
2433DC9 int 3
2433DCA int 3
2433DCB int 3
2433DCC int 3
2433DCD int 3
2433DCE int 3
2433DCF int 3
2433DD0 mov [rsp+8],rbx
2433DD5 push rdi
2433DD6 sub rsp,20h
2433DDA cmp byte ptr [724E672h],0
2433DE1 mov rdi,rdx
2433DE4 mov rbx,rcx
2433DE7 jne short 0000000002433DFCh
2433DE9 lea rcx,[6DF3C10h]
2433DF0 call 00000000007631B0h
2433DF5 mov byte ptr [724E672h],1
2433DFC xor edx,edx
2433DFE mov ecx,2457h
2433E03 call 00000000028468F0h
2433E08 test al,al
2433E0A jne short 0000000002433E2Dh
2433E0C mov r9,[6DF3C10h]
2433E13 mov r8,[rbx+58h]
2433E17 mov rdx,[rbx+50h]
2433E1B mov rcx,[rdi]
2433E1E mov rbx,[rsp+30h]
2433E23 add rsp,20h
2433E27 pop rdi
2433E28 jmp near ptr 0000000002C47F80h
2433E2D xor edx,edx
2433E2F mov ecx,2457h
2433E34 call 00000000028467E0h
2433E39 test rax,rax
2433E3C je short 0000000002433E59h
2433E3E xor r9d,r9d
2433E41 mov r8,rdi
2433E44 mov rdx,rbx
2433E47 mov rcx,rax
2433E4A mov rbx,[rsp+30h]
2433E4F add rsp,20h
2433E53 pop rdi
2433E54 jmp near ptr 000000000282E990h
2433E59 call 0000000000763330h
2433E5E int 3
2433E5F int 3
2433E60 push rbx
2433E62 sub rsp,0A0h
2433E69 cmp byte ptr [724E673h],0
2433E70 mov rbx,rcx
2433E73 movaps [rsp+90h],xmm6
2433E7B movaps xmm6,xmm1
2433E7E jne short 0000000002433EB7h
2433E80 lea rcx,[6E39C88h]
2433E87 call 00000000007631B0h
2433E8C lea rcx,[6E0E5C8h]
2433E93 call 00000000007631B0h
2433E98 lea rcx,[6E0FC98h]
2433E9F call 00000000007631B0h
2433EA4 lea rcx,[6E58418h]
2433EAB call 00000000007631B0h
2433EB0 mov byte ptr [724E673h],1
2433EB7 xor edx,edx
2433EB9 mov ecx,2458h
2433EBE call 00000000028468F0h
2433EC3 test al,al
2433EC5 jne near ptr 0000000002433FBFh
2433ECB mov rdx,[rbx+50h]
2433ECF lea r8,[rsp+50h]
2433ED4 xorps xmm0,xmm0
2433ED7 lea rcx,[rsp+70h]
2433EDC xor eax,eax
2433EDE movaps [rsp+50h],xmm0
2433EE3 mov [rsp+40h],rax
2433EE8 mov r9b,1
2433EEB mov rax,[6E0FC98h]
2433EF2 movups [rsp+30h],xmm0
2433EF7 mov [rsp+20h],rax
2433EFC movsd xmm0,qword ptr [rsp+40h]
2433F02 movsd qword ptr [rsp+60h],xmm0
2433F08 call 0000000002DAA100h
2433F0D movups xmm0,[rsp+70h]
2433F12 lea rcx,[rsp+30h]
2433F17 xor r8d,r8d
2433F1A movsd xmm1,qword ptr [rsp+80h]
2433F23 xor edx,edx
2433F25 movups [rsp+30h],xmm0
2433F2A movsd qword ptr [rsp+40h],xmm1
2433F30 call 0000000002708F90h ; GetEntity
2433F35 test rax,rax
2433F38 je short 0000000002433F97h
2433F3A mov [rsp+0B0h],rdi
2433F42 mov rdx,[6E39C88h]
2433F49 mov rcx,rax
2433F4C call 0000000002C7C260h
2433F51 mov rdi,rax
2433F54 test rax,rax
2433F57 je short 0000000002433F7Ch
2433F59 mov r9,[6E0E5C8h]
2433F60 mov r8b,1
2433F63 mov rcx,[rbx+58h]
2433F67 xor edx,edx
2433F69 call 0000000002DAA040h
2433F6E xor r8d,r8d
2433F71 movzx edx,al
2433F74 mov rcx,rdi
2433F77 call 0000000002638CB0h ; SetScriptControlledNpcCanTalk
2433F7C mov rdi,[rsp+0B0h]
2433F84 mov al,1
2433F86 movaps xmm6,[rsp+90h]
2433F8E add rsp,0A0h
2433F95 pop rbx
2433F96 ret
2433F97 mov rdx,[6E58418h]
2433F9E xor r9d,r9d
2433FA1 mov r8b,10h
2433FA4 mov rcx,rbx
2433FA7 call 000000000284F170h
2433FAC mov al,1
2433FAE movaps xmm6,[rsp+90h]
2433FB6 add rsp,0A0h
2433FBD pop rbx
2433FBE ret
2433FBF xor edx,edx
2433FC1 mov ecx,2458h
2433FC6 call 00000000028467E0h
2433FCB test rax,rax
2433FCE je short 0000000002433FF2h
2433FD0 xor r9d,r9d
2433FD3 movaps xmm2,xmm6
2433FD6 mov rdx,rbx
2433FD9 mov rcx,rax
2433FDC call 0000000002119440h
2433FE1 movaps xmm6,[rsp+90h]
2433FE9 add rsp,0A0h
2433FF0 pop rbx
2433FF1 ret
2433FF2 call 0000000000763330h
2433FF7 int 3
2433FF8 int 3
2433FF9 int 3
2433FFA int 3
2433FFB int 3
2433FFC int 3
2433FFD int 3
2433FFE int 3
2433FFF int 3
2434000 push rbx
2434002 sub rsp,20h
2434006 cmp byte ptr [724E674h],0
243400D mov rbx,rcx
2434010 jne short 0000000002434025h
2434012 lea rcx,[6F20E60h]
2434019 call 00000000007631B0h
243401E mov byte ptr [724E674h],1
2434025 mov rdx,[6F20E60h]
243402C mov cl,1
243402E call 00000000034CE650h
2434033 lea rcx,[rbx+58h]
2434037 mov [rbx+58h],rax
243403B mov rdx,rax
243403E call 0000000000762CD0h
2434043 xor edx,edx
2434045 mov rcx,rbx
2434048 add rsp,20h
243404C pop rbx
243404D jmp near ptr 00000000023D83D0h
2434052 int 3
2434053 int 3
2434054 int 3
2434055 int 3
2434056 int 3
2434057 int 3
2434058 int 3
2434059 int 3
243405A int 3
243405B int 3
243405C int 3
243405D int 3
243405E int 3
243405F int 3
2434060 mov [rsp+8],rbx
2434065 push rdi
2434066 sub rsp,20h
243406A cmp byte ptr [724E748h],0
2434071 mov rdi,rdx
2434074 mov rbx,rcx
2434077 jne short 000000000243408Ch
2434079 lea rcx,[6E506F0h]
2434080 call 00000000007631B0h
2434085 mov byte ptr [724E748h],1
243408C xor edx,edx
243408E mov ecx,252Dh
2434093 call 00000000028468F0h
2434098 test al,al
243409A jne short 00000000024340CCh
243409C xor r8d,r8d
243409F mov rdx,rdi
24340A2 mov rcx,rbx
24340A5 call 0000000002430EC0h
24340AA mov rcx,[rdi]
24340AD test rcx,rcx
24340B0 je short 00000000024340F8h
24340B2 mov r8,[6E506F0h]
24340B9 mov rdx,[rbx+58h]
24340BD mov rbx,[rsp+30h]
24340C2 add rsp,20h
24340C6 pop rdi
24340C7 jmp near ptr 0000000000004AE0h
24340CC xor edx,edx
24340CE mov ecx,252Dh
24340D3 call 00000000028467E0h
24340D8 test rax,rax
24340DB je short 00000000024340F8h
24340DD xor r9d,r9d
24340E0 mov r8,rdi
24340E3 mov rdx,rbx
24340E6 mov rcx,rax
24340E9 mov rbx,[rsp+30h]
24340EE add rsp,20h
24340F2 pop rdi
24340F3 jmp near ptr 000000000282E990h
24340F8 call 0000000000763330h
24340FD int 3
24340FE int 3
24340FF int 3
2434100 mov [rsp+8],rbx
2434105 push rdi
2434106 sub rsp,30h
243410A cmp byte ptr [724E749h],0
2434111 mov rbx,rdx
2434114 mov rdi,rcx
2434117 jne short 0000000002434144h
2434119 lea rcx,[6E0CCB0h]
2434120 call 00000000007631B0h
2434125 lea rcx,[6E1C550h]
243412C call 00000000007631B0h
2434131 lea rcx,[6E5D1A8h]
2434138 call 00000000007631B0h
243413D mov byte ptr [724E749h],1
2434144 xor edx,edx
2434146 mov dword ptr [rsp+58h],0
243414E mov ecx,252Eh
2434153 call 00000000028468F0h
2434158 test al,al
243415A jne short 00000000024341C6h
243415C test rbx,rbx
243415F je near ptr 00000000024341F3h
2434165 mov rax,[6E0CCB0h]
243416C lea r8,[rsp+58h]
2434171 mov rdx,[6E5D1A8h]
2434178 xor r9d,r9d
243417B mov rcx,rbx
243417E mov [rsp+20h],rax
2434183 call 0000000002DA8240h
2434188 test al,al
243418A je short 00000000024341B9h
243418C mov r8,[6E1C550h]
2434193 mov edx,[rsp+58h]
2434197 mov rcx,[rdi+58h]
243419B call 0000000002DB6730h
24341A0 xor r8d,r8d
24341A3 mov rdx,rbx
24341A6 mov rcx,rdi
24341A9 call 0000000002430F60h
24341AE mov rbx,[rsp+40h]
24341B3 add rsp,30h
24341B7 pop rdi
24341B8 ret
24341B9 xor al,al
24341BB mov rbx,[rsp+40h]
24341C0 add rsp,30h
24341C4 pop rdi
24341C5 ret
24341C6 xor edx,edx
24341C8 mov ecx,252Eh
24341CD call 00000000028467E0h
24341D2 test rax,rax
24341D5 je short 00000000024341F3h
24341D7 xor r9d,r9d
24341DA mov r8,rbx
24341DD mov rdx,rdi
24341E0 mov rcx,rax
24341E3 call 00000000012FABA0h
24341E8 mov rbx,[rsp+40h]
24341ED add rsp,30h
24341F1 pop rdi
24341F2 ret
24341F3 call 0000000000763330h
24341F8 int 3
24341F9 int 3
24341FA int 3
24341FB int 3
24341FC int 3
24341FD int 3
24341FE int 3
24341FF int 3
2434200 xor r8d,r8d
2434203 jmp near ptr 0000000002430EC0h
2434208 int 3
2434209 int 3
243420A int 3
243420B int 3
243420C int 3
243420D int 3
243420E int 3
243420F int 3
2434210 xor r8d,r8d
2434213 jmp near ptr 0000000002430F60h
2434218 int 3
2434219 int 3
243421A int 3
243421B int 3
243421C int 3
243421D int 3
243421E int 3
243421F int 3
2434220 xor edx,edx
2434222 jmp near ptr 0000000002431210h
2434227 int 3
2434228 int 3
2434229 int 3
243422A int 3
243422B int 3
243422C int 3
243422D int 3
243422E int 3
243422F int 3
2434230 push rbx
2434232 sub rsp,20h
2434236 cmp byte ptr [724E747h],0
243423D mov rbx,rcx
2434240 jne short 0000000002434255h
2434242 lea rcx,[6E446F8h]
2434249 call 00000000007631B0h
243424E mov byte ptr [724E747h],1
2434255 xor edx,edx
2434257 mov ecx,252Ch
243425C call 00000000028468F0h
2434261 test al,al
2434263 jne short 0000000002434272h
2434265 mov rax,[6E446F8h]
243426C add rsp,20h
2434270 pop rbx
2434271 ret
2434272 xor edx,edx
2434274 mov ecx,252Ch
2434279 call 00000000028467E0h
243427E test rax,rax
2434281 je short 0000000002434296h
2434283 xor r8d,r8d
2434286 mov rdx,rbx
2434289 mov rcx,rax
243428C add rsp,20h
2434290 pop rbx
2434291 jmp near ptr 0000000002825DA0h
2434296 call 0000000000763330h
243429B int 3
243429C int 3
243429D int 3
243429E int 3
243429F int 3
24342A0 mov [rsp+8],rbx
24342A5 push rdi
24342A6 sub rsp,20h
24342AA cmp byte ptr [724E6FEh],0
24342B1 mov rdi,rdx
24342B4 mov rbx,rcx
24342B7 jne short 00000000024342CCh
24342B9 lea rcx,[6DF3C10h]
24342C0 call 00000000007631B0h
24342C5 mov byte ptr [724E6FEh],1
24342CC xor edx,edx
24342CE mov ecx,24E0h
24342D3 call 00000000028468F0h
24342D8 test al,al
24342DA jne short 000000000243430Bh
24342DC xor r8d,r8d
24342DF mov rdx,rdi
24342E2 mov rcx,rbx
24342E5 call 0000000002433060h
24342EA mov r9,[6DF3C10h]
24342F1 mov r8,[rbx+48h]
24342F5 mov rdx,[rbx+40h]
24342F9 mov rcx,[rdi]
24342FC mov rbx,[rsp+30h]
2434301 add rsp,20h
2434305 pop rdi
2434306 jmp near ptr 0000000002C47F80h
243430B xor edx,edx
243430D mov ecx,24E0h
2434312 call 00000000028467E0h
2434317 test rax,rax
243431A je short 0000000002434337h
243431C xor r9d,r9d
243431F mov r8,rdi
2434322 mov rdx,rbx
2434325 mov rcx,rax
2434328 mov rbx,[rsp+30h]
243432D add rsp,20h
2434331 pop rdi
2434332 jmp near ptr 000000000282E990h
2434337 call 0000000000763330h
243433C int 3
243433D int 3
243433E int 3
243433F int 3
2434340 mov [rsp+8],rbx
2434345 push rdi
2434346 sub rsp,80h
243434D cmp byte ptr [724E6FFh],0
2434354 mov rbx,rdx
2434357 mov rdi,rcx
243435A jne short 0000000002434393h
243435C lea rcx,[6E0A5E8h]
2434363 call 00000000007631B0h
2434368 lea rcx,[6E1B558h]
243436F call 00000000007631B0h
2434374 lea rcx,[6DF1BA8h]
243437B call 00000000007631B0h
2434380 lea rcx,[6E10830h]
2434387 call 00000000007631B0h
243438C mov byte ptr [724E6FFh],1
2434393 xor eax,eax
2434395 xorps xmm0,xmm0
2434398 xorps xmm1,xmm1
243439B mov [rsp+40h],rax
24343A0 xor edx,edx
24343A2 mov [rsp+58h],rax
24343A7 mov ecx,24E1h
24343AC movups [rsp+30h],xmm0
24343B1 movups [rsp+48h],xmm1
24343B6 call 00000000028468F0h
24343BB test al,al
24343BD jne near ptr 00000000024344A6h
24343C3 test rbx,rbx
24343C6 je near ptr 00000000024344D9h
24343CC mov rax,[6E0A5E8h]
24343D3 lea r8,[rsp+30h]
24343D8 mov rdx,[6DF1BA8h]
24343DF xor r9d,r9d
24343E2 mov rcx,rbx
24343E5 mov [rsp+20h],rax
24343EA call 0000000002DA2C70h
24343EF test al,al
24343F1 je near ptr 0000000002434493h
24343F7 mov rax,[6E0A5E8h]
24343FE lea r8,[rsp+48h]
2434403 mov rdx,[6E10830h]
243440A xor r9d,r9d
243440D mov rcx,rbx
2434410 mov [rsp+20h],rax
2434415 call 0000000002DA2C70h
243441A test al,al
243441C je short 0000000002434493h
243441E movups xmm0,[rsp+30h]
2434423 lea rdx,[rsp+60h]
2434428 mov r8,[6E1B558h]
243442F movsd xmm1,qword ptr [rsp+40h]
2434435 mov rcx,[rdi+40h]
2434439 movaps [rsp+60h],xmm0
243443E movsd qword ptr [rsp+70h],xmm1
2434444 call 0000000002DB56D0h
2434449 movups xmm0,[rsp+48h]
243444E lea rdx,[rsp+60h]
2434453 mov r8,[6E1B558h]
243445A movsd xmm1,qword ptr [rsp+58h]
2434460 mov rcx,[rdi+48h]
2434464 movaps [rsp+60h],xmm0
2434469 movsd qword ptr [rsp+70h],xmm1
243446F call 0000000002DB56D0h
2434474 xor r8d,r8d
2434477 mov rdx,rbx
243447A mov rcx,rdi
243447D call 00000000024330F0h
2434482 mov rbx,[rsp+90h]
243448A add rsp,80h
2434491 pop rdi
2434492 ret
2434493 xor al,al
2434495 mov rbx,[rsp+90h]
243449D add rsp,80h
24344A4 pop rdi
24344A5 ret
24344A6 xor edx,edx
24344A8 mov ecx,24E1h
24344AD call 00000000028467E0h
24344B2 test rax,rax
24344B5 je short 00000000024344D9h
24344B7 xor r9d,r9d
24344BA mov r8,rbx
24344BD mov rdx,rdi
24344C0 mov rcx,rax
24344C3 call 00000000012FABA0h
24344C8 mov rbx,[rsp+90h]
24344D0 add rsp,80h
24344D7 pop rdi
24344D8 ret
24344D9 call 0000000000763330h
24344DE int 3
24344DF int 3
24344E0 xor r8d,r8d
24344E3 jmp near ptr 0000000002433060h
24344E8 int 3
24344E9 int 3
24344EA int 3
24344EB int 3
24344EC int 3
24344ED int 3
24344EE int 3
24344EF int 3
24344F0 xor r8d,r8d
24344F3 jmp near ptr 00000000024330F0h
24344F8 int 3
24344F9 int 3
24344FA int 3
24344FB int 3
24344FC int 3
24344FD int 3
24344FE int 3
24344FF int 3
2434500 push rbx
2434502 sub rsp,20h
2434506 cmp byte ptr [724E6FDh],0
243450D mov rbx,rcx
2434510 jne short 0000000002434525h
2434512 lea rcx,[6E45018h]
2434519 call 00000000007631B0h
243451E mov byte ptr [724E6FDh],1
2434525 xor edx,edx
2434527 mov ecx,24DFh
243452C call 00000000028468F0h
2434531 test al,al
2434533 jne short 0000000002434542h
2434535 mov rax,[6E45018h]
243453C add rsp,20h
2434540 pop rbx
2434541 ret
2434542 xor edx,edx
2434544 mov ecx,24DFh
2434549 call 00000000028467E0h
243454E test rax,rax
2434551 je short 0000000002434566h
2434553 xor r8d,r8d
2434556 mov rdx,rbx
2434559 mov rcx,rax
243455C add rsp,20h
2434560 pop rbx
2434561 jmp near ptr 0000000002825DA0h
2434566 call 0000000000763330h
243456B int 3
243456C int 3
243456D int 3
243456E int 3
243456F int 3
2434570 mov [rsp+8],rbx
2434575 push rdi
2434576 sub rsp,20h
243457A cmp byte ptr [724E701h],0
2434581 mov rdi,rdx
2434584 mov rbx,rcx
2434587 jne short 000000000243459Ch
2434589 lea rcx,[6DF3C10h]
2434590 call 00000000007631B0h
2434595 mov byte ptr [724E701h],1
243459C xor edx,edx
243459E mov ecx,24E3h
24345A3 call 00000000028468F0h
24345A8 test al,al
24345AA jne short 00000000024345DBh
24345AC xor r8d,r8d
24345AF mov rdx,rdi
24345B2 mov rcx,rbx
FUNCTION _Handle_DestroyEntity 22A4A30
22A4A30 mov [rsp+10h],rbx
22A4A35 mov [rsp+18h],rbp
22A4A3A push rdi
22A4A3B sub rsp,60h
22A4A3F cmp byte ptr [724D97Ch],0
22A4A46 mov rbx,rdx
22A4A49 mov rdi,rcx
22A4A4C jne short 00000000022A4A6Dh
22A4A4E lea rcx,[6F07A48h]
22A4A55 call 00000000007631B0h
22A4A5A lea rcx,[6F19378h]
22A4A61 call 00000000007631B0h
22A4A66 mov byte ptr [724D97Ch],1
22A4A6D xor ebp,ebp
22A4A6F mov [rsp+70h],rsi
22A4A74 xor edx,edx
22A4A76 mov [rsp+88h],rbp
22A4A7E mov ecx,12D4h
22A4A83 mov [rsp+30h],rbp
22A4A88 call 00000000028468F0h
22A4A8D test al,al
22A4A8F jne near ptr 00000000022A4C7Bh
22A4A95 mov rcx,[6F07A48h]
22A4A9C cmp [rcx+0E0h],ebp
22A4AA2 jne short 00000000022A4AA9h
22A4AA4 call 00000000006E3490h
22A4AA9 xor ecx,ecx
22A4AAB call 000000000284D2C0h ; get_world
22A4AB0 test rax,rax
22A4AB3 je near ptr 00000000022A4B99h
22A4AB9 mov rcx,[6F07A48h]
22A4AC0 cmp [rcx+0E0h],ebp
22A4AC6 jne short 00000000022A4ACDh
22A4AC8 call 00000000006E3490h
22A4ACD xor ecx,ecx
22A4ACF call 000000000284D2C0h ; get_world
22A4AD4 test rax,rax
22A4AD7 je near ptr 00000000022A4CA2h
22A4ADD xor edx,edx
22A4ADF mov rcx,rax
22A4AE2 call 0000000002663730h ; get_curLevelId
22A4AE7 test rbx,rbx
22A4AEA je near ptr 00000000022A4CA2h
22A4AF0 mov rdx,[rbx+18h]
22A4AF4 xor r8d,r8d
22A4AF7 mov rcx,rax
22A4AFA call 0000000004309B80h
22A4AFF test al,al
22A4B01 jne near ptr 00000000022A4B99h
22A4B07 mov rcx,[6F07A48h]
22A4B0E cmp [rcx+0E0h],ebp
22A4B14 jne short 00000000022A4B1Bh
22A4B16 call 00000000006E3490h
22A4B1B xor ecx,ecx
22A4B1D call 000000000284D2C0h ; get_world
22A4B22 test rax,rax
22A4B25 je near ptr 00000000022A4CA2h
22A4B2B mov rcx,[rax+190h]
22A4B32 test rcx,rcx
22A4B35 je near ptr 00000000022A4CA2h
22A4B3B mov rdx,[rbx+20h]
22A4B3F xor r8d,r8d
22A4B42 call 0000000002627D30h
22A4B47 xor ecx,ecx
22A4B49 call 000000000284D2C0h ; get_world
22A4B4E test rax,rax
22A4B51 je near ptr 00000000022A4CA2h
22A4B57 mov rdx,[rbx+20h]
22A4B5B lea r8,[rsp+88h]
22A4B63 xor r9d,r9d
22A4B66 mov [rsp+20h],rbp
22A4B6B mov rcx,rax
22A4B6E call 0000000002660FD0h ; TryGetEntityById
22A4B73 test al,al
22A4B75 je short 00000000022A4B99h
22A4B77 mov eax,[rbx+28h]
22A4B7A test eax,eax
22A4B7C jne short 00000000022A4BB1h
22A4B7E mov rcx,[rsp+88h]
22A4B86 test rcx,rcx
22A4B89 je near ptr 00000000022A4CA2h
22A4B8F xor r8d,r8d
22A4B92 mov dl,1
22A4B94 call 000000000270BDF0h
22A4B99 mov rsi,[rsp+70h]
22A4B9E mov rbx,[rsp+78h]
22A4BA3 mov rbp,[rsp+80h]
22A4BAB add rsp,60h
22A4BAF pop rdi
22A4BB0 ret
22A4BB1 cmp eax,1
22A4BB4 jne short 00000000022A4B99h
22A4BB6 mov rcx,[rsp+88h]
22A4BBE test rcx,rcx
22A4BC1 je near ptr 00000000022A4CA2h
22A4BC7 cmp dword ptr [rcx+3Ch],20h
22A4BCB jne near ptr 00000000022A4C6Ah
22A4BD1 mov rcx,[6F19378h]
22A4BD8 call 00000000036F7D10h
22A4BDD mov rcx,[rsp+88h]
22A4BE5 mov rbx,rax
22A4BE8 test rcx,rcx
22A4BEB je near ptr 00000000022A4CA2h
22A4BF1 mov rcx,[rcx+30h]
22A4BF5 xor edx,edx
22A4BF7 mov [rsp+30h],rcx
22A4BFC lea rcx,[rsp+30h]
22A4C01 call 000000000450D070h
22A4C06 mov rdx,[rsp+88h]
22A4C0E mov rdi,rax
22A4C11 test rdx,rdx
22A4C14 je near ptr 00000000022A4CA2h
22A4C1A mov rcx,[rdx+60h]
22A4C1E test rcx,rcx
22A4C21 je short 00000000022A4CA2h
22A4C23 mov rsi,[rcx+10h]
22A4C27 xor r8d,r8d
22A4C2A lea rcx,[rsp+50h]
22A4C2F call 000000000270F320h
22A4C34 test rbx,rbx
22A4C37 je short 00000000022A4CA2h
22A4C39 movsd xmm0,qword ptr [rax]
22A4C3D lea r9,[rsp+40h]
22A4C42 mov eax,[rax+8]
22A4C45 mov r8,rsi
22A4C48 mov rdx,rdi
22A4C4B movsd qword ptr [rsp+40h],xmm0
22A4C51 mov rcx,rbx
22A4C54 mov [rsp+48h],eax
22A4C58 mov [rsp+20h],rbp
22A4C5D call 0000000002139AE0h
22A4C62 mov rcx,[rsp+88h]
22A4C6A test rcx,rcx
22A4C6D je short 00000000022A4CA2h
22A4C6F xor edx,edx
22A4C71 call 000000000270A950h
22A4C76 jmp near ptr 00000000022A4B99h
22A4C7B xor edx,edx
22A4C7D mov ecx,12D4h
22A4C82 call 00000000028467E0h
22A4C87 test rax,rax
22A4C8A je short 00000000022A4CA2h
22A4C8C xor r9d,r9d
22A4C8F mov r8,rbx
22A4C92 mov rdx,rdi
22A4C95 mov rcx,rax
22A4C98 call 00000000012FB340h
22A4C9D jmp near ptr 00000000022A4B99h
22A4CA2 call 0000000000763330h
22A4CA7 int 3
22A4CA8 int 3
22A4CA9 int 3
22A4CAA int 3
22A4CAB int 3
22A4CAC int 3
22A4CAD int 3
22A4CAE int 3
22A4CAF int 3
22A4CB0 mov [rsp+8],rbx
22A4CB5 push rdi
22A4CB6 sub rsp,60h
22A4CBA cmp byte ptr [724D983h],0
22A4CC1 mov rbx,rdx
22A4CC4 mov rdi,rcx
22A4CC7 jne short 00000000022A4CDCh
22A4CC9 lea rcx,[6F07A48h]
22A4CD0 call 00000000007631B0h
22A4CD5 mov byte ptr [724D983h],1
22A4CDC movaps [rsp+50h],xmm6
22A4CE1 xor edx,edx
22A4CE3 movaps [rsp+40h],xmm7
22A4CE8 mov ecx,12E8h
22A4CED movaps [rsp+30h],xmm8
22A4CF3 call 00000000028468F0h
22A4CF8 test al,al
22A4CFA jne near ptr 00000000022A4DA1h
22A4D00 test rbx,rbx
22A4D03 je near ptr 00000000022A4DC5h
22A4D09 mov rdx,[rbx+28h]
22A4D0D test rdx,rdx
22A4D10 je near ptr 00000000022A4DC5h
22A4D16 mov rcx,[6F07A48h]
22A4D1D movss xmm6,dword ptr [rdx+18h]
22A4D22 movss xmm7,dword ptr [rdx+1Ch]
22A4D27 movss xmm8,dword ptr [rdx+20h]
22A4D2D cmp dword ptr [rcx+0E0h],0
22A4D34 jne short 00000000022A4D3Bh
22A4D36 call 00000000006E3490h
22A4D3B xor ecx,ecx
22A4D3D call 000000000284D2C0h ; get_world
22A4D42 test rax,rax
22A4D45 je short 00000000022A4DC5h
22A4D47 mov rcx,[rax+0C0h]
22A4D4E test rcx,rcx
22A4D51 je short 00000000022A4DC5h
22A4D53 xor edx,edx
22A4D55 call 000000000274E750h
22A4D5A test rax,rax
22A4D5D je short 00000000022A4DC5h
22A4D5F mov r8d,[rbx+20h]
22A4D63 lea rdx,[rsp+20h]
22A4D68 movaps xmm0,xmm6
22A4D6B movss dword ptr [rsp+28h],xmm8
22A4D72 unpcklps xmm0,xmm7
22A4D75 xor r9d,r9d
22A4D78 mov rcx,rax
22A4D7B movsd qword ptr [rsp+20h],xmm0
22A4D81 call 000000000274EB70h
22A4D86 movaps xmm8,[rsp+30h]
22A4D8C movaps xmm7,[rsp+40h]
22A4D91 movaps xmm6,[rsp+50h]
22A4D96 mov rbx,[rsp+70h]
22A4D9B add rsp,60h
22A4D9F pop rdi
22A4DA0 ret
22A4DA1 xor edx,edx
22A4DA3 mov ecx,12E8h
22A4DA8 call 00000000028467E0h
22A4DAD test rax,rax
22A4DB0 je short 00000000022A4DC5h
22A4DB2 xor r9d,r9d
22A4DB5 mov r8,rbx
22A4DB8 mov rdx,rdi
22A4DBB mov rcx,rax
22A4DBE call 00000000012FB340h
22A4DC3 jmp short 00000000022A4D86h
22A4DC5 call 0000000000763330h
22A4DCA int 3
22A4DCB int 3
22A4DCC int 3
22A4DCD int 3
22A4DCE int 3
22A4DCF int 3
22A4DD0 mov [rsp+10h],rbx
22A4DD5 push rdi
22A4DD6 sub rsp,50h
22A4DDA cmp byte ptr [724D970h],0
22A4DE1 mov rdi,rdx
22A4DE4 mov rbx,rcx
22A4DE7 jne short 00000000022A4E08h
22A4DE9 lea rcx,[6F07A48h]
22A4DF0 call 00000000007631B0h
22A4DF5 lea rcx,[6E36098h]
22A4DFC call 00000000007631B0h
22A4E01 mov byte ptr [724D970h],1
22A4E08 xor edx,edx
22A4E0A mov [rsp+60h],rsi
22A4E0F mov ecx,1243h
22A4E14 call 00000000028468F0h
22A4E19 test al,al
22A4E1B jne near ptr 00000000022A4F67h
22A4E21 test rdi,rdi
22A4E24 je near ptr 00000000022A4F98h
22A4E2A mov rdx,[rdi+20h]
22A4E2E lea rcx,[rbx+18h]
22A4E32 mov [rbx+18h],rdx
22A4E36 call 0000000000762CD0h
22A4E3B cmp byte ptr [724D9A9h],0
22A4E42 mov rsi,[rdi+30h]
22A4E46 jne short 00000000022A4E5Bh
22A4E48 lea rcx,[6EEC980h]
22A4E4F call 00000000007631B0h
22A4E54 mov byte ptr [724D9A9h],1
22A4E5B xor edx,edx
22A4E5D mov ecx,1244h
22A4E62 call 00000000028468F0h
22A4E67 test al,al
22A4E69 jne short 00000000022A4EB3h
22A4E6B xorps xmm0,xmm0
22A4E6E test rsi,rsi
22A4E71 je short 00000000022A4EDEh
22A4E73 movss xmm2,dword ptr [rsi+1Ch]
22A4E78 lea rdx,[rsp+20h]
22A4E7D movss xmm1,dword ptr [rsi+18h]
22A4E82 lea rcx,[rsp+30h]
22A4E87 movss xmm3,dword ptr [rsi+20h]
22A4E8C mov r8,[6EEC980h]
22A4E93 unpcklps xmm1,xmm2
22A4E96 movsd qword ptr [rsp+20h],xmm1
22A4E9C movss dword ptr [rsp+28h],xmm3
22A4EA2 movups [rsp+30h],xmm0
22A4EA7 call 00000000034285B0h
22A4EAC movaps xmm0,[rsp+30h]
22A4EB1 jmp short 00000000022A4EDEh
22A4EB3 xor edx,edx
22A4EB5 mov ecx,1244h
22A4EBA call 00000000028467E0h
22A4EBF test rax,rax
22A4EC2 je near ptr 00000000022A4F98h
22A4EC8 xor r9d,r9d
22A4ECB lea rcx,[rsp+40h]
22A4ED0 mov r8,rsi
22A4ED3 mov rdx,rax
22A4ED6 call 00000000027781D0h
22A4EDB movups xmm0,[rax]
22A4EDE movups [rbx+20h],xmm0
22A4EE2 mov rcx,[6F07A48h]
22A4EE9 cmp dword ptr [rcx+0E0h],0
22A4EF0 jne short 00000000022A4EF7h
22A4EF2 call 00000000006E3490h
22A4EF7 xor ecx,ecx
22A4EF9 call 000000000284D2C0h ; get_world
22A4EFE test rax,rax
22A4F01 je short 00000000022A4F46h
22A4F03 mov byte ptr [rbx+30h],0
22A4F07 mov rcx,[6F07A48h]
22A4F0E cmp dword ptr [rcx+0E0h],0
22A4F15 jne short 00000000022A4F1Ch
22A4F17 call 00000000006E3490h
22A4F1C xor ecx,ecx
22A4F1E call 000000000284D2C0h ; get_world
22A4F23 test rax,rax
22A4F26 je short 00000000022A4F98h
22A4F28 mov rdx,[rdi+20h]
22A4F2C xor r8d,r8d
22A4F2F mov rcx,rax
22A4F32 mov rsi,[rsp+60h]
22A4F37 mov rbx,[rsp+68h]
22A4F3C add rsp,50h
22A4F40 pop rdi
22A4F41 jmp near ptr 000000000265D190h ; OpenLevel
22A4F46 mov byte ptr [rbx+30h],1
22A4F4A xor edx,edx
22A4F4C mov rcx,[6E36098h]
22A4F53 mov rsi,[rsp+60h]
22A4F58 mov rbx,[rsp+68h]
22A4F5D add rsp,50h
22A4F61 pop rdi
22A4F62 jmp near ptr 000000000205B010h
22A4F67 xor edx,edx
22A4F69 mov ecx,1243h
22A4F6E call 00000000028467E0h
22A4F73 test rax,rax
22A4F76 je short 00000000022A4F98h
22A4F78 xor r9d,r9d
22A4F7B mov r8,rdi
22A4F7E mov rdx,rbx
22A4F81 mov rcx,rax
22A4F84 mov rsi,[rsp+60h]
22A4F89 mov rbx,[rsp+68h]
22A4F8E add rsp,50h
22A4F92 pop rdi
22A4F93 jmp near ptr 00000000012FB340h
22A4F98 call 0000000000763330h
22A4F9D int 3
22A4F9E int 3
22A4F9F int 3
22A4FA0 mov [rsp+8],rbx
22A4FA5 push rdi
22A4FA6 sub rsp,30h
22A4FAA mov rbx,rdx
22A4FAD mov rdi,rcx
22A4FB0 xor edx,edx
22A4FB2 mov ecx,123Eh
22A4FB7 call 00000000028468F0h
22A4FBC test al,al
22A4FBE jne short 00000000022A4FEBh
22A4FC0 test rbx,rbx
22A4FC3 je short 00000000022A5017h
22A4FC5 mov r8,[rbx+20h]
22A4FC9 mov r9b,1
22A4FCC mov edx,[rbx+18h]
22A4FCF mov rcx,rdi
22A4FD2 mov qword ptr [rsp+20h],0
22A4FDB call 00000000022A4490h ; _Handel_Notify
22A4FE0 mov rbx,[rsp+40h]
22A4FE5 add rsp,30h
22A4FE9 pop rdi
22A4FEA ret
22A4FEB xor edx,edx
22A4FED mov ecx,123Eh
22A4FF2 call 00000000028467E0h
22A4FF7 test rax,rax
22A4FFA je short 00000000022A5017h
22A4FFC xor r9d,r9d
22A4FFF mov r8,rbx
22A5002 mov rdx,rdi
22A5005 mov rcx,rax
22A5008 mov rbx,[rsp+40h]
22A500D add rsp,30h
22A5011 pop rdi
22A5012 jmp near ptr 00000000012FB340h
22A5017 call 0000000000763330h
22A501C int 3
22A501D int 3
22A501E int 3
22A501F int 3
22A5020 mov [rsp+8],rbx
22A5025 push rdi
22A5026 sub rsp,20h
22A502A cmp byte ptr [724D96Bh],0
22A5031 mov rbx,rdx
22A5034 mov rdi,rcx
22A5037 jne short 00000000022A504Ch
22A5039 lea rcx,[6F07A48h]
22A5040 call 00000000007631B0h
22A5045 mov byte ptr [724D96Bh],1
22A504C xor edx,edx
22A504E mov ecx,1238h
22A5053 call 00000000028468F0h
22A5058 test al,al
22A505A jne short 00000000022A50A4h
22A505C mov rcx,[6F07A48h]
22A5063 cmp dword ptr [rcx+0E0h],0
22A506A jne short 00000000022A5071h
22A506C call 00000000006E3490h
22A5071 xor ecx,ecx
22A5073 call 000000000284D2C0h ; get_world
22A5078 test rax,rax
22A507B je short 00000000022A50D0h
22A507D test rbx,rbx
22A5080 je short 00000000022A50D0h
22A5082 mov rcx,[rax+128h]
22A5089 test rcx,rcx
22A508C je short 00000000022A50D0h
22A508E mov rdx,[rbx+18h]
22A5092 xor r8d,r8d
22A5095 mov rbx,[rsp+30h]
22A509A add rsp,20h
22A509E pop rdi
22A509F jmp near ptr 00000000026541A0h
22A50A4 xor edx,edx
22A50A6 mov ecx,1238h
22A50AB call 00000000028467E0h
22A50B0 test rax,rax
22A50B3 je short 00000000022A50D0h
22A50B5 xor r9d,r9d
22A50B8 mov r8,rbx
22A50BB mov rdx,rdi
22A50BE mov rcx,rax
22A50C1 mov rbx,[rsp+30h]
22A50C6 add rsp,20h
22A50CA pop rdi
22A50CB jmp near ptr 00000000012FB340h
22A50D0 call 0000000000763330h
22A50D5 int 3
22A50D6 int 3
22A50D7 int 3
22A50D8 int 3
22A50D9 int 3
22A50DA int 3
22A50DB int 3
22A50DC int 3
22A50DD int 3
22A50DE int 3
22A50DF int 3
22A50E0 mov [rsp+8],rbx
22A50E5 push rdi
22A50E6 sub rsp,20h
22A50EA cmp byte ptr [724D96Fh],0
22A50F1 mov rbx,rdx
22A50F4 mov rdi,rcx
22A50F7 jne short 00000000022A5130h
22A50F9 lea rcx,[6F05EE8h]
22A5100 call 00000000007631B0h
22A5105 lea rcx,[6F56FB0h]
22A510C call 00000000007631B0h
22A5111 lea rcx,[6F5AF30h]
22A5118 call 00000000007631B0h
22A511D lea rcx,[6F35DC8h]
22A5124 call 00000000007631B0h
22A5129 mov byte ptr [724D96Fh],1
22A5130 xor edx,edx
22A5132 mov ecx,1242h
22A5137 call 00000000028468F0h
22A513C test al,al
22A513E jne short 00000000022A51A7h
22A5140 test rbx,rbx
22A5143 je near ptr 00000000022A51D3h
22A5149 mov rcx,[6F5AF30h]
22A5150 mov rbx,[rbx+18h]
22A5154 cmp dword ptr [rcx+0E0h],0
22A515B jne short 00000000022A5162h
22A515D call 00000000006E3490h
22A5162 mov r8,[6F56FB0h]
22A5169 mov rdx,rbx
22A516C mov rcx,[6F35DC8h]
22A5173 call 00000000022973F0h
22A5178 mov rcx,[6F05EE8h]
22A517F mov rbx,rax
22A5182 cmp dword ptr [rcx+0E0h],0
22A5189 jne short 00000000022A5190h
22A518B call 00000000006E3490h
22A5190 xor r8d,r8d
22A5193 xor edx,edx
22A5195 mov rcx,rbx
22A5198 mov rbx,[rsp+30h]
22A519D add rsp,20h
22A51A1 pop rdi
22A51A2 jmp near ptr 00000000023E87D0h ; ShowUIToast
22A51A7 xor edx,edx
22A51A9 mov ecx,1242h
22A51AE call 00000000028467E0h
22A51B3 test rax,rax
22A51B6 je short 00000000022A51D3h
22A51B8 xor r9d,r9d
22A51BB mov r8,rbx
22A51BE mov rdx,rdi
22A51C1 mov rcx,rax
22A51C4 mov rbx,[rsp+30h]
22A51C9 add rsp,20h
22A51CD pop rdi
22A51CE jmp near ptr 00000000012FB340h
22A51D3 call 0000000000763330h
22A51D8 int 3
22A51D9 int 3
22A51DA int 3
22A51DB int 3
22A51DC int 3
22A51DD int 3
22A51DE int 3
22A51DF int 3
22A51E0 mov [rsp+8],rbx
22A51E5 push rdi
22A51E6 sub rsp,20h
22A51EA cmp byte ptr [724D97Ah],0
22A51F1 mov rbx,rdx
22A51F4 mov rdi,rcx
22A51F7 jne short 00000000022A520Ch
22A51F9 lea rcx,[6F07A48h]
22A5200 call 00000000007631B0h
22A5205 mov byte ptr [724D97Ah],1
22A520C xor edx,edx
22A520E mov ecx,12CDh
22A5213 call 00000000028468F0h
22A5218 test al,al
22A521A jne near ptr 00000000022A52B0h
22A5220 test rbx,rbx
22A5223 je near ptr 00000000022A52DCh
22A5229 mov rcx,[6F07A48h]
22A5230 mov rdi,[rbx+18h]
22A5234 cmp dword ptr [rcx+0E0h],0
22A523B jne short 00000000022A5242h
22A523D call 00000000006E3490h
22A5242 xor ecx,ecx
22A5244 call 000000000284D2C0h ; get_world
22A5249 test rax,rax
22A524C je near ptr 00000000022A52DCh
22A5252 xor edx,edx
22A5254 mov rcx,rax
22A5257 call 0000000002663730h ; get_curLevelId
22A525C xor r8d,r8d
22A525F mov rdx,rax
22A5262 mov rcx,rdi
22A5265 call 0000000004309B80h
22A526A test al,al
22A526C jne short 00000000022A52A5h
22A526E mov rcx,[6F07A48h]
22A5275 mov ebx,[rbx+20h]
22A5278 cmp dword ptr [rcx+0E0h],0
22A527F jne short 00000000022A5286h
22A5281 call 00000000006E3490h
22A5286 xor ecx,ecx
22A5288 call 000000000284D2C0h ; get_world
22A528D test rax,rax
22A5290 je short 00000000022A52DCh
22A5292 mov rcx,[rax+68h]
22A5296 test rcx,rcx
22A5299 je short 00000000022A52DCh
22A529B xor r8d,r8d
22A529E mov edx,ebx
22A52A0 call 0000000002691C90h
22A52A5 mov rbx,[rsp+30h]
22A52AA add rsp,20h
22A52AE pop rdi
22A52AF ret
22A52B0 xor edx,edx
22A52B2 mov ecx,12CDh
22A52B7 call 00000000028467E0h
22A52BC test rax,rax
22A52BF je short 00000000022A52DCh
22A52C1 xor r9d,r9d
22A52C4 mov r8,rbx
22A52C7 mov rdx,rdi
22A52CA mov rcx,rax
22A52CD mov rbx,[rsp+30h]
22A52D2 add rsp,20h
22A52D6 pop rdi
22A52D7 jmp near ptr 00000000012FB340h
22A52DC call 0000000000763330h
22A52E1 int 3
22A52E2 int 3
22A52E3 int 3
22A52E4 int 3
22A52E5 int 3
22A52E6 int 3
22A52E7 int 3
22A52E8 int 3
22A52E9 int 3
22A52EA int 3
22A52EB int 3
22A52EC int 3
22A52ED int 3
22A52EE int 3
22A52EF int 3
22A52F0 mov [rsp+8],rbx
22A52F5 push rdi
22A52F6 sub rsp,20h
22A52FA cmp byte ptr [724D97Bh],0
22A5301 mov rbx,rdx
22A5304 mov rdi,rcx
22A5307 jne short 00000000022A531Ch
22A5309 lea rcx,[6F07A48h]
22A5310 call 00000000007631B0h
22A5315 mov byte ptr [724D97Bh],1
22A531C xor edx,edx
22A531E mov ecx,12D1h
22A5323 call 00000000028468F0h
22A5328 test al,al
22A532A jne near ptr 00000000022A53C0h
22A5330 test rbx,rbx
22A5333 je near ptr 00000000022A53ECh
22A5339 mov rcx,[6F07A48h]
22A5340 mov rdi,[rbx+18h]
22A5344 cmp dword ptr [rcx+0E0h],0
22A534B jne short 00000000022A5352h
22A534D call 00000000006E3490h
22A5352 xor ecx,ecx
22A5354 call 000000000284D2C0h ; get_world
22A5359 test rax,rax
22A535C je near ptr 00000000022A53ECh
22A5362 xor edx,edx
22A5364 mov rcx,rax
22A5367 call 0000000002663730h ; get_curLevelId
22A536C xor r8d,r8d
22A536F mov rdx,rax
22A5372 mov rcx,rdi
22A5375 call 0000000004309B80h
22A537A test al,al
22A537C jne short 00000000022A53B5h
22A537E mov rcx,[6F07A48h]
22A5385 mov ebx,[rbx+20h]
22A5388 cmp dword ptr [rcx+0E0h],0
22A538F jne short 00000000022A5396h
22A5391 call 00000000006E3490h
22A5396 xor ecx,ecx
22A5398 call 000000000284D2C0h ; get_world
22A539D test rax,rax
22A53A0 je short 00000000022A53ECh
22A53A2 mov rcx,[rax+68h]
22A53A6 test rcx,rcx
22A53A9 je short 00000000022A53ECh
22A53AB xor r8d,r8d
22A53AE mov edx,ebx
22A53B0 call 0000000002691DD0h
22A53B5 mov rbx,[rsp+30h]
22A53BA add rsp,20h
22A53BE pop rdi
22A53BF ret
22A53C0 xor edx,edx
22A53C2 mov ecx,12D1h
22A53C7 call 00000000028467E0h
22A53CC test rax,rax
22A53CF je short 00000000022A53ECh
22A53D1 xor r9d,r9d
22A53D4 mov r8,rbx
22A53D7 mov rdx,rdi
22A53DA mov rcx,rax
22A53DD mov rbx,[rsp+30h]
22A53E2 add rsp,20h
22A53E6 pop rdi
22A53E7 jmp near ptr 00000000012FB340h
22A53EC call 0000000000763330h
22A53F1 int 3
22A53F2 int 3
22A53F3 int 3
22A53F4 int 3
22A53F5 int 3
22A53F6 int 3
22A53F7 int 3
22A53F8 int 3
22A53F9 int 3
22A53FA int 3
22A53FB int 3
22A53FC int 3
22A53FD int 3
22A53FE int 3
22A53FF int 3
22A5400 mov [rsp+8],rcx
22A5405 push rbx
22A5406 sub rsp,50h
22A540A mov rbx,rdx
22A540D cmp byte ptr [724D971h],0
22A5414 jne short 00000000022A544Dh
22A5416 lea rcx,[6F07A48h]
22A541D call 00000000007631B0h
22A5422 lea rcx,[6E58E40h]
22A5429 call 00000000007631B0h
22A542E lea rcx,[6E582D8h]
22A5435 call 00000000007631B0h
22A543A lea rcx,[6E57770h]
22A5441 call 00000000007631B0h
22A5446 mov byte ptr [724D971h],1
22A544D xor edx,edx
22A544F mov ecx,1245h
22A5454 call 00000000028468F0h
22A5459 test al,al
22A545B jne near ptr 00000000022A5658h
22A5461 test rbx,rbx
22A5464 je near ptr 00000000022A5682h
22A546A xor r9d,r9d
22A546D mov r8,rbx
22A5470 mov rdx,[rbx+18h]
22A5474 mov rcx,[rsp+60h]
22A5479 call 00000000022A4350h ; _CheckSceneMsgMatchGameLevel
22A547E test al,al
22A5480 je near ptr 00000000022A567Ch
22A5486 mov rcx,[6F07A48h]
22A548D cmp dword ptr [rcx+0E0h],0
22A5494 jne short 00000000022A549Bh
22A5496 call 00000000006E3490h
22A549B xor ecx,ecx
22A549D call 000000000284D2C0h ; get_world
22A54A2 mov rcx,[rbx+28h]
22A54A6 test rcx,rcx
22A54A9 je near ptr 00000000022A5682h
22A54AF mov rdx,[rcx+28h]
22A54B3 mov r8,[rsp+60h]
22A54B8 add r8,38h
22A54BC test rax,rax
22A54BF je near ptr 00000000022A5682h
22A54C5 xor r9d,r9d
22A54C8 mov rcx,rax
22A54CB call 0000000002659200h ; CollectInteractiveSpawnData
22A54D0 xor ecx,ecx
22A54D2 call 000000000284D2C0h ; get_world
22A54D7 mov rcx,[rbx+28h]
22A54DB test rcx,rcx
22A54DE je near ptr 00000000022A5682h
22A54E4 mov rdx,[rcx+20h]
22A54E8 mov r8,[rsp+60h]
22A54ED add r8,40h
22A54F1 test rax,rax
22A54F4 je near ptr 00000000022A5682h
22A54FA xor r9d,r9d
22A54FD mov rcx,rax
22A5500 call 0000000002658D80h ; CollectEnemySpawnData
22A5505 xor ecx,ecx
22A5507 call 000000000284D2C0h ; get_world
22A550C mov rcx,[rbx+28h]
22A5510 test rcx,rcx
22A5513 je near ptr 00000000022A5682h
22A5519 mov rdx,[rcx+30h]
22A551D mov r8,[rsp+60h]
22A5522 add r8,48h
22A5526 test rax,rax
22A5529 je near ptr 00000000022A5682h
22A552F xor r9d,r9d
22A5532 mov rcx,rax
22A5535 call 0000000002659730h ; CollectNpcSpawnData
22A553A cmp byte ptr [rbx+30h],0
22A553E jne near ptr 00000000022A567Ch
22A5544 mov qword ptr [rsp+38h],0
22A554D lea rax,[rsp+60h]
22A5552 mov [rsp+40h],rax
22A5557 mov rcx,[6F07A48h]
22A555E cmp dword ptr [rcx+0E0h],0
22A5565 jne short 00000000022A556Ch
22A5567 call 00000000006E3490h
22A556C xor ecx,ecx
22A556E call 000000000284D2C0h ; get_world
22A5573 mov rcx,rax
22A5576 mov rax,[rsp+60h]
22A557B test rcx,rcx
22A557E je near ptr 00000000022A569Dh
22A5584 xor r8d,r8d
22A5587 mov rdx,[rax+38h]
22A558B call 000000000265F600h ; SpawnInteractives
22A5590 xor ecx,ecx
22A5592 call 000000000284D2C0h ; get_world
22A5597 mov rcx,rax
22A559A mov rax,[rsp+60h]
22A559F test rcx,rcx
22A55A2 je near ptr 00000000022A5698h
22A55A8 xor r8d,r8d
22A55AB mov rdx,[rax+40h]
22A55AF call 000000000265DC90h ; SpawnEnemies
22A55B4 xor ecx,ecx
22A55B6 call 000000000284D2C0h ; get_world
22A55BB mov rcx,rax
22A55BE mov rax,[rsp+60h]
22A55C3 test rcx,rcx
22A55C6 je near ptr 00000000022A5693h
22A55CC xor r8d,r8d
22A55CF mov rdx,[rax+48h]
22A55D3 call 000000000265FE10h ; SpawnNpcs
22A55D8 xor ecx,ecx
22A55DA call 000000000284D2C0h ; get_world
22A55DF test rax,rax
22A55E2 je near ptr 00000000022A568Eh
22A55E8 mov rcx,[rax+68h]
22A55EC test rcx,rcx
22A55EF je near ptr 00000000022A5688h
22A55F5 xor edx,edx
22A55F7 call 000000000268FE10h
22A55FC nop
22A55FD lea rcx,[rsp+40h]
22A5602 call 0000000002297120h
22A5607 jmp short 00000000022A567Ch
22A5609 lea rcx,[6E49708h]
22A5610 call 00000000007631B0h
22A5615 cmp dword ptr [rax+0E0h],0
22A561C jne short 00000000022A5626h
22A561E mov rcx,rax
22A5621 call 00000000006E3490h
22A5626 xor r8d,r8d
22A5629 mov rdx,[rsp+78h]
22A562E mov cl,8
22A5630 call 0000000001DB5720h
22A5635 nop
22A5636 lea rcx,[rsp+40h]
22A563B call 0000000002297120h
22A5640 jmp short 00000000022A567Ch
22A5642 lea rcx,[rsp+40h]
22A5647 call 0000000002297120h
22A564C mov rcx,[rsp+38h]
22A5651 test rcx,rcx
22A5654 jne short 00000000022A56A3h
22A5656 jmp short 00000000022A567Ch
22A5658 xor edx,edx
22A565A mov ecx,1245h
22A565F call 00000000028467E0h
22A5664 test rax,rax
22A5667 je short 00000000022A5682h
22A5669 xor r9d,r9d
22A566C mov r8,rbx
22A566F mov rdx,[rsp+60h]
22A5674 mov rcx,rax
22A5677 call 00000000012FB340h
22A567C add rsp,50h
22A5680 pop rbx
22A5681 ret
22A5682 call 0000000000763330h
22A5687 nop
22A5688 call 0000000000763330h
22A568D nop
22A568E call 0000000000763330h
22A5693 call 0000000000763330h
22A5698 call 0000000000763330h
22A569D call 0000000000763330h
22A56A2 nop
22A56A3 call 0000000000701080h
22A56A8 int 3
22A56A9 int 3
22A56AA int 3
22A56AB int 3
22A56AC int 3
22A56AD int 3
22A56AE int 3
22A56AF int 3
22A56B0 mov [rsp+8],rbx
22A56B5 push rdi
22A56B6 sub rsp,20h
22A56BA cmp byte ptr [724D973h],0
22A56C1 mov rbx,rdx
22A56C4 mov rdi,rcx
22A56C7 jne short 00000000022A56DCh
22A56C9 lea rcx,[6F07A48h]
22A56D0 call 00000000007631B0h
22A56D5 mov byte ptr [724D973h],1
22A56DC xor edx,edx
22A56DE mov ecx,1293h
22A56E3 call 00000000028468F0h
22A56E8 test al,al
22A56EA jne short 00000000022A5742h
22A56EC test rbx,rbx
22A56EF je short 00000000022A576Eh
22A56F1 mov rdx,[rbx+18h]
22A56F5 xor r9d,r9d
22A56F8 mov r8,rbx
22A56FB mov rcx,rdi
22A56FE call 00000000022A4350h ; _CheckSceneMsgMatchGameLevel
22A5703 test al,al
22A5705 je short 00000000022A5737h
22A5707 mov rcx,[6F07A48h]
22A570E cmp dword ptr [rcx+0E0h],0
22A5715 jne short 00000000022A571Ch
22A5717 call 00000000006E3490h
22A571C xor ecx,ecx
22A571E call 000000000284D2C0h ; get_world
22A5723 test rax,rax
22A5726 je short 00000000022A576Eh
22A5728 mov rdx,[rbx+28h]
22A572C xor r8d,r8d
22A572F mov rcx,rax
22A5732 call 0000000002659BF0h ; FinishEntities
22A5737 mov rbx,[rsp+30h]
22A573C add rsp,20h
22A5740 pop rdi
22A5741 ret
22A5742 xor edx,edx
22A5744 mov ecx,1293h
22A5749 call 00000000028467E0h
22A574E test rax,rax
22A5751 je short 00000000022A576Eh
22A5753 xor r9d,r9d
22A5756 mov r8,rbx
22A5759 mov rdx,rdi
22A575C mov rcx,rax
22A575F mov rbx,[rsp+30h]
22A5764 add rsp,20h
22A5768 pop rdi
22A5769 jmp near ptr 00000000012FB340h
22A576E call 0000000000763330h
22A5773 int 3
22A5774 int 3
22A5775 int 3
22A5776 int 3
22A5777 int 3
22A5778 int 3
22A5779 int 3
22A577A int 3
22A577B int 3
22A577C int 3
22A577D int 3
22A577E int 3
22A577F int 3
22A5780 mov [rsp+8],rbx
22A5785 mov [rsp+10h],rsi
22A578A push rdi
22A578B push r14
22A578D push r15
22A578F sub rsp,0D0h
22A5796 mov rbx,rdx
22A5799 mov rdi,rcx
22A579C cmp byte ptr [724D974h],0
22A57A3 jne short 00000000022A5800h
22A57A5 lea rcx,[6F07A48h]
22A57AC call 00000000007631B0h
22A57B1 lea rcx,[6DE5028h]
22A57B8 call 00000000007631B0h
22A57BD lea rcx,[6F13520h]
22A57C4 call 00000000007631B0h
22A57C9 lea rcx,[6DE96D8h]
22A57D0 call 00000000007631B0h
22A57D5 lea rcx,[6E514A8h]
22A57DC call 00000000007631B0h
22A57E1 lea rcx,[6EF1C40h]
22A57E8 call 00000000007631B0h
22A57ED lea rcx,[6E52FA8h]
22A57F4 call 00000000007631B0h
22A57F9 mov byte ptr [724D974h],1
22A5800 xor r15d,r15d
22A5803 mov [rsp+108h],r15
22A580B mov [rsp+30h],r15
22A5810 xorps xmm0,xmm0
22A5813 movups [rsp+50h],xmm0
22A5818 xor edx,edx
22A581A mov ecx,1295h
22A581F call 00000000028468F0h
22A5824 test al,al
22A5826 jne near ptr 00000000022A5C21h
22A582C test rbx,rbx
22A582F je near ptr 00000000022A5C5Ch
22A5835 cmp [rbx+20h],r15b
22A5839 je near ptr 00000000022A5C43h
22A583F mov rcx,[rbx+18h]
22A5843 test rcx,rcx
22A5846 je near ptr 00000000022A5C5Ch
22A584C mov rdx,[6E514A8h]
22A5853 call 0000000003639F30h
22A5858 mov [rsp+38h],rax
22A585D mov [rsp+40h],r15
22A5862 lea rbx,[rsp+38h]
22A5867 mov [rsp+48h],rbx
22A586C nop dword ptr [rax]
22A5870 mov r8,[rsp+38h]
22A5875 test r8,r8
22A5878 je near ptr 00000000022A5CC4h
22A587E xor ecx,ecx
22A5880 mov rdx,[6DE96D8h]
22A5887 call 00000000000049F0h
22A588C test al,al
22A588E je near ptr 00000000022A5BDCh
22A5894 mov rdi,[rsp+38h]
22A5899 test rdi,rdi
22A589C je near ptr 00000000022A5CBFh
22A58A2 mov r9,[6F13520h]
22A58A9 mov r10,[rdi]
22A58AC movzx ecx,r15w
22A58B0 movzx edx,word ptr [r10+12Ah]
22A58B8 cmp r15w,dx
22A58BC jae short 00000000022A58E8h
22A58BE mov r8,[r10+0B0h]
22A58C5 nop word ptr [rax+rax]
22A58D0 movzx eax,cx
22A58D3 add rax,rax
22A58D6 cmp [r8+rax*8],r9
22A58DA je near ptr 00000000022A59AEh
22A58E0 inc cx
22A58E3 cmp cx,dx
22A58E6 jb short 00000000022A58D0h
22A58E8 xor r8d,r8d
22A58EB mov rdx,r9
22A58EE mov rcx,rdi
22A58F1 call 00000000006E6C50h
22A58F6 mov rdx,rax
22A58F9 mov rax,[rdx]
22A58FC mov rdx,[rdx+8]
22A5900 mov rcx,rdi
22A5903 call rax
22A5905 mov rdi,rax
22A5908 test rax,rax
22A590B je near ptr 00000000022A5CBAh
22A5911 mov rsi,[rax+18h]
22A5915 mov rcx,[6F07A48h]
22A591C cmp dword ptr [rcx+0E0h],0
22A5923 jne short 00000000022A592Ah
22A5925 call 00000000006E3490h
22A592A xor ecx,ecx
22A592C call 000000000284D2C0h ; get_world
22A5931 test rax,rax
22A5934 je near ptr 00000000022A5CB5h
22A593A mov [rsp+20h],r15
22A593F xor r9d,r9d
22A5942 lea r8,[rsp+108h]
22A594A mov rdx,rsi
22A594D mov rcx,rax
22A5950 call 0000000002660FD0h ; TryGetEntityById
22A5955 test al,al
22A5957 je near ptr 00000000022A5870h
22A595D mov rax,[rsp+108h]
22A5965 test rax,rax
22A5968 je near ptr 00000000022A5CB0h
22A596E mov r14,[rax+78h]
22A5972 mov rsi,[rdi+20h]
22A5976 test rsi,rsi
22A5979 je near ptr 00000000022A5CABh
22A597F mov rsi,[rsi+18h]
22A5983 xor edx,edx
22A5985 mov ecx,122Ch
22A598A call 00000000028468F0h
22A598F test al,al
22A5991 jne short 00000000022A59CCh
22A5993 test rsi,rsi
22A5996 je near ptr 00000000022A5C62h
22A599C movss xmm1,dword ptr [rsi+1Ch]
22A59A1 mov eax,[rsi+20h]
22A59A4 movss xmm2,dword ptr [rsi+18h]
22A59A9 unpcklps xmm2,xmm1
22A59AC jmp short 00000000022A59FEh
22A59AE movzx ecx,cx
22A59B1 add rcx,rcx
22A59B4 movsxd rdx,dword ptr [r8+rcx*8+8]
22A59B9 shl rdx,4
22A59BD add rdx,138h
22A59C4 add rdx,r10
22A59C7 jmp near ptr 00000000022A58F9h
22A59CC xor edx,edx
22A59CE mov ecx,122Ch
22A59D3 call 00000000028467E0h
22A59D8 test rax,rax
22A59DB je near ptr 00000000022A5CA6h
22A59E1 xor r9d,r9d
22A59E4 mov r8,rsi
22A59E7 mov rdx,rax
22A59EA lea rcx,[rsp+0A0h]
22A59F2 call 0000000002827830h
22A59F7 movsd xmm2,qword ptr [rax]
22A59FB mov eax,[rax+8]
22A59FE test r14,r14
22A5A01 je near ptr 00000000022A5CA1h
22A5A07 movsd qword ptr [rsp+60h],xmm2
22A5A0D mov [rsp+68h],eax
22A5A11 xor r8d,r8d
22A5A14 lea rdx,[rsp+60h]
22A5A19 mov rcx,r14
22A5A1C call 00000000026D0D40h ; set_position
22A5A21 mov rax,[rsp+108h]
22A5A29 test rax,rax
22A5A2C je near ptr 00000000022A5C9Ch
22A5A32 mov rsi,[rax+78h]
22A5A36 mov rdi,[rdi+20h]
22A5A3A test rdi,rdi
22A5A3D je near ptr 00000000022A5C97h
22A5A43 mov rdi,[rdi+20h]
22A5A47 xor edx,edx
22A5A49 mov ecx,122Ch
22A5A4E call 00000000028468F0h
22A5A53 test al,al
22A5A55 jne short 00000000022A5A72h
22A5A57 test rdi,rdi
22A5A5A je near ptr 00000000022A5C68h
22A5A60 movss xmm1,dword ptr [rdi+1Ch]
22A5A65 mov eax,[rdi+20h]
22A5A68 movss xmm2,dword ptr [rdi+18h]
22A5A6D unpcklps xmm2,xmm1
22A5A70 jmp short 00000000022A5AA4h
22A5A72 xor edx,edx
22A5A74 mov ecx,122Ch
22A5A79 call 00000000028467E0h
22A5A7E test rax,rax
22A5A81 je near ptr 00000000022A5C92h
22A5A87 xor r9d,r9d
22A5A8A mov r8,rdi
22A5A8D mov rdx,rax
22A5A90 lea rcx,[rsp+0B0h]
22A5A98 call 0000000002827830h
22A5A9D movsd xmm2,qword ptr [rax]
22A5AA1 mov eax,[rax+8]
22A5AA4 test rsi,rsi
22A5AA7 je near ptr 00000000022A5C8Dh
22A5AAD movsd qword ptr [rsp+70h],xmm2
22A5AB3 mov [rsp+78h],eax
22A5AB7 xor r8d,r8d
22A5ABA lea rdx,[rsp+70h]
22A5ABF mov rcx,rsi
22A5AC2 call 00000000026D0B80h ; set_eulerAngles
22A5AC7 mov rax,[rsp+108h]
22A5ACF test rax,rax
22A5AD2 je near ptr 00000000022A5C88h
22A5AD8 cmp dword ptr [rax+3Ch],20h
22A5ADC jne near ptr 00000000022A5870h
22A5AE2 xor r8d,r8d
22A5AE5 lea rdx,[rsp+30h]
22A5AEA lea rcx,[rsp+0C0h]
22A5AF2 call 00000000023D84B0h
22A5AF7 movups xmm0,[rax]
22A5AFA movups [rsp+50h],xmm0
22A5AFF mov [rsp+80h],r15
22A5B07 lea rax,[rsp+50h]
22A5B0C mov [rsp+88h],rax
22A5B14 mov rcx,[rsp+30h]
22A5B19 test rcx,rcx
22A5B1C je near ptr 00000000022A5C7Dh
22A5B22 xor r8d,r8d
22A5B25 mov rdx,[rsp+108h]
22A5B2D call 00000000023D92C0h
22A5B32 mov rcx,[rsp+30h]
22A5B37 test rcx,rcx
22A5B3A je near ptr 00000000022A5C78h
22A5B40 xor r8d,r8d
22A5B43 mov rdx,[rsp+108h]
22A5B4B call 00000000023D9000h
22A5B50 mov rcx,[6F07A48h]
22A5B57 cmp dword ptr [rcx+0E0h],0
22A5B5E jne short 00000000022A5B65h
22A5B60 call 00000000006E3490h
22A5B65 xor ecx,ecx
22A5B67 call 000000000284D2C0h ; get_world
22A5B6C test rax,rax
22A5B6F je near ptr 00000000022A5C73h
22A5B75 mov rcx,[rax+60h]
22A5B79 test rcx,rcx
22A5B7C je near ptr 00000000022A5C6Eh
22A5B82 xor r9d,r9d
22A5B85 mov r8,[rsp+30h]
22A5B8A mov rdx,[6E52FA8h]
22A5B91 call 0000000002671CD0h
22A5B96 nop
22A5B97 mov rdx,[6EF1C40h]
22A5B9E lea rcx,[rsp+50h]
22A5BA3 call 0000000003686110h
22A5BA8 jmp near ptr 00000000022A5870h
22A5BAD mov rdx,[6EF1C40h]
22A5BB4 lea rcx,[rsp+50h]
22A5BB9 call 0000000003686110h
22A5BBE mov rcx,[rsp+80h]
22A5BC6 test rcx,rcx
22A5BC9 jne near ptr 00000000022A5C83h
22A5BCF xor r15d,r15d
22A5BD2 mov rbx,[rsp+48h]
22A5BD7 jmp near ptr 00000000022A5870h
22A5BDC cmp qword ptr [rbx],0
22A5BE0 je short 00000000022A5BF3h
22A5BE2 xor ecx,ecx
22A5BE4 mov r8,[rbx]
22A5BE7 mov rdx,[6DE5028h]
22A5BEE call 00000000000032F0h
22A5BF3 jmp short 00000000022A5C43h
22A5BF5 mov rax,[rsp+48h]
22A5BFA cmp qword ptr [rax],0
22A5BFE je short 00000000022A5C11h
22A5C00 xor ecx,ecx
22A5C02 mov r8,[rax]
22A5C05 mov rdx,[6DE5028h]
22A5C0C call 00000000000032F0h
22A5C11 mov rcx,[rsp+40h]
22A5C16 test rcx,rcx
22A5C19 jne near ptr 00000000022A5CCAh
22A5C1F jmp short 00000000022A5C43h
22A5C21 xor edx,edx
22A5C23 mov ecx,1295h
22A5C28 call 00000000028467E0h
22A5C2D test rax,rax
22A5C30 je short 00000000022A5C5Ch
22A5C32 xor r9d,r9d
22A5C35 mov r8,rbx
22A5C38 mov rdx,rdi
22A5C3B mov rcx,rax
22A5C3E call 00000000012FB340h
22A5C43 lea r11,[rsp+0D0h]
22A5C4B mov rbx,[r11+20h]
22A5C4F mov rsi,[r11+28h]
22A5C53 mov rsp,r11
22A5C56 pop r15
22A5C58 pop r14
22A5C5A pop rdi
22A5C5B ret
22A5C5C call 0000000000763330h
22A5C61 nop
22A5C62 call 0000000000763330h
22A5C67 nop
22A5C68 call 0000000000763330h
22A5C6D nop
22A5C6E call 0000000000763330h
22A5C73 call 0000000000763330h
22A5C78 call 0000000000763330h
22A5C7D call 0000000000763330h
22A5C82 nop
22A5C83 call 0000000000701080h
22A5C88 call 0000000000763330h
22A5C8D call 0000000000763330h
22A5C92 call 0000000000763330h
22A5C97 call 0000000000763330h
22A5C9C call 0000000000763330h
22A5CA1 call 0000000000763330h
22A5CA6 call 0000000000763330h
22A5CAB call 0000000000763330h
22A5CB0 call 0000000000763330h
22A5CB5 call 0000000000763330h
22A5CBA call 0000000000763330h
22A5CBF call 0000000000763330h
22A5CC4 call 0000000000763330h
22A5CC9 nop
22A5CCA call 0000000000701080h
22A5CCF int 3
22A5CD0 mov [rsp+8],rbx
22A5CD5 push rdi
22A5CD6 sub rsp,20h
22A5CDA cmp byte ptr [724D96Eh],0
22A5CE1 mov rbx,rdx
22A5CE4 mov rdi,rcx
22A5CE7 jne short 00000000022A5D38h
22A5CE9 lea rcx,[6E49708h]
22A5CF0 call 00000000007631B0h
22A5CF5 lea rcx,[6ED88F8h]
22A5CFC call 00000000007631B0h
22A5D01 lea rcx,[6EA33A8h]
22A5D08 call 00000000007631B0h
22A5D0D lea rcx,[6EDA6F8h]
22A5D14 call 00000000007631B0h
22A5D19 lea rcx,[6EAC868h]
22A5D20 call 00000000007631B0h
22A5D25 lea rcx,[6EED7B0h]
22A5D2C call 00000000007631B0h
22A5D31 mov byte ptr [724D96Eh],1
22A5D38 xor edx,edx
22A5D3A mov ecx,1241h
22A5D3F call 00000000028468F0h
22A5D44 test al,al
22A5D46 jne near ptr 00000000022A5E64h
22A5D4C mov rbx,[6EED7B0h]
22A5D53 mov r8,[6ED88F8h]
22A5D5A mov rdx,rbx
22A5D5D mov rcx,[6EAC868h]
22A5D64 call 0000000002CC2690h
22A5D69 mov rcx,[6E49708h]
22A5D70 cmp dword ptr [rcx+0E0h],0
22A5D77 jne short 00000000022A5D7Eh
22A5D79 call 00000000006E3490h
22A5D7E xor r8d,r8d
22A5D81 mov rdx,rbx
22A5D84 mov cl,8
22A5D86 call 0000000001DB50D0h
22A5D8B mov rcx,[6EDA6F8h]
22A5D92 cmp dword ptr [rcx+0E0h],0
22A5D99 jne short 00000000022A5DA0h
22A5D9B call 00000000006E3490h
22A5DA0 cmp byte ptr [7240030h],0
22A5DA7 jne short 00000000022A5DBCh
22A5DA9 lea rcx,[6EDA6F8h]
22A5DB0 call 00000000007631B0h
22A5DB5 mov byte ptr [7240030h],1
22A5DBC mov rcx,[6EDA6F8h]
22A5DC3 cmp dword ptr [rcx+0E0h],0
22A5DCA jne short 00000000022A5DD1h
22A5DCC call 00000000006E3490h
22A5DD1 mov rax,[6EDA6F8h]
22A5DD8 mov rcx,[rax+0B8h]
22A5DDF mov rcx,[rcx]
22A5DE2 test rcx,rcx
22A5DE5 je near ptr 00000000022A5E90h
22A5DEB xor edx,edx
22A5DED call 000000000228FBF0h
22A5DF2 xor ecx,ecx
22A5DF4 call 000000000458CED0h
22A5DF9 test rax,rax
22A5DFC je near ptr 00000000022A5E90h
22A5E02 xor edx,edx
22A5E04 mov rcx,rax
22A5E07 call 000000000458CD90h
22A5E0C mov rax,[6EA33A8h]
22A5E13 mov rax,[rax+20h]
22A5E17 test byte ptr [rax+132h],1
22A5E1E jne short 00000000022A5E28h
22A5E20 mov rcx,rax
22A5E23 call 00000000006E70D0h
22A5E28 mov rax,[rax+0C0h]
22A5E2F mov rax,[rax]
22A5E32 test byte ptr [rax+132h],1
22A5E39 jne short 00000000022A5E43h
22A5E3B mov rcx,rax
22A5E3E call 00000000006E70D0h
22A5E43 mov rax,[rax+0B8h]
22A5E4A mov rcx,[rax]
22A5E4D test rcx,rcx
22A5E50 je short 00000000022A5E59h
22A5E52 xor edx,edx
22A5E54 call 000000000284AAD0h ; ExitGameAndReturnToLogin
22A5E59 mov rbx,[rsp+30h]
22A5E5E add rsp,20h
22A5E62 pop rdi
22A5E63 ret
22A5E64 xor edx,edx
22A5E66 mov ecx,1241h
22A5E6B call 00000000028467E0h
22A5E70 test rax,rax
22A5E73 je short 00000000022A5E90h
22A5E75 xor r9d,r9d
22A5E78 mov r8,rbx
22A5E7B mov rdx,rdi
22A5E7E mov rcx,rax
22A5E81 mov rbx,[rsp+30h]
22A5E86 add rsp,20h
22A5E8A pop rdi
22A5E8B jmp near ptr 00000000012FB340h
22A5E90 call 0000000000763330h
22A5E95 int 3
22A5E96 int 3
22A5E97 int 3
22A5E98 int 3
22A5E99 int 3
22A5E9A int 3
22A5E9B int 3
22A5E9C int 3
22A5E9D int 3
22A5E9E int 3
22A5E9F int 3
22A5EA0 mov [rsp+8],rbx
22A5EA5 mov [rsp+10h],rsi
22A5EAA push rdi
22A5EAB sub rsp,30h
22A5EAF cmp byte ptr [724D972h],0
22A5EB6 mov rbx,rdx
22A5EB9 mov rdi,rcx
22A5EBC jne short 00000000022A5ED1h
22A5EBE lea rcx,[6F07A48h]
22A5EC5 call 00000000007631B0h
22A5ECA mov byte ptr [724D972h],1
22A5ED1 xor esi,esi
22A5ED3 xor edx,edx
22A5ED5 mov ecx,128Ch
22A5EDA mov [rsp+58h],rsi
22A5EDF call 00000000028468F0h
22A5EE4 test al,al
22A5EE6 jne near ptr 00000000022A605Eh
22A5EEC test rbx,rbx
22A5EEF je near ptr 00000000022A6090h
22A5EF5 mov rcx,[6F07A48h]
22A5EFC mov rdi,[rbx+18h]
22A5F00 cmp [rcx+0E0h],esi
22A5F06 jne short 00000000022A5F0Dh
22A5F08 call 00000000006E3490h
22A5F0D xor ecx,ecx
22A5F0F call 000000000284D2C0h ; get_world
22A5F14 test rax,rax
22A5F17 je near ptr 00000000022A6090h
22A5F1D xor edx,edx
22A5F1F mov rcx,rax
22A5F22 call 0000000002663730h ; get_curLevelId
22A5F27 xor r8d,r8d
22A5F2A mov rdx,rax
22A5F2D mov rcx,rdi
22A5F30 call 0000000004309B80h
22A5F35 test al,al
22A5F37 jne near ptr 00000000022A6007h
22A5F3D mov rcx,[6F07A48h]
22A5F44 cmp [rcx+0E0h],esi
22A5F4A jne short 00000000022A5F51h
22A5F4C call 00000000006E3490h
22A5F51 xor ecx,ecx
22A5F53 call 000000000284D2C0h ; get_world
22A5F58 test rax,rax
22A5F5B je near ptr 00000000022A6090h
22A5F61 mov rcx,[rax+190h]
22A5F68 test rcx,rcx
22A5F6B je near ptr 00000000022A6090h
22A5F71 mov rdx,[rbx+20h]
22A5F75 xor r8d,r8d
22A5F78 call 0000000002627D30h
22A5F7D xor ecx,ecx
22A5F7F call 000000000284D2C0h ; get_world
22A5F84 test rax,rax
22A5F87 je near ptr 00000000022A6090h
22A5F8D mov rdx,[rbx+20h]
22A5F91 lea r8,[rsp+58h]
22A5F96 xor r9d,r9d
22A5F99 mov [rsp+20h],rsi
22A5F9E mov rcx,rax
22A5FA1 call 0000000002660FD0h ; TryGetEntityById
22A5FA6 test al,al
22A5FA8 je short 00000000022A6007h
22A5FAA mov rcx,[rsp+58h]
22A5FAF test rcx,rcx
22A5FB2 je near ptr 00000000022A6090h
22A5FB8 mov rdi,[rcx+30h]
22A5FBC xor r8d,r8d
22A5FBF mov esi,[rcx+38h]
22A5FC2 mov dl,1
22A5FC4 mov ebx,[rcx+3Ch]
22A5FC7 call 000000000270BDF0h
22A5FCC cmp ebx,10h
22A5FCF jne short 00000000022A6017h
22A5FD1 mov rcx,[6F07A48h]
22A5FD8 cmp dword ptr [rcx+0E0h],0
22A5FDF jne short 00000000022A5FE6h
22A5FE1 call 00000000006E3490h
22A5FE6 xor ecx,ecx
22A5FE8 call 000000000284D2C0h ; get_world
22A5FED test rax,rax
22A5FF0 je near ptr 00000000022A6090h
22A5FF6 xor r9d,r9d
22A5FF9 mov r8d,esi
22A5FFC mov rdx,rdi
22A5FFF mov rcx,rax
22A6002 call 000000000265E8E0h ; SpawnEnemy
22A6007 mov rbx,[rsp+40h]
22A600C mov rsi,[rsp+48h]
22A6011 add rsp,30h
22A6015 pop rdi
22A6016 ret
22A6017 cmp ebx,20h
22A601A jne short 00000000022A6007h
22A601C mov rcx,[6F07A48h]
22A6023 cmp dword ptr [rcx+0E0h],0
22A602A jne short 00000000022A6031h
22A602C call 00000000006E3490h
22A6031 xor ecx,ecx
22A6033 call 000000000284D2C0h ; get_world
22A6038 test rax,rax
22A603B je short 00000000022A6090h
22A603D xor r9d,r9d
22A6040 mov r8d,esi
22A6043 mov rdx,rdi
22A6046 mov rcx,rax
22A6049 call 000000000265F280h ; SpawnInteractive
22A604E mov rbx,[rsp+40h]
22A6053 mov rsi,[rsp+48h]
22A6058 add rsp,30h
22A605C pop rdi
22A605D ret
22A605E xor edx,edx
22A6060 mov ecx,128Ch
22A6065 call 00000000028467E0h
22A606A test rax,rax
22A606D je short 00000000022A6090h
22A606F xor r9d,r9d
22A6072 mov r8,rbx
22A6075 mov rdx,rdi
22A6078 mov rcx,rax
22A607B call 00000000012FB340h
22A6080 mov rbx,[rsp+40h]
22A6085 mov rsi,[rsp+48h]
22A608A add rsp,30h
22A608E pop rdi
22A608F ret
22A6090 call 0000000000763330h
22A6095 int 3
22A6096 int 3
22A6097 int 3
22A6098 int 3
22A6099 int 3
22A609A int 3
22A609B int 3
22A609C int 3
22A609D int 3
22A609E int 3
22A609F int 3
22A60A0 mov [rsp+8],rbx
22A60A5 push rdi
22A60A6 sub rsp,20h
22A60AA cmp byte ptr [724D975h],0
22A60B1 mov rbx,rdx
22A60B4 mov rdi,rcx
22A60B7 jne short 00000000022A60CCh
22A60B9 lea rcx,[6F07A48h]
22A60C0 call 00000000007631B0h
22A60C5 mov byte ptr [724D975h],1
22A60CC xor edx,edx
22A60CE mov ecx,1297h
22A60D3 call 00000000028468F0h
22A60D8 test al,al
22A60DA jne short 00000000022A6113h
22A60DC mov rcx,[6F07A48h]
22A60E3 cmp dword ptr [rcx+0E0h],0
22A60EA jne short 00000000022A60F1h
22A60EC call 00000000006E3490h
22A60F1 xor ecx,ecx
22A60F3 call 000000000284D2C0h ; get_world
22A60F8 test rbx,rbx
22A60FB je short 00000000022A613Fh
22A60FD test rax,rax
22A6100 je short 00000000022A613Fh
22A6102 mov ecx,[rbx+18h]
22A6105 mov [rax+30h],ecx
22A6108 mov rbx,[rsp+30h]
22A610D add rsp,20h
22A6111 pop rdi
22A6112 ret
22A6113 xor edx,edx
22A6115 mov ecx,1297h
22A611A call 00000000028467E0h
22A611F test rax,rax
22A6122 je short 00000000022A613Fh
22A6124 xor r9d,r9d
22A6127 mov r8,rbx
22A612A mov rdx,rdi
22A612D mov rcx,rax
22A6130 mov rbx,[rsp+30h]
22A6135 add rsp,20h
22A6139 pop rdi
22A613A jmp near ptr 00000000012FB340h
22A613F call 0000000000763330h
22A6144 int 3
22A6145 int 3
22A6146 int 3
22A6147 int 3
22A6148 int 3
22A6149 int 3
22A614A int 3
22A614B int 3
22A614C int 3
22A614D int 3
22A614E int 3
22A614F int 3
22A6150 mov [rsp+8],rbx
22A6155 push rdi
22A6156 sub rsp,50h
22A615A mov rbx,rdx
22A615D mov rdi,rcx
22A6160 cmp byte ptr [724D976h],0
22A6167 jne short 00000000022A6194h
22A6169 lea rcx,[6F07A48h]
22A6170 call 00000000007631B0h
22A6175 lea rcx,[6EF1C40h]
22A617C call 00000000007631B0h
22A6181 lea rcx,[6E551D8h]
22A6188 call 00000000007631B0h
22A618D mov byte ptr [724D976h],1
22A6194 mov qword ptr [rsp+78h],0
22A619D xorps xmm0,xmm0
22A61A0 movups [rsp+28h],xmm0
22A61A5 xor edx,edx
22A61A7 mov ecx,1299h
22A61AC call 00000000028468F0h
22A61B1 test al,al
22A61B3 jne near ptr 00000000022A62E0h
22A61B9 mov rcx,[6F07A48h]
22A61C0 cmp dword ptr [rcx+0E0h],0
22A61C7 jne short 00000000022A61CEh
22A61C9 call 00000000006E3490h
22A61CE xor ecx,ecx
22A61D0 call 000000000284D2C0h ; get_world
22A61D5 test rax,rax
22A61D8 je near ptr 00000000022A630Dh
22A61DE xor edx,edx
22A61E0 mov rcx,rax
22A61E3 call 000000000265D0A0h ; OnRevive
22A61E8 xor ecx,ecx
22A61EA call 000000000284CBB0h ; get_playerController
22A61EF test rax,rax
22A61F2 je near ptr 00000000022A630Dh
22A61F8 xor edx,edx
22A61FA mov rcx,rax
22A61FD call 0000000002713180h
22A6202 xor r8d,r8d
22A6205 lea rdx,[rsp+78h]
22A620A lea rcx,[rsp+38h]
22A620F call 00000000023D84B0h
22A6214 movups xmm0,[rax]
22A6217 movups [rsp+28h],xmm0
22A621C mov qword ptr [rsp+38h],0
22A6225 lea rax,[rsp+28h]
22A622A mov [rsp+40h],rax
22A622F mov rcx,[6F07A48h]
22A6236 cmp dword ptr [rcx+0E0h],0
22A623D jne short 00000000022A6244h
22A623F call 00000000006E3490h
22A6244 xor ecx,ecx
22A6246 call 000000000284D2C0h ; get_world
22A624B test rax,rax
22A624E je near ptr 00000000022A6319h
22A6254 mov rcx,[rax+60h]
22A6258 test rcx,rcx
22A625B je near ptr 00000000022A6313h
22A6261 xor r9d,r9d
22A6264 mov r8,[rsp+78h]
22A6269 mov rdx,[6E551D8h]
22A6270 call 0000000002672310h
