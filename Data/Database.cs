using Microsoft.Data.Sqlite;
using PatpediApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PatpediApp.Data
{
    public class Database
    {
        private readonly string _connStr;

        public Database(string dbPath)
        {
            _connStr = $"Data Source={dbPath}";
            CreateTables();
        }

        private SqliteConnection Open() { var c = new SqliteConnection(_connStr); c.Open(); return c; }

        private List<string> GetTableColumns(SqliteConnection db, string tableName)
        {
            var cols = new List<string>();
            using var cmd = new SqliteCommand($"PRAGMA table_info({tableName})", db);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) cols.Add(reader["name"]?.ToString() ?? "");
            return cols;
        }

        private void CreateTables()
        {
            using var db = Open();
            db.ExecuteNonQuery(@"
                CREATE TABLE IF NOT EXISTS Schools (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Location TEXT NOT NULL DEFAULT '',
                    PrincipleName TEXT NOT NULL DEFAULT '',
                    ContactNumber TEXT NOT NULL DEFAULT ''
                );
                CREATE TABLE IF NOT EXISTS Members (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    PageNumber TEXT DEFAULT '',
                    SchoolId INTEGER NOT NULL,
                    Designation TEXT DEFAULT '',
                    Address TEXT DEFAULT '',
                    ContactNumber TEXT DEFAULT '',
                    JoinDate TEXT NOT NULL,
                    IsActive INTEGER NOT NULL DEFAULT 1,
                    MonthlyContribution REAL NOT NULL DEFAULT 0,
                    TotalContribution REAL NOT NULL DEFAULT 0,
                    ShareBalance REAL NOT NULL DEFAULT 500,
                    FOREIGN KEY(SchoolId) REFERENCES Schools(Id)
                );
                CREATE TABLE IF NOT EXISTS Loans (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MemberId INTEGER NOT NULL,
                    Amount REAL NOT NULL,
                    RatePA REAL NOT NULL DEFAULT 9,
                    Tenure INTEGER NOT NULL,
                    StartMonth INTEGER NOT NULL,
                    StartYear INTEGER NOT NULL,
                    Status TEXT NOT NULL DEFAULT 'active',
                    LoanType TEXT NOT NULL DEFAULT 'जामीनकी कर्ज',
                    FOREIGN KEY(MemberId) REFERENCES Members(Id)
                );
                CREATE TABLE IF NOT EXISTS ShareTransactions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MemberId INTEGER NOT NULL,
                    Month INTEGER NOT NULL,
                    Year INTEGER NOT NULL,
                    Amount REAL NOT NULL DEFAULT 1000,
                    PaidDate TEXT NOT NULL,
                    FOREIGN KEY(MemberId) REFERENCES Members(Id)
                );
                CREATE TABLE IF NOT EXISTS Expenses (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date TEXT NOT NULL,
                    Description TEXT NOT NULL,
                    Amount REAL NOT NULL,
                    Category TEXT NOT NULL DEFAULT 'Office'
                );
                CREATE TABLE IF NOT EXISTS LoanRepayments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    LoanId INTEGER NOT NULL,
                    InstallmentNo INTEGER NOT NULL,
                    PaidDate TEXT NOT NULL,
                    AmountPaid REAL NOT NULL,
                    PrincipalPaid REAL NOT NULL,
                    InterestPaid REAL NOT NULL,
                    Remarks TEXT NOT NULL DEFAULT '',
                    FOREIGN KEY(LoanId) REFERENCES Loans(Id),
                    UNIQUE(LoanId, InstallmentNo)
                );
            ");

            var memCols = GetTableColumns(db, "Members");
            if (!memCols.Contains("PageNumber")) db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN PageNumber TEXT DEFAULT ''");
            if (!memCols.Contains("Designation")) db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN Designation TEXT DEFAULT ''");
            if (!memCols.Contains("Address")) db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN Address TEXT DEFAULT ''");
            if (!memCols.Contains("ContactNumber")) db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN ContactNumber TEXT DEFAULT ''");
            
            if (!memCols.Contains("MonthlyContribution"))
            {
                db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN MonthlyContribution REAL NOT NULL DEFAULT 0");
                if (memCols.Contains("ShareAmount")) db.ExecuteNonQuery("UPDATE Members SET MonthlyContribution = ShareAmount");
            }
            if (!memCols.Contains("TotalContribution")) db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN TotalContribution REAL NOT NULL DEFAULT 0");
            if (!memCols.Contains("ShareBalance"))
            {
                db.ExecuteNonQuery("ALTER TABLE Members ADD COLUMN ShareBalance REAL NOT NULL DEFAULT 500");
                if (memCols.Contains("OpeningBalance")) db.ExecuteNonQuery("UPDATE Members SET ShareBalance = 500 + OpeningBalance");
            }

            try { db.ExecuteNonQuery("ALTER TABLE Schools ADD COLUMN Location TEXT NOT NULL DEFAULT ''"); } catch { }
            try { db.ExecuteNonQuery("ALTER TABLE Schools ADD COLUMN PrincipleName TEXT NOT NULL DEFAULT ''"); } catch { }
            try { db.ExecuteNonQuery("ALTER TABLE Schools ADD COLUMN ContactNumber TEXT NOT NULL DEFAULT ''"); } catch { }
            try { db.ExecuteNonQuery("ALTER TABLE Loans ADD COLUMN LoanType TEXT NOT NULL DEFAULT 'जामीनकी कर्ज'"); } catch { }
        }

        public List<School> GetSchools()
        {
            using var db = Open();
            using var cmd = new SqliteCommand("SELECT Id,Name,Location,PrincipleName,ContactNumber FROM Schools ORDER BY Id", db);
            using var r = cmd.ExecuteReader();
            var list = new List<School>();
            while (r.Read())
                list.Add(new School
                {
                    Id = r.GetInt32(0),
                    Name = r.IsDBNull(1) ? "" : r.GetString(1),
                    Location = r.IsDBNull(2) ? "" : r.GetString(2),
                    PrincipleName = r.IsDBNull(3) ? "" : r.GetString(3),
                    ContactNumber = r.IsDBNull(4) ? "" : r.GetString(4)
                });
            return list;
        }

        public int AddSchool(string name, string location, string principleName, string contactNumber)
        {
            using var db = Open();
            using var cmd = new SqliteCommand("INSERT INTO Schools(Name,Location,PrincipleName,ContactNumber) VALUES(@n,@l,@p,@c)", db);
            cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@l", location);
            cmd.Parameters.AddWithValue("@p", principleName); cmd.Parameters.AddWithValue("@c", contactNumber);
            cmd.ExecuteNonQuery();
            return (int)Convert.ToInt64(db.ExecuteScalar("SELECT last_insert_rowid()") ?? 0L);
        }

        public void UpdateSchool(int id, string name, string location, string principleName, string contactNumber)
        {
            using var db = Open();
            using var cmd = new SqliteCommand("UPDATE Schools SET Name=@n, Location=@l, PrincipleName=@p, ContactNumber=@c WHERE Id=@id", db);
            cmd.Parameters.AddWithValue("@id", id); cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@l", location); cmd.Parameters.AddWithValue("@p", principleName);
            cmd.Parameters.AddWithValue("@c", contactNumber);
            cmd.ExecuteNonQuery();
        }

        public (bool canDelete, int memberCount) CanDeleteSchool(int id)
        {
            using var db = Open();
            long count = Convert.ToInt64(db.ExecuteScalar($"SELECT COUNT(*) FROM Members WHERE SchoolId={id}") ?? 0L);
            return (count == 0, (int)count);
        }

        public void DeleteSchool(int id)
        {
            using var db = Open();
            db.ExecuteNonQuery($"DELETE FROM Schools WHERE Id={id}");
        }

        public List<Member> GetMembers()
        {
            using var db = Open();
            const string sql = @"
                SELECT m.Id, m.Name, m.PageNumber, m.SchoolId, s.Name, m.Designation, 
                       m.Address, m.ContactNumber, m.JoinDate, m.IsActive, 
                       m.MonthlyContribution, m.ShareBalance, m.TotalContribution
                FROM Members m JOIN Schools s ON s.Id=m.SchoolId
                ORDER BY m.Id";
            using var cmd = new SqliteCommand(sql, db);
            using var r = cmd.ExecuteReader();
            var list = new List<Member>();
            while (r.Read())
            {
                list.Add(new Member
                {
                    Id = r.GetInt32(0), Name = r.GetString(1),
                    PageNumber = r.IsDBNull(2) ? "" : r.GetString(2),
                    SchoolId = r.GetInt32(3), SchoolName = r.GetString(4),
                    Designation = r.IsDBNull(5) ? "" : r.GetString(5),
                    Address = r.IsDBNull(6) ? "" : r.GetString(6),
                    ContactNumber = r.IsDBNull(7) ? "" : r.GetString(7),
                    JoinDate = r.GetString(8), IsActive = r.GetInt32(9) == 1,
                    MonthlyContribution = (decimal)r.GetDouble(10),
                    ShareBalance = (decimal)r.GetDouble(11),
                    TotalContribution = (decimal)r.GetDouble(12)
                });
            }
            return list;
        }

        public int AddMember(string name, string pageNo, int schoolId, string job, string addr, string contact, string joinDate, decimal monthlyContri, decimal shareBalance, decimal totalContri)
        {
            using var db = Open();
            using var cmd = new SqliteCommand(@"INSERT INTO Members(Name, PageNumber, SchoolId, Designation, Address, ContactNumber, JoinDate, IsActive, MonthlyContribution, ShareBalance, TotalContribution) 
                                                VALUES(@n, @p, @sid, @des, @add, @con, @jd, 1, @mc, @sb, @tc)", db);
            cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@p", pageNo ?? "");
            cmd.Parameters.AddWithValue("@sid", schoolId); cmd.Parameters.AddWithValue("@des", job ?? "");
            cmd.Parameters.AddWithValue("@add", addr ?? ""); cmd.Parameters.AddWithValue("@con", contact ?? "");
            cmd.Parameters.AddWithValue("@jd", joinDate); cmd.Parameters.AddWithValue("@mc", monthlyContri);
            cmd.Parameters.AddWithValue("@sb", shareBalance); cmd.Parameters.AddWithValue("@tc", totalContri);
            cmd.ExecuteNonQuery();
            return (int)Convert.ToInt64(db.ExecuteScalar("SELECT last_insert_rowid()") ?? 0L);
        }

        public void UpdateMember(int id, string name, string pageNo, int schoolId, string job, string addr, string contact, string joinDate, decimal monthlyContri, decimal shareBalance, decimal totalContri)
        {
            using var db = Open();
            using var cmd = new SqliteCommand(@"UPDATE Members SET Name=@n, PageNumber=@p, SchoolId=@sid, Designation=@des, Address=@add, ContactNumber=@con, JoinDate=@jd, MonthlyContribution=@mc, ShareBalance=@sb, TotalContribution=@tc WHERE Id=@id", db);
            cmd.Parameters.AddWithValue("@id", id); cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@p", pageNo ?? ""); cmd.Parameters.AddWithValue("@sid", schoolId);
            cmd.Parameters.AddWithValue("@des", job ?? ""); cmd.Parameters.AddWithValue("@add", addr ?? "");
            cmd.Parameters.AddWithValue("@con", contact ?? ""); cmd.Parameters.AddWithValue("@jd", joinDate);
            cmd.Parameters.AddWithValue("@mc", monthlyContri); cmd.Parameters.AddWithValue("@sb", shareBalance);
            cmd.Parameters.AddWithValue("@tc", totalContri);
            cmd.ExecuteNonQuery();
        }

        public void ToggleMemberActive(int id, bool active)
        {
            using var db = Open();
            db.ExecuteNonQuery($"UPDATE Members SET IsActive={(active ? 1 : 0)} WHERE Id={id}");
        }

        public (bool canDelete, string reason) CanDeleteMember(int id)
        {
            using var db = Open();
            long activeLoans = Convert.ToInt64(db.ExecuteScalar($"SELECT COUNT(*) FROM Loans WHERE MemberId={id} AND Status='active'") ?? 0L);
            if (activeLoans > 0)
                return (false, $"Member has {activeLoans} active loan(s). Close all loans first before deleting.");
            return (true, "");
        }

        public void DeleteMember(int id)
        {
            using var db = Open();
            using var tx = db.BeginTransaction();
            db.ExecuteNonQuery($"DELETE FROM LoanRepayments WHERE LoanId IN (SELECT Id FROM Loans WHERE MemberId={id})", tx);
            db.ExecuteNonQuery($"DELETE FROM ShareTransactions WHERE MemberId={id}", tx);
            db.ExecuteNonQuery($"DELETE FROM Loans WHERE MemberId={id}", tx);
            db.ExecuteNonQuery($"DELETE FROM Members WHERE Id={id}", tx);
            tx.Commit();
        }

        public List<Loan> GetLoans()
        {
            using var db = Open();
            const string sql = @"
                SELECT l.Id, l.MemberId, m.Name, s.Name,
                       l.Amount, l.RatePA, l.Tenure, l.StartMonth, l.StartYear, l.Status,
                       (SELECT COUNT(*) FROM LoanRepayments WHERE LoanId=l.Id) AS InstPaid,
                       l.LoanType
                FROM Loans l
                JOIN Members m ON m.Id=l.MemberId
                JOIN Schools s ON s.Id=m.SchoolId
                ORDER BY l.Id";
            using var cmd = new SqliteCommand(sql, db);
            using var r = cmd.ExecuteReader();
            var list = new List<Loan>();
            while (r.Read())
            {
                var loan = new Loan
                {
                    Id = r.GetInt32(0), MemberId = r.GetInt32(1), MemberName = r.GetString(2),
                    SchoolName = r.GetString(3), Amount = (decimal)r.GetDouble(4),
                    RatePA = (decimal)r.GetDouble(5), Tenure = r.GetInt32(6),
                    StartMonth = r.GetInt32(7), StartYear = r.GetInt32(8), Status = r.GetString(9),
                    InstallmentsPaid = (int)Convert.ToInt64(r.GetValue(10) ?? 0L),
                    LoanType = r.IsDBNull(11) ? "जामीनकी कर्ज" : r.GetString(11)
                };
                loan.Outstanding = LoanHelper.GetOutstanding(loan, DateTime.Today.Month, DateTime.Today.Year);
                list.Add(loan);
            }
            return list;
        }

        // FIX FOR TRANSACTION CRASH
        public int AddLoan(int memberId, decimal amount, decimal ratePA, int tenure,
            int startMonth, int startYear, string loanType = "जामीनकी कर्ज")
        {
            using var db = Open();
            using var tx = db.BeginTransaction();
            try
            {
                db.ExecuteNonQuery($"INSERT INTO Loans(MemberId,Amount,RatePA,Tenure,StartMonth,StartYear,Status,LoanType) VALUES({memberId},{amount},{ratePA},{tenure},{startMonth},{startYear},'active','{loanType.Replace("'","''")}')", tx);
                
                // Passed 'tx' here so it works correctly
                int newLoanId = (int)Convert.ToInt64(db.ExecuteScalar("SELECT last_insert_rowid()", tx) ?? 0L);

                if (!string.IsNullOrEmpty(loanType) && loanType.Contains("जामीनकी"))
                {
                    decimal shareDeduction = amount * 0.10m;
                    db.ExecuteNonQuery($"UPDATE Members SET ShareBalance = ShareBalance + {shareDeduction} WHERE Id={memberId}", tx);
                }

                tx.Commit();
                return newLoanId;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void CloseLoan(int id)
        {
            using var db = Open();
            db.ExecuteNonQuery($"UPDATE Loans SET Status='closed' WHERE Id={id}");
        }

        public List<ShareTransaction> GetShareTransactions()
        {
            using var db = Open();
            const string sql = @"
                SELECT t.Id, t.MemberId, m.Name, s.Name, t.Month, t.Year, t.Amount, t.PaidDate
                FROM ShareTransactions t
                JOIN Members m ON m.Id=t.MemberId
                JOIN Schools s ON s.Id=m.SchoolId
                ORDER BY t.Year, t.Month, t.MemberId";
            using var cmd = new SqliteCommand(sql, db);
            using var r = cmd.ExecuteReader();
            var list = new List<ShareTransaction>();
            while (r.Read())
                list.Add(new ShareTransaction
                {
                    Id = r.GetInt32(0), MemberId = r.GetInt32(1), MemberName = r.GetString(2),
                    SchoolName = r.GetString(3), Month = r.GetInt32(4), Year = r.GetInt32(5),
                    Amount = Convert.ToDecimal(r.GetValue(6)), PaidDate = r.GetString(7)
                });
            return list;
        }

        public HashSet<int> GetPaidMemberIds(int month, int year)
        {
            using var db = Open();
            using var cmd = new SqliteCommand($"SELECT MemberId FROM ShareTransactions WHERE Month={month} AND Year={year}", db);
            using var r = cmd.ExecuteReader();
            var set = new HashSet<int>();
            while (r.Read()) set.Add(r.GetInt32(0));
            return set;
        }

        public void RecordSharePayment(int memberId, int month, int year, decimal amount)
        {
            using var db = Open();
            string pd = $"{year}-{month:D2}-{DateTime.Today.Day:D2}";
            db.ExecuteNonQuery($"INSERT OR IGNORE INTO ShareTransactions(MemberId,Month,Year,Amount,PaidDate) VALUES({memberId},{month},{year},{amount},'{pd}')");
        }

        public void RecordSharePaymentsBulk(IEnumerable<int> memberIds, int month, int year, List<Member> members)
        {
            using var db = Open();
            using var tx = db.BeginTransaction();
            string pd = $"{year}-{month:D2}-{DateTime.Today.Day:D2}";
            foreach (int mId in memberIds)
            {
                var member = members.FirstOrDefault(m => m.Id == mId);
                decimal amt = member?.MonthlyContribution ?? 1000m;
                db.ExecuteNonQuery($"INSERT OR IGNORE INTO ShareTransactions(MemberId,Month,Year,Amount,PaidDate) VALUES({mId},{month},{year},{amt},'{pd}')", tx);
            }
            tx.Commit();
        }

        public List<Expense> GetExpenses()
        {
            using var db = Open();
            using var cmd = new SqliteCommand("SELECT Id,Date,Description,Amount,Category FROM Expenses ORDER BY Date DESC, Id DESC", db);
            using var r = cmd.ExecuteReader();
            var list = new List<Expense>();
            while (r.Read())
                list.Add(new Expense
                {
                    Id = r.GetInt32(0), Date = r.GetString(1), Description = r.GetString(2),
                    Amount = (decimal)r.GetDouble(3), Category = r.GetString(4)
                });
            return list;
        }

        public int AddExpense(string date, string description, decimal amount, string category)
        {
            using var db = Open();
            db.ExecuteNonQuery($"INSERT INTO Expenses(Date,Description,Amount,Category) VALUES('{date}','{description.Replace("'","''")}',{amount},'{category}')");
            return (int)Convert.ToInt64(db.ExecuteScalar("SELECT last_insert_rowid()") ?? 0L);
        }

        public void DeleteExpense(int id)
        {
            using var db = Open();
            db.ExecuteNonQuery($"DELETE FROM Expenses WHERE Id={id}");
        }

        public List<LoanRepayment> GetRepayments(int loanId)
        {
            using var db = Open();
            using var cmd = new SqliteCommand(
                $"SELECT Id,LoanId,InstallmentNo,PaidDate,AmountPaid,PrincipalPaid,InterestPaid,Remarks FROM LoanRepayments WHERE LoanId={loanId} ORDER BY InstallmentNo", db);
            using var r = cmd.ExecuteReader();
            var list = new List<LoanRepayment>();
            while (r.Read())
                list.Add(new LoanRepayment
                {
                    Id = r.GetInt32(0), LoanId = r.GetInt32(1), InstallmentNo = r.GetInt32(2),
                    PaidDate = r.GetString(3), AmountPaid = (decimal)r.GetDouble(4),
                    PrincipalPaid = (decimal)r.GetDouble(5), InterestPaid = (decimal)r.GetDouble(6),
                    Remarks = r.GetString(7)
                });
            return list;
        }

        public int GetRepaymentCount(int loanId)
        {
            using var db = Open();
            return (int)Convert.ToInt64(db.ExecuteScalar($"SELECT COUNT(*) FROM LoanRepayments WHERE LoanId={loanId}") ?? 0L);
        }

        public void RecordRepayment(int loanId, int installmentNo, string paidDate,
            decimal amountPaid, decimal principalPaid, decimal interestPaid, string remarks)
        {
            using var db = Open();
            db.ExecuteNonQuery($@"INSERT OR REPLACE INTO LoanRepayments
                (LoanId,InstallmentNo,PaidDate,AmountPaid,PrincipalPaid,InterestPaid,Remarks)
                VALUES({loanId},{installmentNo},'{paidDate}',{amountPaid},{principalPaid},{interestPaid},'{remarks.Replace("'","''")}')");
        }

        public void DeleteRepayment(int loanId, int installmentNo)
        {
            using var db = Open();
            db.ExecuteNonQuery($"DELETE FROM LoanRepayments WHERE LoanId={loanId} AND InstallmentNo={installmentNo}");
        }

        public decimal GetTotalRepaid(int loanId)
        {
            using var db = Open();
            return Convert.ToDecimal(db.ExecuteScalar($"SELECT COALESCE(SUM(PrincipalPaid),0.0) FROM LoanRepayments WHERE LoanId={loanId}") ?? 0.0);
        }

        public (int members, int activeLoans, decimal shareCapital, decimal outstanding, decimal interestIncome, decimal totalExpenses)
            GetDashboardStats(List<Loan> loans)
        {
            using var db = Open();
            long members    = Convert.ToInt64(db.ExecuteScalar("SELECT COUNT(*) FROM Members WHERE IsActive=1") ?? 0L);
            decimal capital  = Convert.ToDecimal(db.ExecuteScalar("SELECT COALESCE(SUM(ShareBalance),0.0) FROM Members") ?? 0.0);
            decimal totalExp = Convert.ToDecimal(db.ExecuteScalar("SELECT COALESCE(SUM(Amount),0.0) FROM Expenses") ?? 0.0);
            int activeLoans      = loans.Count(l => l.Status == "active");
            decimal outstanding  = loans.Sum(l => l.Outstanding);
            
            decimal interest = loans.Count == 0 ? 0m : loans.Sum(l => LoanHelper.BuildSchedule(l)
                .Where(r => { 
                    var p = r.MonthLabel.Split(' '); 
                    var mm = Array.IndexOf(new string[] { "Jan","Feb","Mar","Apr","May","Jun","Jul","Aug","Sep","Oct","Nov","Dec" }, p[0]) + 1; 
                    var yy = int.Parse(p[1]); 
                    return LoanHelper.BeforeOrAt(mm, yy, DateTime.Today.Month, DateTime.Today.Year); 
                })
                .Sum(r => r.Interest));
                
            return ((int)members, activeLoans, capital, outstanding, interest, totalExp);
        }
    }

    // FIX FOR TRANSACTION CRASH
    internal static class SqliteExtensions
    {
        public static void ExecuteNonQuery(this SqliteConnection db, string sql, SqliteTransaction? tx = null)
        {
            using var cmd = new SqliteCommand(sql, db, tx);
            cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(this SqliteConnection db, string sql, SqliteTransaction? tx = null)
        {
            using var cmd = new SqliteCommand(sql, db, tx);
            return cmd.ExecuteScalar();
        }
    }
}