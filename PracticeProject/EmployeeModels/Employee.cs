namespace PracticeProject.EmployeeModels
{
    public abstract class Employee
    {
        public String Name { get; set; }
        public decimal Salary { get; set; }

        public abstract decimal CalculateMonthlyPay();
    }
}
