ENTRY(impact)
oldinit = 0x8003c114;
drawunit = 0x8001e264;
SECTIONS {
 . = 0x80290000;
 .text : { *(.entry) *(.text*) *(.rodata*) *(.data*) *(.sdata*) }
 /DISCARD/ : { *(.MIPS.abiflags) *(.reginfo) *(.comment) *(.pdr) *(.note*) *(.eh_frame*) }
}
