\ *********************************************************************
\ Z79FORTH constants (generated from constants.asm)
\    Filename:      Z79Fconstants.fs
\    Date:          22 dec 2026
\    File Version:  0.1
\    MCU:           eFORTH windows
\    Target:        Z79FORTH board (HD63C09)
\    Author:        François LAAGEL -> adapted Marc PETREMANN
\    GNU General Public License
\ *********************************************************************
\ Généré par asm2equ.py. Chaque ligne d'origine figure en commentaire.
\ Les équivalences sont rangées dans ASSEMBLER (voir equ dans meta.fs) :
\ visibles entre code et end-code, utilisables comme littéraux dans t:,
\ et en mode in-meta par  equ' NOM.
\ *********************************************************************

in-code             \ les équivalences doivent être visibles pour [if]
\ Begin tunable parameters section.

0                      equ CSSNTVE    \ CSSNTVE equ 0 Words and HEX numbers are case sensitive if NZ
1                      equ SSDFEAT    \ SSDFEAT equ 1 Symbolic stack dump is enabled by default
1                      equ RELFEAT    \ RELFEAT set 1 Set to 1 to enable the reliability feature
0                      equ MCCFEAT    \ MCCFEAT equ 0 McCabe cyclomatic complexity evaluator
\ Exception support require this to be disabled
0                      equ RTCFEAT    \ RTCFEAT equ 0 Cool but the reliability feature must go...
1                      equ TCRFEAT    \ TCRFEAT equ 1 Tail call removal feature is enabled by default

0                      equ DEBUG      \ DEBUG set 0 Enforce assertions and miscellaneous checks
1                      equ HVNMI      \ HVNMI equ 1 NMI handler support
0                      equ HVNMI2     \ HVNMI2 equ 0 NMI handler support (async input debugging)
\ Loop count for MS. This is busy waiting, so we depend on the CPU clock speed.
794                    equ MSLCNT     \ MSLCNT equ 794 at 4 MHz native mode
\ MSLCNT	equ	994		at 5 MHz native mode

\ End tunable parameters section.

RTCFEAT [if]        \  IFNE RTCFEAT
0                      equ RELFEAT    \ RELFEAT set 0 RTCFEAT disables RELFEAT
[else]                     \  ELSE
HVNMI [if]        \  IFNE HVNMI
HVNMI2 [if]        \  IFNE HVNMI2
0                      equ RELFEAT    \ RELFEAT set 0 (HVNMI and HVNMI2) disable RELFEAT
[then]                     \  ENDC HVNMI2
[then]                     \  ENDC HVNMI
[then]                     \  ENDC RTCFEAT

\ Intrinsic ANS94 support prevents both DEBUG and the reliability feature.
0                      equ RELFEAT    \ RELFEAT set 0
0                      equ DEBUG      \ DEBUG set 0

\ Memory map.
$0000 equ RAMSTRT    \ RAMSTRT equ $0000
$8000 equ RAMSIZE    \ RAMSIZE equ $8000
$C000 equ IOSTRT     \ IOSTRT equ $C000
$E000 equ ROMSTRT    \ ROMSTRT equ $E000
$FFF0 equ VECTBL     \ VECTBL equ $FFF0

\ Base address for global variables (direct page addressed).
RAMSTRT $100 +         equ VARSPC     \ VARSPC equ (RAMSTRT+$100)

\ The 74HCT138 (U7) IO address decoder maps one 1 KB area per usable device.
$C000                  equ DEV0       \ DEV0 equ $C000 Compact Flash memory module (optional)
$C400                  equ DEV1       \ DEV1 equ $C400
$C800                  equ DEV2       \ DEV2 equ $C800
$CC00                  equ DEV3       \ DEV3 equ $CC00
$D000                  equ DEV4       \ DEV4 equ $D000
$D400                  equ DEV5       \ DEV5 equ $D400 MC146818 RTC (optional)
$D800                  equ DEV6       \ DEV6 equ $D800 HD63B50 unit 0
$DC00                  equ DEV7       \ DEV7 equ $DC00

DEV6                   equ ACIACTL    \ ACIACTL equ DEV6
DEV6 1 +               equ ACIADAT    \ ACIADAT equ DEV6+1

\ ACIA control register bits.
$3                     equ ACRST      \ ACRST equ %00000011 ACIA master reset

\ 1.84320 MHz Y1: 115200 bps in the direct path, 38400 bps in the DIV3 path
$1                     equ ACDIV16    \ ACDIV16 equ %00000001 ACIA div 16

