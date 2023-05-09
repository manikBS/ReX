using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Schema;
using Newtonsoft.Json.Utilities;
using JsonPath;

namespace Renderer.Logic.SpreadsheetML.Utils;

public class ExternalDataContext
{
    public ExternalDataContext(string json, )
    {
        string json = File.ReadAllText("example.json");
        JObject jObject = JObject.Parse(json);
        string jsonPath = "$.some.nested.field";
        JToken? token = jObject.SelectToken(jsonPath);
        Console.WriteLine(token);
    }
}