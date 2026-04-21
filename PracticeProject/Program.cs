using PracticeProject.Models;

namespace PracticeProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            TestPracticeProblems.testRepeatingLetters();
            TestPracticeProblems.testCustomerTotals();

            
            app.MapGet("/", () => "hello world");

            app.Run();
        }
    }
}
