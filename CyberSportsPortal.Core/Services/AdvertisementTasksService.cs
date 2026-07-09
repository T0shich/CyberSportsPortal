using CyberSportsPortal.Data.Model.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CyberSportsPortal.Core.Services;

public class AdvertisementTasksService
{
    public List<KeyValuePair<int, int>> GetProbabilities(List<AdvertisingCompanyView> companies)
    {
        var result = new List<KeyValuePair<int, int>>();
        if (companies == null || companies.Count == 0)
        {
            return result;
        }

        var currentYear = DateTime.UtcNow.Year;

        var companyIncomes = new Dictionary<int, decimal>();
        decimal totalIncome = 0;

        foreach (var company in companies)
        {
            decimal companyIncome = 0;
            if (company.PaymentInfo != null)
            {
                companyIncome = company.PaymentInfo
                    .Where(p => p.PaymentDate.Year == currentYear)
                    .Sum(p => p.PaymentSum);
            }
            companyIncomes[company.Id] = companyIncome;
            totalIncome += companyIncome;
        }

        foreach (var company in companies)
        {
            int probability = 1;

            if (totalIncome > 0)
            {
                decimal companyIncome = companyIncomes[company.Id];
                double percentage = (double)companyIncome / (double)totalIncome * 100.0;
                int calculatedProb = (int)Math.Floor(percentage);

                if (calculatedProb > 100)
                {
                    probability = 100;
                }
                else if (calculatedProb < 1)
                {
                    probability = 1;
                }
                else
                {
                    probability = calculatedProb;
                }
            }

            result.Add(new KeyValuePair<int, int>(company.Id, probability));
        }

        return result;
    }
}