using ApiGateway.Models;

namespace ApiGateway.Endpoints;

public static class BuildCardFormatter
{
    public static string Format(BuildReportResponse report)
    {
        var result = report.IsSuccessful ? "СОБРАЛОСЬ" : "НЕ СОБРАЛОСЬ";

        var text = $"{report.Student}: {result} ({report.Status})\n";
        text += $"Сдача {report.SubmissionId}, {report.CreatedAtUtc}\n";

        foreach (var check in report.Checks)
        {
            var mark = check.Passed ? "[OK]" : "[FAIL]";
            text += $"  {mark} {check.Name}: {check.Message}\n";
        }

        return text;
    }

    public static string FormatSubmission(SubmissionReportsResponse response)
    {
        if (response.Reports.Count == 0)
        {
            return "Отчётов по этой сдаче пока нет.";
        }

        var text = "";

        foreach (var report in response.Reports)
        {
            text += Format(report) + "\n";
        }

        return text;
    }

    public static string FormatSummary(AssignmentReportsResponse summary)
    {
        var text = $"Задание {summary.AssignmentId}: всего {summary.TotalCount}, " +
                   $"собралось {summary.SucceededCount}, не собралось {summary.FailedCount}\n\n";

        foreach (var report in summary.Reports)
        {
            text += Format(report) + "\n";
        }

        return text;
    }
}
