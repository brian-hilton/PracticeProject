namespace PracticeProject.Models
{
    public class TestPracticeProblems
    {
        public static void testRepeatingLetters() 
        {
            string input1 = "aabbcddee";
            string input2 = "z";
            string input3 = "abcd";

            Console.WriteLine(input1 + ", First non-repeating character: " + PracticeProblems.FirstNonRepeatingChar(input1) + '\n');
            Console.WriteLine(input2 + ", First non-repeating character: " + PracticeProblems.FirstNonRepeatingChar(input2) + '\n');
            Console.WriteLine(input3 + ", First non-repeating character: " + PracticeProblems.FirstNonRepeatingChar(input3) + '\n');

            Console.WriteLine();
        }

        public static void testCustomerTotals()
        {
            List<Order> orders = new List<Order>();

            orders.Add(new Order("Ben", 5.50m));
            orders.Add(new Order("Ben", 4.50m));
            orders.Add(new Order("Melissa", 20.00m));
            orders.Add(new Order("Todd", 20.00m));
            orders.Add(new Order("Todd", 20.00m));

            Dictionary<String, Decimal> result = PracticeProblems.GetTotalSpentByCustomer(orders);
            foreach (KeyValuePair<String, Decimal> pair in result) 
            { 
                Console.WriteLine(pair.Key + " total spent was: " + pair.Value + '\n');
            }

            Console.WriteLine();
        }
    }
}
