.section .entry,"ax"
.set noreorder
.set noat
# Calls from attack, spell and special damage routines
j strike
move $6,$18
j spell
move $6,$19
j spell
move $6,$21
j aim
nop
j round
move $4,$16
j begin
nop
j counterstub
nop
j reach
nop
j commands
nop
j commitAttack
nop
j canAttack
nop
j cancelTarget
nop
j previewAttack
nop
j aiAction
li $6,0
j aiAction
li $6,1
j aiAction
li $6,2
j retaliation
nop
j nativeCast
move $7,$20
j nativeCast
move $7,$19
counterstub:
lui $8,0x8020
sw $4,0x5ff4($8)
j counter
move $4,$17
strike:
j impact
move $7,$zero
spell:
j impact
li $7,1
round:
addiu $sp,$sp,-24
sw $ra,20($sp)
jal tick
nop
lw $ra,20($sp)
lhu $3,60($16)
lhu $2,4($16)
jr $ra
addiu $sp,$sp,24
begin:
addiu $sp,$sp,-24
sw $ra,20($sp)
sw $4,16($sp)
jal reset
nop
lw $ra,20($sp)
lw $4,16($sp)
j oldinit
addiu $sp,$sp,24
