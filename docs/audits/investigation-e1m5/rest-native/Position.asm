FUNCTION _GetNewMainPos 2741910
2741910 mov [rsp+18h],rbx
2741915 mov [rsp+10h],rdx
274191A mov [rsp+8],rcx
274191F push rsi
2741920 push rdi
2741921 push r14
2741923 sub rsp,50h
2741927 mov rdi,rdx
274192A mov rsi,rcx
274192D cmp byte ptr [724FADEh],0
2741934 jne short 000000000274199Dh
2741936 lea rcx,[6E49708h]
274193D call 00000000007631B0h
2741942 lea rcx,[6DE5028h]
2741949 call 00000000007631B0h
274194E lea rcx,[6F1A788h]
2741955 call 00000000007631B0h
274195A lea rcx,[6DE96D8h]
2741961 call 00000000007631B0h
2741966 lea rcx,[6F0D7A0h]
274196D call 00000000007631B0h
2741972 lea rcx,[6E8CFE8h]
2741979 call 00000000007631B0h
274197E lea rcx,[6E8D478h]
2741985 call 00000000007631B0h
274198A lea rcx,[6DFA458h]
2741991 call 00000000007631B0h
2741996 mov byte ptr [724FADEh],1
274199D xor edx,edx
274199F mov ecx,12A9h
27419A4 call 00000000028468F0h
27419A9 xor edx,edx
27419AB test al,al
27419AD jne near ptr 0000000002741BFAh
27419B3 mov ecx,62Eh
27419B8 call 00000000028468F0h
27419BD test al,al
27419BF jne short 00000000027419DAh
27419C1 mov rax,[rdi+20h]
27419C5 test rax,rax
27419C8 jne short 0000000002741A06h
27419CA xor r8d,r8d
27419CD mov edx,[rdi+50h]
27419D0 mov rcx,rdi
27419D3 call 000000000273C3E0h ; GetSquad
27419D8 jmp short 00000000027419FDh
27419DA xor edx,edx
27419DC mov ecx,62Eh
27419E1 call 00000000028467E0h
27419E6 test rax,rax
27419E9 je near ptr 0000000002741C3Eh
27419EF xor r8d,r8d
27419F2 mov rdx,rdi
27419F5 mov rcx,rax
27419F8 call 000000000281FB00h
27419FD test rax,rax
2741A00 je near ptr 0000000002741C3Eh
2741A06 mov rbx,[rax+20h]
2741A0A xor edx,edx
2741A0C mov rcx,rdi
2741A0F call 00000000027447F0h ; get_leaderIndex
2741A14 test rbx,rbx
2741A17 je near ptr 0000000002741C3Eh
2741A1D mov r8,[6F0D7A0h]
2741A24 mov edx,eax
2741A26 mov rcx,rbx
2741A29 call 000000000325FC50h
2741A2E test rax,rax
2741A31 je near ptr 0000000002741C3Eh
2741A37 mov r14,[rax+18h]
2741A3B mov rax,[rdi+30h]
2741A3F test rax,rax
2741A42 je near ptr 0000000002741C3Eh
2741A48 mov rcx,[rax+28h]
2741A4C test rcx,rcx
2741A4F je near ptr 0000000002741C3Eh
2741A55 mov rcx,[rcx+18h]
2741A59 test rcx,rcx
2741A5C je near ptr 0000000002741C3Eh
2741A62 mov rdx,[6E8CFE8h]
2741A69 call 0000000003639F30h
2741A6E mov [rsp+88h],rax
2741A76 mov qword ptr [rsp+40h],0
2741A7F lea rbx,[rsp+88h]
2741A87 mov [rsp+48h],rbx
2741A8C nop dword ptr [rax]
2741A90 mov r8,[rsp+88h]
2741A98 test r8,r8
2741A9B je near ptr 0000000002741C54h
2741AA1 xor ecx,ecx
2741AA3 mov rdx,[6DE96D8h]
2741AAA call 00000000000049F0h
2741AAF test al,al
2741AB1 je near ptr 0000000002741B39h
2741AB7 mov r8,[rsp+88h]
2741ABF test r8,r8
2741AC2 je near ptr 0000000002741C4Fh
2741AC8 xor ecx,ecx
2741ACA mov rdx,[6F1A788h]
2741AD1 call 00000000000049F0h
2741AD6 test rax,rax
2741AD9 je near ptr 0000000002741C4Ah
2741ADF mov rcx,[rax+18h]
2741AE3 test rcx,rcx
2741AE6 je near ptr 0000000002741C44h
2741AEC cmp [rcx+18h],r14
2741AF0 jne short 0000000002741A90h
2741AF2 xor r8d,r8d
2741AF5 mov rdx,[rcx+30h]
2741AF9 lea rcx,[rsp+30h]
2741AFE call 00000000022AD1C0h
2741B03 movsd xmm0,qword ptr [rax]
2741B07 movsd qword ptr [rsp+20h],xmm0
2741B0D mov edi,[rax+8]
2741B10 cmp qword ptr [rbx],0
2741B14 je short 0000000002741B2Dh
2741B16 xor ecx,ecx
2741B18 mov r8,[rbx]
2741B1B mov rdx,[6DE5028h]
2741B22 call 00000000000032F0h
2741B27 movsd xmm0,qword ptr [rsp+20h]
2741B2D movsd qword ptr [rsi],xmm0
2741B31 mov [rsi+8],edi
2741B34 jmp near ptr 0000000002741C2Ah
2741B39 cmp qword ptr [rbx],0
2741B3D je short 0000000002741B50h
2741B3F xor ecx,ecx
2741B41 mov r8,[rbx]
2741B44 mov rdx,[6DE5028h]
2741B4B call 00000000000032F0h
2741B50 jmp short 0000000002741B86h
2741B52 mov rax,[rsp+48h]
2741B57 cmp qword ptr [rax],0
2741B5B je short 0000000002741B6Eh
2741B5D xor ecx,ecx
2741B5F mov r8,[rax]
2741B62 mov rdx,[6DE5028h]
2741B69 call 00000000000032F0h
2741B6E mov rcx,[rsp+40h]
2741B73 test rcx,rcx
2741B76 jne near ptr 0000000002741C5Ah
2741B7C mov rdi,[rsp+78h]
2741B81 mov rsi,[rsp+70h]
2741B86 mov rcx,[6E49708h]
2741B8D cmp dword ptr [rcx+0E0h],0
2741B94 jne short 0000000002741B9Bh
2741B96 call 00000000006E3490h
2741B9B xor r8d,r8d
2741B9E mov rdx,[6DFA458h]
2741BA5 mov cl,4
2741BA7 call 0000000001DB50D0h
2741BAC mov rax,[rdi+30h]
2741BB0 test rax,rax
2741BB3 je near ptr 0000000002741C3Eh
2741BB9 mov rax,[rax+28h]
2741BBD test rax,rax
2741BC0 je short 0000000002741C3Eh
2741BC2 mov rcx,[rax+18h]
2741BC6 test rcx,rcx
2741BC9 je short 0000000002741C3Eh
2741BCB mov r8,[6E8D478h]
2741BD2 xor edx,edx
2741BD4 call 0000000003640610h
2741BD9 test rax,rax
2741BDC je short 0000000002741C3Eh
2741BDE mov rdx,[rax+18h]
2741BE2 test rdx,rdx
2741BE5 je short 0000000002741C3Eh
2741BE7 xor r8d,r8d
2741BEA mov rdx,[rdx+30h]
2741BEE lea rcx,[rsp+30h]
2741BF3 call 00000000022AD1C0h
2741BF8 jmp short 0000000002741C1Ch
2741BFA mov ecx,12A9h
2741BFF call 00000000028467E0h
2741C04 test rax,rax
2741C07 je short 0000000002741C3Eh
2741C09 xor r9d,r9d
2741C0C mov r8,rdi
2741C0F mov rdx,rax
2741C12 lea rcx,[rsp+30h]
2741C17 call 0000000002827830h
2741C1C movsd xmm0,qword ptr [rax]
2741C20 movsd qword ptr [rsi],xmm0
2741C24 mov eax,[rax+8]
2741C27 mov [rsi+8],eax
2741C2A mov rax,rsi
2741C2D mov rbx,[rsp+80h]
2741C35 add rsp,50h
2741C39 pop r14
2741C3B pop rdi
2741C3C pop rsi
2741C3D ret
2741C3E call 0000000000763330h
2741C43 nop
2741C44 call 0000000000763330h
2741C49 nop
2741C4A call 0000000000763330h
2741C4F call 0000000000763330h
2741C54 call 0000000000763330h
2741C59 nop
2741C5A call 0000000000701080h
2741C5F int 3
2741C60 push rbx
2741C62 sub rsp,40h
2741C66 cmp byte ptr [724FADFh],0
2741C6D mov rbx,rcx
2741C70 jne short 0000000002741C85h
2741C72 lea rcx,[6F07A48h]
2741C79 call 00000000007631B0h
2741C7E mov byte ptr [724FADFh],1
2741C85 xor edx,edx
2741C87 mov [rsp+50h],rdi
2741C8C mov ecx,12A8h
2741C91 call 00000000028468F0h
2741C96 test al,al
2741C98 jne near ptr 0000000002741D2Dh
2741C9E cmp qword ptr [rbx+30h],0
2741CA3 je short 0000000002741D22h
2741CA5 xor r8d,r8d
2741CA8 lea rcx,[rsp+30h]
2741CAD mov rdx,rbx
2741CB0 call 0000000002741910h ; _GetNewMainPos
2741CB5 mov rcx,[6F07A48h]
2741CBC movsd xmm0,qword ptr [rax]
2741CC0 cmp dword ptr [rcx+0E0h],0
2741CC7 mov edi,[rax+8]
2741CCA movsd qword ptr [rsp+60h],xmm0
2741CD0 jne short 0000000002741CD7h
2741CD2 call 00000000006E3490h
2741CD7 xor ecx,ecx
2741CD9 call 000000000284D2C0h ; get_world
2741CDE test rax,rax
2741CE1 je short 0000000002741D56h
2741CE3 mov rcx,[rax+140h]
2741CEA test rcx,rcx
2741CED je short 0000000002741D56h
2741CEF movsd xmm0,qword ptr [rsp+60h]
2741CF5 lea rdx,[rsp+30h]
2741CFA xor r9d,r9d
2741CFD movsd qword ptr [rsp+30h],xmm0
2741D03 xor r8d,r8d
2741D06 mov [rsp+38h],edi
2741D0A mov qword ptr [rsp+20h],0
2741D13 call 0000000002688B90h
2741D18 xor edx,edx
2741D1A mov rcx,rbx
2741D1D call 00000000027441E0h ; _SpawnNewCharacters
2741D22 mov rdi,[rsp+50h]
2741D27 add rsp,40h
2741D2B pop rbx
2741D2C ret
2741D2D xor edx,edx
2741D2F mov ecx,12A8h
2741D34 call 00000000028467E0h
2741D39 test rax,rax
2741D3C je short 0000000002741D56h
2741D3E xor r8d,r8d
2741D41 mov rdx,rbx
2741D44 mov rcx,rax
2741D47 mov rdi,[rsp+50h]
2741D4C add rsp,40h
2741D50 pop rbx
2741D51 jmp near ptr 00000000012EFA00h
2741D56 call 0000000000763330h
2741D5B int 3
2741D5C int 3
2741D5D int 3
2741D5E int 3
2741D5F int 3
2741D60 mov [rsp+8],rbx
2741D65 push rdi
2741D66 sub rsp,20h
2741D6A cmp byte ptr [724FAF1h],0
2741D71 mov rbx,rdx
2741D74 mov rdi,rcx
2741D77 jne short 0000000002741D98h
2741D79 lea rcx,[6F07A48h]
2741D80 call 00000000007631B0h
2741D85 lea rcx,[6F47C20h]
2741D8C call 00000000007631B0h
2741D91 mov byte ptr [724FAF1h],1
2741D98 xor edx,edx
2741D9A mov ecx,3BD9h
2741D9F call 00000000028468F0h
2741DA4 test al,al
2741DA6 jne short 0000000002741DF9h
2741DA8 test rbx,rbx
2741DAB je short 0000000002741E25h
2741DAD mov eax,[rbx+18h]
2741DB0 mov [rdi+50h],eax
2741DB3 mov rcx,[6F07A48h]
2741DBA cmp dword ptr [rcx+0E0h],0
2741DC1 jne short 0000000002741DC8h
2741DC3 call 00000000006E3490h
2741DC8 xor ecx,ecx
2741DCA call 000000000284D2C0h ; get_world
2741DCF test rax,rax
2741DD2 je short 0000000002741E25h
2741DD4 xor r8d,r8d
2741DD7 xor edx,edx
2741DD9 mov rcx,rax
2741DDC call 000000000265D110h ; OnSetSquad
2741DE1 mov rcx,[6F47C20h]
2741DE8 xor edx,edx
2741DEA mov rbx,[rsp+30h]
2741DEF add rsp,20h
2741DF3 pop rdi
2741DF4 jmp near ptr 000000000205B010h
2741DF9 xor edx,edx
2741DFB mov ecx,3BD9h
2741E00 call 00000000028467E0h
2741E05 test rax,rax
2741E08 je short 0000000002741E25h
2741E0A xor r9d,r9d
2741E0D mov r8,rbx
2741E10 mov rdx,rdi
2741E13 mov rcx,rax
2741E16 mov rbx,[rsp+30h]
2741E1B add rsp,20h
2741E1F pop rdi
2741E20 jmp near ptr 00000000012FB340h
2741E25 call 0000000000763330h
2741E2A int 3
2741E2B int 3
2741E2C int 3
2741E2D int 3
2741E2E int 3
2741E2F int 3
2741E30 mov rax,rsp
2741E33 mov [rax+20h],r9
2741E37 mov [rax+18h],r8
2741E3B mov [rax+8],rcx
2741E3F push rbx
2741E40 push rdi
2741E41 push r14
2741E43 sub rsp,0E0h
2741E4A movaps [rax-28h],xmm6
2741E4E movaps [rax-38h],xmm7
2741E52 mov rbx,r9
2741E55 mov edi,edx
2741E57 mov r14,rcx
2741E5A cmp byte ptr [724FAD5h],0
2741E61 jne near ptr 0000000002741F52h
2741E67 lea rcx,[6E37378h]
2741E6E call 00000000007631B0h
2741E73 lea rcx,[6E63338h]
2741E7A call 00000000007631B0h
2741E7F lea rcx,[6E63580h]
2741E86 call 00000000007631B0h
2741E8B lea rcx,[6E637C8h]
2741E92 call 00000000007631B0h
2741E97 lea rcx,[6ED7478h]
2741E9E call 00000000007631B0h
2741EA3 lea rcx,[6F05EE8h]
2741EAA call 00000000007631B0h
2741EAF lea rcx,[6F07A48h]
2741EB6 call 00000000007631B0h
2741EBB lea rcx,[6E95120h]
2741EC2 call 00000000007631B0h
2741EC7 lea rcx,[6EB2B98h]
2741ECE call 00000000007631B0h
2741ED3 lea rcx,[6EB2DE0h]
2741EDA call 00000000007631B0h
2741EDF lea rcx,[6ECDAB8h]
2741EE6 call 00000000007631B0h
2741EEB lea rcx,[6ECDD00h]
2741EF2 call 00000000007631B0h
2741EF7 lea rcx,[6F06768h]
2741EFE call 00000000007631B0h
2741F03 lea rcx,[6F06E40h]
2741F0A call 00000000007631B0h
2741F0F lea rcx,[6F07088h]
2741F16 call 00000000007631B0h
2741F1B lea rcx,[6F07518h]
2741F22 call 00000000007631B0h
2741F27 lea rcx,[6EDAE90h]
2741F2E call 00000000007631B0h
2741F33 lea rcx,[6EB5148h]
2741F3A call 00000000007631B0h
2741F3F lea rcx,[6EE37F0h]
2741F46 call 00000000007631B0h
2741F4B mov byte ptr [724FAD5h],1
2741F52 xorps xmm0,xmm0
2741F55 movups [rsp+60h],xmm0
2741F5A xorps xmm1,xmm1
2741F5D movups [rsp+80h],xmm1
2741F65 movups [rsp+70h],xmm0
2741F6A xor edx,edx
2741F6C mov ecx,86Bh
2741F71 call 00000000028468F0h
2741F76 xor edx,edx
2741F78 test al,al
2741F7A jne near ptr 0000000002742435h
2741F80 mov rcx,r14
2741F83 call 00000000027447F0h ; get_leaderIndex
2741F88 xor r9d,r9d
2741F8B mov r8d,eax
2741F8E mov rdx,r14
2741F91 lea rcx,[rsp+40h]
2741F96 call 000000000273C090h ; GetMemberBySlot
2741F9B movups xmm0,[rax]
2741F9E movaps [rsp+60h],xmm0
2741FA3 movups xmm6,[rax]
2741FA6 mov r8,[6F07518h]
2741FAD xor edx,edx
2741FAF lea rcx,[rsp+30h]
2741FB4 call 0000000003480C30h
2741FB9 movaps xmm0,[rsp+30h]
2741FBE movdqa [rsp+30h],xmm0
2741FC4 movdqa [rsp+40h],xmm6
2741FCA mov r8,[6F07088h]
2741FD1 lea rdx,[rsp+30h]
2741FD6 lea rcx,[rsp+40h]
2741FDB call 0000000003480AD0h
2741FE0 test al,al
2741FE2 jne near ptr 0000000002742419h
2741FE8 mov rcx,[6F07A48h]
2741FEF cmp dword ptr [rcx+0E0h],0
2741FF6 jne short 0000000002741FFDh
2741FF8 call 00000000006E3490h
2741FFD xor ecx,ecx
2741FFF call 000000000284CBB0h ; get_playerController
2742004 test rax,rax
2742007 je near ptr 000000000274246Ah
274200D movaps xmm0,[rsp+60h]
2742012 movdqa [rsp+40h],xmm0
2742018 xor r9d,r9d
274201B mov r8d,edi
274201E lea rdx,[rsp+40h]
2742023 mov rcx,rax
2742026 call 0000000002713560h
274202B xor ecx,ecx
274202D call 000000000284D2C0h ; get_world
2742032 test rax,rax
2742035 je near ptr 000000000274246Ah
274203B mov rcx,[rax+48h]
274203F test rcx,rcx
2742042 je near ptr 000000000274246Ah
2742048 xor edx,edx
274204A call 0000000002655220h ; OnCenterCharChange
274204F mov r8,[6ED7478h]
2742056 mov edx,[r14+50h]
274205A mov rcx,[6EB5148h]
2742061 call 0000000002CBFDB0h
2742066 cmp edi,3
2742069 je short 0000000002742077h
274206B mov qword ptr [rsp+110h],0
2742077 mov rdx,[r14+28h]
274207B test rdx,rdx
274207E je near ptr 000000000274246Ah
2742084 mov r8,[6E95120h]
274208B lea rcx,[rsp+40h]
2742090 call 0000000003263320h
2742095 movups xmm0,[rsp+40h]
274209A movups [rsp+90h],xmm0
27420A2 movups xmm1,[rsp+50h]
27420A7 movups [rsp+0A0h],xmm1
27420AF mov qword ptr [rsp+30h],0
27420B8 lea rdi,[rsp+90h]
27420C0 mov [rsp+38h],rdi
27420C5 nop word ptr [rax+rax]
27420D0 mov rdx,[6E63580h]
27420D7 lea rcx,[rsp+90h]
27420DF call 0000000003D17DA0h
27420E4 test al,al
27420E6 je short 000000000274213Ah
27420E8 movups xmm0,[rsp+0A0h]
27420F0 movups [rsp+80h],xmm0
27420F8 mov rdx,[6F06768h]
27420FF lea rcx,[rsp+80h]
2742107 call 0000000003480820h
274210C test rax,rax
274210F je short 00000000027420D0h
2742111 mov rdx,[6E37378h]
2742118 mov rcx,rax
274211B call 0000000002C7C260h
2742120 test rax,rax
2742123 je short 00000000027420D0h
2742125 xor r8d,r8d
2742128 mov rdx,[rsp+110h]
2742130 mov rcx,rax
2742133 call 0000000002608770h
2742138 jmp short 00000000027420D0h
274213A mov rdx,[6E63338h]
2742141 mov rcx,rdi
2742144 call 00000000007FE7D0h
2742149 jmp short 000000000274217Ah
274214B mov rdx,[6E63338h]
2742152 mov rcx,[rsp+38h]
2742157 call 00000000007FE7D0h
274215C mov rcx,[rsp+30h]
2742161 test rcx,rcx
2742164 jne near ptr 0000000002742470h
274216A mov rbx,[rsp+118h]
2742172 mov r14,[rsp+100h]
274217A mov rax,rbx
274217D shr rax,20h
2742181 cmp eax,1
2742184 sete cl
2742187 test bl,cl
2742189 jne near ptr 0000000002742345h
274218F cmp byte ptr [rsp+110h],0
2742197 je near ptr 00000000027423DFh
274219D mov rcx,[6F07A48h]
27421A4 cmp dword ptr [rcx+0E0h],0
27421AB jne short 00000000027421B2h
27421AD call 00000000006E3490h
27421B2 xor ecx,ecx
27421B4 call 000000000284CC60h ; get_player
27421B9 test rax,rax
27421BC je near ptr 000000000274246Ah
27421C2 mov rbx,[rax+28h]
27421C6 mov rdx,[6ECDD00h]
27421CD lea rcx,[rsp+110h]
27421D5 call 000000000343B360h
27421DA test rbx,rbx
27421DD je near ptr 000000000274246Ah
27421E3 xor r9d,r9d
27421E6 mov r8d,eax
27421E9 mov rdx,rbx
27421EC lea rcx,[rsp+40h]
27421F1 call 000000000273C090h ; GetMemberBySlot
27421F6 movups xmm0,[rax]
27421F9 movups [rsp+70h],xmm0
27421FE mov rdx,[6F06E40h]
2742205 lea rcx,[rsp+70h]
274220A call 0000000003480A80h
274220F test al,al
2742211 je near ptr 00000000027423DFh
2742217 mov rdx,[6F06768h]
274221E lea rcx,[rsp+70h]
2742223 call 0000000003480820h
2742228 mov rbx,rax
274222B test rax,rax
274222E je near ptr 000000000274246Ah
2742234 xor r8d,r8d
2742237 mov rdx,rax
274223A lea rcx,[rsp+30h]
274223F call 000000000270F320h
2742244 movsd xmm7,qword ptr [rax]
2742248 mov edi,[rax+8]
274224B xor r8d,r8d
274224E mov rdx,rbx
2742251 lea rcx,[rsp+40h]
2742256 call 000000000270F520h
274225B movups xmm6,[rax]
274225E mov rdx,[6F06768h]
2742265 lea rcx,[rsp+60h]
274226A call 0000000003480820h
274226F test rax,rax
2742272 je near ptr 000000000274246Ah
2742278 xor edx,edx
274227A mov rcx,rax
274227D call 000000000270E300h
2742282 test rax,rax
2742285 je short 00000000027422AAh
2742287 mov r9,[rax]
274228A movsd qword ptr [rsp+30h],xmm7
2742290 mov [rsp+38h],edi
2742294 mov r8,[r9+420h]
274229B lea rdx,[rsp+30h]
27422A0 mov rcx,rax
27422A3 call qword ptr [r9+418h]
27422AA mov rdx,[6F06768h]
27422B1 lea rcx,[rsp+60h]
27422B6 call 0000000003480820h
27422BB test rax,rax
27422BE je near ptr 000000000274246Ah
27422C4 xor edx,edx
27422C6 mov rcx,rax
27422C9 call 000000000270E300h
27422CE test rax,rax
27422D1 je short 00000000027422E9h
27422D3 movdqa [rsp+40h],xmm6
27422D9 xor r8d,r8d
27422DC lea rdx,[rsp+40h]
27422E1 mov rcx,rax
27422E4 call 00000000026E9BF0h
27422E9 mov rcx,[6F07A48h]
27422F0 cmp dword ptr [rcx+0E0h],0
27422F7 jne short 00000000027422FEh
27422F9 call 00000000006E3490h
27422FE xor ecx,ecx
2742300 call 000000000284C320h ; get_effectManager
2742305 test rax,rax
2742308 je near ptr 000000000274246Ah
274230E movdqa [rsp+40h],xmm6
2742314 movsd qword ptr [rsp+30h],xmm7
274231A mov [rsp+38h],edi
274231E mov qword ptr [rsp+20h],0
2742327 lea r9,[rsp+40h]
274232C lea r8,[rsp+30h]
2742331 mov rdx,[6EE37F0h]
2742338 mov rcx,rax
274233B call 00000000022DC830h
2742340 jmp near ptr 00000000027423DFh
2742345 xor edx,edx
2742347 mov rcx,r14
274234A call 000000000273C4A0h ; IsCurSquadAllDead
274234F test al,al
2742351 jne near ptr 00000000027423DFh
2742357 mov rcx,[6EDAE90h]
274235E call 00000000006FACF0h
2742363 mov rbx,rax
2742366 test rax,rax
2742369 je near ptr 000000000274246Ah
274236F xor edx,edx
2742371 mov rcx,rax
2742374 call 00000000025A46A0h
2742379 mov dword ptr [rbx+38h],0
2742380 mov dword ptr [rbx+3Ch],3F000000h
2742387 mov dword ptr [rbx+44h],3F000000h
274238E mov rcx,[6F05EE8h]
2742395 cmp dword ptr [rcx+0E0h],0
274239C jne short 00000000027423A3h
274239E call 00000000006E3490h
27423A3 xor edx,edx
27423A5 mov rcx,rbx
27423A8 call 00000000023E7B00h ; ShowBlackScreen
27423AD mov rcx,[6F07A48h]
27423B4 cmp dword ptr [rcx+0E0h],0
27423BB jne short 00000000027423C2h
27423BD call 00000000006E3490h
27423C2 xor ecx,ecx
27423C4 call 000000000284C530h ; get_gameplayNetwork
27423C9 test rax,rax
27423CC je near ptr 000000000274246Ah
27423D2 xor r8d,r8d
27423D5 xor edx,edx
27423D7 mov rcx,rax
27423DA call 00000000022A14D0h ; SendRepatriate
27423DF mov rcx,[6F07A48h]
27423E6 cmp dword ptr [rcx+0E0h],0
27423ED jne short 00000000027423F4h
27423EF call 00000000006E3490h
27423F4 xor ecx,ecx
27423F6 call 000000000284CDC0h ; get_remoteFactoryManager
27423FB test rax,rax
27423FE je short 0000000002742419h
2742400 xor edx,edx
2742402 mov rcx,rax
2742405 call 000000000237BEA0h ; get_medicalTowerManager
274240A test rax,rax
274240D je short 0000000002742419h
274240F xor edx,edx
2742411 mov rcx,rax
2742414 call 0000000002383050h
2742419 movaps xmm6,[rsp+0D0h]
2742421 movaps xmm7,[rsp+0C0h]
2742429 add rsp,0E0h
2742430 pop r14
2742432 pop rdi
2742433 pop rbx
2742434 ret
2742435 mov ecx,86Bh
274243A call 00000000028467E0h
274243F test rax,rax
2742442 je short 000000000274246Ah
2742444 mov qword ptr [rsp+28h],0
274244D mov [rsp+20h],rbx
2742452 mov r9,[rsp+110h]
274245A mov r8d,edi
274245D mov rdx,r14
2742460 mov rcx,rax
2742463 call 000000000282AF20h
2742468 jmp short 0000000002742419h
274246A call 0000000000763330h
274246F int 3
2742470 call 0000000000701080h
2742475 int 3
2742476 int 3
2742477 int 3
2742478 int 3
2742479 int 3
274247A int 3
274247B int 3
274247C int 3
274247D int 3
274247E int 3
274247F int 3
2742480 mov [rsp+8],rbx
2742485 mov [rsp+10h],rsi
274248A push rdi
274248B push r14
274248D push r15
274248F sub rsp,0D0h
2742496 mov rbx,rcx
2742499 cmp byte ptr [724FACAh],0
27424A0 jne short 00000000027424FDh
27424A2 lea rcx,[6E63338h]
27424A9 call 00000000007631B0h
27424AE lea rcx,[6E63580h]
27424B5 call 00000000007631B0h
27424BA lea rcx,[6E637C8h]
27424C1 call 00000000007631B0h
27424C6 lea rcx,[6F07A48h]
27424CD call 00000000007631B0h
27424D2 lea rcx,[6E95120h]
27424D9 call 00000000007631B0h
27424DE lea rcx,[6F06768h]
27424E5 call 00000000007631B0h
27424EA lea rcx,[6EE37F0h]
27424F1 call 00000000007631B0h
27424F6 mov byte ptr [724FACAh],1
27424FD xorps xmm0,xmm0
2742500 movups [rsp+50h],xmm0
2742505 xor edx,edx
2742507 mov ecx,1F93h
274250C call 00000000028468F0h
2742511 test al,al
2742513 jne near ptr 000000000274267Eh
2742519 mov rdx,[rbx+28h]
274251D test rdx,rdx
2742520 je near ptr 00000000027426B6h
2742526 mov r8,[6E95120h]
274252D lea rcx,[rsp+0A0h]
2742535 call 0000000003263320h
274253A movups xmm0,[rsp+0A0h]
2742542 movups [rsp+60h],xmm0
2742547 movups xmm1,[rsp+0B0h]
274254F movups [rsp+70h],xmm1
2742554 xor r15d,r15d
2742557 mov [rsp+30h],r15
274255C lea rbx,[rsp+60h]
2742561 mov [rsp+38h],rbx
2742566 nop word ptr [rax+rax]
2742570 mov rdx,[6E63580h]
2742577 lea rcx,[rsp+60h]
274257C call 0000000003D17DA0h
2742581 test al,al
2742583 je near ptr 0000000002742650h
2742589 movups xmm0,[rsp+70h]
274258E movups [rsp+50h],xmm0
2742593 mov rdx,[6F06768h]
274259A lea rcx,[rsp+50h]
274259F call 0000000003480820h
27425A4 mov rdi,rax
27425A7 test rax,rax
27425AA je short 0000000002742570h
27425AC mov rcx,[6F07A48h]
27425B3 cmp dword ptr [rcx+0E0h],0
27425BA jne short 00000000027425C1h
27425BC call 00000000006E3490h
27425C1 xor ecx,ecx
27425C3 call 000000000284C320h ; get_effectManager
27425C8 mov rsi,rax
27425CB xor r8d,r8d
27425CE mov rdx,rdi
27425D1 lea rcx,[rsp+0C0h]
27425D9 call 000000000270F320h
27425DE movsd xmm0,qword ptr [rax]
27425E2 movsd qword ptr [rsp+100h],xmm0
27425EB mov r14d,[rax+8]
27425EF xor r8d,r8d
27425F2 mov rdx,rdi
27425F5 lea rcx,[rsp+0A0h]
27425FD call 000000000270F520h
2742602 test rsi,rsi
2742605 je near ptr 00000000027426BCh
274260B movups xmm0,[rax]
274260E movaps [rsp+90h],xmm0
2742616 movsd xmm1,qword ptr [rsp+100h]
274261F movsd qword ptr [rsp+40h],xmm1
2742625 mov [rsp+48h],r14d
274262A mov [rsp+20h],r15
274262F lea r9,[rsp+90h]
2742637 lea r8,[rsp+40h]
274263C mov rdx,[6EE37F0h]
2742643 mov rcx,rsi
2742646 call 00000000022DC830h
274264B jmp near ptr 0000000002742570h
2742650 mov rdx,[6E63338h]
2742657 mov rcx,rbx
274265A call 00000000007FE7D0h
274265F jmp short 000000000274269Dh
2742661 mov rdx,[6E63338h]
2742668 mov rcx,[rsp+38h]
274266D call 00000000007FE7D0h
2742672 mov rcx,[rsp+30h]
2742677 test rcx,rcx
274267A jne short 00000000027426C2h
274267C jmp short 000000000274269Dh
274267E xor edx,edx
2742680 mov ecx,1F93h
2742685 call 00000000028467E0h
274268A test rax,rax
274268D je short 00000000027426B6h
274268F xor r8d,r8d
2742692 mov rdx,rbx
2742695 mov rcx,rax
2742698 call 00000000012EFA00h
274269D lea r11,[rsp+0D0h]
27426A5 mov rbx,[r11+20h]
27426A9 mov rsi,[r11+28h]
27426AD mov rsp,r11
27426B0 pop r15
27426B2 pop r14
27426B4 pop rdi
27426B5 ret
27426B6 call 0000000000763330h
27426BB nop
27426BC call 0000000000763330h
27426C1 nop
27426C2 call 0000000000701080h
27426C7 int 3
27426C8 int 3
27426C9 int 3
27426CA int 3
27426CB int 3
27426CC int 3
27426CD int 3
27426CE int 3
27426CF int 3
27426D0 mov [rsp+8],rcx
27426D5 push rbx
27426D6 push rsi
27426D7 push rdi
27426D8 push r12
27426DA push r13
27426DC push r14
27426DE push r15
27426E0 sub rsp,80h
27426E7 mov r14,rcx
27426EA cmp byte ptr [724FADAh],0
27426F1 jne near ptr 000000000274278Eh
27426F7 lea rcx,[6F049B0h]
27426FE call 00000000007631B0h
2742703 lea rcx,[6F04BF8h]
274270A call 00000000007631B0h
274270F lea rcx,[6F04E40h]
2742716 call 00000000007631B0h
274271B lea rcx,[6DE5028h]
2742722 call 00000000007631B0h
2742727 lea rcx,[6F1A788h]
274272E call 00000000007631B0h
2742733 lea rcx,[6DE96D8h]
274273A call 00000000007631B0h
274273F lea rcx,[6EFD400h]
2742746 call 00000000007631B0h
274274B lea rcx,[6EFD648h]
2742752 call 00000000007631B0h
2742757 lea rcx,[6EFD1C0h]
274275E call 00000000007631B0h
2742763 lea rcx,[6F0D7A0h]
274276A call 00000000007631B0h
274276F lea rcx,[6E2BB18h]
2742776 call 00000000007631B0h
274277B lea rcx,[6E8CFE8h]
2742782 call 00000000007631B0h
2742787 mov byte ptr [724FADAh],1
274278E xorps xmm0,xmm0
2742791 xor eax,eax
2742793 movups [rsp+60h],xmm0
2742798 mov [rsp+70h],rax
274279D movups [rsp+50h],xmm0
27427A2 xor edx,edx
27427A4 mov ecx,12ACh
27427A9 call 00000000028468F0h
27427AE xor edx,edx
27427B0 test al,al
27427B2 jne near ptr 0000000002742AE2h
27427B8 mov ecx,62Eh
27427BD call 00000000028468F0h
27427C2 test al,al
27427C4 jne short 00000000027427E0h
27427C6 mov rax,[r14+20h]
27427CA test rax,rax
27427CD jne short 000000000274280Ch
27427CF xor r8d,r8d
27427D2 mov edx,[r14+50h]
27427D6 mov rcx,r14
27427D9 call 000000000273C3E0h ; GetSquad
27427DE jmp short 0000000002742803h
27427E0 xor edx,edx
27427E2 mov ecx,62Eh
27427E7 call 00000000028467E0h
27427EC test rax,rax
27427EF je near ptr 0000000002742B01h
27427F5 xor r8d,r8d
27427F8 mov rdx,r14
27427FB mov rcx,rax
27427FE call 000000000281FB00h
2742803 test rax,rax
2742806 je near ptr 0000000002742B01h
274280C mov rbx,[rax+20h]
2742810 xor edx,edx
2742812 mov rcx,r14
2742815 call 00000000027447F0h ; get_leaderIndex
274281A test rbx,rbx
274281D je near ptr 0000000002742B01h
2742823 mov r8,[6F0D7A0h]
274282A mov edx,eax
274282C mov rcx,rbx
274282F call 000000000325FC50h
2742834 test rax,rax
2742837 je near ptr 0000000002742B01h
274283D mov r13,[rax+18h]
2742841 mov rcx,[6E2BB18h]
2742848 call 00000000006FACF0h
274284D mov r15,rax
2742850 test rax,rax
2742853 je near ptr 0000000002742B01h
2742859 mov rdx,[6EFD1C0h]
2742860 mov rcx,rax
2742863 call 000000000325F990h
2742868 mov [rsp+20h],r15
274286D xor dil,dil
2742870 mov [rsp+0D0h],dil
2742878 mov rax,[r14+30h]
274287C test rax,rax
274287F je near ptr 0000000002742B01h
2742885 mov rax,[rax+28h]
2742889 test rax,rax
274288C je near ptr 0000000002742B01h
2742892 mov rcx,[rax+18h]
2742896 test rcx,rcx
2742899 je near ptr 0000000002742B01h
274289F mov rdx,[6E8CFE8h]
27428A6 call 0000000003639F30h
27428AB mov [rsp+0D8h],rax
27428B3 xor r12d,r12d
27428B6 mov [rsp+38h],r12
27428BB lea rbx,[rsp+0D8h]
27428C3 mov [rsp+40h],rbx
27428C8 nop dword ptr [rax+rax]
27428D0 mov r8,[rsp+0D8h]
27428D8 test r8,r8
27428DB je near ptr 0000000002742B17h
27428E1 xor ecx,ecx
27428E3 mov rdx,[6DE96D8h]
27428EA call 00000000000049F0h
27428EF test al,al
27428F1 je near ptr 00000000027429C9h
27428F7 mov rsi,[rsp+0D8h]
27428FF test rsi,rsi
2742902 je near ptr 0000000002742B12h
2742908 mov r9,[6F1A788h]
274290F mov r10,[rsi]
2742912 movzx ecx,r12w
2742916 movzx edx,word ptr [r10+12Ah]
274291E cmp r12w,dx
2742922 jae short 0000000002742944h
2742924 mov r8,[r10+0B0h]
274292B nop dword ptr [rax+rax]
2742930 movzx eax,cx
2742933 add rax,rax
2742936 cmp [r8+rax*8],r9
274293A je short 0000000002742994h
274293C inc cx
274293F cmp cx,dx
2742942 jb short 0000000002742930h
2742944 xor r8d,r8d
2742947 mov rdx,r9
274294A mov rcx,rsi
274294D call 00000000006E6C50h
2742952 mov rdx,rax
2742955 mov rax,[rdx]
2742958 mov rdx,[rdx+8]
274295C mov rcx,rsi
274295F call rax
2742961 test rax,rax
2742964 je near ptr 0000000002742B0Dh
274296A mov rcx,[rax+18h]
274296E test rcx,rcx
2742971 je near ptr 0000000002742B07h
2742977 mov rdx,rax
274297A cmp [rcx+18h],r13
274297E je short 00000000027429AFh
2742980 mov r8,[6EFD400h]
2742987 mov rcx,r15
274298A call 00000000007CC810h
274298F jmp near ptr 00000000027428D0h
2742994 movzx ecx,cx
2742997 add rcx,rcx
274299A movsxd rdx,dword ptr [r8+rcx*8+8]
274299F shl rdx,4
27429A3 add rdx,138h
27429AA add rdx,r10
27429AD jmp short 0000000002742955h
27429AF xor r8d,r8d
27429B2 mov rcx,r14
27429B5 call 0000000002742B30h ; _RefreshMainCharacter
27429BA movzx edi,al
27429BD mov [rsp+0D0h],al
27429C4 jmp near ptr 00000000027428D0h
27429C9 cmp qword ptr [rbx],0
27429CD je short 00000000027429E0h
27429CF xor ecx,ecx
27429D1 mov r8,[rbx]
27429D4 mov rdx,[6DE5028h]
27429DB call 00000000000032F0h
27429E0 jmp short 0000000002742A24h
27429E2 mov rax,[rsp+40h]
27429E7 cmp qword ptr [rax],0
27429EB je short 00000000027429FEh
27429ED xor ecx,ecx
27429EF mov r8,[rax]
27429F2 mov rdx,[6DE5028h]
27429F9 call 00000000000032F0h
27429FE mov rcx,[rsp+38h]
2742A03 test rcx,rcx
2742A06 jne near ptr 0000000002742B1Dh
2742A0C xor r12d,r12d
2742A0F mov r14,[rsp+0C0h]
2742A17 mov r15,[rsp+20h]
2742A1C movzx edi,byte ptr [rsp+0D0h]
2742A24 mov r8,[6EFD648h]
2742A2B mov rdx,r15
2742A2E lea rcx,[rsp+38h]
2742A33 call 000000000325C410h
2742A38 movups xmm0,[rsp+38h]
2742A3D movups [rsp+60h],xmm0
2742A42 movsd xmm1,qword ptr [rsp+48h]
2742A48 movsd qword ptr [rsp+70h],xmm1
2742A4E mov [rsp+38h],r12
2742A53 lea rbx,[rsp+60h]
2742A58 mov [rsp+40h],rbx
2742A5D nop dword ptr [rax]
2742A60 mov rdx,[6F04BF8h]
2742A67 lea rcx,[rsp+60h]
2742A6C call 0000000003D2B190h
2742A71 test al,al
2742A73 je short 0000000002742A97h
2742A75 xor r9d,r9d
2742A78 lea r8,[rsp+50h]
2742A7D mov rdx,[rsp+70h]
2742A82 mov rcx,r14
2742A85 call 0000000002742C30h ; _RefreshOneCharacter
2742A8A or dil,al
2742A8D mov [rsp+0D0h],dil
2742A95 jmp short 0000000002742A60h
2742A97 mov rdx,[6F049B0h]
2742A9E mov rcx,rbx
2742AA1 call 00000000007FE7D0h
2742AA6 jmp short 0000000002742ACBh
2742AA8 mov rdx,[6F049B0h]
2742AAF mov rcx,[rsp+40h]
2742AB4 call 00000000007FE7D0h
2742AB9 mov rcx,[rsp+38h]
2742ABE test rcx,rcx
2742AC1 jne short 0000000002742B23h
2742AC3 movzx edi,byte ptr [rsp+0D0h]
2742ACB movzx eax,dil
2742ACF add rsp,80h
2742AD6 pop r15
2742AD8 pop r14
2742ADA pop r13
2742ADC pop r12
2742ADE pop rdi
2742ADF pop rsi
2742AE0 pop rbx
2742AE1 ret
2742AE2 mov ecx,12ACh
2742AE7 call 00000000028467E0h
2742AEC test rax,rax
2742AEF je short 0000000002742B01h
2742AF1 xor r8d,r8d
2742AF4 mov rdx,r14
2742AF7 mov rcx,rax
2742AFA call 00000000012F0820h
2742AFF jmp short 0000000002742ACFh
2742B01 call 0000000000763330h
2742B06 nop
2742B07 call 0000000000763330h
2742B0C nop
2742B0D call 0000000000763330h
2742B12 call 0000000000763330h
2742B17 call 0000000000763330h
2742B1C nop
2742B1D call 0000000000701080h
2742B22 int 3
2742B23 call 0000000000701080h
2742B28 int 3
2742B29 int 3
2742B2A int 3
2742B2B int 3
2742B2C int 3
2742B2D int 3
2742B2E int 3
2742B2F int 3
2742B30 mov [rsp+8],rbx
2742B35 push rdi
2742B36 sub rsp,40h
2742B3A cmp byte ptr [724FADBh],0
2742B41 mov rbx,rdx
2742B44 mov rdi,rcx
2742B47 jne short 0000000002742B5Ch
2742B49 lea rcx,[6F07A48h]
2742B50 call 00000000007631B0h
2742B55 mov byte ptr [724FADBh],1
2742B5C xorps xmm0,xmm0
2742B5F xor edx,edx
2742B61 mov ecx,12ADh
2742B66 movups [rsp+20h],xmm0
2742B6B call 00000000028468F0h
2742B70 test al,al
2742B72 jne near ptr 0000000002742BF8h
2742B78 xor r9d,r9d
2742B7B lea r8,[rsp+20h]
2742B80 mov rdx,rbx
2742B83 mov rcx,rdi
2742B86 call 0000000002742C30h ; _RefreshOneCharacter
2742B8B mov rcx,[6F07A48h]
2742B92 movzx ebx,al
2742B95 cmp dword ptr [rcx+0E0h],0
2742B9C jne short 0000000002742BA3h
2742B9E call 00000000006E3490h
2742BA3 xor ecx,ecx
2742BA5 call 000000000284CBB0h ; get_playerController
2742BAA test rax,rax
2742BAD je short 0000000002742C25h
2742BAF movaps xmm0,[rsp+20h]
2742BB4 lea rdx,[rsp+30h]
2742BB9 xor r9d,r9d
2742BBC movdqa [rsp+30h],xmm0
2742BC2 mov rcx,rax
2742BC5 lea r8d,[r9+1]
2742BC9 call 0000000002713560h
2742BCE xor ecx,ecx
2742BD0 call 000000000284D2C0h ; get_world
2742BD5 test rax,rax
2742BD8 je short 0000000002742C25h
2742BDA mov rcx,[rax+48h]
2742BDE test rcx,rcx
2742BE1 je short 0000000002742C25h
2742BE3 xor edx,edx
2742BE5 call 0000000002655220h ; OnCenterCharChange
2742BEA movzx eax,bl
2742BED mov rbx,[rsp+50h]
2742BF2 add rsp,40h
2742BF6 pop rdi
2742BF7 ret
2742BF8 xor edx,edx
2742BFA mov ecx,12ADh
2742BFF call 00000000028467E0h
2742C04 test rax,rax
2742C07 je short 0000000002742C25h
2742C09 xor r9d,r9d
2742C0C mov r8,rbx
2742C0F mov rdx,rdi
2742C12 mov rcx,rax
2742C15 call 00000000012FABA0h
2742C1A mov rbx,[rsp+50h]
2742C1F add rsp,40h
2742C23 pop rdi
2742C24 ret
2742C25 call 0000000000763330h
2742C2A int 3
2742C2B int 3
2742C2C int 3
2742C2D int 3
2742C2E int 3
2742C2F int 3
2742C30 mov [rsp+18h],r8
2742C35 push rbp
2742C36 push rbx
2742C37 push rdi
2742C38 push r14
2742C3A lea rbp,[rsp-28h]
2742C3F sub rsp,128h
2742C46 cmp byte ptr [724FADCh],0
2742C4D mov rdi,r8
2742C50 mov r14,rdx
2742C53 mov rbx,rcx
2742C56 jne near ptr 0000000002742CE7h
2742C5C lea rcx,[6ED5FF0h]
2742C63 call 00000000007631B0h
2742C68 lea rcx,[6F07A48h]
2742C6F call 00000000007631B0h
2742C74 lea rcx,[6F0D560h]
2742C7B call 00000000007631B0h
2742C80 lea rcx,[6F0D7A0h]
2742C87 call 00000000007631B0h
2742C8C lea rcx,[6F06768h]
2742C93 call 00000000007631B0h
2742C98 lea rcx,[6F07088h]
2742C9F call 00000000007631B0h
2742CA4 lea rcx,[6F07518h]
2742CAB call 00000000007631B0h
2742CB0 lea rcx,[6F07760h]
2742CB7 call 00000000007631B0h
2742CBC lea rcx,[6EBE6E0h]
2742CC3 call 00000000007631B0h
2742CC8 lea rcx,[6EE37F0h]
2742CCF call 00000000007631B0h
2742CD4 lea rcx,[6E43DE0h]
2742CDB call 00000000007631B0h
2742CE0 mov byte ptr [724FADCh],1
2742CE7 mov [rsp+150h],rsi
2742CEF xorps xmm0,xmm0
2742CF2 mov [rsp+158h],r12
2742CFA xor edx,edx
2742CFC mov [rsp+168h],r13
2742D04 mov ecx,12AEh
2742D09 mov [rsp+120h],r15
2742D11 movaps [rsp+110h],xmm6
2742D19 movaps [rsp+100h],xmm7
2742D21 movaps [rsp+0F0h],xmm8
2742D2A movups [rsp+50h],xmm0
2742D2F call 00000000028468F0h
2742D34 test al,al
2742D36 jne near ptr 00000000027432D0h
2742D3C test r14,r14
2742D3F je near ptr 0000000002743300h
2742D45 mov rax,[r14+18h]
2742D49 test rax,rax
2742D4C je near ptr 0000000002743300h
2742D52 mov rcx,[6F07A48h]
2742D59 mov rsi,[rax+18h]
2742D5D mov [rsp+40h],rsi
2742D62 cmp dword ptr [rcx+0E0h],0
2742D69 jne short 0000000002742D70h
2742D6B call 00000000006E3490h
2742D70 xor ecx,ecx
2742D72 call 000000000284D2C0h ; get_world
2742D77 test rax,rax
2742D7A je near ptr 0000000002743300h
2742D80 xor r9d,r9d
2742D83 mov qword ptr [rsp+20h],0
2742D8C mov r8,rsi
2742D8F lea rcx,[rbp-40h]
2742D93 mov rdx,rax
2742D96 call 000000000265A180h ; GetEntityById
2742D9B mov r8,[6F07518h]
2742DA2 lea rcx,[rsp+30h]
2742DA7 xor edx,edx
2742DA9 movups xmm0,[rax]
2742DAC movaps [rsp+50h],xmm0
2742DB1 call 0000000003480C30h
2742DB6 movups xmm0,[rsp+30h]
2742DBB xor edx,edx
2742DBD mov rcx,rdi
2742DC0 movups [rdi],xmm0
2742DC3 call 0000000000762CD0h
2742DC8 mov r8,[6F07518h]
2742DCF lea rcx,[rsp+30h]
2742DD4 movaps xmm6,[rsp+50h]
2742DD9 xor edx,edx
2742DDB call 0000000003480C30h
2742DE0 movaps xmm0,[rsp+30h]
2742DE5 lea rdx,[rsp+30h]
2742DEA mov r8,[6F07088h]
2742DF1 lea rcx,[rsp+70h]
2742DF6 movdqa [rsp+30h],xmm0
2742DFC movdqa [rsp+70h],xmm6
2742E02 call 0000000003480AD0h
2742E07 test al,al
2742E09 jne near ptr 0000000002742F0Fh
2742E0F mov rdx,[6F06768h]
2742E16 lea rcx,[rsp+50h]
2742E1B call 0000000003480820h
2742E20 test rax,rax
2742E23 je near ptr 0000000002743300h
2742E29 xor edx,edx
2742E2B mov rcx,rax
2742E2E call 000000000270E180h
2742E33 test rax,rax
2742E36 je near ptr 0000000002743300h
2742E3C xor edx,edx
2742E3E mov rcx,rax
2742E41 call 000000000254F0B0h
2742E46 test al,al
2742E48 je near ptr 0000000002742F0Fh
2742E4E movaps xmm0,[rsp+50h]
2742E53 xor edx,edx
2742E55 mov rcx,rdi
2742E58 movups [rdi],xmm0
2742E5B call 0000000000762CD0h
2742E60 mov rdx,[6F06768h]
2742E67 lea rcx,[rsp+50h]
2742E6C call 0000000003480820h
2742E71 test rax,rax
2742E74 je short 0000000002742EC7h
2742E76 xor edx,edx
2742E78 mov rcx,rax
2742E7B call 000000000270E300h
2742E80 mov rbx,rax
2742E83 test rax,rax
2742E86 je short 0000000002742EC7h
2742E88 mov rdx,[r14+18h]
2742E8C test rdx,rdx
2742E8F je near ptr 0000000002743300h
2742E95 mov rdx,[rdx+38h]
2742E99 lea rcx,[rsp+60h]
2742E9E xor r8d,r8d
2742EA1 call 00000000022AD1C0h
2742EA6 xor r8d,r8d
2742EA9 lea rdx,[rsp+40h]
2742EAE mov rcx,rbx
2742EB1 movsd xmm0,qword ptr [rax]
2742EB5 mov eax,[rax+8]
2742EB8 movsd qword ptr [rsp+40h],xmm0
2742EBE mov [rsp+48h],eax
2742EC2 call 00000000026E9C80h
2742EC7 xor al,al
2742EC9 movaps xmm8,[rsp+0F0h]
2742ED2 movaps xmm7,[rsp+100h]
2742EDA movaps xmm6,[rsp+110h]
2742EE2 mov r15,[rsp+120h]
2742EEA mov r13,[rsp+168h]
2742EF2 mov r12,[rsp+158h]
2742EFA mov rsi,[rsp+150h]
2742F02 add rsp,128h
2742F09 pop r14
2742F0B pop rdi
2742F0C pop rbx
2742F0D pop rbp
2742F0E ret
2742F0F mov r8,[6F07518h]
2742F16 lea rcx,[rsp+30h]
2742F1B movaps xmm6,[rsp+50h]
2742F20 xor edx,edx
2742F22 call 0000000003480C30h
2742F27 movaps xmm0,[rsp+30h]
2742F2C lea rdx,[rsp+30h]
2742F31 mov r8,[6F07760h]
2742F38 lea rcx,[rsp+70h]
2742F3D movdqa [rsp+30h],xmm0
2742F43 movdqa [rsp+70h],xmm6
2742F49 call 0000000003480CE0h
2742F4E test al,al
2742F50 je short 0000000002742F79h
2742F52 mov rdx,[6F06768h]
2742F59 lea rcx,[rsp+50h]
2742F5E call 0000000003480820h
2742F63 test rax,rax
2742F66 je near ptr 0000000002743300h
2742F6C xor r8d,r8d
2742F6F mov dl,1
2742F71 mov rcx,rax
2742F74 call 000000000270BDF0h
2742F79 movss xmm8,dword ptr [5A3B9A0h]
2742F82 xor r15d,r15d
2742F85 xor esi,esi
2742F87 nop word ptr [rax+rax]
2742F90 xor edx,edx
2742F92 mov ecx,62Eh
2742F97 call 00000000028468F0h
2742F9C test al,al
2742F9E jne short 0000000002742FB9h
2742FA0 mov rax,[rbx+20h]
2742FA4 test rax,rax
2742FA7 jne short 0000000002742FE5h
2742FA9 mov edx,[rbx+50h]
2742FAC xor r8d,r8d
2742FAF mov rcx,rbx
2742FB2 call 000000000273C3E0h ; GetSquad
2742FB7 jmp short 0000000002742FDCh
2742FB9 xor edx,edx
2742FBB mov ecx,62Eh
2742FC0 call 00000000028467E0h
2742FC5 test rax,rax
2742FC8 je near ptr 0000000002743300h
2742FCE xor r8d,r8d
2742FD1 mov rdx,rbx
2742FD4 mov rcx,rax
2742FD7 call 000000000281FB00h
2742FDC test rax,rax
2742FDF je near ptr 0000000002743300h
2742FE5 mov rcx,[rax+20h]
2742FE9 test rcx,rcx
2742FEC je near ptr 0000000002743300h
2742FF2 cmp esi,[rcx+18h]
2742FF5 jge near ptr 0000000002743292h
2742FFB xor edx,edx
2742FFD mov ecx,62Eh
2743002 call 00000000028468F0h
2743007 test al,al
2743009 jne short 0000000002743024h
274300B mov rax,[rbx+20h]
274300F test rax,rax
2743012 jne short 0000000002743050h
2743014 mov edx,[rbx+50h]
2743017 xor r8d,r8d
274301A mov rcx,rbx
274301D call 000000000273C3E0h ; GetSquad
2743022 jmp short 0000000002743047h
2743024 xor edx,edx
2743026 mov ecx,62Eh
274302B call 00000000028467E0h
2743030 test rax,rax
2743033 je near ptr 0000000002743300h
2743039 xor r8d,r8d
274303C mov rdx,rbx
274303F mov rcx,rax
2743042 call 000000000281FB00h
2743047 test rax,rax
274304A je near ptr 0000000002743300h
2743050 mov rcx,[rax+20h]
2743054 test rcx,rcx
2743057 je near ptr 0000000002743300h
274305D mov r8,[6F0D7A0h]
2743064 mov edx,esi
2743066 call 000000000325FC50h
274306B mov rdi,rax
274306E test rax,rax
2743071 je near ptr 0000000002743300h
2743077 mov rdx,[r14+18h]
274307B test rdx,rdx
274307E je near ptr 0000000002743300h
2743084 mov rdx,[rdx+28h]
2743088 xor r8d,r8d
274308B mov rcx,[rax+20h]
274308F call 0000000004301770h
2743094 test al,al
2743096 je near ptr 000000000274328Bh
274309C mov rdx,[r14+18h]
27430A0 test rdx,rdx
27430A3 je near ptr 0000000002743300h
27430A9 mov rdx,[rdx+30h]
27430AD lea rcx,[rsp+70h]
27430B2 xor r8d,r8d
27430B5 call 00000000022AD1C0h
27430BA mov rdx,[r14+18h]
27430BE movsd xmm7,qword ptr [rax]
27430C2 mov r12d,[rax+8]
27430C6 test rdx,rdx
27430C9 je near ptr 0000000002743300h
27430CF mov rdx,[rdx+38h]
27430D3 lea rcx,[rsp+30h]
27430D8 xor r8d,r8d
27430DB call 00000000022AD1C0h
27430E0 mov rcx,[6F07A48h]
27430E7 movsd xmm6,qword ptr [rax]
27430EB cmp dword ptr [rcx+0E0h],0
27430F2 mov r13d,[rax+8]
27430F6 movsd qword ptr [rbp-60h],xmm6
27430FB jne short 0000000002743102h
27430FD call 00000000006E3490h
2743102 xor ecx,ecx
2743104 call 000000000284D2C0h ; get_world
2743109 test rax,rax
274310C je near ptr 0000000002743300h
2743112 movzx r8d,byte ptr [rdi+38h]
2743117 lea rcx,[rbp-80h]
274311B mov rdx,[rsp+40h]
2743120 lea r9,[rbp-70h]
2743124 mov qword ptr [rsp+28h],0
274312D mov [rsp+20h],rcx
2743132 mov rcx,rax
2743135 movsd qword ptr [rbp-80h],xmm6
274313A mov [rbp-78h],r13d
274313E movsd qword ptr [rbp-70h],xmm7
2743143 mov [rbp-68h],r12d
2743147 call 0000000002659A80h ; CreateCharacterByInstId
274314C mov r15,rax
274314F lea rcx,[rbp-30h]
2743153 mov rax,[rsp+40h]
2743158 mov rdx,r15
274315B mov [rdi+18h],rax
274315F mov r8,[6F07518h]
2743166 call 0000000003480C30h
274316B movups xmm0,[rbp-30h]
274316F lea rcx,[rdi+28h]
2743173 xor edx,edx
2743175 movups [rdi+28h],xmm0
2743179 call 0000000000762CD0h
274317E xor ecx,ecx
2743180 call 000000000284D2C0h ; get_world
2743185 test rax,rax
2743188 je near ptr 0000000002743300h
274318E mov rcx,[rax+40h]
2743192 test rcx,rcx
2743195 je near ptr 0000000002743300h
274319B xor edx,edx
274319D call 00000000025C4570h
27431A2 test al,al
27431A4 je short 00000000027431DEh
27431A6 test r15,r15
27431A9 je near ptr 0000000002743300h
27431AF xor edx,edx
27431B1 mov rcx,r15
27431B4 call 000000000270E180h
27431B9 test rax,rax
27431BC je short 00000000027431DEh
27431BE xor edx,edx
27431C0 mov rcx,r15
27431C3 call 000000000270E180h
27431C8 mov r8,[6ED5FF0h]
27431CF mov rdx,rax
27431D2 mov rcx,[6E43DE0h]
27431D9 call 0000000002CC2690h
27431DE mov rax,[rbx+30h]
27431E2 test rax,rax
27431E5 je near ptr 0000000002743300h
27431EB cmp dword ptr [rax+50h],2
27431EF jne near ptr 000000000274328Bh
27431F5 mov rcx,[6F07A48h]
27431FC cmp dword ptr [rcx+0E0h],0
2743203 jne short 000000000274320Ah
2743205 call 00000000006E3490h
274320A xor ecx,ecx
274320C call 000000000284C320h ; get_effectManager
2743211 movss xmm0,dword ptr [rbp-60h]
2743216 mov rdi,rax
2743219 movss xmm1,dword ptr [rbp-5Ch]
274321E movd xmm2,r13d
2743223 mulss xmm0,xmm8
2743228 mulss xmm1,xmm8
274322D mulss xmm2,xmm8
2743232 unpcklps xmm0,xmm1
2743235 lea rdx,[rbp-50h]
2743239 xor r8d,r8d
274323C movsd qword ptr [rbp-50h],xmm0
2743241 lea rcx,[rbp-20h]
2743245 movss dword ptr [rbp-48h],xmm2
274324A call 0000000005722220h
274324F test rdi,rdi
2743252 je near ptr 0000000002743300h
2743258 movups xmm0,[rax]
274325B mov rdx,[6EE37F0h]
2743262 lea r9,[rbp-40h]
2743266 lea r8,[rsp+60h]
274326B movsd qword ptr [rsp+60h],xmm7
2743271 mov rcx,rdi
2743274 movaps [rbp-40h],xmm0
2743278 mov [rsp+68h],r12d
274327D mov qword ptr [rsp+20h],0
2743286 call 00000000022DC830h
274328B inc esi
274328D jmp near ptr 0000000002742F90h
2743292 mov rax,[6EBE6E0h]
2743299 lea rcx,[rsp+30h]
274329E xorps xmm0,xmm0
27432A1 mov rdx,r15
27432A4 movups [rsp+30h],xmm0
27432A9 mov r8,[rax+38h]
27432AD mov r8,[r8+8]
27432B1 call 0000000003480950h
27432B6 mov rcx,[rbp+60h]
27432BA xor edx,edx
27432BC movups xmm0,[rsp+30h]
27432C1 movups [rcx],xmm0
27432C4 call 0000000000762CD0h
27432C9 mov al,1
27432CB jmp near ptr 0000000002742EC9h
27432D0 xor edx,edx
27432D2 mov ecx,12AEh
27432D7 call 00000000028467E0h
27432DC test rax,rax
27432DF je short 0000000002743300h
27432E1 mov r9,rdi
27432E4 mov qword ptr [rsp+20h],0
27432ED mov r8,r14
27432F0 mov rdx,rbx
27432F3 mov rcx,rax
27432F6 call 000000000277A470h
27432FB jmp near ptr 0000000002742EC9h
2743300 call 0000000000763330h
2743305 int 3
2743306 int 3
2743307 int 3
2743308 int 3
2743309 int 3
274330A int 3
274330B int 3
274330C int 3
274330D int 3
274330E int 3
274330F int 3
2743310 mov [rsp+8],rcx
2743315 push rbx
2743316 push rsi
2743317 push rdi
2743318 push r12
274331A push r13
274331C push r14
274331E push r15
2743320 sub rsp,1D0h
2743327 movaps [rsp+1C0h],xmm6
274332F mov rbx,rcx
2743332 cmp byte ptr [724FADDh],0
2743339 jne near ptr 00000000027433FAh
274333F lea rcx,[6F02E38h]
2743346 call 00000000007631B0h
274334B lea rcx,[6DEA868h]
2743352 call 00000000007631B0h
2743357 lea rcx,[6DEAAA8h]
274335E call 00000000007631B0h
2743363 lea rcx,[6DEACF0h]
274336A call 00000000007631B0h
274336F lea rcx,[6ED9B38h]
2743376 call 00000000007631B0h
274337B lea rcx,[6F07A48h]
2743382 call 00000000007631B0h
2743387 lea rcx,[6DE5028h]
274338E call 00000000007631B0h
2743393 lea rcx,[6F1DD70h]
274339A call 00000000007631B0h
274339F lea rcx,[6DE96D8h]
27433A6 call 00000000007631B0h
27433AB lea rcx,[6F09F68h]
27433B2 call 00000000007631B0h
27433B7 lea rcx,[6F06768h]
27433BE call 00000000007631B0h
27433C3 lea rcx,[6EA3F20h]
27433CA call 00000000007631B0h
27433CF lea rcx,[6E1B588h]
27433D6 call 00000000007631B0h
