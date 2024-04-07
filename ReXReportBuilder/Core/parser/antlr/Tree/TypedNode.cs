namespace ReXReportBuilder.Core.parser.antlr.Tree;

public class TypedNode
{
    private Type _nodeType;
    private object _nodeValue;

    public TypedNode(Type nodeType, object nodeValue)
    {
        _nodeType = nodeType;
        _nodeValue = nodeValue;
    }

    public Type NodeType
    {
        get => _nodeType;
        set => _nodeType = value ?? throw new ArgumentNullException(nameof(value));
    }

    public object NodeValue
    {
        get => _nodeValue;
        set => _nodeValue = value ?? throw new ArgumentNullException(nameof(value));
    }
}