$14                    equ AC8N1      \ AC8N1 equ %00010100 ACIA 8N1
$0                     equ ACRTS0     \ ACRTS0 equ %00000000 ACIA RTS# low
$40                    equ ACRTS1     \ ACRTS1 equ %01000000 ACIA RTS# high
$80                    equ ACRDINT    \ ACRDINT equ %10000000 IRQ on RDRF

ACRTS1 ACRST or        equ ACIRSET    \ ACIRSET equ ACRTS1|ACRST
ACRTS1 ACRDINT or AC8N1 or ACDIV16 or equ ACIRTS1    \ ACIRTS1 equ ACRTS1|ACRDINT|AC8N1|ACDIV16
ACRTS0 ACRDINT or AC8N1 or ACDIV16 or equ ACIRTS0    \ ACIRTS0 equ ACRTS0|ACRDINT|AC8N1|ACDIV16

\ ACIA status register bits.
$1                     equ ACIRDRF    \ ACIRDRF equ %00000001 Receive data register full
$2                     equ ACITDRE    \ ACITDRE equ %00000010 Transmit data register empty
$20                    equ ACIOVRN    \ ACIOVRN equ %00100000 Overrun status register bit
$80                    equ ACIISVC    \ ACIISVC equ %10000000 Interrupt needs servicing

\ Compact Flash parameters.
DEV0                   equ CFBASE     \ CFBASE equ DEV0
CFBASE                 equ CFDATAR    \ CFDATAR equ CFBASE R/W data register
CFBASE 1 +             equ CFERROR    \ CFERROR equ CFBASE+1 RO error register
CFBASE 1 +             equ CFFEATR    \ CFFEATR equ CFBASE+1 WO features register
CFBASE 2 +             equ CFSCNTR    \ CFSCNTR equ CFBASE+2 R/W sector count register
CFBASE 3 +             equ CFSNUMR    \ CFSNUMR equ CFBASE+3 R/W sector number register
CFBASE 4 +             equ CFCLOWR    \ CFCLOWR equ CFBASE+4 R/W cylinder low register
CFBASE 5 +             equ CFCHIGR    \ CFCHIGR equ CFBASE+5 R/W cylinder high register
CFBASE 6 +             equ CFDRHDR    \ CFDRHDR equ CFBASE+6 R/W drive/head register
CFBASE 7 +             equ CFSTATR    \ CFSTATR equ CFBASE+7 RO status register
CFBASE 7 +             equ CFCOMDR    \ CFCOMDR equ CFBASE+7 WO command register

\ CF status bits.
$80                    equ CFBSYB     \ CFBSYB equ %10000000 BSY status bit
$40                    equ CFRDYB     \ CFRDYB equ %01000000 RDY status bit
$20                    equ CFDWFB     \ CFDWFB equ %00100000 DWF status bit (not used)
$10                    equ CFDSCB     \ CFDSCB equ %00010000 DSC status bit (not used)
$8                     equ CFDRQB     \ CFDRQB equ %00001000 DRQ status bit
$1                     equ CFERRB     \ CFERRB equ %00000001 ERR status bit

$200                   equ CFSCSZ     \ CFSCSZ equ $200 Compact Flash (IDE) sector size

\ CF commands.
$EC                    equ CFIDDEV    \ CFIDDEV equ $EC Identify Device
$EF                    equ CFSETFT    \ CFSETFT equ $EF Set Feature
$20                    equ CFRSCTS    \ CFRSCTS equ $20 Read Sectors
$30                    equ CFWSCTS    \ CFWSCTS equ $30 Write Sectors

\ Buffer in-memory structure:
\ data: 1024 bytes.
\ term: Deprecated: 1 byte set to 0.
\ flags: 1 byte.
\ blknum: 2 bytes.
1                      equ BINUSE     \ BINUSE equ 1 Buffer is allocated (the blknum field is valid)
2                      equ BMAPPD     \ BMAPPD equ 2 Block has been read from the CF device
4                      equ BDIRTY     \ BDIRTY equ 4 Block has been marked for update
2 CFSCSZ *             equ BLKSIZ     \ BLKSIZ equ 2*CFSCSZ Block size is 2 CF sectors (1 KB)
\ Buffer field offsets.
\ BOTERM is deprecated in the ANS94 implementation.
\ BOTERM	equ	BLKSIZ		Base buffer to the 'term' field offset
BLKSIZ 1 +             equ BOFLAGS    \ BOFLAGS equ BLKSIZ+1 Base buffer to the 'flags' field offset
BLKSIZ 2 +             equ BOBLKNO    \ BOBLKNO equ BLKSIZ+2 Base buffer to the 'blknum' field offset

\ A DEFINIR APRES LA CARTE RAM (BUF1) : BFDISP equ BUF1-BUF0 Offset between resident buffers

