\ *********************************************************************
\ Z79FORTH code conventions for the meta-compiler
\    Filename:      z79-conventions.fs
\    Date:          21 dec 2026
\    File Version:  0.2
\    MCU:           eFORTH windows
\    Target:        Z79FORTH board (HD63C09)
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************
\
\ Conventions relevées dans forth.asm (Z79Forth/A, RELFEAT = 0) :
\    - Forth natif : un mot = JSR/BSR, fin = RTS, appel terminal = JMP/BRA
\    - adresses de retour sur S ; >R R> I ... utilisent une pile logicielle
\      séparée (RSP) : un appel terminal n'abîme donc pas >R/R>/DO-LOOP
\    - pile de données : U, cellules 16 bits, pas de TOS en registre ;
\      NPUSH empile X, NPOP dépile dans X et positionne Z (avec contrôle)
\    - littéral :  LDX #n  JSR NPUSH   (LITER)
\    - en-tête :   longueur|drapeaux (1)  NOM en MAJUSCULES  lien (2)
\                 drapeaux : $80 IMMEDIATE  $40 compilation seule (RESTRICT)
\                 le lien pointe sur l'octet longueur de l'en-tête précédent
\
\ Le noyau doit fixer NPUSH-T et NPOP-T dès qu'il a assemblé ces routines :
\    label: NPUSH  ...  NPUSH to NPUSH-T
\ *********************************************************************

in-code

0 value NPUSH-T             \ adresse cible de NPUSH
0 value NPOP-T              \ adresse cible de NPOP

: ?npush  ( -- taddr )
    NPUSH-T dup 0= ?abort" Z79: NPUSH-T not set (label: NPUSH ... to NPUSH-T)"
  ;

: ?npop  ( -- taddr )
    NPOP-T dup 0= ?abort" Z79: NPOP-T not set (label: NPOP ... to NPOP-T)"
  ;

\ ---  en-tête Z79FORTH  ------------------------------------------------

: z-header,  ( a n -- )
    dup $1F > ?abort" Z79: name too long (31 chars max)"
    here-t >r
    dup c,-t                                    \ longueur, drapeaux à 0
    0 ?do  dup i + c@ >upper c,-t  loop  drop   \ nom en majuscules
    tlink @ ,-t                                 \ lien vers l'en-tête précédent
    r> tlink !
  ;

: z-flag  ( mask -- )
    tlink @ dup 0= ?abort" Z79: no target header"
    dup c@-t rot or swap c!-t
  ;

: z-immediate  ( -- )   $80 z-flag  ;

\ t-restrict : mot utilisable seulement en compilation (RESTRICT)
: t-restrict   ( -- )   $40 z-flag  ;

\ ---  code généré  -----------------------------------------------------

\ appel : BSR si proche, sinon LBSR (3 octets, comme JSR)
: z-call,  ( taddr -- )     bsr,  ;

\ littéral :  LDX #n  BSR/LBSR NPUSH   (appel suivi : en fin de mot -> BRA)
: z-lit,  ( n -- )          # ldx,  ?npush (t-call)  ;

: z-exit,  ( -- )           rts,  ;

\ IF / WHILE :  BSR NPOP  LBEQ ????   (NPOP positionne Z)
: z-0branch>  ( -- field )
    ?npop z-call,  here-t lbeq,  here-t 2 -
  ;

\ ELSE :  LBRA ????
: z-branch>  ( -- field )
    here-t lbra,  here-t 2 -
  ;

\ UNTIL :  BSR NPOP  BEQ/LBEQ addr
: z-0branch<  ( taddr -- )  ?npop z-call,  beq,  ;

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

\ Avec la pile de retour logicielle de Z79FORTH, l'appel terminal est sûr
\ sauf pour les mots qui inspectent S (CATCH, S, S@, DOES>) : ne pas les
\ placer en dernière position d'une définition, ou désactiver localement.
tail-calls

in-meta

cr ." 6809/z79-conventions.fs loaded "
