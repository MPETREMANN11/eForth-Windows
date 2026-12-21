\ *********************************************************************
\ Z79FORTH meta-compiled kernel - skeleton
\    Filename:      Z79FORTH.fs
\    Date:          21 dec 2026
\    File Version:  0.2
\    MCU:           eFORTH windows
\    Target:        Z79FORTH board (HD63C09)
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************
\ Squelette : conventions et format d'en-tête conformes à forth.asm.
\ Les valeurs marquées PROVISOIRE seront calculées en portant la carte
\ RAM de forth.asm (VARSPC, piles...).
\ *********************************************************************

in-meta

$2000 $E000 new-target          \ ROMSTRT = $E000, EEPROM 8 Ko
$0100 ram-org                   \ VARSPC

\ ---  constantes (constants.asm)  ---------------------------------------
$0F00 constant NSTTOP           \ PROVISOIRE : U quand la pile est pleine
$1000 constant NSTBOT           \ PROVISOIRE : U quand la pile est vide
-3 constant EDSOVF              \ Data stack overflow
-4 constant EDSUDF              \ Data stack underflow

\ ---  routines système (hors dictionnaire)  ------------------------------
in-code

label: SYSTHR8  rts,            \ PROVISOIRE : en attendant les références avant

\ Push X to the data stack (boundary is checked).
label: NPUSH
    NSTTOP # cmpu,  HI IF,  $10 pshu,  rts,  ENDIF,
    EDSOVF # ldb,  SYSTHR8 jsr,
NPUSH to NPUSH-T

\ Pull X from the data stack (boundary is checked). Z reflects X.
label: NPOP
    NSTBOT # cmpu,  LO IF,  $10 pulu,  ZERO X cmpr,  rts,  ENDIF,
    EDSUDF # ldb,  SYSTHR8 jsr,
NPOP to NPOP-T

in-meta

\ ---  dictionnaire  -------------------------------------------------------

code DUP    ( x -- x x )        U 0, ldx,  NPUSH jmp,  end-code
code DROP   ( x -- )            NPOP jmp,  end-code
code SWAP   ( x1 x2 -- x2 x1 )  U 0, ldq,  W D exg,  U 0, stq,  rts,  end-code

t: NIP    ( x1 x2 -- x2 )       swap drop ;
t: 2DROP  ( x1 x2 -- )          drop drop ;
5 t-constant CINQ
t: TIF    ( x -- x | x x )      if dup then ;

cr ." --- image ---"
$E000 here-t over - dump-t
cr ." --- mots cible ---"
twords
.target

in-forth

cr ." 6809/Z79FORTH.fs loaded "