RTCFEAT [if]        \  IFNE RTCFEAT
\ MC146818 RTC registers.
DEV5                   equ RTAS       \ RTAS equ DEV5 Latch target register address offset
DEV5 1 +               equ RTDS       \ RTDS equ (DEV5+1) Actual target register access
\ RTC internal register offsets.
0                      equ RTOSEC     \ RTOSEC equ 0 Seconds
1                      equ RTOSECA    \ RTOSECA equ 1 Seconds alarm
2                      equ RTOMIN     \ RTOMIN equ 2 Minutes
3                      equ RTOMINA    \ RTOMINA equ 3 Minutes alarm
4                      equ RTOHOUR    \ RTOHOUR equ 4 Hours
5                      equ RTOHRA     \ RTOHRA equ 5 Hours alarm
6                      equ RTODOW     \ RTODOW equ 6 Day of week
7                      equ RTODOM     \ RTODOM equ 7 Day of month
8                      equ RTOMON     \ RTOMON equ 8 Month
9                      equ RTOYEAR    \ RTOYEAR equ 9 Year
10                     equ RTOREGA    \ RTOREGA equ 10 Register A
11                     equ RTOREGB    \ RTOREGB equ 11 Register B
12                     equ RTOREGC    \ RTOREGC equ 12 Register C
13                     equ RTOREGD    \ RTOREGD equ 13 Register D
14                     equ RTOUMB     \ RTOUMB equ 14 Base of user defined NVRAM storage
50                     equ RTUMSZ     \ RTUMSZ equ 50 Size of user defined NVRAM storage
RTOUMB RTUMSZ + 1 -    equ RTOPRES    \ RTOPRES equ (RTOUMB+RTUMSZ-1) RTC NVRAM offset for dectecting dev presence

\ Register A bits.
$80                    equ RTAUIP     \ RTAUIP equ $80 Update in progress
$70                    equ RTADVRS    \ RTADVRS equ $70 Divider reset, not in operation
$20                    equ RTADV32    \ RTADV32 equ $20 In operation, 32 KHz time base
$A                     equ RTARS64    \ RTARS64 equ $A 32 KHz time base, 64 Hz PI (every 15.625 ms)

\ Register B bits.
$80                    equ RTBSET     \ RTBSET equ $80
$40                    equ RTBPIE     \ RTBPIE equ $40
4                      equ RTBDM      \ RTBDM equ 4 Set to 1 for binary register contents
2                      equ RTB24      \ RTB24 equ 2 Set to 1 for 24 hour format

\ Register C bits.
$40                    equ RTCPF      \ RTCPF equ $40 Periodic interrupt pending flag
[then]                     \  ENDC RTCFEAT

\ ASCII trivia.
0                      equ NUL        \ NUL equ 0 End of string marker
3                      equ ETX        \ ETX equ 3 Control-C (intr)
8                      equ BS         \ BS equ 8 Backspace
9                      equ HT         \ HT equ 9 Horizontal tab
$0A                    equ LF         \ LF equ $0A Aka new line
$0D                    equ CR         \ CR equ $0D Carriage return
$15                    equ NAK        \ NAK equ $15 Control-U (kill)
$20                    equ SP         \ SP equ $20 Aka BL in Forth
$13                    equ XOFF       \ XOFF equ $13 Aka DC3
$11                    equ XON        \ XON equ $11 Aka DC1

\ Stack sizes.
256                    equ NSTKSZ     \ NSTKSZ equ 256 Expressed in bytes. Now only limited by RAM size
256                    equ RSTKSZ     \ RSTKSZ equ 256 Expressed in bytes. Up to 64 nested loops
128                    equ CSTKSZ     \ CSTKSZ equ 128 Expressed in bytes. Up to 32 double cells
8 6 *                  equ ESTKSZ     \ ESTKSZ equ (8*6) Expressed in bytes. 8 exception frames.

\ Buffer sizes.
132                    equ CMDBFSZ    \ CMDBFSZ equ 132 Command line entry buffer
80                     equ HEXBFSZ    \ HEXBFSZ equ 80
72                     equ TBUFSZ     \ TBUFSZ equ 72 Used by VLIST to print word name and CVNSTR
84                     equ PADBSZ     \ PADBSZ equ 84 79-STANDARD mandates a minimum of 64 bytes
64                     equ SERBSZ     \ SERBSZ equ 64 Serial buffer size. Needs to be a power of 2

\ Dictionary flag masks.
$80                    equ IMDFLM     \ IMDFLM equ $80 Immediate flag mask
$40                    equ DEFFLM     \ DEFFLM equ $40 Compilation only flag mask
RELFEAT [if]        \  IFNE RELFEAT
$20                    equ MONFLM     \ MONFLM equ $20 Monitored flag mask. This indicates that the
\ word to which it relates might be checked for
\ integrity. This applies by default to all words
\ defined with : and all constants. It might
\ also apply to any other CREATEd object by
\ resorting to the MONITOR word. Using MONITOR
\ on variable word contents is guaranteed to
\ raise ICHECK's attention.
[then]                     \  ENDC

