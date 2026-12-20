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

cr ." 6809/dict-extensions loaded "
