.section .entry,"ax"
.set noreorder
.globl start
start:
lui $gp,0x800a
ori $gp,$gp,0x5fc8
lui $sp,0x801f
ori $sp,$sp,0xff00
jal test
nop
loop:
b loop
nop
.globl output
output:
li $9,0x3d
li $8,0xb0
jr $8
nop
