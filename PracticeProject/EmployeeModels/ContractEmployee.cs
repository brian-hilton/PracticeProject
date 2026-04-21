namespace PracticeProject.EmployeeModels
{
    public class ContractEmployee : Employee
    {
        public override decimal CalculateMonthlyPay()
        {
            return ((this.Salary * 0.9m) / 12);
        }
    }
}
