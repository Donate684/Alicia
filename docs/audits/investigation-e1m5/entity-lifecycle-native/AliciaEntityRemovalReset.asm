FUNCTION DestroyEntity 23E35B0
23E35B0 mov [rsp+8],rbx
23E35B5 mov [rsp+10h],rbp
23E35BA mov [rsp+18h],rsi
23E35BF push rdi
23E35C0 sub rsp,50h
23E35C4 cmp byte ptr [724E1A0h],0
23E35CB mov rdi,r9
23E35CE mov esi,r8d
23E35D1 mov rbp,rdx
23E35D4 mov rbx,rcx
23E35D7 jne short 00000000023E35ECh
23E35D9 lea rcx,[6F07A48h]
23E35E0 call 00000000007631B0h
23E35E5 mov byte ptr [724E1A0h],1
23E35EC xor edx,edx
23E35EE mov ecx,641h
23E35F3 call 00000000028468F0h
23E35F8 test al,al
23E35FA jne short 00000000023E3666h
23E35FC mov rcx,[6F07A48h]
23E3603 cmp dword ptr [rcx+0E0h],0
23E360A jne short 00000000023E3611h
23E360C call 00000000006E3490h
23E3611 xor ecx,ecx
23E3613 call 000000000284C530h ; get_gameplayNetwork
23E3618 test rax,rax
23E361B je short 00000000023E3651h
23E361D movups xmm0,[rbx]
23E3620 lea rdx,[rsp+30h]
23E3625 mov qword ptr [rsp+28h],0
23E362E movsd xmm1,qword ptr [rbx+10h]
23E3633 mov r9d,esi
23E3636 mov r8,rbp
23E3639 movaps [rsp+30h],xmm0
23E363E mov rcx,rax
23E3641 movsd qword ptr [rsp+40h],xmm1
23E3647 mov [rsp+20h],rdi
23E364C call 000000000229F640h ; DestroyEntity
23E3651 mov rbx,[rsp+60h]
23E3656 mov rbp,[rsp+68h]
23E365B mov rsi,[rsp+70h]
23E3660 add rsp,50h
23E3664 pop rdi
23E3665 ret
23E3666 xor edx,edx
23E3668 mov ecx,641h
23E366D call 00000000028467E0h
23E3672 test rax,rax
23E3675 je short 00000000023E36ADh
23E3677 movups xmm0,[rbx]
23E367A lea rdx,[rsp+30h]
23E367F mov qword ptr [rsp+28h],0
23E3688 movsd xmm1,qword ptr [rbx+10h]
23E368D mov r9d,esi
23E3690 mov r8,rbp
23E3693 movaps [rsp+30h],xmm0
23E3698 mov rcx,rax
23E369B movsd qword ptr [rsp+40h],xmm1
23E36A1 mov [rsp+20h],rdi
23E36A6 call 0000000002820950h
23E36AB jmp short 00000000023E3651h
23E36AD call 0000000000763330h
23E36B2 int 3
23E36B3 int 3
23E36B4 int 3
23E36B5 int 3
23E36B6 int 3
23E36B7 int 3
23E36B8 int 3
23E36B9 int 3
23E36BA int 3
23E36BB int 3
23E36BC int 3
23E36BD int 3
23E36BE int 3
23E36BF int 3
23E36C0 mov [rsp+8],rbx
23E36C5 mov [rsp+10h],rsi
23E36CA push rdi
23E36CB sub rsp,30h
23E36CF cmp byte ptr [724E163h],0
23E36D6 mov rdi,r8
23E36D9 movzx esi,dl
23E36DC mov rbx,rcx
23E36DF jne short 00000000023E3700h
23E36E1 lea rcx,[6ED88F8h]
23E36E8 call 00000000007631B0h
23E36ED lea rcx,[6E581C0h]
23E36F4 call 00000000007631B0h
23E36F9 mov byte ptr [724E163h],1
23E3700 xor edx,edx
23E3702 mov ecx,0C41h
23E3707 call 00000000028468F0h
23E370C test al,al
23E370E jne short 00000000023E3752h
23E3710 test rbx,rbx
23E3713 je short 00000000023E378Eh
23E3715 xor edx,edx
23E3717 mov rcx,rbx
23E371A call 0000000004309230h
23E371F mov rcx,[6E581C0h]
23E3726 xor r8d,r8d
23E3729 mov rdx,rax
23E372C call 00000000042FEDF0h
23E3731 mov r8,[6ED88F8h]
23E3738 mov rdx,rdi
23E373B mov rcx,rax
23E373E mov rbx,[rsp+40h]
23E3743 mov rsi,[rsp+48h]
23E3748 add rsp,30h
23E374C pop rdi
23E374D jmp near ptr 0000000002CC2690h
23E3752 xor edx,edx
23E3754 mov ecx,0C41h
23E3759 call 00000000028467E0h
23E375E test rax,rax
23E3761 je short 00000000023E378Eh
23E3763 mov r9,rdi
23E3766 mov qword ptr [rsp+20h],0
23E376F movzx r8d,sil
23E3773 mov rdx,rbx
23E3776 mov rcx,rax
23E3779 call 0000000002121700h
23E377E mov rbx,[rsp+40h]
23E3783 mov rsi,[rsp+48h]
23E3788 add rsp,30h
23E378C pop rdi
23E378D ret
23E378E call 0000000000763330h
23E3793 int 3
23E3794 int 3
23E3795 int 3
23E3796 int 3
23E3797 int 3
23E3798 int 3
23E3799 int 3
23E379A int 3
23E379B int 3
23E379C int 3
23E379D int 3
23E379E int 3
23E379F int 3
23E37A0 mov [rsp+8],rbx
23E37A5 push rdi
23E37A6 sub rsp,20h
23E37AA cmp byte ptr [724E17Bh],0
23E37B1 mov ebx,edx
23E37B3 mov edi,ecx
23E37B5 jne short 00000000023E37CAh
23E37B7 lea rcx,[6F07A48h]
23E37BE call 00000000007631B0h
23E37C3 mov byte ptr [724E17Bh],1
23E37CA xor edx,edx
23E37CC mov ecx,1ECAh
23E37D1 call 00000000028468F0h
23E37D6 test al,al
23E37D8 jne short 00000000023E382Dh
23E37DA mov rcx,[6F07A48h]
23E37E1 cmp dword ptr [rcx+0E0h],0
23E37E8 jne short 00000000023E37EFh
23E37EA call 00000000006E3490h
23E37EF xor ecx,ecx
23E37F1 call 000000000284D2C0h ; get_world
23E37F6 test rax,rax
23E37F9 je short 00000000023E3858h
23E37FB mov rcx,[rax+0C0h]
23E3802 test rcx,rcx
23E3805 je short 00000000023E3858h
23E3807 xor edx,edx
23E3809 call 000000000274E8D0h
23E380E test rax,rax
23E3811 je short 00000000023E3858h
23E3813 xor r9d,r9d
23E3816 mov r8d,ebx
23E3819 mov edx,edi
23E381B mov rcx,rax
23E381E mov rbx,[rsp+30h]
23E3823 add rsp,20h
23E3827 pop rdi
23E3828 jmp near ptr 0000000002755B30h
23E382D xor edx,edx
23E382F mov ecx,1ECAh
23E3834 call 00000000028467E0h
23E3839 test rax,rax
23E383C je short 00000000023E3858h
23E383E xor r9d,r9d
23E3841 mov r8d,ebx
23E3844 mov edx,edi
23E3846 mov rcx,rax
23E3849 mov rbx,[rsp+30h]
23E384E add rsp,20h
23E3852 pop rdi
23E3853 jmp near ptr 0000000001D9F3B0h
23E3858 call 0000000000763330h
23E385D int 3
23E385E int 3
23E385F int 3
23E3860 mov [rsp+18h],rbx
23E3865 mov [rsp+20h],rsi
23E386A push rbp
23E386B lea rbp,[rsp-57h]
23E3870 sub rsp,90h
23E3877 cmp byte ptr [724E18Ah],0
23E387E movzx esi,dl
23E3881 mov rbx,rcx
23E3884 jne near ptr 00000000023E3915h
23E388A lea rcx,[6F16830h]
23E3891 call 00000000007631B0h
23E3896 lea rcx,[6E49708h]
23E389D call 00000000007631B0h
23E38A2 lea rcx,[6F05EE8h]
23E38A9 call 00000000007631B0h
23E38AE lea rcx,[6F07A48h]
23E38B5 call 00000000007631B0h
23E38BA lea rcx,[6E04AB8h]
23E38C1 call 00000000007631B0h
23E38C6 lea rcx,[6E839B0h]
23E38CD call 00000000007631B0h
23E38D2 lea rcx,[6EC44D0h]
23E38D9 call 00000000007631B0h
23E38DE lea rcx,[6EF0928h]
23E38E5 call 00000000007631B0h
23E38EA lea rcx,[6E24778h]
23E38F1 call 00000000007631B0h
23E38F6 lea rcx,[6F36320h]
23E38FD call 00000000007631B0h
23E3902 lea rcx,[6EB5FC0h]
23E3909 call 00000000007631B0h
23E390E mov byte ptr [724E18Ah],1
23E3915 mov [rsp+0A0h],rdi
23E391D xor edx,edx
23E391F mov [rsp+0A8h],r14
23E3927 mov ecx,1EECh
23E392C movaps [rsp+80h],xmm6
23E3934 call 00000000028468F0h
23E3939 test al,al
23E393B jne near ptr 00000000023E3D2Bh
23E3941 mov rcx,[6EC44D0h]
23E3948 call 00000000006FACF0h
23E394D mov rdi,rax
23E3950 test rax,rax
23E3953 je near ptr 00000000023E3D65h
23E3959 xor edx,edx
23E395B mov rcx,rax
23E395E call 00000000007CCEB0h ; .ctor
23E3963 movups xmm0,[rbx]
23E3966 lea rcx,[rdi+18h]
23E396A xor edx,edx
23E396C movsd xmm1,qword ptr [rbx+10h]
23E3971 movups [rdi+10h],xmm0
23E3975 movsd qword ptr [rdi+20h],xmm1
23E397A call 0000000000762CD0h
23E397F lea rcx,[rdi+10h]
23E3983 xor r8d,r8d
23E3986 mov dl,1
23E3988 call 0000000002708F90h ; GetEntity
23E398D mov rbx,rax
23E3990 test rax,rax
23E3993 je near ptr 00000000023E3CDCh
23E3999 mov rdx,[rax+50h]
23E399D xor r14d,r14d
23E39A0 mov [rbp+17h],r14
23E39A4 test rdx,rdx
23E39A7 je near ptr 00000000023E3D65h
23E39AD mov rax,[6E04AB8h]
23E39B4 lea r9,[rbp-9]
23E39B8 movsd xmm6,qword ptr [rbp+17h]
23E39BD lea rcx,[rbp+17h]
23E39C1 mov r8,[6F36320h]
23E39C8 mov [rsp+28h],rax
23E39CD mov byte ptr [rsp+20h],1
23E39D2 movsd qword ptr [rbp-9],xmm6
23E39D7 mov [rbp-1],r14d
23E39DB call 0000000002D9F010h
23E39E0 mov rdx,[rbx+50h]
23E39E4 test rdx,rdx
23E39E7 je near ptr 00000000023E3D65h
23E39ED mov rax,[6E04AB8h]
23E39F4 lea r9,[rbp+7]
23E39F8 mov r8,[6E24778h]
23E39FF lea rcx,[rbp-9]
23E3A03 mov [rsp+28h],rax
23E3A08 mov byte ptr [rsp+20h],1
23E3A0D movsd qword ptr [rbp+7],xmm6
23E3A12 mov [rbp+0Fh],r14d
23E3A16 call 0000000002D9F010h
23E3A1B mov rcx,[6F07A48h]
23E3A22 cmp [rcx+0E0h],r14d
23E3A29 jne short 00000000023E3A30h
23E3A2B call 00000000006E3490h
23E3A30 xor ecx,ecx
23E3A32 call 000000000284C530h ; get_gameplayNetwork
23E3A37 mov r14,rax
23E3A3A test rax,rax
23E3A3D je near ptr 00000000023E3ACAh
23E3A43 lea rcx,[rdi+10h]
23E3A47 xor r8d,r8d
23E3A4A mov dl,1
23E3A4C call 00000000027091C0h ; GetLogicId
23E3A51 movss xmm0,dword ptr [5A3B9A0h]
23E3A59 mov rbx,rax
23E3A5C movss xmm3,dword ptr [rbp-9]
23E3A61 movss xmm1,dword ptr [rbp-5]
23E3A66 movss xmm2,dword ptr [rbp-1]
23E3A6B mulss xmm3,xmm0
23E3A6F mulss xmm1,xmm0
23E3A73 mulss xmm2,xmm0
23E3A77 movaps xmm0,xmm3
23E3A7A movss dword ptr [rbp+0Fh],xmm2
23E3A7F unpcklps xmm0,xmm1
23E3A82 lea rdx,[rbp+7]
23E3A86 xor r8d,r8d
23E3A89 movsd qword ptr [rbp+7],xmm0
23E3A8E lea rcx,[rbp-9]
23E3A92 call 0000000005722220h
23E3A97 movups xmm0,[rax]
23E3A9A lea r9,[rbp-9]
23E3A9E mov eax,[rbp+1Fh]
23E3AA1 movsd xmm1,qword ptr [rbp+17h]
23E3AA6 lea r8,[rbp+7]
23E3AAA mov rdx,rbx
23E3AAD movaps [rbp-9],xmm0
23E3AB1 mov rcx,r14
23E3AB4 movsd qword ptr [rbp+7],xmm1
23E3AB9 mov [rbp+0Fh],eax
23E3ABC mov qword ptr [rsp+20h],0
23E3AC5 call 00000000022A0970h ; SaveCampfire
23E3ACA test sil,sil
23E3ACD je near ptr 00000000023E3C51h
23E3AD3 mov rcx,[6EF0928h]
23E3ADA call 00000000006FACF0h
23E3ADF mov rsi,rax
23E3AE2 test rax,rax
23E3AE5 je near ptr 00000000023E3D65h
23E3AEB mov r8,[6E839B0h]
23E3AF2 xor r9d,r9d
23E3AF5 mov rdx,rdi
23E3AF8 mov rcx,rax
23E3AFB call 00000000007CD260h
23E3B00 mov rcx,[6F05EE8h]
23E3B07 cmp dword ptr [rcx+0E0h],0
23E3B0E jne short 00000000023E3B15h
23E3B10 call 00000000006E3490h
23E3B15 cmp byte ptr [724E195h],0
23E3B1C jne short 00000000023E3B3Dh
23E3B1E lea rcx,[6F05EE8h]
23E3B25 call 00000000007631B0h
23E3B2A lea rcx,[6EDAE90h]
23E3B31 call 00000000007631B0h
23E3B36 mov byte ptr [724E195h],1
23E3B3D xor edx,edx
23E3B3F mov ecx,1EF2h
23E3B44 call 00000000028468F0h
23E3B49 test al,al
23E3B4B jne near ptr 00000000023E3CA3h
23E3B51 mov rcx,[6EDAE90h]
23E3B58 call 00000000006FACF0h
23E3B5D mov rbx,rax
23E3B60 test rax,rax
23E3B63 je near ptr 00000000023E3D65h
23E3B69 xor edx,edx
23E3B6B mov rcx,rax
23E3B6E call 00000000025A46A0h
23E3B73 lea rcx,[rbx+30h]
23E3B77 mov byte ptr [rbx+18h],1
23E3B7B mov rdx,rsi
23E3B7E mov dword ptr [rbx+38h],3F19999Ah
23E3B85 mov [rbx+30h],rsi
23E3B89 call 0000000000762CD0h
23E3B8E mov byte ptr [rbx+48h],1
23E3B92 mov dword ptr [rbx+40h],1
23E3B99 mov dword ptr [rbx+50h],1
23E3BA0 mov byte ptr [rbx+60h],1
23E3BA4 mov rcx,[6F05EE8h]
23E3BAB cmp dword ptr [rcx+0E0h],0
23E3BB2 jne short 00000000023E3BB9h
23E3BB4 call 00000000006E3490h
23E3BB9 cmp byte ptr [724E165h],0
23E3BC0 jne short 00000000023E3C05h
23E3BC2 lea rcx,[6ED8FD0h]
23E3BC9 call 00000000007631B0h
23E3BCE lea rcx,[6E4A238h]
23E3BD5 call 00000000007631B0h
23E3BDA lea rcx,[6E49DA8h]
23E3BE1 call 00000000007631B0h
23E3BE6 lea rcx,[6E49B60h]
23E3BED call 00000000007631B0h
23E3BF2 lea rcx,[6E49918h]
23E3BF9 call 00000000007631B0h
23E3BFE mov byte ptr [724E165h],1
23E3C05 xor edx,edx
23E3C07 mov ecx,891h
23E3C0C call 00000000028468F0h
23E3C11 test al,al
23E3C13 jne short 00000000023E3C7Eh
23E3C15 cmp dword ptr [rbx+40h],1
23E3C19 mov eax,[rbx+4Ch]
23E3C1C je short 00000000023E3C31h
23E3C1E mov rcx,[6E49DA8h]
23E3C25 test eax,eax
23E3C27 cmove rcx,[6E49918h]
23E3C2F jmp short 00000000023E3C42h
23E3C31 mov rcx,[6E4A238h]
23E3C38 test eax,eax
23E3C3A cmove rcx,[6E49B60h]
23E3C42 mov r8,[6ED8FD0h]
23E3C49 mov rdx,rbx
23E3C4C call 0000000002CC2690h
23E3C51 movaps xmm6,[rsp+80h]
23E3C59 lea r11,[rsp+90h]
23E3C61 mov rbx,[r11+20h]
23E3C65 mov rsi,[r11+28h]
23E3C69 mov r14,[rsp+0A8h]
23E3C71 mov rdi,[rsp+0A0h]
23E3C79 mov rsp,r11
23E3C7C pop rbp
23E3C7D ret
23E3C7E xor edx,edx
23E3C80 mov ecx,891h
23E3C85 call 00000000028467E0h
23E3C8A test rax,rax
23E3C8D je near ptr 00000000023E3D65h
23E3C93 xor r8d,r8d
23E3C96 mov rdx,rbx
23E3C99 mov rcx,rax
23E3C9C call 00000000012EFA00h
23E3CA1 jmp short 00000000023E3C51h
23E3CA3 xor edx,edx
23E3CA5 mov ecx,1EF2h
23E3CAA call 00000000028467E0h
23E3CAF test rax,rax
23E3CB2 je near ptr 00000000023E3D65h
23E3CB8 movss xmm1,dword ptr [5A3CBE0h]
23E3CC0 mov r9,rsi
23E3CC3 mov r8b,1
23E3CC6 mov qword ptr [rsp+20h],0
23E3CCF mov rcx,rax
23E3CD2 call 00000000027C8980h
23E3CD7 jmp near ptr 00000000023E3C51h
23E3CDC mov rcx,[6E49708h]
23E3CE3 movups xmm6,[rdi+10h]
23E3CE7 movaps [rsp+70h],xmm7
23E3CEC cmp dword ptr [rcx+0E0h],0
23E3CF3 movsd xmm7,qword ptr [rdi+20h]
23E3CF8 jne short 00000000023E3CFFh
23E3CFA call 00000000006E3490h
23E3CFF mov r9,[6F16830h]
23E3D06 lea r8,[rbp+17h]
23E3D0A mov rdx,[6EB5FC0h]
23E3D11 mov cl,10h
23E3D13 movaps [rbp+17h],xmm6
23E3D17 movsd qword ptr [rbp+27h],xmm7
23E3D1C call 0000000002C5C1F0h
23E3D21 movaps xmm7,[rsp+70h]
23E3D26 jmp near ptr 00000000023E3C51h
23E3D2B xor edx,edx
23E3D2D mov ecx,1EECh
23E3D32 call 00000000028467E0h
23E3D37 test rax,rax
23E3D3A je short 00000000023E3D65h
23E3D3C movups xmm0,[rbx]
23E3D3F lea rdx,[rbp+17h]
23E3D43 xor r9d,r9d
23E3D46 movsd xmm1,qword ptr [rbx+10h]
23E3D4B movzx r8d,sil
23E3D4F mov rcx,rax
23E3D52 movaps [rbp+17h],xmm0
23E3D56 movsd qword ptr [rbp+27h],xmm1
23E3D5B call 00000000027C8C60h
23E3D60 jmp near ptr 00000000023E3C51h
23E3D65 call 0000000000763330h
23E3D6A int 3
23E3D6B int 3
23E3D6C int 3
23E3D6D int 3
23E3D6E int 3
23E3D6F int 3
23E3D70 sub rsp,28h
23E3D74 cmp byte ptr [724E193h],0
23E3D7B jne short 00000000023E3DB4h
23E3D7D lea rcx,[6E49708h]
23E3D84 call 00000000007631B0h
23E3D89 lea rcx,[6F05EE8h]
23E3D90 call 00000000007631B0h
23E3D95 lea rcx,[6F25960h]
23E3D9C call 00000000007631B0h
23E3DA1 lea rcx,[6EFF848h]
23E3DA8 call 00000000007631B0h
23E3DAD mov byte ptr [724E193h],1
23E3DB4 xor edx,edx
23E3DB6 mov [rsp+20h],rbx
23E3DBB mov ecx,1EFEh
23E3DC0 call 00000000028468F0h
23E3DC5 test al,al
23E3DC7 jne near ptr 00000000023E3E95h
23E3DCD mov rax,[6F05EE8h]
23E3DD4 cmp dword ptr [rax+0E0h],0
23E3DDB jne short 00000000023E3DECh
23E3DDD mov rcx,rax
23E3DE0 call 00000000006E3490h
23E3DE5 mov rax,[6F05EE8h]
23E3DEC mov rax,[rax+0B8h]
23E3DF3 cmp dword ptr [rax],0
23E3DF6 jle short 00000000023E3E63h
23E3DF8 mov rcx,[6F25960h]
23E3DFF call 00000000036F7D10h
23E3E04 mov rdx,[6F05EE8h]
23E3E0B mov rbx,rax
23E3E0E cmp dword ptr [rdx+0E0h],0
23E3E15 jne short 00000000023E3E26h
23E3E17 mov rcx,rdx
23E3E1A call 00000000006E3490h
23E3E1F mov rdx,[6F05EE8h]
23E3E26 test rbx,rbx
23E3E29 je near ptr 00000000023E3EB9h
23E3E2F mov rdx,[rdx+0B8h]
23E3E36 xor r8d,r8d
23E3E39 mov rcx,rbx
23E3E3C mov edx,[rdx]
23E3E3E call 00000000020850B0h
23E3E43 mov rax,[6F05EE8h]
23E3E4A mov rcx,[rax+0B8h]
23E3E51 mov al,1
23E3E53 mov dword ptr [rcx],0FFFFFFFFh
23E3E59 mov rbx,[rsp+20h]
23E3E5E add rsp,28h
23E3E62 ret
23E3E63 mov rcx,[6E49708h]
23E3E6A cmp dword ptr [rcx+0E0h],0
23E3E71 jne short 00000000023E3E78h
23E3E73 call 00000000006E3490h
23E3E78 mov rdx,[6EFF848h]
23E3E7F xor r8d,r8d
23E3E82 mov cl,10h
23E3E84 call 0000000001DB50D0h
23E3E89 xor al,al
23E3E8B mov rbx,[rsp+20h]
23E3E90 add rsp,28h
23E3E94 ret
23E3E95 xor edx,edx
23E3E97 mov ecx,1EFEh
23E3E9C call 00000000028467E0h
23E3EA1 test rax,rax
23E3EA4 je short 00000000023E3EB9h
23E3EA6 xor edx,edx
23E3EA8 mov rcx,rax
23E3EAB mov rbx,[rsp+20h]
23E3EB0 add rsp,28h
23E3EB4 jmp near ptr 00000000012F8520h
23E3EB9 call 0000000000763330h
23E3EBE int 3
23E3EBF int 3
23E3EC0 mov [rsp+8],rbx
23E3EC5 push rdi
23E3EC6 sub rsp,30h
23E3ECA cmp byte ptr [724E174h],0
23E3ED1 movzx edi,dl
23E3ED4 mov rbx,rcx
23E3ED7 jne short 00000000023E3F1Ch
23E3ED9 lea rcx,[6F18570h]
23E3EE0 call 00000000007631B0h
23E3EE5 lea rcx,[6E49708h]
23E3EEC call 00000000007631B0h
23E3EF1 lea rcx,[6E083B8h]
23E3EF8 call 00000000007631B0h
23E3EFD lea rcx,[6DE3EB0h]
23E3F04 call 00000000007631B0h
23E3F09 lea rcx,[6EC6230h]
23E3F10 call 00000000007631B0h
23E3F15 mov byte ptr [724E174h],1
23E3F1C xor eax,eax
23E3F1E xor edx,edx
23E3F20 mov ecx,1EC2h
23E3F25 mov [rsp+20h],rax
23E3F2A mov [rsp+58h],eax
23E3F2E call 00000000028468F0h
23E3F33 test al,al
23E3F35 jne near ptr 00000000023E400Bh
23E3F3B mov rcx,[6DE3EB0h]
23E3F42 cmp dword ptr [rcx+0E0h],0
23E3F49 jne short 00000000023E3F50h
23E3F4B call 00000000006E3490h
23E3F50 xor r9d,r9d
23E3F53 lea r8,[rsp+20h]
23E3F58 lea rdx,[rsp+58h]
23E3F5D mov rcx,rbx
23E3F60 call 00000000023BA9D0h ; FindNearestBuilding
23E3F65 test al,al
23E3F67 je short 00000000023E3FD3h
23E3F69 mov rax,[rsp+20h]
23E3F6E test rax,rax
23E3F71 je near ptr 00000000023E4039h
23E3F77 mov rcx,[rax+30h]
23E3F7B test rcx,rcx
23E3F7E je near ptr 00000000023E4039h
23E3F84 xor edx,edx
23E3F86 call 000000000270EFA0h
23E3F8B test rax,rax
23E3F8E je near ptr 00000000023E4039h
23E3F94 mov rcx,[rax+0D0h]
23E3F9B test rcx,rcx
23E3F9E je near ptr 00000000023E4039h
23E3FA4 mov rdx,[6E083B8h]
23E3FAB call 0000000002CE3AF0h
23E3FB0 test rax,rax
23E3FB3 je near ptr 00000000023E4039h
23E3FB9 xor r8d,r8d
23E3FBC movzx edx,dil
23E3FC0 mov rcx,rax
23E3FC3 call 0000000002336D50h
23E3FC8 mov rbx,[rsp+40h]
23E3FCD add rsp,30h
23E3FD1 pop rdi
23E3FD2 ret
23E3FD3 mov rcx,[6E49708h]
23E3FDA cmp dword ptr [rcx+0E0h],0
23E3FE1 jne short 00000000023E3FE8h
23E3FE3 call 00000000006E3490h
23E3FE8 mov r9,[6F18570h]
23E3FEF mov r8,rbx
23E3FF2 mov rdx,[6EC6230h]
23E3FF9 mov cl,10h
23E3FFB call 0000000002C623F0h
23E4000 mov rbx,[rsp+40h]
23E4005 add rsp,30h
23E4009 pop rdi
23E400A ret
23E400B xor edx,edx
23E400D mov ecx,1EC2h
23E4012 call 00000000028467E0h
23E4017 test rax,rax
23E401A je short 00000000023E4039h
23E401C xor r9d,r9d
23E401F movzx r8d,dil
23E4023 mov rdx,rbx
23E4026 mov rcx,rax
23E4029 call 00000000012F88D0h
23E402E mov rbx,[rsp+40h]
23E4033 add rsp,30h
23E4037 pop rdi
23E4038 ret
23E4039 call 0000000000763330h
23E403E int 3
23E403F int 3
23E4040 push rbx
23E4042 sub rsp,20h
23E4046 cmp byte ptr [724E175h],0
23E404D mov rbx,rcx
23E4050 jne short 00000000023E4071h
23E4052 lea rcx,[6ED88F8h]
23E4059 call 00000000007631B0h
23E405E lea rcx,[6EBB288h]
23E4065 call 00000000007631B0h
23E406A mov byte ptr [724E175h],1
23E4071 xor edx,edx
23E4073 mov ecx,1EC3h
23E4078 call 00000000028468F0h
23E407D test al,al
23E407F jne short 00000000023E409Ch
23E4081 mov r8,[6ED88F8h]
23E4088 mov rdx,rbx
23E408B mov rcx,[6EBB288h]
23E4092 add rsp,20h
23E4096 pop rbx
23E4097 jmp near ptr 0000000002CC2690h
23E409C xor edx,edx
23E409E mov ecx,1EC3h
23E40A3 call 00000000028467E0h
23E40A8 test rax,rax
23E40AB je short 00000000023E40C0h
23E40AD xor r8d,r8d
23E40B0 mov rdx,rbx
23E40B3 mov rcx,rax
23E40B6 add rsp,20h
23E40BA pop rbx
23E40BB jmp near ptr 00000000012EFA00h
23E40C0 call 0000000000763330h
23E40C5 int 3
23E40C6 int 3
23E40C7 int 3
23E40C8 int 3
23E40C9 int 3
23E40CA int 3
23E40CB int 3
23E40CC int 3
23E40CD int 3
23E40CE int 3
23E40CF int 3
23E40D0 push rbx
23E40D2 sub rsp,20h
23E40D6 cmp byte ptr [724E176h],0
23E40DD movzx ebx,cl
23E40E0 jne short 00000000023E4101h
23E40E2 lea rcx,[6ED66C8h]
23E40E9 call 00000000007631B0h
23E40EE lea rcx,[6EBB4D0h]
23E40F5 call 00000000007631B0h
23E40FA mov byte ptr [724E176h],1
23E4101 xor edx,edx
23E4103 mov ecx,1EC4h
23E4108 call 00000000028468F0h
23E410D test al,al
23E410F jne short 00000000023E412Ch
23E4111 mov r8,[6ED66C8h]
23E4118 movzx edx,bl
23E411B mov rcx,[6EBB4D0h]
23E4122 add rsp,20h
23E4126 pop rbx
23E4127 jmp near ptr 0000000002CBECB0h
23E412C xor edx,edx
23E412E mov ecx,1EC4h
23E4133 call 00000000028467E0h
23E4138 test rax,rax
23E413B je short 00000000023E4150h
23E413D xor r8d,r8d
23E4140 movzx edx,bl
23E4143 mov rcx,rax
23E4146 add rsp,20h
23E414A pop rbx
23E414B jmp near ptr 0000000001DA1700h
23E4150 call 0000000000763330h
23E4155 int 3
23E4156 int 3
23E4157 int 3
23E4158 int 3
23E4159 int 3
23E415A int 3
23E415B int 3
23E415C int 3
23E415D int 3
23E415E int 3
23E415F int 3
23E4160 push rbx
23E4162 sub rsp,20h
23E4166 cmp byte ptr [724E177h],0
23E416D movzx ebx,cl
23E4170 jne short 00000000023E4191h
23E4172 lea rcx,[6ED66C8h]
23E4179 call 00000000007631B0h
23E417E lea rcx,[6EBB718h]
23E4185 call 00000000007631B0h
23E418A mov byte ptr [724E177h],1
23E4191 xor edx,edx
23E4193 mov ecx,1EC5h
23E4198 call 00000000028468F0h
23E419D test al,al
23E419F jne short 00000000023E41BCh
23E41A1 mov r8,[6ED66C8h]
23E41A8 movzx edx,bl
23E41AB mov rcx,[6EBB718h]
23E41B2 add rsp,20h
23E41B6 pop rbx
23E41B7 jmp near ptr 0000000002CBECB0h
23E41BC xor edx,edx
23E41BE mov ecx,1EC5h
23E41C3 call 00000000028467E0h
23E41C8 test rax,rax
23E41CB je short 00000000023E41E0h
23E41CD xor r8d,r8d
23E41D0 movzx edx,bl
23E41D3 mov rcx,rax
23E41D6 add rsp,20h
23E41DA pop rbx
23E41DB jmp near ptr 0000000001DA1700h
23E41E0 call 0000000000763330h
23E41E5 int 3
23E41E6 int 3
23E41E7 int 3
23E41E8 int 3
23E41E9 int 3
23E41EA int 3
23E41EB int 3
23E41EC int 3
23E41ED int 3
23E41EE int 3
23E41EF int 3
23E41F0 push rbx
23E41F2 sub rsp,20h
23E41F6 cmp byte ptr [724E178h],0
23E41FD movzx ebx,cl
23E4200 jne short 00000000023E4221h
23E4202 lea rcx,[6ED66C8h]
23E4209 call 00000000007631B0h
23E420E lea rcx,[6EBB960h]
23E4215 call 00000000007631B0h
23E421A mov byte ptr [724E178h],1
23E4221 xor edx,edx
23E4223 mov ecx,1EC6h
23E4228 call 00000000028468F0h
23E422D test al,al
23E422F jne short 00000000023E424Ch
23E4231 mov r8,[6ED66C8h]
23E4238 movzx edx,bl
23E423B mov rcx,[6EBB960h]
23E4242 add rsp,20h
23E4246 pop rbx
23E4247 jmp near ptr 0000000002CBECB0h
23E424C xor edx,edx
23E424E mov ecx,1EC6h
23E4253 call 00000000028467E0h
23E4258 test rax,rax
23E425B je short 00000000023E4270h
23E425D xor r8d,r8d
23E4260 movzx edx,bl
23E4263 mov rcx,rax
23E4266 add rsp,20h
23E426A pop rbx
23E426B jmp near ptr 0000000001DA1700h
23E4270 call 0000000000763330h
23E4275 int 3
23E4276 int 3
23E4277 int 3
23E4278 int 3
23E4279 int 3
23E427A int 3
23E427B int 3
23E427C int 3
23E427D int 3
23E427E int 3
23E427F int 3
23E4280 mov [rsp+8],rbx
23E4285 push rdi
23E4286 sub rsp,20h
23E428A mov ebx,edx
23E428C mov rdi,rcx
23E428F xor edx,edx
23E4291 mov ecx,1EC7h
23E4296 call 00000000028468F0h
23E429B test al,al
23E429D je short 00000000023E42C1h
23E429F xor edx,edx
23E42A1 mov ecx,1EC7h
23E42A6 call 00000000028467E0h
23E42AB test rax,rax
23E42AE je short 00000000023E42CCh
23E42B0 xor r9d,r9d
23E42B3 mov r8d,ebx
23E42B6 mov rdx,rdi
23E42B9 mov rcx,rax
23E42BC call 00000000012F14F0h
23E42C1 mov rbx,[rsp+30h]
23E42C6 add rsp,20h
23E42CA pop rdi
23E42CB ret
23E42CC call 0000000000763330h
23E42D1 int 3
23E42D2 int 3
23E42D3 int 3
23E42D4 int 3
23E42D5 int 3
23E42D6 int 3
23E42D7 int 3
23E42D8 int 3
23E42D9 int 3
23E42DA int 3
23E42DB int 3
23E42DC int 3
23E42DD int 3
23E42DE int 3
23E42DF int 3
23E42E0 push rbx
23E42E2 sub rsp,20h
23E42E6 cmp byte ptr [724E179h],0
23E42ED mov rbx,rcx
23E42F0 jne short 00000000023E4311h
23E42F2 lea rcx,[6ED88F8h]
23E42F9 call 00000000007631B0h
23E42FE lea rcx,[6EBABB0h]
23E4305 call 00000000007631B0h
23E430A mov byte ptr [724E179h],1
23E4311 xor edx,edx
23E4313 mov ecx,1EC8h
23E4318 call 00000000028468F0h
23E431D test al,al
23E431F jne short 00000000023E433Ch
23E4321 mov r8,[6ED88F8h]
23E4328 mov rdx,rbx
23E432B mov rcx,[6EBABB0h]
23E4332 add rsp,20h
23E4336 pop rbx
23E4337 jmp near ptr 0000000002CC2690h
23E433C xor edx,edx
23E433E mov ecx,1EC8h
23E4343 call 00000000028467E0h
23E4348 test rax,rax
23E434B je short 00000000023E4360h
23E434D xor r8d,r8d
23E4350 mov rdx,rbx
23E4353 mov rcx,rax
23E4356 add rsp,20h
23E435A pop rbx
23E435B jmp near ptr 00000000012EFA00h
23E4360 call 0000000000763330h
23E4365 int 3
23E4366 int 3
23E4367 int 3
23E4368 int 3
23E4369 int 3
23E436A int 3
23E436B int 3
23E436C int 3
23E436D int 3
23E436E int 3
23E436F int 3
23E4370 push rbx
23E4372 sub rsp,20h
23E4376 cmp byte ptr [724E172h],0
23E437D mov ebx,ecx
23E437F jne short 00000000023E4394h
23E4381 lea rcx,[6F07A48h]
23E4388 call 00000000007631B0h
23E438D mov byte ptr [724E172h],1
23E4394 xor edx,edx
23E4396 mov qword ptr [rsp+40h],0
23E439F mov ecx,89Dh
23E43A4 call 00000000028468F0h
23E43A9 test al,al
23E43AB jne near ptr 00000000023E4472h
23E43B1 mov rcx,[6F07A48h]
23E43B8 cmp dword ptr [rcx+0E0h],0
23E43BF jne short 00000000023E43C6h
23E43C1 call 00000000006E3490h
23E43C6 xor ecx,ecx
23E43C8 call 000000000284C320h ; get_effectManager
23E43CD test rax,rax
23E43D0 je near ptr 00000000023E446Ah
23E43D6 mov rcx,[6F07A48h]
23E43DD cmp dword ptr [rcx+0E0h],0
23E43E4 jne short 00000000023E43EBh
23E43E6 call 00000000006E3490h
23E43EB xor ecx,ecx
23E43ED call 000000000284C320h ; get_effectManager
23E43F2 test rax,rax
23E43F5 je near ptr 00000000023E4496h
23E43FB xor r9d,r9d
23E43FE xor r8d,r8d
23E4401 mov edx,ebx
23E4403 mov rcx,rax
23E4406 call 00000000022DD5B0h
23E440B test al,al
23E440D jne short 00000000023E4462h
23E440F mov rcx,[6F07A48h]
23E4416 cmp dword ptr [rcx+0E0h],0
23E441D jne short 00000000023E4424h
23E441F call 00000000006E3490h
23E4424 xor ecx,ecx
23E4426 call 000000000284C320h ; get_effectManager
23E442B test rax,rax
23E442E je short 00000000023E4496h
23E4430 xor r9d,r9d
23E4433 lea r8,[rsp+40h]
23E4438 mov edx,ebx
23E443A mov rcx,rax
23E443D call 00000000022E0800h
23E4442 test al,al
23E4444 je short 00000000023E446Ah
23E4446 mov rcx,[rsp+40h]
23E444B test rcx,rcx
23E444E je short 00000000023E4496h
23E4450 mov rax,[rcx]
23E4453 xor edx,edx
23E4455 mov r8,[rax+2F0h]
23E445C call qword ptr [rax+2E8h]
23E4462 mov al,1
23E4464 add rsp,20h
23E4468 pop rbx
23E4469 ret
23E446A xor al,al
23E446C add rsp,20h
23E4470 pop rbx
23E4471 ret
23E4472 xor edx,edx
23E4474 mov ecx,89Dh
23E4479 call 00000000028467E0h
23E447E test rax,rax
23E4481 je short 00000000023E4496h
23E4483 xor r8d,r8d
23E4486 mov edx,ebx
23E4488 mov rcx,rax
23E448B call 00000000012F94D0h
23E4490 add rsp,20h
23E4494 pop rbx
23E4495 ret
23E4496 call 0000000000763330h
23E449B int 3
23E449C int 3
23E449D int 3
23E449E int 3
23E449F int 3
23E44A0 mov [rsp+8],rbx
23E44A5 push rdi
23E44A6 sub rsp,20h
23E44AA cmp byte ptr [724E173h],0
23E44B1 movzx ebx,dl
23E44B4 mov edi,ecx
23E44B6 jne short 00000000023E44CBh
23E44B8 lea rcx,[6F07A48h]
23E44BF call 00000000007631B0h
23E44C4 mov byte ptr [724E173h],1
23E44CB xor edx,edx
23E44CD mov ecx,1EB6h
23E44D2 call 00000000028468F0h
23E44D7 test al,al
23E44D9 jne short 00000000023E4543h
23E44DB mov rcx,[6F07A48h]
23E44E2 cmp dword ptr [rcx+0E0h],0
23E44E9 jne short 00000000023E44F0h
23E44EB call 00000000006E3490h
23E44F0 xor ecx,ecx
23E44F2 call 000000000284C320h ; get_effectManager
23E44F7 test rax,rax
23E44FA jne short 00000000023E4507h
23E44FC mov rbx,[rsp+30h]
23E4501 add rsp,20h
23E4505 pop rdi
23E4506 ret
23E4507 mov rcx,[6F07A48h]
23E450E cmp dword ptr [rcx+0E0h],0
23E4515 jne short 00000000023E451Ch
23E4517 call 00000000006E3490h
23E451C xor ecx,ecx
23E451E call 000000000284C320h ; get_effectManager
23E4523 test rax,rax
23E4526 je short 00000000023E456Fh
23E4528 xor r9d,r9d
23E452B movzx r8d,bl
23E452F mov edx,edi
23E4531 mov rcx,rax
23E4534 mov rbx,[rsp+30h]
23E4539 add rsp,20h
23E453D pop rdi
23E453E jmp near ptr 00000000022DD5B0h
23E4543 xor edx,edx
23E4545 mov ecx,1EB6h
23E454A call 00000000028467E0h
23E454F test rax,rax
23E4552 je short 00000000023E456Fh
23E4554 xor r9d,r9d
23E4557 movzx r8d,bl
23E455B mov edx,edi
23E455D mov rcx,rax
23E4560 mov rbx,[rsp+30h]
23E4565 add rsp,20h
23E4569 pop rdi
23E456A jmp near ptr 00000000027C7B60h
23E456F call 0000000000763330h
23E4574 int 3
23E4575 int 3
23E4576 int 3
23E4577 int 3
23E4578 int 3
23E4579 int 3
23E457A int 3
23E457B int 3
23E457C int 3
23E457D int 3
23E457E int 3
23E457F int 3
23E4580 push rbx
23E4582 sub rsp,20h
23E4586 cmp byte ptr [724E17Ah],0
23E458D mov rbx,rcx
23E4590 jne short 00000000023E45B1h
23E4592 lea rcx,[6ED88F8h]
23E4599 call 00000000007631B0h
23E459E lea rcx,[6EC2250h]
23E45A5 call 00000000007631B0h
23E45AA mov byte ptr [724E17Ah],1
23E45B1 xor edx,edx
23E45B3 mov ecx,1EC9h
23E45B8 call 00000000028468F0h
23E45BD test al,al
23E45BF jne short 00000000023E45DCh
23E45C1 mov r8,[6ED88F8h]
23E45C8 mov rdx,rbx
23E45CB mov rcx,[6EC2250h]
23E45D2 add rsp,20h
23E45D6 pop rbx
23E45D7 jmp near ptr 0000000002CC2690h
23E45DC xor edx,edx
23E45DE mov ecx,1EC9h
23E45E3 call 00000000028467E0h
23E45E8 test rax,rax
23E45EB je short 00000000023E4600h
23E45ED xor r8d,r8d
23E45F0 mov rdx,rbx
23E45F3 mov rcx,rax
23E45F6 add rsp,20h
23E45FA pop rbx
23E45FB jmp near ptr 00000000012EFA00h
23E4600 call 0000000000763330h
23E4605 int 3
23E4606 int 3
23E4607 int 3
23E4608 int 3
23E4609 int 3
23E460A int 3
23E460B int 3
23E460C int 3
23E460D int 3
23E460E int 3
23E460F int 3
23E4610 sub rsp,28h
23E4614 cmp byte ptr [724E186h],0
23E461B jne short 00000000023E4630h
23E461D lea rcx,[6E15C90h]
23E4624 call 00000000007631B0h
23E4629 mov byte ptr [724E186h],1
23E4630 xor edx,edx
23E4632 mov ecx,1EDFh
23E4637 call 00000000028468F0h
23E463C xor edx,edx
23E463E test al,al
23E4640 jne short 00000000023E4652h
23E4642 mov rcx,[6E15C90h]
23E4649 add rsp,28h
23E464D jmp near ptr 0000000001D97E50h
23E4652 mov ecx,1EDFh
23E4657 call 00000000028467E0h
23E465C test rax,rax
23E465F je short 00000000023E466Fh
23E4661 xor edx,edx
23E4663 mov rcx,rax
23E4666 add rsp,28h
23E466A jmp near ptr 00000000012F89B0h
23E466F call 0000000000763330h
23E4674 int 3
23E4675 int 3
23E4676 int 3
23E4677 int 3
23E4678 int 3
23E4679 int 3
23E467A int 3
23E467B int 3
23E467C int 3
23E467D int 3
23E467E int 3
23E467F int 3
23E4680 mov [rsp+8],rbx
23E4685 push rdi
23E4686 sub rsp,0A0h
23E468D mov rbx,rdx
23E4690 mov rdi,rcx
23E4693 xor edx,edx
23E4695 mov ecx,1EB7h
23E469A call 00000000028468F0h
23E469F test al,al
23E46A1 jne near ptr 00000000023E47EFh
23E46A7 xor r8d,r8d
23E46AA mov dl,1
23E46AC mov rcx,rdi
23E46AF call 0000000002708F90h ; GetEntity
23E46B4 xor r8d,r8d
23E46B7 mov dl,1
23E46B9 mov rcx,rbx
23E46BC mov rdi,rax
23E46BF call 0000000002708F90h ; GetEntity
23E46C4 mov rbx,rax
23E46C7 test rdi,rdi
23E46CA je near ptr 00000000023E47DBh
23E46D0 test rax,rax
23E46D3 je near ptr 00000000023E47DBh
23E46D9 movaps [rsp+90h],xmm6
23E46E1 lea rcx,[rsp+30h]
23E46E6 movaps [rsp+80h],xmm7
23E46EE xor r8d,r8d
23E46F1 mov rdx,rdi
23E46F4 movaps [rsp+70h],xmm8
23E46FA call 000000000270F320h
23E46FF xor r8d,r8d
23E4702 lea rcx,[rsp+50h]
23E4707 mov rdx,rbx
23E470A movsd xmm0,qword ptr [rax]
23E470E mov edi,[rax+8]
23E4711 movsd qword ptr [rsp+20h],xmm0
23E4717 call 000000000270F320h
23E471C cmp byte ptr [7242E16h],0
23E4723 movsd xmm0,qword ptr [rax]
23E4727 mov ebx,[rax+8]
23E472A movsd qword ptr [rsp+30h],xmm0
23E4730 jne short 00000000023E4745h
23E4732 lea rcx,[6E9CDB0h]
23E4739 call 00000000007631B0h
23E473E mov byte ptr [7242E16h],1
23E4745 mov rcx,[6E9CDB0h]
23E474C movss xmm7,dword ptr [rsp+20h]
23E4752 movss xmm6,dword ptr [rsp+24h]
23E4758 subss xmm7,dword ptr [rsp+30h]
23E475E cmp dword ptr [rcx+0E0h],0
23E4765 subss xmm6,dword ptr [rsp+34h]
23E476B movd xmm8,edi
23E4770 movd xmm0,ebx
23E4774 subss xmm8,xmm0
23E4779 jne short 00000000023E4780h
23E477B call 00000000006E3490h
23E4780 mulss xmm6,xmm6
23E4784 xorps xmm0,xmm0
23E4787 mulss xmm7,xmm7
23E478B mulss xmm8,xmm8
23E4790 addss xmm6,xmm7
23E4794 movaps xmm7,[rsp+80h]
23E479C addss xmm6,xmm8
23E47A1 movaps xmm8,[rsp+70h]
23E47A7 cvtps2pd xmm1,xmm6
23E47AA movaps xmm6,[rsp+90h]
23E47B2 ucomisd xmm0,xmm1
23E47B6 ja short 00000000023E47BEh
23E47B8 sqrtpd xmm0,xmm1
23E47BC jmp short 00000000023E47C6h
23E47BE movaps xmm0,xmm1
23E47C1 call 000000000079BCF8h
23E47C6 cvtsd2ss xmm0,xmm0
23E47CA mov rbx,[rsp+0B0h]
23E47D2 add rsp,0A0h
23E47D9 pop rdi
23E47DA ret
23E47DB xorps xmm0,xmm0
23E47DE mov rbx,[rsp+0B0h]
23E47E6 add rsp,0A0h
23E47ED pop rdi
23E47EE ret
23E47EF xor edx,edx
23E47F1 mov ecx,1EB7h
23E47F6 call 00000000028467E0h
23E47FB test rax,rax
23E47FE je short 00000000023E484Ch
23E4800 movups xmm0,[rbx]
23E4803 lea r8,[rsp+50h]
23E4808 xor r9d,r9d
23E480B movsd xmm1,qword ptr [rbx+10h]
23E4810 lea rdx,[rsp+30h]
23E4815 movaps [rsp+50h],xmm0
23E481A mov rcx,rax
23E481D movups xmm0,[rdi]
23E4820 movsd qword ptr [rsp+60h],xmm1
23E4826 movsd xmm1,qword ptr [rdi+10h]
23E482B movaps [rsp+30h],xmm0
23E4830 movsd qword ptr [rsp+40h],xmm1
23E4836 call 00000000027C7C50h
23E483B mov rbx,[rsp+0B0h]
23E4843 add rsp,0A0h
23E484A pop rdi
23E484B ret
23E484C call 0000000000763330h
23E4851 int 3
23E4852 int 3
23E4853 int 3
23E4854 int 3
23E4855 int 3
23E4856 int 3
23E4857 int 3
23E4858 int 3
23E4859 int 3
23E485A int 3
23E485B int 3
23E485C int 3
23E485D int 3
23E485E int 3
23E485F int 3
23E4860 mov [rsp+8],rbx
23E4865 push rdi
23E4866 sub rsp,50h
23E486A mov rdi,rdx
23E486D mov rbx,rcx
23E4870 xor edx,edx
23E4872 mov ecx,1EB8h
23E4877 call 00000000028468F0h
23E487C test al,al
23E487E jne short 00000000023E48B7h
23E4880 xor r8d,r8d
23E4883 mov dl,1
23E4885 mov rcx,rdi
23E4888 call 0000000002708F90h ; GetEntity
23E488D test rax,rax
23E4890 jne short 00000000023E489Fh
23E4892 mov [rsp+20h],rax
23E4897 movsd xmm0,qword ptr [rsp+20h]
23E489D jmp short 00000000023E48F7h
23E489F mov rdx,[rax+78h]
23E48A3 test rdx,rdx
23E48A6 je short 00000000023E490Ch
23E48A8 xor r8d,r8d
23E48AB lea rcx,[rsp+20h]
23E48B0 call 00000000026D0890h ; get_eulerAngles
23E48B5 jmp short 00000000023E48F0h
23E48B7 xor edx,edx
23E48B9 mov ecx,1EB8h
23E48BE call 00000000028467E0h
23E48C3 test rax,rax
23E48C6 je short 00000000023E490Ch
23E48C8 movups xmm0,[rdi]
23E48CB lea r8,[rsp+30h]
23E48D0 xor r9d,r9d
23E48D3 movsd xmm1,qword ptr [rdi+10h]
23E48D8 lea rcx,[rsp+20h]
23E48DD mov rdx,rax
23E48E0 movaps [rsp+30h],xmm0
23E48E5 movsd qword ptr [rsp+40h],xmm1
23E48EB call 00000000027C7DA0h
23E48F0 movsd xmm0,qword ptr [rax]
23E48F4 mov eax,[rax+8]
23E48F7 movsd qword ptr [rbx],xmm0
23E48FB mov [rbx+8],eax
23E48FE mov rax,rbx
23E4901 mov rbx,[rsp+60h]
23E4906 add rsp,50h
23E490A pop rdi
23E490B ret
23E490C call 0000000000763330h
23E4911 int 3
23E4912 int 3
23E4913 int 3
23E4914 int 3
23E4915 int 3
23E4916 int 3
23E4917 int 3
23E4918 int 3
23E4919 int 3
23E491A int 3
23E491B int 3
23E491C int 3
23E491D int 3
23E491E int 3
23E491F int 3
23E4920 mov [rsp+8],rbx
23E4925 push rdi
23E4926 sub rsp,50h
23E492A mov rdi,rdx
23E492D mov rbx,rcx
23E4930 xor edx,edx
23E4932 mov ecx,1EB9h
23E4937 call 00000000028468F0h
23E493C test al,al
23E493E jne short 00000000023E49A2h
23E4940 xor r8d,r8d
23E4943 mov dl,1
23E4945 mov rcx,rdi
23E4948 call 0000000002708F90h ; GetEntity
23E494D test rax,rax
23E4950 je short 00000000023E4982h
23E4952 mov rax,[rax+78h]
23E4956 test rax,rax
23E4959 je near ptr 00000000023E49F7h
23E495F movsd xmm0,qword ptr [rax+0F8h]
23E4967 mov eax,[rax+100h]
23E496D movsd qword ptr [rbx],xmm0
23E4971 mov [rbx+8],eax
23E4974 mov rax,rbx
23E4977 mov rbx,[rsp+60h]
23E497C add rsp,50h
23E4980 pop rdi
23E4981 ret
23E4982 mov [rsp+20h],rax
23E4987 movsd xmm0,qword ptr [rsp+20h]
23E498D movsd qword ptr [rbx],xmm0
23E4991 mov [rbx+8],eax
23E4994 mov rax,rbx
23E4997 mov rbx,[rsp+60h]
23E499C add rsp,50h
23E49A0 pop rdi
23E49A1 ret
23E49A2 xor edx,edx
23E49A4 mov ecx,1EB9h
23E49A9 call 00000000028467E0h
23E49AE test rax,rax
23E49B1 je short 00000000023E49F7h
23E49B3 movups xmm0,[rdi]
23E49B6 lea r8,[rsp+30h]
23E49BB xor r9d,r9d
23E49BE movsd xmm1,qword ptr [rdi+10h]
23E49C3 lea rcx,[rsp+20h]
23E49C8 mov rdx,rax
23E49CB movaps [rsp+30h],xmm0
23E49D0 movsd qword ptr [rsp+40h],xmm1
23E49D6 call 00000000027C7DA0h
23E49DB movsd xmm0,qword ptr [rax]
23E49DF mov eax,[rax+8]
23E49E2 movsd qword ptr [rbx],xmm0
23E49E6 mov [rbx+8],eax
23E49E9 mov rax,rbx
23E49EC mov rbx,[rsp+60h]
23E49F1 add rsp,50h
23E49F5 pop rdi
23E49F6 ret
23E49F7 call 0000000000763330h
23E49FC int 3
23E49FD int 3
23E49FE int 3
23E49FF int 3
23E4A00 mov [rsp+8],rbx
23E4A05 push rdi
23E4A06 sub rsp,50h
23E4A0A mov rdi,rdx
23E4A0D mov rbx,rcx
23E4A10 xor edx,edx
23E4A12 mov ecx,1EBAh
23E4A17 call 00000000028468F0h
23E4A1C test al,al
23E4A1E jne short 00000000023E4A6Fh
23E4A20 xor r8d,r8d
23E4A23 mov dl,1
23E4A25 mov rcx,rdi
23E4A28 call 0000000002708F90h ; GetEntity
23E4A2D test rax,rax
23E4A30 jne short 00000000023E4A5Dh
23E4A32 cmp [723BAE5h],al
23E4A38 jne short 00000000023E4A4Dh
23E4A3A lea rcx,[6F06500h]
23E4A41 call 00000000007631B0h
23E4A46 mov byte ptr [723BAE5h],1
23E4A4D mov rax,[6F06500h]
23E4A54 mov rax,[rax+0B8h]
23E4A5B jmp short 00000000023E4AA8h
23E4A5D xor r8d,r8d
23E4A60 lea rcx,[rsp+20h]
23E4A65 mov rdx,rax
23E4A68 call 000000000270F320h
23E4A6D jmp short 00000000023E4AA8h
23E4A6F xor edx,edx
23E4A71 mov ecx,1EBAh
23E4A76 call 00000000028467E0h
23E4A7B test rax,rax
23E4A7E je short 00000000023E4AC4h
23E4A80 movups xmm0,[rdi]
23E4A83 lea r8,[rsp+30h]
23E4A88 xor r9d,r9d
23E4A8B movsd xmm1,qword ptr [rdi+10h]
23E4A90 lea rcx,[rsp+20h]
23E4A95 mov rdx,rax
23E4A98 movaps [rsp+30h],xmm0
23E4A9D movsd qword ptr [rsp+40h],xmm1
23E4AA3 call 00000000027C7DA0h
23E4AA8 movsd xmm0,qword ptr [rax]
23E4AAC mov eax,[rax+8]
23E4AAF movsd qword ptr [rbx],xmm0
23E4AB3 mov [rbx+8],eax
23E4AB6 mov rax,rbx
23E4AB9 mov rbx,[rsp+60h]
23E4ABE add rsp,50h
23E4AC2 pop rdi
23E4AC3 ret
23E4AC4 call 0000000000763330h
23E4AC9 int 3
23E4ACA int 3
23E4ACB int 3
23E4ACC int 3
23E4ACD int 3
23E4ACE int 3
23E4ACF int 3
23E4AD0 mov [rsp+8],rbx
23E4AD5 push rdi
23E4AD6 sub rsp,50h
23E4ADA mov rdi,rdx
23E4ADD mov rbx,rcx
23E4AE0 xor edx,edx
23E4AE2 mov ecx,1EBBh
23E4AE7 call 00000000028468F0h
23E4AEC test al,al
23E4AEE jne short 00000000023E4B3Fh
23E4AF0 xor r8d,r8d
23E4AF3 mov dl,1
23E4AF5 mov rcx,rdi
23E4AF8 call 0000000002708F90h ; GetEntity
23E4AFD test rax,rax
23E4B00 jne short 00000000023E4B2Dh
23E4B02 cmp [723BAE5h],al
23E4B08 jne short 00000000023E4B1Dh
23E4B0A lea rcx,[6F06500h]
23E4B11 call 00000000007631B0h
23E4B16 mov byte ptr [723BAE5h],1
23E4B1D mov rax,[6F06500h]
23E4B24 mov rax,[rax+0B8h]
23E4B2B jmp short 00000000023E4B78h
23E4B2D xor r8d,r8d
23E4B30 lea rcx,[rsp+20h]
23E4B35 mov rdx,rax
23E4B38 call 000000000270F5A0h
23E4B3D jmp short 00000000023E4B78h
23E4B3F xor edx,edx
23E4B41 mov ecx,1EBBh
23E4B46 call 00000000028467E0h
23E4B4B test rax,rax
23E4B4E je short 00000000023E4B94h
23E4B50 movups xmm0,[rdi]
23E4B53 lea r8,[rsp+30h]
23E4B58 xor r9d,r9d
23E4B5B movsd xmm1,qword ptr [rdi+10h]
23E4B60 lea rcx,[rsp+20h]
23E4B65 mov rdx,rax
23E4B68 movaps [rsp+30h],xmm0
23E4B6D movsd qword ptr [rsp+40h],xmm1
23E4B73 call 00000000027C7DA0h
23E4B78 movsd xmm0,qword ptr [rax]
23E4B7C mov eax,[rax+8]
23E4B7F movsd qword ptr [rbx],xmm0
23E4B83 mov [rbx+8],eax
23E4B86 mov rax,rbx
23E4B89 mov rbx,[rsp+60h]
23E4B8E add rsp,50h
23E4B92 pop rdi
23E4B93 ret
23E4B94 call 0000000000763330h
23E4B99 int 3
23E4B9A int 3
23E4B9B int 3
23E4B9C int 3
23E4B9D int 3
23E4B9E int 3
23E4B9F int 3
23E4BA0 push rbx
23E4BA2 sub rsp,0E0h
23E4BA9 cmp byte ptr [724E180h],0
23E4BB0 mov rbx,rcx
23E4BB3 jne short 00000000023E4BD4h
23E4BB5 lea rcx,[6ED1228h]
23E4BBC call 00000000007631B0h
23E4BC1 lea rcx,[6E9D0C0h]
23E4BC8 call 00000000007631B0h
23E4BCD mov byte ptr [724E180h],1
23E4BD4 xorps xmm1,xmm1
23E4BD7 xor eax,eax
23E4BD9 xorps xmm0,xmm0
23E4BDC mov [rsp+30h],rax
23E4BE1 xor edx,edx
23E4BE3 mov [rsp+80h],rax
23E4BEB mov ecx,1ED8h
23E4BF0 movups [rsp+20h],xmm0
23E4BF5 movups [rsp+40h],xmm1
23E4BFA movups [rsp+50h],xmm1
23E4BFF movups [rsp+60h],xmm1
23E4C04 movups [rsp+70h],xmm1
23E4C09 call 00000000028468F0h
23E4C0E test al,al
23E4C10 jne near ptr 00000000023E4CF8h
23E4C16 mov rcx,[6E9D0C0h]
23E4C1D cmp dword ptr [rcx+0E0h],0
23E4C24 jne short 00000000023E4C2Bh
23E4C26 call 00000000006E3490h
23E4C2B cmp byte ptr [724DA95h],0
23E4C32 jne short 00000000023E4C47h
23E4C34 lea rcx,[6E9D0C0h]
23E4C3B call 00000000007631B0h
23E4C40 mov byte ptr [724DA95h],1
23E4C47 mov rcx,[6E9D0C0h]
23E4C4E cmp dword ptr [rcx+0E0h],0
23E4C55 jne short 00000000023E4C5Ch
23E4C57 call 00000000006E3490h
23E4C5C mov rax,[6E9D0C0h]
23E4C63 mov rcx,[rax+0B8h]
23E4C6A mov rdx,[rcx+0D8h]
23E4C71 test rdx,rdx
23E4C74 je near ptr 00000000023E4D20h
23E4C7A xor r8d,r8d
23E4C7D lea rcx,[rsp+90h]
23E4C85 call 00000000020F60B0h
23E4C8A mov r9,[6ED1228h]
23E4C91 lea r8,[rsp+20h]
23E4C96 mov rdx,rbx
23E4C99 lea rcx,[rsp+40h]
23E4C9E movups xmm0,[rax]
23E4CA1 movaps [rsp+40h],xmm0
23E4CA6 movups xmm1,[rax+10h]
23E4CAA movaps [rsp+50h],xmm1
23E4CAF movups xmm0,[rax+20h]
23E4CB3 movaps [rsp+60h],xmm0
23E4CB8 movups xmm1,[rax+30h]
23E4CBC movaps [rsp+70h],xmm1
23E4CC1 movsd xmm0,qword ptr [rax+40h]
23E4CC6 movsd qword ptr [rsp+80h],xmm0
23E4CCF call 000000000365E120h
23E4CD4 test al,al
23E4CD6 je short 00000000023E4CEDh
23E4CD8 xor edx,edx
23E4CDA lea rcx,[rsp+20h]
23E4CDF call 00000000020F3CB0h
23E4CE4 add rsp,0E0h
23E4CEB pop rbx
23E4CEC ret
23E4CED xor eax,eax
23E4CEF add rsp,0E0h
23E4CF6 pop rbx
23E4CF7 ret
23E4CF8 xor edx,edx
23E4CFA mov ecx,1ED8h
23E4CFF call 00000000028467E0h
23E4D04 test rax,rax
23E4D07 je short 00000000023E4D20h
23E4D09 xor r8d,r8d
23E4D0C mov rdx,rbx
23E4D0F mov rcx,rax
23E4D12 call 0000000002825DA0h
23E4D17 add rsp,0E0h
23E4D1E pop rbx
23E4D1F ret
23E4D20 call 0000000000763330h
23E4D25 int 3
23E4D26 int 3
23E4D27 int 3
23E4D28 int 3
23E4D29 int 3
FUNCTION _Handle_ResetEntity 22A5EA0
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
22A6275 nop
22A6276 mov rdx,[6EF1C40h]
22A627D lea rcx,[rsp+28h]
22A6282 call 0000000003686110h
22A6287 jmp short 00000000022A62A4h
22A6289 mov rdx,[6EF1C40h]
22A6290 lea rcx,[rsp+28h]
22A6295 call 0000000003686110h
22A629A mov rcx,[rsp+38h]
22A629F test rcx,rcx
22A62A2 jne short 00000000022A631Fh
22A62A4 mov rcx,[6F07A48h]
22A62AB cmp dword ptr [rcx+0E0h],0
22A62B2 jne short 00000000022A62B9h
22A62B4 call 00000000006E3490h
22A62B9 xor ecx,ecx
22A62BB call 000000000284D2C0h ; get_world
22A62C0 test rax,rax
22A62C3 je short 00000000022A630Dh
22A62C5 mov rcx,[rax+68h]
22A62C9 test rcx,rcx
22A62CC je short 00000000022A630Dh
22A62CE xor edx,edx
22A62D0 call 00000000026900B0h
22A62D5 mov rbx,[rsp+60h]
22A62DA add rsp,50h
22A62DE pop rdi
22A62DF ret
22A62E0 xor edx,edx
22A62E2 mov ecx,1299h
22A62E7 call 00000000028467E0h
22A62EC test rax,rax
22A62EF je short 00000000022A630Dh
22A62F1 xor r9d,r9d
22A62F4 mov r8,rbx
22A62F7 mov rdx,rdi
22A62FA mov rcx,rax
22A62FD call 00000000012FB340h
22A6302 mov rbx,[rsp+60h]
22A6307 add rsp,50h
22A630B pop rdi
22A630C ret
22A630D call 0000000000763330h
22A6312 nop
22A6313 call 0000000000763330h
22A6318 nop
22A6319 call 0000000000763330h
22A631E nop
22A631F call 0000000000701080h
22A6324 int 3
22A6325 int 3
22A6326 int 3
22A6327 int 3
22A6328 int 3
22A6329 int 3
22A632A int 3
22A632B int 3
22A632C int 3
22A632D int 3
22A632E int 3
22A632F int 3
22A6330 mov [rsp+8],rbx
22A6335 push rdi
22A6336 sub rsp,20h
22A633A cmp byte ptr [724D980h],0
22A6341 mov rbx,rdx
22A6344 mov rdi,rcx
22A6347 jne short 00000000022A635Ch
22A6349 lea rcx,[6F07A48h]
22A6350 call 00000000007631B0h
22A6355 mov byte ptr [724D980h],1
22A635C xor edx,edx
22A635E mov ecx,12DCh
22A6363 call 00000000028468F0h
22A6368 test al,al
22A636A jne short 00000000022A63A5h
22A636C mov rcx,[6F07A48h]
22A6373 cmp dword ptr [rcx+0E0h],0
22A637A jne short 00000000022A6381h
22A637C call 00000000006E3490h
22A6381 xor ecx,ecx
22A6383 call 000000000284C060h ; get_collectionManager
22A6388 test rax,rax
22A638B je short 00000000022A63D1h
22A638D xor r8d,r8d
22A6390 mov rdx,rbx
22A6393 mov rcx,rax
22A6396 mov rbx,[rsp+30h]
22A639B add rsp,20h
22A639F pop rdi
22A63A0 jmp near ptr 00000000025D8BE0h
22A63A5 xor edx,edx
22A63A7 mov ecx,12DCh
22A63AC call 00000000028467E0h
22A63B1 test rax,rax
22A63B4 je short 00000000022A63D1h
22A63B6 xor r9d,r9d
22A63B9 mov r8,rbx
22A63BC mov rdx,rdi
22A63BF mov rcx,rax
22A63C2 mov rbx,[rsp+30h]
22A63C7 add rsp,20h
22A63CB pop rdi
22A63CC jmp near ptr 00000000012FB340h
22A63D1 call 0000000000763330h
22A63D6 int 3
22A63D7 int 3
22A63D8 int 3
22A63D9 int 3
22A63DA int 3
22A63DB int 3
22A63DC int 3
22A63DD int 3
22A63DE int 3
22A63DF int 3
22A63E0 mov [rsp+8],rbx
22A63E5 push rdi
22A63E6 sub rsp,20h
22A63EA cmp byte ptr [724D97Fh],0
22A63F1 mov rbx,rdx
22A63F4 mov rdi,rcx
22A63F7 jne short 00000000022A640Ch
22A63F9 lea rcx,[6F07A48h]
22A6400 call 00000000007631B0h
22A6405 mov byte ptr [724D97Fh],1
22A640C xor edx,edx
22A640E mov ecx,12D8h
22A6413 call 00000000028468F0h
22A6418 test al,al
22A641A jne short 00000000022A6455h
22A641C mov rcx,[6F07A48h]
22A6423 cmp dword ptr [rcx+0E0h],0
22A642A jne short 00000000022A6431h
22A642C call 00000000006E3490h
22A6431 xor ecx,ecx
22A6433 call 000000000284C060h ; get_collectionManager
22A6438 test rax,rax
22A643B je short 00000000022A6481h
22A643D xor r8d,r8d
22A6440 mov rdx,rbx
22A6443 mov rcx,rax
22A6446 mov rbx,[rsp+30h]
22A644B add rsp,20h
22A644F pop rdi
22A6450 jmp near ptr 00000000025D8EC0h
22A6455 xor edx,edx
22A6457 mov ecx,12D8h
22A645C call 00000000028467E0h
22A6461 test rax,rax
22A6464 je short 00000000022A6481h
22A6466 xor r9d,r9d
22A6469 mov r8,rbx
22A646C mov rdx,rdi
22A646F mov rcx,rax
22A6472 mov rbx,[rsp+30h]
22A6477 add rsp,20h
22A647B pop rdi
22A647C jmp near ptr 00000000012FB340h
22A6481 call 0000000000763330h
22A6486 int 3
22A6487 int 3
22A6488 int 3
22A6489 int 3
22A648A int 3
22A648B int 3
22A648C int 3
22A648D int 3
22A648E int 3
22A648F int 3
22A6490 mov [rsp+8],rbx
22A6495 push rdi
22A6496 sub rsp,30h
22A649A cmp byte ptr [724D97Eh],0
22A64A1 mov rbx,rdx
22A64A4 mov rdi,rcx
22A64A7 jne short 00000000022A64BCh
22A64A9 lea rcx,[6F07A48h]
22A64B0 call 00000000007631B0h
22A64B5 mov byte ptr [724D97Eh],1
22A64BC xor edx,edx
22A64BE mov ecx,12D7h
22A64C3 call 00000000028468F0h
22A64C8 test al,al
22A64CA jne short 00000000022A6521h
22A64CC test rbx,rbx
22A64CF je short 00000000022A654Dh
22A64D1 mov rcx,[6F07A48h]
22A64D8 mov edi,[rbx+24h]
22A64DB cmp dword ptr [rcx+0E0h],0
22A64E2 jne short 00000000022A64E9h
22A64E4 call 00000000006E3490h
22A64E9 xor ecx,ecx
22A64EB call 000000000284D2C0h ; get_world
22A64F0 test rax,rax
22A64F3 je short 00000000022A654Dh
22A64F5 mov rcx,[rax+68h]
22A64F9 test rcx,rcx
22A64FC je short 00000000022A654Dh
22A64FE mov r8,[rbx+18h]
22A6502 mov r9d,edi
22A6505 mov edx,[rbx+20h]
22A6508 mov qword ptr [rsp+20h],0
22A6511 call 00000000026926E0h
22A6516 mov rbx,[rsp+40h]
22A651B add rsp,30h
22A651F pop rdi
22A6520 ret
22A6521 xor edx,edx
22A6523 mov ecx,12D7h
22A6528 call 00000000028467E0h
22A652D test rax,rax
22A6530 je short 00000000022A654Dh
22A6532 xor r9d,r9d
22A6535 mov r8,rbx
22A6538 mov rdx,rdi
22A653B mov rcx,rax
22A653E mov rbx,[rsp+40h]
22A6543 add rsp,30h
22A6547 pop rdi
22A6548 jmp near ptr 00000000012FB340h
22A654D call 0000000000763330h
22A6552 int 3
22A6553 int 3
22A6554 int 3
22A6555 int 3
22A6556 int 3
22A6557 int 3
22A6558 int 3
22A6559 int 3
22A655A int 3
22A655B int 3
22A655C int 3
22A655D int 3
22A655E int 3
22A655F int 3
22A6560 mov [rsp+18h],rbx
22A6565 push rsi
22A6566 sub rsp,80h
22A656D cmp byte ptr [724D982h],0
22A6574 mov rbx,rdx
22A6577 mov rsi,rcx
22A657A jne short 00000000022A659Bh
22A657C lea rcx,[6F55740h]
22A6583 call 00000000007631B0h
22A6588 lea rcx,[6F07A48h]
22A658F call 00000000007631B0h
22A6594 mov byte ptr [724D982h],1
22A659B mov [rsp+90h],rbp
22A65A3 xor edx,edx
22A65A5 mov [rsp+98h],rdi
22A65AD mov ecx,12E7h
22A65B2 movaps [rsp+70h],xmm6
22A65B7 movaps [rsp+60h],xmm7
22A65BC movaps [rsp+50h],xmm8
22A65C2 movaps [rsp+40h],xmm9
22A65C8 call 00000000028468F0h
22A65CD test al,al
22A65CF jne near ptr 00000000022A67CBh
22A65D5 test rbx,rbx
22A65D8 je near ptr 00000000022A67EFh
22A65DE mov rdx,[rbx+20h]
22A65E2 xor r9d,r9d
22A65E5 mov r8,rbx
22A65E8 mov rcx,rsi
22A65EB call 00000000022A4350h ; _CheckSceneMsgMatchGameLevel
22A65F0 test al,al
22A65F2 je near ptr 00000000022A6794h
22A65F8 mov rdi,[rbx+28h]
22A65FC xor edx,edx
22A65FE mov ecx,122Ch
22A6603 call 00000000028468F0h
22A6608 test al,al
22A660A jne short 00000000022A6627h
22A660C test rdi,rdi
22A660F je near ptr 00000000022A67F5h
22A6615 movss xmm1,dword ptr [rdi+1Ch]
22A661A movss xmm6,dword ptr [rdi+18h]
22A661F mov ebp,[rdi+20h]
22A6622 unpcklps xmm6,xmm1
22A6625 jmp short 00000000022A6656h
22A6627 xor edx,edx
22A6629 mov ecx,122Ch
22A662E call 00000000028467E0h
22A6633 test rax,rax
22A6636 je near ptr 00000000022A67EFh
22A663C xor r9d,r9d
22A663F lea rcx,[rsp+20h]
22A6644 mov r8,rdi
22A6647 mov rdx,rax
22A664A call 0000000002827830h
22A664F movsd xmm6,qword ptr [rax]
22A6653 mov ebp,[rax+8]
22A6656 mov rbx,[rbx+30h]
22A665A xor edx,edx
22A665C mov ecx,122Ch
22A6661 call 00000000028468F0h
22A6666 test al,al
22A6668 jne short 00000000022A6686h
22A666A test rbx,rbx
22A666D je near ptr 00000000022A67FBh
22A6673 movss xmm7,dword ptr [rbx+18h]
22A6678 movss xmm8,dword ptr [rbx+1Ch]
22A667E movss xmm9,dword ptr [rbx+20h]
22A6684 jmp short 00000000022A66CFh
22A6686 xor edx,edx
22A6688 mov ecx,122Ch
22A668D call 00000000028467E0h
22A6692 test rax,rax
22A6695 je near ptr 00000000022A67EFh
22A669B xor r9d,r9d
22A669E lea rcx,[rsp+20h]
22A66A3 mov r8,rbx
22A66A6 mov rdx,rax
22A66A9 call 0000000002827830h
22A66AE movsd xmm1,qword ptr [rax]
22A66B2 movss xmm9,dword ptr [rax+8]
22A66B8 movaps xmm0,xmm1
22A66BB shufps xmm0,xmm0,55h
22A66BF movsd qword ptr [rsp+20h],xmm1
22A66C5 movaps xmm8,xmm0
22A66C9 movss xmm7,dword ptr [rsp+20h]
22A66CF mov rcx,[6F07A48h]
22A66D6 cmp dword ptr [rcx+0E0h],0
22A66DD jne short 00000000022A66E4h
22A66DF call 00000000006E3490h
22A66E4 xor ecx,ecx
22A66E6 call 000000000284CC60h ; get_player
22A66EB test rax,rax
22A66EE je near ptr 00000000022A67EFh
22A66F4 movss xmm0,dword ptr [5A3B9A0h]
22A66FC mov rbx,[rax+28h]
22A6700 mulss xmm7,xmm0
22A6704 mulss xmm8,xmm0
22A6709 mulss xmm9,xmm0
22A670E movaps xmm0,xmm7
22A6711 movss dword ptr [rsp+28h],xmm9
22A6718 unpcklps xmm0,xmm8
22A671C lea rdx,[rsp+20h]
22A6721 xor r8d,r8d
22A6724 movsd qword ptr [rsp+20h],xmm0
22A672A lea rcx,[rsp+30h]
22A672F call 0000000005722220h
22A6734 test rbx,rbx
22A6737 je near ptr 00000000022A67EFh
22A673D movups xmm0,[rax]
22A6740 xor r9d,r9d
22A6743 lea r8,[rsp+30h]
22A6748 lea rdx,[rsp+20h]
22A674D movsd qword ptr [rsp+20h],xmm6
22A6753 mov rcx,rbx
22A6756 movaps [rsp+30h],xmm0
22A675B mov [rsp+28h],ebp
22A675F call 000000000273FB20h ; TeleportSquad
22A6764 mov rcx,[6F55740h]
22A676B call 00000000006FACF0h
22A6770 mov rbx,rax
22A6773 test rax,rax
22A6776 je short 00000000022A67EFh
22A6778 xor edx,edx
22A677A mov rcx,rax
22A677D call 00000000007CCEB0h ; .ctor
22A6782 xor r8d,r8d
22A6785 mov byte ptr [rbx+18h],1
22A6789 mov rdx,rbx
22A678C mov rcx,rsi
22A678F call 0000000002860290h ; SendMsg
22A6794 movaps xmm9,[rsp+40h]
22A679A movaps xmm8,[rsp+50h]
22A67A0 movaps xmm7,[rsp+60h]
22A67A5 movaps xmm6,[rsp+70h]
22A67AA mov rdi,[rsp+98h]
22A67B2 mov rbp,[rsp+90h]
22A67BA mov rbx,[rsp+0A0h]
22A67C2 add rsp,80h
22A67C9 pop rsi
22A67CA ret
22A67CB xor edx,edx
22A67CD mov ecx,12E7h
22A67D2 call 00000000028467E0h
22A67D7 test rax,rax
22A67DA je short 00000000022A67EFh
22A67DC xor r9d,r9d
22A67DF mov r8,rbx
22A67E2 mov rdx,rsi
22A67E5 mov rcx,rax
22A67E8 call 00000000012FB340h
22A67ED jmp short 00000000022A6794h
22A67EF call 0000000000763330h
22A67F4 int 3
22A67F5 call 0000000000763330h
22A67FA int 3
22A67FB call 0000000000763330h
22A6800 int 3
22A6801 int 3
22A6802 int 3
22A6803 int 3
22A6804 int 3
22A6805 int 3
22A6806 int 3
22A6807 int 3
22A6808 int 3
22A6809 int 3
22A680A int 3
22A680B int 3
22A680C int 3
22A680D int 3
22A680E int 3
22A680F int 3
22A6810 mov [rsp+8],rbx
22A6815 mov [rsp+18h],rsi
22A681A mov [rsp+10h],rdx
22A681F push rdi
22A6820 push r12
22A6822 push r13
22A6824 push r14
22A6826 push r15
22A6828 sub rsp,60h
22A682C mov r14,rdx
22A682F mov rbx,rcx
22A6832 cmp byte ptr [724D977h],0
22A6839 jne short 00000000022A687Eh
22A683B lea rcx,[6F07A48h]
22A6842 call 00000000007631B0h
22A6847 lea rcx,[6DE5028h]
22A684E call 00000000007631B0h
22A6853 lea rcx,[6F130A0h]
22A685A call 00000000007631B0h
22A685F lea rcx,[6DE96D8h]
22A6866 call 00000000007631B0h
22A686B lea rcx,[6E4A050h]
22A6872 call 00000000007631B0h
22A6877 mov byte ptr [724D977h],1
22A687E xor r12d,r12d
22A6881 mov [rsp+30h],r12
22A6886 xor edx,edx
22A6888 mov ecx,12A5h
22A688D call 00000000028468F0h
22A6892 test al,al
22A6894 jne near ptr 00000000022A6C90h
22A689A test r14,r14
22A689D je near ptr 00000000022A6CB4h
22A68A3 xor r9d,r9d
22A68A6 mov r8,r14
22A68A9 mov rdx,[r14+18h]
22A68AD mov rcx,rbx
22A68B0 call 00000000022A4350h ; _CheckSceneMsgMatchGameLevel
22A68B5 test al,al
22A68B7 je near ptr 00000000022A6C76h
22A68BD mov rcx,[6F07A48h]
22A68C4 cmp [rcx+0E0h],r12d
22A68CB jne short 00000000022A68D2h
22A68CD call 00000000006E3490h
22A68D2 xor ecx,ecx
22A68D4 call 000000000284D2C0h ; get_world
22A68D9 test rax,rax
22A68DC je near ptr 00000000022A6CB4h
22A68E2 mov r13,[rax+28h]
22A68E6 test r13,r13
22A68E9 je near ptr 00000000022A6CB4h
22A68EF movsxd rax,dword ptr [r14+30h]
22A68F3 mov [r13+50h],rax
22A68F7 xor ecx,ecx
22A68F9 call 000000000284CC60h ; get_player
22A68FE test rax,rax
22A6901 je near ptr 00000000022A6CB4h
22A6907 mov rcx,[rax+28h]
22A690B test rcx,rcx
22A690E je near ptr 00000000022A6CB4h
22A6914 xor r8d,r8d
22A6917 mov rdx,r14
22A691A call 000000000273D990h ; OnServerSpawnSquad
22A691F mov ebx,[r14+50h]
22A6923 mov [rsp+0A8h],ebx
22A692A test ebx,ebx
22A692C jne near ptr 00000000022A6A77h
22A6932 mov rcx,[r14+48h]
22A6936 test rcx,rcx
22A6939 je near ptr 00000000022A6CB4h
22A693F mov rdx,[6E4A050h]
22A6946 call 0000000003639F30h
22A694B mov [rsp+30h],rax
22A6950 mov [rsp+48h],r12
22A6955 lea rdi,[rsp+30h]
22A695A mov [rsp+50h],rdi
22A695F nop
22A6960 mov r8,[rsp+30h]
22A6965 test r8,r8
22A6968 je near ptr 00000000022A6CCFh
22A696E xor ecx,ecx
22A6970 mov rdx,[6DE96D8h]
22A6977 call 00000000000049F0h
22A697C test al,al
22A697E je near ptr 00000000022A6A1Fh
22A6984 mov r8,[rsp+30h]
22A6989 test r8,r8
22A698C je near ptr 00000000022A6CCAh
22A6992 xor ecx,ecx
22A6994 mov rdx,[6F130A0h]
22A699B call 00000000000049F0h
22A69A0 mov rsi,rax
22A69A3 test rax,rax
22A69A6 je near ptr 00000000022A6CC5h
22A69AC mov ebx,[rax+18h]
22A69AF mov r12d,[rax+1Ch]
22A69B3 xor ecx,ecx
22A69B5 call 00000000028505B0h
22A69BA mov r15,rax
22A69BD xor r8d,r8d
22A69C0 mov rdx,[rsi+20h]
22A69C4 mov rcx,rax
22A69C7 call 000000000284FE50h
22A69CC mov rcx,[6F07A48h]
22A69D3 cmp dword ptr [rcx+0E0h],0
22A69DA jne short 00000000022A69E1h
22A69DC call 00000000006E3490h
22A69E1 xor ecx,ecx
22A69E3 call 000000000284D2C0h ; get_world
22A69E8 test rax,rax
22A69EB je near ptr 00000000022A6CC0h
22A69F1 mov rcx,[rax+68h]
22A69F5 test rcx,rcx
22A69F8 je near ptr 00000000022A6CBAh
22A69FE mov qword ptr [rsp+28h],0
22A6A07 mov [rsp+20h],r12d
22A6A0C mov r9,r15
22A6A0F mov r8,[r13+20h]
22A6A13 mov edx,ebx
22A6A15 call 0000000002691A70h
22A6A1A jmp near ptr 00000000022A6960h
22A6A1F cmp qword ptr [rdi],0
22A6A23 je short 00000000022A6A36h
22A6A25 xor ecx,ecx
22A6A27 mov r8,[rdi]
22A6A2A mov rdx,[6DE5028h]
22A6A31 call 00000000000032F0h
22A6A36 mov ebx,[rsp+0A8h]
22A6A3D jmp near ptr 00000000022A6C21h
22A6A42 mov rax,[rsp+50h]
22A6A47 cmp qword ptr [rax],0
22A6A4B je short 00000000022A6A5Eh
22A6A4D xor ecx,ecx
22A6A4F mov r8,[rax]
22A6A52 mov rdx,[6DE5028h]
22A6A59 call 00000000000032F0h
22A6A5E mov rcx,[rsp+48h]
22A6A63 test rcx,rcx
22A6A66 jne near ptr 00000000022A6CD5h
22A6A6C xor r12d,r12d
22A6A6F mov r14,[rsp+98h]
22A6A77 mov rcx,[r14+48h]
22A6A7B test rcx,rcx
22A6A7E je near ptr 00000000022A6CB4h
22A6A84 mov rdx,[6E4A050h]
22A6A8B call 0000000003639F30h
22A6A90 mov [rsp+30h],rax
22A6A95 mov [rsp+48h],r12
22A6A9A lea rdi,[rsp+30h]
22A6A9F mov [rsp+50h],rdi
22A6AA4 nop dword ptr [rax]
22A6AA8 nop dword ptr [rax+rax]
22A6AB0 mov r8,[rsp+30h]
22A6AB5 test r8,r8
22A6AB8 je near ptr 00000000022A6CF9h
22A6ABE xor ecx,ecx
22A6AC0 mov rdx,[6DE96D8h]
22A6AC7 call 00000000000049F0h
22A6ACC test al,al
22A6ACE je near ptr 00000000022A6B7Dh
22A6AD4 mov r8,[rsp+30h]
22A6AD9 test r8,r8
22A6ADC je near ptr 00000000022A6CF4h
22A6AE2 xor ecx,ecx
22A6AE4 mov rdx,[6F130A0h]
22A6AEB call 00000000000049F0h
22A6AF0 mov rsi,rax
22A6AF3 test rax,rax
22A6AF6 je near ptr 00000000022A6CEFh
22A6AFC mov ebx,[rax+18h]
22A6AFF mov r15d,[rax+1Ch]
22A6B03 mov rcx,[6F07A48h]
22A6B0A cmp dword ptr [rcx+0E0h],0
22A6B11 jne short 00000000022A6B18h
22A6B13 call 00000000006E3490h
22A6B18 xor ecx,ecx
22A6B1A call 000000000284D2C0h ; get_world
22A6B1F test rax,rax
22A6B22 je near ptr 00000000022A6CEAh
22A6B28 mov rcx,[rax+68h]
22A6B2C test rcx,rcx
22A6B2F je near ptr 00000000022A6CE5h
22A6B35 mov [rsp+20h],r12
22A6B3A mov r9d,r15d
22A6B3D mov r8,[r14+18h]
22A6B41 mov edx,ebx
22A6B43 call 00000000026926E0h
22A6B48 xor ecx,ecx
22A6B4A call 000000000284D2C0h ; get_world
22A6B4F test rax,rax
22A6B52 je near ptr 00000000022A6CE0h
22A6B58 mov rcx,[rax+68h]
22A6B5C test rcx,rcx
22A6B5F je near ptr 00000000022A6CDBh
22A6B65 mov [rsp+20h],r12
22A6B6A mov r9b,1
22A6B6D mov r8,[rsi+20h]
22A6B71 mov edx,ebx
22A6B73 call 0000000002692330h
22A6B78 jmp near ptr 00000000022A6AB0h
22A6B7D cmp qword ptr [rdi],0
22A6B81 je short 00000000022A6B94h
22A6B83 xor ecx,ecx
22A6B85 mov r8,[rdi]
22A6B88 mov rdx,[6DE5028h]
22A6B8F call 00000000000032F0h
22A6B94 mov ebx,[rsp+0A8h]
22A6B9B jmp short 00000000022A6BD6h
22A6B9D mov rax,[rsp+50h]
22A6BA2 cmp qword ptr [rax],0
22A6BA6 je short 00000000022A6BB9h
22A6BA8 xor ecx,ecx
22A6BAA mov r8,[rax]
22A6BAD mov rdx,[6DE5028h]
22A6BB4 call 00000000000032F0h
22A6BB9 mov rcx,[rsp+48h]
22A6BBE test rcx,rcx
22A6BC1 jne near ptr 00000000022A6CFFh
22A6BC7 mov r14,[rsp+98h]
22A6BCF mov ebx,[rsp+0A8h]
22A6BD6 lea eax,[rbx-1]
22A6BD9 cmp eax,1
22A6BDC jbe short 00000000022A6BE3h
22A6BDE cmp ebx,5
22A6BE1 jne short 00000000022A6C21h
22A6BE3 mov rcx,[6F07A48h]
22A6BEA cmp dword ptr [rcx+0E0h],0
22A6BF1 jne short 00000000022A6BF8h
22A6BF3 call 00000000006E3490h
22A6BF8 xor ecx,ecx
22A6BFA call 000000000284D2C0h ; get_world
22A6BFF test rax,rax
22A6C02 je near ptr 00000000022A6CB4h
22A6C08 mov rcx,[rax+68h]
22A6C0C test rcx,rcx
22A6C0F je near ptr 00000000022A6CB4h
22A6C15 xor r8d,r8d
22A6C18 mov rdx,[r14+18h]
22A6C1C call 0000000002691950h
22A6C21 xor edx,edx
22A6C23 mov rcx,r14
22A6C26 call 0000000001EE3290h
22A6C2B test rax,rax
22A6C2E je short 00000000022A6C76h
22A6C30 cmp ebx,2
22A6C33 jbe short 00000000022A6C3Ah
22A6C35 cmp ebx,5
22A6C38 jne short 00000000022A6C76h
22A6C3A mov rcx,[6F07A48h]
22A6C41 cmp dword ptr [rcx+0E0h],0
22A6C48 jne short 00000000022A6C4Fh
22A6C4A call 00000000006E3490h
22A6C4F xor ecx,ecx
22A6C51 call 000000000284C270h ; get_dungeonManager
22A6C56 mov rbx,rax
22A6C59 xor edx,edx
22A6C5B mov rcx,r14
22A6C5E call 0000000001EE3290h
22A6C63 test rbx,rbx
22A6C66 je short 00000000022A6CB4h
22A6C68 xor r8d,r8d
22A6C6B mov rdx,rax
22A6C6E mov rcx,rbx
22A6C71 call 000000000260FD70h
22A6C76 lea r11,[rsp+60h]
22A6C7B mov rbx,[r11+30h]
22A6C7F mov rsi,[r11+40h]
22A6C83 mov rsp,r11
22A6C86 pop r15
22A6C88 pop r14
22A6C8A pop r13
22A6C8C pop r12
22A6C8E pop rdi
22A6C8F ret
22A6C90 xor edx,edx
22A6C92 mov ecx,12A5h
22A6C97 call 00000000028467E0h
22A6C9C test rax,rax
22A6C9F je short 00000000022A6CB4h
22A6CA1 xor r9d,r9d
22A6CA4 mov r8,r14
22A6CA7 mov rdx,rbx
22A6CAA mov rcx,rax
22A6CAD call 00000000012FB340h
22A6CB2 jmp short 00000000022A6C76h
22A6CB4 call 0000000000763330h
22A6CB9 nop
22A6CBA call 0000000000763330h
22A6CBF nop
22A6CC0 call 0000000000763330h
22A6CC5 call 0000000000763330h
22A6CCA call 0000000000763330h
22A6CCF call 0000000000763330h
22A6CD4 nop
22A6CD5 call 0000000000701080h
22A6CDA nop
22A6CDB call 0000000000763330h
22A6CE0 call 0000000000763330h
22A6CE5 call 0000000000763330h
22A6CEA call 0000000000763330h
22A6CEF call 0000000000763330h
22A6CF4 call 0000000000763330h
22A6CF9 call 0000000000763330h
22A6CFE nop
22A6CFF call 0000000000701080h
22A6D04 int 3
22A6D05 int 3
22A6D06 int 3
22A6D07 int 3
22A6D08 int 3
22A6D09 int 3
22A6D0A int 3
22A6D0B int 3
22A6D0C int 3
22A6D0D int 3
22A6D0E int 3
22A6D0F int 3
22A6D10 mov [rsp+8],rbx
22A6D15 mov [rsp+10h],rdx
22A6D1A push rdi
22A6D1B sub rsp,80h
22A6D22 mov rbx,rdx
22A6D25 mov rdi,rcx
22A6D28 cmp byte ptr [724D97Dh],0
22A6D2F jne short 00000000022A6D98h
22A6D31 lea rcx,[6ED66C8h]
22A6D38 call 00000000007631B0h
22A6D3D lea rcx,[6F07A48h]
22A6D44 call 00000000007631B0h
22A6D49 lea rcx,[6E05620h]
22A6D50 call 00000000007631B0h
22A6D55 lea rcx,[6E05CF8h]
22A6D5C call 00000000007631B0h
22A6D61 lea rcx,[6EF1C40h]
22A6D68 call 00000000007631B0h
22A6D6D lea rcx,[6E5F3D0h]
22A6D74 call 00000000007631B0h
22A6D79 lea rcx,[6F3D2C8h]
22A6D80 call 00000000007631B0h
22A6D85 lea rcx,[6EB5D78h]
22A6D8C call 00000000007631B0h
22A6D91 mov byte ptr [724D97Dh],1
22A6D98 mov qword ptr [rsp+0A8h],0
22A6DA4 xorps xmm0,xmm0
22A6DA7 movups [rsp+28h],xmm0
22A6DAC xor edx,edx
22A6DAE mov ecx,12D5h
22A6DB3 call 00000000028468F0h
22A6DB8 test al,al
22A6DBA jne near ptr 00000000022A6F58h
22A6DC0 mov rcx,[6F07A48h]
22A6DC7 cmp dword ptr [rcx+0E0h],0
22A6DCE jne short 00000000022A6DD5h
22A6DD0 call 00000000006E3490h
22A6DD5 xor ecx,ecx
22A6DD7 call 000000000284CBB0h ; get_playerController
22A6DDC test rbx,rbx
22A6DDF je near ptr 00000000022A6F8Bh
22A6DE5 movzx ecx,byte ptr [rbx+18h]
22A6DE9 test rax,rax
22A6DEC je near ptr 00000000022A6F8Bh
22A6DF2 mov [rax+5Ch],cl
22A6DF5 xor r8d,r8d
22A6DF8 lea rdx,[rsp+0A8h]
22A6E00 lea rcx,[rsp+38h]
22A6E05 call 00000000023D84B0h
22A6E0A movups xmm0,[rax]
22A6E0D movups [rsp+28h],xmm0
22A6E12 mov qword ptr [rsp+38h],0
22A6E1B lea rax,[rsp+28h]
22A6E20 mov [rsp+40h],rax
22A6E25 mov rdi,[rsp+0A8h]
22A6E2D xorps xmm0,xmm0
22A6E30 xor eax,eax
22A6E32 movups [rsp+48h],xmm0
22A6E37 mov [rsp+58h],rax
22A6E3C xor r8d,r8d
22A6E3F mov rdx,[rbx+20h]
22A6E43 lea rcx,[rsp+48h]
22A6E48 call 0000000002709400h ; .ctor
22A6E4D test rdi,rdi
22A6E50 je near ptr 00000000022A6FA1h
22A6E56 movups xmm0,[rsp+48h]
22A6E5B movaps [rsp+60h],xmm0
22A6E60 movsd xmm1,qword ptr [rsp+58h]
22A6E66 movsd qword ptr [rsp+70h],xmm1
22A6E6C mov r9,[6E05CF8h]
22A6E73 lea r8,[rsp+60h]
22A6E78 mov rdx,[6EB5D78h]
22A6E7F mov rcx,rdi
22A6E82 call 0000000002DA00C0h
22A6E87 mov rcx,[rsp+0A8h]
22A6E8F test rcx,rcx
22A6E92 je near ptr 00000000022A6F9Ch
22A6E98 mov r9,[6E05620h]
22A6E9F movzx r8d,byte ptr [rbx+18h]
22A6EA4 mov rdx,[6F3D2C8h]
22A6EAB call 0000000002D9FC10h
22A6EB0 mov rcx,[6F07A48h]
22A6EB7 cmp dword ptr [rcx+0E0h],0
22A6EBE jne short 00000000022A6EC5h
22A6EC0 call 00000000006E3490h
22A6EC5 xor ecx,ecx
22A6EC7 call 000000000284D2C0h ; get_world
22A6ECC test rax,rax
22A6ECF je near ptr 00000000022A6F97h
22A6ED5 mov rcx,[rax+60h]
22A6ED9 test rcx,rcx
22A6EDC je near ptr 00000000022A6F91h
22A6EE2 xor r9d,r9d
22A6EE5 mov r8,[rsp+0A8h]
22A6EED mov rdx,[6E5F3D0h]
22A6EF4 call 0000000002672310h
22A6EF9 nop
22A6EFA mov rdx,[6EF1C40h]
22A6F01 lea rcx,[rsp+28h]
22A6F06 call 0000000003686110h
22A6F0B jmp short 00000000022A6F30h
22A6F0D mov rdx,[6EF1C40h]
22A6F14 lea rcx,[rsp+28h]
22A6F19 call 0000000003686110h
22A6F1E mov rcx,[rsp+38h]
22A6F23 test rcx,rcx
22A6F26 jne short 00000000022A6FA7h
22A6F28 mov rbx,[rsp+98h]
22A6F30 mov r8,[6ED66C8h]
22A6F37 movzx edx,byte ptr [rbx+18h]
22A6F3B mov rcx,[6E5F3D0h]
22A6F42 call 0000000002CBECB0h
22A6F47 mov rbx,[rsp+90h]
22A6F4F add rsp,80h
22A6F56 pop rdi
22A6F57 ret
22A6F58 xor edx,edx
22A6F5A mov ecx,12D5h
22A6F5F call 00000000028467E0h
22A6F64 test rax,rax
22A6F67 je short 00000000022A6F8Bh
22A6F69 xor r9d,r9d
22A6F6C mov r8,rbx
22A6F6F mov rdx,rdi
22A6F72 mov rcx,rax
22A6F75 call 00000000012FB340h
22A6F7A mov rbx,[rsp+90h]
22A6F82 add rsp,80h
22A6F89 pop rdi
22A6F8A ret
22A6F8B call 0000000000763330h
22A6F90 nop
22A6F91 call 0000000000763330h
22A6F96 nop
22A6F97 call 0000000000763330h
22A6F9C call 0000000000763330h
22A6FA1 call 0000000000763330h
22A6FA6 nop
22A6FA7 call 0000000000701080h
22A6FAC int 3
22A6FAD int 3
22A6FAE int 3
22A6FAF int 3
22A6FB0 mov [rsp+8],rbx
22A6FB5 push rdi
22A6FB6 sub rsp,20h
22A6FBA cmp byte ptr [724D96Ch],0
22A6FC1 mov rbx,rdx
22A6FC4 mov rdi,rcx
22A6FC7 jne short 00000000022A6FF4h
22A6FC9 lea rcx,[6ED8470h]
22A6FD0 call 00000000007631B0h
22A6FD5 lea rcx,[6F07A48h]
22A6FDC call 00000000007631B0h
22A6FE1 lea rcx,[6E623B8h]
22A6FE8 call 00000000007631B0h
22A6FED mov byte ptr [724D96Ch],1
22A6FF4 xor edx,edx
22A6FF6 mov ecx,123Ch
22A6FFB call 00000000028468F0h
22A7000 test al,al
22A7002 jne short 00000000022A7064h
22A7004 mov rcx,[6F07A48h]
22A700B cmp dword ptr [rcx+0E0h],0
22A7012 jne short 00000000022A7019h
22A7014 call 00000000006E3490h
22A7019 xor ecx,ecx
22A701B call 000000000284CC60h ; get_player
22A7020 test rbx,rbx
22A7023 je short 00000000022A7090h
22A7025 test rax,rax
22A7028 je short 00000000022A7090h
22A702A mov rcx,[rbx+18h]
22A702E xor edx,edx
22A7030 mov [rax+20h],rcx
22A7034 mov rcx,[rbx+18h]
22A7038 call 000000000458CD10h
22A703D mov dword ptr [rbx+2Ch],0
22A7044 mov rdx,rbx
22A7047 mov r8,[6ED8470h]
22A704E mov rcx,[6E623B8h]
22A7055 mov rbx,[rsp+30h]
22A705A add rsp,20h
22A705E pop rdi
22A705F jmp near ptr 0000000002CC2690h
22A7064 xor edx,edx
22A7066 mov ecx,123Ch
22A706B call 00000000028467E0h
22A7070 test rax,rax
22A7073 je short 00000000022A7090h
22A7075 xor r9d,r9d
22A7078 mov r8,rbx
22A707B mov rdx,rdi
22A707E mov rcx,rax
22A7081 mov rbx,[rsp+30h]
22A7086 add rsp,20h
22A708A pop rdi
22A708B jmp near ptr 00000000012FB340h
22A7090 call 0000000000763330h
22A7095 int 3
22A7096 int 3
22A7097 int 3
22A7098 int 3
22A7099 int 3
22A709A int 3
22A709B int 3
22A709C int 3
22A709D int 3
22A709E int 3
22A709F int 3
22A70A0 mov [rsp+8],rbx
22A70A5 push rdi
22A70A6 sub rsp,20h
22A70AA cmp byte ptr [724D981h],0
22A70B1 mov rbx,rdx
22A70B4 mov rdi,rcx
22A70B7 jne short 00000000022A70CCh
22A70B9 lea rcx,[6EA33A8h]
22A70C0 call 00000000007631B0h
22A70C5 mov byte ptr [724D981h],1
22A70CC xor edx,edx
22A70CE mov ecx,12E6h
22A70D3 call 00000000028468F0h
22A70D8 test al,al
22A70DA jne short 00000000022A713Dh
22A70DC mov rax,[6EA33A8h]
22A70E3 mov rax,[rax+20h]
22A70E7 test byte ptr [rax+132h],1
22A70EE jne short 00000000022A70F8h
22A70F0 mov rcx,rax
22A70F3 call 00000000006E70D0h
22A70F8 mov rax,[rax+0C0h]
22A70FF mov rax,[rax]
22A7102 test byte ptr [rax+132h],1
22A7109 jne short 00000000022A7113h
22A710B mov rcx,rax
22A710E call 00000000006E70D0h
22A7113 test rbx,rbx
22A7116 je short 00000000022A7169h
22A7118 mov rax,[rax+0B8h]
22A711F mov rcx,[rax]
22A7122 test rcx,rcx
22A7125 je short 00000000022A7169h
22A7127 mov rdx,[rbx+18h]
22A712B xor r8d,r8d
22A712E mov rbx,[rsp+30h]
22A7133 add rsp,20h
22A7137 pop rdi
22A7138 jmp near ptr 000000000284AE70h ; SwitchMode
22A713D xor edx,edx
22A713F mov ecx,12E6h
22A7144 call 00000000028467E0h
22A7149 test rax,rax
22A714C je short 00000000022A7169h
22A714E xor r9d,r9d
22A7151 mov r8,rbx
22A7154 mov rdx,rdi
22A7157 mov rcx,rax
22A715A mov rbx,[rsp+30h]
22A715F add rsp,20h
22A7163 pop rdi
22A7164 jmp near ptr 00000000012FB340h
22A7169 call 0000000000763330h
22A716E int 3
22A716F int 3
22A7170 mov [rsp+8],rbx
22A7175 mov [rsp+10h],rsi
22A717A push rdi
22A717B sub rsp,70h
22A717F mov rbx,rdx
22A7182 mov rdi,rcx
22A7185 cmp byte ptr [724D978h],0
22A718C jne short 00000000022A71E9h
22A718E lea rcx,[6F07A48h]
22A7195 call 00000000007631B0h
22A719A lea rcx,[6DE5028h]
22A71A1 call 00000000007631B0h
22A71A6 lea rcx,[6F03A60h]
22A71AD call 00000000007631B0h
22A71B2 lea rcx,[6DE96D8h]
22A71B9 call 00000000007631B0h
22A71BE lea rcx,[6E028F8h]
22A71C5 call 00000000007631B0h
22A71CA lea rcx,[6E02B40h]
22A71D1 call 00000000007631B0h
22A71D6 lea rcx,[6F3DA88h]
22A71DD call 00000000007631B0h
22A71E2 mov byte ptr [724D978h],1
22A71E9 xor esi,esi
22A71EB mov [rsp+30h],rsi
22A71F0 xor edx,edx
22A71F2 mov ecx,12CBh
22A71F7 call 00000000028468F0h
22A71FC test al,al
22A71FE jne near ptr 00000000022A7423h
22A7204 test rbx,rbx
22A7207 je near ptr 00000000022A7457h
22A720D mov rdi,[rbx+20h]
22A7211 cmp [rbx+30h],sil
22A7215 jne near ptr 00000000022A7445h
22A721B mov rcx,[6F07A48h]
22A7222 cmp [rcx+0E0h],esi
22A7228 jne short 00000000022A722Fh
22A722A call 00000000006E3490h
22A722F xor ecx,ecx
22A7231 call 000000000284D2C0h ; get_world
22A7236 test rax,rax
22A7239 je near ptr 00000000022A7457h
22A723F xor edx,edx
22A7241 mov rcx,rax
22A7244 call 0000000002663730h ; get_curLevelId
22A7249 xor r8d,r8d
22A724C mov rdx,[rbx+18h]
22A7250 mov rcx,rax
22A7253 call 0000000004301770h
22A7258 test al,al
22A725A je near ptr 00000000022A7445h
22A7260 mov rcx,[6F07A48h]
22A7267 cmp [rcx+0E0h],esi
22A726D jne short 00000000022A7274h
22A726F call 00000000006E3490h
22A7274 xor ecx,ecx
22A7276 call 000000000284D2C0h ; get_world
22A727B test rax,rax
22A727E je near ptr 00000000022A7457h
22A7284 mov [rsp+20h],rsi
22A7289 xor r9d,r9d
22A728C lea r8,[rsp+30h]
22A7291 mov rdx,rdi
22A7294 mov rcx,rax
22A7297 call 0000000002660FD0h ; TryGetEntityById
22A729C test al,al
22A729E je near ptr 00000000022A7445h
22A72A4 mov rcx,[rbx+28h]
22A72A8 test rcx,rcx
22A72AB je near ptr 00000000022A7457h
22A72B1 mov rdx,[6F3DA88h]
22A72B8 call 00000000033C2260h
22A72BD mov [rsp+98h],rax
22A72C5 mov [rsp+40h],rsi
22A72CA lea rbx,[rsp+98h]
22A72D2 mov [rsp+48h],rbx
22A72D7 nop word ptr [rax+rax]
22A72E0 mov r8,[rsp+98h]
22A72E8 test r8,r8
22A72EB je near ptr 00000000022A746Dh
22A72F1 xor ecx,ecx
22A72F3 mov rdx,[6DE96D8h]
22A72FA call 00000000000049F0h
22A72FF test al,al
22A7301 je near ptr 00000000022A73E2h
22A7307 mov rdi,[rsp+98h]
22A730F test rdi,rdi
22A7312 je near ptr 00000000022A7468h
22A7318 mov r9,[6F03A60h]
22A731F mov r10,[rdi]
22A7322 movzx ecx,si
22A7325 movzx edx,word ptr [r10+12Ah]
22A732D cmp si,dx
22A7330 jae short 00000000022A7354h
22A7332 mov r8,[r10+0B0h]
22A7339 nop dword ptr [rax]
22A7340 movzx eax,cx
22A7343 add rax,rax
22A7346 cmp [r8+rax*8],r9
22A734A je short 00000000022A73C7h
22A734C inc cx
22A734F cmp cx,dx
22A7352 jb short 00000000022A7340h
22A7354 xor r8d,r8d
22A7357 mov rdx,r9
22A735A mov rcx,rdi
22A735D call 00000000006E6C50h
22A7362 mov r8,rax
22A7365 mov rax,[r8]
22A7368 mov r8,[r8+8]
22A736C mov rdx,rdi
22A736F lea rcx,[rsp+60h]
22A7374 call rax
22A7376 movups xmm0,[rax]
22A7379 movups [rsp+50h],xmm0
22A737E mov rax,[rsp+30h]
22A7383 test rax,rax
22A7386 je near ptr 00000000022A7463h
22A738C mov rdi,[rax+50h]
22A7390 xor edx,edx
22A7392 psrldq xmm0,8
22A7397 movq rcx,xmm0
22A739C call 000000000285ADA0h
22A73A1 test rdi,rdi
22A73A4 je near ptr 00000000022A745Dh
22A73AA mov [rsp+20h],rsi
22A73AF mov r9b,1
22A73B2 mov r8,rax
22A73B5 mov rdx,[rsp+50h]
22A73BA mov rcx,rdi
22A73BD call 0000000002851B30h
22A73C2 jmp near ptr 00000000022A72E0h
22A73C7 movzx ecx,cx
22A73CA add rcx,rcx
22A73CD movsxd r8,dword ptr [r8+rcx*8+8]
22A73D2 shl r8,4
22A73D6 add r8,138h
22A73DD add r8,r10
22A73E0 jmp short 00000000022A7365h
22A73E2 cmp qword ptr [rbx],0
22A73E6 je short 00000000022A73F9h
22A73E8 xor ecx,ecx
22A73EA mov r8,[rbx]
22A73ED mov rdx,[6DE5028h]
22A73F4 call 00000000000032F0h
22A73F9 jmp short 00000000022A7445h
22A73FB mov rax,[rsp+48h]
22A7400 cmp qword ptr [rax],0
22A7404 je short 00000000022A7417h
22A7406 xor ecx,ecx
22A7408 mov r8,[rax]
22A740B mov rdx,[6DE5028h]
22A7412 call 00000000000032F0h
22A7417 mov rcx,[rsp+40h]
22A741C test rcx,rcx
22A741F jne short 00000000022A7473h
22A7421 jmp short 00000000022A7445h
22A7423 xor edx,edx
22A7425 mov ecx,12CBh
22A742A call 00000000028467E0h
22A742F test rax,rax
22A7432 je short 00000000022A7457h
22A7434 xor r9d,r9d
22A7437 mov r8,rbx
22A743A mov rdx,rdi
22A743D mov rcx,rax
22A7440 call 00000000012FB340h
22A7445 lea r11,[rsp+70h]
22A744A mov rbx,[r11+10h]
22A744E mov rsi,[r11+18h]
22A7452 mov rsp,r11
22A7455 pop rdi
22A7456 ret
22A7457 call 0000000000763330h
22A745C nop
22A745D call 0000000000763330h
22A7462 nop
22A7463 call 0000000000763330h
22A7468 call 0000000000763330h
22A746D call 0000000000763330h
22A7472 nop
22A7473 call 0000000000701080h
22A7478 int 3
22A7479 int 3
22A747A int 3
22A747B int 3
22A747C int 3
22A747D int 3
22A747E int 3
22A747F int 3
22A7480 mov [rsp+8],rbx
22A7485 push rdi
22A7486 sub rsp,30h
22A748A cmp byte ptr [724D979h],0
22A7491 mov rbx,rdx
22A7494 mov rdi,rcx
22A7497 jne short 00000000022A74ACh
22A7499 lea rcx,[6F07A48h]
22A74A0 call 00000000007631B0h
22A74A5 mov byte ptr [724D979h],1
22A74AC xor edx,edx
22A74AE mov ecx,12CCh
22A74B3 call 00000000028468F0h
22A74B8 test al,al
22A74BA jne near ptr 00000000022A7563h
22A74C0 test rbx,rbx
22A74C3 je near ptr 00000000022A758Fh
22A74C9 mov edi,[rbx+20h]
22A74CC cmp [rbx+30h],al
22A74CF jne near ptr 00000000022A7558h
22A74D5 mov rcx,[6F07A48h]
22A74DC cmp dword ptr [rcx+0E0h],0
22A74E3 jne short 00000000022A74EAh
22A74E5 call 00000000006E3490h
22A74EA xor ecx,ecx
22A74EC call 000000000284D2C0h ; get_world
22A74F1 test rax,rax
22A74F4 je near ptr 00000000022A758Fh
22A74FA xor edx,edx
22A74FC mov rcx,rax
22A74FF call 0000000002663730h ; get_curLevelId
22A7504 mov rdx,[rbx+18h]
22A7508 xor r8d,r8d
22A750B mov rcx,rax
22A750E call 0000000004301770h
22A7513 test al,al
22A7515 je short 00000000022A7558h
22A7517 mov rcx,[6F07A48h]
22A751E cmp dword ptr [rcx+0E0h],0
22A7525 jne short 00000000022A752Ch
22A7527 call 00000000006E3490h
22A752C xor ecx,ecx
22A752E call 000000000284D2C0h ; get_world
22A7533 test rax,rax
22A7536 je short 00000000022A758Fh
22A7538 mov rcx,[rax+68h]
22A753C test rcx,rcx
22A753F je short 00000000022A758Fh
22A7541 mov r8,[rbx+28h]
22A7545 mov r9b,1
22A7548 mov edx,edi
22A754A mov qword ptr [rsp+20h],0
22A7553 call 0000000002692330h
22A7558 mov rbx,[rsp+40h]
22A755D add rsp,30h
22A7561 pop rdi
22A7562 ret
22A7563 xor edx,edx
22A7565 mov ecx,12CCh
22A756A call 00000000028467E0h
22A756F test rax,rax
22A7572 je short 00000000022A758Fh
22A7574 xor r9d,r9d
22A7577 mov r8,rbx
22A757A mov rdx,rdi
22A757D mov rcx,rax
22A7580 mov rbx,[rsp+40h]
22A7585 add rsp,30h
22A7589 pop rdi
22A758A jmp near ptr 00000000012FB340h
22A758F call 0000000000763330h
22A7594 int 3
22A7595 int 3
22A7596 int 3
22A7597 int 3
22A7598 int 3
22A7599 int 3
22A759A int 3
22A759B int 3
22A759C int 3
22A759D int 3
22A759E int 3
22A759F int 3
22A75A0 mov [rsp+8],rbx
22A75A5 mov [rsp+10h],rsi
22A75AA push rdi
22A75AB sub rsp,30h
22A75AF cmp byte ptr [724D99Bh],0
22A75B6 mov rdi,r8
22A75B9 mov rsi,rdx
22A75BC mov rbx,rcx
22A75BF jne short 00000000022A75F8h
22A75C1 lea rcx,[6EA3CC8h]
22A75C8 call 00000000007631B0h
22A75CD lea rcx,[6EDD248h]
22A75D4 call 00000000007631B0h
22A75D9 lea rcx,[6E87988h]
22A75E0 call 00000000007631B0h
22A75E5 lea rcx,[6ECD488h]
22A75EC call 00000000007631B0h
22A75F1 mov byte ptr [724D99Bh],1
22A75F8 xor edx,edx
22A75FA mov ecx,1309h
22A75FF call 00000000028468F0h
22A7604 test al,al
22A7606 jne near ptr 00000000022A7705h
22A760C mov rcx,[6ECD488h]
22A7613 call 00000000006FACF0h
22A7618 mov rbx,rax
22A761B test rax,rax
22A761E je near ptr 00000000022A7740h
22A7624 xor edx,edx
22A7626 mov rcx,rax
22A7629 call 00000000007FE7D0h
22A762E lea rcx,[rbx+10h]
22A7632 mov [rbx+10h],rdi
22A7636 mov rdx,rdi
22A7639 call 0000000000762CD0h
22A763E mov rcx,[6EA3CC8h]
22A7645 mov rax,[rcx+20h]
22A7649 test byte ptr [rax+132h],1
22A7650 jne short 00000000022A765Ah
22A7652 mov rcx,rax
22A7655 call 00000000006E70D0h
22A765A mov rax,[rax+0C0h]
22A7661 mov rax,[rax]
22A7664 test byte ptr [rax+132h],1
22A766B jne short 00000000022A7675h
22A766D mov rcx,rax
22A7670 call 00000000006E70D0h
22A7675 mov rax,[rax+0B8h]
22A767C mov rcx,[rax]
22A767F test rcx,rcx
22A7682 je near ptr 00000000022A7740h
22A7688 mov rcx,[rcx+38h]
22A768C test rcx,rcx
22A768F je near ptr 00000000022A7740h
22A7695 mov r8,[rcx]
22A7698 mov rdx,rsi
22A769B mov rax,[r8+178h]
22A76A2 mov r8,[r8+180h]
22A76A9 call rax
22A76AB cmp qword ptr [rbx+10h],0
22A76B0 mov rsi,rax
22A76B3 je short 00000000022A76F5h
22A76B5 mov rcx,[6EDD248h]
22A76BC call 00000000006FACF0h
22A76C1 mov rdi,rax
22A76C4 test rax,rax
22A76C7 je short 00000000022A7740h
22A76C9 mov r8,[6E87988h]
22A76D0 xor r9d,r9d
22A76D3 mov rdx,rbx
22A76D6 mov rcx,rax
22A76D9 call 00000000007CD9E0h
22A76DE test rsi,rsi
22A76E1 je short 00000000022A7740h
22A76E3 xor r9d,r9d
