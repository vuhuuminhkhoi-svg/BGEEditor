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

# drawcall(unit,x,y): the call OVER2 makes for each unit, through the overlay.
.globl drawcall
drawcall:
addiu $sp,$sp,-64
sw $ra,60($sp)
sw $16,56($sp)
move $16,$4
li $8,1
sw $8,16($sp)
li $8,0x781b
sw $8,20($sp)
sw $0,24($sp)
li $8,0x1000
sw $8,28($sp)
sw $8,32($sp)
sw $0,36($sp)
lw $4,24($16)
move $7,$0
lui $9,0x8029
ori $9,$9,0x98
jalr $9
nop
lw $ra,60($sp)
lw $16,56($sp) # also fills the load delay before jr
jr $ra
addiu $sp,$sp,64
# Identity camera at the projection distance: one map unit is one pixel.
.globl camera
camera:
mfc0 $8,$12
nop
lui $9,0x4000
or $8,$8,$9
mtc0 $8,$12
nop
nop
li $8,0x1000
.word 0x48c80000 # ctc2 $8,$0
.word 0x48c00800 # ctc2 $0,$1
.word 0x48c81000 # ctc2 $8,$2
.word 0x48c01800 # ctc2 $0,$3
.word 0x48c82000 # ctc2 $8,$4
.word 0x48c02800 # ctc2 $0,$5
.word 0x48c03000 # ctc2 $0,$6
li $8,512
.word 0x48c83800 # ctc2 $8,$7
.word 0x48c0c000 # ctc2 $0,$24
.word 0x48c0c800 # ctc2 $0,$25
.word 0x48c8d000 # ctc2 $8,$26
jr $ra
nop

# roundOf(unit): the per-turn hook expects the unit in s0.
.globl roundOf
roundOf:
addiu $sp,$sp,-24
sw $ra,20($sp)
sw $16,16($sp)
move $16,$4
lui $9,0x8029
ori $9,$9,0x20
jalr $9
nop
lw $ra,20($sp)
lw $16,16($sp)
jr $ra
addiu $sp,$sp,24
