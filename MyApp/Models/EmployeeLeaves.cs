namespace MyApp.Models
{
    public class EmployeeLeaves
    {
        public int EmpId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int TotalLeaves { get; set; }
        public int LeavesTaken { get; set; }
        public int BalanceLeaves { get; set; }
        public List<DateTime> LeaveDates { get; set; } = new();
    }

}
