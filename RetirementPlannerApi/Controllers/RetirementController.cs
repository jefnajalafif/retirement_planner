using Microsoft.AspNetCore.Mvc;
using RetirementPlannerApi.Models;

namespace RetirementPlannerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RetirementController : ControllerBase
{
    [HttpPost("calculate")]
    public ActionResult<RetirementResponse> Calculate([FromBody] RetirementRequest request)
    {
        // Validate input
        if (request.CurrentAge <= 0 || request.RetirementAge <= request.CurrentAge)
        {
            return BadRequest(new RetirementResponse 
            { 
                Message = "Invalid age values. Retirement age must be greater than current age." 
            });
        }

        if (request.AnnualReturnRate < 0 || request.AnnualReturnRate > 1)
        {
            return BadRequest(new RetirementResponse 
            { 
                Message = "Annual return rate must be between 0 and 1 (0% to 100%)." 
            });
        }

        // Calculate years to retirement
        int yearsToRetirement = request.RetirementAge - request.CurrentAge;

        // Calculate projected savings using compound interest formula
        decimal monthlyRate = request.AnnualReturnRate / 12;
        int totalMonths = yearsToRetirement * 12;

        // Future value of current savings
        decimal futureValueCurrentSavings = request.CurrentSavings * 
            (decimal)Math.Pow((double)(1 + monthlyRate), totalMonths);

        // Future value of monthly contributions (annuity formula)
        decimal futureValueContributions = 0;
        if (monthlyRate > 0)
        {
            futureValueContributions = request.MonthlyContribution * 
                ((decimal)Math.Pow((double)(1 + monthlyRate), totalMonths) - 1) / monthlyRate;
        }
        else
        {
            futureValueContributions = request.MonthlyContribution * totalMonths;
        }

        decimal projectedSavings = futureValueCurrentSavings + futureValueContributions;

        // Calculate monthly income at retirement (assuming 4% withdrawal rule)
        // Annual withdrawal = 4% of total savings
        // Monthly income = Annual withdrawal / 12
        decimal annualWithdrawal = projectedSavings * 0.04m;
        decimal monthlyIncomeAtRetirement = annualWithdrawal / 12;

        // Determine if on track (comparing to desired income)
        bool isOnTrack = monthlyIncomeAtRetirement >= request.DesiredRetirementIncome;
        
        string message = isOnTrack 
            ? "Great news! You're on track to meet your retirement goals." 
            : $"Warning! You may need to save more. You're ${request.DesiredRetirementIncome - monthlyIncomeAtRetirement:F2} short of your desired monthly income.";

        var response = new RetirementResponse
        {
            YearsToRetirement = yearsToRetirement,
            ProjectedSavings = Math.Round(projectedSavings, 2),
            MonthlyIncomeAtRetirement = Math.Round(monthlyIncomeAtRetirement, 2),
            IsOnTrack = isOnTrack,
            Message = message
        };

        return Ok(response);
    }
}
