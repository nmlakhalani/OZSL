	.file	"main.c"
	.text
	.globl	new_obj
	.def	new_obj;	.scl	2;	.type	32;	.endef
	.seh_proc	new_obj
new_obj:
	pushq	%rbp
	.seh_pushreg	%rbp
	movq	%rsp, %rbp
	.seh_setframe	%rbp, 0
	subq	$32, %rsp
	.seh_stackalloc	32
	.seh_endprologue
	movl	%ecx, 16(%rbp)
	movl	16(%rbp), %eax
	cltq
	movq	%rax, %rdx
	movl	$1, %ecx
	call	calloc
	addq	$32, %rsp
	popq	%rbp
	ret
	.seh_endproc
	.globl	free_obj
	.def	free_obj;	.scl	2;	.type	32;	.endef
	.seh_proc	free_obj
free_obj:
	pushq	%rbp
	.seh_pushreg	%rbp
	movq	%rsp, %rbp
	.seh_setframe	%rbp, 0
	subq	$32, %rsp
	.seh_stackalloc	32
	.seh_endprologue
	movq	%rcx, 16(%rbp)
	movq	16(%rbp), %rcx
	call	free
	nop
	addq	$32, %rsp
	popq	%rbp
	ret
	.seh_endproc
	.ident	"GCC: (x86_64-posix-seh-rev0, Built by MinGW-W64 project) 8.1.0"
	.def	calloc;	.scl	2;	.type	32;	.endef
	.def	free;	.scl	2;	.type	32;	.endef
