FUNCTION _SpawnNewCharacters 27441E0
27441E0 push rbx
27441E2 sub rsp,20h
27441E6 cmp byte ptr [724FAE0h],0
27441ED mov rbx,rcx
27441F0 jne short 0000000002744241h
27441F2 lea rcx,[6E7D4E8h]
27441F9 call 00000000007631B0h
27441FE lea rcx,[6F05EE8h]
2744205 call 00000000007631B0h
274420A lea rcx,[6F07A48h]
2744211 call 00000000007631B0h
2744216 lea rcx,[6E9EF50h]
274421D call 00000000007631B0h
2744222 lea rcx,[6E9F198h]
2744229 call 00000000007631B0h
274422E lea rcx,[6E1B340h]
2744235 call 00000000007631B0h
274423A mov byte ptr [724FAE0h],1
2744241 mov [rsp+30h],rbp
2744246 xor edx,edx
2744248 mov [rsp+38h],rsi
274424D mov ecx,12AAh
2744252 mov [rsp+40h],rdi
2744257 mov [rsp+48h],r14
274425C call 00000000028468F0h
2744261 xor edx,edx
2744263 test al,al
2744265 jne near ptr 00000000027443ECh
274426B mov rcx,rbx
274426E call 00000000027401F0h ; _ClearUnusedCharacters
2744273 xor edx,edx
2744275 mov rcx,rbx
2744278 call 00000000027426D0h ; _RefreshCharacterInst
274427D test al,al
274427F je short 00000000027442A2h
2744281 mov rax,[rbx+30h]
2744285 test rax,rax
2744288 je near ptr 000000000274440Bh
274428E cmp dword ptr [rax+50h],2
2744292 jne short 00000000027442A2h
2744294 mov rcx,[6E1B340h]
274429B xor edx,edx
274429D call 0000000001D97E50h
27442A2 xor edx,edx
27442A4 mov rcx,rbx
27442A7 call 000000000273E160h ; RefreshMembers
27442AC xor edx,edx
27442AE mov rcx,rbx
27442B1 call 0000000002743310h ; _ResetCharacterState
27442B6 mov rax,[rbx+30h]
27442BA xor edi,edi
27442BC test rax,rax
27442BF je near ptr 000000000274440Bh
27442C5 mov rax,[rax+58h]
27442C9 test rax,rax
27442CC je near ptr 000000000274440Bh
27442D2 mov r14d,[rax+18h]
27442D6 test r14d,r14d
27442D9 jle short 000000000274434Ch
27442DB nop dword ptr [rax+rax]
27442E0 mov rcx,[6F07A48h]
27442E7 cmp dword ptr [rcx+0E0h],0
27442EE jne short 00000000027442F5h
27442F0 call 00000000006E3490h
27442F5 xor ecx,ecx
27442F7 call 000000000284CDC0h ; get_remoteFactoryManager
27442FC mov rcx,[rbx+30h]
2744300 mov rsi,rax
2744303 test rcx,rcx
2744306 je near ptr 000000000274440Bh
274430C mov rbp,[rcx+18h]
2744310 mov rcx,[rcx+58h]
2744314 test rcx,rcx
2744317 je near ptr 000000000274440Bh
274431D mov r8,[6E9F198h]
2744324 mov edx,edi
2744326 call 0000000003640610h
274432B test rsi,rsi
274432E je near ptr 000000000274440Bh
2744334 xor r9d,r9d
2744337 mov r8,rax
274433A mov rdx,rbp
274433D mov rcx,rsi
2744340 call 0000000002379030h ; OnUpdateFactoryDivisionUnlock
2744345 inc edi
2744347 cmp edi,r14d
274434A jl short 00000000027442E0h
274434C mov rax,[rbx+30h]
2744350 test rax,rax
2744353 je near ptr 000000000274440Bh
2744359 cmp dword ptr [rax+50h],1
274435D jne short 00000000027443BFh
274435F mov rcx,[6E7D4E8h]
2744366 cmp dword ptr [rcx+0E0h],0
274436D jne short 0000000002744374h
274436F call 00000000006E3490h
2744374 movss xmm0,dword ptr [5A3B910h]
274437C xor r9d,r9d
274437F xor edx,edx
2744381 lea r8d,[r9+2]
2744385 call 000000000260E360h
274438A mov rdi,rax
274438D test rax,rax
2744390 je short 000000000274440Bh
2744392 mov dword ptr [rax+4Ch],1
2744399 mov rcx,[6F05EE8h]
27443A0 cmp dword ptr [rcx+0E0h],0
27443A7 jne short 00000000027443AEh
27443A9 call 00000000006E3490h
27443AE xor edx,edx
27443B0 mov rcx,rdi
27443B3 call 00000000023E7B00h ; ShowBlackScreen
27443B8 xor ecx,ecx
27443BA call 000000000230FEA0h
27443BF lea rcx,[rbx+30h]
27443C3 mov qword ptr [rbx+30h],0
27443CB xor edx,edx
27443CD call 0000000000762CD0h
27443D2 mov r14,[rsp+48h]
27443D7 mov rdi,[rsp+40h]
27443DC mov rsi,[rsp+38h]
27443E1 mov rbp,[rsp+30h]
27443E6 add rsp,20h
27443EA pop rbx
27443EB ret
27443EC mov ecx,12AAh
27443F1 call 00000000028467E0h
27443F6 test rax,rax
27443F9 je short 000000000274440Bh
27443FB xor r8d,r8d
27443FE mov rdx,rbx
2744401 mov rcx,rax
2744404 call 00000000012EFA00h
2744409 jmp short 00000000027443D2h
274440B call 0000000000763330h
2744410 int 3
2744411 int 3
2744412 int 3
2744413 int 3
2744414 int 3
2744415 int 3
2744416 int 3
2744417 int 3
2744418 int 3
2744419 int 3
274441A int 3
274441B int 3
274441C int 3
274441D int 3
274441E int 3
274441F int 3
2744420 push rbp
2744422 sub rsp,30h
2744426 cmp byte ptr [724FAEEh],0
274442D mov rbp,rcx
2744430 jne short 0000000002744475h
2744432 lea rcx,[6F07A48h]
2744439 call 00000000007631B0h
274443E lea rcx,[6EC8A18h]
2744445 call 00000000007631B0h
274444A lea rcx,[6EC8C60h]
2744451 call 00000000007631B0h
2744456 lea rcx,[6F3CC48h]
274445D call 00000000007631B0h
2744462 lea rcx,[6E944E0h]
2744469 call 00000000007631B0h
274446E mov byte ptr [724FAEEh],1
2744475 mov [rsp+40h],rbx
274447A xor edx,edx
274447C mov [rsp+48h],rsi
2744481 mov ecx,0F2Bh
2744486 mov [rsp+50h],rdi
274448B mov [rsp+58h],r14
2744490 call 00000000028468F0h
2744495 test al,al
2744497 jne near ptr 0000000002744569h
274449D mov rcx,[6F07A48h]
27444A4 cmp dword ptr [rcx+0E0h],0
27444AB jne short 00000000027444B2h
27444AD call 00000000006E3490h
27444B2 xor ecx,ecx
27444B4 call 000000000284CC60h ; get_player
27444B9 test rax,rax
27444BC je near ptr 00000000027445A2h
27444C2 mov rsi,[rax+30h]
27444C6 test rsi,rsi
27444C9 je near ptr 0000000002744588h
27444CF mov rcx,[rbp+18h]
27444D3 test rcx,rcx
27444D6 je near ptr 00000000027445A2h
27444DC mov r8d,[rcx+18h]
27444E0 xor r14d,r14d
27444E3 inc dword ptr [rcx+1Ch]
27444E6 mov [rcx+18h],r14d
27444EA test r8d,r8d
27444ED jle short 00000000027444FDh
27444EF mov rcx,[rcx+10h]
27444F3 xor r9d,r9d
27444F6 xor edx,edx
27444F8 call 00000000044EFED0h
27444FD mov eax,[rsi+38h]
2744500 mov edi,r14d
2744503 mov [rbp+50h],eax
2744506 mov ecx,r14d
2744509 nop dword ptr [rax]
2744510 mov rax,[rsi+28h]
2744514 test rax,rax
2744517 je near ptr 00000000027445A2h
274451D cmp ecx,[rax+18h]
2744520 jge short 0000000002744588h
2744522 mov rcx,[6E944E0h]
2744529 call 00000000006FACF0h
274452E mov rbx,rax
2744531 test rax,rax
2744534 je short 00000000027445A2h
2744536 xor r9d,r9d
2744539 mov [rsp+20h],r14
274453E mov r8,rsi
2744541 mov edx,edi
2744543 mov rcx,rax
2744546 call 0000000002744A00h
274454B mov rcx,[rbp+18h]
274454F test rcx,rcx
2744552 je short 00000000027445A2h
2744554 mov r8,[6EC8A18h]
274455B mov rdx,rbx
274455E call 00000000007CC810h
2744563 inc edi
2744565 mov ecx,edi
2744567 jmp short 0000000002744510h
2744569 xor edx,edx
274456B mov ecx,0F2Bh
2744570 call 00000000028467E0h
2744575 test rax,rax
2744578 je short 00000000027445A2h
274457A xor r8d,r8d
274457D mov rdx,rbp
2744580 mov rcx,rax
2744583 call 00000000012EFA00h
2744588 mov r14,[rsp+58h]
274458D mov rdi,[rsp+50h]
2744592 mov rsi,[rsp+48h]
2744597 mov rbx,[rsp+40h]
274459C add rsp,30h
27445A0 pop rbp
27445A1 ret
27445A2 call 0000000000763330h
27445A7 int 3
27445A8 int 3
27445A9 int 3
27445AA int 3
27445AB int 3
27445AC int 3
27445AD int 3
27445AE int 3
27445AF int 3
27445B0 mov [rsp+8],rbx
27445B5 push rdi
27445B6 sub rsp,20h
27445BA cmp byte ptr [724FAF6h],0
27445C1 mov rbx,rcx
27445C4 jne short 0000000002744615h
27445C6 lea rcx,[6F3BA38h]
27445CD call 00000000007631B0h
27445D2 lea rcx,[6E90ED0h]
27445D9 call 00000000007631B0h
27445DE lea rcx,[6EC87D0h]
27445E5 call 00000000007631B0h
27445EA lea rcx,[6E91818h]
27445F1 call 00000000007631B0h
27445F6 lea rcx,[6E6AF78h]
27445FD call 00000000007631B0h
2744602 lea rcx,[6F4FE00h]
2744609 call 00000000007631B0h
274460E mov byte ptr [724FAF6h],1
2744615 mov rcx,[6E6AF78h]
274461C call 00000000006FACF0h
2744621 mov rdi,rax
2744624 test rax,rax
2744627 je near ptr 00000000027446CDh
274462D mov rdx,[6EC87D0h]
2744634 mov rcx,rax
2744637 call 000000000325F990h
274463C lea rcx,[rbx+18h]
2744640 mov [rbx+18h],rdi
2744644 mov rdx,rdi
2744647 call 0000000000762CD0h
274464C mov rcx,[6F4FE00h]
2744653 call 00000000006FACF0h
2744658 mov rdi,rax
274465B test rax,rax
274465E je short 00000000027446CDh
2744660 mov rdx,[6E91818h]
2744667 mov rcx,rax
274466A call 000000000325F990h
274466F lea rcx,[rbx+28h]
2744673 mov [rbx+28h],rdi
2744677 mov rdx,rdi
274467A call 0000000000762CD0h
274467F mov rcx,[6E90ED0h]
2744686 call 00000000006FACF0h
274468B mov rdi,rax
274468E test rax,rax
2744691 je short 00000000027446CDh
2744693 mov rdx,[6F3BA38h]
274469A mov rcx,rax
274469D call 0000000003235C80h
27446A2 lea rcx,[rbx+38h]
27446A6 mov [rbx+38h],rdi
27446AA mov rdx,rdi
27446AD call 0000000000762CD0h
27446B2 xor edx,edx
27446B4 mov dword ptr [rbx+4Ch],3
27446BB mov rcx,rbx
27446BE mov rbx,[rsp+30h]
27446C3 add rsp,20h
27446C7 pop rdi
27446C8 jmp near ptr 000000000087C630h ; .ctor
27446CD call 0000000000763330h
27446D2 int 3
27446D3 int 3
27446D4 int 3
27446D5 int 3
27446D6 int 3
27446D7 int 3
27446D8 int 3
27446D9 int 3
27446DA int 3
27446DB int 3
27446DC int 3
27446DD int 3
27446DE int 3
27446DF int 3
27446E0 push rbx
27446E2 sub rsp,20h
27446E6 mov rbx,rcx
27446E9 xor edx,edx
27446EB mov ecx,3BD0h
27446F0 call 00000000028468F0h
27446F5 test al,al
27446F7 jne short 0000000002744704h
27446F9 mov eax,4
27446FE add rsp,20h
2744702 pop rbx
2744703 ret
2744704 xor edx,edx
2744706 mov ecx,3BD0h
274470B call 00000000028467E0h
2744710 test rax,rax
2744713 je short 0000000002744728h
2744715 xor r8d,r8d
2744718 mov rdx,rbx
274471B mov rcx,rax
274471E add rsp,20h
2744722 pop rbx
2744723 jmp near ptr 00000000012F1420h
2744728 call 0000000000763330h
274472D int 3
274472E int 3
274472F int 3
2744730 push rbx
2744732 sub rsp,20h
2744736 mov rbx,rcx
2744739 xor edx,edx
274473B mov ecx,62Eh
2744740 call 00000000028468F0h
2744745 test al,al
2744747 jne short 0000000002744766h
2744749 mov rax,[rbx+20h]
274474D test rax,rax
2744750 jne short 0000000002744760h
2744752 mov edx,[rbx+50h]
2744755 xor r8d,r8d
2744758 mov rcx,rbx
274475B call 000000000273C3E0h ; GetSquad
2744760 add rsp,20h
2744764 pop rbx
2744765 ret
2744766 xor edx,edx
2744768 mov ecx,62Eh
274476D call 00000000028467E0h
2744772 test rax,rax
2744775 je short 000000000274478Ah
2744777 xor r8d,r8d
274477A mov rdx,rbx
274477D mov rcx,rax
2744780 add rsp,20h
2744784 pop rbx
2744785 jmp near ptr 000000000281FB00h
274478A call 0000000000763330h
274478F int 3
2744790 push rbx
2744792 sub rsp,20h
2744796 mov rbx,rcx
2744799 xor edx,edx
274479B mov ecx,3A96h
27447A0 call 00000000028468F0h
27447A5 test al,al
27447A7 jne short 00000000027447B7h
27447A9 cmp qword ptr [rbx+20h],0
27447AE seta al
27447B1 add rsp,20h
27447B5 pop rbx
27447B6 ret
27447B7 xor edx,edx
27447B9 mov ecx,3A96h
27447BE call 00000000028467E0h
27447C3 test rax,rax
27447C6 je short 00000000027447DBh
27447C8 xor r8d,r8d
27447CB mov rdx,rbx
27447CE mov rcx,rax
27447D1 add rsp,20h
27447D5 pop rbx
27447D6 jmp near ptr 00000000012F0820h
27447DB call 0000000000763330h
27447E0 int 3
27447E1 int 3
27447E2 int 3
27447E3 int 3
27447E4 int 3
27447E5 int 3
27447E6 int 3
27447E7 int 3
27447E8 int 3
27447E9 int 3
27447EA int 3
27447EB int 3
27447EC int 3
27447ED int 3
27447EE int 3
27447EF int 3
27447F0 push rbx
27447F2 sub rsp,20h
27447F6 mov rbx,rcx
27447F9 xor edx,edx
27447FB mov ecx,868h
2744800 call 00000000028468F0h
2744805 xor edx,edx
2744807 test al,al
2744809 jne short 000000000274485Fh
274480B mov ecx,62Eh
2744810 call 00000000028468F0h
2744815 test al,al
2744817 jne short 0000000002744832h
2744819 mov rax,[rbx+20h]
274481D test rax,rax
2744820 jne short 0000000002744856h
2744822 mov edx,[rbx+50h]
2744825 xor r8d,r8d
2744828 mov rcx,rbx
274482B call 000000000273C3E0h ; GetSquad
2744830 jmp short 0000000002744851h
2744832 xor edx,edx
2744834 mov ecx,62Eh
2744839 call 00000000028467E0h
274483E test rax,rax
2744841 je short 0000000002744881h
2744843 xor r8d,r8d
2744846 mov rdx,rbx
2744849 mov rcx,rax
274484C call 000000000281FB00h
2744851 test rax,rax
2744854 je short 0000000002744881h
2744856 mov eax,[rax+14h]
2744859 add rsp,20h
274485D pop rbx
274485E ret
274485F mov ecx,868h
2744864 call 00000000028467E0h
2744869 test rax,rax
274486C je short 0000000002744881h
274486E xor r8d,r8d
2744871 mov rdx,rbx
2744874 mov rcx,rax
2744877 add rsp,20h
274487B pop rbx
274487C jmp near ptr 00000000012F1420h
2744881 call 0000000000763330h
2744886 int 3
2744887 int 3
2744888 int 3
2744889 int 3
274488A int 3
274488B int 3
274488C int 3
274488D int 3
274488E int 3
274488F int 3
2744890 push rbx
2744892 sub rsp,20h
2744896 mov rbx,rcx
2744899 xor edx,edx
274489B mov ecx,3BCFh
27448A0 call 00000000028468F0h
27448A5 xor edx,edx
27448A7 test al,al
27448A9 jne short 00000000027448FFh
27448AB mov ecx,62Eh
27448B0 call 00000000028468F0h
27448B5 test al,al
27448B7 jne short 00000000027448D2h
27448B9 mov rax,[rbx+20h]
27448BD test rax,rax
27448C0 jne short 00000000027448F6h
27448C2 mov edx,[rbx+50h]
27448C5 xor r8d,r8d
27448C8 mov rcx,rbx
27448CB call 000000000273C3E0h ; GetSquad
27448D0 jmp short 00000000027448F1h
27448D2 xor edx,edx
27448D4 mov ecx,62Eh
27448D9 call 00000000028467E0h
27448DE test rax,rax
27448E1 je short 0000000002744921h
27448E3 xor r8d,r8d
27448E6 mov rdx,rbx
27448E9 mov rcx,rax
27448EC call 000000000281FB00h
27448F1 test rax,rax
27448F4 je short 0000000002744921h
27448F6 mov eax,[rax+18h]
27448F9 add rsp,20h
27448FD pop rbx
27448FE ret
27448FF mov ecx,3BCFh
2744904 call 00000000028467E0h
2744909 test rax,rax
274490C je short 0000000002744921h
274490E xor r8d,r8d
2744911 mov rdx,rbx
2744914 mov rcx,rax
2744917 add rsp,20h
274491B pop rbx
274491C jmp near ptr 00000000012F1420h
2744921 call 0000000000763330h
2744926 int 3
2744927 int 3
2744928 int 3
2744929 int 3
274492A int 3
274492B int 3
274492C int 3
274492D int 3
274492E int 3
274492F int 3
2744930 push rbx
2744932 sub rsp,20h
2744936 cmp byte ptr [724FAC0h],0
274493D mov rbx,rcx
2744940 jne short 0000000002744955h
2744942 lea rcx,[6EC8EA8h]
2744949 call 00000000007631B0h
274494E mov byte ptr [724FAC0h],1
2744955 xor edx,edx
2744957 mov ecx,3BCEh
274495C call 00000000028468F0h
2744961 test al,al
2744963 jne short 0000000002744977h
2744965 mov rax,[rbx+18h]
2744969 test rax,rax
274496C je short 000000000274499Bh
274496E mov eax,[rax+18h]
2744971 add rsp,20h
2744975 pop rbx
2744976 ret
2744977 xor edx,edx
2744979 mov ecx,3BCEh
274497E call 00000000028467E0h
2744983 test rax,rax
2744986 je short 000000000274499Bh
2744988 xor r8d,r8d
274498B mov rdx,rbx
274498E mov rcx,rax
2744991 add rsp,20h
2744995 pop rbx
2744996 jmp near ptr 00000000012F1420h
274499B call 0000000000763330h
27449A0 int 3
27449A1 int 3
27449A2 int 3
27449A3 int 3
27449A4 int 3
27449A5 int 3
27449A6 int 3
27449A7 int 3
27449A8 int 3
27449A9 int 3
27449AA int 3
27449AB int 3
27449AC int 3
27449AD int 3
27449AE int 3
27449AF int 3
27449B0 push rbx
27449B2 sub rsp,20h
27449B6 mov rbx,rcx
27449B9 xor edx,edx
27449BB mov ecx,636h
27449C0 call 00000000028468F0h
27449C5 test al,al
27449C7 jne short 00000000027449D3h
27449C9 mov rax,[rbx+28h]
27449CD add rsp,20h
27449D1 pop rbx
27449D2 ret
27449D3 xor edx,edx
27449D5 mov ecx,636h
27449DA call 00000000028467E0h
27449DF test rax,rax
27449E2 je short 00000000027449F7h
27449E4 xor r8d,r8d
27449E7 mov rdx,rbx
27449EA mov rcx,rax
27449ED add rsp,20h
27449F1 pop rbx
27449F2 jmp near ptr 000000000281FE00h
27449F7 call 0000000000763330h
27449FC int 3
27449FD int 3
27449FE int 3
27449FF int 3
2744A00 mov [rsp+10h],rbx
2744A05 mov [rsp+20h],rsi
2744A0A mov [rsp+18h],r8
2744A0F mov [rsp+8],rcx
2744A14 push rdi
2744A15 push r12
2744A17 push r13
2744A19 push r14
2744A1B push r15
2744A1D sub rsp,70h
2744A21 mov r15,r8
2744A24 mov edi,edx
2744A26 mov r14,rcx
2744A29 cmp byte ptr [724FAF7h],0
2744A30 jne near ptr 0000000002744AC1h
2744A36 lea rcx,[6F12DC0h]
2744A3D call 00000000007631B0h
2744A42 lea rcx,[6F13000h]
2744A49 call 00000000007631B0h
2744A4E lea rcx,[6F13240h]
2744A55 call 00000000007631B0h
2744A5A lea rcx,[6F06D78h]
2744A61 call 00000000007631B0h
2744A66 lea rcx,[6F3D788h]
2744A6D call 00000000007631B0h
2744A72 lea rcx,[6F066A0h]
2744A79 call 00000000007631B0h
2744A7E lea rcx,[6F3D9C8h]
2744A85 call 00000000007631B0h
2744A8A lea rcx,[6F3DC08h]
2744A91 call 00000000007631B0h
2744A96 lea rcx,[6F3CE88h]
2744A9D call 00000000007631B0h
2744AA2 lea rcx,[6E76CB0h]
2744AA9 call 00000000007631B0h
2744AAE lea rcx,[6F3C1B0h]
2744AB5 call 00000000007631B0h
2744ABA mov byte ptr [724FAF7h],1
2744AC1 mov rcx,[6E76CB0h]
2744AC8 call 00000000006FACF0h
2744ACD mov rbx,rax
2744AD0 test rax,rax
2744AD3 je near ptr 0000000002744D35h
2744AD9 mov rdx,[6F066A0h]
2744AE0 mov rcx,rax
2744AE3 call 000000000325F990h
2744AE8 mov [r14+20h],rbx
2744AEC lea rcx,[r14+20h]
2744AF0 mov rdx,rbx
2744AF3 call 0000000000762CD0h
2744AF8 xor edx,edx
2744AFA mov rcx,r14
2744AFD call 00000000007FE7D0h
2744B02 mov [r14+10h],edi
2744B06 test r15,r15
2744B09 je near ptr 0000000002744D35h
2744B0F mov rcx,[r15+28h]
2744B13 test rcx,rcx
2744B16 je near ptr 0000000002744D35h
2744B1C mov r8,[6F3CE88h]
2744B23 mov edx,edi
2744B25 call 000000000325FC50h
2744B2A mov r12,rax
2744B2D mov [rsp+28h],rax
2744B32 mov r13,rax
2744B35 mov [rsp+30h],rax
2744B3A xor esi,esi
2744B3C mov edi,esi
2744B3E mov [rsp+20h],esi
2744B42 test rax,rax
2744B45 je near ptr 0000000002744D35h
2744B4B mov rdx,[rax+10h]
2744B4F test rdx,rdx
2744B52 je near ptr 0000000002744D35h
2744B58 mov r8,[6F3D788h]
2744B5F lea rcx,[rsp+40h]
2744B64 call 000000000325C410h
2744B69 movups xmm0,[rsp+40h]
2744B6E movups [rsp+58h],xmm0
2744B73 movsd xmm1,qword ptr [rsp+50h]
2744B79 movsd qword ptr [rsp+68h],xmm1
2744B7F mov [rsp+40h],rsi
2744B84 lea rbx,[rsp+58h]
2744B89 mov [rsp+48h],rbx
2744B8E xchg ax,ax
2744B90 mov rdx,[6F13000h]
2744B97 lea rcx,[rsp+58h]
2744B9C call 0000000003D2B190h
2744BA1 test al,al
2744BA3 je short 0000000002744BD7h
2744BA5 mov rcx,[r12+18h]
2744BAA mov rax,[rsp+68h]
2744BAF test rax,rax
2744BB2 je near ptr 0000000002744D29h
2744BB8 cmp rcx,[rax+10h]
2744BBC je short 0000000002744BC6h
2744BBE inc edi
2744BC0 mov [rsp+20h],edi
2744BC4 jmp short 0000000002744B90h
2744BC6 mov rdx,[6F12DC0h]
2744BCD mov rcx,rbx
2744BD0 call 00000000007FE7D0h
2744BD5 jmp short 0000000002744C25h
2744BD7 mov rdx,[6F12DC0h]
2744BDE mov rcx,rbx
2744BE1 call 00000000007FE7D0h
2744BE6 jmp short 0000000002744C25h
2744BE8 mov rdx,[6F12DC0h]
2744BEF mov rcx,[rsp+48h]
2744BF4 call 00000000007FE7D0h
2744BF9 mov rcx,[rsp+40h]
2744BFE test rcx,rcx
2744C01 jne near ptr 0000000002744D2Fh
2744C07 xor esi,esi
2744C09 mov r14,[rsp+0A0h]
2744C11 mov r13,[rsp+30h]
2744C16 mov edi,[rsp+20h]
2744C1A mov r15,[rsp+0B0h]
2744C22 mov r12,r13
2744C25 mov [r14+14h],edi
2744C29 test edi,edi
2744C2B js short 0000000002744C3Fh
2744C2D mov rax,[r13+10h]
2744C31 test rax,rax
2744C34 je near ptr 0000000002744D35h
2744C3A cmp edi,[rax+18h]
2744C3D jl short 0000000002744C43h
2744C3F mov [r14+14h],esi
2744C43 mov edi,esi
2744C45 nop word ptr [rax+rax]
2744C50 mov rax,[r12+10h]
2744C55 test rax,rax
2744C58 je near ptr 0000000002744D35h
2744C5E cmp esi,[rax+18h]
2744C61 jge near ptr 0000000002744D0Fh
2744C67 mov r8,[6F3DC08h]
2744C6E mov edx,edi
2744C70 mov rcx,[r13+10h]
2744C74 call 000000000325FC50h
2744C79 test rax,rax
2744C7C je near ptr 0000000002744D35h
2744C82 mov r12,[rax+10h]
2744C86 xor r8d,r8d
2744C89 mov rdx,r12
2744C8C mov rcx,r15
2744C8F call 000000000287A370h ; GetCharInfo
2744C94 test rax,rax
2744C97 je short 0000000002744D01h
2744C99 mov r15,[rax+50h]
2744C9D mov rsi,[r14+20h]
2744CA1 mov rcx,[6F3C1B0h]
2744CA8 call 00000000006FACF0h
2744CAD mov rbx,rax
2744CB0 test rax,rax
2744CB3 je near ptr 0000000002744D35h
2744CB9 xor edx,edx
2744CBB mov rcx,rax
2744CBE call 00000000007FE7D0h
2744CC3 mov [rbx+10h],edi
2744CC6 mov [rbx+18h],r12
2744CCA mov [rbx+20h],r15
2744CCE lea rcx,[rbx+20h]
2744CD2 mov rdx,r15
2744CD5 call 0000000000762CD0h
2744CDA mov byte ptr [rbx+38h],0
2744CDE test rsi,rsi
2744CE1 je short 0000000002744D35h
2744CE3 mov r8,[6F06D78h]
2744CEA mov rdx,rbx
2744CED mov rcx,rsi
2744CF0 call 00000000007CC810h
2744CF5 inc dword ptr [r14+18h]
2744CF9 mov r15,[rsp+0B0h]
2744D01 inc edi
2744D03 mov esi,edi
2744D05 mov r12,[rsp+28h]
2744D0A jmp near ptr 0000000002744C50h
2744D0F lea r11,[rsp+70h]
2744D14 mov rbx,[r11+38h]
2744D18 mov rsi,[r11+48h]
2744D1C mov rsp,r11
2744D1F pop r15
2744D21 pop r14
2744D23 pop r13
2744D25 pop r12
2744D27 pop rdi
2744D28 ret
2744D29 call 0000000000763330h
2744D2E nop
2744D2F call 0000000000701080h
2744D34 int 3
2744D35 call 0000000000763330h
2744D3A int 3
2744D3B int 3
2744D3C int 3
2744D3D int 3
2744D3E int 3
2744D3F int 3
2744D40 mov [rsp+18h],rbx
2744D45 mov [rsp+20h],rbp
2744D4A push rdi
2744D4B sub rsp,20h
2744D4F cmp byte ptr [724FAF9h],0
2744D56 mov rbp,rdx
2744D59 mov rdi,rcx
2744D5C jne short 0000000002744DA1h
2744D5E lea rcx,[6F07A48h]
2744D65 call 00000000007631B0h
2744D6A lea rcx,[6F06D78h]
2744D71 call 00000000007631B0h
2744D76 lea rcx,[6F066A0h]
2744D7D call 00000000007631B0h
2744D82 lea rcx,[6E76CB0h]
2744D89 call 00000000007631B0h
2744D8E lea rcx,[6F3C1B0h]
2744D95 call 00000000007631B0h
2744D9A mov byte ptr [724FAF9h],1
2744DA1 mov rcx,[6E76CB0h]
2744DA8 mov [rsp+30h],rsi
2744DAD mov [rsp+38h],r14
2744DB2 call 00000000006FACF0h
2744DB7 mov rbx,rax
2744DBA test rax,rax
2744DBD je near ptr 0000000002744EB5h
2744DC3 mov rdx,[6F066A0h]
2744DCA mov rcx,rax
2744DCD call 000000000325F990h
2744DD2 lea rcx,[rdi+20h]
2744DD6 mov [rdi+20h],rbx
2744DDA mov rdx,rbx
2744DDD call 0000000000762CD0h
2744DE2 xor edx,edx
2744DE4 mov rcx,rdi
2744DE7 call 00000000007FE7D0h
2744DEC mov dword ptr [rdi+10h],0FFFFFFFFh
2744DF3 mov rcx,[6F07A48h]
2744DFA cmp dword ptr [rcx+0E0h],0
2744E01 jne short 0000000002744E08h
2744E03 call 00000000006E3490h
2744E08 xor ecx,ecx
2744E0A call 000000000284CC60h ; get_player
2744E0F test rax,rax
2744E12 je near ptr 0000000002744EB5h
2744E18 mov rcx,[rax+30h]
2744E1C test rcx,rcx
2744E1F je near ptr 0000000002744EB5h
2744E25 xor r8d,r8d
2744E28 mov rdx,rbp
2744E2B call 000000000287A2B0h ; GetCharInfoByTemplateId
2744E30 mov r14,rax
2744E33 test rax,rax
2744E36 je short 0000000002744E94h
2744E38 mov rcx,[6F3C1B0h]
2744E3F mov rsi,[rdi+20h]
2744E43 call 00000000006FACF0h
2744E48 mov rbx,rax
2744E4B test rax,rax
2744E4E je short 0000000002744EB5h
2744E50 xor edx,edx
2744E52 mov rcx,rax
2744E55 call 00000000007FE7D0h
2744E5A mov dword ptr [rbx+10h],0
2744E61 lea rcx,[rbx+20h]
2744E65 mov rdx,[r14+38h]
2744E69 mov [rbx+18h],rdx
2744E6D mov rdx,rbp
2744E70 mov [rbx+20h],rbp
2744E74 call 0000000000762CD0h
2744E79 mov byte ptr [rbx+38h],1
2744E7D test rsi,rsi
2744E80 je short 0000000002744EB5h
2744E82 mov r8,[6F06D78h]
2744E89 mov rdx,rbx
2744E8C mov rcx,rsi
2744E8F call 00000000007CC810h
2744E94 mov r14,[rsp+38h]
2744E99 mov rsi,[rsp+30h]
2744E9E mov rbx,[rsp+40h]
2744EA3 mov rbp,[rsp+48h]
2744EA8 mov dword ptr [rdi+18h],1
2744EAF add rsp,20h
2744EB3 pop rdi
2744EB4 ret
2744EB5 call 0000000000763330h
2744EBA int 3
2744EBB int 3
2744EBC int 3
2744EBD int 3
2744EBE int 3
2744EBF int 3
2744EC0 mov [rsp+18h],rbx
2744EC5 mov [rsp+20h],rsi
2744ECA mov [rsp+10h],rdx
2744ECF mov [rsp+8],rcx
2744ED4 push rdi
2744ED5 push r12
2744ED7 push r13
2744ED9 push r14
2744EDB push r15
2744EDD sub rsp,60h
2744EE1 mov rdi,rdx
2744EE4 mov r13,rcx
2744EE7 cmp byte ptr [724FAF8h],0
2744EEE jne short 0000000002744F6Fh
2744EF0 lea rcx,[6F0F7C0h]
2744EF7 call 00000000007631B0h
2744EFC lea rcx,[6F0FA00h]
2744F03 call 00000000007631B0h
2744F08 lea rcx,[6F0FC40h]
2744F0F call 00000000007631B0h
2744F14 lea rcx,[6F07A48h]
2744F1B call 00000000007631B0h
2744F20 lea rcx,[6F06D78h]
2744F27 call 00000000007631B0h
2744F2C lea rcx,[6F24758h]
2744F33 call 00000000007631B0h
2744F38 lea rcx,[6F066A0h]
2744F3F call 00000000007631B0h
2744F44 lea rcx,[6F27D58h]
2744F4B call 00000000007631B0h
2744F50 lea rcx,[6E76CB0h]
2744F57 call 00000000007631B0h
2744F5C lea rcx,[6F3C1B0h]
2744F63 call 00000000007631B0h
2744F68 mov byte ptr [724FAF8h],1
2744F6F mov rcx,[6E76CB0h]
2744F76 call 00000000006FACF0h
2744F7B mov rbx,rax
2744F7E test rax,rax
2744F81 je near ptr 0000000002745127h
2744F87 mov rdx,[6F066A0h]
2744F8E mov rcx,rax
2744F91 call 000000000325F990h
2744F96 mov [r13+20h],rbx
2744F9A lea rcx,[r13+20h]
2744F9E mov rdx,rbx
2744FA1 call 0000000000762CD0h
2744FA6 xor edx,edx
2744FA8 mov rcx,r13
2744FAB call 00000000007FE7D0h
2744FB0 mov dword ptr [r13+10h],0FFFFFFFFh
2744FB8 xor r12d,r12d
2744FBB test rdi,rdi
2744FBE je near ptr 0000000002745127h
2744FC4 mov r8,[6F24758h]
2744FCB mov rdx,rdi
2744FCE lea rcx,[rsp+28h]
2744FD3 call 000000000325C410h
2744FD8 movups xmm0,[rsp+28h]
2744FDD movups [rsp+40h],xmm0
2744FE2 movsd xmm1,qword ptr [rsp+38h]
2744FE8 movsd qword ptr [rsp+50h],xmm1
2744FEE mov [rsp+28h],r12
2744FF3 lea rbx,[rsp+40h]
2744FF8 mov [rsp+30h],rbx
2744FFD nop dword ptr [rax]
2745000 mov rdx,[6F0FA00h]
2745007 lea rcx,[rsp+40h]
274500C call 0000000003D2B190h
2745011 test al,al
2745013 je near ptr 00000000027450CAh
2745019 mov r14,[rsp+50h]
274501E mov rcx,[6F07A48h]
2745025 cmp dword ptr [rcx+0E0h],0
274502C jne short 0000000002745033h
274502E call 00000000006E3490h
2745033 xor ecx,ecx
2745035 call 000000000284CC60h ; get_player
274503A test rax,rax
274503D je near ptr 000000000274513Dh
2745043 mov rcx,[rax+30h]
2745047 test rcx,rcx
274504A je near ptr 0000000002745138h
2745050 xor r8d,r8d
2745053 mov rdx,r14
2745056 call 000000000287A2B0h ; GetCharInfoByTemplateId
274505B mov r15,rax
274505E test rax,rax
2745061 je short 0000000002745000h
2745063 mov rsi,[r13+20h]
2745067 mov rcx,[6F3C1B0h]
274506E call 00000000006FACF0h
2745073 mov rdi,rax
2745076 test rax,rax
2745079 je near ptr 0000000002745133h
274507F xor edx,edx
2745081 mov rcx,rax
2745084 call 00000000007FE7D0h
2745089 mov eax,r12d
274508C inc r12d
274508F mov [rdi+10h],eax
2745092 mov rax,[r15+38h]
2745096 mov [rdi+18h],rax
274509A mov [rdi+20h],r14
274509E lea rcx,[rdi+20h]
27450A2 mov rdx,r14
27450A5 call 0000000000762CD0h
27450AA mov byte ptr [rdi+38h],1
27450AE test rsi,rsi
27450B1 je short 000000000274512Dh
27450B3 mov r8,[6F06D78h]
27450BA mov rdx,rdi
27450BD mov rcx,rsi
27450C0 call 00000000007CC810h
27450C5 jmp near ptr 0000000002745000h
27450CA mov rdx,[6F0F7C0h]
27450D1 mov rcx,rbx
27450D4 call 00000000007FE7D0h
27450D9 jmp short 00000000027450FEh
27450DB mov rdx,[6F0F7C0h]
27450E2 mov rcx,[rsp+30h]
27450E7 call 00000000007FE7D0h
27450EC mov rcx,[rsp+28h]
27450F1 test rcx,rcx
27450F4 jne short 0000000002745143h
27450F6 mov r13,[rsp+90h]
27450FE mov rax,[rsp+98h]
2745106 mov eax,[rax+18h]
2745109 mov [r13+18h],eax
274510D lea r11,[rsp+60h]
2745112 mov rbx,[r11+40h]
2745116 mov rsi,[r11+48h]
274511A mov rsp,r11
274511D pop r15
274511F pop r14
2745121 pop r13
2745123 pop r12
2745125 pop rdi
2745126 ret
2745127 call 0000000000763330h
274512C nop
274512D call 0000000000763330h
2745132 nop
2745133 call 0000000000763330h
2745138 call 0000000000763330h
274513D call 0000000000763330h
2745142 nop
2745143 call 0000000000701080h
2745148 int 3
2745149 int 3
274514A int 3
274514B int 3
274514C int 3
274514D int 3
274514E int 3
274514F int 3
2745150 mov [rsp+8],rbx
2745155 push rdi
2745156 sub rsp,20h
274515A mov edi,edx
274515C mov rbx,rcx
274515F xor edx,edx
2745161 mov ecx,6F1h
2745166 call 00000000028468F0h
274516B test al,al
274516D jne short 00000000027451E7h
274516F cmp [724FAFAh],al
2745175 jne short 000000000274518Ah
2745177 lea rcx,[6F5C6D0h]
274517E call 00000000007631B0h
2745183 mov byte ptr [724FAFAh],1
274518A xor edx,edx
274518C mov ecx,6F2h
2745191 call 00000000028468F0h
2745196 test al,al
2745198 jne short 00000000027451BBh
274519A mov rcx,[rbx+18h]
274519E test rcx,rcx
27451A1 je short 0000000002745213h
27451A3 mov r8,[6F5C6D0h]
27451AA mov edx,edi
27451AC mov rbx,[rsp+30h]
27451B1 add rsp,20h
27451B5 pop rdi
27451B6 jmp near ptr 000000000307B750h
27451BB xor edx,edx
27451BD mov ecx,6F2h
27451C2 call 00000000028467E0h
27451C7 test rax,rax
27451CA je short 0000000002745213h
27451CC xor r9d,r9d
27451CF mov r8d,edi
27451D2 mov rdx,rbx
27451D5 mov rcx,rax
27451D8 mov rbx,[rsp+30h]
27451DD add rsp,20h
27451E1 pop rdi
27451E2 jmp near ptr 00000000012FAD80h
27451E7 xor edx,edx
27451E9 mov ecx,6F1h
27451EE call 00000000028467E0h
27451F3 test rax,rax
27451F6 je short 0000000002745213h
27451F8 xor r9d,r9d
27451FB mov r8d,edi
27451FE mov rdx,rbx
2745201 mov rcx,rax
2745204 mov rbx,[rsp+30h]
2745209 add rsp,20h
274520D pop rdi
274520E jmp near ptr 00000000012FAD80h
2745213 call 0000000000763330h
2745218 int 3
2745219 int 3
274521A int 3
274521B int 3
274521C int 3
274521D int 3
274521E int 3
274521F int 3
2745220 mov [rsp+8],rbx
2745225 push rdi
2745226 sub rsp,20h
274522A cmp byte ptr [724FAFAh],0
2745231 mov edi,edx
2745233 mov rbx,rcx
2745236 jne short 000000000274524Bh
2745238 lea rcx,[6F5C6D0h]
274523F call 00000000007631B0h
2745244 mov byte ptr [724FAFAh],1
274524B xor edx,edx
274524D mov ecx,6F2h
2745252 call 00000000028468F0h
2745257 test al,al
2745259 jne short 000000000274527Ch
274525B mov rcx,[rbx+18h]
274525F test rcx,rcx
2745262 je short 00000000027452A8h
2745264 mov r8,[6F5C6D0h]
274526B mov edx,edi
274526D mov rbx,[rsp+30h]
2745272 add rsp,20h
2745276 pop rdi
2745277 jmp near ptr 000000000307B750h
274527C xor edx,edx
274527E mov ecx,6F2h
2745283 call 00000000028467E0h
2745288 test rax,rax
274528B je short 00000000027452A8h
274528D xor r9d,r9d
2745290 mov r8d,edi
2745293 mov rdx,rbx
2745296 mov rcx,rax
2745299 mov rbx,[rsp+30h]
274529E add rsp,20h
27452A2 pop rdi
27452A3 jmp near ptr 00000000012FAD80h
27452A8 call 0000000000763330h
27452AD int 3
27452AE int 3
27452AF int 3
27452B0 push rdi
27452B2 sub rsp,20h
27452B6 cmp byte ptr [724FAFBh],0
27452BD mov rdi,rcx
27452C0 jne short 00000000027452E1h
27452C2 lea rcx,[6F5B248h]
27452C9 call 00000000007631B0h
27452CE lea rcx,[6EC86E8h]
27452D5 call 00000000007631B0h
27452DA mov byte ptr [724FAFBh],1
27452E1 xor edx,edx
27452E3 mov [rsp+30h],rbx
27452E8 mov ecx,3BDBh
27452ED call 00000000028468F0h
27452F2 test al,al
27452F4 jne short 0000000002745333h
27452F6 mov rcx,[6EC86E8h]
27452FD call 00000000006FACF0h
2745302 mov rbx,rax
2745305 test rax,rax
2745308 je short 000000000274535Ch
274530A mov rdx,[6F5B248h]
2745311 mov rcx,rax
2745314 call 00000000030752F0h
2745319 lea rcx,[rdi+18h]
274531D mov [rdi+18h],rbx
2745321 mov rdx,rbx
2745324 mov rbx,[rsp+30h]
2745329 add rsp,20h
274532D pop rdi
274532E jmp near ptr 0000000000762CD0h
2745333 xor edx,edx
2745335 mov ecx,3BDBh
274533A call 00000000028467E0h
274533F test rax,rax
2745342 je short 000000000274535Ch
2745344 xor r8d,r8d
2745347 mov rdx,rdi
274534A mov rcx,rax
274534D mov rbx,[rsp+30h]
2745352 add rsp,20h
2745356 pop rdi
2745357 jmp near ptr 00000000012EFA00h
274535C call 0000000000763330h
2745361 int 3
2745362 int 3
2745363 int 3
2745364 int 3
2745365 int 3
2745366 int 3
2745367 int 3
2745368 int 3
2745369 int 3
274536A int 3
274536B int 3
274536C int 3
274536D int 3
274536E int 3
274536F int 3
2745370 push rbx
2745372 sub rsp,20h
2745376 mov rbx,rcx
2745379 xor edx,edx
274537B mov ecx,3BDCh
2745380 call 00000000028468F0h
2745385 test al,al
2745387 je short 00000000027453ADh
2745389 xor edx,edx
274538B mov ecx,3BDCh
2745390 call 00000000028467E0h
2745395 test rax,rax
2745398 je short 00000000027453B3h
274539A xor r8d,r8d
274539D mov rdx,rbx
27453A0 mov rcx,rax
27453A3 add rsp,20h
27453A7 pop rbx
27453A8 jmp near ptr 00000000012EFA00h
27453AD add rsp,20h
27453B1 pop rbx
27453B2 ret
27453B3 call 0000000000763330h
27453B8 int 3
27453B9 int 3
27453BA int 3
27453BB int 3
27453BC int 3
27453BD int 3
27453BE int 3
27453BF int 3
27453C0 mov [rsp+8],rbx
27453C5 mov [rsp+10h],rsi
27453CA mov [rsp+18h],rdi
27453CF push r14
27453D1 sub rsp,40h
27453D5 mov rbx,rdx
27453D8 mov rsi,rcx
27453DB cmp byte ptr [724FAFDh],0
27453E2 jne short 0000000002745427h
27453E4 lea rcx,[6DE5028h]
27453EB call 00000000007631B0h
27453F0 lea rcx,[6F115A0h]
27453F7 call 00000000007631B0h
27453FC lea rcx,[6DE96D8h]
2745403 call 00000000007631B0h
2745408 lea rcx,[6E41780h]
274540F call 00000000007631B0h
2745414 lea rcx,[6E44DD0h]
274541B call 00000000007631B0h
2745420 mov byte ptr [724FAFDh],1
2745427 xor edx,edx
2745429 mov ecx,3BDEh
274542E call 00000000028468F0h
2745433 test al,al
2745435 jne near ptr 00000000027455A1h
274543B test rbx,rbx
274543E je near ptr 00000000027455C5h
2745444 mov rcx,[rbx+18h]
2745448 test rcx,rcx
274544B je near ptr 00000000027455C5h
2745451 mov rdx,[6E41780h]
2745458 call 00000000036321F0h
274545D mov [rsp+68h],rax
2745462 xor r14d,r14d
2745465 mov [rsp+28h],r14
274546A lea rbx,[rsp+68h]
274546F mov [rsp+30h],rbx
2745474 nop dword ptr [rax]
2745478 nop dword ptr [rax+rax]
2745480 mov r8,[rsp+68h]
2745485 test r8,r8
2745488 je near ptr 00000000027455D1h
274548E xor ecx,ecx
2745490 mov rdx,[6DE96D8h]
2745497 call 00000000000049F0h
274549C test al,al
274549E je near ptr 000000000274553Eh
27454A4 mov rdi,[rsp+68h]
27454A9 test rdi,rdi
27454AC je near ptr 00000000027455CBh
27454B2 mov r9,[6F115A0h]
27454B9 mov r10,[rdi]
27454BC movzx ecx,r14w
27454C0 movzx edx,word ptr [r10+12Ah]
27454C8 cmp r14w,dx
27454CC jae short 00000000027454F4h
27454CE mov r8,[r10+0B0h]
27454D5 nop word ptr [rax+rax]
27454E0 movzx eax,cx
27454E3 add rax,rax
27454E6 cmp [r8+rax*8],r9
27454EA je short 0000000002745523h
27454EC inc cx
27454EF cmp cx,dx
27454F2 jb short 00000000027454E0h
27454F4 xor r8d,r8d
27454F7 mov rdx,r9
27454FA mov rcx,rdi
27454FD call 00000000006E6C50h
2745502 mov rdx,rax
2745505 mov rax,[rdx]
2745508 mov rdx,[rdx+8]
274550C mov rcx,rdi
274550F call rax
2745511 xor r8d,r8d
2745514 mov edx,eax
2745516 mov rcx,rsi
2745519 call 00000000027456A0h
274551E jmp near ptr 0000000002745480h
2745523 movzx ecx,cx
2745526 add rcx,rcx
2745529 movsxd rdx,dword ptr [r8+rcx*8+8]
274552E shl rdx,4
2745532 add rdx,138h
2745539 add rdx,r10
274553C jmp short 0000000002745505h
274553E cmp qword ptr [rbx],0
2745542 je short 0000000002745555h
2745544 xor ecx,ecx
2745546 mov r8,[rbx]
2745549 mov rdx,[6DE5028h]
2745550 call 00000000000032F0h
2745555 jmp short 000000000274557Dh
2745557 mov rax,[rsp+30h]
274555C cmp qword ptr [rax],0
2745560 je short 0000000002745573h
2745562 xor ecx,ecx
2745564 mov r8,[rax]
2745567 mov rdx,[6DE5028h]
274556E call 00000000000032F0h
2745573 mov rcx,[rsp+28h]
2745578 test rcx,rcx
274557B jne short 00000000027455D7h
274557D xor edx,edx
274557F mov rcx,[6E44DD0h]
2745586 call 000000000205B010h
274558B mov rbx,[rsp+50h]
2745590 mov rsi,[rsp+58h]
2745595 mov rdi,[rsp+60h]
274559A add rsp,40h
274559E pop r14
27455A0 ret
27455A1 xor edx,edx
27455A3 mov ecx,3BDEh
27455A8 call 00000000028467E0h
27455AD test rax,rax
27455B0 je short 00000000027455C5h
27455B2 xor r9d,r9d
27455B5 mov r8,rbx
27455B8 mov rdx,rsi
27455BB mov rcx,rax
27455BE call 00000000012FB340h
27455C3 jmp short 000000000274558Bh
27455C5 call 0000000000763330h
27455CA nop
27455CB call 0000000000763330h
27455D0 nop
27455D1 call 0000000000763330h
27455D6 nop
27455D7 call 0000000000701080h
27455DC int 3
27455DD int 3
27455DE int 3
27455DF int 3
27455E0 mov [rsp+10h],rsi
27455E5 push rdi
27455E6 sub rsp,20h
27455EA cmp byte ptr [724FAFEh],0
27455F1 mov rdi,rdx
27455F4 mov rsi,rcx
27455F7 jne short 0000000002745618h
27455F9 lea rcx,[6ED7478h]
2745600 call 00000000007631B0h
2745605 lea rcx,[6E633B0h]
274560C call 00000000007631B0h
2745611 mov byte ptr [724FAFEh],1
2745618 xor edx,edx
274561A mov ecx,3BDFh
274561F call 00000000028468F0h
2745624 test al,al
2745626 jne short 0000000002745666h
2745628 test rdi,rdi
274562B je short 0000000002745692h
274562D mov [rsp+30h],rbx
2745632 xor r8d,r8d
2745635 mov ebx,[rdi+18h]
2745638 mov rcx,rsi
274563B mov edx,ebx
274563D call 00000000027456A0h
2745642 mov r8,[6ED7478h]
2745649 mov edx,ebx
274564B mov rcx,[6E633B0h]
2745652 mov rbx,[rsp+30h]
2745657 mov rsi,[rsp+38h]
274565C add rsp,20h
2745660 pop rdi
2745661 jmp near ptr 0000000002CBFDB0h
2745666 xor edx,edx
2745668 mov ecx,3BDFh
274566D call 00000000028467E0h
2745672 test rax,rax
2745675 je short 0000000002745692h
2745677 xor r9d,r9d
274567A mov r8,rdi
274567D mov rdx,rsi
2745680 mov rcx,rax
2745683 mov rsi,[rsp+38h]
2745688 add rsp,20h
274568C pop rdi
274568D jmp near ptr 00000000012FB340h
2745692 call 0000000000763330h
2745697 int 3
2745698 int 3
2745699 int 3
274569A int 3
274569B int 3
274569C int 3
274569D int 3
274569E int 3
274569F int 3
27456A0 mov [rsp+8],rbx
27456A5 push rdi
27456A6 sub rsp,20h
27456AA cmp byte ptr [724FAFCh],0
27456B1 mov ebx,edx
27456B3 mov rdi,rcx
27456B6 jne short 0000000002745707h
27456B8 lea rcx,[6E5EF78h]
27456BF call 00000000007631B0h
27456C4 lea rcx,[6F5BB68h]
27456CB call 00000000007631B0h
27456D0 lea rcx,[6F5C6D0h]
27456D7 call 00000000007631B0h
27456DC lea rcx,[6E363E0h]
27456E3 call 00000000007631B0h
27456E8 lea rcx,[6E64BF0h]
27456EF call 00000000007631B0h
27456F4 lea rcx,[6E64E28h]
27456FB call 00000000007631B0h
2745700 mov byte ptr [724FAFCh],1
2745707 xor edx,edx
2745709 mov ecx,3BDDh
274570E call 00000000028468F0h
2745713 test al,al
2745715 jne near ptr 00000000027457D5h
274571B test ebx,ebx
274571D js short 0000000002745781h
274571F mov rcx,[rdi+18h]
2745723 test rcx,rcx
2745726 je near ptr 0000000002745801h
274572C mov r8,[6F5C6D0h]
2745733 mov edx,ebx
2745735 call 000000000307B750h
274573A test al,al
274573C jne short 0000000002745763h
274573E mov rcx,[rdi+18h]
2745742 test rcx,rcx
2745745 je near ptr 0000000002745801h
274574B mov r8,[6F5BB68h]
2745752 mov edx,ebx
2745754 mov rbx,[rsp+30h]
2745759 add rsp,20h
274575D pop rdi
274575E jmp near ptr 0000000003062200h
2745763 mov rcx,[6E363E0h]
274576A lea rdx,[rsp+48h]
274576F mov [rsp+48h],ebx
2745773 call 00000000006E3BE0h
2745778 mov rcx,[6E64BF0h]
274577F jmp short 000000000274579Dh
2745781 mov rcx,[6E363E0h]
2745788 lea rdx,[rsp+48h]
274578D mov [rsp+48h],ebx
2745791 call 00000000006E3BE0h
2745796 mov rcx,[6E64E28h]
274579D xor r8d,r8d
27457A0 mov rdx,rax
27457A3 call 00000000043022A0h
27457A8 mov rcx,[6E5EF78h]
27457AF mov rbx,rax
27457B2 cmp dword ptr [rcx+0E0h],0
27457B9 jne short 00000000027457C0h
27457BB call 00000000006E3490h
27457C0 xor edx,edx
27457C2 mov rcx,rbx
27457C5 call 00000000056E28C0h
27457CA mov rbx,[rsp+30h]
27457CF add rsp,20h
27457D3 pop rdi
27457D4 ret
27457D5 xor edx,edx
27457D7 mov ecx,3BDDh
27457DC call 00000000028467E0h
27457E1 test rax,rax
27457E4 je short 0000000002745801h
27457E6 xor r9d,r9d
27457E9 mov r8d,ebx
27457EC mov rdx,rdi
27457EF mov rcx,rax
27457F2 mov rbx,[rsp+30h]
27457F7 add rsp,20h
27457FB pop rdi
27457FC jmp near ptr 00000000012F14F0h
2745801 call 0000000000763330h
2745806 int 3
2745807 int 3
2745808 int 3
2745809 int 3
274580A int 3
274580B int 3
274580C int 3
274580D int 3
274580E int 3
274580F int 3
2745810 mov [rsp+8],rbx
2745815 push rdi
2745816 sub rsp,50h
274581A cmp byte ptr [724FB12h],0
2745821 mov rdi,rdx
2745824 mov rbx,rcx
2745827 jne short 0000000002745860h
2745829 lea rcx,[6F07088h]
2745830 call 00000000007631B0h
2745835 lea rcx,[6F07518h]
274583C call 00000000007631B0h
2745841 lea rcx,[6F07760h]
2745848 call 00000000007631B0h
274584D lea rcx,[6F25960h]
2745854 call 00000000007631B0h
2745859 mov byte ptr [724FB12h],1
2745860 xor edx,edx
2745862 movaps [rsp+40h],xmm6
2745867 mov ecx,3224h
274586C call 00000000028468F0h
2745871 xor edx,edx
2745873 test al,al
2745875 jne near ptr 0000000002745A2Eh
274587B mov r8,[6F07518h]
2745882 lea rcx,[rsp+20h]
2745887 movups xmm6,[rbx+38h]
274588B call 0000000003480C30h
2745890 movaps xmm0,[rsp+20h]
2745895 lea rdx,[rsp+20h]
274589A mov r8,[6F07088h]
27458A1 lea rcx,[rsp+30h]
27458A6 movdqa [rsp+20h],xmm0
27458AC movdqa [rsp+30h],xmm6
27458B2 call 0000000003480AD0h
27458B7 test al,al
27458B9 jne near ptr 0000000002745A1Eh
27458BF mov r8,[6F07518h]
27458C6 lea rcx,[rsp+30h]
27458CB movups xmm6,[rbx+38h]
27458CF mov rdx,rdi
27458D2 call 0000000003480C30h
27458D7 movaps xmm0,[rsp+30h]
27458DC lea rdx,[rsp+30h]
27458E1 mov r8,[6F07760h]
27458E8 lea rcx,[rsp+20h]
27458ED movdqa [rsp+30h],xmm0
27458F3 movdqa [rsp+20h],xmm6
27458F9 call 0000000003480CE0h
27458FE test al,al
2745900 jne near ptr 0000000002745A1Eh
2745906 cmp [724FB14h],al
274590C jne short 0000000002745939h
274590E lea rcx,[6F06768h]
