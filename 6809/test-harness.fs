: ?pairs - abort" pairs" ;
\ Banc de test : image cible 64 Ko simulée
vocabulary assembler
: meta ;
create timg $10000 allot
variable tdp
: here-t ( -- a ) tdp @ ;
: c!-t ( c a -- ) timg + c! ;
: c@-t ( a -- c ) timg + c@ ;
: c,-t ( c -- ) here-t c!-t 1 tdp +! ;
: ,-t ( n -- ) dup 8 rshift $FF and c,-t $FF and c,-t ;
: org ( a -- ) tdp ! ;
: .hex2 ( c -- ) base @ >r hex 0 <# # # #> type space r> base ! ;
: dump-t ( a -- ) here-t swap ?do i c@-t .hex2 loop ;
