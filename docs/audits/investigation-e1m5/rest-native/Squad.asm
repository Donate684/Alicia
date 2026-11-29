FUNCTION OnServerSpawnSquad 273D990
273D990 mov [rsp+8],rbx
273D995 push rdi
273D996 sub rsp,40h
273D99A mov rdi,rdx
273D99D mov rbx,rcx
273D9A0 xor edx,edx
273D9A2 mov ecx,12A7h
273D9A7 call 00000000028468F0h
273D9AC test al,al
273D9AE jne near ptr 000000000273DACBh
273D9B4 lea rcx,[rbx+30h]
273D9B8 mov [rbx+30h],rdi
273D9BC mov rdx,rdi
273D9BF call 0000000000762CD0h
273D9C4 test rdi,rdi
273D9C7 je near ptr 000000000273DAF7h
273D9CD cmp dword ptr [rdi+50h],4
273D9D1 ja near ptr 000000000273DA97h
273D9D7 cmp byte ptr [724FADFh],0
273D9DE jne short 000000000273D9F3h
273D9E0 lea rcx,[6F07A48h]
273D9E7 call 00000000007631B0h
273D9EC mov byte ptr [724FADFh],1
273D9F3 xor edx,edx
273D9F5 mov ecx,12A8h
273D9FA call 00000000028468F0h
273D9FF test al,al
273DA01 jne near ptr 000000000273DAA2h
273DA07 cmp qword ptr [rbx+30h],0
273DA0C je near ptr 000000000273DA97h
273DA12 xor r8d,r8d
273DA15 lea rcx,[rsp+30h]
273DA1A mov rdx,rbx
273DA1D call 0000000002741910h ; _GetNewMainPos
273DA22 mov rcx,[6F07A48h]
273DA29 movsd xmm0,qword ptr [rax]
273DA2D cmp dword ptr [rcx+0E0h],0
273DA34 mov edi,[rax+8]
273DA37 movsd qword ptr [rsp+68h],xmm0
273DA3D jne short 000000000273DA44h
273DA3F call 00000000006E3490h
273DA44 xor ecx,ecx
273DA46 call 000000000284D2C0h ; get_world
273DA4B test rax,rax
273DA4E je near ptr 000000000273DAF7h
273DA54 mov rcx,[rax+140h]
273DA5B test rcx,rcx
273DA5E je near ptr 000000000273DAF7h
273DA64 movsd xmm0,qword ptr [rsp+68h]
273DA6A lea rdx,[rsp+30h]
273DA6F xor r9d,r9d
273DA72 movsd qword ptr [rsp+30h],xmm0
273DA78 xor r8d,r8d
273DA7B mov [rsp+38h],edi
273DA7F mov qword ptr [rsp+20h],0
273DA88 call 0000000002688B90h
273DA8D xor edx,edx
273DA8F mov rcx,rbx
273DA92 call 00000000027441E0h ; _SpawnNewCharacters
273DA97 mov rbx,[rsp+50h]
273DA9C add rsp,40h
273DAA0 pop rdi
273DAA1 ret
273DAA2 xor edx,edx
273DAA4 mov ecx,12A8h
273DAA9 call 00000000028467E0h
273DAAE test rax,rax
273DAB1 je short 000000000273DAF7h
273DAB3 xor r8d,r8d
273DAB6 mov rdx,rbx
273DAB9 mov rcx,rax
273DABC mov rbx,[rsp+50h]
273DAC1 add rsp,40h
273DAC5 pop rdi
273DAC6 jmp near ptr 00000000012EFA00h
273DACB xor edx,edx
273DACD mov ecx,12A7h
273DAD2 call 00000000028467E0h
273DAD7 test rax,rax
273DADA je short 000000000273DAF7h
273DADC xor r9d,r9d
273DADF mov r8,rdi
273DAE2 mov rdx,rbx
273DAE5 mov rcx,rax
273DAE8 mov rbx,[rsp+50h]
273DAED add rsp,40h
273DAF1 pop rdi
273DAF2 jmp near ptr 00000000012FB340h
273DAF7 call 0000000000763330h
273DAFC int 3
273DAFD int 3
273DAFE int 3
273DAFF int 3
273DB00 mov [rsp+18h],rbx
273DB05 mov [rsp+10h],edx
273DB09 mov [rsp+8],rcx
273DB0E push rsi
273DB0F push rdi
273DB10 push r12
273DB12 push r14
273DB14 push r15
273DB16 sub rsp,0D0h
273DB1D mov r12d,edx
273DB20 mov r15,rcx
273DB23 cmp byte ptr [724FAEFh],0
273DB2A jne near ptr 000000000273DBDFh
273DB30 lea rcx,[6E63C58h]
273DB37 call 00000000007631B0h
273DB3C lea rcx,[6DEA868h]
273DB43 call 00000000007631B0h
273DB48 lea rcx,[6DEAAA8h]
273DB4F call 00000000007631B0h
273DB54 lea rcx,[6E63EA0h]
273DB5B call 00000000007631B0h
273DB60 lea rcx,[6E64330h]
273DB67 call 00000000007631B0h
273DB6C lea rcx,[6DEACF0h]
273DB73 call 00000000007631B0h
273DB78 lea rcx,[6ED7478h]
273DB7F call 00000000007631B0h
273DB84 lea rcx,[6F07A48h]
273DB8B call 00000000007631B0h
273DB90 lea rcx,[6F09F68h]
273DB97 call 00000000007631B0h
273DB9C lea rcx,[6EC9338h]
273DBA3 call 00000000007631B0h
273DBA8 lea rcx,[6F06768h]
273DBAF call 00000000007631B0h
273DBB4 lea rcx,[6E944E0h]
273DBBB call 00000000007631B0h
273DBC0 lea rcx,[6E877B0h]
273DBC7 call 00000000007631B0h
273DBCC lea rcx,[6EB4F00h]
273DBD3 call 00000000007631B0h
273DBD8 mov byte ptr [724FAEFh],1
273DBDF xorps xmm0,xmm0
273DBE2 movups [rsp+80h],xmm0
273DBEA xorps xmm1,xmm1
273DBED xor eax,eax
273DBEF movups [rsp+50h],xmm1
273DBF4 mov [rsp+60h],rax
273DBF9 xor edx,edx
273DBFB mov ecx,0F35h
273DC00 call 00000000028468F0h
273DC05 test al,al
273DC07 jne near ptr 000000000273DF72h
273DC0D mov rcx,[6F07A48h]
273DC14 cmp dword ptr [rcx+0E0h],0
273DC1B jne short 000000000273DC22h
273DC1D call 00000000006E3490h
273DC22 xor ecx,ecx
273DC24 call 000000000284CC60h ; get_player
273DC29 test rax,rax
273DC2C je near ptr 000000000273DF96h
273DC32 mov rsi,[rax+30h]
273DC36 test rsi,rsi
273DC39 je near ptr 000000000273DF5Ah
273DC3F mov r14,[r15+18h]
273DC43 mov rcx,[6E944E0h]
273DC4A call 00000000006FACF0h
273DC4F mov rbx,rax
273DC52 test rax,rax
273DC55 je near ptr 000000000273DF96h
273DC5B xor edi,edi
273DC5D mov [rsp+20h],rdi
273DC62 xor r9d,r9d
273DC65 mov r8,rsi
273DC68 mov edx,r12d
273DC6B mov rcx,rax
273DC6E call 0000000002744A00h
273DC73 test r14,r14
273DC76 je near ptr 000000000273DF96h
273DC7C mov r9,[6EC9338h]
273DC83 mov r8,rbx
273DC86 mov edx,r12d
273DC89 mov rcx,r14
273DC8C call 00000000032FF8B0h
273DC91 mov rcx,[6F07A48h]
273DC98 cmp [rcx+0E0h],edi
273DC9E jne short 000000000273DCA5h
273DCA0 call 00000000006E3490h
273DCA5 xor ecx,ecx
273DCA7 call 000000000284D2C0h ; get_world
273DCAC test rax,rax
273DCAF je near ptr 000000000273DF96h
273DCB5 xor edx,edx
273DCB7 mov rcx,rax
273DCBA call 0000000002663550h ; get_allCharacters
273DCBF test rax,rax
273DCC2 je near ptr 000000000273DF96h
273DCC8 mov r8,[6E877B0h]
273DCCF mov rdx,rax
273DCD2 lea rcx,[rsp+30h]
273DCD7 call 00000000037A7DC0h
273DCDC movaps xmm0,[rsp+30h]
273DCE1 movdqa [rsp+70h],xmm0
273DCE7 mov [rsp+40h],rdi
273DCEC lea rax,[rsp+70h]
273DCF1 mov [rsp+48h],rax
273DCF6 nop word ptr [rax+rax]
273DD00 mov rdx,[6E63EA0h]
273DD07 lea rcx,[rsp+70h]
273DD0C call 0000000003D1E990h
273DD11 test al,al
273DD13 je near ptr 000000000273DEB6h
273DD19 mov r8,[6E64330h]
273DD20 lea rdx,[rsp+70h]
273DD25 lea rcx,[rsp+0A0h]
273DD2D call 0000000003D23BF0h
273DD32 movaps xmm0,[rsp+0A0h]
273DD3A movdqa [rsp+80h],xmm0
273DD43 xor edx,edx
273DD45 mov ecx,62Eh
273DD4A call 00000000028468F0h
273DD4F test al,al
273DD51 jne short 000000000273DD6Dh
273DD53 mov rax,[r15+20h]
273DD57 test rax,rax
273DD5A jne short 000000000273DD99h
273DD5C xor r8d,r8d
273DD5F mov edx,[r15+50h]
273DD63 mov rcx,r15
273DD66 call 000000000273C3E0h ; GetSquad
273DD6B jmp short 000000000273DD90h
273DD6D xor edx,edx
273DD6F mov ecx,62Eh
273DD74 call 00000000028467E0h
273DD79 test rax,rax
273DD7C je near ptr 000000000273DFBCh
273DD82 xor r8d,r8d
273DD85 mov rdx,r15
273DD88 mov rcx,rax
273DD8B call 000000000281FB00h
273DD90 test rax,rax
273DD93 je near ptr 000000000273DFB7h
273DD99 mov rdx,[rax+20h]
273DD9D test rdx,rdx
273DDA0 je near ptr 000000000273DFB2h
273DDA6 mov r8,[6F09F68h]
273DDAD lea rcx,[rsp+0B0h]
273DDB5 call 000000000325C410h
273DDBA movups xmm0,[rsp+0B0h]
273DDC2 movups [rsp+50h],xmm0
273DDC7 movsd xmm1,qword ptr [rsp+0C0h]
273DDD0 movsd qword ptr [rsp+60h],xmm1
273DDD6 mov [rsp+30h],rdi
273DDDB lea rbx,[rsp+50h]
273DDE0 mov [rsp+38h],rbx
273DDE5 nop word ptr [rax+rax]
273DDF0 mov rdx,[6DEAAA8h]
273DDF7 lea rcx,[rsp+50h]
273DDFC call 0000000003D2B190h
273DE01 test al,al
273DE03 je short 000000000273DE6Ch
273DE05 mov rsi,[rsp+60h]
273DE0A test rsi,rsi
273DE0D je near ptr 000000000273DFA7h
273DE13 mov r14,[rsi+18h]
273DE17 mov rdx,[6F06768h]
273DE1E lea rcx,[rsp+80h]
273DE26 call 0000000003480820h
273DE2B test rax,rax
273DE2E je near ptr 000000000273DFA2h
273DE34 cmp r14,[rax+30h]
273DE38 jne short 000000000273DDF0h
273DE3A movaps xmm0,[rsp+80h]
273DE42 test rsi,rsi
273DE45 je near ptr 000000000273DF9Ch
273DE4B movups [rsi+28h],xmm0
273DE4F lea rcx,[rsi+28h]
273DE53 xor edx,edx
273DE55 call 0000000000762CD0h
273DE5A nop
273DE5B mov rdx,[6DEA868h]
273DE62 mov rcx,rbx
273DE65 call 00000000007FE7D0h
273DE6A jmp short 000000000273DE7Bh
273DE6C mov rdx,[6DEA868h]
273DE73 mov rcx,rbx
273DE76 call 00000000007FE7D0h
273DE7B jmp near ptr 000000000273DD00h
273DE80 mov rdx,[6DEA868h]
273DE87 mov rcx,[rsp+38h]
273DE8C call 00000000007FE7D0h
273DE91 mov rcx,[rsp+30h]
273DE96 test rcx,rcx
273DE99 jne near ptr 000000000273DFADh
273DE9F xor edi,edi
273DEA1 mov r12d,[rsp+108h]
273DEA9 mov r15,[rsp+100h]
273DEB1 jmp near ptr 000000000273DD00h
273DEB6 mov rdx,[6E63C58h]
273DEBD mov rcx,[rsp+48h]
273DEC2 call 00000000007FE7D0h
273DEC7 jmp short 000000000273DEFAh
273DEC9 mov rdx,[6E63C58h]
273DED0 mov rcx,[rsp+48h]
273DED5 call 00000000007FE7D0h
273DEDA mov rcx,[rsp+40h]
273DEDF test rcx,rcx
273DEE2 jne near ptr 000000000273DFC2h
273DEE8 xor edi,edi
273DEEA mov r12d,[rsp+108h]
273DEF2 mov r15,[rsp+100h]
273DEFA xor r9d,r9d
273DEFD mov r8,rdi
273DF00 xor edx,edx
273DF02 mov rcx,r15
273DF05 call 000000000273FFC0h ; _AutoChangeLeader
273DF0A mov rcx,[6F07A48h]
273DF11 cmp dword ptr [rcx+0E0h],0
273DF18 jne short 000000000273DF1Fh
273DF1A call 00000000006E3490h
273DF1F xor ecx,ecx
273DF21 call 000000000284CDC0h ; get_remoteFactoryManager
273DF26 test rax,rax
273DF29 je short 000000000273DF44h
273DF2B xor edx,edx
273DF2D mov rcx,rax
273DF30 call 000000000237BEA0h ; get_medicalTowerManager
273DF35 test rax,rax
273DF38 je short 000000000273DF44h
273DF3A xor edx,edx
273DF3C mov rcx,rax
273DF3F call 0000000002383050h
273DF44 mov r8,[6ED7478h]
273DF4B mov edx,r12d
273DF4E mov rcx,[6EB4F00h]
273DF55 call 0000000002CBFDB0h
273DF5A mov rbx,[rsp+110h]
273DF62 add rsp,0D0h
273DF69 pop r15
273DF6B pop r14
273DF6D pop r12
273DF6F pop rdi
273DF70 pop rsi
273DF71 ret
273DF72 xor edx,edx
273DF74 mov ecx,0F35h
273DF79 call 00000000028467E0h
273DF7E test rax,rax
273DF81 je short 000000000273DF96h
273DF83 xor r9d,r9d
273DF86 mov r8d,r12d
273DF89 mov rdx,r15
273DF8C mov rcx,rax
273DF8F call 00000000012F14F0h
273DF94 jmp short 000000000273DF5Ah
273DF96 call 0000000000763330h
273DF9B nop
273DF9C call 0000000000763330h
273DFA1 nop
273DFA2 call 0000000000763330h
273DFA7 call 0000000000763330h
273DFAC nop
273DFAD call 0000000000701080h
273DFB2 call 0000000000763330h
273DFB7 call 0000000000763330h
273DFBC call 0000000000763330h
273DFC1 nop
273DFC2 call 0000000000701080h
273DFC7 int 3
273DFC8 int 3
273DFC9 int 3
273DFCA int 3
273DFCB int 3
273DFCC int 3
273DFCD int 3
273DFCE int 3
273DFCF int 3
273DFD0 mov [rsp+8],rbx
273DFD5 mov [rsp+10h],rsi
273DFDA push rdi
273DFDB sub rsp,30h
273DFDF cmp byte ptr [724FAF0h],0
273DFE6 mov rbx,r8
273DFE9 mov edi,edx
273DFEB mov rsi,rcx
273DFEE jne short 000000000273E00Fh
273DFF0 lea rcx,[6EDCB10h]
273DFF7 call 00000000007631B0h
273DFFC lea rcx,[6EB5390h]
273E003 call 00000000007631B0h
273E008 mov byte ptr [724FAF0h],1
273E00F xor edx,edx
273E011 mov ecx,0F3Fh
273E016 call 00000000028468F0h
273E01B test al,al
273E01D jne short 000000000273E046h
273E01F mov r9,[6EDCB10h]
273E026 mov r8,rbx
273E029 mov rcx,[6EB5390h]
273E030 mov edx,edi
273E032 mov rbx,[rsp+40h]
273E037 mov rsi,[rsp+48h]
273E03C add rsp,30h
273E040 pop rdi
273E041 jmp near ptr 0000000002CBFAE0h
273E046 xor edx,edx
273E048 mov ecx,0F3Fh
273E04D call 00000000028467E0h
273E052 test rax,rax
273E055 je short 000000000273E081h
273E057 mov r9,rbx
273E05A mov qword ptr [rsp+20h],0
273E063 mov r8d,edi
273E066 mov rdx,rsi
273E069 mov rcx,rax
273E06C call 00000000012FA650h
273E071 mov rbx,[rsp+40h]
273E076 mov rsi,[rsp+48h]
273E07B add rsp,30h
273E07F pop rdi
273E080 ret
273E081 call 0000000000763330h
273E086 int 3
273E087 int 3
273E088 int 3
273E089 int 3
273E08A int 3
273E08B int 3
273E08C int 3
273E08D int 3
273E08E int 3
273E08F int 3
273E090 push rbx
273E092 sub rsp,30h
273E096 cmp byte ptr [724FAD3h],0
273E09D mov rbx,rcx
273E0A0 jne short 000000000273E0C1h
273E0A2 lea rcx,[6F07A48h]
273E0A9 call 00000000007631B0h
273E0AE lea rcx,[6EE0750h]
273E0B5 call 00000000007631B0h
273E0BA mov byte ptr [724FAD3h],1
273E0C1 xor edx,edx
273E0C3 mov ecx,37F4h
273E0C8 call 00000000028468F0h
273E0CD test al,al
273E0CF jne short 000000000273E128h
273E0D1 mov rcx,[6F07A48h]
273E0D8 cmp dword ptr [rcx+0E0h],0
273E0DF jne short 000000000273E0E6h
273E0E1 call 00000000006E3490h
273E0E6 xor ecx,ecx
273E0E8 call 000000000284D2C0h ; get_world
273E0ED test rax,rax
273E0F0 je short 000000000273E14Ch
273E0F2 mov rcx,[rax+0E8h]
273E0F9 xor eax,eax
273E0FB mov qword ptr [rsp+50h],1
273E104 test rcx,rcx
273E107 je short 000000000273E14Ch
273E109 mov r9,[rsp+50h]
273E10E lea edx,[rax+8]
273E111 mov r8,[6EE0750h]
273E118 mov [rsp+20h],rax
273E11D call 0000000002725400h
273E122 add rsp,30h
273E126 pop rbx
273E127 ret
273E128 xor edx,edx
273E12A mov ecx,37F4h
273E12F call 00000000028467E0h
273E134 test rax,rax
273E137 je short 000000000273E14Ch
273E139 xor r8d,r8d
273E13C mov rdx,rbx
273E13F mov rcx,rax
273E142 add rsp,30h
273E146 pop rbx
273E147 jmp near ptr 00000000012EFA00h
273E14C call 0000000000763330h
273E151 int 3
273E152 int 3
273E153 int 3
273E154 int 3
273E155 int 3
273E156 int 3
273E157 int 3
273E158 int 3
273E159 int 3
273E15A int 3
273E15B int 3
273E15C int 3
273E15D int 3
273E15E int 3
273E15F int 3
273E160 mov rax,rsp
273E163 mov [rax+10h],rsi
273E167 mov [rax+18h],rdi
273E16B mov [rax+8],rcx
273E16F push r14
273E171 sub rsp,0E0h
273E178 movaps [rax-18h],xmm6
273E17C movaps [rax-28h],xmm7
273E180 mov r14,rcx
273E183 cmp byte ptr [724FACEh],0
273E18A jne near ptr 000000000273E227h
273E190 lea rcx,[6DEA868h]
273E197 call 00000000007631B0h
273E19C lea rcx,[6DEAAA8h]
273E1A3 call 00000000007631B0h
273E1A8 lea rcx,[6DEACF0h]
273E1AF call 00000000007631B0h
273E1B4 lea rcx,[6F07A48h]
273E1BB call 00000000007631B0h
273E1C0 lea rcx,[6E92CA0h]
273E1C7 call 00000000007631B0h
273E1CC lea rcx,[6F09F68h]
273E1D3 call 00000000007631B0h
273E1D8 lea rcx,[6F06768h]
273E1DF call 00000000007631B0h
273E1E4 lea rcx,[6F06E40h]
273E1EB call 00000000007631B0h
273E1F0 lea rcx,[6F07088h]
273E1F7 call 00000000007631B0h
273E1FC lea rcx,[6F07518h]
273E203 call 00000000007631B0h
273E208 lea rcx,[6F07760h]
273E20F call 00000000007631B0h
273E214 lea rcx,[6E46258h]
273E21B call 00000000007631B0h
273E220 mov byte ptr [724FACEh],1
273E227 xorps xmm0,xmm0
273E22A movups [rsp+50h],xmm0
273E22F xor edx,edx
273E231 mov ecx,12B4h
273E236 call 00000000028468F0h
273E23B test al,al
273E23D jne near ptr 000000000273E549h
273E243 mov rcx,[r14+28h]
273E247 test rcx,rcx
273E24A je near ptr 000000000273E56Ah
273E250 inc dword ptr [rcx+1Ch]
273E253 mov r8d,[rcx+18h]
273E257 mov dword ptr [rcx+18h],0
273E25E test r8d,r8d
273E261 jle short 000000000273E271h
273E263 xor r9d,r9d
273E266 xor edx,edx
273E268 mov rcx,[rcx+10h]
273E26C call 00000000044EFED0h
273E271 xor edx,edx
273E273 mov ecx,62Eh
273E278 call 00000000028468F0h
273E27D test al,al
273E27F jne short 000000000273E29Bh
273E281 mov rax,[r14+20h]
273E285 test rax,rax
273E288 jne short 000000000273E2C7h
273E28A xor r8d,r8d
273E28D mov edx,[r14+50h]
273E291 mov rcx,r14
273E294 call 000000000273C3E0h ; GetSquad
273E299 jmp short 000000000273E2BEh
273E29B xor edx,edx
273E29D mov ecx,62Eh
273E2A2 call 00000000028467E0h
273E2A7 test rax,rax
273E2AA je near ptr 000000000273E56Ah
273E2B0 xor r8d,r8d
273E2B3 mov rdx,r14
273E2B6 mov rcx,rax
273E2B9 call 000000000281FB00h
273E2BE test rax,rax
273E2C1 je near ptr 000000000273E56Ah
273E2C7 mov rdx,[rax+20h]
273E2CB test rdx,rdx
273E2CE je near ptr 000000000273E56Ah
273E2D4 mov r8,[6F09F68h]
273E2DB lea rcx,[rsp+70h]
273E2E0 call 000000000325C410h
273E2E5 movups xmm0,[rsp+70h]
273E2EA movups [rsp+88h],xmm0
273E2F2 movsd xmm1,qword ptr [rsp+80h]
273E2FB movsd qword ptr [rsp+98h],xmm1
273E304 mov qword ptr [rsp+40h],0
273E30D lea rdi,[rsp+88h]
273E315 mov [rsp+48h],rdi
273E31A nop word ptr [rax+rax]
273E320 mov rdx,[6DEAAA8h]
273E327 lea rcx,[rsp+88h]
273E32F call 0000000003D2B190h
273E334 test al,al
273E336 je near ptr 000000000273E40Bh
273E33C mov rsi,[rsp+98h]
273E344 test rsi,rsi
273E347 je near ptr 000000000273E57Bh
273E34D cmp qword ptr [rsi+18h],0
273E352 je short 000000000273E320h
273E354 mov rcx,[6F07A48h]
273E35B cmp dword ptr [rcx+0E0h],0
273E362 jne short 000000000273E369h
273E364 call 00000000006E3490h
273E369 xor ecx,ecx
273E36B call 000000000284D2C0h ; get_world
273E370 test rsi,rsi
273E373 je near ptr 000000000273E576h
273E379 test rax,rax
273E37C je near ptr 000000000273E570h
273E382 xor r9d,r9d
273E385 mov r8,[rsi+18h]
273E389 mov rdx,rax
273E38C lea rcx,[rsp+70h]
273E391 call 0000000002659E90h ; GetCharacterByInstId
273E396 movups xmm6,[rax]
273E399 mov r8,[6F07518h]
273E3A0 xor edx,edx
273E3A2 lea rcx,[rsp+0B0h]
273E3AA call 0000000003480C30h
273E3AF movaps xmm0,[rsp+0B0h]
273E3B7 movdqa [rsp+60h],xmm0
273E3BD movdqa [rsp+30h],xmm6
273E3C3 mov r8,[6F07760h]
273E3CA lea rdx,[rsp+60h]
273E3CF lea rcx,[rsp+30h]
273E3D4 call 0000000003480CE0h
273E3D9 test al,al
273E3DB je near ptr 000000000273E320h
273E3E1 movups [rsi+28h],xmm6
273E3E5 lea rcx,[rsi+28h]
273E3E9 xor edx,edx
273E3EB call 0000000000762CD0h
273E3F0 movdqa [rsp+30h],xmm6
273E3F6 xor r8d,r8d
273E3F9 lea rdx,[rsp+30h]
273E3FE mov rcx,r14
273E401 call 000000000273FDF0h ; _AddMember
273E406 jmp near ptr 000000000273E320h
273E40B mov rdx,[6DEA868h]
273E412 mov rcx,rdi
273E415 call 00000000007FE7D0h
273E41A jmp short 000000000273E443h
273E41C mov rdx,[6DEA868h]
273E423 mov rcx,[rsp+48h]
273E428 call 00000000007FE7D0h
273E42D mov rcx,[rsp+40h]
273E432 test rcx,rcx
273E435 jne near ptr 000000000273E581h
273E43B mov r14,[rsp+0F0h]
273E443 xor edx,edx
273E445 mov rcx,r14
273E448 call 00000000027447F0h ; get_leaderIndex
273E44D xor r9d,r9d
273E450 mov r8d,eax
273E453 mov rdx,r14
273E456 lea rcx,[rsp+70h]
273E45B call 000000000273C090h ; GetMemberBySlot
273E460 movups xmm0,[rax]
273E463 movups [rsp+50h],xmm0
273E468 movups xmm6,[rax]
273E46B mov r8,[6F07518h]
273E472 xor edx,edx
273E474 lea rcx,[rsp+30h]
273E479 call 0000000003480C30h
273E47E movaps xmm0,[rsp+30h]
273E483 movdqa [rsp+30h],xmm0
273E489 movdqa [rsp+60h],xmm6
273E48F mov r8,[6F07088h]
273E496 lea rdx,[rsp+30h]
273E49B lea rcx,[rsp+60h]
273E4A0 call 0000000003480AD0h
273E4A5 test al,al
273E4A7 jne short 000000000273E501h
273E4A9 mov rdx,[6F06E40h]
273E4B0 lea rcx,[rsp+50h]
273E4B5 call 0000000003480A80h
273E4BA test al,al
273E4BC je short 000000000273E501h
273E4BE mov rdx,[6F06768h]
273E4C5 lea rcx,[rsp+50h]
273E4CA call 0000000003480820h
273E4CF test rax,rax
273E4D2 je near ptr 000000000273E56Ah
273E4D8 xor edx,edx
273E4DA mov rcx,rax
273E4DD call 000000000270E380h
273E4E2 test al,al
273E4E4 je short 000000000273E501h
273E4E6 mov qword ptr [rsp+20h],0
273E4EF xor r9d,r9d
273E4F2 xor r8d,r8d
273E4F5 xor edx,edx
273E4F7 mov rcx,r14
273E4FA call 0000000002741E30h ; _OnLeaderChange
273E4FF jmp short 000000000273E511h
273E501 xor r9d,r9d
273E504 xor r8d,r8d
273E507 xor edx,edx
273E509 mov rcx,r14
273E50C call 000000000273FFC0h ; _AutoChangeLeader
273E511 xor edx,edx
273E513 mov rcx,r14
273E516 call 0000000002743B30h ; _ResetFormationPosition
273E51B xor edx,edx
273E51D mov rcx,[6E46258h]
273E524 call 000000000205B010h
273E529 lea r11,[rsp+0E0h]
273E531 mov rsi,[r11+18h]
273E535 mov rdi,[r11+20h]
273E539 movaps xmm6,[r11-10h]
273E53E movaps xmm7,[r11-20h]
273E543 mov rsp,r11
273E546 pop r14
273E548 ret
273E549 xor edx,edx
273E54B mov ecx,12B4h
273E550 call 00000000028467E0h
273E555 test rax,rax
273E558 je short 000000000273E56Ah
273E55A xor r8d,r8d
273E55D mov rdx,r14
273E560 mov rcx,rax
273E563 call 00000000012EFA00h
273E568 jmp short 000000000273E529h
273E56A call 0000000000763330h
273E56F nop
273E570 call 0000000000763330h
273E575 nop
273E576 call 0000000000763330h
273E57B call 0000000000763330h
273E580 nop
273E581 call 0000000000701080h
273E586 int 3
273E587 int 3
273E588 int 3
273E589 int 3
273E58A int 3
273E58B int 3
273E58C int 3
273E58D int 3
273E58E int 3
273E58F int 3
273E590 mov [rsp+8],rbx
273E595 push rdi
273E596 sub rsp,70h
273E59A cmp byte ptr [724FAD7h],0
273E5A1 mov edi,edx
273E5A3 mov rbx,rcx
273E5A6 jne short 000000000273E60Fh
273E5A8 lea rcx,[6F07A48h]
273E5AF call 00000000007631B0h
273E5B4 lea rcx,[6E955B0h]
273E5BB call 00000000007631B0h
273E5C0 lea rcx,[6F0D7A0h]
273E5C7 call 00000000007631B0h
273E5CC lea rcx,[6F06768h]
273E5D3 call 00000000007631B0h
273E5D8 lea rcx,[6F06E40h]
273E5DF call 00000000007631B0h
273E5E4 lea rcx,[6F07088h]
273E5EB call 00000000007631B0h
273E5F0 lea rcx,[6F07518h]
273E5F7 call 00000000007631B0h
273E5FC lea rcx,[6F07760h]
273E603 call 00000000007631B0h
273E608 mov byte ptr [724FAD7h],1
273E60F xorps xmm0,xmm0
273E612 movaps [rsp+60h],xmm6
273E617 xor edx,edx
273E619 mov ecx,1F8Dh
273E61E movups [rsp+30h],xmm0
273E623 call 00000000028468F0h
273E628 xor edx,edx
273E62A test al,al
273E62C jne near ptr 000000000273E871h
273E632 mov ecx,62Eh
273E637 call 00000000028468F0h
273E63C test al,al
273E63E jne short 000000000273E659h
273E640 mov rax,[rbx+20h]
273E644 test rax,rax
273E647 jne short 000000000273E685h
273E649 mov edx,[rbx+50h]
273E64C xor r8d,r8d
273E64F mov rcx,rbx
273E652 call 000000000273C3E0h ; GetSquad
273E657 jmp short 000000000273E67Ch
273E659 xor edx,edx
273E65B mov ecx,62Eh
273E660 call 00000000028467E0h
273E665 test rax,rax
273E668 je near ptr 000000000273E8A4h
273E66E xor r8d,r8d
273E671 mov rdx,rbx
273E674 mov rcx,rax
273E677 call 000000000281FB00h
273E67C test rax,rax
273E67F je near ptr 000000000273E8A4h
273E685 mov rcx,[rax+20h]
273E689 test rcx,rcx
273E68C je near ptr 000000000273E8A4h
273E692 mov r8,[6F0D7A0h]
273E699 mov edx,edi
273E69B call 000000000325FC50h
273E6A0 mov rdi,rax
273E6A3 test rax,rax
273E6A6 je near ptr 000000000273E8A4h
273E6AC cmp qword ptr [rax+18h],0
273E6B1 je near ptr 000000000273E77Fh
273E6B7 mov rcx,[6F07A48h]
273E6BE cmp dword ptr [rcx+0E0h],0
273E6C5 jne short 000000000273E6CCh
273E6C7 call 00000000006E3490h
273E6CC xor ecx,ecx
273E6CE call 000000000284D2C0h ; get_world
273E6D3 test rax,rax
273E6D6 je near ptr 000000000273E8A4h
273E6DC mov r8,[rdi+18h]
273E6E0 lea rcx,[rsp+50h]
273E6E5 xor r9d,r9d
273E6E8 mov rdx,rax
273E6EB call 0000000002659E90h ; GetCharacterByInstId
273E6F0 mov r8,[6F07518h]
273E6F7 lea rcx,[rsp+40h]
273E6FC xor edx,edx
273E6FE movups xmm6,[rax]
273E701 call 0000000003480C30h
273E706 movaps xmm0,[rsp+40h]
273E70B lea rdx,[rsp+40h]
273E710 mov r8,[6F07760h]
273E717 lea rcx,[rsp+50h]
273E71C movdqa [rsp+40h],xmm0
273E722 movdqa [rsp+50h],xmm6
273E728 call 0000000003480CE0h
273E72D test al,al
273E72F je short 000000000273E77Fh
273E731 lea rcx,[rdi+28h]
273E735 xor edx,edx
273E737 movups [rdi+28h],xmm6
273E73B call 0000000000762CD0h
273E740 mov rcx,[rbx+28h]
273E744 test rcx,rcx
273E747 je near ptr 000000000273E8A4h
273E74D mov r8,[6E955B0h]
273E754 lea rdx,[rsp+50h]
273E759 movdqa [rsp+50h],xmm6
273E75F call 0000000003263620h
273E764 cmp eax,0FFFFFFFFh
273E767 jne short 000000000273E77Fh
273E769 xor r8d,r8d
273E76C movdqa [rsp+50h],xmm6
273E772 lea rdx,[rsp+50h]
273E777 mov rcx,rbx
273E77A call 000000000273FDF0h ; _AddMember
273E77F xor edx,edx
273E781 mov rcx,rbx
273E784 call 00000000027447F0h ; get_leaderIndex
273E789 xor r9d,r9d
273E78C lea rcx,[rsp+50h]
273E791 mov r8d,eax
273E794 mov rdx,rbx
273E797 call 000000000273C090h ; GetMemberBySlot
273E79C mov r8,[6F07518h]
273E7A3 lea rcx,[rsp+50h]
273E7A8 xor edx,edx
273E7AA movups xmm0,[rax]
273E7AD movups [rsp+30h],xmm0
273E7B2 movups xmm6,[rax]
273E7B5 call 0000000003480C30h
273E7BA movaps xmm0,[rsp+50h]
273E7BF lea rdx,[rsp+50h]
273E7C4 mov r8,[6F07088h]
273E7CB lea rcx,[rsp+40h]
273E7D0 movdqa [rsp+50h],xmm0
273E7D6 movdqa [rsp+40h],xmm6
273E7DC call 0000000003480AD0h
273E7E1 test al,al
273E7E3 jne short 000000000273E84Eh
273E7E5 mov rdx,[6F06E40h]
273E7EC lea rcx,[rsp+30h]
273E7F1 call 0000000003480A80h
273E7F6 test al,al
273E7F8 je short 000000000273E84Eh
273E7FA mov rdx,[6F06768h]
273E801 lea rcx,[rsp+30h]
273E806 call 0000000003480820h
273E80B test rax,rax
273E80E je near ptr 000000000273E8A4h
273E814 xor edx,edx
273E816 mov rcx,rax
273E819 call 000000000270E380h
273E81E test al,al
273E820 je short 000000000273E84Eh
273E822 xor r9d,r9d
273E825 mov qword ptr [rsp+20h],0
273E82E xor r8d,r8d
273E831 xor edx,edx
273E833 mov rcx,rbx
273E836 call 0000000002741E30h ; _OnLeaderChange
273E83B movaps xmm6,[rsp+60h]
273E840 mov rbx,[rsp+80h]
273E848 add rsp,70h
273E84C pop rdi
273E84D ret
273E84E xor r9d,r9d
273E851 xor r8d,r8d
273E854 xor edx,edx
273E856 mov rcx,rbx
273E859 call 000000000273FFC0h ; _AutoChangeLeader
273E85E movaps xmm6,[rsp+60h]
273E863 mov rbx,[rsp+80h]
273E86B add rsp,70h
273E86F pop rdi
273E870 ret
273E871 mov ecx,1F8Dh
273E876 call 00000000028467E0h
273E87B test rax,rax
273E87E je short 000000000273E8A4h
273E880 xor r9d,r9d
273E883 mov r8d,edi
273E886 mov rdx,rbx
273E889 mov rcx,rax
273E88C call 00000000012F14F0h
273E891 movaps xmm6,[rsp+60h]
273E896 mov rbx,[rsp+80h]
273E89E add rsp,70h
273E8A2 pop rdi
273E8A3 ret
273E8A4 call 0000000000763330h
273E8A9 int 3
273E8AA int 3
273E8AB int 3
273E8AC int 3
273E8AD int 3
273E8AE int 3
273E8AF int 3
273E8B0 push rbx
273E8B2 sub rsp,20h
273E8B6 cmp byte ptr [724FACDh],0
273E8BD mov rbx,rcx
273E8C0 jne short 000000000273E8E1h
273E8C2 lea rcx,[6F07A48h]
273E8C9 call 00000000007631B0h
273E8CE lea rcx,[6E92CA0h]
273E8D5 call 00000000007631B0h
273E8DA mov byte ptr [724FACDh],1
273E8E1 xor edx,edx
273E8E3 mov ecx,1F87h
273E8E8 call 00000000028468F0h
273E8ED xor edx,edx
273E8EF test al,al
273E8F1 jne short 000000000273E96Fh
273E8F3 lea rcx,[rbx+20h]
273E8F7 mov [rbx+20h],rdx
273E8FB call 0000000000762CD0h
273E900 mov rcx,[rbx+28h]
273E904 test rcx,rcx
273E907 je near ptr 000000000273E991h
273E90D mov r8d,[rcx+18h]
273E911 inc dword ptr [rcx+1Ch]
273E914 mov dword ptr [rcx+18h],0
273E91B test r8d,r8d
273E91E jle short 000000000273E92Eh
273E920 mov rcx,[rcx+10h]
273E924 xor r9d,r9d
273E927 xor edx,edx
273E929 call 00000000044EFED0h
273E92E xor eax,eax
273E930 mov [rbx+40h],rax
273E934 mov rcx,[6F07A48h]
273E93B cmp [rcx+0E0h],eax
273E941 jne short 000000000273E948h
273E943 call 00000000006E3490h
273E948 xor ecx,ecx
273E94A call 000000000284D2C0h ; get_world
273E94F test rax,rax
273E952 je short 000000000273E969h
273E954 mov rcx,[rax+48h]
273E958 test rcx,rcx
273E95B je short 000000000273E991h
273E95D xor edx,edx
273E95F add rsp,20h
273E963 pop rbx
273E964 jmp near ptr 00000000026547C0h ; Clear
273E969 add rsp,20h
273E96D pop rbx
273E96E ret
273E96F mov ecx,1F87h
273E974 call 00000000028467E0h
273E979 test rax,rax
273E97C je short 000000000273E991h
273E97E xor r8d,r8d
273E981 mov rdx,rbx
273E984 mov rcx,rax
273E987 add rsp,20h
273E98B pop rbx
273E98C jmp near ptr 00000000012EFA00h
273E991 call 0000000000763330h
273E996 int 3
273E997 int 3
273E998 int 3
273E999 int 3
273E99A int 3
273E99B int 3
273E99C int 3
273E99D int 3
273E99E int 3
273E99F int 3
273E9A0 mov [rsp+18h],rbx
273E9A5 mov [rsp+20h],rsi
273E9AA push r14
273E9AC sub rsp,30h
273E9B0 cmp byte ptr [724FAD4h],0
273E9B7 mov r14,r8
273E9BA mov rsi,rdx
273E9BD mov rbx,rcx
273E9C0 jne short 000000000273EA11h
273E9C2 lea rcx,[6F3BEB8h]
273E9C9 call 00000000007631B0h
273E9CE lea rcx,[6F3C578h]
273E9D5 call 00000000007631B0h
273E9DA lea rcx,[6F3C9F8h]
273E9E1 call 00000000007631B0h
273E9E6 lea rcx,[6E31A48h]
273E9ED call 00000000007631B0h
273E9F2 lea rcx,[6E31800h]
273E9F9 call 00000000007631B0h
273E9FE lea rcx,[6E005E0h]
273EA05 call 00000000007631B0h
273EA0A mov byte ptr [724FAD4h],1
273EA11 mov [rsp+40h],rbp
273EA16 xor edx,edx
273EA18 mov ecx,28F5h
273EA1D mov [rsp+48h],rdi
273EA22 call 00000000028468F0h
273EA27 test al,al
273EA29 jne near ptr 000000000273EAE2h
273EA2F mov rcx,[rbx+38h]
273EA33 test rcx,rcx
273EA36 je near ptr 000000000273EB0Fh
273EA3C mov r8,[6F3BEB8h]
273EA43 mov rdx,rsi
273EA46 call 0000000003AE28C0h
273EA4B test al,al
273EA4D jne short 000000000273EA98h
273EA4F mov rcx,[6E005E0h]
273EA56 mov rbp,[rbx+38h]
273EA5A call 00000000006FACF0h
273EA5F mov rdi,rax
273EA62 test rax,rax
273EA65 je near ptr 000000000273EB0Fh
273EA6B mov rdx,[6E31800h]
273EA72 mov rcx,rax
273EA75 call 000000000325F990h
273EA7A test rbp,rbp
273EA7D je near ptr 000000000273EB0Fh
273EA83 mov r9,[6F3C9F8h]
273EA8A mov r8,rdi
273EA8D mov rdx,rsi
273EA90 mov rcx,rbp
273EA93 call 0000000003AE9180h
273EA98 mov rcx,[rbx+38h]
273EA9C test rcx,rcx
273EA9F je short 000000000273EB0Fh
273EAA1 mov r8,[6F3C578h]
273EAA8 mov rdx,rsi
273EAAB call 0000000003BE9450h
273EAB0 test rax,rax
273EAB3 je short 000000000273EB0Fh
273EAB5 mov r8,[6E31A48h]
273EABC mov rdx,r14
273EABF mov rcx,rax
273EAC2 call 00000000007CC810h
273EAC7 mov rdi,[rsp+48h]
273EACC mov rbp,[rsp+40h]
273EAD1 mov rbx,[rsp+50h]
273EAD6 mov rsi,[rsp+58h]
273EADB add rsp,30h
273EADF pop r14
273EAE1 ret
273EAE2 xor edx,edx
273EAE4 mov ecx,28F5h
273EAE9 call 00000000028467E0h
273EAEE test rax,rax
273EAF1 je short 000000000273EB0Fh
273EAF3 mov r9,r14
273EAF6 mov qword ptr [rsp+20h],0
273EAFF mov r8,rsi
273EB02 mov rdx,rbx
273EB05 mov rcx,rax
273EB08 call 00000000012FA440h
273EB0D jmp short 000000000273EAC7h
273EB0F call 0000000000763330h
273EB14 int 3
273EB15 int 3
273EB16 int 3
273EB17 int 3
273EB18 int 3
273EB19 int 3
273EB1A int 3
273EB1B int 3
273EB1C int 3
273EB1D int 3
273EB1E int 3
273EB1F int 3
273EB20 mov [rsp+10h],rsi
273EB25 push rdi
273EB26 sub rsp,20h
273EB2A cmp byte ptr [724FAEDh],0
273EB31 mov edi,edx
273EB33 mov rsi,rcx
273EB36 jne short 000000000273EB4Bh
273EB38 lea rcx,[6F47660h]
273EB3F call 00000000007631B0h
273EB44 mov byte ptr [724FAEDh],1
273EB4B xor edx,edx
273EB4D mov [rsp+30h],rbx
273EB52 mov ecx,3BD8h
273EB57 call 00000000028468F0h
273EB5C test al,al
273EB5E jne short 000000000273EB9Eh
273EB60 mov rcx,[6F47660h]
273EB67 call 00000000006FACF0h
273EB6C mov rbx,rax
273EB6F test rax,rax
273EB72 je short 000000000273EBCFh
273EB74 xor edx,edx
273EB76 mov rcx,rax
273EB79 call 00000000007CCEB0h ; .ctor
273EB7E xor r8d,r8d
273EB81 mov [rbx+18h],edi
273EB84 mov rdx,rbx
273EB87 mov rcx,rsi
273EB8A mov rbx,[rsp+30h]
273EB8F mov rsi,[rsp+38h]
273EB94 add rsp,20h
273EB98 pop rdi
273EB99 jmp near ptr 0000000002860290h ; SendMsg
273EB9E xor edx,edx
273EBA0 mov ecx,3BD8h
273EBA5 call 00000000028467E0h
273EBAA test rax,rax
273EBAD je short 000000000273EBCFh
273EBAF xor r9d,r9d
273EBB2 mov r8d,edi
273EBB5 mov rdx,rsi
273EBB8 mov rcx,rax
273EBBB mov rbx,[rsp+30h]
273EBC0 mov rsi,[rsp+38h]
273EBC5 add rsp,20h
273EBC9 pop rdi
273EBCA jmp near ptr 00000000012F14F0h
273EBCF call 0000000000763330h
273EBD4 int 3
273EBD5 int 3
273EBD6 int 3
273EBD7 int 3
273EBD8 int 3
273EBD9 int 3
273EBDA int 3
273EBDB int 3
273EBDC int 3
273EBDD int 3
273EBDE int 3
273EBDF int 3
273EBE0 mov [rsp+8],rbx
273EBE5 mov [rsp+10h],rsi
273EBEA push rdi
273EBEB sub rsp,30h
273EBEF cmp byte ptr [724FAEBh],0
273EBF6 mov rbx,r8
273EBF9 mov edi,edx
273EBFB mov rsi,rcx
273EBFE jne short 000000000273EC13h
273EC00 lea rcx,[6F07A48h]
273EC07 call 00000000007631B0h
273EC0C mov byte ptr [724FAEBh],1
273EC13 xor edx,edx
273EC15 mov ecx,3BD6h
273EC1A call 00000000028468F0h
273EC1F test al,al
273EC21 jne short 000000000273EC69h
273EC23 mov rcx,[6F07A48h]
273EC2A cmp dword ptr [rcx+0E0h],0
273EC31 jne short 000000000273EC38h
273EC33 call 00000000006E3490h
273EC38 xor ecx,ecx
273EC3A call 000000000284CC60h ; get_player
273EC3F test rax,rax
273EC42 je short 000000000273ECA4h
273EC44 mov rcx,[rax+30h]
273EC48 test rcx,rcx
273EC4B je short 000000000273ECA4h
273EC4D xor r9d,r9d
273EC50 mov r8,rbx
273EC53 mov edx,edi
273EC55 mov rbx,[rsp+40h]
273EC5A mov rsi,[rsp+48h]
273EC5F add rsp,30h
273EC63 pop rdi
273EC64 jmp near ptr 000000000287F860h ; SetTeamName
273EC69 xor edx,edx
273EC6B mov ecx,3BD6h
273EC70 call 00000000028467E0h
273EC75 test rax,rax
273EC78 je short 000000000273ECA4h
273EC7A mov r9,rbx
273EC7D mov qword ptr [rsp+20h],0
273EC86 mov r8d,edi
273EC89 mov rdx,rsi
273EC8C mov rcx,rax
273EC8F call 00000000012FA650h
273EC94 mov rbx,[rsp+40h]
273EC99 mov rsi,[rsp+48h]
273EC9E add rsp,30h
273ECA2 pop rdi
273ECA3 ret
273ECA4 call 0000000000763330h
273ECA9 int 3
273ECAA int 3
273ECAB int 3
273ECAC int 3
273ECAD int 3
273ECAE int 3
273ECAF int 3
273ECB0 mov [rsp+8],rbx
273ECB5 mov [rsp+10h],rbp
273ECBA mov [rsp+18h],rsi
273ECBF push rdi
273ECC0 sub rsp,30h
273ECC4 cmp byte ptr [724FAEAh],0
273ECCB mov rbx,r9
273ECCE mov rdi,r8
273ECD1 mov esi,edx
273ECD3 mov rbp,rcx
273ECD6 jne short 000000000273ECEBh
273ECD8 lea rcx,[6F07A48h]
273ECDF call 00000000007631B0h
273ECE4 mov byte ptr [724FAEAh],1
273ECEB xor edx,edx
273ECED mov ecx,3BD5h
273ECF2 call 00000000028468F0h
273ECF7 test al,al
273ECF9 jne short 000000000273ED50h
273ECFB mov rcx,[6F07A48h]
273ED02 cmp dword ptr [rcx+0E0h],0
273ED09 jne short 000000000273ED10h
273ED0B call 00000000006E3490h
273ED10 xor ecx,ecx
273ED12 call 000000000284CC60h ; get_player
273ED17 test rax,rax
273ED1A je short 000000000273ED82h
273ED1C mov rcx,[rax+30h]
273ED20 test rcx,rcx
273ED23 je short 000000000273ED82h
273ED25 mov r9,rbx
273ED28 mov qword ptr [rsp+20h],0
273ED31 mov r8,rdi
273ED34 mov edx,esi
273ED36 call 000000000287FA20h ; SetTeamWithSkill
273ED3B mov rbx,[rsp+40h]
273ED40 mov rbp,[rsp+48h]
273ED45 mov rsi,[rsp+50h]
273ED4A add rsp,30h
273ED4E pop rdi
273ED4F ret
273ED50 xor edx,edx
273ED52 mov ecx,3BD5h
273ED57 call 00000000028467E0h
273ED5C test rax,rax
273ED5F je short 000000000273ED82h
273ED61 mov qword ptr [rsp+28h],0
273ED6A mov r9,rdi
273ED6D mov r8d,esi
273ED70 mov [rsp+20h],rbx
273ED75 mov rdx,rbp
273ED78 mov rcx,rax
273ED7B call 00000000012EFFB0h
273ED80 jmp short 000000000273ED3Bh
273ED82 call 0000000000763330h
273ED87 int 3
273ED88 int 3
273ED89 int 3
273ED8A int 3
273ED8B int 3
273ED8C int 3
273ED8D int 3
273ED8E int 3
273ED8F int 3
273ED90 mov [rsp+8],rbx
273ED95 mov [rsp+10h],rsi
273ED9A push rdi
273ED9B sub rsp,30h
273ED9F cmp byte ptr [724FAE9h],0
273EDA6 mov rbx,r8
273EDA9 mov edi,edx
273EDAB mov rsi,rcx
273EDAE jne short 000000000273EDE7h
273EDB0 lea rcx,[6ED88F8h]
273EDB7 call 00000000007631B0h
273EDBC lea rcx,[6F07A48h]
273EDC3 call 00000000007631B0h
273EDC8 lea rcx,[6E85A68h]
273EDCF call 00000000007631B0h
273EDD4 lea rcx,[6EAC868h]
273EDDB call 00000000007631B0h
273EDE0 mov byte ptr [724FAE9h],1
273EDE7 xor edx,edx
273EDE9 mov ecx,3BD3h
273EDEE call 00000000028468F0h
273EDF3 test al,al
273EDF5 jne near ptr 000000000273EEAFh
273EDFB mov rcx,[6F07A48h]
273EE02 cmp dword ptr [rcx+0E0h],0
273EE09 jne short 000000000273EE10h
273EE0B call 00000000006E3490h
273EE10 xor ecx,ecx
273EE12 call 000000000284C8F0h ; get_mode
273EE17 test rax,rax
273EE1A je near ptr 000000000273EEEAh
273EE20 xor edx,edx
273EE22 mov rcx,rax
273EE25 call 0000000002844370h
273EE2A test al,al
273EE2C jne short 000000000273EE7Ch
273EE2E mov rcx,[6F07A48h]
273EE35 cmp dword ptr [rcx+0E0h],0
273EE3C jne short 000000000273EE43h
273EE3E call 00000000006E3490h
273EE43 xor ecx,ecx
273EE45 call 000000000284CC60h ; get_player
273EE4A test rax,rax
273EE4D je near ptr 000000000273EEEAh
273EE53 mov rcx,[rax+30h]
273EE57 test rcx,rcx
273EE5A je near ptr 000000000273EEEAh
273EE60 xor r9d,r9d
273EE63 mov r8,rbx
273EE66 mov edx,edi
273EE68 mov rbx,[rsp+40h]
273EE6D mov rsi,[rsp+48h]
273EE72 add rsp,30h
273EE76 pop rdi
273EE77 jmp near ptr 000000000287FC50h ; SetTeam
273EE7C mov rcx,[6E85A68h]
273EE83 xor edx,edx
273EE85 call 0000000002061360h
273EE8A mov r8,[6ED88F8h]
273EE91 mov rdx,rax
273EE94 mov rcx,[6EAC868h]
273EE9B mov rbx,[rsp+40h]
273EEA0 mov rsi,[rsp+48h]
273EEA5 add rsp,30h
273EEA9 pop rdi
273EEAA jmp near ptr 0000000002CC2690h
273EEAF xor edx,edx
273EEB1 mov ecx,3BD3h
273EEB6 call 00000000028467E0h
273EEBB test rax,rax
273EEBE je short 000000000273EEEAh
273EEC0 mov r9,rbx
273EEC3 mov qword ptr [rsp+20h],0
273EECC mov r8d,edi
273EECF mov rdx,rsi
273EED2 mov rcx,rax
273EED5 call 00000000012FA650h
273EEDA mov rbx,[rsp+40h]
273EEDF mov rsi,[rsp+48h]
273EEE4 add rsp,30h
273EEE8 pop rdi
273EEE9 ret
273EEEA call 0000000000763330h
273EEEF int 3
273EEF0 mov [rsp+8],rbx
273EEF5 mov [rsp+10h],rsi
273EEFA push rdi
273EEFB sub rsp,30h
273EEFF cmp byte ptr [724FAECh],0
273EF06 mov ebx,r8d
273EF09 mov edi,edx
273EF0B mov rsi,rcx
273EF0E jne short 000000000273EF23h
273EF10 lea rcx,[6F07A48h]
273EF17 call 00000000007631B0h
273EF1C mov byte ptr [724FAECh],1
273EF23 xor edx,edx
273EF25 mov ecx,3BD7h
273EF2A call 00000000028468F0h
273EF2F test al,al
273EF31 jne short 000000000273EF79h
273EF33 mov rcx,[6F07A48h]
273EF3A cmp dword ptr [rcx+0E0h],0
273EF41 jne short 000000000273EF48h
273EF43 call 00000000006E3490h
273EF48 xor ecx,ecx
273EF4A call 000000000284CC60h ; get_player
273EF4F test rax,rax
273EF52 je short 000000000273EFB4h
273EF54 mov rcx,[rax+30h]
273EF58 test rcx,rcx
273EF5B je short 000000000273EFB4h
273EF5D xor r9d,r9d
273EF60 mov r8d,ebx
273EF63 mov edx,edi
273EF65 mov rbx,[rsp+40h]
273EF6A mov rsi,[rsp+48h]
273EF6F add rsp,30h
273EF73 pop rdi
273EF74 jmp near ptr 000000000287F660h ; SetLeader
273EF79 xor edx,edx
273EF7B mov ecx,3BD7h
273EF80 call 00000000028467E0h
273EF85 test rax,rax
273EF88 je short 000000000273EFB4h
273EF8A mov r9d,ebx
273EF8D mov qword ptr [rsp+20h],0
273EF96 mov r8d,edi
273EF99 mov rdx,rsi
273EF9C mov rcx,rax
273EF9F call 00000000012F6780h
273EFA4 mov rbx,[rsp+40h]
273EFA9 mov rsi,[rsp+48h]
273EFAE add rsp,30h
273EFB2 pop rdi
273EFB3 ret
273EFB4 call 0000000000763330h
273EFB9 int 3
273EFBA int 3
273EFBB int 3
273EFBC int 3
273EFBD int 3
273EFBE int 3
273EFBF int 3
273EFC0 mov [rsp+10h],rbx
273EFC5 mov [rsp+18h],rbp
273EFCA push rsi
273EFCB push rdi
273EFCC push r15
273EFCE sub rsp,80h
273EFD5 cmp byte ptr [724FACBh],0
273EFDC mov edi,r9d
273EFDF mov r15d,r8d
273EFE2 movzx ebp,dl
273EFE5 mov rsi,rcx
273EFE8 jne short 000000000273F02Dh
273EFEA lea rcx,[6E3E340h]
273EFF1 call 00000000007631B0h
273EFF6 lea rcx,[6F07A48h]
273EFFD call 00000000007631B0h
273F002 lea rcx,[6E02140h]
273F009 call 00000000007631B0h
273F00E lea rcx,[6F06768h]
273F015 call 00000000007631B0h
273F01A lea rcx,[6EE37F0h]
273F021 call 00000000007631B0h
273F026 mov byte ptr [724FACBh],1
273F02D xorps xmm0,xmm0
273F030 mov [rsp+0A0h],r14
273F038 xor ebx,ebx
273F03A xor edx,edx
273F03C mov ecx,0D01h
273F041 mov [rsp+40h],rbx
273F046 movups [rsp+70h],xmm0
273F04B call 00000000028468F0h
273F050 test al,al
273F052 jne near ptr 000000000273F30Dh
273F058 xor r9d,r9d
273F05B lea rcx,[rsp+60h]
273F060 mov r8d,edi
273F063 mov rdx,rsi
273F066 call 000000000273C090h ; GetMemberBySlot
273F06B mov rdx,[6F06768h]
273F072 lea rcx,[rsp+70h]
273F077 movups xmm0,[rax]
273F07A movups [rsp+70h],xmm0
273F07F call 0000000003480820h
273F084 mov rdi,rax
273F087 test rax,rax
273F08A je near ptr 000000000273F25Eh
273F090 xor edx,edx
273F092 mov rcx,rax
273F095 call 000000000270ED50h
273F09A test rax,rax
273F09D je near ptr 000000000273F25Eh
273F0A3 xor edx,edx
273F0A5 mov rcx,rdi
273F0A8 call 000000000270ED50h
273F0AD test rax,rax
273F0B0 je near ptr 000000000273F34Ah
273F0B6 mov rdx,[6E02140h]
273F0BD lea ecx,[rbx+2]
273F0C0 mov r8,rax
273F0C3 call 00000000000049F0h
273F0C8 test al,al
273F0CA jne short 000000000273F0D0h
273F0CC mov al,1
273F0CE jmp short 000000000273F0F9h
273F0D0 xor edx,edx
273F0D2 mov rcx,rdi
273F0D5 call 000000000270ED50h
273F0DA test rax,rax
273F0DD je near ptr 000000000273F34Ah
273F0E3 mov rdx,[6E02140h]
273F0EA mov ecx,3
273F0EF mov r8,rax
273F0F2 call 00000000000049F0h
273F0F7 xor al,1
273F0F9 cmp [rsp+0C0h],bl
273F100 jne short 000000000273F106h
273F102 mov ecx,ebx
273F104 jmp short 000000000273F10Bh
273F106 mov ecx,ebp
273F108 xor ecx,1
273F10B test cl,al
273F10D je near ptr 000000000273F19Fh
273F113 mov rcx,[6F07A48h]
273F11A cmp [rcx+0E0h],ebx
273F120 jne short 000000000273F127h
273F122 call 00000000006E3490h
273F127 xor ecx,ecx
273F129 call 000000000284C320h ; get_effectManager
273F12E xor r8d,r8d
273F131 lea rcx,[rsp+60h]
273F136 mov rdx,rdi
273F139 mov rsi,rax
273F13C call 000000000270F320h
273F141 xor r8d,r8d
273F144 lea rcx,[rsp+60h]
273F149 mov rdx,rdi
273F14C movsd xmm0,qword ptr [rax]
273F150 mov r14d,[rax+8]
273F154 movsd qword ptr [rsp+50h],xmm0
273F15A call 000000000270F520h
273F15F test rsi,rsi
273F162 je near ptr 000000000273F34Ah
273F168 movups xmm0,[rax]
273F16B lea r9,[rsp+60h]
273F170 mov rdx,[6EE37F0h]
273F177 movsd xmm1,qword ptr [rsp+50h]
273F17D lea r8,[rsp+50h]
273F182 mov rcx,rsi
273F185 movaps [rsp+60h],xmm0
273F18A movsd qword ptr [rsp+50h],xmm1
273F190 mov [rsp+58h],r14d
273F195 mov [rsp+20h],rbx
273F19A call 00000000022DC830h
273F19F xor edx,edx
273F1A1 mov rcx,rdi
273F1A4 call 000000000270ED50h
273F1A9 mov rsi,rax
273F1AC test rax,rax
273F1AF je near ptr 000000000273F34Ah
273F1B5 mov r9,[rax]
273F1B8 mov rdx,[6E02140h]
273F1BF movzx ecx,word ptr [r9+12Ah]
273F1C7 cmp bx,cx
273F1CA jae short 000000000273F1F8h
273F1CC mov r8,[r9+0B0h]
273F1D3 nop dword ptr [rax]
273F1D7 nop word ptr [rax+rax]
273F1E0 movzx eax,bx
273F1E3 add rax,rax
273F1E6 cmp [r8+rax*8],rdx
273F1EA je near ptr 000000000273F27Eh
273F1F0 inc bx
273F1F3 cmp bx,cx
273F1F6 jb short 000000000273F1E0h
273F1F8 mov r8d,1
273F1FE mov rcx,rsi
273F201 call 00000000006E6C50h
273F206 mov r9,[rax+8]
273F20A movzx edx,bpl
273F20E xor dl,1
273F211 mov r8d,r15d
273F214 mov rcx,rsi
273F217 call qword ptr [rax]
273F219 xor edx,edx
273F21B mov rcx,rdi
273F21E call 000000000270ED50h
273F223 test bpl,bpl
273F226 jne short 000000000273F29Fh
273F228 test rax,rax
273F22B je near ptr 000000000273F34Ah
273F231 mov rdx,[6E02140h]
273F238 mov ecx,4
273F23D mov r8,rax
273F240 call 00000000000049F0h
273F245 test rax,rax
273F248 je short 000000000273F25Eh
273F24A mov r8,[rax]
273F24D mov rcx,rax
273F250 mov rdx,[r8+570h]
273F257 call qword ptr [r8+568h]
273F25E mov r14,[rsp+0A0h]
273F266 lea r11,[rsp+80h]
273F26E mov rbx,[r11+28h]
273F272 mov rbp,[r11+30h]
273F276 mov rsp,r11
273F279 pop r15
273F27B pop rdi
273F27C pop rsi
273F27D ret
273F27E movzx ecx,bx
273F281 add rcx,rcx
273F284 mov eax,[r8+rcx*8+8]
273F289 inc eax
273F28B cdqe
273F28D shl rax,4
FUNCTION ClientRest 2879940
2879940 mov rax,rsp
2879943 mov [rax+8],rbx
2879947 mov [rax+10h],rsi
287994B mov [rax+18h],rdi
287994F push r12
2879951 push r14
2879953 push r15
2879955 sub rsp,0D0h
287995C movaps [rax-28h],xmm6
2879960 movaps [rax-38h],xmm7
2879964 mov r15,rcx
2879967 cmp byte ptr [725075Eh],0
287996E jne short 00000000028799EFh
2879970 lea rcx,[6F0AFC8h]
2879977 call 00000000007631B0h
287997C lea rcx,[6F483E0h]
2879983 call 00000000007631B0h
2879988 lea rcx,[6E7E430h]
287998F call 00000000007631B0h
2879994 lea rcx,[6E7E678h]
287999B call 00000000007631B0h
28799A0 lea rcx,[6E7E8C0h]
28799A7 call 00000000007631B0h
28799AC lea rcx,[6F07A48h]
28799B3 call 00000000007631B0h
28799B8 lea rcx,[6EF1930h]
28799BF call 00000000007631B0h
28799C4 lea rcx,[6F06768h]
28799CB call 00000000007631B0h
28799D0 lea rcx,[6F07518h]
28799D7 call 00000000007631B0h
28799DC lea rcx,[6F07760h]
28799E3 call 00000000007631B0h
28799E8 mov byte ptr [725075Eh],1
28799EF xorps xmm0,xmm0
28799F2 movups [rsp+48h],xmm0
28799F7 xor edx,edx
28799F9 mov ecx,0F13h
28799FE call 00000000028468F0h
2879A03 test al,al
2879A05 jne near ptr 0000000002879C5Fh
2879A0B mov rdx,[r15+20h]
2879A0F test rdx,rdx
2879A12 je near ptr 0000000002879CA6h
2879A18 mov r8,[6EF1930h]
2879A1F lea rcx,[rsp+58h]
2879A24 call 000000000325C410h
2879A29 movups xmm0,[rsp+58h]
2879A2E movups [rsp+30h],xmm0
2879A33 movsd xmm1,qword ptr [rsp+68h]
2879A39 movsd qword ptr [rsp+40h],xmm1
2879A3F xor r12d,r12d
2879A42 mov [rsp+20h],r12
2879A47 lea rbx,[rsp+30h]
2879A4C mov [rsp+28h],rbx
2879A51 movsd xmm7,qword ptr [5A3BAA0h]
2879A59 nop dword ptr [rax]
2879A60 mov rdx,[6E7E678h]
2879A67 lea rcx,[rsp+30h]
2879A6C call 0000000003D2B190h
2879A71 test al,al
2879A73 je near ptr 0000000002879C31h
2879A79 mov rdi,[rsp+40h]
2879A7E test rdi,rdi
2879A81 je near ptr 0000000002879CD5h
2879A87 mov rsi,[rdi+38h]
2879A8B mov rcx,[6F07A48h]
2879A92 cmp dword ptr [rcx+0E0h],0
2879A99 jne short 0000000002879AA0h
2879A9B call 00000000006E3490h
2879AA0 xor ecx,ecx
2879AA2 call 000000000284D2C0h ; get_world
2879AA7 test rax,rax
2879AAA je near ptr 0000000002879CD0h
2879AB0 xor r9d,r9d
2879AB3 mov r8,rsi
2879AB6 mov rdx,rax
2879AB9 lea rcx,[rsp+58h]
2879ABE call 0000000002659E90h ; GetCharacterByInstId
2879AC3 movups xmm0,[rax]
2879AC6 movups [rsp+48h],xmm0
2879ACB movups xmm6,[rax]
2879ACE mov r8,[6F07518h]
2879AD5 xor edx,edx
2879AD7 lea rcx,[rsp+80h]
2879ADF call 0000000003480C30h
2879AE4 movaps xmm0,[rsp+80h]
2879AEC movdqa [rsp+90h],xmm0
2879AF5 movdqa [rsp+0A0h],xmm6
2879AFE mov r8,[6F07760h]
2879B05 lea rdx,[rsp+90h]
2879B0D lea rcx,[rsp+0A0h]
2879B15 call 0000000003480CE0h
2879B1A test al,al
2879B1C je short 0000000002879B4Ah
2879B1E mov rdx,[6F06768h]
2879B25 lea rcx,[rsp+48h]
2879B2A call 0000000003480820h
2879B2F test rax,rax
2879B32 je near ptr 0000000002879CACh
2879B38 xor edx,edx
2879B3A mov rcx,rax
2879B3D call 000000000270E380h
2879B42 test al,al
2879B44 jne near ptr 0000000002879A60h
2879B4A xor edx,edx
2879B4C mov rcx,rsi
2879B4F call 00000000022D42A0h
2879B54 test rax,rax
2879B57 je near ptr 0000000002879A60h
2879B5D mov ecx,[rax+14h]
2879B60 test rdi,rdi
2879B63 je near ptr 0000000002879CCBh
2879B69 mov rax,[rdi+28h]
2879B6D test rax,rax
2879B70 je near ptr 0000000002879CC6h
2879B76 movd xmm0,ecx
2879B7A cvtdq2pd xmm0,xmm0
2879B7E mulsd xmm0,xmm7
2879B82 comisd xmm0,qword ptr [rax+10h]
2879B87 jbe near ptr 0000000002879A60h
2879B8D mov byte ptr [rdi+40h],0
2879B91 test rax,rax
2879B94 je near ptr 0000000002879CC1h
2879B9A movd xmm0,ecx
2879B9E cvtdq2pd xmm0,xmm0
2879BA2 mulsd xmm0,xmm7
2879BA6 movsd qword ptr [rax+10h],xmm0
2879BAB mov rcx,[6F483E0h]
2879BB2 call 00000000006FACF0h
2879BB7 mov r14,rax
2879BBA test rax,rax
2879BBD je near ptr 0000000002879CBCh
2879BC3 xor edx,edx
2879BC5 mov rcx,rax
2879BC8 call 00000000007CCEB0h ; .ctor
2879BCD mov [r14+18h],rsi
2879BD1 mov rcx,[6F0AFC8h]
2879BD8 call 00000000006FACF0h
2879BDD mov rsi,rax
2879BE0 test rax,rax
2879BE3 je near ptr 0000000002879CB7h
2879BE9 xor edx,edx
2879BEB mov rcx,rax
2879BEE call 00000000007CCEB0h ; .ctor
2879BF3 mov rax,[rdi+28h]
2879BF7 test rax,rax
2879BFA je near ptr 0000000002879CB2h
2879C00 movsd xmm0,qword ptr [rax+10h]
2879C05 movsd qword ptr [rsi+18h],xmm0
2879C0A mov [rsi+20h],r12d
2879C0E mov [r14+20h],rsi
2879C12 lea rcx,[r14+20h]
2879C16 mov rdx,rsi
2879C19 call 0000000000762CD0h
2879C1E xor r8d,r8d
2879C21 mov rdx,r14
2879C24 mov rcx,r15
2879C27 call 0000000002860290h ; SendMsg
2879C2C jmp near ptr 0000000002879A60h
2879C31 mov rdx,[6E7E430h]
2879C38 mov rcx,rbx
2879C3B call 00000000007FE7D0h
2879C40 jmp short 0000000002879C7Eh
2879C42 mov rdx,[6E7E430h]
2879C49 mov rcx,[rsp+28h]
2879C4E call 00000000007FE7D0h
2879C53 mov rcx,[rsp+20h]
2879C58 test rcx,rcx
2879C5B jne short 0000000002879CDBh
2879C5D jmp short 0000000002879C7Eh
2879C5F xor edx,edx
2879C61 mov ecx,0F13h
2879C66 call 00000000028467E0h
2879C6B test rax,rax
2879C6E je short 0000000002879CA6h
2879C70 xor r8d,r8d
2879C73 mov rdx,r15
2879C76 mov rcx,rax
2879C79 call 00000000012EFA00h
2879C7E lea r11,[rsp+0D0h]
2879C86 mov rbx,[r11+20h]
2879C8A mov rsi,[r11+28h]
2879C8E mov rdi,[r11+30h]
2879C92 movaps xmm6,[r11-10h]
2879C97 movaps xmm7,[r11-20h]
2879C9C mov rsp,r11
2879C9F pop r15
2879CA1 pop r14
2879CA3 pop r12
2879CA5 ret
2879CA6 call 0000000000763330h
2879CAB nop
2879CAC call 0000000000763330h
2879CB1 nop
2879CB2 call 0000000000763330h
2879CB7 call 0000000000763330h
2879CBC call 0000000000763330h
2879CC1 call 0000000000763330h
2879CC6 call 0000000000763330h
2879CCB call 0000000000763330h
2879CD0 call 0000000000763330h
2879CD5 call 0000000000763330h
2879CDA nop
2879CDB call 0000000000701080h
2879CE0 int 3
2879CE1 int 3
2879CE2 int 3
2879CE3 int 3
2879CE4 int 3
2879CE5 int 3
2879CE6 int 3
2879CE7 int 3
2879CE8 int 3
2879CE9 int 3
2879CEA int 3
2879CEB int 3
2879CEC int 3
2879CED int 3
2879CEE int 3
2879CEF int 3
2879CF0 mov [rsp+10h],rsi
2879CF5 push rdi
2879CF6 sub rsp,20h
2879CFA cmp byte ptr [725076Ch],0
2879D01 mov rdi,rdx
2879D04 mov rsi,rcx
2879D07 jne short 0000000002879D1Ch
2879D09 lea rcx,[6F59AC0h]
2879D10 call 00000000007631B0h
2879D15 mov byte ptr [725076Ch],1
2879D1C xor edx,edx
2879D1E mov [rsp+30h],rbx
2879D23 mov ecx,0F21h
2879D28 call 00000000028468F0h
2879D2D test al,al
2879D2F jne short 0000000002879D70h
2879D31 mov rcx,[6F59AC0h]
2879D38 call 00000000006FACF0h
2879D3D mov rbx,rax
2879D40 test rax,rax
2879D43 je short 0000000002879DA1h
2879D45 xor edx,edx
2879D47 mov rcx,rax
2879D4A call 00000000007CCEB0h ; .ctor
2879D4F xor r8d,r8d
2879D52 mov [rbx+18h],rdi
2879D56 mov rdx,rbx
2879D59 mov rcx,rsi
2879D5C mov rbx,[rsp+30h]
2879D61 mov rsi,[rsp+38h]
2879D66 add rsp,20h
2879D6A pop rdi
2879D6B jmp near ptr 0000000002860290h ; SendMsg
2879D70 xor edx,edx
2879D72 mov ecx,0F21h
2879D77 call 00000000028467E0h
2879D7C test rax,rax
2879D7F je short 0000000002879DA1h
2879D81 xor r9d,r9d
2879D84 mov r8,rdi
2879D87 mov rdx,rsi
2879D8A mov rcx,rax
2879D8D mov rbx,[rsp+30h]
2879D92 mov rsi,[rsp+38h]
2879D97 add rsp,20h
2879D9B pop rdi
2879D9C jmp near ptr 0000000001D9F790h
2879DA1 call 0000000000763330h
2879DA6 int 3
2879DA7 int 3
2879DA8 int 3
2879DA9 int 3
2879DAA int 3
2879DAB int 3
2879DAC int 3
2879DAD int 3
2879DAE int 3
2879DAF int 3
2879DB0 mov [rsp+8],rbx
2879DB5 mov [rsp+10h],rsi
2879DBA push rdi
2879DBB push r14
2879DBD push r15
2879DBF sub rsp,1A0h
2879DC6 mov rbx,rdx
2879DC9 mov rdi,rcx
2879DCC cmp byte ptr [7250770h],0
2879DD3 jne near ptr 0000000002879E70h
2879DD9 lea rcx,[6F27148h]
2879DE0 call 00000000007631B0h
2879DE5 lea rcx,[6F27388h]
2879DEC call 00000000007631B0h
2879DF1 lea rcx,[6DF7400h]
2879DF8 call 00000000007631B0h
2879DFD lea rcx,[6E4DB90h]
2879E04 call 00000000007631B0h
2879E09 lea rcx,[6E4DDD8h]
2879E10 call 00000000007631B0h
2879E15 lea rcx,[6E4E020h]
2879E1C call 00000000007631B0h
2879E21 lea rcx,[6E081F0h]
2879E28 call 00000000007631B0h
2879E2D lea rcx,[6F18A70h]
2879E34 call 00000000007631B0h
2879E39 lea rcx,[6F18830h]
2879E40 call 00000000007631B0h
2879E45 lea rcx,[6E301D0h]
2879E4C call 00000000007631B0h
2879E51 lea rcx,[6EC0510h]
2879E58 call 00000000007631B0h
2879E5D lea rcx,[6E9D0C0h]
2879E64 call 00000000007631B0h
2879E69 mov byte ptr [7250770h],1
2879E70 xorps xmm0,xmm0
2879E73 movups [rsp+0B8h],xmm0
2879E7B mov qword ptr [rsp+20h],0
2879E84 mov dword ptr [rsp+1D8h],0
2879E8F xor eax,eax
2879E91 movups [rsp+0A0h],xmm0
2879E99 mov [rsp+0B0h],rax
2879EA1 xorps xmm1,xmm1
2879EA4 movups [rsp+120h],xmm1
2879EAC movups [rsp+130h],xmm1
2879EB4 movups [rsp+140h],xmm1
2879EBC movups [rsp+150h],xmm1
2879EC4 mov [rsp+160h],rax
2879ECC movups [rsp+70h],xmm0
2879ED1 movups [rsp+80h],xmm0
2879ED9 movups [rsp+90h],xmm0
2879EE1 movups [rsp+50h],xmm0
2879EE6 mov [rsp+60h],rax
2879EEB movups [rsp+30h],xmm0
2879EF0 xor edx,edx
2879EF2 mov ecx,90Ch
2879EF7 call 00000000028468F0h
2879EFC test al,al
2879EFE jne near ptr 000000000287A278h
2879F04 xor r8d,r8d
2879F07 mov rdx,rbx
2879F0A mov rcx,rdi
2879F0D call 000000000287A370h ; GetCharInfo
2879F12 mov rbx,rax
2879F15 mov rcx,[6E301D0h]
2879F1C call 00000000006FACF0h
2879F21 mov r15,rax
2879F24 test rax,rax
2879F27 je near ptr 000000000287A29Ch
2879F2D mov rdx,[6F18830h]
2879F34 mov rcx,rax
2879F37 call 000000000325F990h
2879F3C mov [rsp+68h],r15
2879F41 test rbx,rbx
2879F44 je near ptr 000000000287A29Ch
2879F4A mov rdx,[rbx+18h]
2879F4E test rdx,rdx
2879F51 je near ptr 000000000287A29Ch
2879F57 mov r8,[6DF7400h]
2879F5E lea rcx,[rsp+0D0h]
2879F66 call 0000000003AE3690h
2879F6B movups xmm0,[rsp+0D0h]
2879F73 movups [rsp+170h],xmm0
2879F7B movups xmm1,[rsp+0E0h]
2879F83 movups [rsp+180h],xmm1
2879F8B movsd xmm0,qword ptr [rsp+0F0h]
2879F94 movsd qword ptr [rsp+190h],xmm0
2879F9D mov qword ptr [rsp+40h],0
2879FA6 lea rbx,[rsp+170h]
2879FAE mov [rsp+48h],rbx
2879FB3 nop dword ptr [rax]
2879FB7 nop word ptr [rax+rax]
2879FC0 mov rdx,[6E4DDD8h]
2879FC7 lea rcx,[rsp+170h]
2879FCF call 0000000003D588F0h
2879FD4 test al,al
2879FD6 je near ptr 000000000287A22Bh
2879FDC movups xmm0,[rsp+180h]
2879FE4 movups [rsp+0B8h],xmm0
2879FEC mov r9,[6E081F0h]
2879FF3 lea r8,[rsp+1D8h]
2879FFB lea rdx,[rsp+20h]
287A000 lea rcx,[rsp+0B8h]
287A008 call 000000000322E300h
287A00D mov rdi,[rsp+20h]
287A012 mov r14d,[rsp+1D8h]
287A01A mov rcx,[6E9D0C0h]
287A021 cmp dword ptr [rcx+0E0h],0
287A028 jne short 000000000287A02Fh
287A02A call 00000000006E3490h
287A02F cmp byte ptr [72507FCh],0
287A036 jne short 000000000287A04Bh
287A038 lea rcx,[6E9D0C0h]
287A03F call 00000000007631B0h
287A044 mov byte ptr [72507FCh],1
287A04B mov rcx,[6E9D0C0h]
287A052 cmp dword ptr [rcx+0E0h],0
287A059 jne short 000000000287A060h
287A05B call 00000000006E3490h
287A060 mov rax,[6E9D0C0h]
287A067 mov rcx,[rax+0B8h]
287A06E mov rdx,[rcx+0A0h]
287A075 test rdx,rdx
287A078 je near ptr 000000000287A2A2h
287A07E xor r8d,r8d
287A081 lea rcx,[rsp+0D0h]
287A089 call 00000000020E64D0h
287A08E movups xmm0,[rax]
287A091 movaps [rsp+120h],xmm0
287A099 movups xmm1,[rax+10h]
287A09D movaps [rsp+130h],xmm1
287A0A5 movups xmm0,[rax+20h]
287A0A9 movaps [rsp+140h],xmm0
287A0B1 movups xmm1,[rax+30h]
287A0B5 movaps [rsp+150h],xmm1
287A0BD movsd xmm0,qword ptr [rax+40h]
287A0C2 movsd qword ptr [rsp+160h],xmm0
287A0CB mov r9,[6EC0510h]
287A0D2 lea r8,[rsp+0A0h]
287A0DA mov rdx,rdi
287A0DD lea rcx,[rsp+120h]
287A0E5 call 000000000365FDA0h
287A0EA test al,al
287A0EC je near ptr 0000000002879FC0h
287A0F2 xor edi,edi
287A0F4 xor r8d,r8d
287A0F7 lea rdx,[rsp+0A0h]
287A0FF lea rcx,[rsp+0D0h]
287A107 call 00000000020CA670h
287A10C movups xmm0,[rax]
287A10F movups [rsp+70h],xmm0
287A114 movups xmm1,[rax+10h]
287A118 movups [rsp+80h],xmm1
287A120 movups xmm0,[rax+20h]
287A124 movups [rsp+90h],xmm0
287A12C mov rdx,[6F27148h]
287A133 lea rcx,[rsp+70h]
287A138 call 0000000000805AF0h
287A13D mov esi,eax
287A13F nop
287A140 cmp edi,esi
287A142 jge near ptr 0000000002879FC0h
287A148 xor r8d,r8d
287A14B lea rdx,[rsp+0A0h]
287A153 lea rcx,[rsp+0D0h]
287A15B call 00000000020CA670h
287A160 movups xmm0,[rax]
287A163 movups [rsp+70h],xmm0
287A168 movups xmm1,[rax+10h]
287A16C movups [rsp+80h],xmm1
287A174 movups xmm0,[rax+20h]
287A178 movups [rsp+90h],xmm0
287A180 mov r9,[6F27388h]
287A187 mov r8d,edi
287A18A lea rdx,[rsp+70h]
287A18F lea rcx,[rsp+0D0h]
287A197 call 0000000003950D50h
287A19C movups xmm0,[rsp+0D0h]
287A1A4 movups [rsp+50h],xmm0
287A1A9 movsd xmm1,qword ptr [rsp+0E0h]
287A1B2 movsd qword ptr [rsp+60h],xmm1
287A1B8 xor edx,edx
287A1BA lea rcx,[rsp+50h]
287A1BF call 00000000020CAAB0h
287A1C4 cmp eax,r14d
287A1C7 jne short 000000000287A224h
287A1C9 xorps xmm0,xmm0
287A1CC movups [rsp+30h],xmm0
287A1D1 xor edx,edx
287A1D3 lea rcx,[rsp+50h]
287A1D8 call 00000000020CAAF0h
287A1DD mov [rsp+30h],rax
287A1E2 mov rdx,rax
287A1E5 lea rcx,[rsp+30h]
287A1EA call 0000000000762CD0h
287A1EF xor edx,edx
287A1F1 lea rcx,[rsp+50h]
287A1F6 call 00000000020CAB30h
287A1FB mov [rsp+38h],eax
287A1FF movaps xmm0,[rsp+30h]
287A204 movdqa [rsp+0D0h],xmm0
287A20D mov r8,[6F18A70h]
287A214 lea rdx,[rsp+0D0h]
287A21C mov rcx,r15
287A21F call 00000000000B9320h
287A224 inc edi
287A226 jmp near ptr 000000000287A140h
287A22B mov rdx,[6E4DB90h]
287A232 mov rcx,rbx
287A235 call 00000000007FE7D0h
287A23A jmp short 000000000287A25Ch
287A23C mov rdx,[6E4DB90h]
287A243 mov rcx,[rsp+48h]
287A248 call 00000000007FE7D0h
287A24D mov rcx,[rsp+40h]
287A252 test rcx,rcx
287A255 jne short 000000000287A2A8h
287A257 mov r15,[rsp+68h]
287A25C mov rax,r15
287A25F lea r11,[rsp+1A0h]
287A267 mov rbx,[r11+20h]
287A26B mov rsi,[r11+28h]
287A26F mov rsp,r11
287A272 pop r15
287A274 pop r14
287A276 pop rdi
287A277 ret
287A278 xor edx,edx
287A27A mov ecx,90Ch
287A27F call 00000000028467E0h
287A284 test rax,rax
287A287 je short 000000000287A29Ch
287A289 xor r9d,r9d
287A28C mov r8,rbx
287A28F mov rdx,rdi
287A292 mov rcx,rax
287A295 call 000000000282C2F0h
287A29A jmp short 000000000287A25Fh
287A29C call 0000000000763330h
287A2A1 nop
287A2A2 call 0000000000763330h
287A2A7 nop
287A2A8 call 0000000000701080h
287A2AD int 3
287A2AE int 3
287A2AF int 3
287A2B0 mov [rsp+8],rbx
287A2B5 mov [rsp+10h],rsi
287A2BA push rdi
287A2BB sub rsp,20h
287A2BF cmp byte ptr [725075Bh],0
287A2C6 mov rdi,rdx
287A2C9 mov rbx,rcx
287A2CC jne short 000000000287A2E1h
287A2CE lea rcx,[6F59B90h]
287A2D5 call 00000000007631B0h
287A2DA mov byte ptr [725075Bh],1
287A2E1 xor esi,esi
287A2E3 xor edx,edx
287A2E5 mov ecx,562h
287A2EA mov [rsp+48h],rsi
287A2EF call 00000000028468F0h
287A2F4 test al,al
287A2F6 jne short 000000000287A333h
287A2F8 mov rcx,[rbx+18h]
287A2FC test rcx,rcx
287A2FF je short 000000000287A365h
287A301 mov r9,[6F59B90h]
287A308 lea r8,[rsp+48h]
287A30D mov rdx,rdi
287A310 call 0000000003AE7B40h
287A315 mov rcx,[rsp+48h]
287A31A test al,al
287A31C cmove rcx,rsi
287A320 mov rax,rcx
287A323 mov rbx,[rsp+30h]
287A328 mov rsi,[rsp+38h]
287A32D add rsp,20h
287A331 pop rdi
287A332 ret
287A333 xor edx,edx
287A335 mov ecx,562h
287A33A call 00000000028467E0h
287A33F test rax,rax
287A342 je short 000000000287A365h
287A344 xor r9d,r9d
287A347 mov r8,rdi
287A34A mov rdx,rbx
287A34D mov rcx,rax
287A350 call 000000000281BF50h
287A355 mov rbx,[rsp+30h]
287A35A mov rsi,[rsp+38h]
287A35F add rsp,20h
287A363 pop rdi
287A364 ret
287A365 call 0000000000763330h
287A36A int 3
287A36B int 3
287A36C int 3
287A36D int 3
287A36E int 3
287A36F int 3
287A370 mov [rsp+8],rbx
287A375 mov [rsp+10h],rsi
287A37A push rdi
287A37B sub rsp,20h
287A37F cmp byte ptr [725075Ah],0
287A386 mov rdi,rdx
287A389 mov rbx,rcx
287A38C jne short 000000000287A3A1h
287A38E lea rcx,[6EB5188h]
287A395 call 00000000007631B0h
287A39A mov byte ptr [725075Ah],1
287A3A1 xor esi,esi
287A3A3 xor edx,edx
287A3A5 mov ecx,631h
287A3AA mov [rsp+48h],rsi
287A3AF call 00000000028468F0h
287A3B4 test al,al
287A3B6 jne short 000000000287A3F3h
287A3B8 mov rcx,[rbx+30h]
287A3BC test rcx,rcx
287A3BF je short 000000000287A425h
287A3C1 mov r9,[6EB5188h]
287A3C8 lea r8,[rsp+48h]
287A3CD mov rdx,rdi
287A3D0 call 0000000003AE7B40h
287A3D5 mov rcx,[rsp+48h]
287A3DA test al,al
287A3DC cmove rcx,rsi
287A3E0 mov rax,rcx
287A3E3 mov rbx,[rsp+30h]
287A3E8 mov rsi,[rsp+38h]
287A3ED add rsp,20h
287A3F1 pop rdi
287A3F2 ret
287A3F3 xor edx,edx
287A3F5 mov ecx,631h
287A3FA call 00000000028467E0h
287A3FF test rax,rax
287A402 je short 000000000287A425h
287A404 xor r9d,r9d
287A407 mov r8,rdi
287A40A mov rdx,rbx
287A40D mov rcx,rax
287A410 call 000000000281FBF0h
287A415 mov rbx,[rsp+30h]
287A41A mov rsi,[rsp+38h]
287A41F add rsp,20h
287A423 pop rdi
287A424 ret
287A425 call 0000000000763330h
287A42A int 3
287A42B int 3
287A42C int 3
287A42D int 3
287A42E int 3
287A42F int 3
287A430 push rdi
287A432 sub rsp,20h
287A436 cmp byte ptr [725078Ch],0
287A43D mov rdi,rcx
287A440 jne short 000000000287A46Dh
287A442 lea rcx,[6F4FD48h]
287A449 call 00000000007631B0h
287A44E lea rcx,[6EA3CC8h]
287A455 call 00000000007631B0h
287A45A lea rcx,[6E2B408h]
287A461 call 00000000007631B0h
287A466 mov byte ptr [725078Ch],1
287A46D xor edx,edx
287A46F mov [rsp+30h],rbx
287A474 mov ecx,0F68h
287A479 call 00000000028468F0h
287A47E test al,al
287A480 jne near ptr 000000000287A523h
287A486 mov rcx,[6F4FD48h]
287A48D call 00000000006FACF0h
287A492 mov rbx,rax
287A495 test rax,rax
287A498 je near ptr 000000000287A54Ch
287A49E xor edx,edx
287A4A0 mov rcx,rax
287A4A3 call 0000000001E6DD10h
287A4A8 mov rcx,[6E2B408h]
287A4AF xor r8d,r8d
287A4B2 mov rdx,rdi
287A4B5 call 00000000042FEDF0h
287A4BA xor r8d,r8d
287A4BD mov rdx,rax
287A4C0 mov rcx,rbx
287A4C3 call 0000000001E6DFE0h
287A4C8 mov rax,[6EA3CC8h]
287A4CF mov rax,[rax+20h]
287A4D3 test byte ptr [rax+132h],1
287A4DA jne short 000000000287A4E4h
287A4DC mov rcx,rax
287A4DF call 00000000006E70D0h
287A4E4 mov rax,[rax+0C0h]
287A4EB mov rax,[rax]
287A4EE test byte ptr [rax+132h],1
287A4F5 jne short 000000000287A4FFh
287A4F7 mov rcx,rax
287A4FA call 00000000006E70D0h
287A4FF mov rax,[rax+0B8h]
287A506 mov rcx,[rax]
287A509 test rcx,rcx
287A50C je short 000000000287A54Ch
287A50E xor r8d,r8d
287A511 mov rdx,rbx
287A514 mov rbx,[rsp+30h]
287A519 add rsp,20h
287A51D pop rdi
287A51E jmp near ptr 0000000004596910h
287A523 xor edx,edx
287A525 mov ecx,0F68h
287A52A call 00000000028467E0h
287A52F test rax,rax
287A532 je short 000000000287A54Ch
287A534 xor r8d,r8d
287A537 mov rdx,rdi
287A53A mov rcx,rax
287A53D mov rbx,[rsp+30h]
287A542 add rsp,20h
287A546 pop rdi
287A547 jmp near ptr 00000000012EFA00h
287A54C call 0000000000763330h
287A551 int 3
287A552 int 3
287A553 int 3
287A554 int 3
287A555 int 3
287A556 int 3
287A557 int 3
287A558 int 3
287A559 int 3
287A55A int 3
287A55B int 3
287A55C int 3
287A55D int 3
287A55E int 3
287A55F int 3
287A560 mov [rsp+10h],rsi
287A565 push rdi
287A566 sub rsp,20h
287A56A cmp byte ptr [725078Eh],0
287A571 mov edi,edx
287A573 mov rsi,rcx
287A576 jne short 000000000287A5AFh
287A578 lea rcx,[6F4FD48h]
287A57F call 00000000007631B0h
287A584 lea rcx,[6EA3CC8h]
287A58B call 00000000007631B0h
287A590 lea rcx,[6E363E0h]
287A597 call 00000000007631B0h
287A59C lea rcx,[6F0A5D8h]
287A5A3 call 00000000007631B0h
287A5A8 mov byte ptr [725078Eh],1
287A5AF xor edx,edx
287A5B1 mov ecx,0F6Ah
287A5B6 call 00000000028468F0h
287A5BB test al,al
287A5BD jne near ptr 000000000287A683h
287A5C3 mov [rsp+30h],rbx
287A5C8 mov rcx,[6F4FD48h]
287A5CF call 00000000006FACF0h
287A5D4 mov rbx,rax
287A5D7 test rax,rax
287A5DA je near ptr 000000000287A6B5h
287A5E0 xor edx,edx
287A5E2 mov rcx,rax
287A5E5 call 0000000001E6DD10h
287A5EA mov rcx,[6E363E0h]
287A5F1 lea rdx,[rsp+48h]
287A5F6 mov [rsp+48h],edi
287A5FA call 00000000006E3BE0h
287A5FF mov rcx,[6F0A5D8h]
287A606 xor r9d,r9d
287A609 mov r8,rax
287A60C mov rdx,rsi
287A60F call 00000000043023B0h
287A614 xor r8d,r8d
287A617 mov rdx,rax
287A61A mov rcx,rbx
287A61D call 0000000001E6DFE0h
287A622 mov rax,[6EA3CC8h]
287A629 mov rax,[rax+20h]
287A62D test byte ptr [rax+132h],1
287A634 jne short 000000000287A63Eh
287A636 mov rcx,rax
287A639 call 00000000006E70D0h
287A63E mov rax,[rax+0C0h]
287A645 mov rax,[rax]
287A648 test byte ptr [rax+132h],1
287A64F jne short 000000000287A659h
287A651 mov rcx,rax
287A654 call 00000000006E70D0h
287A659 mov rax,[rax+0B8h]
287A660 mov rcx,[rax]
287A663 test rcx,rcx
287A666 je short 000000000287A6B5h
287A668 xor r8d,r8d
287A66B mov rdx,rbx
287A66E call 0000000004596910h
287A673 mov rbx,[rsp+30h]
287A678 mov rsi,[rsp+38h]
287A67D add rsp,20h
287A681 pop rdi
287A682 ret
287A683 xor edx,edx
287A685 mov ecx,0F6Ah
287A68A call 00000000028467E0h
287A68F test rax,rax
287A692 je short 000000000287A6AFh
287A694 xor r9d,r9d
287A697 mov r8d,edi
287A69A mov rdx,rsi
287A69D mov rcx,rax
287A6A0 mov rsi,[rsp+38h]
287A6A5 add rsp,20h
287A6A9 pop rdi
287A6AA jmp near ptr 00000000012F14F0h
287A6AF call 0000000000763330h
287A6B4 int 3
287A6B5 call 0000000000763330h
287A6BA int 3
287A6BB int 3
287A6BC int 3
287A6BD int 3
287A6BE int 3
287A6BF int 3
287A6C0 mov [rsp+10h],rsi
287A6C5 push rdi
287A6C6 sub rsp,20h
287A6CA cmp byte ptr [725078Dh],0
287A6D1 mov edi,edx
287A6D3 mov rsi,rcx
287A6D6 jne short 000000000287A70Fh
287A6D8 lea rcx,[6F4FD48h]
287A6DF call 00000000007631B0h
287A6E4 lea rcx,[6EA3CC8h]
287A6EB call 00000000007631B0h
287A6F0 lea rcx,[6E363E0h]
287A6F7 call 00000000007631B0h
287A6FC lea rcx,[6F0A818h]
287A703 call 00000000007631B0h
287A708 mov byte ptr [725078Dh],1
287A70F xor edx,edx
287A711 mov ecx,0F69h
287A716 call 00000000028468F0h
287A71B test al,al
287A71D jne near ptr 000000000287A7E3h
287A723 mov [rsp+30h],rbx
287A728 mov rcx,[6F4FD48h]
287A72F call 00000000006FACF0h
287A734 mov rbx,rax
287A737 test rax,rax
287A73A je near ptr 000000000287A815h
287A740 xor edx,edx
287A742 mov rcx,rax
287A745 call 0000000001E6DD10h
287A74A mov rcx,[6E363E0h]
287A751 lea rdx,[rsp+48h]
287A756 mov [rsp+48h],edi
287A75A call 00000000006E3BE0h
287A75F mov rcx,[6F0A818h]
287A766 xor r9d,r9d
287A769 mov r8,rax
287A76C mov rdx,rsi
287A76F call 00000000043023B0h
287A774 xor r8d,r8d
287A777 mov rdx,rax
287A77A mov rcx,rbx
287A77D call 0000000001E6DFE0h
287A782 mov rax,[6EA3CC8h]
287A789 mov rax,[rax+20h]
287A78D test byte ptr [rax+132h],1
287A794 jne short 000000000287A79Eh
287A796 mov rcx,rax
287A799 call 00000000006E70D0h
287A79E mov rax,[rax+0C0h]
287A7A5 mov rax,[rax]
287A7A8 test byte ptr [rax+132h],1
287A7AF jne short 000000000287A7B9h
287A7B1 mov rcx,rax
287A7B4 call 00000000006E70D0h
287A7B9 mov rax,[rax+0B8h]
287A7C0 mov rcx,[rax]
287A7C3 test rcx,rcx
287A7C6 je short 000000000287A815h
287A7C8 xor r8d,r8d
287A7CB mov rdx,rbx
287A7CE call 0000000004596910h
287A7D3 mov rbx,[rsp+30h]
287A7D8 mov rsi,[rsp+38h]
287A7DD add rsp,20h
287A7E1 pop rdi
287A7E2 ret
287A7E3 xor edx,edx
287A7E5 mov ecx,0F69h
287A7EA call 00000000028467E0h
287A7EF test rax,rax
287A7F2 je short 000000000287A80Fh
287A7F4 xor r9d,r9d
287A7F7 mov r8d,edi
287A7FA mov rdx,rsi
287A7FD mov rcx,rax
287A800 mov rsi,[rsp+38h]
287A805 add rsp,20h
287A809 pop rdi
287A80A jmp near ptr 00000000012F14F0h
287A80F call 0000000000763330h
287A814 int 3
287A815 call 0000000000763330h
287A81A int 3
287A81B int 3
287A81C int 3
287A81D int 3
287A81E int 3
287A81F int 3
287A820 mov [rsp+8],rbx
287A825 push rdi
287A826 sub rsp,50h
287A82A cmp byte ptr [7250788h],0
287A831 mov rbx,rdx
287A834 mov rdi,rcx
287A837 jne short 000000000287A888h
287A839 lea rcx,[6E375C0h]
287A840 call 00000000007631B0h
287A845 lea rcx,[6EE2890h]
287A84C call 00000000007631B0h
287A851 lea rcx,[6F07A48h]
287A858 call 00000000007631B0h
287A85D lea rcx,[6F06768h]
287A864 call 00000000007631B0h
287A869 lea rcx,[6F22E80h]
287A870 call 00000000007631B0h
287A875 lea rcx,[6E670F0h]
287A87C call 00000000007631B0h
287A881 mov byte ptr [7250788h],1
287A888 xorps xmm0,xmm0
287A88B mov qword ptr [rsp+78h],0
287A894 xor edx,edx
287A896 mov ecx,0F64h
287A89B movups [rsp+30h],xmm0
287A8A0 call 00000000028468F0h
287A8A5 test al,al
287A8A7 jne near ptr 000000000287AA3Eh
287A8AD mov rcx,[6F07A48h]
287A8B4 cmp dword ptr [rcx+0E0h],0
287A8BB jne short 000000000287A8C2h
287A8BD call 00000000006E3490h
287A8C2 xor ecx,ecx
287A8C4 call 000000000284CC60h ; get_player
287A8C9 test rax,rax
287A8CC je near ptr 000000000287AA6Bh
287A8D2 test rbx,rbx
287A8D5 je near ptr 000000000287AA6Bh
287A8DB mov rcx,[rax+40h]
287A8DF test rcx,rcx
287A8E2 je near ptr 000000000287AA6Bh
287A8E8 mov rdx,[rbx+18h]
287A8EC lea r8,[rsp+78h]
287A8F1 xor r9d,r9d
287A8F4 call 00000000022B8580h
287A8F9 test al,al
287A8FB je near ptr 000000000287AA33h
287A901 mov rdi,[rsp+78h]
287A906 test rdi,rdi
287A909 je near ptr 000000000287AA6Bh
287A90F mov rdi,[rdi+28h]
287A913 test rdi,rdi
287A916 je near ptr 000000000287A9DEh
287A91C mov rdx,[6F22E80h]
287A923 mov r8,[rdi]
287A926 movzx eax,byte ptr [rdx+12Ch]
287A92D cmp [r8+12Ch],al
287A934 jb near ptr 000000000287A9DEh
287A93A movzx ecx,al
287A93D mov rax,[r8+0C8h]
287A944 cmp [rax+rcx*8-8],rdx
287A949 jne near ptr 000000000287A9DEh
287A94F cmp qword ptr [rdi+50h],0
287A954 mov eax,[rbx+28h]
287A957 mov [rdi+40h],eax
287A95A mov rax,[rbx+20h]
287A95E mov [rdi+38h],rax
287A962 jbe short 000000000287A9DEh
287A964 mov rcx,[6F07A48h]
287A96B cmp dword ptr [rcx+0E0h],0
287A972 jne short 000000000287A979h
287A974 call 00000000006E3490h
287A979 xor ecx,ecx
287A97B call 000000000284D2C0h ; get_world
287A980 test rax,rax
287A983 je near ptr 000000000287AA6Bh
287A989 mov r8,[rdi+50h]
287A98D lea rcx,[rsp+40h]
287A992 xor r9d,r9d
287A995 mov rdx,rax
287A998 call 0000000002659E90h ; GetCharacterByInstId
287A99D mov rdx,[6F06768h]
287A9A4 lea rcx,[rsp+30h]
287A9A9 movups xmm0,[rax]
287A9AC movups [rsp+30h],xmm0
287A9B1 call 0000000003480820h
287A9B6 test rax,rax
287A9B9 je short 000000000287A9DEh
287A9BB mov rdx,[6E375C0h]
287A9C2 mov rcx,rax
287A9C5 call 0000000002C7C260h
287A9CA test rax,rax
287A9CD je short 000000000287A9DEh
287A9CF xor r8d,r8d
287A9D2 mov rcx,rax
287A9D5 lea edx,[r8+4]
287A9D9 call 000000000261E8C0h
287A9DE mov rcx,[6F07A48h]
287A9E5 cmp dword ptr [rcx+0E0h],0
287A9EC jne short 000000000287A9F3h
287A9EE call 00000000006E3490h
287A9F3 xor ecx,ecx
287A9F5 call 000000000284CC60h ; get_player
287A9FA test rax,rax
287A9FD je short 000000000287AA6Bh
287A9FF mov rcx,[rax+28h]
287AA03 test rcx,rcx
287AA06 je short 000000000287AA6Bh
287AA08 xor edx,edx
287AA0A call 000000000273FCF0h ; WriteEventLog
287AA0F mov rax,[6EE2890h]
287AA16 mov r9,[rbx+20h]
287AA1A mov r8,[rbx+28h]
287AA1E mov rdx,[rbx+18h]
287AA22 mov rcx,[6E670F0h]
287AA29 mov [rsp+20h],rax
287AA2E call 0000000002CC3200h
287AA33 mov rbx,[rsp+60h]
287AA38 add rsp,50h
287AA3C pop rdi
287AA3D ret
287AA3E xor edx,edx
287AA40 mov ecx,0F64h
287AA45 call 00000000028467E0h
287AA4A test rax,rax
287AA4D je short 000000000287AA6Bh
287AA4F xor r9d,r9d
287AA52 mov r8,rbx
287AA55 mov rdx,rdi
287AA58 mov rcx,rax
287AA5B call 00000000012FB340h
287AA60 mov rbx,[rsp+60h]
287AA65 add rsp,50h
287AA69 pop rdi
287AA6A ret
287AA6B call 0000000000763330h
287AA70 int 3
287AA71 int 3
287AA72 int 3
287AA73 int 3
287AA74 int 3
287AA75 int 3
287AA76 int 3
287AA77 int 3
287AA78 int 3
287AA79 int 3
287AA7A int 3
287AA7B int 3
287AA7C int 3
287AA7D int 3
287AA7E int 3
287AA7F int 3
287AA80 mov [rsp+8],rbx
287AA85 mov [rsp+10h],rsi
287AA8A push rdi
287AA8B sub rsp,60h
287AA8F cmp byte ptr [7250785h],0
287AA96 mov rbx,rdx
287AA99 mov rdi,rcx
287AA9C jne short 000000000287AB1Dh
287AA9E lea rcx,[6E375C0h]
287AAA5 call 00000000007631B0h
287AAAA lea rcx,[6E3C7E0h]
287AAB1 call 00000000007631B0h
287AAB6 lea rcx,[6EDF8A8h]
287AABD call 00000000007631B0h
287AAC2 lea rcx,[6ED9460h]
287AAC9 call 00000000007631B0h
287AACE lea rcx,[6F07A48h]
287AAD5 call 00000000007631B0h
287AADA lea rcx,[6F21EC0h]
287AAE1 call 00000000007631B0h
287AAE6 lea rcx,[6F06768h]
287AAED call 00000000007631B0h
287AAF2 lea rcx,[6F22E80h]
287AAF9 call 00000000007631B0h
287AAFE lea rcx,[6E51690h]
287AB05 call 00000000007631B0h
287AB0A lea rcx,[6E51448h]
287AB11 call 00000000007631B0h
287AB16 mov byte ptr [7250785h],1
287AB1D xor esi,esi
287AB1F xorps xmm0,xmm0
287AB22 xor edx,edx
287AB24 mov [rsp+88h],rsi
287AB2C mov ecx,0F61h
287AB31 mov [rsp+20h],rsi
287AB36 mov [rsp+28h],rsi
287AB3B mov [rsp+30h],rsi
287AB40 movups [rsp+38h],xmm0
287AB45 call 00000000028468F0h
287AB4A test al,al
287AB4C jne near ptr 000000000287AF6Bh
287AB52 mov rcx,[6F07A48h]
287AB59 cmp [rcx+0E0h],esi
287AB5F jne short 000000000287AB66h
287AB61 call 00000000006E3490h
287AB66 xor ecx,ecx
287AB68 call 000000000284CC60h ; get_player
287AB6D test rax,rax
287AB70 je near ptr 000000000287AF9Dh
287AB76 test rbx,rbx
287AB79 je near ptr 000000000287AF9Dh
287AB7F mov rcx,[rax+40h]
287AB83 test rcx,rcx
287AB86 je near ptr 000000000287AF9Dh
287AB8C mov rdx,[rbx+20h]
287AB90 lea r8,[rsp+88h]
287AB98 xor r9d,r9d
287AB9B call 00000000022B8420h
287ABA0 test al,al
287ABA2 je short 000000000287ABF2h
287ABA4 mov rdx,[rsp+88h]
287ABAC test rdx,rdx
287ABAF je near ptr 000000000287AF9Dh
287ABB5 mov rdx,[rdx+28h]
287ABB9 test rdx,rdx
287ABBC je short 000000000287ABF2h
287ABBE mov r8,[6F21EC0h]
287ABC5 mov r9,[rdx]
287ABC8 movzx eax,byte ptr [r8+12Ch]
287ABD0 cmp [r9+12Ch],al
287ABD7 jb short 000000000287ABF2h
287ABD9 movzx ecx,al
287ABDC mov rax,[r9+0C8h]
287ABE3 cmp [rax+rcx*8-8],r8
287ABE8 jne short 000000000287ABF2h
287ABEA mov rax,[rbx+18h]
287ABEE mov [rdx+38h],rax
287ABF2 mov rcx,[6F07A48h]
287ABF9 cmp [rcx+0E0h],esi
287ABFF jne short 000000000287AC06h
287AC01 call 00000000006E3490h
287AC06 xor ecx,ecx
287AC08 call 000000000284CC60h ; get_player
287AC0D test rax,rax
287AC10 je near ptr 000000000287AF9Dh
287AC16 mov rcx,[rax+40h]
287AC1A test rcx,rcx
287AC1D je near ptr 000000000287AF9Dh
287AC23 mov rdx,[rbx+30h]
287AC27 lea r8,[rsp+20h]
287AC2C xor r9d,r9d
287AC2F call 00000000022B8580h
287AC34 test al,al
287AC36 je near ptr 000000000287AD49h
287AC3C mov rdi,[rsp+20h]
287AC41 test rdi,rdi
287AC44 je near ptr 000000000287AF9Dh
287AC4A mov rdi,[rdi+28h]
287AC4E test rdi,rdi
287AC51 je near ptr 000000000287AD49h
287AC57 mov rdx,[6F22E80h]
287AC5E mov r8,[rdi]
287AC61 movzx eax,byte ptr [rdx+12Ch]
287AC68 cmp [r8+12Ch],al
287AC6F jb near ptr 000000000287AD49h
287AC75 movzx ecx,al
287AC78 mov rax,[r8+0C8h]
287AC7F cmp [rax+rcx*8-8],rdx
287AC84 jne near ptr 000000000287AD49h
287AC8A mov [rdi+58h],rsi
287AC8E cmp [rdi+50h],rsi
287AC92 jbe near ptr 000000000287AD49h
287AC98 mov rcx,[6F07A48h]
287AC9F cmp [rcx+0E0h],esi
287ACA5 jne short 000000000287ACACh
287ACA7 call 00000000006E3490h
287ACAC xor ecx,ecx
287ACAE call 000000000284D2C0h ; get_world
287ACB3 test rax,rax
287ACB6 je near ptr 000000000287AF9Dh
287ACBC mov r8,[rdi+50h]
287ACC0 lea rcx,[rsp+48h]
287ACC5 xor r9d,r9d
287ACC8 mov rdx,rax
287ACCB call 0000000002659E90h ; GetCharacterByInstId
287ACD0 mov rdx,[6F06768h]
287ACD7 lea rcx,[rsp+38h]
287ACDC movups xmm0,[rax]
287ACDF movups [rsp+38h],xmm0
287ACE4 call 0000000003480820h
287ACE9 mov rdi,rax
287ACEC test rax,rax
287ACEF je short 000000000287AD32h
287ACF1 mov rdx,[6E375C0h]
287ACF8 mov rcx,rax
287ACFB call 0000000002C7C260h
287AD00 test rax,rax
287AD03 je short 000000000287AD14h
287AD05 xor r8d,r8d
287AD08 mov rcx,rax
287AD0B lea edx,[r8+6]
287AD0F call 000000000261E8C0h
287AD14 mov rdx,[6E3C7E0h]
287AD1B mov rcx,rdi
287AD1E call 0000000002C7C260h
287AD23 test rax,rax
287AD26 je short 000000000287AD32h
287AD28 xor edx,edx
287AD2A mov rcx,rax
287AD2D call 00000000024E3300h
287AD32 mov r8,[6ED9460h]
287AD39 mov rdx,[rbx+30h]
287AD3D mov rcx,[6E51690h]
287AD44 call 0000000002CC3530h
287AD49 mov rcx,[6F07A48h]
287AD50 cmp [rcx+0E0h],esi
287AD56 jne short 000000000287AD5Dh
287AD58 call 00000000006E3490h
287AD5D xor ecx,ecx
287AD5F call 000000000284CC60h ; get_player
287AD64 test rax,rax
287AD67 je near ptr 000000000287AF9Dh
287AD6D mov rcx,[rax+40h]
287AD71 test rcx,rcx
287AD74 je near ptr 000000000287AF9Dh
287AD7A mov rdx,[rbx+28h]
287AD7E lea r8,[rsp+28h]
287AD83 xor r9d,r9d
287AD86 call 00000000022B8420h
287AD8B test al,al
287AD8D je short 000000000287ADD6h
287AD8F mov rdx,[rsp+28h]
287AD94 test rdx,rdx
287AD97 je near ptr 000000000287AF9Dh
287AD9D mov rdx,[rdx+28h]
287ADA1 test rdx,rdx
287ADA4 je short 000000000287ADD6h
287ADA6 mov r8,[6F21EC0h]
287ADAD mov r9,[rdx]
287ADB0 movzx eax,byte ptr [r8+12Ch]
287ADB8 cmp [r9+12Ch],al
287ADBF jb short 000000000287ADD6h
287ADC1 movzx ecx,al
287ADC4 mov rax,[r9+0C8h]
287ADCB cmp [rax+rcx*8-8],r8
287ADD0 jne short 000000000287ADD6h
287ADD2 mov [rdx+38h],rsi
287ADD6 mov rcx,[6F07A48h]
287ADDD cmp [rcx+0E0h],esi
287ADE3 jne short 000000000287ADEAh
287ADE5 call 00000000006E3490h
287ADEA xor ecx,ecx
287ADEC call 000000000284CC60h ; get_player
287ADF1 test rax,rax
287ADF4 je near ptr 000000000287AF9Dh
287ADFA mov rcx,[rax+40h]
287ADFE test rcx,rcx
287AE01 je near ptr 000000000287AF9Dh
287AE07 mov rdx,[rbx+18h]
287AE0B lea r8,[rsp+30h]
287AE10 xor r9d,r9d
287AE13 call 00000000022B8580h
287AE18 test al,al
287AE1A je near ptr 000000000287AF10h
287AE20 mov rdi,[rsp+30h]
287AE25 test rdi,rdi
287AE28 je near ptr 000000000287AF9Dh
287AE2E mov rdi,[rdi+28h]
287AE32 test rdi,rdi
287AE35 je near ptr 000000000287AF10h
287AE3B mov rdx,[6F22E80h]
287AE42 mov r8,[rdi]
287AE45 movzx eax,byte ptr [rdx+12Ch]
287AE4C cmp [r8+12Ch],al
287AE53 jb near ptr 000000000287AF10h
287AE59 movzx ecx,al
287AE5C mov rax,[r8+0C8h]
287AE63 cmp [rax+rcx*8-8],rdx
287AE68 jne near ptr 000000000287AF10h
287AE6E mov rax,[rbx+20h]
287AE72 mov [rdi+58h],rax
287AE76 mov rcx,[6F07A48h]
287AE7D cmp [rcx+0E0h],esi
287AE83 jne short 000000000287AE8Ah
287AE85 call 00000000006E3490h
287AE8A xor ecx,ecx
287AE8C call 000000000284D2C0h ; get_world
287AE91 test rax,rax
287AE94 je near ptr 000000000287AF9Dh
287AE9A mov r8,[rdi+50h]
287AE9E lea rcx,[rsp+48h]
287AEA3 xor r9d,r9d
287AEA6 mov rdx,rax
287AEA9 call 0000000002659E90h ; GetCharacterByInstId
287AEAE mov rdx,[6F06768h]
287AEB5 lea rcx,[rsp+38h]
287AEBA movups xmm0,[rax]
287AEBD movups [rsp+38h],xmm0
287AEC2 call 0000000003480820h
287AEC7 mov rdi,rax
287AECA test rax,rax
287AECD je short 000000000287AF10h
287AECF mov rdx,[6E375C0h]
287AED6 mov rcx,rax
287AED9 call 0000000002C7C260h
287AEDE test rax,rax
287AEE1 je short 000000000287AEF2h
287AEE3 xor r8d,r8d
287AEE6 mov rcx,rax
287AEE9 lea edx,[r8+6]
287AEED call 000000000261E8C0h
287AEF2 mov rdx,[6E3C7E0h]
287AEF9 mov rcx,rdi
287AEFC call 0000000002C7C260h
287AF01 test rax,rax
287AF04 je short 000000000287AF10h
287AF06 xor edx,edx
287AF08 mov rcx,rax
287AF0B call 00000000024E3300h
287AF10 mov rcx,[6F07A48h]
287AF17 cmp [rcx+0E0h],esi
287AF1D jne short 000000000287AF24h
287AF1F call 00000000006E3490h
287AF24 xor ecx,ecx
287AF26 call 000000000284CC60h ; get_player
287AF2B test rax,rax
287AF2E je short 000000000287AF9Dh
287AF30 mov rcx,[rax+28h]
287AF34 test rcx,rcx
287AF37 je short 000000000287AF9Dh
287AF39 xor edx,edx
287AF3B call 000000000273FCF0h ; WriteEventLog
287AF40 mov r9,[6EDF8A8h]
287AF47 mov r8,[rbx+20h]
287AF4B mov rdx,[rbx+18h]
287AF4F mov rcx,[6E51448h]
287AF56 call 0000000002CC33A0h
287AF5B mov rbx,[rsp+70h]
287AF60 mov rsi,[rsp+78h]
287AF65 add rsp,60h
287AF69 pop rdi
287AF6A ret
287AF6B xor edx,edx
287AF6D mov ecx,0F61h
287AF72 call 00000000028467E0h
287AF77 test rax,rax
287AF7A je short 000000000287AF9Dh
287AF7C xor r9d,r9d
287AF7F mov r8,rbx
287AF82 mov rdx,rdi
287AF85 mov rcx,rax
287AF88 call 00000000012FB340h
287AF8D mov rbx,[rsp+70h]
287AF92 mov rsi,[rsp+78h]
287AF97 add rsp,60h
287AF9B pop rdi
287AF9C ret
287AF9D call 0000000000763330h
287AFA2 int 3
287AFA3 int 3
287AFA4 int 3
287AFA5 int 3
287AFA6 int 3
287AFA7 int 3
287AFA8 int 3
287AFA9 int 3
287AFAA int 3
287AFAB int 3
287AFAC int 3
287AFAD int 3
287AFAE int 3
287AFAF int 3
287AFB0 mov [rsp+8],rbx
287AFB5 push rdi
287AFB6 sub rsp,40h
287AFBA cmp byte ptr [7250787h],0
287AFC1 mov rbx,rdx
287AFC4 mov rdi,rcx
287AFC7 jne short 000000000287B018h
287AFC9 lea rcx,[6E375C0h]
287AFD0 call 00000000007631B0h
287AFD5 lea rcx,[6EDF8A8h]
287AFDC call 00000000007631B0h
287AFE1 lea rcx,[6F07A48h]
287AFE8 call 00000000007631B0h
287AFED lea rcx,[6F06768h]
287AFF4 call 00000000007631B0h
287AFF9 lea rcx,[6F22E80h]
287B000 call 00000000007631B0h
287B005 lea rcx,[6E66EA8h]
287B00C call 00000000007631B0h
287B011 mov byte ptr [7250787h],1
287B018 xorps xmm0,xmm0
287B01B mov qword ptr [rsp+68h],0
287B024 xor edx,edx
287B026 mov ecx,0F63h
287B02B movups [rsp+20h],xmm0
287B030 call 00000000028468F0h
287B035 test al,al
287B037 jne near ptr 000000000287B1BDh
287B03D mov rcx,[6F07A48h]
287B044 cmp dword ptr [rcx+0E0h],0
287B04B jne short 000000000287B052h
287B04D call 00000000006E3490h
287B052 xor ecx,ecx
287B054 call 000000000284CC60h ; get_player
287B059 test rax,rax
287B05C je near ptr 000000000287B1EAh
287B062 test rbx,rbx
287B065 je near ptr 000000000287B1EAh
287B06B mov rcx,[rax+40h]
287B06F test rcx,rcx
287B072 je near ptr 000000000287B1EAh
287B078 mov rdx,[rbx+18h]
287B07C lea r8,[rsp+68h]
287B081 xor r9d,r9d
287B084 call 00000000022B8580h
287B089 test al,al
287B08B je near ptr 000000000287B1B2h
287B091 mov rdi,[rsp+68h]
287B096 test rdi,rdi
287B099 je near ptr 000000000287B1EAh
287B09F mov rdi,[rdi+28h]
287B0A3 test rdi,rdi
287B0A6 je near ptr 000000000287B166h
287B0AC mov rdx,[6F22E80h]
287B0B3 mov r8,[rdi]
287B0B6 movzx eax,byte ptr [rdx+12Ch]
287B0BD cmp [r8+12Ch],al
287B0C4 jb near ptr 000000000287B166h
287B0CA movzx ecx,al
287B0CD mov rax,[r8+0C8h]
287B0D4 cmp [rax+rcx*8-8],rdx
287B0D9 jne near ptr 000000000287B166h
287B0DF cmp qword ptr [rdi+50h],0
287B0E4 mov eax,[rbx+20h]
287B0E7 mov [rdi+48h],eax
287B0EA jbe short 000000000287B166h
287B0EC mov rcx,[6F07A48h]
287B0F3 cmp dword ptr [rcx+0E0h],0
287B0FA jne short 000000000287B101h
287B0FC call 00000000006E3490h
287B101 xor ecx,ecx
287B103 call 000000000284D2C0h ; get_world
287B108 test rax,rax
287B10B je near ptr 000000000287B1EAh
287B111 mov r8,[rdi+50h]
287B115 lea rcx,[rsp+30h]
287B11A xor r9d,r9d
287B11D mov rdx,rax
287B120 call 0000000002659E90h ; GetCharacterByInstId
287B125 mov rdx,[6F06768h]
287B12C lea rcx,[rsp+20h]
287B131 movups xmm0,[rax]
287B134 movups [rsp+20h],xmm0
287B139 call 0000000003480820h
287B13E test rax,rax
287B141 je short 000000000287B166h
287B143 mov rdx,[6E375C0h]
287B14A mov rcx,rax
287B14D call 0000000002C7C260h
287B152 test rax,rax
287B155 je short 000000000287B166h
287B157 xor r8d,r8d
287B15A mov rcx,rax
287B15D lea edx,[r8+4]
287B161 call 000000000261E8C0h
287B166 mov rcx,[6F07A48h]
287B16D cmp dword ptr [rcx+0E0h],0
287B174 jne short 000000000287B17Bh
287B176 call 00000000006E3490h
287B17B xor ecx,ecx
287B17D call 000000000284CC60h ; get_player
287B182 test rax,rax
287B185 je short 000000000287B1EAh
287B187 mov rcx,[rax+28h]
287B18B test rcx,rcx
287B18E je short 000000000287B1EAh
287B190 xor edx,edx
287B192 call 000000000273FCF0h ; WriteEventLog
287B197 mov r9,[6EDF8A8h]
287B19E mov r8,[rbx+20h]
287B1A2 mov rdx,[rbx+18h]
287B1A6 mov rcx,[6E66EA8h]
287B1AD call 0000000002CC33A0h
287B1B2 mov rbx,[rsp+50h]
287B1B7 add rsp,40h
287B1BB pop rdi
287B1BC ret
287B1BD xor edx,edx
287B1BF mov ecx,0F63h
287B1C4 call 00000000028467E0h
287B1C9 test rax,rax
287B1CC je short 000000000287B1EAh
287B1CE xor r9d,r9d
287B1D1 mov r8,rbx
287B1D4 mov rdx,rdi
287B1D7 mov rcx,rax
287B1DA call 00000000012FB340h
287B1DF mov rbx,[rsp+50h]
287B1E4 add rsp,40h
287B1E8 pop rdi
287B1E9 ret
287B1EA call 0000000000763330h
287B1EF int 3
287B1F0 mov [rsp+10h],rbx
287B1F5 push rdi
287B1F6 sub rsp,20h
287B1FA cmp byte ptr [7250779h],0
287B201 mov rbx,rdx
287B204 mov rdi,rcx
287B207 jne short 000000000287B27Ch
287B209 lea rcx,[6DE6638h]
287B210 call 00000000007631B0h
287B215 lea rcx,[6F59950h]
287B21C call 00000000007631B0h
287B221 lea rcx,[6EB4CF8h]
287B228 call 00000000007631B0h
287B22D lea rcx,[6ED88F8h]
287B234 call 00000000007631B0h
287B239 lea rcx,[6ED9218h]
287B240 call 00000000007631B0h
287B245 lea rcx,[6F07A48h]
287B24C call 00000000007631B0h
287B251 lea rcx,[6EF14A0h]
287B258 call 00000000007631B0h
287B25D lea rcx,[6EA9AC8h]
287B264 call 00000000007631B0h
287B269 lea rcx,[6E48DB0h]
287B270 call 00000000007631B0h
287B275 mov byte ptr [7250779h],1
287B27C xor edx,edx
287B27E mov [rsp+30h],rsi
287B283 mov ecx,0F33h
287B288 call 00000000028468F0h
287B28D test al,al
287B28F jne near ptr 000000000287B391h
287B295 test rbx,rbx
287B298 je near ptr 000000000287B3C2h
287B29E mov rcx,[6DE6638h]
287B2A5 mov rsi,[rbx+18h]
287B2A9 call 00000000006FACF0h
287B2AE mov rbx,rax
287B2B1 test rax,rax
287B2B4 je near ptr 000000000287B3C2h
287B2BA xor r8d,r8d
287B2BD mov rdx,rsi
287B2C0 mov rcx,rax
287B2C3 call 00000000028809F0h
287B2C8 mov rcx,[rdi+20h]
287B2CC test rcx,rcx
287B2CF je near ptr 000000000287B3C2h
287B2D5 mov r8,[6EF14A0h]
287B2DC mov rdx,rbx
287B2DF call 00000000007CC810h
287B2E4 mov rcx,[rdi+30h]
287B2E8 test rcx,rcx
287B2EB je near ptr 000000000287B3C2h
287B2F1 mov r9,[6EB4CF8h]
287B2F8 mov r8,rbx
287B2FB mov rdx,[rbx+38h]
287B2FF call 0000000003AE2790h
287B304 mov rcx,[rdi+18h]
287B308 test rcx,rcx
287B30B je near ptr 000000000287B3C2h
287B311 mov r9,[6F59950h]
287B318 mov r8,rbx
287B31B mov rdx,[rbx+50h]
287B31F call 0000000003AE2790h
287B324 mov rcx,[6F07A48h]
287B32B cmp dword ptr [rcx+0E0h],0
287B332 jne short 000000000287B339h
287B334 call 00000000006E3490h
287B339 xor ecx,ecx
287B33B call 000000000284CC60h ; get_player
287B340 test rax,rax
287B343 je short 000000000287B3C2h
287B345 mov rcx,[rax+28h]
287B349 test rcx,rcx
287B34C je short 000000000287B3C2h
287B34E xor edx,edx
287B350 call 000000000273FCF0h ; WriteEventLog
287B355 mov r8,[6ED9218h]
287B35C mov edx,[rdi+3Ch]
287B35F mov rcx,[6E48DB0h]
287B366 call 0000000002CC2980h
287B36B mov r8,[6ED88F8h]
287B372 mov rdx,[rbx+50h]
287B376 mov rcx,[6EA9AC8h]
287B37D mov rsi,[rsp+30h]
287B382 mov rbx,[rsp+38h]
287B387 add rsp,20h
287B38B pop rdi
287B38C jmp near ptr 0000000002CC2690h
287B391 xor edx,edx
287B393 mov ecx,0F33h
287B398 call 00000000028467E0h
287B39D test rax,rax
287B3A0 je short 000000000287B3C2h
287B3A2 xor r9d,r9d
287B3A5 mov r8,rbx
287B3A8 mov rdx,rdi
287B3AB mov rcx,rax
287B3AE mov rsi,[rsp+30h]
287B3B3 mov rbx,[rsp+38h]
287B3B8 add rsp,20h
287B3BC pop rdi
287B3BD jmp near ptr 00000000012FB340h
287B3C2 call 0000000000763330h
