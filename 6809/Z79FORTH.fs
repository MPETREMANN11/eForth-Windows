\ *********************************************************************
\ Z79FORTH meta-compiled kernel - skeleton
\    Filename:      Z79FORTH.fs
\    Date:          22 dec 2026
\    File Version:  0.4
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

\ Charger Z79Fconstants.fs avant ce fichier.

in-meta

$10000 equ' ROMSTRT -  equ' ROMSTRT  new-target    \ EEPROM 8 Ko en $E000-$FFFF
equ' VARSPC ram-org                                 \ variables globales en RAM

\ ---  carte RAM (à porter depuis forth.asm)  -----------------------------
$0F00 equ NSTTOP                \ PROVISOIRE : U quand la pile est pleine
$1000 equ NSTBOT                \ PROVISOIRE : U quand la pile est vide

\ ---  routines système (hors dictionnaire)  ------------------------------
in-code

forward SYSTHR8                 \ défini plus loin (forth.asm : après THROW)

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

\ ---  gestion des exceptions  ---------------------------------------------
in-code
label: SYSTHR8  rts,            \ PROVISOIRE : le vrai SYSTHR8 viendra avec THROW
in-meta

cr ." --- image ---"
$E000 here-t over - dump-t
cr ." --- mots cible ---"
twords
.target

in-forth

cr ." 6809/Z79FORTH.fs loaded "
