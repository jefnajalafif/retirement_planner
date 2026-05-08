namespace RetirementPlannerApi.Models;

public class RetirementRequest
{
    public int CurrentAge { get; set; }
    public int RetirementAge { get; set; }
    public decimal CurrentSavings { get; set; }
    public decimal MonthlyContribution { get; set; }
    public decimal AnnualReturnRate { get; set; }
    public decimal DesiredRetirementIncome { get; set; }
}

public class RetirementResponse
{
    public int YearsToRetirement { get; set; }
    public decimal ProjectedSavings { get; set; }
    public decimal MonthlyIncomeAtRetirement { get; set; }
    public bool IsOnTrack { get; set; }
    public string Message { get; set; } = string.Empty;
}
