FUNCTION Handle_CharSyncStats 287BDE0
287BDE0 mov [rsp+10h],rbx
287BDE5 push rdi
287BDE6 sub rsp,20h
287BDEA cmp byte ptr [725078Bh],0
287BDF1 mov rbx,rdx
287BDF4 mov rdi,rcx
287BDF7 jne short 000000000287BE0Ch
287BDF9 lea rcx,[6E42758h]
287BE00 call 00000000007631B0h
287BE05 mov byte ptr [725078Bh],1
287BE0C xor edx,edx
287BE0E mov [rsp+30h],rsi
287BE13 mov ecx,0F67h
287BE18 call 00000000028468F0h
287BE1D test al,al
287BE1F jne short 000000000287BE9Dh
287BE21 test rbx,rbx
287BE24 je near ptr 000000000287BECEh
287BE2A mov rdx,[rbx+18h]
287BE2E xor r8d,r8d
287BE31 mov rcx,rdi
287BE34 call 000000000287A370h ; GetCharInfo
287BE39 mov rdi,rax
287BE3C test rax,rax
287BE3F je short 000000000287BE8Dh
287BE41 movzx ecx,byte ptr [rbx+20h]
287BE45 mov [rax+40h],cl
287BE48 mov rcx,[6E42758h]
287BE4F mov rsi,[rbx+28h]
287BE53 call 00000000006FACF0h
287BE58 mov rbx,rax
287BE5B test rax,rax
287BE5E je short 000000000287BECEh
287BE60 xor edx,edx
287BE62 mov rcx,rax
287BE65 call 00000000007FE7D0h
287BE6A test rsi,rsi
287BE6D je short 000000000287BECEh
287BE6F mov rcx,[rsi+18h]
287BE73 mov rdx,rbx
287BE76 mov [rbx+10h],rcx
287BE7A mov ecx,[rsi+20h]
287BE7D mov [rbx+18h],ecx
287BE80 lea rcx,[rdi+28h]
287BE84 mov [rdi+28h],rbx
287BE88 call 0000000000762CD0h
287BE8D mov rsi,[rsp+30h]
287BE92 mov rbx,[rsp+38h]
287BE97 add rsp,20h
287BE9B pop rdi
287BE9C ret
287BE9D xor edx,edx
287BE9F mov ecx,0F67h
287BEA4 call 00000000028467E0h
287BEA9 test rax,rax
287BEAC je short 000000000287BECEh
287BEAE xor r9d,r9d
287BEB1 mov r8,rbx
287BEB4 mov rdx,rdi
287BEB7 mov rcx,rax
287BEBA mov rsi,[rsp+30h]
287BEBF mov rbx,[rsp+38h]
287BEC4 add rsp,20h
287BEC8 pop rdi
287BEC9 jmp near ptr 00000000012FB340h
287BECE call 0000000000763330h
287BED3 int 3
287BED4 int 3
287BED5 int 3
287BED6 int 3
287BED7 int 3
287BED8 int 3
287BED9 int 3
287BEDA int 3
287BEDB int 3
287BEDC int 3
287BEDD int 3
287BEDE int 3
287BEDF int 3
287BEE0 mov [rsp+8],rbx
287BEE5 push rdi
287BEE6 sub rsp,20h
287BEEA cmp byte ptr [7250778h],0
287BEF1 mov rbx,rdx
287BEF4 mov rdi,rcx
287BEF7 jne short 000000000287BF30h
287BEF9 lea rcx,[6ED9218h]
287BF00 call 00000000007631B0h
287BF05 lea rcx,[6F05EE8h]
287BF0C call 00000000007631B0h
287BF11 lea rcx,[6F60040h]
287BF18 call 00000000007631B0h
287BF1D lea rcx,[6E48DB0h]
287BF24 call 00000000007631B0h
287BF29 mov byte ptr [7250778h],1
287BF30 xor edx,edx
287BF32 mov ecx,0F32h
287BF37 call 00000000028468F0h
287BF3C test al,al
287BF3E jne short 000000000287BF9Fh
287BF40 test rbx,rbx
287BF43 je near ptr 000000000287BFCBh
287BF49 mov edx,[rbx+18h]
287BF4C mov [rdi+3Ch],edx
287BF4F mov r8,[6ED9218h]
287BF56 mov rcx,[6E48DB0h]
287BF5D call 0000000002CC2980h
287BF62 mov rcx,[6F60040h]
287BF69 xor edx,edx
287BF6B call 0000000002061360h
287BF70 mov rcx,[6F05EE8h]
287BF77 mov rbx,rax
287BF7A cmp dword ptr [rcx+0E0h],0
287BF81 jne short 000000000287BF88h
287BF83 call 00000000006E3490h
287BF88 xor r8d,r8d
287BF8B xor edx,edx
287BF8D mov rcx,rbx
287BF90 mov rbx,[rsp+30h]
287BF95 add rsp,20h
287BF99 pop rdi
287BF9A jmp near ptr 00000000023E87D0h ; ShowUIToast
287BF9F xor edx,edx
287BFA1 mov ecx,0F32h
287BFA6 call 00000000028467E0h
287BFAB test rax,rax
287BFAE je short 000000000287BFCBh
287BFB0 xor r9d,r9d
287BFB3 mov r8,rbx
287BFB6 mov rdx,rdi
287BFB9 mov rcx,rax
287BFBC mov rbx,[rsp+30h]
287BFC1 add rsp,20h
287BFC5 pop rdi
287BFC6 jmp near ptr 00000000012FB340h
287BFCB call 0000000000763330h
287BFD0 int 3
287BFD1 int 3
287BFD2 int 3
287BFD3 int 3
287BFD4 int 3
287BFD5 int 3
287BFD6 int 3
287BFD7 int 3
287BFD8 int 3
287BFD9 int 3
287BFDA int 3
287BFDB int 3
287BFDC int 3
287BFDD int 3
287BFDE int 3
287BFDF int 3
287BFE0 mov [rsp+8],rbx
287BFE5 mov [rsp+10h],rsi
287BFEA push rdi
287BFEB sub rsp,50h
287BFEF cmp byte ptr [7250786h],0
287BFF6 mov rbx,rdx
287BFF9 mov rdi,rcx
287BFFC jne short 000000000287C065h
287BFFE lea rcx,[6E375C0h]
287C005 call 00000000007631B0h
287C00A lea rcx,[6E3C7E0h]
287C011 call 00000000007631B0h
287C016 lea rcx,[6ED9460h]
287C01D call 00000000007631B0h
287C022 lea rcx,[6F07A48h]
287C029 call 00000000007631B0h
287C02E lea rcx,[6F21EC0h]
287C035 call 00000000007631B0h
287C03A lea rcx,[6F06768h]
287C041 call 00000000007631B0h
287C046 lea rcx,[6F22E80h]
287C04D call 00000000007631B0h
287C052 lea rcx,[6E51690h]
287C059 call 00000000007631B0h
287C05E mov byte ptr [7250786h],1
287C065 xor esi,esi
287C067 xorps xmm0,xmm0
287C06A xor edx,edx
287C06C mov [rsp+78h],rsi
287C071 mov ecx,0F62h
287C076 mov [rsp+20h],rsi
287C07B movups [rsp+28h],xmm0
287C080 call 00000000028468F0h
287C085 test al,al
287C087 jne near ptr 000000000287C2B0h
287C08D mov rcx,[6F07A48h]
287C094 cmp [rcx+0E0h],esi
287C09A jne short 000000000287C0A1h
287C09C call 00000000006E3490h
287C0A1 xor ecx,ecx
287C0A3 call 000000000284CC60h ; get_player
287C0A8 test rax,rax
287C0AB je near ptr 000000000287C2E2h
287C0B1 test rbx,rbx
287C0B4 je near ptr 000000000287C2E2h
287C0BA mov rcx,[rax+40h]
287C0BE test rcx,rcx
287C0C1 je near ptr 000000000287C2E2h
287C0C7 mov rdx,[rbx+20h]
287C0CB lea r8,[rsp+78h]
287C0D0 xor r9d,r9d
287C0D3 call 00000000022B8420h
287C0D8 test al,al
287C0DA je short 000000000287C123h
287C0DC mov rdx,[rsp+78h]
287C0E1 test rdx,rdx
287C0E4 je near ptr 000000000287C2E2h
287C0EA mov rdx,[rdx+28h]
287C0EE test rdx,rdx
287C0F1 je short 000000000287C123h
287C0F3 mov r8,[6F21EC0h]
287C0FA mov r9,[rdx]
287C0FD movzx eax,byte ptr [r8+12Ch]
287C105 cmp [r9+12Ch],al
287C10C jb short 000000000287C123h
287C10E movzx ecx,al
287C111 mov rax,[r9+0C8h]
287C118 cmp [rax+rcx*8-8],r8
287C11D jne short 000000000287C123h
287C11F mov [rdx+38h],rsi
287C123 mov rcx,[6F07A48h]
287C12A cmp [rcx+0E0h],esi
287C130 jne short 000000000287C137h
287C132 call 00000000006E3490h
287C137 xor ecx,ecx
287C139 call 000000000284CC60h ; get_player
287C13E test rax,rax
287C141 je near ptr 000000000287C2E2h
287C147 mov rcx,[rax+40h]
287C14B test rcx,rcx
287C14E je near ptr 000000000287C2E2h
287C154 mov rdx,[rbx+18h]
287C158 lea r8,[rsp+20h]
287C15D xor r9d,r9d
287C160 call 00000000022B8580h
287C165 test al,al
287C167 je near ptr 000000000287C259h
287C16D mov rdi,[rsp+20h]
287C172 test rdi,rdi
287C175 je near ptr 000000000287C2E2h
287C17B mov rdi,[rdi+28h]
287C17F test rdi,rdi
287C182 je near ptr 000000000287C259h
287C188 mov rdx,[6F22E80h]
287C18F mov r8,[rdi]
287C192 movzx eax,byte ptr [rdx+12Ch]
287C199 cmp [r8+12Ch],al
287C1A0 jb near ptr 000000000287C259h
287C1A6 movzx ecx,al
287C1A9 mov rax,[r8+0C8h]
287C1B0 cmp [rax+rcx*8-8],rdx
287C1B5 jne near ptr 000000000287C259h
287C1BB mov [rdi+58h],rsi
287C1BF mov rcx,[6F07A48h]
287C1C6 cmp [rcx+0E0h],esi
287C1CC jne short 000000000287C1D3h
287C1CE call 00000000006E3490h
287C1D3 xor ecx,ecx
287C1D5 call 000000000284D2C0h ; get_world
287C1DA test rax,rax
287C1DD je near ptr 000000000287C2E2h
287C1E3 mov r8,[rdi+50h]
287C1E7 lea rcx,[rsp+38h]
287C1EC xor r9d,r9d
287C1EF mov rdx,rax
287C1F2 call 0000000002659E90h ; GetCharacterByInstId
287C1F7 mov rdx,[6F06768h]
287C1FE lea rcx,[rsp+28h]
287C203 movups xmm0,[rax]
287C206 movups [rsp+28h],xmm0
287C20B call 0000000003480820h
287C210 mov rdi,rax
287C213 test rax,rax
287C216 je short 000000000287C259h
287C218 mov rdx,[6E375C0h]
287C21F mov rcx,rax
287C222 call 0000000002C7C260h
287C227 test rax,rax
287C22A je short 000000000287C23Bh
287C22C xor r8d,r8d
287C22F mov rcx,rax
287C232 lea edx,[r8+6]
287C236 call 000000000261E8C0h
287C23B mov rdx,[6E3C7E0h]
287C242 mov rcx,rdi
287C245 call 0000000002C7C260h
287C24A test rax,rax
287C24D je short 000000000287C259h
287C24F xor edx,edx
287C251 mov rcx,rax
287C254 call 00000000024E3300h
287C259 mov rcx,[6F07A48h]
287C260 cmp [rcx+0E0h],esi
287C266 jne short 000000000287C26Dh
287C268 call 00000000006E3490h
287C26D xor ecx,ecx
287C26F call 000000000284CC60h ; get_player
287C274 test rax,rax
287C277 je short 000000000287C2E2h
287C279 mov rcx,[rax+28h]
287C27D test rcx,rcx
287C280 je short 000000000287C2E2h
287C282 xor edx,edx
287C284 call 000000000273FCF0h ; WriteEventLog
287C289 mov r8,[6ED9460h]
287C290 mov rdx,[rbx+18h]
287C294 mov rcx,[6E51690h]
287C29B call 0000000002CC3530h
287C2A0 mov rbx,[rsp+60h]
287C2A5 mov rsi,[rsp+68h]
287C2AA add rsp,50h
287C2AE pop rdi
287C2AF ret
287C2B0 xor edx,edx
287C2B2 mov ecx,0F62h
287C2B7 call 00000000028467E0h
287C2BC test rax,rax
287C2BF je short 000000000287C2E2h
287C2C1 xor r9d,r9d
287C2C4 mov r8,rbx
287C2C7 mov rdx,rdi
287C2CA mov rcx,rax
287C2CD call 00000000012FB340h
287C2D2 mov rbx,[rsp+60h]
287C2D7 mov rsi,[rsp+68h]
287C2DC add rsp,50h
287C2E0 pop rdi
287C2E1 ret
287C2E2 call 0000000000763330h
287C2E7 int 3
287C2E8 int 3
287C2E9 int 3
287C2EA int 3
287C2EB int 3
287C2EC int 3
287C2ED int 3
287C2EE int 3
287C2EF int 3
287C2F0 mov [rsp+8],rbx
287C2F5 mov [rsp+18h],rsi
287C2FA mov [rsp+10h],rdx
287C2FF push rdi
287C300 push r14
287C302 push r15
287C304 sub rsp,90h
287C30B mov r15,rdx
287C30E mov rbx,rcx
287C311 cmp byte ptr [7250783h],0
287C318 jne near ptr 000000000287C3D9h
287C31E lea rcx,[6DF6898h]
287C325 call 00000000007631B0h
287C32A lea rcx,[6DF6AE0h]
287C331 call 00000000007631B0h
287C336 lea rcx,[6ED6F98h]
287C33D call 00000000007631B0h
287C342 lea rcx,[6ED71E0h]
287C349 call 00000000007631B0h
287C34E lea rcx,[6E375C0h]
287C355 call 00000000007631B0h
287C35A lea rcx,[6F21C80h]
287C361 call 00000000007631B0h
287C366 lea rcx,[6EDBB18h]
287C36D call 00000000007631B0h
287C372 lea rcx,[6F07A48h]
287C379 call 00000000007631B0h
287C37E lea rcx,[6DE5028h]
287C385 call 00000000007631B0h
287C38A lea rcx,[6F03CA8h]
287C391 call 00000000007631B0h
287C396 lea rcx,[6DE96D8h]
287C39D call 00000000007631B0h
287C3A2 lea rcx,[6E081F0h]
287C3A9 call 00000000007631B0h
287C3AE lea rcx,[6F3EEC8h]
287C3B5 call 00000000007631B0h
287C3BA lea rcx,[6F06768h]
287C3C1 call 00000000007631B0h
287C3C6 lea rcx,[6E5A888h]
287C3CD call 00000000007631B0h
287C3D2 mov byte ptr [7250783h],1
287C3D9 xor esi,esi
287C3DB mov [rsp+28h],rsi
287C3E0 mov [rsp+30h],rsi
287C3E5 xorps xmm0,xmm0
287C3E8 movups [rsp+58h],xmm0
287C3ED mov [rsp+38h],rsi
287C3F2 mov [rsp+0C8h],esi
287C3F9 movups [rsp+68h],xmm0
287C3FE xor edx,edx
287C400 mov ecx,0F44h
287C405 call 00000000028468F0h
287C40A test al,al
287C40C jne near ptr 000000000287C78Ch
287C412 test r15,r15
287C415 je near ptr 000000000287C7B0h
287C41B xor r8d,r8d
287C41E mov rdx,[r15+18h]
287C422 mov rcx,rbx
287C425 call 000000000287A370h ; GetCharInfo
287C42A mov r14,rax
287C42D mov [rsp+50h],rax
287C432 test rax,rax
287C435 je near ptr 000000000287C773h
287C43B mov rcx,[rax+10h]
287C43F test rcx,rcx
287C442 je near ptr 000000000287C7B0h
287C448 mov r9,[6ED71E0h]
287C44F lea r8,[rsp+28h]
287C454 mov edx,[r15+20h]
287C458 call 0000000003B56930h
287C45D test al,al
287C45F je near ptr 000000000287C4FEh
287C465 mov rcx,[6F07A48h]
287C46C cmp [rcx+0E0h],esi
287C472 jne short 000000000287C479h
287C474 call 00000000006E3490h
287C479 xor ecx,ecx
287C47B call 000000000284CC60h ; get_player
287C480 test rax,rax
287C483 je near ptr 000000000287C7B0h
287C489 mov rcx,[rax+40h]
287C48D test rcx,rcx
287C490 je near ptr 000000000287C7B0h
287C496 xor r9d,r9d
287C499 lea r8,[rsp+30h]
287C49E mov rdx,[rsp+28h]
287C4A3 call 00000000022B7690h
287C4A8 test al,al
287C4AA je short 000000000287C4FEh
287C4AC mov r8,[rsp+30h]
287C4B1 test r8,r8
287C4B4 je near ptr 000000000287C7B0h
287C4BA mov r8,[r8+28h]
287C4BE mov rdx,[6F21C80h]
287C4C5 test r8,r8
287C4C8 je near ptr 000000000287C7B0h
287C4CE mov r9,[r8]
287C4D1 movzx eax,byte ptr [rdx+12Ch]
287C4D8 cmp [r9+12Ch],al
287C4DF jb near ptr 000000000287C7B6h
287C4E5 movzx ecx,al
287C4E8 mov rax,[r9+0C8h]
287C4EF cmp [rax+rcx*8-8],rdx
287C4F4 jne near ptr 000000000287C7B6h
287C4FA mov [r8+28h],rsi
287C4FE mov rcx,[r14+10h]
287C502 test rcx,rcx
287C505 je near ptr 000000000287C7B0h
287C50B mov r8,[6ED6F98h]
287C512 mov edx,[r15+20h]
287C516 call 0000000003B4FA50h
287C51B mov rcx,[r14+18h]
287C51F test rcx,rcx
287C522 je near ptr 000000000287C7B0h
287C528 mov rdx,[6DF6AE0h]
287C52F call 0000000003AE2800h
287C534 mov rcx,[r15+28h]
287C538 test rcx,rcx
287C53B je near ptr 000000000287C7B0h
287C541 mov rdx,[6F3EEC8h]
287C548 call 00000000033C2260h
287C54D mov [rsp+20h],rax
287C552 mov [rsp+40h],rsi
287C557 lea rbx,[rsp+20h]
287C55C mov [rsp+48h],rbx
287C561 mov r8,[rsp+20h]
287C566 test r8,r8
287C569 je near ptr 000000000287C7CAh
287C56F xor ecx,ecx
287C571 mov rdx,[6DE96D8h]
287C578 call 00000000000049F0h
287C57D test al,al
287C57F je near ptr 000000000287C659h
287C585 mov rdi,[rsp+20h]
287C58A test rdi,rdi
287C58D je near ptr 000000000287C7C5h
287C593 mov r9,[6F03CA8h]
287C59A mov r10,[rdi]
287C59D movzx ecx,si
287C5A0 movzx edx,word ptr [r10+12Ah]
287C5A8 cmp si,dx
287C5AB jae short 000000000287C5C8h
287C5AD mov r8,[r10+0B0h]
287C5B4 movzx eax,cx
287C5B7 add rax,rax
287C5BA cmp [r8+rax*8],r9
287C5BE je short 000000000287C63Eh
287C5C0 inc cx
287C5C3 cmp cx,dx
287C5C6 jb short 000000000287C5B4h
287C5C8 xor r8d,r8d
287C5CB mov rdx,r9
287C5CE mov rcx,rdi
287C5D1 call 00000000006E6C50h
287C5D6 mov r8,rax
287C5D9 mov rax,[r8]
287C5DC mov r8,[r8+8]
287C5E0 mov rdx,rdi
287C5E3 lea rcx,[rsp+80h]
287C5EB call rax
287C5ED movups xmm0,[rax]
287C5F0 movups [rsp+58h],xmm0
287C5F5 mov r9,[6E081F0h]
287C5FC lea r8,[rsp+0C8h]
287C604 lea rdx,[rsp+38h]
287C609 lea rcx,[rsp+58h]
287C60E call 000000000322E300h
287C613 mov rcx,[r14+18h]
287C617 test rcx,rcx
287C61A je near ptr 000000000287C7BFh
287C620 mov r9,[6DF6898h]
287C627 mov r8d,[rsp+0C8h]
287C62F mov rdx,[rsp+38h]
287C634 call 0000000003AE2790h
287C639 jmp near ptr 000000000287C561h
287C63E movzx ecx,cx
287C641 add rcx,rcx
287C644 movsxd r8,dword ptr [r8+rcx*8+8]
287C649 shl r8,4
287C64D add r8,138h
287C654 add r8,r10
287C657 jmp short 000000000287C5D9h
287C659 cmp qword ptr [rbx],0
287C65D je short 000000000287C670h
287C65F xor ecx,ecx
287C661 mov r8,[rbx]
287C664 mov rdx,[6DE5028h]
287C66B call 00000000000032F0h
287C670 jmp short 000000000287C6ABh
287C672 mov rax,[rsp+48h]
287C677 cmp qword ptr [rax],0
287C67B je short 000000000287C68Eh
287C67D xor ecx,ecx
287C67F mov r8,[rax]
287C682 mov rdx,[6DE5028h]
287C689 call 00000000000032F0h
287C68E mov rcx,[rsp+40h]
287C693 test rcx,rcx
287C696 jne near ptr 000000000287C7D0h
287C69C xor esi,esi
287C69E mov r15,[rsp+0B8h]
287C6A6 mov r14,[rsp+50h]
287C6AB mov rcx,[6F07A48h]
287C6B2 cmp dword ptr [rcx+0E0h],0
287C6B9 jne short 000000000287C6C0h
287C6BB call 00000000006E3490h
287C6C0 mov rcx,rsi
287C6C3 call 000000000284D2C0h ; get_world
287C6C8 test rax,rax
287C6CB je near ptr 000000000287C7B0h
287C6D1 xor r9d,r9d
287C6D4 mov r8,[r15+18h]
287C6D8 mov rdx,rax
287C6DB lea rcx,[rsp+80h]
287C6E3 call 0000000002659E90h ; GetCharacterByInstId
287C6E8 movups xmm0,[rax]
287C6EB movups [rsp+68h],xmm0
287C6F0 mov rdx,[6F06768h]
287C6F7 lea rcx,[rsp+68h]
287C6FC call 0000000003480820h
287C701 test rax,rax
287C704 je short 000000000287C729h
287C706 mov rdx,[6E375C0h]
287C70D mov rcx,rax
287C710 call 0000000002C7C260h
287C715 test rax,rax
287C718 je short 000000000287C729h
287C71A xor r8d,r8d
287C71D lea edx,[r8+3]
287C721 mov rcx,rax
287C724 call 000000000261E8C0h
287C729 mov r9,[6EDBB18h]
287C730 mov r8,r15
287C733 mov rdx,r14
287C736 mov rcx,[6E5A888h]
287C73D call 0000000002CC1DE0h
287C742 mov rcx,[6F07A48h]
287C749 cmp dword ptr [rcx+0E0h],0
287C750 jne short 000000000287C757h
287C752 call 00000000006E3490h
287C757 xor ecx,ecx
287C759 call 000000000284CC60h ; get_player
287C75E test rax,rax
287C761 je short 000000000287C7B0h
287C763 mov rcx,[rax+28h]
287C767 test rcx,rcx
287C76A je short 000000000287C7B0h
287C76C xor edx,edx
287C76E call 000000000273FCF0h ; WriteEventLog
287C773 lea r11,[rsp+90h]
287C77B mov rbx,[r11+20h]
287C77F mov rsi,[r11+30h]
287C783 mov rsp,r11
287C786 pop r15
287C788 pop r14
287C78A pop rdi
287C78B ret
287C78C xor edx,edx
287C78E mov ecx,0F44h
287C793 call 00000000028467E0h
287C798 test rax,rax
287C79B je short 000000000287C7B0h
287C79D xor r9d,r9d
287C7A0 mov r8,r15
287C7A3 mov rdx,rbx
287C7A6 mov rcx,rax
287C7A9 call 00000000012FB340h
287C7AE jmp short 000000000287C773h
287C7B0 call 0000000000763330h
287C7B5 int 3
287C7B6 mov rcx,r8
287C7B9 call 0000000000762D00h
287C7BE nop
287C7BF call 0000000000763330h
287C7C4 nop
287C7C5 call 0000000000763330h
287C7CA call 0000000000763330h
287C7CF nop
287C7D0 call 0000000000701080h
287C7D5 int 3
287C7D6 int 3
287C7D7 int 3
287C7D8 int 3
287C7D9 int 3
287C7DA int 3
287C7DB int 3
287C7DC int 3
287C7DD int 3
287C7DE int 3
287C7DF int 3
287C7E0 mov [rsp+8],rbx
287C7E5 mov [rsp+18h],rsi
287C7EA mov [rsp+10h],rdx
287C7EF push rdi
287C7F0 push r14
287C7F2 push r15
287C7F4 sub rsp,0B0h
287C7FB mov r14,rdx
287C7FE mov rbx,rcx
287C801 cmp byte ptr [7250781h],0
287C808 jne near ptr 000000000287C8D5h
287C80E lea rcx,[6DF6898h]
287C815 call 00000000007631B0h
287C81A lea rcx,[6ED6B08h]
287C821 call 00000000007631B0h
287C826 lea rcx,[6DF6AE0h]
287C82D call 00000000007631B0h
287C832 lea rcx,[6ED6F98h]
287C839 call 00000000007631B0h
287C83E lea rcx,[6ED71E0h]
287C845 call 00000000007631B0h
287C84A lea rcx,[6E375C0h]
287C851 call 00000000007631B0h
287C856 lea rcx,[6F21C80h]
287C85D call 00000000007631B0h
287C862 lea rcx,[6EE0410h]
287C869 call 00000000007631B0h
287C86E lea rcx,[6F07A48h]
287C875 call 00000000007631B0h
287C87A lea rcx,[6DE5028h]
287C881 call 00000000007631B0h
287C886 lea rcx,[6F03CA8h]
287C88D call 00000000007631B0h
287C892 lea rcx,[6DE96D8h]
287C899 call 00000000007631B0h
287C89E lea rcx,[6E081F0h]
287C8A5 call 00000000007631B0h
287C8AA lea rcx,[6F3EEC8h]
287C8B1 call 00000000007631B0h
287C8B6 lea rcx,[6F06768h]
287C8BD call 00000000007631B0h
287C8C2 lea rcx,[6E5AAD0h]
287C8C9 call 00000000007631B0h
287C8CE mov byte ptr [7250781h],1
287C8D5 xor esi,esi
287C8D7 mov [rsp+48h],rsi
287C8DC mov [rsp+38h],rsi
287C8E1 mov [rsp+40h],rsi
287C8E6 xorps xmm0,xmm0
287C8E9 movups [rsp+70h],xmm0
287C8EE mov [rsp+50h],rsi
287C8F3 mov [rsp+0E8h],esi
287C8FA movups [rsp+80h],xmm0
287C902 xor edx,edx
287C904 mov ecx,0F42h
287C909 call 00000000028468F0h
287C90E test al,al
287C910 jne near ptr 000000000287CDA0h
287C916 test r14,r14
287C919 je near ptr 000000000287CDC4h
287C91F xor r8d,r8d
287C922 mov rdx,[r14+18h]
287C926 mov rcx,rbx
287C929 call 000000000287A370h ; GetCharInfo
287C92E mov r15,rax
287C931 mov [rsp+68h],rax
287C936 test rax,rax
287C939 je near ptr 000000000287CD87h
287C93F mov rdi,[r14+28h]
287C943 mov rcx,[6F07A48h]
287C94A cmp [rcx+0E0h],esi
287C950 jne short 000000000287C957h
287C952 call 00000000006E3490h
287C957 xor ecx,ecx
287C959 call 000000000284CC60h ; get_player
287C95E test rax,rax
287C961 je near ptr 000000000287CDC4h
287C967 mov rcx,[rax+40h]
287C96B test rcx,rcx
287C96E je near ptr 000000000287CDC4h
287C974 xor r9d,r9d
287C977 lea r8,[rsp+48h]
287C97C mov rdx,rdi
287C97F call 00000000022B7690h
287C984 test al,al
287C986 je near ptr 000000000287CD87h
287C98C mov rdx,[r14+38h]
287C990 test rdx,rdx
287C993 je short 000000000287C9BCh
287C995 xor r8d,r8d
287C998 mov rcx,rbx
287C99B call 000000000287A370h ; GetCharInfo
287C9A0 test rax,rax
287C9A3 je short 000000000287C9BCh
287C9A5 mov [rsp+20h],rsi
287C9AA mov r9,[r14+40h]
287C9AE mov r8,rdi
287C9B1 mov rdx,rax
287C9B4 mov rcx,rbx
287C9B7 call 000000000287E980h ; RemoveEquipFromChar
287C9BC mov rcx,[r15+10h]
287C9C0 test rcx,rcx
287C9C3 je near ptr 000000000287CDC4h
287C9C9 mov r9,[6ED71E0h]
287C9D0 lea r8,[rsp+38h]
287C9D5 mov edx,[r14+20h]
287C9D9 call 0000000003B56930h
287C9DE test al,al
287C9E0 je near ptr 000000000287CA7Fh
287C9E6 mov rcx,[6F07A48h]
287C9ED cmp [rcx+0E0h],esi
287C9F3 jne short 000000000287C9FAh
287C9F5 call 00000000006E3490h
287C9FA xor ecx,ecx
287C9FC call 000000000284CC60h ; get_player
287CA01 test rax,rax
287CA04 je near ptr 000000000287CDC4h
287CA0A mov rcx,[rax+40h]
287CA0E test rcx,rcx
287CA11 je near ptr 000000000287CDC4h
287CA17 xor r9d,r9d
287CA1A lea r8,[rsp+40h]
287CA1F mov rdx,[rsp+38h]
287CA24 call 00000000022B7690h
287CA29 test al,al
287CA2B je short 000000000287CA7Fh
287CA2D mov r8,[rsp+40h]
287CA32 test r8,r8
287CA35 je near ptr 000000000287CDC4h
287CA3B mov r8,[r8+28h]
287CA3F mov rdx,[6F21C80h]
287CA46 test r8,r8
287CA49 je near ptr 000000000287CDC4h
287CA4F mov r9,[r8]
287CA52 movzx eax,byte ptr [rdx+12Ch]
287CA59 cmp [r9+12Ch],al
287CA60 jb near ptr 000000000287CDCAh
287CA66 movzx ecx,al
287CA69 mov rax,[r9+0C8h]
287CA70 cmp [rax+rcx*8-8],rdx
287CA75 jne near ptr 000000000287CDCAh
287CA7B mov [r8+28h],rsi
287CA7F mov r8,[rsp+48h]
287CA84 test r8,r8
287CA87 je near ptr 000000000287CDC4h
287CA8D mov r8,[r8+28h]
287CA91 mov r10,[r14+18h]
287CA95 mov rdx,[6F21C80h]
287CA9C test r8,r8
287CA9F je near ptr 000000000287CDC4h
287CAA5 mov r9,[r8]
287CAA8 movzx eax,byte ptr [rdx+12Ch]
287CAAF cmp [r9+12Ch],al
287CAB6 jb near ptr 000000000287CDEAh
287CABC movzx ecx,al
287CABF mov rax,[r9+0C8h]
287CAC6 cmp [rax+rcx*8-8],rdx
287CACB jne near ptr 000000000287CDEAh
287CAD1 mov [r8+28h],r10
287CAD5 mov rcx,[r15+10h]
287CAD9 test rcx,rcx
287CADC je near ptr 000000000287CDC4h
287CAE2 mov r8,[6ED6F98h]
287CAE9 mov edx,[r14+20h]
287CAED call 0000000003B4FA50h
287CAF2 mov rcx,[r15+10h]
287CAF6 test rcx,rcx
287CAF9 je near ptr 000000000287CDC4h
287CAFF mov r9,[6ED6B08h]
287CB06 mov r8,[r14+28h]
287CB0A mov edx,[r14+20h]
287CB0E call 0000000003AE2790h
287CB13 mov rcx,[r15+18h]
287CB17 test rcx,rcx
287CB1A je near ptr 000000000287CDC4h
287CB20 mov rdx,[6DF6AE0h]
287CB27 call 0000000003AE2800h
287CB2C mov rcx,[r14+30h]
287CB30 test rcx,rcx
287CB33 je near ptr 000000000287CDC4h
287CB39 mov rdx,[6F3EEC8h]
287CB40 call 00000000033C2260h
287CB45 mov [rsp+30h],rax
287CB4A mov [rsp+58h],rsi
287CB4F lea rbx,[rsp+30h]
287CB54 mov [rsp+60h],rbx
287CB59 nop dword ptr [rax]
287CB60 mov r8,[rsp+30h]
287CB65 test r8,r8
287CB68 je near ptr 000000000287CDDEh
287CB6E xor ecx,ecx
287CB70 mov rdx,[6DE96D8h]
287CB77 call 00000000000049F0h
287CB7C test al,al
287CB7E je near ptr 000000000287CC58h
287CB84 mov rdi,[rsp+30h]
287CB89 test rdi,rdi
287CB8C je near ptr 000000000287CDD9h
287CB92 mov r9,[6F03CA8h]
287CB99 mov r10,[rdi]
287CB9C movzx ecx,si
287CB9F movzx edx,word ptr [r10+12Ah]
287CBA7 cmp si,dx
287CBAA jae short 000000000287CBC7h
287CBAC mov r8,[r10+0B0h]
287CBB3 movzx eax,cx
287CBB6 add rax,rax
287CBB9 cmp [r8+rax*8],r9
287CBBD je short 000000000287CC3Dh
287CBBF inc cx
287CBC2 cmp cx,dx
287CBC5 jb short 000000000287CBB3h
287CBC7 xor r8d,r8d
287CBCA mov rdx,r9
287CBCD mov rcx,rdi
287CBD0 call 00000000006E6C50h
287CBD5 mov r8,rax
287CBD8 mov rax,[r8]
287CBDB mov r8,[r8+8]
287CBDF mov rdx,rdi
287CBE2 lea rcx,[rsp+98h]
287CBEA call rax
287CBEC movups xmm0,[rax]
287CBEF movups [rsp+70h],xmm0
287CBF4 mov r9,[6E081F0h]
287CBFB lea r8,[rsp+0E8h]
287CC03 lea rdx,[rsp+50h]
287CC08 lea rcx,[rsp+70h]
287CC0D call 000000000322E300h
287CC12 mov rcx,[r15+18h]
287CC16 test rcx,rcx
287CC19 je near ptr 000000000287CDD3h
287CC1F mov r9,[6DF6898h]
287CC26 mov r8d,[rsp+0E8h]
287CC2E mov rdx,[rsp+50h]
287CC33 call 0000000003AE2790h
287CC38 jmp near ptr 000000000287CB60h
287CC3D movzx ecx,cx
287CC40 add rcx,rcx
287CC43 movsxd r8,dword ptr [r8+rcx*8+8]
287CC48 shl r8,4
287CC4C add r8,138h
287CC53 add r8,r10
287CC56 jmp short 000000000287CBD8h
287CC58 cmp qword ptr [rbx],0
287CC5C je short 000000000287CC6Fh
287CC5E xor ecx,ecx
287CC60 mov r8,[rbx]
287CC63 mov rdx,[6DE5028h]
287CC6A call 00000000000032F0h
287CC6F jmp short 000000000287CCAAh
287CC71 mov rax,[rsp+60h]
287CC76 cmp qword ptr [rax],0
287CC7A je short 000000000287CC8Dh
287CC7C xor ecx,ecx
287CC7E mov r8,[rax]
287CC81 mov rdx,[6DE5028h]
287CC88 call 00000000000032F0h
287CC8D mov rcx,[rsp+58h]
287CC92 test rcx,rcx
287CC95 jne near ptr 000000000287CDE4h
287CC9B xor esi,esi
287CC9D mov r14,[rsp+0D8h]
287CCA5 mov r15,[rsp+68h]
287CCAA mov rcx,[6F07A48h]
287CCB1 cmp dword ptr [rcx+0E0h],0
287CCB8 jne short 000000000287CCBFh
287CCBA call 00000000006E3490h
287CCBF mov rcx,rsi
287CCC2 call 000000000284D2C0h ; get_world
287CCC7 test rax,rax
287CCCA je near ptr 000000000287CDC4h
287CCD0 xor r9d,r9d
287CCD3 mov r8,[r14+18h]
287CCD7 mov rdx,rax
287CCDA lea rcx,[rsp+98h]
287CCE2 call 0000000002659E90h ; GetCharacterByInstId
287CCE7 movups xmm0,[rax]
287CCEA movups [rsp+80h],xmm0
287CCF2 mov rdx,[6F06768h]
287CCF9 lea rcx,[rsp+80h]
287CD01 call 0000000003480820h
287CD06 test rax,rax
287CD09 je short 000000000287CD2Eh
287CD0B mov rdx,[6E375C0h]
287CD12 mov rcx,rax
287CD15 call 0000000002C7C260h
287CD1A test rax,rax
287CD1D je short 000000000287CD2Eh
287CD1F xor r8d,r8d
287CD22 lea edx,[r8+3]
287CD26 mov rcx,rax
287CD29 call 000000000261E8C0h
287CD2E cmp qword ptr [rsp+38h],0
287CD34 seta r9b
287CD38 mov rax,[6EE0410h]
287CD3F mov [rsp+20h],rax
287CD44 mov r8,r14
287CD47 mov rdx,r15
287CD4A mov rcx,[6E5AAD0h]
287CD51 call 0000000002CC1250h
287CD56 mov rcx,[6F07A48h]
287CD5D cmp dword ptr [rcx+0E0h],0
287CD64 jne short 000000000287CD6Bh
287CD66 call 00000000006E3490h
287CD6B xor ecx,ecx
287CD6D call 000000000284CC60h ; get_player
287CD72 test rax,rax
287CD75 je short 000000000287CDC4h
287CD77 mov rcx,[rax+28h]
287CD7B test rcx,rcx
287CD7E je short 000000000287CDC4h
287CD80 xor edx,edx
287CD82 call 000000000273FCF0h ; WriteEventLog
287CD87 lea r11,[rsp+0B0h]
287CD8F mov rbx,[r11+20h]
287CD93 mov rsi,[r11+30h]
287CD97 mov rsp,r11
287CD9A pop r15
287CD9C pop r14
287CD9E pop rdi
287CD9F ret
287CDA0 xor edx,edx
287CDA2 mov ecx,0F42h
287CDA7 call 00000000028467E0h
287CDAC test rax,rax
287CDAF je short 000000000287CDC4h
287CDB1 xor r9d,r9d
287CDB4 mov r8,r14
287CDB7 mov rdx,rbx
287CDBA mov rcx,rax
287CDBD call 00000000012FB340h
287CDC2 jmp short 000000000287CD87h
287CDC4 call 0000000000763330h
287CDC9 int 3
287CDCA mov rcx,r8
287CDCD call 0000000000762D00h
287CDD2 nop
287CDD3 call 0000000000763330h
287CDD8 nop
287CDD9 call 0000000000763330h
287CDDE call 0000000000763330h
287CDE3 nop
287CDE4 call 0000000000701080h
287CDE9 int 3
287CDEA mov rcx,r8
287CDED call 0000000000762D00h
287CDF2 int 3
287CDF3 int 3
287CDF4 int 3
287CDF5 int 3
287CDF6 int 3
287CDF7 int 3
287CDF8 int 3
287CDF9 int 3
287CDFA int 3
287CDFB int 3
287CDFC int 3
287CDFD int 3
287CDFE int 3
287CDFF int 3
287CE00 mov [rsp+18h],rsi
287CE05 push rdi
287CE06 sub rsp,70h
287CE0A cmp byte ptr [7250784h],0
287CE11 mov rdi,rdx
287CE14 mov rsi,rcx
287CE17 jne short 000000000287CE98h
287CE19 lea rcx,[6E375C0h]
287CE20 call 00000000007631B0h
287CE25 lea rcx,[6E3C7E0h]
287CE2C call 00000000007631B0h
287CE31 lea rcx,[6EE2890h]
287CE38 call 00000000007631B0h
287CE3D lea rcx,[6F07A48h]
287CE44 call 00000000007631B0h
287CE49 lea rcx,[6EE9758h]
287CE50 call 00000000007631B0h
287CE55 lea rcx,[6EE9E30h]
287CE5C call 00000000007631B0h
287CE61 lea rcx,[6EEA078h]
287CE68 call 00000000007631B0h
287CE6D lea rcx,[6F06768h]
287CE74 call 00000000007631B0h
287CE79 lea rcx,[6F22E80h]
287CE80 call 00000000007631B0h
287CE85 lea rcx,[6E5AD18h]
287CE8C call 00000000007631B0h
287CE91 mov byte ptr [7250784h],1
287CE98 xorps xmm0,xmm0
287CE9B mov [rsp+80h],rbx
287CEA3 xor edx,edx
287CEA5 mov [rsp+88h],rbp
287CEAD mov ecx,0F45h
287CEB2 mov qword ptr [rsp+30h],0
287CEBB movups [rsp+38h],xmm0
287CEC0 call 00000000028468F0h
287CEC5 test al,al
287CEC7 jne near ptr 000000000287D29Fh
287CECD test rdi,rdi
287CED0 je near ptr 000000000287D2C3h
287CED6 mov rdx,[rdi+18h]
287CEDA xor r8d,r8d
287CEDD mov rcx,rsi
287CEE0 call 000000000287A370h ; GetCharInfo
287CEE5 mov rbx,rax
287CEE8 test rax,rax
287CEEB je near ptr 000000000287D281h
287CEF1 mov rbp,[rax+58h]
287CEF5 mov qword ptr [rsp+98h],0
287CF01 test rbp,rbp
287CF04 je near ptr 000000000287CFA1h
287CF0A mov rcx,[6F07A48h]
287CF11 cmp dword ptr [rcx+0E0h],0
287CF18 jne short 000000000287CF1Fh
287CF1A call 00000000006E3490h
287CF1F xor ecx,ecx
287CF21 call 000000000284CC60h ; get_player
287CF26 test rax,rax
287CF29 je near ptr 000000000287D2C3h
287CF2F mov rcx,[rax+40h]
287CF33 test rcx,rcx
287CF36 je near ptr 000000000287D2C3h
287CF3C xor r9d,r9d
287CF3F lea r8,[rsp+98h]
287CF47 mov rdx,rbp
287CF4A call 00000000022B8580h
287CF4F test al,al
287CF51 je short 000000000287CFA1h
287CF53 mov rdx,[rsp+98h]
287CF5B test rdx,rdx
287CF5E je near ptr 000000000287D2C3h
287CF64 mov rdx,[rdx+28h]
287CF68 test rdx,rdx
287CF6B je short 000000000287CFA1h
287CF6D mov r8,[6F22E80h]
287CF74 mov r9,[rdx]
287CF77 movzx eax,byte ptr [r8+12Ch]
287CF7F cmp [r9+12Ch],al
287CF86 jb short 000000000287CFA1h
287CF88 movzx ecx,al
287CF8B mov rax,[r9+0C8h]
287CF92 cmp [rax+rcx*8-8],r8
287CF97 jne short 000000000287CFA1h
287CF99 mov qword ptr [rdx+50h],0
287CFA1 mov rax,[rdi+20h]
287CFA5 xorps xmm0,xmm0
287CFA8 mov [rbx+58h],rax
287CFAC mov rcx,[6F07A48h]
287CFB3 movups [rsp+48h],xmm0
287CFB8 cmp dword ptr [rcx+0E0h],0
287CFBF jne short 000000000287CFC6h
287CFC1 call 00000000006E3490h
287CFC6 xor ecx,ecx
287CFC8 call 000000000284CC60h ; get_player
287CFCD test rax,rax
287CFD0 je near ptr 000000000287D2C3h
287CFD6 mov rcx,[rax+40h]
287CFDA test rcx,rcx
287CFDD je near ptr 000000000287D2C3h
287CFE3 mov rdx,[rdi+20h]
287CFE7 lea r8,[rsp+30h]
287CFEC xor r9d,r9d
287CFEF call 00000000022B8580h
287CFF4 test al,al
287CFF6 je near ptr 000000000287D22Dh
287CFFC mov rbx,[rsp+30h]
287D001 test rbx,rbx
287D004 je near ptr 000000000287D2C3h
287D00A mov rbx,[rbx+28h]
287D00E test rbx,rbx
287D011 je near ptr 000000000287D0D9h
287D017 mov rdx,[6F22E80h]
287D01E mov r8,[rbx]
287D021 movzx eax,byte ptr [rdx+12Ch]
287D028 cmp [r8+12Ch],al
287D02F jb near ptr 000000000287D0D9h
287D035 movzx ecx,al
287D038 mov rax,[r8+0C8h]
287D03F cmp [rax+rcx*8-8],rdx
287D044 jne near ptr 000000000287D0D9h
287D04A cmp qword ptr [rbx+50h],0
287D04F mov rcx,rbx
287D052 jbe short 000000000287D0D1h
287D054 mov rdx,[rbx+50h]
287D058 xor r8d,r8d
287D05B mov rcx,rsi
287D05E call 000000000287A370h ; GetCharInfo
287D063 test rax,rax
287D066 je short 000000000287D081h
287D068 mov rdx,[rax+38h]
287D06C lea rcx,[rsp+48h]
287D071 mov [rax+58h],rbp
287D075 mov r8,[6EE9758h]
287D07C call 00000000034285D0h
287D081 mov rdx,[rsp+98h]
287D089 mov rcx,rbx
287D08C test rdx,rdx
287D08F je short 000000000287D0D1h
287D091 mov rdx,[rdx+28h]
287D095 test rdx,rdx
287D098 je short 000000000287D0D1h
287D09A mov r8,[6F22E80h]
287D0A1 mov r9,[rdx]
287D0A4 movzx eax,byte ptr [r8+12Ch]
287D0AC cmp [r9+12Ch],al
287D0B3 jb short 000000000287D0CEh
287D0B5 movzx ecx,al
287D0B8 mov rax,[r9+0C8h]
287D0BF cmp [rax+rcx*8-8],r8
287D0C4 jne short 000000000287D0CEh
287D0C6 mov rax,[rbx+50h]
287D0CA mov [rdx+50h],rax
287D0CE mov rcx,rbx
287D0D1 mov rax,[rdi+18h]
287D0D5 mov [rcx+50h],rax
287D0D9 mov rcx,[6F07A48h]
287D0E0 cmp dword ptr [rcx+0E0h],0
287D0E7 jne short 000000000287D0EEh
287D0E9 call 00000000006E3490h
287D0EE xor ecx,ecx
287D0F0 call 000000000284D2C0h ; get_world
287D0F5 test rax,rax
287D0F8 je near ptr 000000000287D2C3h
287D0FE mov r8,[rdi+18h]
287D102 lea rcx,[rsp+58h]
287D107 xor r9d,r9d
287D10A mov rdx,rax
287D10D call 0000000002659E90h ; GetCharacterByInstId
287D112 mov rdx,[6F06768h]
287D119 lea rcx,[rsp+38h]
287D11E movups xmm0,[rax]
287D121 movups [rsp+38h],xmm0
287D126 call 0000000003480820h
287D12B mov rbx,rax
287D12E test rax,rax
287D131 je short 000000000287D174h
287D133 mov rdx,[6E375C0h]
287D13A mov rcx,rax
287D13D call 0000000002C7C260h
287D142 test rax,rax
287D145 je short 000000000287D156h
287D147 xor r8d,r8d
287D14A mov rcx,rax
287D14D lea edx,[r8+4]
287D151 call 000000000261E8C0h
287D156 mov rdx,[6E3C7E0h]
287D15D mov rcx,rbx
287D160 call 0000000002C7C260h
287D165 test rax,rax
287D168 je short 000000000287D174h
287D16A xor edx,edx
287D16C mov rcx,rax
287D16F call 00000000024E3620h
287D174 cmp byte ptr [rsp+48h],0
287D179 je near ptr 000000000287D22Dh
287D17F mov rcx,[6F07A48h]
287D186 cmp dword ptr [rcx+0E0h],0
287D18D jne short 000000000287D194h
287D18F call 00000000006E3490h
287D194 xor ecx,ecx
287D196 call 000000000284D2C0h ; get_world
287D19B mov rdx,[6EEA078h]
287D1A2 lea rcx,[rsp+48h]
287D1A7 mov rbx,rax
287D1AA call 00000000034288D0h
287D1AF test rbx,rbx
287D1B2 je near ptr 000000000287D2C3h
287D1B8 xor r9d,r9d
287D1BB lea rcx,[rsp+58h]
287D1C0 mov r8,rax
287D1C3 mov rdx,rbx
287D1C6 call 0000000002659E90h ; GetCharacterByInstId
287D1CB mov rdx,[6F06768h]
287D1D2 lea rcx,[rsp+38h]
287D1D7 movups xmm0,[rax]
287D1DA movups [rsp+38h],xmm0
287D1DF call 0000000003480820h
287D1E4 mov rbx,rax
287D1E7 test rax,rax
287D1EA je short 000000000287D22Dh
287D1EC mov rdx,[6E375C0h]
287D1F3 mov rcx,rax
287D1F6 call 0000000002C7C260h
287D1FB test rax,rax
287D1FE je short 000000000287D20Fh
287D200 xor r8d,r8d
287D203 mov rcx,rax
287D206 lea edx,[r8+4]
287D20A call 000000000261E8C0h
287D20F mov rdx,[6E3C7E0h]
287D216 mov rcx,rbx
287D219 call 0000000002C7C260h
287D21E test rax,rax
287D221 je short 000000000287D22Dh
287D223 xor edx,edx
287D225 mov rcx,rax
287D228 call 00000000024E3620h
287D22D mov rcx,[6F07A48h]
287D234 cmp dword ptr [rcx+0E0h],0
287D23B jne short 000000000287D242h
287D23D call 00000000006E3490h
287D242 xor ecx,ecx
287D244 call 000000000284CC60h ; get_player
287D249 test rax,rax
287D24C je short 000000000287D2C3h
287D24E mov rcx,[rax+28h]
287D252 test rcx,rcx
287D255 je short 000000000287D2C3h
287D257 xor edx,edx
287D259 call 000000000273FCF0h ; WriteEventLog
287D25E mov rax,[6EE2890h]
287D265 mov r9,rbp
287D268 mov r8,[rdi+20h]
287D26C mov rdx,[rdi+18h]
287D270 mov rcx,[6E5AD18h]
287D277 mov [rsp+20h],rax
287D27C call 0000000002CC3200h
287D281 mov rbp,[rsp+88h]
287D289 mov rbx,[rsp+80h]
287D291 mov rsi,[rsp+90h]
287D299 add rsp,70h
287D29D pop rdi
287D29E ret
287D29F xor edx,edx
287D2A1 mov ecx,0F45h
287D2A6 call 00000000028467E0h
287D2AB test rax,rax
287D2AE je short 000000000287D2C3h
287D2B0 xor r9d,r9d
287D2B3 mov r8,rdi
287D2B6 mov rdx,rsi
287D2B9 mov rcx,rax
287D2BC call 00000000012FB340h
287D2C1 jmp short 000000000287D281h
287D2C3 call 0000000000763330h
287D2C8 int 3
287D2C9 int 3
287D2CA int 3
287D2CB int 3
287D2CC int 3
287D2CD int 3
287D2CE int 3
287D2CF int 3
287D2D0 mov [rsp+8],rbx
287D2D5 push rdi
287D2D6 sub rsp,40h
287D2DA cmp byte ptr [725077Fh],0
287D2E1 mov rbx,rdx
287D2E4 mov rdi,rcx
287D2E7 jne short 000000000287D32Ch
287D2E9 lea rcx,[6E375C0h]
287D2F0 call 00000000007631B0h
287D2F5 lea rcx,[6EDF660h]
287D2FC call 00000000007631B0h
287D301 lea rcx,[6F07A48h]
287D308 call 00000000007631B0h
287D30D lea rcx,[6F06768h]
287D314 call 00000000007631B0h
287D319 lea rcx,[6F4A918h]
287D320 call 00000000007631B0h
287D325 mov byte ptr [725077Fh],1
287D32C xorps xmm0,xmm0
287D32F xor edx,edx
287D331 mov ecx,0F40h
287D336 movups [rsp+20h],xmm0
287D33B call 00000000028468F0h
287D340 test al,al
287D342 jne near ptr 000000000287D44Bh
287D348 test rbx,rbx
287D34B je near ptr 000000000287D478h
287D351 mov rdx,[rbx+18h]
287D355 xor r8d,r8d
287D358 mov rcx,rdi
287D35B call 000000000287A370h ; GetCharInfo
287D360 test rax,rax
287D363 je near ptr 000000000287D440h
287D369 mov rdx,[rbx+20h]
287D36D lea rcx,[rax+48h]
287D371 mov [rax+48h],rdx
287D375 call 0000000000762CD0h
287D37A mov rcx,[6F07A48h]
287D381 cmp dword ptr [rcx+0E0h],0
287D388 jne short 000000000287D38Fh
287D38A call 00000000006E3490h
287D38F xor ecx,ecx
287D391 call 000000000284D2C0h ; get_world
287D396 test rax,rax
287D399 je near ptr 000000000287D478h
287D39F mov r8,[rbx+18h]
287D3A3 lea rcx,[rsp+30h]
287D3A8 xor r9d,r9d
287D3AB mov rdx,rax
287D3AE call 0000000002659E90h ; GetCharacterByInstId
287D3B3 mov rdx,[6F06768h]
287D3BA lea rcx,[rsp+20h]
287D3BF movups xmm0,[rax]
287D3C2 movups [rsp+20h],xmm0
287D3C7 call 0000000003480820h
287D3CC test rax,rax
287D3CF je short 000000000287D3F4h
287D3D1 mov rdx,[6E375C0h]
287D3D8 mov rcx,rax
287D3DB call 0000000002C7C260h
287D3E0 test rax,rax
287D3E3 je short 000000000287D3F4h
287D3E5 xor r8d,r8d
287D3E8 mov rcx,rax
287D3EB lea edx,[r8+2]
287D3EF call 000000000261E8C0h
287D3F4 mov r9,[6EDF660h]
287D3FB mov r8,[rbx+20h]
287D3FF mov rdx,[rbx+18h]
287D403 mov rcx,[6F4A918h]
287D40A call 0000000002CC3060h
287D40F mov rcx,[6F07A48h]
287D416 cmp dword ptr [rcx+0E0h],0
287D41D jne short 000000000287D424h
287D41F call 00000000006E3490h
287D424 xor ecx,ecx
287D426 call 000000000284CC60h ; get_player
287D42B test rax,rax
287D42E je short 000000000287D478h
287D430 mov rcx,[rax+28h]
287D434 test rcx,rcx
287D437 je short 000000000287D478h
287D439 xor edx,edx
287D43B call 000000000273FCF0h ; WriteEventLog
287D440 mov rbx,[rsp+50h]
287D445 add rsp,40h
287D449 pop rdi
287D44A ret
287D44B xor edx,edx
287D44D mov ecx,0F40h
287D452 call 00000000028467E0h
287D457 test rax,rax
287D45A je short 000000000287D478h
287D45C xor r9d,r9d
287D45F mov r8,rbx
287D462 mov rdx,rdi
287D465 mov rcx,rax
287D468 call 00000000012FB340h
287D46D mov rbx,[rsp+50h]
287D472 add rsp,40h
287D476 pop rdi
287D477 ret
287D478 call 0000000000763330h
287D47D int 3
287D47E int 3
287D47F int 3
287D480 mov [rsp+10h],rbx
287D485 push rsi
287D486 sub rsp,20h
287D48A cmp byte ptr [725077Eh],0
287D491 mov rbx,rdx
287D494 mov rsi,rcx
287D497 jne short 000000000287D4B8h
287D499 lea rcx,[6F07A48h]
287D4A0 call 00000000007631B0h
287D4A5 lea rcx,[6F3CE88h]
287D4AC call 00000000007631B0h
287D4B1 mov byte ptr [725077Eh],1
287D4B8 xor edx,edx
287D4BA mov [rsp+30h],rdi
287D4BF mov ecx,0F3Eh
287D4C4 call 00000000028468F0h
287D4C9 test al,al
287D4CB jne near ptr 000000000287D577h
287D4D1 test rbx,rbx
287D4D4 je near ptr 000000000287D5A8h
287D4DA mov rcx,[rsi+28h]
287D4DE mov rdi,[rbx+20h]
287D4E2 test rcx,rcx
287D4E5 je near ptr 000000000287D5A8h
287D4EB mov ebx,[rbx+18h]
287D4EE mov edx,ebx
287D4F0 mov r8,[6F3CE88h]
287D4F7 call 000000000325FC50h
287D4FC test rax,rax
287D4FF je near ptr 000000000287D5A8h
287D505 lea rcx,[rax+20h]
287D509 mov [rax+20h],rdi
287D50D mov rdx,rdi
287D510 call 0000000000762CD0h
287D515 mov rcx,[6F07A48h]
287D51C cmp dword ptr [rcx+0E0h],0
287D523 jne short 000000000287D52Ah
287D525 call 00000000006E3490h
287D52A xor ecx,ecx
287D52C call 000000000284CC60h ; get_player
287D531 test rax,rax
287D534 je short 000000000287D5A8h
287D536 mov rcx,[rax+28h]
287D53A test rcx,rcx
287D53D je short 000000000287D5A8h
287D53F xor r9d,r9d
287D542 mov r8,rdi
287D545 mov edx,ebx
287D547 call 000000000273DFD0h ; OnTeamNameChange
287D54C xor ecx,ecx
287D54E call 000000000284CC60h ; get_player
287D553 test rax,rax
287D556 je short 000000000287D5A8h
287D558 mov rcx,[rax+28h]
287D55C test rcx,rcx
287D55F je short 000000000287D5A8h
287D561 xor edx,edx
287D563 mov rdi,[rsp+30h]
287D568 mov rbx,[rsp+38h]
287D56D add rsp,20h
287D571 pop rsi
287D572 jmp near ptr 000000000273FCF0h ; WriteEventLog
287D577 xor edx,edx
287D579 mov ecx,0F3Eh
287D57E call 00000000028467E0h
287D583 test rax,rax
287D586 je short 000000000287D5A8h
287D588 xor r9d,r9d
287D58B mov r8,rbx
287D58E mov rdx,rsi
287D591 mov rcx,rax
287D594 mov rdi,[rsp+30h]
287D599 mov rbx,[rsp+38h]
287D59E add rsp,20h
287D5A2 pop rsi
287D5A3 jmp near ptr 00000000012FB340h
287D5A8 call 0000000000763330h
287D5AD int 3
287D5AE int 3
287D5AF int 3
287D5B0 mov [rsp+8],rbx
287D5B5 mov [rsp+10h],rdx
287D5BA push rsi
287D5BB push rdi
287D5BC push r12
287D5BE push r14
287D5C0 push r15
287D5C2 sub rsp,90h
287D5C9 mov rdi,rdx
287D5CC mov rbx,rcx
287D5CF cmp byte ptr [7250780h],0
287D5D6 jne short 000000000287D657h
287D5D8 lea rcx,[6E375C0h]
287D5DF call 00000000007631B0h
287D5E4 lea rcx,[6F12DC0h]
287D5EB call 00000000007631B0h
287D5F0 lea rcx,[6F13000h]
287D5F7 call 00000000007631B0h
287D5FC lea rcx,[6F13240h]
287D603 call 00000000007631B0h
287D608 lea rcx,[6EE0AE8h]
287D60F call 00000000007631B0h
287D614 lea rcx,[6F07A48h]
287D61B call 00000000007631B0h
287D620 lea rcx,[6F3D788h]
287D627 call 00000000007631B0h
287D62C lea rcx,[6F3CE88h]
287D633 call 00000000007631B0h
287D638 lea rcx,[6F06768h]
287D63F call 00000000007631B0h
287D644 lea rcx,[6E716B8h]
287D64B call 00000000007631B0h
287D650 mov byte ptr [7250780h],1
287D657 xorps xmm0,xmm0
287D65A movups [rsp+60h],xmm0
287D65F xor edx,edx
287D661 mov ecx,0F41h
287D666 call 00000000028468F0h
287D66B test al,al
287D66D jne near ptr 000000000287D890h
287D673 test rdi,rdi
287D676 je near ptr 000000000287D8B4h
287D67C mov rsi,[rdi+18h]
287D680 mov [rsp+30h],rsi
287D685 mov r12d,[rdi+20h]
287D689 mov [rsp+0D8h],r12d
287D691 mov r15,[rdi+28h]
287D695 mov [rsp+38h],r15
287D69A mov rcx,[rbx+28h]
287D69E test rcx,rcx
287D6A1 je near ptr 000000000287D8B4h
287D6A7 mov r8,[6F3CE88h]
287D6AE mov edx,r12d
287D6B1 call 000000000325FC50h
287D6B6 test rax,rax
287D6B9 je near ptr 000000000287D8B4h
287D6BF mov rdx,[rax+10h]
287D6C3 test rdx,rdx
287D6C6 je near ptr 000000000287D8B4h
287D6CC mov r8,[6F3D788h]
287D6D3 lea rcx,[rsp+48h]
287D6D8 call 000000000325C410h
287D6DD movups xmm0,[rsp+48h]
287D6E2 movups [rsp+70h],xmm0
287D6E7 movsd xmm1,qword ptr [rsp+58h]
287D6ED movsd qword ptr [rsp+80h],xmm1
287D6F6 xor r14d,r14d
287D6F9 mov [rsp+48h],r14
287D6FE lea rbx,[rsp+70h]
287D703 mov [rsp+50h],rbx
287D708 nop dword ptr [rax+rax]
287D710 mov rdx,[6F13000h]
287D717 lea rcx,[rsp+70h]
287D71C call 0000000003D2B190h
287D721 test al,al
287D723 je short 000000000287D75Eh
287D725 mov rcx,[rsp+80h]
287D72D test rcx,rcx
287D730 je near ptr 000000000287D8BAh
287D736 cmp [rcx+10h],rsi
287D73A jne short 000000000287D710h
287D73C mov [rcx+18h],r15
287D740 add rcx,18h
287D744 mov rdx,r15
287D747 call 0000000000762CD0h
287D74C nop
287D74D mov rdx,[6F12DC0h]
287D754 mov rcx,rbx
287D757 call 00000000007FE7D0h
287D75C jmp short 000000000287D7ABh
287D75E mov rdx,[6F12DC0h]
287D765 mov rcx,rbx
287D768 call 00000000007FE7D0h
287D76D jmp short 000000000287D7ABh
287D76F mov rdx,[6F12DC0h]
287D776 mov rcx,[rsp+50h]
287D77B call 00000000007FE7D0h
287D780 mov rcx,[rsp+48h]
287D785 test rcx,rcx
287D788 jne near ptr 000000000287D8C0h
287D78E xor r14d,r14d
287D791 mov rdi,[rsp+0C8h]
287D799 mov rsi,[rsp+30h]
287D79E mov r12d,[rsp+0D8h]
287D7A6 mov r15,[rsp+38h]
287D7AB mov rcx,[6F07A48h]
287D7B2 cmp dword ptr [rcx+0E0h],0
287D7B9 jne short 000000000287D7C0h
287D7BB call 00000000006E3490h
287D7C0 mov rcx,r14
287D7C3 call 000000000284D2C0h ; get_world
287D7C8 test rax,rax
287D7CB je near ptr 000000000287D8B4h
287D7D1 xor r9d,r9d
287D7D4 mov r8,[rdi+18h]
287D7D8 mov rdx,rax
287D7DB lea rcx,[rsp+48h]
287D7E0 call 0000000002659E90h ; GetCharacterByInstId
287D7E5 movups xmm0,[rax]
287D7E8 movups [rsp+60h],xmm0
287D7ED mov rdx,[6F06768h]
287D7F4 lea rcx,[rsp+60h]
287D7F9 call 0000000003480820h
287D7FE test rax,rax
287D801 je short 000000000287D826h
287D803 mov rdx,[6E375C0h]
287D80A mov rcx,rax
287D80D call 0000000002C7C260h
287D812 test rax,rax
287D815 je short 000000000287D826h
287D817 xor r8d,r8d
287D81A lea edx,[r8+2]
287D81E mov rcx,rax
287D821 call 000000000261E8C0h
287D826 mov rax,[6EE0AE8h]
287D82D mov [rsp+20h],rax
287D832 mov r9,r15
287D835 mov r8,rsi
