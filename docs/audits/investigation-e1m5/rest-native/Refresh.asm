FUNCTION _RefreshCharacterInst 27426D0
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
