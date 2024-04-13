using System.Collections;
using ReXReportBuilder.Core.parser.operations;

namespace ReXReportBuilder.Core.parser.antlr.Tree;

public class TypedNode
{
    public Type DType{ get; set; }
    public List<object> Values { get; set; }
    public bool IsSingleValued { get; set; }
    public TypedNode(Type nodeType, List<object> nodeValues)
    {
        DType = nodeType;
        Values = nodeValues;
        IsSingleValued = nodeValues.Count==1;
    }

    public TypedNode Plus(TypedNode node)
    {
        if (DType == typeof(string))
        {
            return new TypedNode(typeof(string), Values.Zip(node.Values, (x, y) => (object)(x + y.ToString())).ToList());
        }
        if (DType == typeof(double))
        {
            return new TypedNode(typeof(double), this.ToDouble().Zip(node.ToDouble(), (x, y) => (object)(x + y)).ToList());
        }
        return new TypedNode(typeof(double), this.ToInt32().Zip(node.ToInt32(), (x, y) => (object)(x + y)).ToList());
    }
    
    public TypedNode Mul(TypedNode node)
    {
        if (DType == typeof(string))
        {
            throw new NotSupportedException("String Not Supported for Multiply Operation");
        }
        if (DType == typeof(double))
        {
            return new TypedNode(typeof(double), this.ToDouble().Zip(node.ToDouble(), (x, y) => (object)(x * y)).ToList());
        }
        return new TypedNode(typeof(double), this.ToInt32().Zip(node.ToInt32(), (x, y) => (object)(x * y)).ToList());
    }
    
    public TypedNode Div(TypedNode node)
    {
        if (DType == typeof(string))
        {
            throw new NotSupportedException("String Not Supported for Division Operation");
        }
        if (DType == typeof(double))
        {
            return new TypedNode(typeof(double), this.ToDouble().Zip(node.ToDouble(), (x, y) => (object)(x / y)).ToList());
        }
        return new TypedNode(typeof(double), this.ToInt32().Zip(node.ToInt32(), (x, y) => (object)(x / y)).ToList());
    }
    
    public List<object> ToType(Type type)
    {
        if (type == typeof(string))
            return ToStringList().Cast<object>().ToList();
        
        return type == typeof(double) 
            ? ToDouble().Cast<object>().ToList() 
            : ToInt32().Cast<object>().ToList();
    }
    
    public List<int> ToInt32()
    {
        return Values.Select(Convert.ToInt32).ToList();
    }
    
    public List<short> ToInt16()
    {
        return Values.Select(Convert.ToInt16).ToList();
    }
    
    public List<long> ToInt64()
    {
        return Values.Select(Convert.ToInt64).ToList();
    }
    
    public List<string> ToStringList()
    {
        return Values.Select(Convert.ToString).ToList()!;
    }
    
    public List<double> ToDouble()
    {
        return Values.Select(Convert.ToDouble).ToList();
    }
    
    public List<decimal> ToDecimal()
    {
        return Values.Select(Convert.ToDecimal).ToList();
    }
    
    public List<float> ToFloat()
    {
        return Values.Select(Convert.ToSingle).ToList();
    }
}