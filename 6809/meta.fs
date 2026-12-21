\ *********************************************************************
\ 6809/6309 meta-compiler
\    Filename:      meta.fs
\    Date:          18 oct. 2024
\    Updated:       20 dec 2026
\    File Version:  2.0.8
\    MCU:           eFORTH windows
\    Target:        Z79FORTH board (HD63C09)
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************
\
\ Ordre de chargement :
\    include meta.fs              \ image cible, vocabulaires, compilateur
\    include assembler.fs         \ assembleur 6809/6309
\    include z79-conventions.fs   \ code généré : appels, littéraux, sauts
\    include <noyau>.fs           \ source Forth de la cible
\
\ Exemple de source cible :
\    $2000 $E000 new-target       \ EEPROM 8 Ko en $E000-$FFFF
\    $0100 ram-org                \ variables cible en RAM
\    code dup  ( 6309 ) U 0, ldd,  $06 pshu,  rts,  end-code
\    t: 2dup  over over ;
\    $10 t-constant seize
\    t-variable compteur
\    t' cold $FFFE !-t            \ vecteur RESET
\    s" z79.bin" save-target
\
\ Les mots de la cible sont des "ombres" dans le vocabulaire TARGET.
\ Entre t: et ; un interpréteur dédié lit chaque mot :
\    directive (if then ; ...)   -> exécutée par le méta-compilateur
\    mot de la cible             -> appel compilé dans l'image
\    nombre                      -> littéral compilé dans l'image
\    sinon                       -> erreur
\ Aucun mot de l'hôte ne peut donc être compilé par erreur dans la cible.
\ *********************************************************************

forth definitions

\ ---  compatibilité ESP32forth / eForth Windows  -----------------------

\ parse-name (Forth 2012) absent d'eForth. Dans ESP32forth / eForth,
\ "bl parse" saute les blancs de tête et s'arrête au premier blanc
\ (espace, tab, CR, LF) : c'est exactement parse-name.
: parse-name  ( "name" -- a n )     bl parse  ;

\ count (chaîne comptée -> adresse longueur), absent d'eForth
: count  ( a -- a+1 n )     dup 1+ swap c@  ;

\ 2swap, absent d'eForth (utilisé aussi par assembler.fs)
: 2swap  ( a b c d -- c d a b )     rot >r rot r>  ;

\ abort" d'eForth est INCONDITIONNEL (pas de drapeau). ?abort" teste un
\ drapeau ; le "true" ajouté rend le mot correct aussi sur un système où
\ abort" est conditionnel (ANS, gforth). abort vide la pile de toute façon.
: ?abort"  ( f "msg" -- )
    postpone if  postpone true  postpone abort"  postpone then
  ; immediate

vocabulary meta             \ méta-compilateur
vocabulary assembler        \ assembleur 6809/6309
vocabulary target           \ ombres des mots de la cible

\ ---  ordres de recherche  ---------------------------------------------

\ Forth de l'hôte seul
: in-forth      ( -- )   only forth definitions  ;

\ travail de méta-compilation (t: code label: ...)
: in-meta       ( -- )   only forth also meta definitions  ;

\ chargement de assembler.fs
: in-assembler  ( -- )   only forth also meta also assembler definitions  ;

\ entre code et end-code : assembleur visible, définitions dans META
: in-code       ( -- )   only forth also meta definitions also assembler  ;

in-meta

\ ***  image cible  *****************************************************

0 value tbuf                \ adresse HÔTE du tampon image
0 value tsize               \ taille de l'image en octets
0 value torigin             \ adresse CIBLE du premier octet ($E000)
0 value dp-t                \ pointeur cible : adresse CIBLE absolue
0 value target-echo         \ si vrai : affiche les octets déposés

\ affichage hexadécimal indépendant de BASE et du format <# #>
: hdigit  ( n -- c )    $0F and  dup 9 > if 7 + then  [char] 0 +  ;
: .h2     ( c -- )      dup 4 rshift hdigit emit  hdigit emit  ;
: .h4     ( n -- )      dup 8 rshift .h2  .h2  ;

: target-abort  ( -- )
    tbuf 0= ?abort" TARGET not initialized: use new-target"
  ;

\ réserve l'image ; les octets non écrits restent à $FF (EEPROM vierge)
: new-target  ( size origin -- )
    to torigin
    dup to tsize
    align here to tbuf  allot
    tbuf tsize $FF fill
    torigin to dp-t
  ;

