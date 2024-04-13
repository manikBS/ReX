parser grammar EquationParser;

options
{
    tokenVocab=EquationLexer;
}

calc: expr+;

expr: left=expr op=(STAR|SLASH) right=expr             #MulDivExpr
    | left=expr op=(PLUS|MINUS) right=expr             #AddSubExpr
    | function                                         #Func
    | constant                                         #Const
    | REX_PH                                           #RexPholder
    | PAREN_OPEN expr PAREN_CLOSE                      #Paren
    | SQ_PAREN_OPEN variables SQ_PAREN_CLOSE           #Array;

function: op=FUNC PAREN_OPEN params=variables PAREN_CLOSE;
variables: variable (COMMA variable)*;
variable: expr;

constant: INT | DOUBLE | STRING;
