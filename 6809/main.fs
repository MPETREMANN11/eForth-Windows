\ *********************************************************************
\ 6809 assembler
\    Filename:      main.fs
\    Date:          08 oct. 2024
\    Updated:       08 oct. 2024
\    File Version:  1.0
\    MCU:           eFORTH windows
\    Copyright:     Marc PETREMANN
\    Author:        Marc PETREMANN
\    GNU General Public License
\ *********************************************************************

DEFINED? --6809 [if] forget --6809  [then]
create --6809

\ stop compilation before end of included file
: [EOF] ( -- )
    #tib @ >in ! ;

\ extend KERNEL32
include ..\extensions\Kernel32-definitions.fs

include dumpTool.fs

\ extend FORTH vocabulary with common words usage
include dict-extension.fs

\ meta instructions
include meta.fs


\ 6809 assembler
include assembler.fs


include z79-conventions.fs

include Z79Fconstants.fs

\ test meta and assembler
include Z79FORTH.fs


cr ." 6809/main.fs loaded "
