parser grammar EquationParser;

options
{
    tokenVocab=EquationLexer;
}

calc: expr+;

expr: left=expr op=('*'|'/') right=expr                #MulDivExpr
    | left=expr op=('+'|'-') right=expr                #AddSubExpr
    | function                                         #Func
    | constant                                         #Const
    | REX_PH                                           #RexPholder
    | PAREN_OPEN expr PAREN_CLOSE                      #Paren;

function: op=FUNC PAREN_OPEN params=variables PAREN_CLOSE;
variables: variable (COMMA variable)*;
variable: expr;

/*LEFT_BRACKET expressionList RIGHT_BRACKET 
        | expressionItem
        | function;
expressionList: expressionItem (COMMA expressionItem)*;

expressionItem: constant
              | REX_PH;*/

constant: INT | DOUBLE | STRING;
