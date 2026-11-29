FUNCTION RestAtCampfire 22A08D0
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
22A10F4 mov r8,rdi
22A10F7 mov rdx,rsi
22A10FA mov rcx,rax
22A10FD mov rbx,[rsp+30h]
22A1102 mov rsi,[rsp+38h]
22A1107 add rsp,20h
22A110B pop rdi
22A110C jmp near ptr 0000000001D9F790h
22A1111 call 0000000000763330h
22A1116 int 3
22A1117 int 3
22A1118 int 3
22A1119 int 3
22A111A int 3
22A111B int 3
22A111C int 3
22A111D int 3
22A111E int 3
22A111F int 3
22A1120 mov [rsp+10h],rbp
22A1125 mov [rsp+18h],rsi
22A112A mov [rsp+20h],rdi
22A112F push r14
22A1131 sub rsp,40h
22A1135 cmp byte ptr [724D963h],0
22A113C movzx esi,r9b
22A1140 mov rdi,r8
22A1143 mov rbp,rdx
22A1146 mov r14,rcx
22A1149 jne short 00000000022A115Eh
22A114B lea rcx,[6F54780h]
22A1152 call 00000000007631B0h
22A1157 mov byte ptr [724D963h],1
22A115E xor edx,edx
22A1160 mov [rsp+50h],rbx
22A1165 mov ecx,1225h
22A116A call 00000000028468F0h
22A116F test al,al
22A1171 jne near ptr 00000000022A1201h
22A1177 mov rcx,[6F54780h]
22A117E call 00000000006FACF0h
22A1183 mov rbx,rax
22A1186 test rax,rax
22A1189 je near ptr 00000000022A1246h
22A118F xor edx,edx
22A1191 mov rcx,rax
22A1194 call 0000000001EE83A0h
22A1199 mov ecx,[rdi+8]
22A119C xor edx,edx
22A119E movsd xmm0,qword ptr [rdi]
22A11A2 mov [rsp+38h],ecx
22A11A6 lea rcx,[rsp+30h]
22A11AB movsd qword ptr [rsp+30h],xmm0
22A11B1 call 00000000022AD250h
22A11B6 lea rcx,[rbx+20h]
22A11BA mov [rbx+20h],rax
22A11BE mov rdx,rax
22A11C1 call 0000000000762CD0h
22A11C6 xor r8d,r8d
22A11C9 mov rdx,rbp
22A11CC mov rcx,rbx
22A11CF call 0000000001EE87D0h
22A11D4 xor r8d,r8d
22A11D7 mov [rbx+28h],sil
22A11DB mov rdx,rbx
22A11DE mov rcx,r14
22A11E1 call 0000000002860290h ; SendMsg
22A11E6 mov rbx,[rsp+50h]
22A11EB mov rbp,[rsp+58h]
22A11F0 mov rsi,[rsp+60h]
22A11F5 mov rdi,[rsp+68h]
22A11FA add rsp,40h
22A11FE pop r14
22A1200 ret
22A1201 xor edx,edx
22A1203 mov ecx,1225h
22A1208 call 00000000028467E0h
22A120D test rax,rax
22A1210 je short 00000000022A1246h
22A1212 mov ecx,[rdi+8]
22A1215 lea r9,[rsp+30h]
22A121A movsd xmm0,qword ptr [rdi]
22A121E mov r8,rbp
22A1221 mov [rsp+38h],ecx
22A1225 mov rdx,r14
22A1228 mov rcx,rax
22A122B mov qword ptr [rsp+28h],0
22A1234 movsd qword ptr [rsp+30h],xmm0
22A123A mov [rsp+20h],sil
22A123F call 0000000002769050h
22A1244 jmp short 00000000022A11E6h
22A1246 call 0000000000763330h
22A124B int 3
22A124C int 3
22A124D int 3
22A124E int 3
22A124F int 3
22A1250 mov [rsp+18h],rbp
22A1255 push rdi
22A1256 push r14
22A1258 push r15
22A125A sub rsp,50h
22A125E cmp byte ptr [724D987h],0
22A1265 mov rdi,r9
22A1268 mov rbp,r8
22A126B mov r14,rdx
22A126E mov r15,rcx
22A1271 jne short 00000000022A12B6h
22A1273 lea rcx,[6F52808h]
22A127A call 00000000007631B0h
22A127F lea rcx,[6E91738h]
22A1286 call 00000000007631B0h
22A128B lea rcx,[6E91980h]
22A1292 call 00000000007631B0h
22A1297 lea rcx,[6E516F0h]
22A129E call 00000000007631B0h
22A12A3 lea rcx,[6E52010h]
22A12AA call 00000000007631B0h
22A12AF mov byte ptr [724D987h],1
22A12B6 mov [rsp+70h],rbx
22A12BB xor edx,edx
22A12BD mov ecx,12F1h
22A12C2 mov [rsp+78h],rsi
22A12C7 call 00000000028468F0h
22A12CC test al,al
22A12CE jne near ptr 00000000022A146Dh
22A12D4 mov rcx,[6F52808h]
22A12DB call 00000000006FACF0h
22A12E0 mov rsi,rax
22A12E3 test rax,rax
22A12E6 je near ptr 00000000022A14C9h
22A12EC xor edx,edx
22A12EE mov rcx,rax
22A12F1 call 0000000001ECE660h
22A12F6 mov rcx,[rsi+18h]
22A12FA test rcx,rcx
22A12FD je near ptr 00000000022A14C9h
22A1303 mov r8,[6E516F0h]
22A130A mov edx,1
22A130F call 000000000363C4D0h
22A1314 mov rcx,[6E91738h]
22A131B call 00000000006FACF0h
22A1320 mov rbx,rax
22A1323 test rax,rax
22A1326 je near ptr 00000000022A14C9h
22A132C xor edx,edx
22A132E mov rcx,rax
22A1331 call 00000000007CCEB0h ; .ctor
22A1336 mov ecx,[rbp+8]
22A1339 xor edx,edx
22A133B movsd xmm0,qword ptr [rbp]
22A1340 mov [rsp+38h],ecx
22A1344 lea rcx,[rsp+30h]
22A1349 movsd qword ptr [rsp+30h],xmm0
22A134F call 00000000022AD250h
22A1354 lea rcx,[rbx+18h]
22A1358 mov [rbx+18h],rax
22A135C mov rdx,rax
22A135F call 0000000000762CD0h
22A1364 movsd xmm0,qword ptr [rdi]
22A1368 lea rcx,[rsp+30h]
22A136D mov eax,[rdi+8]
22A1370 xor edx,edx
22A1372 movsd qword ptr [rsp+30h],xmm0
22A1378 mov [rsp+38h],eax
22A137C call 00000000022AD250h
22A1381 lea rcx,[rbx+20h]
22A1385 mov [rbx+20h],rax
22A1389 mov rdx,rax
22A138C call 0000000000762CD0h
22A1391 cmp byte ptr [723BAE5h],0
22A1398 jne short 00000000022A13ADh
22A139A lea rcx,[6F06500h]
22A13A1 call 00000000007631B0h
22A13A6 mov byte ptr [723BAE5h],1
22A13AD mov rax,[6F06500h]
22A13B4 lea rcx,[rsp+30h]
22A13B9 xor edx,edx
22A13BB mov rax,[rax+0B8h]
22A13C2 movsd xmm0,qword ptr [rax]
22A13C6 mov eax,[rax+8]
22A13C9 movsd qword ptr [rsp+30h],xmm0
22A13CF mov [rsp+38h],eax
22A13D3 call 00000000022AD250h
22A13D8 lea rcx,[rbx+28h]
22A13DC mov [rbx+28h],rax
22A13E0 mov rdx,rax
22A13E3 call 0000000000762CD0h
22A13E8 mov dword ptr [rbx+30h],3
22A13EF mov rcx,[6E91980h]
22A13F6 call 00000000006FACF0h
22A13FB mov rdi,rax
22A13FE test rax,rax
22A1401 je near ptr 00000000022A14C9h
22A1407 xor edx,edx
22A1409 mov rcx,rax
22A140C call 00000000007CCEB0h ; .ctor
22A1411 lea rcx,[rdi+20h]
22A1415 mov [rdi+18h],r14
22A1419 mov rdx,rbx
22A141C mov [rdi+20h],rbx
22A1420 call 0000000000762CD0h
22A1425 mov rcx,[rsi+18h]
22A1429 test rcx,rcx
22A142C je near ptr 00000000022A14C9h
22A1432 mov r9,[6E52010h]
22A1439 mov r8,rdi
22A143C xor edx,edx
22A143E call 0000000003641560h
22A1443 xor r8d,r8d
22A1446 mov rdx,rsi
22A1449 mov rcx,r15
22A144C call 0000000002860290h ; SendMsg
22A1451 mov rsi,[rsp+78h]
22A1456 mov rbx,[rsp+70h]
22A145B mov rbp,[rsp+80h]
22A1463 add rsp,50h
22A1467 pop r15
22A1469 pop r14
22A146B pop rdi
22A146C ret
22A146D xor edx,edx
22A146F mov ecx,12F1h
22A1474 call 00000000028467E0h
22A1479 test rax,rax
22A147C je short 00000000022A14C9h
22A147E mov ecx,[rdi+8]
22A1481 lea r9,[rsp+40h]
22A1486 movsd xmm0,qword ptr [rdi]
22A148A mov r8,r14
22A148D mov [rsp+38h],ecx
22A1491 mov rdx,r15
22A1494 mov ecx,[rbp+8]
22A1497 mov [rsp+48h],ecx
22A149B lea rcx,[rsp+30h]
22A14A0 movsd qword ptr [rsp+30h],xmm0
22A14A6 movsd xmm0,qword ptr [rbp]
22A14AB mov qword ptr [rsp+28h],0
22A14B4 mov [rsp+20h],rcx
22A14B9 mov rcx,rax
22A14BC movsd qword ptr [rsp+40h],xmm0
22A14C2 call 000000000277B2B0h
22A14C7 jmp short 00000000022A1451h
22A14C9 call 0000000000763330h
22A14CE int 3
22A14CF int 3
22A14D0 mov [rsp+10h],rsi
22A14D5 push rdi
22A14D6 sub rsp,20h
22A14DA cmp byte ptr [724D967h],0
22A14E1 movzx edi,dl
22A14E4 mov rsi,rcx
22A14E7 jne short 00000000022A1520h
22A14E9 lea rcx,[6F55E00h]
22A14F0 call 00000000007631B0h
22A14F5 lea rcx,[6F21798h]
22A14FC call 00000000007631B0h
22A1501 lea rcx,[6E49708h]
22A1508 call 00000000007631B0h
22A150D lea rcx,[6EEDAA0h]
22A1514 call 00000000007631B0h
22A1519 mov byte ptr [724D967h],1
22A1520 xor edx,edx
22A1522 mov [rsp+30h],rbx
22A1527 mov ecx,892h
22A152C call 00000000028468F0h
22A1531 test al,al
22A1533 jne short 00000000022A15A2h
22A1535 mov rcx,[6E49708h]
22A153C cmp dword ptr [rcx+0E0h],0
22A1543 jne short 00000000022A154Ah
22A1545 call 00000000006E3490h
22A154A mov r9,[6F21798h]
22A1551 movzx r8d,dil
22A1555 mov rdx,[6EEDAA0h]
22A155C mov cl,4
22A155E call 0000000002C64200h
22A1563 mov rcx,[6F55E00h]
22A156A call 00000000006FACF0h
22A156F mov rbx,rax
22A1572 test rax,rax
22A1575 je short 00000000022A15D4h
22A1577 xor edx,edx
22A1579 mov rcx,rax
22A157C call 00000000007CCEB0h ; .ctor
22A1581 xor r8d,r8d
22A1584 mov [rbx+18h],dil
22A1588 mov rdx,rbx
22A158B mov rcx,rsi
22A158E mov rbx,[rsp+30h]
22A1593 mov rsi,[rsp+38h]
22A1598 add rsp,20h
22A159C pop rdi
22A159D jmp near ptr 0000000002860290h ; SendMsg
22A15A2 xor edx,edx
22A15A4 mov ecx,892h
22A15A9 call 00000000028467E0h
22A15AE test rax,rax
22A15B1 je short 00000000022A15D4h
22A15B3 xor r9d,r9d
22A15B6 movzx r8d,dil
22A15BA mov rdx,rsi
22A15BD mov rcx,rax
22A15C0 mov rbx,[rsp+30h]
22A15C5 mov rsi,[rsp+38h]
22A15CA add rsp,20h
22A15CE pop rdi
22A15CF jmp near ptr 00000000012F88D0h
22A15D4 call 0000000000763330h
22A15D9 int 3
22A15DA int 3
22A15DB int 3
22A15DC int 3
22A15DD int 3
22A15DE int 3
22A15DF int 3
22A15E0 push rdi
22A15E2 sub rsp,20h
22A15E6 cmp byte ptr [724D988h],0
22A15ED mov rdi,rcx
22A15F0 jne short 00000000022A1605h
22A15F2 lea rcx,[6F56700h]
22A15F9 call 00000000007631B0h
22A15FE mov byte ptr [724D988h],1
22A1605 xor edx,edx
22A1607 mov [rsp+30h],rbx
22A160C mov ecx,12F2h
22A1611 call 00000000028468F0h
22A1616 test al,al
22A1618 jne short 00000000022A1650h
22A161A mov rcx,[6F56700h]
22A1621 call 00000000006FACF0h
22A1626 mov rbx,rax
22A1629 test rax,rax
22A162C je short 00000000022A1679h
22A162E xor edx,edx
22A1630 mov rcx,rax
22A1633 call 00000000007CCEB0h ; .ctor
22A1638 xor r8d,r8d
22A163B mov rdx,rbx
22A163E mov rcx,rdi
22A1641 mov rbx,[rsp+30h]
22A1646 add rsp,20h
22A164A pop rdi
22A164B jmp near ptr 0000000002860290h ; SendMsg
22A1650 xor edx,edx
22A1652 mov ecx,12F2h
22A1657 call 00000000028467E0h
22A165C test rax,rax
22A165F je short 00000000022A1679h
22A1661 xor r8d,r8d
22A1664 mov rdx,rdi
22A1667 mov rcx,rax
22A166A mov rbx,[rsp+30h]
22A166F add rsp,20h
22A1673 pop rdi
22A1674 jmp near ptr 00000000012EFA00h
22A1679 call 0000000000763330h
22A167E int 3
22A167F int 3
22A1680 mov [rsp+10h],rsi
22A1685 push rdi
22A1686 sub rsp,30h
22A168A cmp byte ptr [724D968h],0
22A1691 mov rdi,rdx
22A1694 mov rsi,rcx
22A1697 jne short 00000000022A16ACh
22A1699 lea rcx,[6F56B80h]
22A16A0 call 00000000007631B0h
22A16A5 mov byte ptr [724D968h],1
22A16AC xor edx,edx
22A16AE mov [rsp+40h],rbx
22A16B3 mov ecx,1236h
22A16B8 call 00000000028468F0h
22A16BD test al,al
22A16BF jne short 00000000022A172Dh
22A16C1 mov rcx,[6F56B80h]
22A16C8 call 00000000006FACF0h
22A16CD mov rbx,rax
22A16D0 test rax,rax
22A16D3 je near ptr 00000000022A1772h
22A16D9 xor edx,edx
22A16DB mov rcx,rax
22A16DE call 00000000007CCEB0h ; .ctor
22A16E3 mov ecx,[rdi+8]
22A16E6 xor edx,edx
22A16E8 movsd xmm0,qword ptr [rdi]
22A16EC mov [rsp+28h],ecx
22A16F0 lea rcx,[rsp+20h]
22A16F5 movsd qword ptr [rsp+20h],xmm0
22A16FB call 00000000022AD250h
22A1700 lea rcx,[rbx+18h]
22A1704 mov [rbx+18h],rax
22A1708 mov rdx,rax
22A170B call 0000000000762CD0h
22A1710 xor r8d,r8d
22A1713 mov rdx,rbx
22A1716 mov rcx,rsi
22A1719 mov rbx,[rsp+40h]
22A171E mov rsi,[rsp+48h]
22A1723 add rsp,30h
22A1727 pop rdi
22A1728 jmp near ptr 0000000002860290h ; SendMsg
22A172D xor edx,edx
22A172F mov ecx,1236h
22A1734 call 00000000028467E0h
22A1739 test rax,rax
22A173C je short 00000000022A1772h
22A173E mov ecx,[rdi+8]
22A1741 lea r8,[rsp+20h]
22A1746 movsd xmm0,qword ptr [rdi]
22A174A xor r9d,r9d
22A174D mov [rsp+28h],ecx
22A1751 mov rdx,rsi
22A1754 mov rcx,rax
22A1757 movsd qword ptr [rsp+20h],xmm0
22A175D call 000000000280BB50h
22A1762 mov rbx,[rsp+40h]
22A1767 mov rsi,[rsp+48h]
22A176C add rsp,30h
22A1770 pop rdi
22A1771 ret
22A1772 call 0000000000763330h
22A1777 int 3
22A1778 int 3
22A1779 int 3
22A177A int 3
22A177B int 3
22A177C int 3
22A177D int 3
22A177E int 3
22A177F int 3
22A1780 mov [rsp+10h],rsi
22A1785 push rdi
22A1786 sub rsp,20h
22A178A cmp byte ptr [724D986h],0
22A1791 movzx edi,dl
22A1794 mov rsi,rcx
22A1797 jne short 00000000022A17ACh
22A1799 lea rcx,[6F55740h]
22A17A0 call 00000000007631B0h
22A17A5 mov byte ptr [724D986h],1
22A17AC xor edx,edx
22A17AE mov [rsp+30h],rbx
22A17B3 mov ecx,12F0h
22A17B8 call 00000000028468F0h
22A17BD test al,al
22A17BF jne short 00000000022A1800h
22A17C1 mov rcx,[6F55740h]
22A17C8 call 00000000006FACF0h
22A17CD mov rbx,rax
22A17D0 test rax,rax
22A17D3 je short 00000000022A1832h
22A17D5 xor edx,edx
22A17D7 mov rcx,rax
22A17DA call 00000000007CCEB0h ; .ctor
22A17DF xor r8d,r8d
22A17E2 mov [rbx+18h],dil
22A17E6 mov rdx,rbx
22A17E9 mov rcx,rsi
22A17EC mov rbx,[rsp+30h]
22A17F1 mov rsi,[rsp+38h]
22A17F6 add rsp,20h
22A17FA pop rdi
22A17FB jmp near ptr 0000000002860290h ; SendMsg
22A1800 xor edx,edx
22A1802 mov ecx,12F0h
22A1807 call 00000000028467E0h
22A180C test rax,rax
22A180F je short 00000000022A1832h
22A1811 xor r9d,r9d
22A1814 movzx r8d,dil
22A1818 mov rdx,rsi
22A181B mov rcx,rax
22A181E mov rbx,[rsp+30h]
22A1823 mov rsi,[rsp+38h]
22A1828 add rsp,20h
22A182C pop rdi
22A182D jmp near ptr 00000000012F88D0h
22A1832 call 0000000000763330h
22A1837 int 3
22A1838 int 3
22A1839 int 3
22A183A int 3
22A183B int 3
22A183C int 3
22A183D int 3
22A183E int 3
22A183F int 3
22A1840 mov [rsp+10h],rbp
22A1845 mov [rsp+18h],rsi
22A184A push rdi
22A184B sub rsp,30h
22A184F cmp byte ptr [724D991h],0
22A1856 movzx edi,r8b
22A185A mov rsi,rdx
22A185D mov rbp,rcx
22A1860 jne short 00000000022A1875h
22A1862 lea rcx,[6F57480h]
22A1869 call 00000000007631B0h
22A186E mov byte ptr [724D991h],1
22A1875 xor edx,edx
22A1877 mov [rsp+40h],rbx
22A187C mov ecx,1301h
22A1881 call 00000000028468F0h
22A1886 test al,al
22A1888 jne short 00000000022A18D3h
22A188A mov rcx,[6F57480h]
22A1891 call 00000000006FACF0h
22A1896 mov rbx,rax
22A1899 test rax,rax
22A189C je short 00000000022A1901h
22A189E xor edx,edx
22A18A0 mov rcx,rax
22A18A3 call 00000000007CCEB0h ; .ctor
22A18A8 xor r8d,r8d
22A18AB mov [rbx+18h],dil
22A18AF mov rdx,rbx
22A18B2 mov [rbx+20h],rsi
22A18B6 mov rcx,rbp
22A18B9 call 0000000002860290h ; SendMsg
22A18BE mov rbx,[rsp+40h]
22A18C3 mov rbp,[rsp+48h]
22A18C8 mov rsi,[rsp+50h]
22A18CD add rsp,30h
22A18D1 pop rdi
22A18D2 ret
22A18D3 xor edx,edx
22A18D5 mov ecx,1301h
22A18DA call 00000000028467E0h
22A18DF test rax,rax
22A18E2 je short 00000000022A1901h
22A18E4 movzx r9d,dil
22A18E8 mov qword ptr [rsp+20h],0
22A18F1 mov r8,rsi
22A18F4 mov rdx,rbp
22A18F7 mov rcx,rax
22A18FA call 000000000277B7C0h
22A18FF jmp short 00000000022A18BEh
22A1901 call 0000000000763330h
22A1906 int 3
22A1907 int 3
22A1908 int 3
22A1909 int 3
22A190A int 3
22A190B int 3
22A190C int 3
22A190D int 3
22A190E int 3
22A190F int 3
22A1910 mov [rsp+10h],rbp
22A1915 mov [rsp+18h],rsi
22A191A mov [rsp+20h],rdi
22A191F push r14
22A1921 sub rsp,30h
22A1925 cmp byte ptr [724D989h],0
22A192C movzx edi,r9b
22A1930 mov rsi,r8
22A1933 mov ebp,edx
22A1935 mov r14,rcx
22A1938 jne short 00000000022A194Dh
22A193A lea rcx,[6F57000h]
22A1941 call 00000000007631B0h
22A1946 mov byte ptr [724D989h],1
22A194D xor edx,edx
22A194F mov [rsp+40h],rbx
22A1954 mov ecx,12F3h
22A1959 call 00000000028468F0h
22A195E test al,al
22A1960 jne short 00000000022A19BEh
22A1962 mov rcx,[6F57000h]
22A1969 call 00000000006FACF0h
22A196E mov rbx,rax
22A1971 test rax,rax
22A1974 je short 00000000022A19F0h
22A1976 xor edx,edx
22A1978 mov rcx,rax
22A197B call 0000000001ED3D70h
22A1980 xor r8d,r8d
22A1983 mov rdx,rsi
22A1986 mov rcx,rbx
22A1989 call 0000000001ED4120h
22A198E xor r8d,r8d
22A1991 mov [rbx+20h],ebp
22A1994 mov rdx,rbx
22A1997 mov [rbx+24h],dil
22A199B mov rcx,r14
22A199E call 0000000002860290h ; SendMsg
22A19A3 mov rbx,[rsp+40h]
22A19A8 mov rbp,[rsp+48h]
22A19AD mov rsi,[rsp+50h]
22A19B2 mov rdi,[rsp+58h]
22A19B7 add rsp,30h
22A19BB pop r14
22A19BD ret
22A19BE xor edx,edx
22A19C0 mov ecx,12F3h
22A19C5 call 00000000028467E0h
22A19CA test rax,rax
22A19CD je short 00000000022A19F0h
22A19CF mov qword ptr [rsp+28h],0
22A19D8 mov r9,rsi
22A19DB mov r8d,ebp
22A19DE mov [rsp+20h],dil
22A19E3 mov rdx,r14
22A19E6 mov rcx,rax
22A19E9 call 000000000212B680h
22A19EE jmp short 00000000022A19A3h
22A19F0 call 0000000000763330h
22A19F5 int 3
22A19F6 int 3
22A19F7 int 3
22A19F8 int 3
22A19F9 int 3
22A19FA int 3
22A19FB int 3
22A19FC int 3
22A19FD int 3
22A19FE int 3
22A19FF int 3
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
