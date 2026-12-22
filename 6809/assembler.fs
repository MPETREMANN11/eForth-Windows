\ *********************************************************************
\ 6809 & 6309 assembler
\    Filename:      assembler.fs
\    Date:          08 oct. 2024
\    Updated:       20 dec 2026
\    File Version:  2.2
\    MCU:           eFORTH windows
\    Target:        6809 / 6309 processor (Z79FORTH board)
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************
\
\ À charger après meta.fs.
\ Interface cible requise (fournie par meta.fs) :
\    here-t ( -- taddr )        adresse courante dans l'image cible
\    c,-t   ( c -- )            dépose un octet dans l'image cible
\    c!-t   ( c taddr -- )      écrit un octet à une adresse cible
\ Les mots 16 bits sont déposés ici en big-endian via c,-t : l'assembleur
\ ne dépend donc ni de la taille de cellule de l'hôte ni de ,-t.
\
\ Syntaxe (opérande d'abord, mode, puis instruction) :
\    5 # lda,          LDA #5
\    $40 <> lda,       LDA <$40        (direct)
\    $1234 lda,        LDA $1234       (étendu, mode par défaut)
\    X 0, lda,         LDA ,X
\    5 X , lda,        LDA 5,X
\    X ,++ ldd,        LDD ,X++
\    X A, lda,         LDA A,X
\    lbl ,pcr leax,    LEAX lbl,PCR
\    X 0, [] jmp,      JMP [,X]
\    $1234 [] jmp,     JMP [$1234]
\    W 0, lda,         LDA ,W          (6309)
\    10 W , lda,       LDA 10,W        (6309)
\    $0F $40 <> oim,   OIM #$0F,<$40   (6309)
\ *********************************************************************

forth definitions

\ ---  utilitaires hôte  -----------------------------------------------

\ vrai si lo <= n <= hi (bornes incluses, arithmétique signée)
: between  ( n lo hi -- fl )
    1+ over - >r - r> u<
  ;

: 8bit?  ( n -- fl )    -$80  $7F  between ;
: 5bit?  ( n -- fl )    -$10  $0F  between ;

\ alias de , (hôte) : , est redéfini dans ASSEMBLER comme mode d'indexation.
\ Défini dans FORTH pour que assembler.fs reste rechargeable.
: (,)  ( n -- )     ,  ;

\ ***  6809/6309 ASSEMBLER  *********************************************

in-assembler                \ défini dans meta.fs


\ dépôt d'un octet / d'un mot big-endian dans l'image cible
: tc,  ( n -- )     $FF and c,-t  ;
: t,   ( n -- )     dup 8 rshift tc,  tc,  ;

\ opcode avec préfixe éventuel ($10xx ou $11xx)
: opcode,  ( op -- )
    dup $FF00 and if  dup 8 rshift tc,  then
    tc,
  ;

\ ---  état de l'assembleur  -------------------------------------------

\ mode d'adressage : $00=immédiat $10=direct $20=indexé $30=étendu
variable mode

\ type de post-octet indexé :
\    0 = simple (post-octet seul)        1 = déplacement constant (R)
\    2 = relatif PC                      3 = étendu indirect
\    4 = déplacement 16 bits sur W (6309)
variable ikind

: reset  ( -- )     $30 mode !  0 ikind !  ;

\ en cas d'erreur : remettre l'assembleur dans un état propre
: ?reset  ( fl -- fl )     dup if  reset  then  ;

\ ---  contrôle des opérandes et références en avant (fwd? : meta.fs)  ---

\ adresse 16 bits : refuse par exemple une adresse de l'hôte prise par erreur
: ?addr  ( n -- n )
    dup fwd? if  exit  then
    dup $10000 u< 0= ?reset ?abort" address out of 16-bit range ($0000-$FFFF)"
  ;

: ?imm8  ( n -- n )
    dup fwd? ?reset ?abort" forward reference needs a 16-bit operand"
    dup -$80 $FF between 0= ?reset ?abort" immediate value out of 8-bit range"
  ;

: ?imm16  ( n -- n )
    dup fwd? if  exit  then
    dup -$8000 $FFFF between 0= ?reset ?abort" immediate value out of 16-bit range"
  ;

: ?nofwd  ( n -- n )
    dup fwd? ?reset ?abort" forward reference not allowed in direct mode"
  ;

\ dépose une adresse ou une valeur 16 bits, éventuellement en avant
: ta,  ( n -- )     dup fwd? if  fwd-abs, exit  then  t,  ;

\ sélection du mode
: #   ( -- )    $00 mode !  ;
: <>  ( -- )    $10 mode !  ;

\ ***  registres  *******************************************************

$00 constant D      $01 constant X      $02 constant Y      $03 constant U
$04 constant S      $05 constant PC     $06 constant W      $07 constant V
$08 constant A      $09 constant B      $0A constant CCR    $0B constant DPR
$0C constant ZERO   $0E constant E      $0F constant F

\ registres de la machine virtuelle Forth
\ (WRK remplace l'ancien alias W, désormais registre W du 6309)
Y constant IP       U constant SP       S constant RP       X constant WRK

\ ***  modes indexés  ***************************************************

\ insère le registre X/Y/U/S dans les bits 6-5 du post-octet
: indexreg  ( rval postbyte -- postbyte )
    swap 1-  dup 0 3 between 0=
    ?reset ?abort" index register must be X, Y, U or S (or W)"
    5 lshift or
  ;

\ modes simples : post-octet pour X/Y/U/S, post-octet pour W (0=interdit)
: xmode  ( comp: postbyte wpostbyte -- | exec: rval -- postbyte )
    create
        (,) (,)
    does>
        over W = if
            nip @  dup 0=
            ?reset ?abort" this indexed mode is not available with W"
        else
            cell+ @ indexreg
        then
        $20 mode !  0 ikind !
  ;

$84 $8F xmode 0,    \ ,R      ,W
$80 $00 xmode ,+    \ ,R+
$81 $CF xmode ,++   \ ,R++    ,W++
$82 $00 xmode -,    \ ,-R
$83 $EF xmode --,   \ ,--R    ,--W
$86 $00 xmode A,    \ A,R
$85 $00 xmode B,    \ B,R
$8B $00 xmode D,    \ D,R
$87 $00 xmode E,    \ E,R     (6309)
$8A $00 xmode F,    \ F,R     (6309)
$8E $00 xmode W,    \ W,R     (6309)

\ déplacement constant :  n reg ,   ->  n postbyte
: ,  ( n rval -- n postbyte )
    $20 mode !
    dup W = if
        drop $AF  4 ikind !
    else
        $89 indexreg  1 ikind !
    then
  ;

\ relatif PC :  addr ,pcr  ->  addr postbyte
: ,pcr  ( addr -- addr postbyte )
    $20 mode !  2 ikind !  $8D
  ;

\ indirection : après un mode indexé, ou seul pour [addr]
: []
    mode @ $20 = if                 \ indexé : postbyte -- postbyte
        dup $9D and $80 =
        ?reset ?abort" ,R+ and ,-R cannot be indirect"
        dup $1F and $0F = if
            1+                      \ modes W : $8F->$90 $AF->$B0 ...
        else
            $10 or
        then
    else                            \ étendu indirect : addr -- addr $9F
        $20 mode !  3 ikind !  $9F
    then
  ;

\ ***  dépôt de la partie indexée  **************************************

\ relatif PC (l'opcode est déjà déposé : here-t pointe sur le post-octet)
: pcrel  ( addr postbyte -- )
    over fwd? if  tc, fwd-rel16, exit  then     \ en avant : 16 bits
    swap ?addr  here-t 2 + -  dup 8bit? if
        swap $FE and tc, tc,        \ 8 bits
    else
        1- swap tc, t,              \ 16 bits
    then
  ;

\ déplacement constant sur X/Y/U/S
: cofset  ( n postbyte -- )
    over fwd? if  tc, fwd-abs, exit  then       \ en avant : 16 bits
    over 0= if
        $F0 and 4 or tc, drop               \ pas de déplacement
    else
        over 5bit?  over $10 and 0=  and if
            $60 and  swap $1F and or tc,     \ 5 bits (non indirect)
        else
            over 8bit? if
                $FE and tc, tc,              \ 8 bits
            else
                tc, t,                       \ 16 bits
            then
        then
    then
  ;

\ déplacement sur W (6309) : uniquement 0 ou 16 bits
: wofset  ( n postbyte -- )
    over fwd? if  tc, fwd-abs, exit  then
    over 0= if
        $20 - tc, drop              \ $AF->$8F  $B0->$90
    else
        tc, t,
    then
  ;

\ étendu indirect
: extind  ( addr postbyte -- )      tc, ?addr ta,  ;

: indexed  ( operand? postbyte -- )
    ikind @ case
        0 of  tc,     endof
        1 of  cofset  endof
        2 of  pcrel   endof
        3 of  extind  endof
        4 of  wofset  endof
    endcase
  ;

\ ***  instructions inhérentes  *****************************************

: inhop
    create
        (,)
    does>
        @ opcode, reset
  ;

$3A inhop abx,      $48 inhop asla,     $58 inhop aslb,     $47 inhop asra,
$57 inhop asrb,     $4F inhop clra,     $5F inhop clrb,     $43 inhop coma,
$53 inhop comb,     $19 inhop daa,      $4A inhop deca,     $5A inhop decb,
$4C inhop inca,     $5C inhop incb,     $48 inhop lsla,     $58 inhop lslb,
$44 inhop lsra,     $54 inhop lsrb,     $3D inhop mul,      $40 inhop nega,
$50 inhop negb,     $12 inhop nop,      $49 inhop rola,     $59 inhop rolb,
$46 inhop rora,     $56 inhop rorb,     $3B inhop rti,      $39 inhop rts,
$1D inhop sex,      $3F inhop swi,    $103F inhop swi2,   $113F inhop swi3,
$13 inhop sync,     $4D inhop tsta,     $5D inhop tstb,

\ 6309 : registres D, W, E, F
$1048 inhop asld,   $1047 inhop asrd,   $104F inhop clrd,   $1043 inhop comd,
$104A inhop decd,   $104C inhop incd,   $1048 inhop lsld,   $1044 inhop lsrd,
$1040 inhop negd,   $1049 inhop rold,   $1046 inhop rord,   $104D inhop tstd,
$105F inhop clrw,   $1053 inhop comw,   $105A inhop decw,   $105C inhop incw,
$1054 inhop lsrw,   $1059 inhop rolw,   $1056 inhop rorw,   $105D inhop tstw,
$114F inhop clre,   $1143 inhop come,   $114A inhop dece,   $114C inhop ince,
$114D inhop tste,   $115F inhop clrf,   $1153 inhop comf,   $115A inhop decf,
$115C inhop incf,   $115D inhop tstf,
$1038 inhop pshsw,  $1039 inhop pulsw,  $103A inhop pshuw,  $103B inhop puluw,
  $14 inhop sexw,

\ ***  instructions à opérande immédiat seul (8 bits)  ******************

\ le # est facultatif ; direct et indexé sont refusés
: immop
    create
        (,)
    does>
        mode @ $10 $20 between
        ?reset ?abort" immediate operand only"
        @ opcode, ?imm8 tc, reset
  ;

  $3C immop cwai,     $34 immop pshs,     $36 immop pshu,     $35 immop puls,
  $37 immop pulu,     $1C immop andcc,    $1A immop orcc,
$113C immop bitmd,  $113D immop ldmd,     \ 6309

\ ***  instructions registre-registre  **********************************

\ src dst op,   (TFR, EXG et opérations inter-registres 6309)
: rrop
    create
        (,)
    does>
        @ opcode,
        over $10 u< 0=  over $10 u< 0=  or
        ?reset ?abort" bad register"
        swap 4 lshift or tc, reset
  ;

  $1E rrop exg,       $1F rrop tfr,
$1030 rrop addr,    $1031 rrop adcr,    $1032 rrop subr,    $1033 rrop sbcr,
$1034 rrop andr,    $1035 rrop orr,     $1036 rrop eorr,    $1037 rrop cmpr,

\ TFM (6309) : src dst tfm..,   registres D, X, Y, U ou S uniquement
: tfmop
    create
        (,)
    does>
        >r
        over 5 u< 0=  over 5 u< 0=  or
        ?reset ?abort" TFM: D, X, Y, U or S only"
        r> @ opcode,
        swap 4 lshift or tc, reset
  ;

$1138 tfmop tfm++,      \ TFM r0+,r1+
$1139 tfmop tfm--,      \ TFM r0-,r1-
$113A tfmop tfm+0,      \ TFM r0+,r1
$113B tfmop tfm0+,      \ TFM r0,r1+

\ ***  adressage général  ***********************************************

\ ajuste l'opcode selon le mode ($4x/$0x : le direct des "mémoire" est $0x)
: +mode  ( opcode -- opcode' )
    mode @ +  dup $F0 and $50 = if
        $0F and
    then
  ;

\ opérande immédiat de taille 1 ou 2
: immed  ( operand pfa -- )
    cell+ @ 1 = if  ?imm8 tc,  else  ?imm16 ta,  then
  ;

\ genop  ( comp: immsize opcode -- )   immsize 0 = pas de mode immédiat
\ pile à l'exécution :
\   (1) immédiat, direct, étendu :                 operand --
\   (2) indexé simple :                            postbyte --
\   (3) déplacement, PCR, W, étendu indirect :     operand postbyte --
: genop
    create
        (,) (,)
    does>
        mode @ 0= if
            dup cell+ @ 0=
            ?reset ?abort" immediate mode not allowed"
        then
        dup @ +mode opcode,
        mode @ case
            $00 of  immed         endof
            $10 of  drop ?nofwd ?addr tc,  endof
            $20 of  drop indexed           endof
            $30 of  drop ?addr ta,         endof
        endcase
        reset
  ;

1   $89 genop adca,     1   $C9 genop adcb,     1   $8B genop adda,
1   $CB genop addb,     2   $C3 genop addd,     1   $84 genop anda,
1   $C4 genop andb,     1   $85 genop bita,     1   $C5 genop bitb,
0   $48 genop asl,      0   $47 genop asr,      0   $4F genop clr,
1   $81 genop cmpa,     1   $C1 genop cmpb,     2 $1083 genop cmpd,
2 $118C genop cmps,     2 $1183 genop cmpu,     2   $8C genop cmpx,
2 $108C genop cmpy,     1   $88 genop eora,     1   $C8 genop eorb,
0   $43 genop com,      0   $4A genop dec,      0   $4C genop inc,
1   $86 genop lda,      1   $C6 genop ldb,      2   $CC genop ldd,
2 $10CE genop lds,      2   $CE genop ldu,      2   $8E genop ldx,
2 $108E genop ldy,      0   $4E genop jmp,      0   $8D genop jsr,
0   $48 genop lsl,      0   $44 genop lsr,      0   $40 genop neg,
1   $8A genop ora,      1   $CA genop orb,      0   $49 genop rol,
0   $46 genop ror,      1   $82 genop sbca,     1   $C2 genop sbcb,
0   $87 genop sta,      0   $C7 genop stb,      0   $CD genop std,
0 $10CF genop sts,      0   $CF genop stu,      0   $8F genop stx,
0 $108F genop sty,      1   $80 genop suba,     1   $C0 genop subb,
2   $83 genop subd,     0   $4D genop tst,

\ 6309
2 $1089 genop adcd,     2 $108B genop addw,     1 $118B genop adde,
1 $11CB genop addf,     2 $1084 genop andd,     2 $1085 genop bitd,
2 $1081 genop cmpw,     1 $1181 genop cmpe,     1 $11C1 genop cmpf,
1 $118D genop divd,     2 $118E genop divq,     2 $1088 genop eord,
2 $1086 genop ldw,      1 $1186 genop lde,      1 $11C6 genop ldf,
2 $118F genop muld,     2 $108A genop ord,      2 $1082 genop sbcd,
0 $1087 genop stw,      0 $1187 genop ste,      0 $11C7 genop stf,
0 $10CD genop stq,      2 $1080 genop subw,     1 $1180 genop sube,
1 $11C0 genop subf,
0 $10CC genop (ldq),

\ LDQ : l'immédiat 32 bits utilise l'opcode $CD sans préfixe
: ldq,  ( operand | ... -- )
    mode @ 0= if
        $CD tc,  dup 16 rshift t,  t,  reset
    else
        (ldq),
    then
  ;

\ indexé seul
: inxop
    create
        (,)
    does>
        mode @ $20 = 0=
        ?reset ?abort" indexed mode required"
        @ opcode, indexed reset
  ;

$30 inxop leax,     $31 inxop leay,     $32 inxop leas,     $33 inxop leau,

\ ***  6309 : opérations mémoire / immédiat (OIM AIM EIM TIM)  **********

\ imm8 <adresse> op,    ex :  $0F $40 <> oim,    $0F X 0, aim,
: memimm
    create
        (,)
    does>
        mode @ 0=
        ?reset ?abort" OIM/AIM/EIM/TIM: memory operand required"
        @ +mode opcode,
        \ dépose l'octet immédiat, situé sous 1 ou 2 éléments d'adresse
        mode @ $20 =  ikind @ 0= 0=  and  if
            rot ?imm8 tc,                   ( imm op pb -- op pb )
        else
            swap ?imm8 tc,                  ( imm x -- x )
        then
        mode @ case
            $10 of  ?nofwd ?addr tc,  endof
            $20 of  indexed           endof
            $30 of  ?addr ta,         endof
        endcase
        reset
  ;

$41 memimm oim,     $42 memimm aim,     $45 memimm eim,     $4B memimm tim,

\ ***  6309 : opérations sur bits (direct seulement)  *******************

\ reg bit-source bit-destination adresse op,    reg = CCR, A ou B
\ ex :  A 3 5 $40 band,     BAND A,3,5,<$40
: bitreg  ( rval -- rr )
    dup CCR = if  drop 0 exit  then
    dup A   = if  drop 1 exit  then
    dup B   = if  drop 2 exit  then
    drop true ?reset ?abort" bit op: register must be CCR, A or B"
  ;

: bitop
    create
        (,)
    does>
        @ >r >r                     ( reg sbit dbit )
        rot bitreg 6 lshift         ( sbit dbit rr )
        rot 7 and 3 lshift or       ( dbit pb )
        swap 7 and or               ( pb )
        r> r> opcode,               ( pb addr )
        swap tc, ?nofwd ?addr tc, reset
  ;

$1130 bitop band,   $1131 bitop biand,  $1132 bitop bor,    $1133 bitop bior,
$1134 bitop beor,   $1135 bitop bieor,  $1136 bitop ldbt,   $1137 bitop stbt,

\ ***  branchements  ****************************************************

\ conditionnel : 8 bits si possible, sinon forme longue $10 xx
: condbr  ( comp: opcode -- | exec: addr -- )
    create
        (,)
    does>
        @  swap                     ( opc addr )
        dup fwd? if                 \ en avant : forme longue $10 xx
            swap $10 tc, tc, fwd-rel16, reset exit
        then
        ?addr here-t 2 + -          ( opc off8 )
        dup 8bit? if
            swap tc, tc,
        else
            2 -  swap $10 tc, tc, t,
        then
        reset
  ;

\ inconditionnel : opcode court / opcode long (BRA/LBRA, BSR/LBSR)
: uncbr  ( comp: short long -- | exec: addr -- )
    create
        (,) (,)
    does>
        >r
        dup fwd? if  r> @ tc, fwd-rel16, reset exit  then  \ en avant : long
        ?addr here-t 2 + -
        dup 8bit? if
            r> cell+ @ tc, tc,
        else
            1-  r> @ tc, t,
        then
        reset
  ;

\ toujours long (taille fixe, utile pour les références en avant)
: lbranch  ( comp: opcode -- | exec: addr -- )
    create
        (,)
    does>
        @ opcode,
        dup fwd? if  fwd-rel16,  else  ?addr here-t 2 + - t,  then
        reset
  ;

$24 condbr bcc,     $25 condbr bcs,     $27 condbr beq,     $2C condbr bge,
$2E condbr bgt,     $22 condbr bhi,     $24 condbr bhs,     $2F condbr ble,
$25 condbr blo,     $23 condbr bls,     $2D condbr blt,     $2B condbr bmi,
$26 condbr bne,     $2A condbr bpl,     $21 condbr brn,     $28 condbr bvc,
$29 condbr bvs,
$20 $16 uncbr bra,  $8D $17 uncbr bsr,

$1024 lbranch lbcc, $1025 lbranch lbcs, $1027 lbranch lbeq, $102C lbranch lbge,
$102E lbranch lbgt, $1022 lbranch lbhi, $1024 lbranch lbhs, $102F lbranch lble,
$1025 lbranch lblo, $1023 lbranch lbls, $102D lbranch lblt, $102B lbranch lbmi,
$1026 lbranch lbne, $102A lbranch lbpl, $1021 lbranch lbrn, $1028 lbranch lbvc,
$1029 lbranch lbvs,   $16 lbranch lbra,   $17 lbranch lbsr,

\ ***  conditions pour les structures (opcode du branchement inverse)  **

$24 constant CS     $25 constant CC     $27 constant NE     $2C constant LT
$2E constant LE     $22 constant LS     $24 constant LO     $2F constant GT
$25 constant HS     $23 constant HI     $2D constant GE     $2B constant PL
$26 constant EQ     $2A constant MI     $21 constant ALW    $28 constant VS
$29 constant VC     $20 constant NVR

\ ***  structures de contrôle (branchements 8 bits)  ********************

: ?pairs  ( n1 n2 -- )
    xor ?reset ?abort" unbalanced conditionals"
  ;

: ?branch8  ( off -- off )
    dup 8bit? 0= ?reset ?abort" structured branch out of 8-bit range"
  ;

\ cond IF,  ->  branche en avant si la condition est fausse
: IF,  ( cond -- a 2 )
    tc,  0 tc,  here-t 2
  ;

\ résout le saut en avant (a = adresse suivant le branchement)
: ENDIF,  ( a 2 -- )
    2 ?pairs
    here-t over - ?branch8  $FF and  swap 1- c!-t
  ;

: THEN,  ( a 2 -- )     ENDIF,  ;

: ELSE,  ( a1 2 -- a2 2 )
    2 ?pairs  NVR IF, drop  swap 2 ENDIF,  2
  ;

: BEGIN,  ( -- a 1 )    here-t 1  ;

\ cond UNTIL,  ->  reboucle tant que la condition est fausse
: UNTIL,  ( a 1 cond -- )
    swap 1 ?pairs  tc,  here-t 1+ - ?branch8 tc,
  ;

: AGAIN,  ( a 1 -- )    NVR UNTIL,  ;

: WHILE,  ( a 1 cond -- a2 2 a 1 )      IF, 2swap  ;

: REPEAT,  ( a2 2 a 1 -- )      AGAIN, ENDIF,  ;

reset

in-forth

cr ." 6809/assembler.fs loaded "
