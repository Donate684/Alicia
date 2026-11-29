FUNCTION DestroyEntity 229F640
229F640 mov [rsp+8],rbp
229F645 mov [rsp+10h],rsi
229F64A mov [rsp+18h],rdi
229F64F push r14
229F651 sub rsp,60h
229F655 cmp byte ptr [724D99Fh],0
229F65C mov esi,r9d
229F65F mov rbp,r8
229F662 mov rdi,rdx
229F665 mov r14,rcx
229F668 jne short 000000000229F695h
229F66A lea rcx,[6F0D6C0h]
229F671 call 00000000007631B0h
229F676 lea rcx,[6F3CDC8h]
229F67D call 00000000007631B0h
229F682 lea rcx,[6F3D248h]
229F689 call 00000000007631B0h
229F68E mov byte ptr [724D99Fh],1
229F695 xor edx,edx
229F697 mov ecx,642h
229F69C call 00000000028468F0h
229F6A1 test al,al
229F6A3 jne near ptr 000000000229F7F5h
229F6A9 mov rax,[6F0D6C0h]
229F6B0 cmp dword ptr [rax+0E0h],0
229F6B7 jne short 000000000229F6C8h
229F6B9 mov rcx,rax
229F6BC call 00000000006E3490h
229F6C1 mov rax,[6F0D6C0h]
229F6C8 mov rax,[rax+0B8h]
229F6CF mov rcx,[rax]
229F6D2 test rcx,rcx
229F6D5 je near ptr 000000000229F848h
229F6DB mov r8d,[rcx+18h]
229F6DF inc dword ptr [rcx+1Ch]
229F6E2 mov dword ptr [rcx+18h],0
229F6E9 test r8d,r8d
229F6EC jle short 000000000229F6FCh
229F6EE mov rcx,[rcx+10h]
229F6F2 xor r9d,r9d
229F6F5 xor edx,edx
229F6F7 call 00000000044EFED0h
229F6FC mov rax,[6F0D6C0h]
229F703 mov rcx,[rax+0B8h]
229F70A mov r10,[rcx]
229F70D test r10,r10
229F710 je near ptr 000000000229F848h
229F716 mov r8,[6F3CDC8h]
229F71D inc dword ptr [r10+1Ch]
229F721 mov rdx,[r10+10h]
229F725 movsxd rcx,dword ptr [r10+18h]
229F729 test rdx,rdx
229F72C je near ptr 000000000229F848h
229F732 cmp ecx,[rdx+18h]
229F735 jb short 000000000229F76Ah
229F737 mov rax,[r8+20h]
229F73B mov rcx,r10
229F73E movups xmm0,[rdi]
229F741 movsd xmm1,qword ptr [rdi+10h]
229F746 mov rdx,[rax+0C0h]
229F74D movaps [rsp+40h],xmm0
229F752 movsd qword ptr [rsp+50h],xmm1
229F758 mov r9,[rdx+58h]
229F75C lea rdx,[rsp+40h]
229F761 mov r8,r9
229F764 call qword ptr [r9+8]
229F768 jmp short 000000000229F7A7h
229F76A lea eax,[rcx+1]
229F76D mov [r10+18h],eax
229F771 cmp ecx,[rdx+18h]
229F774 jae near ptr 000000000229F84Eh
229F77A movups xmm0,[rdi]
229F77D lea rax,[rcx+rcx*2]
229F781 movsd xmm1,qword ptr [rdi+10h]
229F786 movups [rdx+rax*8+20h],xmm0
229F78B movsd qword ptr [rdx+rax*8+30h],xmm1
229F791 lea rax,[rcx*2+5]
229F799 add rax,rcx
229F79C lea rcx,[rdx+rax*8]
229F7A0 xor edx,edx
229F7A2 call 0000000000762CD0h
229F7A7 mov rax,[6F0D6C0h]
229F7AE mov r9d,esi
229F7B1 mov qword ptr [rsp+28h],0
229F7BA mov r8,rbp
229F7BD mov rcx,r14
229F7C0 mov rdx,[rax+0B8h]
229F7C7 mov rax,[rsp+90h]
229F7CF mov [rsp+20h],rax
229F7D4 mov rdx,[rdx]
229F7D7 call 000000000229F860h ; DestroyEntity
229F7DC mov rbp,[rsp+70h]
229F7E1 mov rsi,[rsp+78h]
229F7E6 mov rdi,[rsp+80h]
229F7EE add rsp,60h
229F7F2 pop r14
229F7F4 ret
229F7F5 xor edx,edx
229F7F7 mov ecx,642h
229F7FC call 00000000028467E0h
229F801 test rax,rax
229F804 je short 000000000229F848h
229F806 movups xmm0,[rdi]
229F809 mov rcx,[rsp+90h]
229F811 lea r8,[rsp+40h]
229F816 movsd xmm1,qword ptr [rdi+10h]
229F81B mov r9,rbp
229F81E mov qword ptr [rsp+30h],0
229F827 mov rdx,r14
229F82A mov [rsp+28h],rcx
229F82F mov rcx,rax
229F832 movaps [rsp+40h],xmm0
229F837 movsd qword ptr [rsp+50h],xmm1
229F83D mov [rsp+20h],esi
229F841 call 00000000028207F0h
229F846 jmp short 000000000229F7DCh
229F848 call 0000000000763330h
229F84D int 3
229F84E call 0000000000763320h
229F853 int 3
229F854 int 3
229F855 int 3
229F856 int 3
229F857 int 3
229F858 int 3
229F859 int 3
229F85A int 3
229F85B int 3
229F85C int 3
229F85D int 3
229F85E int 3
229F85F int 3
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
