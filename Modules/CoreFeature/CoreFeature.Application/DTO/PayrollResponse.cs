namespace CoreFeature.Application.DTO
{
    public class PayslipItem
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? FullName { get; set; }
        public DateTime PayPeriodStart { get; set; }
        public DateTime PayPeriodEnd { get; set; }
        public DateTime PayDate { get; set; }
        public string? Currency { get; set; }
        public string? Country { get; set; }
        
        public double BaseSalary { get; set; }
        public double Hra { get; set; }
        public double Allowances { get; set; }
        
        public double TaxDeductions { get; set; }
        public double ProvidentFund { get; set; }
        public double SocialSecurity { get; set; }
        public double Medicare { get; set; }
        
        public double GrossSalary { get; set; }
        public double NetSalary { get; set; }
        public string? Status { get; set; }
    }

    public class GetPayslipsResponse
    {
        public List<PayslipItem> Payslips { get; set; } = new();
    }

    public class CreatePayslipResponse
    {
        public string? PayslipId { get; set; }
        public double NetSalary { get; set; }
        public bool Success { get; set; }
    }
}
