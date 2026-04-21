namespace PracticeProject.EmployeeModels
{
    public class FullTimeEmployee : Employee
    {
        public override decimal CalculateMonthlyPay() 
        {
            return (this.Salary/12);
        }
    }
}
