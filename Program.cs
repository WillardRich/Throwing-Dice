using System.Threading.Tasks;
using Throwing_Dice;
internal class Program
{
    private static void Main(string[] args)
    {
        System.Console.WriteLine("Welcome to the dice throwing simulator!");
        System.Console.WriteLine("How many dice rolls would you like to simulate?");
        string NumberRolls = System.Console.ReadLine();
        int NumberofRolls = int.Parse(NumberRolls);
        int[] result = RollDice.Roll(NumberofRolls);

        for (int i = 0; i < result.Length; i++) 
        {
            int percentage = (result[i] * 100) / NumberofRolls;
            string Stars = new string('*', percentage);
            Console.WriteLine(i + 2 +": " + Stars);
        }
        System.Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }
        
}