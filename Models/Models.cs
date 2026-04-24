namespace PatpediApp.Models
{
    public class School
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Location { get; set; } = "";
        public string PrincipleName { get; set; } = "";
        public string ContactNumber { get; set; } = "";
    }

    public class Loan
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = "";
        public string SchoolName { get; set; } = "";
        public decimal Amount { get; set; }
        public decimal RatePA { get; set; }
        public int Tenure { get; set; }
        public int StartMonth { get; set; }
        public int StartYear { get; set; }
        public string Status { get; set; } = "active";
        public string LoanType { get; set; } = "७०% वर्गणी कर्ज";

        // Computed
        public decimal MonthlyEMI => LoanHelper.CalcEMI(Amount, RatePA, Tenure);
        public decimal Outstanding { get; set; }
        public int InstallmentsPaid { get; set; }
        public string StartLabel => $"{LoanHelper.MonthShort(StartMonth)} {StartYear}";
        public string ProgressLabel => $"{InstallmentsPaid}/{Tenure} paid";
    }

    public class ShareTransaction
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = "";
        public string SchoolName { get; set; } = "";
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal Amount { get; set; }
        public string PaidDate { get; set; } = "";
        public string MonthLabel => $"{LoanHelper.MonthShort(Month)} {Year}";
    }

    public class Expense
    {
        public int Id { get; set; }
        public string Date { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Amount { get; set; }
        public string Category { get; set; } = "Office";
    }

    // ── LOAN REPAYMENT ─────────────────────────────────────────────
    public class LoanRepayment
    {
        public int Id { get; set; }
        public int LoanId { get; set; }
        public int InstallmentNo { get; set; }
        public string PaidDate { get; set; } = "";
        public decimal AmountPaid { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public string Remarks { get; set; } = "";
    }

    // ── EMI ROW (enhanced with repayment info) ────────────────────
    public class EMIRow
    {
        public int Installment { get; set; }
        public string MonthLabel { get; set; } = "";
        public decimal EMI { get; set; }
        public decimal Principal { get; set; }
        public decimal Interest { get; set; }
        public decimal Balance { get; set; }

        // Repayment tracking
        public bool IsPaid { get; set; }
        public string PaidDate { get; set; } = "";
        public decimal AmountPaid { get; set; }
        public int RepaymentId { get; set; } // 0 = not recorded
        public bool IsRecorded => RepaymentId > 0;

        // Display helpers
        public string StatusLabel => IsRecorded ? $"✓ Paid {PaidDate}" : (IsPaid ? "Due" : "Upcoming");
        public string StatusColor => IsRecorded ? "#166534" : (IsPaid ? "#991B1B" : "#64748B");
        public string StatusBg    => IsRecorded ? "#F0FDF4" : (IsPaid ? "#FEF2F2" : "#F8FAFC");
    }

    public static class LoanHelper
    {
        private static readonly string[] Months =
            { "Jan","Feb","Mar","Apr","May","Jun","Jul","Aug","Sep","Oct","Nov","Dec" };
        private static readonly string[] MonthsFull =
            { "January","February","March","April","May","June","July","August",
              "September","October","November","December" };

        public static string MonthShort(int m) => Months[m - 1];
        public static string MonthFull(int m)  => MonthsFull[m - 1];

        public static decimal CalcEMI(decimal principal, decimal ratePA, int tenure)
        {
            if (tenure <= 0 || principal <= 0) return 0;
            double r = (double)(ratePA / 12 / 100);
            if (r == 0) return principal / tenure;
            double pow = Math.Pow(1 + r, tenure);
            return Math.Round((decimal)(principal * (decimal)(r * pow / (pow - 1))), 0);
        }

        public static List<EMIRow> BuildSchedule(Loan loan,
            List<LoanRepayment>? repayments = null)
        {
            var rows = new List<EMIRow>();
            decimal emi = CalcEMI(loan.Amount, loan.RatePA, loan.Tenure);
            double r = (double)(loan.RatePA / 12 / 100);
            decimal bal = loan.Amount;
            var today = DateTime.Today;

            for (int i = 0; i < loan.Tenure; i++)
            {
                decimal interest  = Math.Round(bal * (decimal)r, 0);
                decimal principal = emi - interest;
                int m = (loan.StartMonth - 1 + i) % 12 + 1;
                int y = loan.StartYear + (loan.StartMonth - 1 + i) / 12;
                bool isDue = y < today.Year || (y == today.Year && m <= today.Month);
                decimal newBal = Math.Max(0, bal - principal);

                // Check if this installment has a recorded repayment
                var rep = repayments?.FirstOrDefault(rp => rp.InstallmentNo == i + 1);

                rows.Add(new EMIRow
                {
                    Installment  = i + 1,
                    MonthLabel   = $"{MonthShort(m)} {y}",
                    EMI          = emi,
                    Principal    = Math.Round(principal, 0),
                    Interest     = interest,
                    Balance      = Math.Round(newBal, 0),
                    IsPaid       = isDue,
                    RepaymentId  = rep?.Id ?? 0,
                    PaidDate     = rep?.PaidDate ?? "",
                    AmountPaid   = rep?.AmountPaid ?? 0,
                });
                bal = newBal;
            }
            return rows;
        }

        public static decimal GetOutstanding(Loan loan, int atM, int atY)
        {
            if (loan.Status == "closed") return 0;
            var sched = BuildSchedule(loan);
            return sched.Where(r =>
            {
                var parts = r.MonthLabel.Split(' ');
                int rm = Array.IndexOf(Months, parts[0]) + 1;
                int ry = int.Parse(parts[1]);
                return !(ry < atY || (ry == atY && rm <= atM));
            }).Sum(r => r.Principal);
        }

        public static bool BeforeOrAt(int m, int y, int atM, int atY)
            => y < atY || (y == atY && m <= atM);
    }
}
