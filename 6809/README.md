<h1>Forth meta-compiler for Z79FORTH target</h1>
<p>Please find attached the work on developing a meta-compiler that uses <b>eForth Windows</b> to generate binary code for <b>Z79FORTH</b>.</p>

<h3>Progress status</h3>
<ul>
    <li><b>December 22, 2026</b> 
      <ul>
        <li>adding equ in meta.fs</li>
        <li>debugging and managing forward references</li>
        <li>add 79Fconstants.fs file</li>
      </ul>
    </li>
  <li><b>December 21, 2026</b> 
    <ul>
      <li>modifying certain words in meta and assembling</li>
      <li>writing a file test for meta-compilation: Z79FORTH.ls</li>
    </ul>
  <li><b>December 20, 2026</b> 
  <ul>
    <li>Complete debugging of meta.fs and assembler.fs, which relied on definitions inherited from an F83 version written nearly 40 years ago (1986)</li>
    <li>6809 assembler, extended with 6309 instructions, currently undergoing testing (assembler-tests.fs file)</li>
  </ul>
  </li>
</ul>
