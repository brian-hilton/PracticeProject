namespace PracticeProject.Models
{
    public class PracticeProblems
    {
        public static char? FirstNonRepeatingChar(string input)
        {
            if (input == null) { return null; }

            Dictionary<char, int> letterFrequency = [];

            for (int i = 0; i < input.Length; ++i)
            {
                char currLetter = input[i];
                if (!letterFrequency.ContainsKey(currLetter)) 
                {
                    letterFrequency.Add(currLetter, 1);
                } else
                {
                    letterFrequency[currLetter] += 1;
                }
            }

            for (int i = 0; i < input.Length; ++i)
            {
                char currLetter = input[i];
                if (letterFrequency[currLetter] == 1)
                {
                    return currLetter;
                }
            }

            return null;
        }
        public static Dictionary<string, decimal> GetTotalSpentByCustomer(List<Order> orders)
        {
            Dictionary<string, decimal> totalsByCustomer = new Dictionary<string, decimal>();

            foreach (Order order in orders)
            {
                if (!totalsByCustomer.ContainsKey(order.CustomerName))
                {
                    totalsByCustomer.Add(order.CustomerName, order.Amount);
                }
                else
                {
                    totalsByCustomer[order.CustomerName] += order.Amount;
                }
            }

            return totalsByCustomer;
        }
    }
}
