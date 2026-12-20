include test-harness.fs
include assembler.fs
also assembler
variable fails  variable ntests
create obuf 256 allot  variable olen
: hexc ( n -- c ) dup 10 < if [char] 0 + else 10 - [char] A + then ;
: >obuf ( c -- ) obuf olen @ + c! 1 olen +! ;
: render ( a -- ) 0 olen ! here-t swap ?do
    i c@-t dup 4 rshift hexc >obuf $F and hexc >obuf bl >obuf loop
    olen @ if -1 olen +! then ;
variable start
: { ( -- ) $100 org depth 0<> abort" pile sale avant test" ;
: } ( addr len -- ) 1 ntests +! $100 render
    2dup obuf olen @ compare if 1 fails +! cr ." ECHEC attendu: " type ."   obtenu: " obuf olen @ type
    else 2drop then depth 0<> if cr ." PILE NON VIDE apres " obuf olen @ type 1 fails +! then ;
\ ---- 6809 ----
{ 5 # lda, s" 86 05" }
{ -1 # lda, s" 86 FF" }
{ $40 <> lda, s" 96 40" }
{ $1234 lda, s" B6 12 34" }
{ $1234 # ldx, s" 8E 12 34" }
{ $1234 # ldy, s" 10 8E 12 34" }
{ $1234 # cmpd, s" 10 83 12 34" }
{ $1234 # cmps, s" 11 8C 12 34" }
{ X 0, lda, s" A6 84" }
{ 0 S , lda, s" A6 E4" }
{ 5 X , lda, s" A6 05" }
{ -16 X , lda, s" A6 10" }
{ 100 Y , lda, s" A6 A8 64" }
{ 1000 U , lda, s" A6 C9 03 E8" }
{ X ,++ ldd, s" EC 81" }
{ X ,+ lda, s" A6 80" }
{ Y --, std, s" ED A3" }
{ Y -, sta, s" A7 A2" }
{ X A, lda, s" A6 86" }
{ U B, lda, s" A6 C5" }
{ S D, leax, s" 30 EB" }
{ X 0, [] jmp, s" 6E 94" }
{ 5 X , [] lda, s" A6 98 05" }
{ 1000 X , [] lda, s" A6 99 03 E8" }
{ X ,++ [] ldx, s" AE 91" }
{ $1234 [] lda, s" A6 9F 12 34" }
{ $10 <> clr, s" 0F 10" }
{ X 0, clr, s" 6F 84" }
{ $1234 clr, s" 7F 12 34" }
{ $10 <> neg, s" 00 10" }
{ $4000 neg, s" 70 40 00" }
{ $10 <> jmp, s" 0E 10" }
{ $1234 jsr, s" BD 12 34" }
{ $10 <> jsr, s" 9D 10" }
{ X 0, jsr, s" AD 84" }
{ $20 <> sts, s" 10 DF 20" }
{ 5 X , leax, s" 30 05" }
{ rts, s" 39" }
{ swi2, s" 10 3F" }
{ swi3, s" 11 3F" }
{ X Y tfr, s" 1F 12" }
{ D X exg, s" 1E 01" }
{ $06 # pshs, s" 34 06" }
{ $06 pshs, s" 34 06" }
{ $EF # andcc, s" 1C EF" }
{ $10A ,pcr lda, s" A6 8C 07" }
{ $1000 ,pcr leax, s" 30 8D 0E FC" }
{ $10A ,pcr [] lda, s" A6 9C 07" }
{ $100 bra, s" 20 FE" }
{ $100 beq, s" 27 FE" }
{ $1000 beq, s" 10 27 0E FC" }
{ $1000 bra, s" 16 0E FD" }
{ $1000 bsr, s" 17 0E FD" }
{ $110 bsr, s" 8D 0E" }
{ $1000 lbra, s" 16 0E FD" }
{ $1000 lbeq, s" 10 27 0E FC" }
{ $102 lbne, s" 10 26 FF FE" }
{ EQ IF, nop, ENDIF, s" 26 01 12" }
{ EQ IF, nop, ELSE, inca, ENDIF, s" 26 03 12 20 01 4C" }
{ BEGIN, nop, EQ UNTIL, s" 12 26 FD" }
{ BEGIN, nop, AGAIN, s" 12 20 FD" }
{ BEGIN, nop, NE WHILE, inca, REPEAT, s" 12 27 03 4C 20 FA" }
\ ---- 6309 ----
{ X Y addr, s" 10 30 12" }
{ W D cmpr, s" 10 37 60" }
{ W X tfr, s" 1F 61" }
{ X Y tfm++, s" 11 38 12" }
{ U X tfm0+, s" 11 3B 31" }
{ $1234 # ldw, s" 10 86 12 34" }
{ $10 <> stw, s" 10 97 10" }
{ X 0, stw, s" 10 A7 84" }
{ 5 # lde, s" 11 86 05" }
{ 5 # ldf, s" 11 C6 05" }
{ $1234 stf, s" 11 F7 12 34" }
{ $12345678 # ldq, s" CD 12 34 56 78" }
{ $1234 ldq, s" 10 FC 12 34" }
{ $20 <> ldq, s" 10 DC 20" }
{ X 0, stq, s" 10 ED 84" }
{ 5 # divd, s" 11 8D 05" }
{ $1234 # divq, s" 11 8E 12 34" }
{ $1234 # muld, s" 11 8F 12 34" }
{ X 0, muld, s" 11 AF 84" }
{ $1234 # addw, s" 10 8B 12 34" }
{ clrw, s" 10 5F" }
{ negd, s" 10 40" }
{ tstf, s" 11 5D" }
{ sexw, s" 14" }
{ pshsw, s" 10 38" }
{ $01 # ldmd, s" 11 3D 01" }
{ W 0, lda, s" A6 8F" }
{ W 0, [] lda, s" A6 90" }
{ 10 W , lda, s" A6 AF 00 0A" }
{ 10 W , [] lda, s" A6 B0 00 0A" }
{ 0 W , lda, s" A6 8F" }
{ 0 W , [] lda, s" A6 90" }
{ W ,++ lda, s" A6 CF" }
{ W ,++ [] lda, s" A6 D0" }
{ W --, lda, s" A6 EF" }
{ W --, [] lda, s" A6 F0" }
{ X E, lda, s" A6 87" }
{ X F, lda, s" A6 8A" }
{ Y W, lda, s" A6 AE" }
{ X E, [] lda, s" A6 97" }
{ $0F $40 <> oim, s" 01 0F 40" }
{ $0F X 0, aim, s" 62 0F 84" }
{ $0F 5 X , eim, s" 65 0F 05" }
{ $0F 100 X , tim, s" 6B 0F 88 64" }
{ $0F $1234 tim, s" 7B 0F 12 34" }
{ A 3 5 $40 band, s" 11 30 5D 40" }
{ CCR 0 7 $FF stbt, s" 11 37 07 FF" }
\ ---- erreurs attendues : la pile doit rester propre et le mode réinitialisé ----
: err? ( xt -- ) catch 0= if cr ." ERREUR NON DETECTEE" 1 fails +! then ;

: e1 5 # sta, ;        ' e1 err? clearstack mode @ $30 = 0= [if] cr ." mode non reinit" [then]
: e2 X ,+ [] lda, ;    ' e2 err? clearstack
: e3 W ,+ lda, ;       ' e3 err? clearstack
: e4 PC 0, lda, ;      ' e4 err? clearstack
: e5 $40 <> leax, ;    ' e5 err? clearstack
: e6 $10 <> pshs, ;    ' e6 err? clearstack
: e7 X Y PC tfm++, ;   ' e7 err? clearstack
: e8 X 3 5 $40 band, ; ' e8 err? clearstack
: e9 $100 org EQ IF, 200 0 do nop, loop ENDIF, ; ' e9 err? clearstack
: e10 5 # oim, ;       ' e10 err? clearstack
{ 5 # lda, s" 86 05" }
cr ntests @ . ." tests, " fails @ . ." echecs" cr
bye
