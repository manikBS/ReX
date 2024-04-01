parser grammar EquationParser;

options
{
    tokenVocab=EquationLexer;
}

calc: expr+;

expr
    : expr ('*'|'/') expr
    | expr ('+'|'-') expr
    | constant
    | expression
    | '(' expr ')'
    ;

expression: FUNC PAREN_OPEN leftBracket expressionList rightBracket PAREN_CLOSE;

expressionList: expressionItem (COMMA expressionItem)*;

expressionItem: constant
              | REX_PH
              ;

leftBracket: LEFT_BRACKET;
rightBracket: RIGHT_BRACKET;

constant: INT | DOUBLE;