\ adresse cible -> adresse hôte, avec contrôle des bornes
: >host  ( taddr -- haddr )
    target-abort
    dup torigin -  tsize u< 0= if
        cr ." $" .h4  true ?abort" : address outside target image"
    then
    torigin - tbuf +
  ;

\ ---  accès à l'image (mots 16 bits en big-endian)  -------------------

: c!-t  ( c taddr -- )      >host c!  ;
: c@-t  ( taddr -- c )      >host c@  ;
: !-t   ( n taddr -- )      over 8 rshift over c!-t  1+ c!-t  ;
: @-t   ( taddr -- n )      dup c@-t 8 lshift  swap 1+ c@-t or  ;

: here-t   ( -- taddr )     dp-t  ;
: org      ( taddr -- )     to dp-t  ;

: allot-t  ( n -- )
    dup if  dup here-t + 1- >host drop  then  \ contrôle la fin
    +to dp-t
  ;

: c,-t  ( c -- )
    target-echo if  dup .h2 space  then
    here-t c!-t  1 +to dp-t
  ;

: ,-t   ( n -- )        dup 8 rshift c,-t  c,-t  ;

\ ---  outils  ----------------------------------------------------------

: dump-t  ( taddr n -- )
    over + swap ?do
        i $0F and 0= if  cr i .h4 ." : "  then
        i c@-t .h2 space
    loop
  ;

: .target  ( -- )
    target-abort
    cr ." image $" torigin .h4 ." -$" torigin tsize + 1- .h4
    ."   here-t $" here-t .h4
    ."   free " torigin tsize + here-t - . ." bytes"
  ;

\ écrit l'image complète (taille de l'EEPROM) dans un fichier binaire
: save-target  ( addr len -- )
    target-abort
    w/o bin create-file throw >r
    tbuf tsize r@ write-file throw
    r> close-file throw
  ;

\ adresse cible courante -> constante rangée dans ASSEMBLER (comme dans le
\ méta-compilateur F83 de Laxen et Perry). ASSEMBLER étant en tête de l'ordre
\ de recherche entre code et end-code, une étiquette n'y est jamais masquée
\ par un mot de l'hôte.     label: boucle ... boucle bne,
\ Les définitions reprennent ensuite dans META.
: label:  ( "name" -- )
    here-t
    also assembler definitions previous  constant
    also meta definitions previous
  ;

\ ***  RAM de la cible (hors image)  ************************************

variable tram               \ prochaine adresse RAM libre de la cible

: ram-org    ( taddr -- )   tram !  ;
: ram-allot  ( n -- taddr ) tram @  swap tram +!  ;

\ ***  conventions de code (définies dans z79-conventions.fs)  **********

: no-hook   true ?abort" meta: hook not set, load z79-conventions.fs"  ;

defer t-header,     ( a n -- )      \ dépose l'en-tête cible du mot
defer t-immediate   ( -- )          \ marque le dernier en-tête immédiat
defer t-call,       ( taddr -- )    \ appel d'un mot
defer t-lit,        ( n -- )        \ empile un littéral
defer t-exit,       ( -- )          \ fin de mot
defer t-0branch>    ( -- field )    \ saut avant si 0 ; adresse du champ
defer t-branch>     ( -- field )    \ saut avant inconditionnel
defer t-0branch<    ( taddr -- )    \ saut arrière si 0
defer t-branch<     ( taddr -- )    \ saut arrière inconditionnel

' no-hook is t-header,      ' no-hook is t-immediate
' no-hook is t-call,        ' no-hook is t-lit,
' no-hook is t-exit,        ' no-hook is t-0branch>
' no-hook is t-branch>      ' no-hook is t-0branch<
' no-hook is t-branch<

\ Contrat des sauts avant : ils déposent un déplacement 16 bits relatif
\ à (champ + 2) et rendent l'adresse de ce champ, résolue par t-resolve.

variable tlink      0 tlink !       \ adresse du dernier en-tête cible
variable theaders   true theaders ! \ faux : mots sans en-tête (gain de place)

: headers      ( -- )   true  theaders !  ;
: headerless   ( -- )   false theaders !  ;

\ ***  noms : comparaison sans casse  ***********************************

: >upper  ( c -- C )
    dup [char] a -  26 u< if  $20 -  then
  ;

: same-name?  ( a1 n1 a2 n2 -- fl )
    rot over = 0= if  drop 2drop false exit  then    ( a1 a2 n )
    true swap 0 ?do                         ( a1 a2 fl )
        -rot  over i + c@ >upper  over i + c@ >upper =
        >r rot r> and                       \ pas de >r autour de i
    loop
    nip nip
  ;

