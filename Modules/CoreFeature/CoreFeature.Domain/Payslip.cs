using HRMS.Core.Postgres.Common;

namespace CoreFeature.Domain
{
    public class Payslip : BaseEntity
    {
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public DateTime PayPeriodStart { get; set; }
        public DateTime PayPeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        public string? Currency { get; set; } = "USD"; // "USD" | "INR"
        public string? Country { get; set; } = "US"; // "US" | "IN"

        // Earnings
        public double BaseSalary { get; set; }
        public double Hra { get; set; } // India Specific
        public double Allowances { get; set; }

        // Deductions
        public double TaxDeductions { get; set; } // Income tax deduction
        public double ProvidentFund { get; set; } // India Specific
        public double SocialSecurity { get; set; } // US Specific
        public double Medicare { get; set; } // US Specific

        // Totals
        public double GrossSalary { get; set; }
        public double NetSalary { get; set; }
        public string? Status { get; set; } = "Paid"; // "Paid", "Pending"
    }
}