\ Division function codes and options.
0                      equ DVFSLMD    \ DVFSLMD equ 0 Function is /MOD
1                      equ DVFMOD     \ DVFMOD equ 1 Function is MOD
2                      equ DVFDIV     \ DVFDIV equ 2 Function is /
8                      equ DVOA1D     \ DVOA1D equ 8 Argument 1 is a double (FM/MOD SM/REM)
16                     equ DVOWSYM    \ DVOWSYM equ 16 Want symmetric division (default is floored)
7                      equ DVFMASK    \ DVFMASK equ 7 Mask for extracting function codes

$1F                    equ WRLNMSK    \ WRLNMSK equ $1F 31 character is the maximum word length

\ 6309 opcodes.
$8E                    equ LDXOPC     \ LDXOPC equ $8E LDX (immediate)
$7E                    equ JMPOPC     \ JMPOPC equ $7E JMP (extended)
$BD                    equ JSROPC     \ JSROPC equ $BD JSR (extended)
$39                    equ RTSOPC     \ RTSOPC equ $39 RTS (inherent)
$2503                  equ BCSOPC     \ BCSOPC equ $2503 BCS *+5 (relative)
$2603                  equ BNEOPC     \ BNEOPC equ $2603 BNE *+5 (relative)
$C7                    equ ILLOPC     \ ILLOPC equ $C7 An illegal operation code. Meant to raise a trap

1                      equ CFLAG      \ CFLAG equ 1 CC bit 0 (C)
4                      equ ZFLAG      \ ZFLAG equ 4 CC bit 2 (Z)
$10                    equ IFLAG      \ IFLAG equ $10 CC bit 4 (I)
$40                    equ FFLAG      \ FFLAG equ $40 CC bit 6 (F)

\ RAM based execution token for @.
\ A DEFINIR APRES LA CARTE RAM (WDICSPC) : RAMFTCH set WDICSPC+4 Dictionary header overhead is word's length + 3
RELFEAT [if]        \  IFNE RELFEAT The reliability features adds one byte to the
\ A DEFINIR APRES LA CARTE RAM (WDICSPC) : RAMFTCH set WDICSPC+5 header: a checksum.
[then]                     \  ENDC

\ Error condition codes passed through Breg to SYSTHR8.
-1                     equ EABORT     \ EABORT equ -1 STD -- ABORT
-2                     equ EABRTQ     \ EABRTQ equ -2 STD -- ABORT"
-3                     equ EDSOVF     \ EDSOVF equ -3 STD -- DS overflow
-4                     equ EDSUDF     \ EDSUDF equ -4 STD -- DS underflow
-5                     equ ERSOVF     \ ERSOVF equ -5 STD -- RS overflow
-6                     equ ERSUDF     \ ERSUDF equ -6 STD -- RS underflow
-9                     equ ESSEGV     \ ESSEGV equ -9 STD -- Illegal argument (CHAR FIND PICK EXECUTE)
-10                    equ EDIVZR     \ EDIVZR equ -10 STD -- Division by zero (TRAP)
-11                    equ EOORNG     \ EOORNG equ -11 STD -- OoR error
-13                    equ EUNDEF     \ EUNDEF equ -13 STD -- ? / Undefined word
-14                    equ ESTATE     \ ESTATE equ -14 STD -- Incorrect STATE
-16                    equ ENONAM     \ ENONAM equ -16 STD -- Missing word (POSTPONE : CREATE)
-19                    equ ENAMLN     \ ENAMLN equ -19 STD -- Name too long
-20                    equ ERONLY     \ ERONLY equ -20 STD -- RO word
-21                    equ ENOSUP     \ ENOSUP equ -21 STD -- IO error or TRAP (ILOP)
-22                    equ EILCST     \ EILCST equ -22 STD -- Illegal construct
-28                    equ EUINTR     \ EUINTR equ -28 STD -- SIGINT
-31                    equ ENOCRE     \ ENOCRE equ -31 STD -- Not CREATEd
\ Allocated against the standard specification. These are not catchable--i.e.
\ we branch directly to ERRHDLR (under the 16 bit interface). They're not
\ recoverable anyway.
-32                    equ EINOOR     \ EINOOR equ -32 >IN OoR
-33                    equ EESOVF     \ EESOVF equ -33 ES overflow

in-forth

cr ." 6809/Z79Fconstants.fs loaded "
