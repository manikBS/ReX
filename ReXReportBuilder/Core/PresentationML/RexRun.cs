using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.IdentityModel.Tokens;

namespace ReXReportBuilder.Core.PresentationML;

public class RexRun : Run
{
    private Run RefRun { get; set; }
    private List<string> Values { get; set; }

    public RexRun(Run run, List<string> values)
    {
        RefRun = run;
        Values = values;
    }

    public Run GenerateOoxmlFlatRun()
    {
        var run = (Run)RefRun.CloneNode(true);
        run.Text = new Text(string.Join(", ", Values));
        return run;
    }
    
    public Run GenerateOoxmlRun(int i)
    {
        var run = (Run)RefRun.CloneNode(true);
        if(i<Values.Count)
            run.Text = new Text(Values[i]);
        else
        {
            run.Text = Values.Count == 1 ? new Text(Values[0]) : new Text("NA");
        }
        return run;
    }

    public static int GetMaxRows(IEnumerable<RexRun> rexRuns)
    {
        return rexRuns.IsNullOrEmpty() ? 0 : rexRuns.Max(run => run.Values.Count);
    }
}