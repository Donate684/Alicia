FUNCTION _Handle_SelfSceneInfo 22A6810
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
22A691A call 000000000273D990h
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
22A76E6 mov r8,rdi
22A76E9 mov rcx,rsi
22A76EC lea edx,[r9+15h]
22A76F0 call 000000000459AEC0h
22A76F5 mov rbx,[rsp+40h]
22A76FA mov rsi,[rsp+48h]
22A76FF add rsp,30h
22A7703 pop rdi
22A7704 ret
22A7705 xor edx,edx
22A7707 mov ecx,1309h
22A770C call 00000000028467E0h
22A7711 test rax,rax
22A7714 je short 00000000022A7740h
22A7716 mov r9,rdi
22A7719 mov qword ptr [rsp+20h],0
22A7722 mov r8,rsi
22A7725 mov rdx,rbx
22A7728 mov rcx,rax
22A772B call 00000000012FA440h
22A7730 mov rbx,[rsp+40h]
22A7735 mov rsi,[rsp+48h]
22A773A add rsp,30h
22A773E pop rdi
22A773F ret
22A7740 call 0000000000763330h
22A7745 int 3
22A7746 int 3
22A7747 int 3
22A7748 int 3
22A7749 int 3
22A774A int 3
22A774B int 3
22A774C int 3
22A774D int 3
22A774E int 3
22A774F int 3
22A7750 mov [rsp+8],rbx
22A7755 mov [rsp+10h],rsi
22A775A push rdi
22A775B sub rsp,30h
22A775F cmp byte ptr [724D997h],0
22A7766 mov rdi,r8
22A7769 mov rsi,rdx
22A776C mov rbx,rcx
22A776F jne short 00000000022A77A8h
22A7771 lea rcx,[6EA3CC8h]
22A7778 call 00000000007631B0h
22A777D lea rcx,[6EDD248h]
22A7784 call 00000000007631B0h
22A7789 lea rcx,[6E87740h]
22A7790 call 00000000007631B0h
22A7795 lea rcx,[6ECD240h]
22A779C call 00000000007631B0h
22A77A1 mov byte ptr [724D997h],1
22A77A8 xor edx,edx
22A77AA mov ecx,1303h
22A77AF call 00000000028468F0h
22A77B4 test al,al
22A77B6 jne near ptr 00000000022A78B5h
22A77BC mov rcx,[6ECD240h]
22A77C3 call 00000000006FACF0h
22A77C8 mov rbx,rax
22A77CB test rax,rax
22A77CE je near ptr 00000000022A78F0h
22A77D4 xor edx,edx
22A77D6 mov rcx,rax
22A77D9 call 00000000007FE7D0h
22A77DE lea rcx,[rbx+10h]
22A77E2 mov [rbx+10h],rdi
22A77E6 mov rdx,rdi
22A77E9 call 0000000000762CD0h
22A77EE mov rcx,[6EA3CC8h]
22A77F5 mov rax,[rcx+20h]
22A77F9 test byte ptr [rax+132h],1
22A7800 jne short 00000000022A780Ah
22A7802 mov rcx,rax
22A7805 call 00000000006E70D0h
22A780A mov rax,[rax+0C0h]
22A7811 mov rax,[rax]
22A7814 test byte ptr [rax+132h],1
22A781B jne short 00000000022A7825h
22A781D mov rcx,rax
22A7820 call 00000000006E70D0h
22A7825 mov rax,[rax+0B8h]
22A782C mov rcx,[rax]
22A782F test rcx,rcx
22A7832 je near ptr 00000000022A78F0h
22A7838 mov rcx,[rcx+38h]
22A783C test rcx,rcx
22A783F je near ptr 00000000022A78F0h
22A7845 mov r8,[rcx]
22A7848 mov rdx,rsi
22A784B mov rax,[r8+178h]
22A7852 mov r8,[r8+180h]
22A7859 call rax
22A785B cmp qword ptr [rbx+10h],0
22A7860 mov rsi,rax
22A7863 je short 00000000022A78A5h
22A7865 mov rcx,[6EDD248h]
22A786C call 00000000006FACF0h
22A7871 mov rdi,rax
22A7874 test rax,rax
22A7877 je short 00000000022A78F0h
22A7879 mov r8,[6E87740h]
22A7880 xor r9d,r9d
22A7883 mov rdx,rbx
22A7886 mov rcx,rax
22A7889 call 00000000007CD9E0h
22A788E test rsi,rsi
22A7891 je short 00000000022A78F0h
22A7893 xor r9d,r9d
22A7896 mov r8,rdi
22A7899 mov rcx,rsi
22A789C lea edx,[r9+15h]
22A78A0 call 000000000459AEC0h
22A78A5 mov rbx,[rsp+40h]
22A78AA mov rsi,[rsp+48h]
22A78AF add rsp,30h
22A78B3 pop rdi
22A78B4 ret
22A78B5 xor edx,edx
22A78B7 mov ecx,1303h
22A78BC call 00000000028467E0h
22A78C1 test rax,rax
22A78C4 je short 00000000022A78F0h
22A78C6 mov r9,rdi
22A78C9 mov qword ptr [rsp+20h],0
22A78D2 mov r8,rsi
22A78D5 mov rdx,rbx
22A78D8 mov rcx,rax
22A78DB call 00000000012FA440h
22A78E0 mov rbx,[rsp+40h]
22A78E5 mov rsi,[rsp+48h]
22A78EA add rsp,30h
22A78EE pop rdi
22A78EF ret
22A78F0 call 0000000000763330h
22A78F5 int 3
22A78F6 int 3
22A78F7 int 3
22A78F8 int 3
22A78F9 int 3
22A78FA int 3
22A78FB int 3
22A78FC int 3
22A78FD int 3
22A78FE int 3
22A78FF int 3
22A7900 push rbx
22A7902 sub rsp,20h
22A7906 cmp byte ptr [724D9A3h],0
22A790D jne short 00000000022A7946h
22A790F lea rcx,[6F0D6C0h]
22A7916 call 00000000007631B0h
22A791B lea rcx,[6F3CB88h]
22A7922 call 00000000007631B0h
22A7927 lea rcx,[6DEDB28h]
22A792E call 00000000007631B0h
22A7933 lea rcx,[6F56E60h]
22A793A call 00000000007631B0h
22A793F mov byte ptr [724D9A3h],1
22A7946 mov rcx,[6DEDB28h]
22A794D call 00000000006FACF0h
22A7952 mov rbx,rax
22A7955 test rax,rax
22A7958 je short 00000000022A79CCh
22A795A mov rdx,[6F3CB88h]
22A7961 mov rcx,rax
22A7964 call 000000000325F990h
22A7969 mov rcx,[6F0D6C0h]
22A7970 mov rdx,[rcx+0B8h]
22A7977 mov [rdx],rbx
22A797A mov rdx,rbx
22A797D mov rcx,[6F0D6C0h]
22A7984 mov rcx,[rcx+0B8h]
22A798B call 0000000000762CD0h
22A7990 mov rax,[6F0D6C0h]
22A7997 mov rcx,[rax+0B8h]
22A799E mov rax,[6F56E60h]
22A79A5 mov [rcx+8],rax
22A79A9 mov rax,[6F0D6C0h]
22A79B0 mov rdx,[6F56E60h]
22A79B7 mov rcx,[rax+0B8h]
22A79BE add rcx,8
22A79C2 add rsp,20h
22A79C6 pop rbx
22A79C7 jmp near ptr 0000000000762CD0h
22A79CC call 0000000000763330h
22A79D1 int 3
22A79D2 int 3
22A79D3 int 3
22A79D4 int 3
22A79D5 int 3
22A79D6 int 3
22A79D7 int 3
22A79D8 int 3
22A79D9 int 3
22A79DA int 3
22A79DB int 3
22A79DC int 3
22A79DD int 3
22A79DE int 3
22A79DF int 3
22A79E0 mov [rsp+8],rbx
22A79E5 push rdi
22A79E6 sub rsp,20h
22A79EA cmp byte ptr [724D95Ch],0
22A79F1 mov rbx,rcx
22A79F4 jne short 00000000022A7A45h
22A79F6 lea rcx,[6E572E0h]
22A79FD call 00000000007631B0h
22A7A02 lea rcx,[6E589B0h]
22A7A09 call 00000000007631B0h
22A7A0E lea rcx,[6E57C00h]
22A7A15 call 00000000007631B0h
22A7A1A lea rcx,[6E55510h]
22A7A21 call 00000000007631B0h
22A7A26 lea rcx,[6E552C8h]
22A7A2D call 00000000007631B0h
22A7A32 lea rcx,[6E55758h]
22A7A39 call 00000000007631B0h
22A7A3E mov byte ptr [724D95Ch],1
22A7A45 mov byte ptr [rbx+30h],1
22A7A49 mov rcx,[6E55510h]
22A7A50 call 00000000006FACF0h
22A7A55 mov rdi,rax
22A7A58 test rax,rax
22A7A5B je near ptr 00000000022A7AFAh
22A7A61 mov rdx,[6E57C00h]
22A7A68 mov rcx,rax
22A7A6B call 000000000325F990h
22A7A70 lea rcx,[rbx+38h]
22A7A74 mov [rbx+38h],rdi
22A7A78 mov rdx,rdi
22A7A7B call 0000000000762CD0h
22A7A80 mov rcx,[6E552C8h]
22A7A87 call 00000000006FACF0h
22A7A8C mov rdi,rax
22A7A8F test rax,rax
22A7A92 je short 00000000022A7AFAh
22A7A94 mov rdx,[6E572E0h]
22A7A9B mov rcx,rax
22A7A9E call 000000000325F990h
22A7AA3 lea rcx,[rbx+40h]
22A7AA7 mov [rbx+40h],rdi
22A7AAB mov rdx,rdi
22A7AAE call 0000000000762CD0h
22A7AB3 mov rcx,[6E55758h]
22A7ABA call 00000000006FACF0h
22A7ABF mov rdi,rax
22A7AC2 test rax,rax
22A7AC5 je short 00000000022A7AFAh
22A7AC7 mov rdx,[6E589B0h]
22A7ACE mov rcx,rax
22A7AD1 call 000000000325F990h
22A7AD6 lea rcx,[rbx+48h]
22A7ADA mov [rbx+48h],rdi
22A7ADE mov rdx,rdi
22A7AE1 call 0000000000762CD0h
22A7AE6 xor edx,edx
22A7AE8 mov rcx,rbx
22A7AEB mov rbx,[rsp+30h]
22A7AF0 add rsp,20h
22A7AF4 pop rdi
22A7AF5 jmp near ptr 000000000087C630h ; .ctor
22A7AFA call 0000000000763330h
22A7AFF int 3
22A7B00 xor edx,edx
22A7B02 mov dword ptr [rcx+38h],0FFFFFFFFh
22A7B09 jmp near ptr 00000000007FE7D0h
22A7B0E int 3
22A7B0F int 3
22A7B10 mov [rsp+8],rbx
22A7B15 push rdi
22A7B16 sub rsp,20h
22A7B1A cmp byte ptr [724D9ABh],0
22A7B21 mov rbx,rcx
22A7B24 jne short 00000000022A7B5Dh
22A7B26 lea rcx,[6DEDCD8h]
22A7B2D call 00000000007631B0h
22A7B32 lea rcx,[6DF55B0h]
22A7B39 call 00000000007631B0h
22A7B3E lea rcx,[6DF63F8h]
22A7B45 call 00000000007631B0h
22A7B4A lea rcx,[6DF61B0h]
22A7B51 call 00000000007631B0h
22A7B56 mov byte ptr [724D9ABh],1
22A7B5D mov dword ptr [rbx+14h],0FFFFFFFFh
22A7B64 mov rcx,[6DF61B0h]
22A7B6B call 00000000006FACF0h
22A7B70 mov rdi,rax
22A7B73 test rax,rax
22A7B76 je short 00000000022A7BF3h
22A7B78 mov rdx,[6DEDCD8h]
22A7B7F mov rcx,rax
22A7B82 call 000000000325F990h
22A7B87 lea rcx,[rbx+18h]
22A7B8B mov [rbx+18h],rdi
22A7B8F mov rdx,rdi
22A7B92 call 0000000000762CD0h
22A7B97 mov rcx,[6DF63F8h]
22A7B9E call 00000000006FACF0h
22A7BA3 mov rdi,rax
22A7BA6 test rax,rax
22A7BA9 je short 00000000022A7BF3h
22A7BAB mov rdx,[6DF55B0h]
22A7BB2 mov rcx,rax
22A7BB5 call 000000000325F990h
22A7BBA lea rcx,[rbx+20h]
22A7BBE mov [rbx+20h],rdi
22A7BC2 mov rdx,rdi
22A7BC5 call 0000000000762CD0h
22A7BCA xor edx,edx
22A7BCC mov dword ptr [rbx+2Ch],3F800000h
22A7BD3 mov rcx,rbx
22A7BD6 mov dword ptr [rbx+38h],0FFFFFFFFh
22A7BDD mov dword ptr [rbx+50h],0FFFFFFFFh
22A7BE4 mov rbx,[rsp+30h]
22A7BE9 add rsp,20h
22A7BED pop rdi
22A7BEE jmp near ptr 00000000007FE7D0h
22A7BF3 call 0000000000763330h
22A7BF8 int 3
22A7BF9 int 3
22A7BFA int 3
22A7BFB int 3
22A7BFC int 3
22A7BFD int 3
22A7BFE int 3
22A7BFF int 3
22A7C00 mov [rsp+8],rbx
22A7C05 push rdi
22A7C06 sub rsp,20h
22A7C0A cmp byte ptr [724D9BCh],0
22A7C11 mov rdi,rdx
22A7C14 mov rbx,rcx
22A7C17 jne short 00000000022A7C2Ch
22A7C19 lea rcx,[6E07378h]
22A7C20 call 00000000007631B0h
22A7C25 mov byte ptr [724D9BCh],1
22A7C2C xor edx,edx
22A7C2E mov ecx,1137h
22A7C33 call 00000000028468F0h
22A7C38 test al,al
22A7C3A jne short 00000000022A7C5Eh
22A7C3C mov rcx,[rbx+40h]
22A7C40 test rcx,rcx
22A7C43 je short 00000000022A7C8Ah
22A7C45 mov r8,[6E07378h]
22A7C4C mov rdx,rdi
22A7C4F mov rbx,[rsp+30h]
22A7C54 add rsp,20h
22A7C58 pop rdi
22A7C59 jmp near ptr 000000000307B910h
22A7C5E xor edx,edx
22A7C60 mov ecx,1137h
22A7C65 call 00000000028467E0h
22A7C6A test rax,rax
22A7C6D je short 00000000022A7C8Ah
22A7C6F xor r9d,r9d
22A7C72 mov r8,rdi
22A7C75 mov rdx,rbx
22A7C78 mov rcx,rax
22A7C7B mov rbx,[rsp+30h]
22A7C80 add rsp,20h
22A7C84 pop rdi
22A7C85 jmp near ptr 00000000012FABA0h
22A7C8A call 0000000000763330h
22A7C8F int 3
22A7C90 mov [rsp+8],rbx
22A7C95 push rdi
22A7C96 sub rsp,20h
22A7C9A mov rbx,rdx
22A7C9D mov rdi,rcx
22A7CA0 xor edx,edx
22A7CA2 mov ecx,1347h
22A7CA7 call 00000000028468F0h
22A7CAC test al,al
22A7CAE jne short 00000000022A7CC8h
22A7CB0 xor r8d,r8d
22A7CB3 mov rdx,rbx
22A7CB6 mov rcx,rdi
22A7CB9 mov rbx,[rsp+30h]
22A7CBE add rsp,20h
22A7CC2 pop rdi
22A7CC3 jmp near ptr 00000000022A9D80h
22A7CC8 xor edx,edx
22A7CCA mov ecx,1347h
22A7CCF call 00000000028467E0h
22A7CD4 test rax,rax
22A7CD7 je short 00000000022A7CF4h
22A7CD9 xor r9d,r9d
22A7CDC mov r8,rbx
22A7CDF mov rdx,rdi
22A7CE2 mov rcx,rax
22A7CE5 mov rbx,[rsp+30h]
22A7CEA add rsp,20h
22A7CEE pop rdi
22A7CEF jmp near ptr 00000000012FB340h
22A7CF4 call 0000000000763330h
22A7CF9 int 3
22A7CFA int 3
22A7CFB int 3
22A7CFC int 3
22A7CFD int 3
22A7CFE int 3
22A7CFF int 3
22A7D00 mov [rsp+10h],rsi
22A7D05 push rdi
22A7D06 sub rsp,20h
22A7D0A cmp byte ptr [724D9BDh],0
22A7D11 mov rsi,rdx
22A7D14 mov rdi,rcx
22A7D17 jne short 00000000022A7D50h
22A7D19 lea rcx,[6F18570h]
22A7D20 call 00000000007631B0h
22A7D25 lea rcx,[6E49708h]
22A7D2C call 00000000007631B0h
22A7D31 lea rcx,[6EED640h]
22A7D38 call 00000000007631B0h
22A7D3D lea rcx,[6ED93E8h]
22A7D44 call 00000000007631B0h
22A7D49 mov byte ptr [724D9BDh],1
22A7D50 xor edx,edx
22A7D52 mov [rsp+30h],rbx
22A7D57 mov ecx,1348h
22A7D5C call 00000000028468F0h
22A7D61 test al,al
22A7D63 jne near ptr 00000000022A7E28h
22A7D69 xor r8d,r8d
22A7D6C mov rdx,rsi
22A7D6F mov rcx,rdi
22A7D72 call 00000000022A89D0h
22A7D77 mov rcx,[6EED640h]
22A7D7E mov rbx,rax
22A7D81 cmp dword ptr [rcx+0E0h],0
22A7D88 jne short 00000000022A7D8Fh
22A7D8A call 00000000006E3490h
22A7D8F xor r8d,r8d
22A7D92 xor edx,edx
22A7D94 mov rcx,rbx
22A7D97 call 0000000005720AF0h
22A7D9C test al,al
22A7D9E jne short 00000000022A7DDCh
22A7DA0 test rbx,rbx
22A7DA3 je near ptr 00000000022A7E59h
22A7DA9 mov rax,[rbx+40h]
22A7DAD test rax,rax
22A7DB0 je near ptr 00000000022A7E59h
22A7DB6 cmp byte ptr [rax+21h],0
22A7DBA je short 00000000022A7DECh
22A7DBC mov rcx,[rdi+48h]
22A7DC0 xor r8d,r8d
22A7DC3 mov rdx,rsi
22A7DC6 call 0000000004301770h
22A7DCB test al,al
22A7DCD je short 00000000022A7DDCh
22A7DCF xor r8d,r8d
22A7DD2 mov dl,1
22A7DD4 mov rcx,rdi
22A7DD7 call 00000000022AA2F0h
22A7DDC mov rbx,[rsp+30h]
22A7DE1 mov rsi,[rsp+38h]
22A7DE6 add rsp,20h
22A7DEA pop rdi
22A7DEB ret
22A7DEC mov rcx,[6E49708h]
22A7DF3 cmp dword ptr [rcx+0E0h],0
22A7DFA jne short 00000000022A7E01h
22A7DFC call 00000000006E3490h
22A7E01 mov r9,[6F18570h]
22A7E08 mov r8,rsi
22A7E0B mov rdx,[6ED93E8h]
22A7E12 mov cl,20h
22A7E14 mov rbx,[rsp+30h]
22A7E19 mov rsi,[rsp+38h]
22A7E1E add rsp,20h
22A7E22 pop rdi
22A7E23 jmp near ptr 0000000002C623F0h
22A7E28 xor edx,edx
22A7E2A mov ecx,1348h
22A7E2F call 00000000028467E0h
22A7E34 test rax,rax
22A7E37 je short 00000000022A7E59h
22A7E39 xor r9d,r9d
22A7E3C mov r8,rsi
22A7E3F mov rdx,rdi
22A7E42 mov rcx,rax
22A7E45 mov rbx,[rsp+30h]
22A7E4A mov rsi,[rsp+38h]
22A7E4F add rsp,20h
22A7E53 pop rdi
22A7E54 jmp near ptr 00000000012FB340h
22A7E59 call 0000000000763330h
22A7E5E int 3
22A7E5F int 3
22A7E60 push rbx
22A7E62 sub rsp,20h
22A7E66 mov rbx,rcx
22A7E69 xor edx,edx
22A7E6B mov ecx,1346h
22A7E70 call 00000000028468F0h
22A7E75 xor edx,edx
22A7E77 test al,al
22A7E79 jne short 00000000022A7E88h
22A7E7B mov rcx,rbx
22A7E7E add rsp,20h
22A7E82 pop rbx
22A7E83 jmp near ptr 00000000022A9710h
22A7E88 mov ecx,1346h
22A7E8D call 00000000028467E0h
22A7E92 test rax,rax
22A7E95 je short 00000000022A7EAAh
22A7E97 xor r8d,r8d
22A7E9A mov rdx,rbx
22A7E9D mov rcx,rax
22A7EA0 add rsp,20h
22A7EA4 pop rbx
22A7EA5 jmp near ptr 00000000012EFA00h
22A7EAA call 0000000000763330h
22A7EAF int 3
22A7EB0 push rbx
22A7EB2 sub rsp,20h
22A7EB6 cmp byte ptr [724D9ADh],0
22A7EBD mov rbx,rcx
22A7EC0 jne short 00000000022A7F11h
22A7EC2 lea rcx,[6EEC278h]
22A7EC9 call 00000000007631B0h
22A7ECE lea rcx,[6EBB2C8h]
22A7ED5 call 00000000007631B0h
22A7EDA lea rcx,[6E95428h]
22A7EE1 call 00000000007631B0h
22A7EE6 lea rcx,[6E96AF8h]
22A7EED call 00000000007631B0h
22A7EF2 lea rcx,[6E5CC18h]
22A7EF9 call 00000000007631B0h
22A7EFE lea rcx,[6E5CE60h]
22A7F05 call 00000000007631B0h
22A7F0A mov byte ptr [724D9ADh],1
22A7F11 mov [rsp+30h],rsi
22A7F16 xor edx,edx
22A7F18 mov ecx,1320h
22A7F1D mov [rsp+38h],rdi
22A7F22 call 00000000028468F0h
22A7F27 test al,al
22A7F29 jne near ptr 00000000022A809Fh
22A7F2F xor r8d,r8d
22A7F32 mov dl,1
22A7F34 mov rcx,rbx
22A7F37 call 000000000205BF60h
22A7F3C xor ecx,ecx
22A7F3E call 000000000205B310h
22A7F43 mov rcx,[6EEC278h]
22A7F4A mov rsi,rax
22A7F4D call 00000000006FACF0h
22A7F52 mov rdi,rax
22A7F55 test rax,rax
22A7F58 je near ptr 00000000022A80CDh
22A7F5E mov r8,[6E5CE60h]
22A7F65 xor r9d,r9d
22A7F68 mov rdx,rbx
22A7F6B mov rcx,rax
22A7F6E call 00000000007CD9E0h
22A7F73 test rsi,rsi
22A7F76 je near ptr 00000000022A80CDh
22A7F7C mov r9,[6E95428h]
22A7F83 mov r8,rdi
22A7F86 mov edx,5
22A7F8B mov rcx,rsi
22A7F8E call 00000000028BDB70h
22A7F93 xor ecx,ecx
22A7F95 call 000000000205B310h
22A7F9A mov rcx,[6EEC278h]
22A7FA1 mov rsi,rax
22A7FA4 call 00000000006FACF0h
22A7FA9 mov rdi,rax
22A7FAC test rax,rax
22A7FAF je near ptr 00000000022A80CDh
22A7FB5 mov r8,[6E5CE60h]
22A7FBC xor r9d,r9d
22A7FBF mov rdx,rbx
22A7FC2 mov rcx,rax
22A7FC5 call 00000000007CD9E0h
22A7FCA test rsi,rsi
22A7FCD je near ptr 00000000022A80CDh
22A7FD3 mov r9,[6E95428h]
22A7FDA mov r8,rdi
22A7FDD mov edx,4
22A7FE2 mov rcx,rsi
22A7FE5 call 00000000028BDB70h
22A7FEA xor ecx,ecx
22A7FEC call 000000000205B310h
22A7FF1 mov rcx,[6EEC278h]
22A7FF8 mov rsi,rax
22A7FFB call 00000000006FACF0h
22A8000 mov rdi,rax
22A8003 test rax,rax
22A8006 je near ptr 00000000022A80CDh
22A800C mov r8,[6E5CE60h]
22A8013 xor r9d,r9d
22A8016 mov rdx,rbx
22A8019 mov rcx,rax
22A801C call 00000000007CD9E0h
22A8021 test rsi,rsi
22A8024 je near ptr 00000000022A80CDh
22A802A mov r9,[6E95428h]
22A8031 mov r8,rdi
22A8034 mov edx,6
22A8039 mov rcx,rsi
22A803C call 00000000028BDB70h
22A8041 xor ecx,ecx
22A8043 call 000000000205B310h
22A8048 mov rcx,[6EBB2C8h]
22A804F mov rsi,rax
22A8052 call 00000000006FACF0h
22A8057 mov rdi,rax
22A805A test rax,rax
22A805D je short 00000000022A80CDh
22A805F mov r8,[6E5CC18h]
22A8066 xor r9d,r9d
22A8069 mov rdx,rbx
22A806C mov rcx,rax
22A806F call 00000000007CD260h
22A8074 test rsi,rsi
22A8077 je short 00000000022A80CDh
22A8079 mov r9,[6E96AF8h]
22A8080 mov r8,rdi
22A8083 mov edx,1
22A8088 mov rcx,rsi
22A808B mov rdi,[rsp+38h]
22A8090 mov rsi,[rsp+30h]
22A8095 add rsp,20h
22A8099 pop rbx
22A809A jmp near ptr 0000000003ED3BE0h
22A809F xor edx,edx
22A80A1 mov ecx,1320h
22A80A6 call 00000000028467E0h
22A80AB test rax,rax
22A80AE je short 00000000022A80CDh
22A80B0 xor r8d,r8d
22A80B3 mov rdx,rbx
22A80B6 mov rcx,rax
22A80B9 mov rdi,[rsp+38h]
22A80BE mov rsi,[rsp+30h]
22A80C3 add rsp,20h
22A80C7 pop rbx
22A80C8 jmp near ptr 00000000012EFA00h
22A80CD call 0000000000763330h
22A80D2 int 3
22A80D3 int 3
22A80D4 int 3
22A80D5 int 3
22A80D6 int 3
22A80D7 int 3
22A80D8 int 3
22A80D9 int 3
22A80DA int 3
22A80DB int 3
22A80DC int 3
22A80DD int 3
22A80DE int 3
22A80DF int 3
22A80E0 mov [rsp+10h],rbx
22A80E5 mov [rsp+18h],rsi
22A80EA mov [rsp+20h],rdi
22A80EF mov [rsp+8],rcx
22A80F4 push r14
22A80F6 sub rsp,90h