\ ***  ombres des mots cible  *******************************************

\ corps d'une ombre :  lien | adresse cible | longueur | nom
variable tshadows   0 tshadows !

\ crée l'ombre "name" dans TARGET ; exécutée, elle rend son adresse cible
: t-shadow  ( taddr "name" -- )
    >in @ >r  parse-name  r> >in !          ( taddr a n )
    target definitions  create  in-meta     \ create relit le nom
    here  tshadows @ ,  tshadows !
    rot ,
    dup c,  here swap dup allot cmove  align
  does>
    cell+ @
  ;

\ adresse cible d'un mot, ou 0
: find-tword  ( a n -- taddr | 0 )
    0 tshadows @  { a n result rec }
    begin  rec  result 0=  and  while
        a n  rec 2 cells + count  same-name? if
            rec cell+ @  to result
        else
            rec @  to rec
        then
    repeat
    result
  ;

: t'  ( "name" -- taddr )
    parse-name 2dup find-tword ?dup if  nip nip exit  then
    cr type  true ?abort" ? unknown target word"
  ;

\ liste des mots de la cible avec leur adresse
: twords  ( -- )
    tshadows @
    begin  dup  while
        cr dup cell+ @ .h4 space  dup 2 cells + count type
        @
    repeat
    drop
  ;

\ en-tête cible (si activé) + ombre ; le code commence à here-t
: t-define  ( "name" -- )
    target-abort
    >in @  parse-name                       ( in a n )
    2dup find-tword if  cr ." redefined: " 2dup type  then
    theaders @ if  t-header,  else  2drop  then
    >in !  here-t t-shadow
  ;

\ ***  compilateur de la cible  *****************************************

variable tcompiling         \ vrai entre t: et ;
variable tcurrent           \ adresse du mot en cours (pour recurse)
variable tdepth             \ profondeur de pile au début de t:
variable tcall-start        \ dernier appel compilé : début
variable tcall-end          \ dernier appel compilé : fin
variable ttail      false ttail !   \ optimisation des appels terminaux

: tail-calls     ( -- )   true  ttail !  ;
: no-tail-calls  ( -- )   false ttail !  ;

: no-tail   ( -- )   0 tcall-end !  ;

: (t-call)  ( taddr -- )
    here-t tcall-start !  t-call,  here-t tcall-end !
  ;

