lexer grammar EquationLexer;

PLUS: '+';
MINUS: '-';
STAR: '*';
SLASH: '/' | '%2F';

PAREN_OPEN: '(';
PAREN_CLOSE: ')';
SQ_PAREN_OPEN: '[';
SQ_PAREN_CLOSE: ']';

FUNC: [A-Z]+;

INT: ('-')?[0-9]+;
DOUBLE: ('-')?[0-9]+'.'[0-9]+;
STRING: '"'.*?'"';

COMMA: ',';
REX_PH: '$'(('.'[a-zA-Z0-9_-]+)|('['['"][a-zA-Z0-9_-]+['"]']')|('['[0-9*]+']'))+;

WS: [ \t\n\r]+->skip;