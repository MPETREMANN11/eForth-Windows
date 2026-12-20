\ *********************************************************************
\ Z79FORTH code conventions for the meta-compiler
\    Filename:      z79-conventions.fs
\    Date:          20 dec 2026
\    File Version:  0.1
\    MCU:           eFORTH windows
\    Target:        Z79FORTH board (HD63C09)
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************
\
\ Ce fichier décrit COMMENT le méta-compilateur génère le code cible.
\ Hypothèses à vérifier contre forth.asm :
\    - threading par sous-programmes (un mot = JSR/BSR, fin = RTS)
\    - pile de données pointée par U, cellules 16 bits, pas de TOS en
\      registre ; pile de retour = S
\    - format d'en-tête : provisoire (voir z-header,)
\ *********************************************************************

in-code

\ ---  en-tête provisoire : lien(2) | longueur+drapeaux(1) | nom  -------
\ $80 = IMMEDIATE.  À remplacer par le format réel de forth.asm.
: z-header,  ( a n -- )
    here-t >r
    tlink @ ,-t
    dup $1F and c,-t
    0 ?do  dup i + c@ c,-t  loop  drop
    r> tlink !
  ;

: z-immediate  ( -- )
    tlink @ 2 +  dup c@-t $80 or  swap c!-t
  ;

\ ---  code généré  -----------------------------------------------------

\ appel : BSR si proche, sinon LBSR (relatif, 3 octets comme JSR)
: z-call,  ( taddr -- )     bsr,  ;

\ littéral :  LDD #n  PSHU D
: z-lit,  ( n -- )          # ldd,  $06 pshu,  ;

: z-exit,  ( -- )           rts,  ;

\ IF / WHILE :  LDD ,U++  LBEQ ????   (LDD positionne Z)
: z-0branch>  ( -- field )
    U ,++ ldd,  here-t lbeq,  here-t 2 -
  ;

\ ELSE :  LBRA ????
: z-branch>  ( -- field )
    here-t lbra,  here-t 2 -
  ;

\ UNTIL :  LDD ,U++  BEQ/LBEQ addr
: z-0branch<  ( taddr -- )  U ,++ ldd,  beq,  ;

\ AGAIN / REPEAT :  BRA/LBRA addr
: z-branch<  ( taddr -- )   bra,  ;

' z-header,   is t-header,
' z-immediate is t-immediate
' z-call,     is t-call,
' z-lit,      is t-lit,
' z-exit,     is t-exit,
' z-0branch>  is t-0branch>
' z-branch>   is t-branch>
' z-0branch<  is t-0branch<
' z-branch<   is t-branch<

in-meta

cr ." 6809/z79-conventions.fs loaded "