\ BSR->BRA  LBSR->LBRA  JSR->JMP (étendu)
: tail-opcode  ( op -- op' | 0 )
    dup $8D = if  drop $20 exit  then
    dup $17 = if  drop $16 exit  then
    dup $BD = if  drop $7E exit  then
    drop 0
  ;

\ fin de mot : appel terminal transformé en saut, sinon t-exit,
\ ATTENTION : à n'activer que si aucun mot appelé en fin de définition
\ ne manipule la pile de retour (R> >R I ...)
: t-end  ( -- )
    ttail @  tcall-end @ here-t =  and if
        tcall-start @ dup c@-t tail-opcode ?dup if
            swap c!-t  no-tail exit
        then
        drop
    then
    t-exit,  no-tail
  ;

\ résout un saut avant vers here-t
: t-resolve  ( field -- )
    here-t over 2 + -  swap !-t  no-tail
  ;

: ?tpairs  ( n1 n2 -- )
    <> ?abort" target: unbalanced control structure"
  ;

\ nombres : préfixes $ (hexa) # (décimal) % (binaire), signe -
: >digit  ( c -- n )
    >upper
    dup [char] 9 >  over [char] A <  and if  drop 99 exit  then
    dup [char] 9 > if  7 -  then
    [char] 0 -
  ;

: /1  ( a n -- a+1 n-1 )    1- swap 1+ swap  ;

: tnumber?  ( a n -- n true | false )
    base @ >r
    dup 0= if  2drop r> drop false exit  then
    over c@ [char] $ = if  16 base !  /1  then
    over c@ [char] # = if  10 base !  /1  then
    over c@ [char] % = if   2 base !  /1  then
    false >r
    dup if  over c@ [char] - = if  r> drop true >r  /1  then  then
    dup 0= if  2drop r> drop  r> base !  false exit  then
    0 -rot                                  ( acc a n )
    begin  dup  while
        over c@ >digit  dup base @ u< 0= if
            drop 2drop drop  r> drop  r> base !  false exit
        then
        >r  rot base @ * r> +  -rot  /1
    repeat
    2drop
    r> if  negate  then
    r> base !  true
  ;

\ ---  directives (mots exécutés pendant la compilation cible)  ---------

\ enregistrement :  lien | xt | longueur | nom
variable tdirs      0 tdirs !

: directive  ( xt a n -- )
    align here  tdirs @ ,  tdirs !
    rot ,
    dup c,  here swap dup allot cmove  align
  ;

: find-dir  ( a n -- xt | 0 )
    tdirs @
    begin  dup  while
        >r  2dup r@ 2 cells + count same-name? if
            2drop r> cell+ @ exit
        then
        r> @
    repeat
    nip nip
  ;

variable tpending   0 tpending !    \ ombre du mot t: en cours (cachée)

\ rend visible le mot t: en cours (son lien pointe déjà sur l'ancienne tête)
: t-reveal  ( -- )
    tpending @ ?dup if  tshadows !  0 tpending !  then
  ;

: d-;  ( -- )
    t-end  false tcompiling !  t-reveal
    depth tdepth @ = 0= ?abort" target: unbalanced control structure"
  ;
: d-if      ( -- f 1 )          t-0branch> 1  ;
: d-then    ( f 1 -- )          1 ?tpairs t-resolve  ;
: d-else    ( f 1 -- f' 1 )     1 ?tpairs  t-branch> swap t-resolve  1  ;
: d-begin   ( -- a 2 )          here-t 2  no-tail  ;
: d-until   ( a 2 -- )          2 ?tpairs t-0branch<  ;
: d-again   ( a 2 -- )          2 ?tpairs t-branch<  ;
: d-while   ( a 2 -- f 1 a 2 )  dup 2 ?tpairs  t-0branch> 1 2swap  ;
: d-repeat  ( f 1 a 2 -- )      d-again d-then  ;
: d-exit    ( -- )              t-exit,  no-tail  ;
: d-recurse ( -- )              tcurrent @ (t-call)  ;
: d-paren   ( -- )              [char] ) parse 2drop  ;
: d-comment ( -- )              10 parse 2drop  ;
: d-char    ( -- )              parse-name drop c@ t-lit,  ;
: d-tick    ( -- )              t' t-lit,  ;

' d-;       s" ;"       directive
' d-if      s" if"      directive
' d-then    s" then"    directive
' d-else    s" else"    directive
' d-begin   s" begin"   directive
' d-until   s" until"   directive
' d-again   s" again"   directive
' d-while   s" while"   directive
' d-repeat  s" repeat"  directive
' d-exit    s" exit"    directive
' d-recurse s" recurse" directive
' d-paren   s" ("       directive
' d-comment s" \"       directive
' d-char    s" [char]"  directive
' d-tick    s" [t']"    directive

\ ---  boucle de compilation  -------------------------------------------

: t-word  ( a n -- )
    2dup find-dir   ?dup if  nip nip execute   exit  then
    2dup find-tword ?dup if  nip nip (t-call)  exit  then
    2dup tnumber?        if  nip nip t-lit,    exit  then
    false tcompiling !
    cr type  true ?abort" ? unknown target word"
  ;

: t]  ( -- )
    true tcompiling !
    begin  tcompiling @  while
        parse-name dup 0= if
            2drop refill 0= if
                false tcompiling !
                true ?abort" end of input inside t: definition"
            then
        else
            t-word
        then
    repeat
  ;

\ ***  mots de définition de la cible  **********************************

\ t: name ... ;
\ le mot reste caché jusqu'à ; (une définition ratée n'est pas visible,
\ et "t: dup dup ;" appelle l'ancien dup ; utiliser recurse pour s'appeler)
: t:  ( "name" -- )
    t-define
    tshadows @  dup @ tshadows !  tpending !    \ cache l'ombre
    here-t tcurrent !  no-tail  depth tdepth !  t]
  ;

\ code name ... end-code   (assembleur ; finir par rts, ou un saut)
: code      ( "name" -- )   t-define  no-tail  in-code  ;
: end-code  ( -- )          in-meta  ;

\ n t-constant name     (code qui empile n ; appel final transformé en saut
\ si les conventions le permettent : LDX #n  JMP NPUSH sur Z79FORTH)
: t-constant  ( n "name" -- )
    t-define  no-tail  t-lit,
    ttail @ >r  true ttail !  t-end  r> ttail !
  ;

\ t-variable name       (2 octets réservés en RAM cible)
: t-variable  ( "name" -- )     2 ram-allot  t-constant  ;

in-forth

cr ." 6809/meta.fs loaded "
