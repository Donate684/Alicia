FUNCTION _ResetCharacterState 2743310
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
27433DB lea rcx,[6E52440h]
27433E2 call 00000000007631B0h
27433E7 lea rcx,[6EE37F0h]
27433EE call 00000000007631B0h
27433F3 mov byte ptr [724FADDh],1
27433FA xorps xmm0,xmm0
27433FD xor eax,eax
27433FF movups [rsp+40h],xmm0
2743404 mov [rsp+50h],rax
2743409 xor r13d,r13d
274340C mov [rsp+220h],r13
2743414 xor edx,edx
2743416 mov ecx,12B8h
274341B call 00000000028468F0h
2743420 test al,al
2743422 jne near ptr 0000000002743A64h
2743428 mov rax,[rbx+30h]
274342C test rax,rax
274342F je near ptr 0000000002743A9Eh
2743435 mov ecx,[rax+50h]
2743438 lea eax,[rcx-1]
274343B cmp eax,1
274343E ja near ptr 00000000027435DCh
2743444 mov rcx,[6F07A48h]
274344B cmp [rcx+0E0h],r13d
2743452 jne short 0000000002743459h
2743454 call 00000000006E3490h
2743459 xor ecx,ecx
274345B call 000000000284CC60h ; get_player
2743460 test rax,rax
2743463 je near ptr 0000000002743A9Eh
2743469 mov rcx,[rax+28h]
274346D test rcx,rcx
2743470 je near ptr 0000000002743A9Eh
2743476 xor edx,edx
2743478 call 0000000002744730h ; get_curSquad
274347D test rax,rax
2743480 je near ptr 0000000002743A9Eh
2743486 mov rdx,[rax+20h]
274348A test rdx,rdx
274348D je near ptr 0000000002743A9Eh
2743493 mov r8,[6F09F68h]
274349A lea rcx,[rsp+0B0h]
27434A2 call 000000000325C410h
27434A7 movups xmm0,[rsp+0B0h]
27434AF movups [rsp+40h],xmm0
27434B4 movsd xmm1,qword ptr [rsp+0C0h]
27434BD movsd qword ptr [rsp+50h],xmm1
27434C3 mov [rsp+30h],r13
27434C8 lea rbx,[rsp+40h]
27434CD mov [rsp+38h],rbx
27434D2 mov rdx,[6DEAAA8h]
27434D9 lea rcx,[rsp+40h]
27434DE call 0000000003D2B190h
27434E3 test al,al
27434E5 je near ptr 000000000274359Ch
27434EB mov rdi,[rsp+50h]
27434F0 test rdi,rdi
27434F3 je near ptr 0000000002743AC3h
27434F9 lea rcx,[rdi+28h]
27434FD mov rdx,[6F06768h]
2743504 call 0000000003480820h
2743509 mov rsi,rax
274350C test rax,rax
274350F je short 00000000027434D2h
2743511 mov rcx,[6F07A48h]
2743518 cmp dword ptr [rcx+0E0h],0
274351F jne short 0000000002743526h
2743521 call 00000000006E3490h
2743526 xor ecx,ecx
2743528 call 000000000284CC60h ; get_player
274352D test rax,rax
2743530 je near ptr 0000000002743ABEh
2743536 mov rcx,[rax+30h]
274353A test rdi,rdi
274353D je near ptr 0000000002743AB9h
2743543 test rcx,rcx
2743546 je near ptr 0000000002743AB4h
274354C xor r8d,r8d
274354F mov rdx,[rdi+18h]
2743553 call 000000000287A370h ; GetCharInfo
2743558 test rax,rax
274355B je near ptr 0000000002743AAFh
2743561 mov rax,[rax+28h]
2743565 test rax,rax
2743568 je near ptr 0000000002743AAAh
274356E movsd xmm6,qword ptr [rax+10h]
2743573 xor edx,edx
2743575 mov rcx,rsi
2743578 call 000000000270E180h
274357D test rax,rax
2743580 je near ptr 0000000002743AA4h
2743586 xor r9d,r9d
2743589 mov r8b,1
274358C movaps xmm1,xmm6
274358F mov rcx,rax
2743592 call 0000000002541080h
2743597 jmp near ptr 00000000027434D2h
274359C mov rdx,[6DEA868h]
27435A3 mov rcx,rbx
27435A6 call 00000000007FE7D0h
27435AB jmp near ptr 0000000002743A83h
27435B0 mov rdx,[6DEA868h]
27435B7 mov rcx,[rsp+38h]
27435BC call 00000000007FE7D0h
27435C1 mov rcx,[rsp+30h]
27435C6 test rcx,rcx
27435C9 jne near ptr 0000000002743AC9h
27435CF xor r13d,r13d
27435D2 mov rbx,[rsp+210h]
27435DA jmp short 00000000027435E5h
27435DC cmp ecx,4
27435DF jne near ptr 0000000002743A83h
27435E5 mov rax,[rbx+30h]
27435E9 test rax,rax
27435EC je near ptr 0000000002743A9Eh
27435F2 mov rcx,[rax+40h]
27435F6 test rcx,rcx
27435F9 je near ptr 0000000002743A9Eh
27435FF mov rdx,[6EA3F20h]
2743606 call 0000000003639F30h
274360B mov [rsp+220h],rax
2743613 mov [rsp+30h],r13
2743618 lea rdi,[rsp+220h]
2743620 mov [rsp+38h],rdi
2743625 mov r8,[rsp+220h]
274362D test r8,r8
2743630 je near ptr 0000000002743B16h
2743636 xor ecx,ecx
2743638 mov rdx,[6DE96D8h]
274363F call 00000000000049F0h
2743644 test al,al
2743646 je near ptr 0000000002743A1Fh
274364C mov rbx,[rsp+220h]
2743654 test rbx,rbx
2743657 je near ptr 0000000002743B11h
274365D mov r9,[6F1DD70h]
2743664 mov r10,[rbx]
2743667 movzx ecx,r13w
274366B movzx edx,word ptr [r10+12Ah]
2743673 cmp r13w,dx
2743677 jae short 0000000002743698h
2743679 mov r8,[r10+0B0h]
2743680 movzx eax,cx
2743683 add rax,rax
2743686 cmp [r8+rax*8],r9
274368A je near ptr 000000000274371Bh
2743690 inc cx
2743693 cmp cx,dx
2743696 jb short 0000000002743680h
2743698 xor r8d,r8d
274369B mov rdx,r9
274369E mov rcx,rbx
27436A1 call 00000000006E6C50h
27436A6 mov rdx,rax
27436A9 mov rax,[rdx]
27436AC mov rdx,[rdx+8]
27436B0 mov rcx,rbx
27436B3 call rax
27436B5 mov r14,rax
27436B8 mov [rsp+228h],rax
27436C0 mov rcx,[6F07A48h]
27436C7 cmp dword ptr [rcx+0E0h],0
27436CE jne short 00000000027436D5h
27436D0 call 00000000006E3490h
27436D5 xor ecx,ecx
27436D7 call 000000000284CC60h ; get_player
27436DC test rax,rax
27436DF je near ptr 0000000002743B0Ch
27436E5 mov rbx,[rax+28h]
27436E9 test rbx,rbx
27436EC je near ptr 0000000002743B07h
27436F2 xor edx,edx
27436F4 mov ecx,62Eh
27436F9 call 00000000028468F0h
27436FE test al,al
2743700 jne short 0000000002743739h
2743702 mov rax,[rbx+20h]
2743706 test rax,rax
2743709 jne short 0000000002743765h
274370B xor r8d,r8d
274370E mov edx,[rbx+50h]
2743711 mov rcx,rbx
2743714 call 000000000273C3E0h ; GetSquad
2743719 jmp short 000000000274375Ch
274371B movzx ecx,cx
274371E add rcx,rcx
2743721 movsxd rdx,dword ptr [r8+rcx*8+8]
2743726 shl rdx,4
274372A add rdx,138h
2743731 add rdx,r10
2743734 jmp near ptr 00000000027436A9h
2743739 xor edx,edx
274373B mov ecx,62Eh
2743740 call 00000000028467E0h
2743745 test rax,rax
2743748 je near ptr 0000000002743B02h
274374E xor r8d,r8d
2743751 mov rdx,rbx
2743754 mov rcx,rax
2743757 call 000000000281FB00h
274375C test rax,rax
274375F je near ptr 0000000002743AFDh
2743765 mov rdx,[rax+20h]
2743769 test rdx,rdx
274376C je near ptr 0000000002743AF8h
2743772 mov r8,[6F09F68h]
2743779 lea rcx,[rsp+90h]
2743781 call 000000000325C410h
2743786 movups xmm0,[rsp+90h]
274378E movups [rsp+40h],xmm0
2743793 movsd xmm1,qword ptr [rsp+0A0h]
274379C movsd qword ptr [rsp+50h],xmm1
27437A2 mov [rsp+58h],r13
27437A7 lea rbx,[rsp+40h]
27437AC mov [rsp+60h],rbx
27437B1 jmp short 00000000027437C8h
27437B3 nop dword ptr [rax]
27437B7 nop word ptr [rax+rax]
27437C0 mov r14,[rsp+228h]
27437C8 mov rdx,[6DEAAA8h]
27437CF lea rcx,[rsp+40h]
27437D4 call 0000000003D2B190h
27437D9 test al,al
27437DB je near ptr 00000000027439DFh
27437E1 mov rsi,[rsp+50h]
27437E6 test rsi,rsi
27437E9 je near ptr 0000000002743AEDh
27437EF cmp [rsi+18h],r14
27437F3 jne short 00000000027437C8h
27437F5 lea rcx,[rsi+28h]
27437F9 mov rdx,[6F06768h]
2743800 call 0000000003480820h
2743805 mov r14,rax
2743808 test rax,rax
274380B je short 00000000027437C0h
274380D mov rcx,[6F07A48h]
2743814 cmp dword ptr [rcx+0E0h],0
274381B jne short 0000000002743822h
274381D call 00000000006E3490h
2743822 xor ecx,ecx
2743824 call 000000000284C320h ; get_effectManager
2743829 mov r15,rax
274382C xor r8d,r8d
274382F mov rdx,r14
2743832 lea rcx,[rsp+0E0h]
274383A call 000000000270F320h
274383F movsd xmm6,qword ptr [rax]
2743843 mov r12d,[rax+8]
2743847 xor r8d,r8d
274384A mov rdx,r14
274384D lea rcx,[rsp+0B0h]
2743855 call 000000000270F520h
274385A test r15,r15
274385D je near ptr 0000000002743AE8h
2743863 movups xmm0,[rax]
2743866 movaps [rsp+90h],xmm0
274386E movsd qword ptr [rsp+70h],xmm6
2743874 mov [rsp+78h],r12d
2743879 mov [rsp+20h],r13
274387E lea r9,[rsp+90h]
2743886 lea r8,[rsp+70h]
274388B mov rdx,[6EE37F0h]
2743892 mov rcx,r15
2743895 call 00000000022DC830h
274389A xor r8d,r8d
274389D mov rdx,r14
27438A0 lea rcx,[rsp+0F0h]
27438A8 call 000000000270F320h
27438AD movsd xmm6,qword ptr [rax]
27438B1 mov r15d,[rax+8]
27438B5 mov rcx,[6F02E38h]
27438BC cmp dword ptr [rcx+0E0h],0
27438C3 jne short 00000000027438CAh
27438C5 call 00000000006E3490h
27438CA movsd qword ptr [rsp+80h],xmm6
27438D3 mov [rsp+88h],r15d
27438DB xor r8d,r8d
27438DE lea rdx,[rsp+80h]
27438E6 mov rcx,[6E1B588h]
27438ED call 000000000244CC50h
27438F2 xor ecx,ecx
27438F4 call 000000000284CC60h ; get_player
27438F9 test rax,rax
27438FC je near ptr 0000000002743AE3h
2743902 mov rcx,[rax+30h]
2743906 test rsi,rsi
2743909 je near ptr 0000000002743ADEh
274390F test rcx,rcx
2743912 je near ptr 0000000002743AD9h
2743918 xor r8d,r8d
274391B mov rdx,[rsi+18h]
274391F call 000000000287A370h ; GetCharInfo
2743924 mov rsi,rax
2743927 xor edx,edx
2743929 mov rcx,r14
274392C call 000000000270E180h
2743931 mov r15,rax
2743934 xor edx,edx
2743936 mov rcx,r14
2743939 call 000000000270E180h
274393E test rsi,rsi
2743941 je near ptr 0000000002743AD4h
2743947 mov rcx,[rsi+28h]
274394B test rcx,rcx
274394E je near ptr 0000000002743ACFh
2743954 mov [rsp+28h],r13
2743959 mov byte ptr [rsp+20h],1
274395E movsd xmm3,qword ptr [rcx+10h]
2743963 mov r8,rax
2743966 mov rdx,r15
2743969 lea rcx,[rsp+160h]
2743971 call 00000000025738D0h
2743976 movups xmm0,[rax]
2743979 movaps [rsp+100h],xmm0
2743981 movups xmm1,[rax+10h]
2743985 movaps [rsp+110h],xmm1
274398D movups xmm0,[rax+20h]
2743991 movaps [rsp+120h],xmm0
2743999 movups xmm1,[rax+30h]
274399D movaps [rsp+130h],xmm1
27439A5 movups xmm0,[rax+40h]
27439A9 movaps [rsp+140h],xmm0
27439B1 movsd xmm1,qword ptr [rax+50h]
27439B6 movsd qword ptr [rsp+150h],xmm1
27439BF mov r8,[6ED9B38h]
27439C6 lea rdx,[rsp+100h]
27439CE mov rcx,[6E52440h]
27439D5 call 0000000002CBFE90h
27439DA jmp near ptr 00000000027437C0h
27439DF mov rdx,[6DEA868h]
27439E6 mov rcx,rbx
27439E9 call 00000000007FE7D0h
27439EE jmp near ptr 0000000002743625h
27439F3 mov rdx,[6DEA868h]
27439FA mov rcx,[rsp+60h]
27439FF call 00000000007FE7D0h
2743A04 mov rcx,[rsp+58h]
2743A09 test rcx,rcx
2743A0C jne near ptr 0000000002743AF3h
2743A12 xor r13d,r13d
2743A15 mov rdi,[rsp+38h]
2743A1A jmp near ptr 0000000002743625h
2743A1F cmp qword ptr [rdi],0
2743A23 je short 0000000002743A36h
2743A25 xor ecx,ecx
2743A27 mov r8,[rdi]
2743A2A mov rdx,[6DE5028h]
2743A31 call 00000000000032F0h
2743A36 jmp short 0000000002743A83h
2743A38 mov rax,[rsp+38h]
2743A3D cmp qword ptr [rax],0
2743A41 je short 0000000002743A54h
2743A43 xor ecx,ecx
2743A45 mov r8,[rax]
2743A48 mov rdx,[6DE5028h]
2743A4F call 00000000000032F0h
2743A54 mov rcx,[rsp+30h]
2743A59 test rcx,rcx
2743A5C jne near ptr 0000000002743B1Ch
2743A62 jmp short 0000000002743A83h
2743A64 xor edx,edx
2743A66 mov ecx,12B8h
2743A6B call 00000000028467E0h
2743A70 test rax,rax
2743A73 je short 0000000002743A9Eh
2743A75 xor r8d,r8d
2743A78 mov rdx,rbx
2743A7B mov rcx,rax
2743A7E call 00000000012EFA00h
2743A83 movaps xmm6,[rsp+1C0h]
2743A8B add rsp,1D0h
2743A92 pop r15
2743A94 pop r14
2743A96 pop r13
2743A98 pop r12
2743A9A pop rdi
2743A9B pop rsi
2743A9C pop rbx
2743A9D ret
2743A9E call 0000000000763330h
2743AA3 nop
2743AA4 call 0000000000763330h
2743AA9 nop
2743AAA call 0000000000763330h
2743AAF call 0000000000763330h
2743AB4 call 0000000000763330h
2743AB9 call 0000000000763330h
2743ABE call 0000000000763330h
2743AC3 call 0000000000763330h
2743AC8 nop
2743AC9 call 0000000000701080h
2743ACE nop
2743ACF call 0000000000763330h
2743AD4 call 0000000000763330h
2743AD9 call 0000000000763330h
2743ADE call 0000000000763330h
2743AE3 call 0000000000763330h
2743AE8 call 0000000000763330h
2743AED call 0000000000763330h
2743AF2 nop
2743AF3 call 0000000000701080h
2743AF8 call 0000000000763330h
2743AFD call 0000000000763330h
2743B02 call 0000000000763330h
2743B07 call 0000000000763330h
2743B0C call 0000000000763330h
2743B11 call 0000000000763330h
2743B16 call 0000000000763330h
2743B1B nop
2743B1C call 0000000000701080h
2743B21 int 3
2743B22 int 3
2743B23 int 3
2743B24 int 3
2743B25 int 3
2743B26 int 3
2743B27 int 3
2743B28 int 3
2743B29 int 3
2743B2A int 3
2743B2B int 3
2743B2C int 3
2743B2D int 3
2743B2E int 3
2743B2F int 3
2743B30 push rbx
2743B32 push r14
2743B34 sub rsp,78h
2743B38 cmp byte ptr [724FACFh],0
2743B3F mov rbx,rcx
2743B42 jne short 0000000002743B9Fh
2743B44 lea rcx,[6F07A48h]
2743B4B call 00000000007631B0h
2743B50 lea rcx,[6F0D560h]
2743B57 call 00000000007631B0h
2743B5C lea rcx,[6F0D7A0h]
2743B63 call 00000000007631B0h
2743B68 lea rcx,[6ECDAB8h]
2743B6F call 00000000007631B0h
2743B74 lea rcx,[6ECDD00h]
2743B7B call 00000000007631B0h
2743B80 lea rcx,[6F06768h]
2743B87 call 00000000007631B0h
2743B8C lea rcx,[6F06E40h]
2743B93 call 00000000007631B0h
2743B98 mov byte ptr [724FACFh],1
2743B9F mov [rsp+90h],rbp
2743BA7 xor r14d,r14d
2743BAA mov [rsp+98h],rsi
2743BB2 xor edx,edx
2743BB4 mov [rsp+70h],rdi
2743BB9 mov ecx,12B6h
2743BBE movaps [rsp+60h],xmm6
2743BC3 movaps [rsp+50h],xmm7
2743BC8 mov [rsp+0A0h],r14
2743BD0 call 00000000028468F0h
2743BD5 xor edx,edx
2743BD7 test al,al
2743BD9 jne near ptr 0000000002743F92h
2743BDF mov ecx,62Eh
2743BE4 call 00000000028468F0h
2743BE9 test al,al
2743BEB jne short 0000000002743C06h
2743BED mov rax,[rbx+20h]
2743BF1 test rax,rax
2743BF4 jne short 0000000002743C32h
2743BF6 mov edx,[rbx+50h]
2743BF9 xor r8d,r8d
2743BFC mov rcx,rbx
2743BFF call 000000000273C3E0h ; GetSquad
2743C04 jmp short 0000000002743C29h
2743C06 xor edx,edx
2743C08 mov ecx,62Eh
2743C0D call 00000000028467E0h
2743C12 test rax,rax
2743C15 je near ptr 0000000002743FD6h
2743C1B xor r8d,r8d
2743C1E mov rdx,rbx
2743C21 mov rcx,rax
2743C24 call 000000000281FB00h
2743C29 test rax,rax
2743C2C je near ptr 0000000002743FD6h
2743C32 mov rdi,[rax+20h]
2743C36 xor edx,edx
2743C38 mov ecx,62Eh
2743C3D call 00000000028468F0h
2743C42 test al,al
2743C44 jne short 0000000002743C5Fh
2743C46 mov rax,[rbx+20h]
2743C4A test rax,rax
2743C4D jne short 0000000002743C8Bh
2743C4F mov edx,[rbx+50h]
2743C52 xor r8d,r8d
2743C55 mov rcx,rbx
2743C58 call 000000000273C3E0h ; GetSquad
2743C5D jmp short 0000000002743C82h
2743C5F xor edx,edx
2743C61 mov ecx,62Eh
2743C66 call 00000000028467E0h
2743C6B test rax,rax
2743C6E je near ptr 0000000002743FD6h
2743C74 xor r8d,r8d
2743C77 mov rdx,rbx
2743C7A mov rcx,rax
2743C7D call 000000000281FB00h
2743C82 test rax,rax
2743C85 je near ptr 0000000002743FD6h
2743C8B test rdi,rdi
2743C8E je near ptr 0000000002743FD6h
2743C94 mov r8,[6F0D7A0h]
2743C9B mov rcx,rdi
2743C9E mov edx,[rax+14h]
2743CA1 call 000000000325FC50h
2743CA6 test rax,rax
2743CA9 je near ptr 0000000002743FD6h
2743CAF mov rdx,[6F06768h]
2743CB6 lea rcx,[rax+28h]
2743CBA call 0000000003480820h
2743CBF mov rdi,rax
2743CC2 test rax,rax
2743CC5 je near ptr 0000000002743FAFh
2743CCB xor r8d,r8d
2743CCE lea rcx,[rsp+30h]
2743CD3 mov rdx,rax
2743CD6 call 000000000270F320h
2743CDB xor r8d,r8d
2743CDE lea rcx,[rsp+40h]
2743CE3 mov rdx,rdi
2743CE6 movsd xmm6,qword ptr [rax]
2743CEA mov esi,[rax+8]
2743CED call 000000000270F520h
2743CF2 mov rcx,[6F07A48h]
2743CF9 movups xmm7,[rax]
2743CFC cmp [rcx+0E0h],r14d
2743D03 jne short 0000000002743D0Ah
2743D05 call 00000000006E3490h
2743D0A xor ecx,ecx
2743D0C call 000000000284D2C0h ; get_world
2743D11 test rax,rax
2743D14 je near ptr 0000000002743FD6h
2743D1A mov rbp,[rax+48h]
2743D1E test rbp,rbp
2743D21 je near ptr 0000000002743FD6h
2743D27 lea rdx,[rbx+28h]
2743D2B xor r8d,r8d
2743D2E mov rcx,rbp
2743D31 call 0000000002655BF0h ; UpdateCharacterList
2743D36 xor r9d,r9d
2743D39 movdqa [rsp+40h],xmm7
2743D3F lea r8,[rsp+40h]
2743D44 movsd qword ptr [rsp+30h],xmm6
2743D4A lea rdx,[rsp+30h]
2743D4F mov [rsp+38h],esi
2743D53 mov rcx,rbp
2743D56 call 00000000026559D0h ; SetCenterPosAndRot
2743D5B xor r9d,r9d
2743D5E movdqa [rsp+40h],xmm7
2743D64 lea r8,[rsp+40h]
2743D69 movsd qword ptr [rsp+30h],xmm6
2743D6F lea rdx,[rsp+30h]
2743D74 mov [rsp+38h],esi
2743D78 mov rcx,rbp
2743D7B call 0000000002655F30h ; UpdateInteractCenter
2743D80 xor r8d,r8d
2743D83 mov dl,1
2743D85 mov rcx,rbp
2743D88 call 0000000002656010h ; UpdateSlots
2743D8D mov esi,r14d
2743D90 xor edx,edx
2743D92 mov ecx,62Eh
2743D97 call 00000000028468F0h
2743D9C test al,al
2743D9E jne short 0000000002743DB9h
2743DA0 mov rax,[rbx+20h]
2743DA4 test rax,rax
2743DA7 jne short 0000000002743DE5h
2743DA9 mov edx,[rbx+50h]
2743DAC xor r8d,r8d
2743DAF mov rcx,rbx
2743DB2 call 000000000273C3E0h ; GetSquad
2743DB7 jmp short 0000000002743DDCh
2743DB9 xor edx,edx
2743DBB mov ecx,62Eh
2743DC0 call 00000000028467E0h
2743DC5 test rax,rax
2743DC8 je near ptr 0000000002743FD6h
2743DCE xor r8d,r8d
2743DD1 mov rdx,rbx
2743DD4 mov rcx,rax
2743DD7 call 000000000281FB00h
2743DDC test rax,rax
2743DDF je near ptr 0000000002743FD6h
2743DE5 mov rcx,[rax+20h]
2743DE9 test rcx,rcx
2743DEC je near ptr 0000000002743FD6h
2743DF2 cmp esi,[rcx+18h]
2743DF5 jge near ptr 0000000002743FAFh
2743DFB xor edx,edx
2743DFD mov ecx,868h
2743E02 call 00000000028468F0h
2743E07 xor edx,edx
2743E09 test al,al
2743E0B jne short 0000000002743E65h
2743E0D mov ecx,62Eh
2743E12 call 00000000028468F0h
2743E17 test al,al
2743E19 jne short 0000000002743E34h
2743E1B mov rax,[rbx+20h]
2743E1F test rax,rax
2743E22 jne short 0000000002743E60h
2743E24 mov edx,[rbx+50h]
2743E27 xor r8d,r8d
2743E2A mov rcx,rbx
2743E2D call 000000000273C3E0h ; GetSquad
2743E32 jmp short 0000000002743E57h
2743E34 xor edx,edx
2743E36 mov ecx,62Eh
2743E3B call 00000000028467E0h
2743E40 test rax,rax
2743E43 je near ptr 0000000002743FD6h
2743E49 xor r8d,r8d
2743E4C mov rdx,rbx
2743E4F mov rcx,rax
2743E52 call 000000000281FB00h
2743E57 test rax,rax
2743E5A je near ptr 0000000002743FD6h
2743E60 mov eax,[rax+14h]
2743E63 jmp short 0000000002743E86h
2743E65 mov ecx,868h
2743E6A call 00000000028467E0h
2743E6F test rax,rax
2743E72 je near ptr 0000000002743FD6h
2743E78 xor r8d,r8d
2743E7B mov rdx,rbx
2743E7E mov rcx,rax
2743E81 call 00000000012F1420h
2743E86 cmp esi,eax
2743E88 je near ptr 0000000002743F8Bh
2743E8E xor edx,edx
2743E90 mov rcx,rbx
2743E93 call 0000000002744730h ; get_curSquad
2743E98 test rax,rax
2743E9B je near ptr 0000000002743FD6h
2743EA1 mov rcx,[rax+20h]
2743EA5 test rcx,rcx
2743EA8 je near ptr 0000000002743FD6h
2743EAE mov r8,[6F0D7A0h]
2743EB5 mov edx,esi
2743EB7 call 000000000325FC50h
2743EBC mov rdi,rax
2743EBF test rax,rax
2743EC2 je near ptr 0000000002743FD6h
2743EC8 mov rdx,[6F06E40h]
2743ECF lea rcx,[rax+28h]
2743ED3 call 0000000003480A80h
2743ED8 test al,al
2743EDA je near ptr 0000000002743F8Bh
2743EE0 mov rdx,[6F06768h]
2743EE7 lea rcx,[rdi+28h]
2743EEB call 0000000003480820h
2743EF0 xor r8d,r8d
2743EF3 mov rdx,rax
2743EF6 mov rcx,rbp
2743EF9 call 0000000002654C80h ; GetSlotIndex
2743EFE mov [rsp+0A0h],rax
2743F06 test al,al
2743F08 je near ptr 0000000002743F8Bh
2743F0E mov rdx,[6F06768h]
2743F15 lea rcx,[rdi+28h]
2743F19 call 0000000003480820h
2743F1E test rax,rax
2743F21 je short 0000000002743F8Bh
2743F23 xor edx,edx
2743F25 mov rcx,rax
2743F28 call 000000000270E300h
2743F2D mov rdi,rax
2743F30 test rax,rax
2743F33 je short 0000000002743F8Bh
2743F35 mov rdx,[6ECDD00h]
2743F3C lea rcx,[rsp+0A0h]
2743F44 call 000000000343B360h
2743F49 xor r9d,r9d
2743F4C mov [rsp+20h],r14
2743F51 mov r8d,eax
2743F54 lea rcx,[rsp+40h]
2743F59 mov rdx,rbp
2743F5C call 0000000002654F90h ; GetSlot
2743F61 mov r9,[rdi]
2743F64 lea rdx,[rsp+30h]
2743F69 mov rcx,rdi
2743F6C movsd xmm0,qword ptr [rax]
2743F70 mov eax,[rax+8]
2743F73 mov r8,[r9+420h]
2743F7A movsd qword ptr [rsp+30h],xmm0
2743F80 mov [rsp+38h],eax
2743F84 call qword ptr [r9+418h]
2743F8B inc esi
2743F8D jmp near ptr 0000000002743D90h
2743F92 mov ecx,12B6h
2743F97 call 00000000028467E0h
2743F9C test rax,rax
2743F9F je short 0000000002743FD6h
2743FA1 xor r8d,r8d
2743FA4 mov rdx,rbx
2743FA7 mov rcx,rax
2743FAA call 00000000012EFA00h
2743FAF movaps xmm7,[rsp+50h]
2743FB4 movaps xmm6,[rsp+60h]
2743FB9 mov rdi,[rsp+70h]
2743FBE mov rsi,[rsp+98h]
2743FC6 mov rbp,[rsp+90h]
2743FCE add rsp,78h
2743FD2 pop r14
2743FD4 pop rbx
2743FD5 ret
2743FD6 call 0000000000763330h
2743FDB int 3
2743FDC int 3
2743FDD int 3
2743FDE int 3
2743FDF int 3
2743FE0 mov [rsp+18h],rbx
2743FE5 push rdi
2743FE6 sub rsp,30h
2743FEA cmp byte ptr [724FAE3h],0
2743FF1 mov rbx,rdx
2743FF4 mov rdi,rcx
2743FF7 jne short 0000000002744024h
2743FF9 lea rcx,[6F07A48h]
2744000 call 00000000007631B0h
2744005 lea rcx,[6F0D560h]
274400C call 00000000007631B0h
2744011 lea rcx,[6F0D7A0h]
2744018 call 00000000007631B0h
274401D mov byte ptr [724FAE3h],1
2744024 mov [rsp+40h],rbp
2744029 xor edx,edx
274402B mov ecx,866h
2744030 mov [rsp+48h],rsi
2744035 call 00000000028468F0h
274403A test al,al
274403C jne near ptr 00000000027441A7h
2744042 mov rcx,[6F07A48h]
2744049 cmp dword ptr [rcx+0E0h],0
2744050 jne short 0000000002744057h
2744052 call 00000000006E3490h
2744057 xor ecx,ecx
2744059 call 000000000284CC60h ; get_player
274405E test rax,rax
2744061 je near ptr 00000000027441CBh
2744067 mov rbp,[rax+30h]
274406B xor esi,esi
274406D nop dword ptr [rax]
2744070 xor edx,edx
2744072 mov ecx,62Eh
2744077 call 00000000028468F0h
274407C test al,al
274407E jne short 0000000002744099h
2744080 mov rax,[rdi+20h]
2744084 test rax,rax
2744087 jne short 00000000027440C5h
2744089 mov edx,[rdi+50h]
274408C xor r8d,r8d
274408F mov rcx,rdi
2744092 call 000000000273C3E0h ; GetSquad
2744097 jmp short 00000000027440BCh
2744099 xor edx,edx
274409B mov ecx,62Eh
27440A0 call 00000000028467E0h
27440A5 test rax,rax
27440A8 je near ptr 00000000027441CBh
27440AE xor r8d,r8d
27440B1 mov rdx,rdi
27440B4 mov rcx,rax
27440B7 call 000000000281FB00h
27440BC test rax,rax
27440BF je near ptr 00000000027441CBh
27440C5 mov rcx,[rax+20h]
27440C9 test rcx,rcx
27440CC je near ptr 00000000027441CBh
27440D2 cmp esi,[rcx+18h]
27440D5 jge near ptr 0000000002744192h
27440DB xor edx,edx
27440DD mov ecx,62Eh
27440E2 call 00000000028468F0h
27440E7 test al,al
27440E9 jne short 0000000002744104h
27440EB mov rax,[rdi+20h]
27440EF test rax,rax
27440F2 jne short 0000000002744130h
27440F4 mov edx,[rdi+50h]
27440F7 xor r8d,r8d
27440FA mov rcx,rdi
27440FD call 000000000273C3E0h ; GetSquad
2744102 jmp short 0000000002744127h
2744104 xor edx,edx
2744106 mov ecx,62Eh
274410B call 00000000028467E0h
2744110 test rax,rax
2744113 je near ptr 00000000027441CBh
2744119 xor r8d,r8d
274411C mov rdx,rdi
274411F mov rcx,rax
2744122 call 000000000281FB00h
2744127 test rax,rax
274412A je near ptr 00000000027441CBh
2744130 mov rcx,[rax+20h]
2744134 test rcx,rcx
2744137 je near ptr 00000000027441CBh
274413D mov r8,[6F0D7A0h]
2744144 mov edx,esi
2744146 call 000000000325FC50h
274414B test rax,rax
274414E je short 00000000027441CBh
2744150 test rbp,rbp
2744153 je short 00000000027441CBh
2744155 mov rdx,[rax+18h]
2744159 xor r8d,r8d
274415C mov rcx,rbp
274415F call 000000000287A370h ; GetCharInfo
2744164 test rax,rax
2744167 je short 00000000027441CBh
2744169 cmp byte ptr [rax+40h],0
274416D je short 0000000002744176h
274416F inc esi
2744171 jmp near ptr 0000000002744070h
2744176 mov r9,rbx
2744179 mov qword ptr [rsp+20h],0
2744182 mov r8d,3
2744188 mov edx,esi
274418A mov rcx,rdi
274418D call 000000000273F4D0h ; SetLeaderByClient
2744192 mov rsi,[rsp+48h]
2744197 mov rbp,[rsp+40h]
274419C mov rbx,[rsp+50h]
27441A1 add rsp,30h
27441A5 pop rdi
27441A6 ret
27441A7 xor edx,edx
27441A9 mov ecx,866h
27441AE call 00000000028467E0h
27441B3 test rax,rax
27441B6 je short 00000000027441CBh
27441B8 xor r9d,r9d
27441BB mov r8,rbx
27441BE mov rdx,rdi
27441C1 mov rcx,rax
27441C4 call 000000000282B1E0h
27441C9 jmp short 0000000002744192h
27441CB call 0000000000763330h
27441D0 int 3
27441D1 int 3
27441D2 int 3
27441D3 int 3
27441D4 int 3
27441D5 int 3
27441D6 int 3
27441D7 int 3
27441D8 int 3
27441D9 int 3
27441DA int 3
27441DB int 3
27441DC int 3
27441DD int 3
27441DE int 3
27441DF int 3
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
