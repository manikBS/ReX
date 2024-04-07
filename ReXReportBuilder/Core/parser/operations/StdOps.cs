using System.Data;
using ReXReportBuilder.Core.parser.antlr.Tree;

namespace ReXReportBuilder.Core.parser.operations;

public class StdOps: IStdOps
{
    public static TypedNode Plus(TypedNode left, TypedNode right)
    {
        if (left.NodeType == typeof(string) && right.NodeType == typeof(string))
        {
            throw new NotSupportedException("String Not Supported for Plus Operation");
        }
        if (left.NodeType == typeof(int) && right.NodeType == typeof(int))
        {
            return new TypedNode(typeof(int), (int)left.NodeValue + (int)right.NodeValue);
        }
        return new TypedNode(typeof(double), Convert.ToDouble(left.NodeValue) + Convert.ToDouble(right.NodeValue));
    }
    
    public static TypedNode Mul(TypedNode left, TypedNode right)
    {
        if (left.NodeType == typeof(string) && right.NodeType == typeof(string))
        {
            throw new NotSupportedException("String Not Supported for Plus Operation");
        }
        if (left.NodeType == typeof(int) && right.NodeType == typeof(int))
        {
            return new TypedNode(typeof(int), (int)left.NodeValue * (int)right.NodeValue);
        }
        return new TypedNode(typeof(double), Convert.ToDouble(left.NodeValue) * Convert.ToDouble(right.NodeValue));
    }
    
    public static TypedNode Div(TypedNode left, TypedNode right)
    {
        if (left.NodeType == typeof(string) && right.NodeType == typeof(string))
        {
            throw new NotSupportedException("String Not Supported for Plus Operation");
        }
        if (left.NodeType == typeof(int) && right.NodeType == typeof(int))
        {
            return new TypedNode(typeof(int), (int)left.NodeValue / (int)right.NodeValue);
        }
        return new TypedNode(typeof(double), Convert.ToDouble(left.NodeValue) / Convert.ToDouble(right.NodeValue));
    }

    public static TypedNode Sum(IEnumerable<TypedNode> typedNodes)
    {
        var sum = 0.0;
        foreach (var tn in typedNodes)
        {
            if (tn.NodeType == typeof(List<int>))
            {
                sum += ((List<int>)tn.NodeValue).Sum();
            }
            else if (tn.NodeType == typeof(List<double>))
            {
                sum += ((List<double>)tn.NodeValue).Sum();
            }
            else if (tn.NodeType == typeof(int) || tn.NodeType == typeof(double))
            {
                sum += Convert.ToDouble(tn.NodeValue);
            }
            else
            {
                throw new NotSupportedException();
            }
        }
        return new TypedNode(typeof(double), sum);
    }
}