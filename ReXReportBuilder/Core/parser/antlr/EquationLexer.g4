lexer grammar EquationLexer;

PLUS: '+';
MINUS: '-';
STAR: '*';
SLASH: '/';

PAREN_OPEN: '(';
PAREN_CLOSE: ')';

FUNC: [A-Z]+;

INT: ('-')?[0-9]+;
DOUBLE: ('-')?[0-9]+'.'[0-9]+;
STRING: [a-zA-Z] ([a-zA-Z0-9-_])*;

LEFT_BRACKET: '[';
RIGHT_BRACKET: ']';
COMMA: ',';
REX_PH: '$'(('.'[a-zA-Z0-9_-]+)|('['['"][a-zA-Z0-9_-]+['"]']')|('['[0-9*]+']'))+;

WS: [\t\n\r]->skip;