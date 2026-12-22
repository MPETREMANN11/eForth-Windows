\ *********************************************************************
\ dictionnary extension
\    Filename:      dict-extension.fs
\    Date:          20 dec 2026
\    Updated:       20 dec 2026
\    File Version:  1.0
\    MCU:           eFORTH windows
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************




forth definitions

\ true if lo <= n <= hi (endpoints included, signed arithmetic)
: between  ( n lo hi -- fl )
    1+ over - >r - r> u<
  ;

\ true and false not defined in eForth Windows
 0 constant FALSE
-1 constant TRUE

\ Copy the first (top) stack item below the second stack item. 
: TUCK ( x1 x2 -- x2 x1 x2 ) 
    SWAP OVER ;

\ : refill ( -- f )
\     false ;

\ : -rot ( a b c -- c a b )
\     rot rot ;
\

cr ." 6809/dict-extensions loaded "
