namespace PatpediApp.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string PageNumber { get; set; } = "";     
        public int SchoolId { get; set; }
        public string SchoolName { get; set; } = "";
        public string Designation { get; set; } = "";    
        public string Address { get; set; } = "";        
        public string ContactNumber { get; set; } = "";  
        public string JoinDate { get; set; } = "";
        public bool IsActive { get; set; } = true;

        // Financials Separated
        public decimal MonthlyContribution { get; set; } = 1000m; // मासिक वर्गणी दर (Rate)
        public decimal TotalContribution { get; set; } = 0m;      // एकूण जमा वर्गणी (Historical Total)
        public decimal ShareBalance { get; set; } = 500m;         // भाग रक्कम (Shares)
        
        // Computed
        public int ShareCount => (int)(ShareBalance / 500);
        public string StatusBadge => IsActive ? "Active" : "Inactive";
        public string ContributionDisplay => "₹" + MonthlyContribution.ToString("N0") + "/mo";
    }
}