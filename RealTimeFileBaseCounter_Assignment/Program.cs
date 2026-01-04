using System.Diagnostics.Metrics;

namespace RealTimeFileBaseCounter_Assignment
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Define the filename. It will be created in the same folder as the .exe

            string filePath = "Counter.txt";
            int counter = 0;

            try
            {
                // INITIALIZATION
                // If the file does't exist, create it with an initial value of "0"

                if(!File.Exists(filePath))
                {
                    File.WriteAllText(filePath, "0");
                }

                // LOADING DATA
                // Read the string from the file and convert it to an integer

                string fileContent = File.ReadAllText(filePath);
                if(!int.TryParse(fileContent, out counter))
                {
                    // If the file contains non-numeric text, reset to 0 to avoid crashes

                    counter = 0;
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error accessing file: {ex.Message}");

            }

            // The Main program loop
            while(true)
            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine($"Current Counter Value: {counter}");
                Console.WriteLine("------------------------------------");

                Console.WriteLine("1. Increment (+1)");
                Console.WriteLine("2. Decrement (-1)");
                Console.WriteLine("3. Reset (0)");
                Console.WriteLine("4. Exit");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine()!;

                // Handle the user's decision

                switch(choice)
                {
                    case "1":
                        counter++;
                        Console.WriteLine("Result: Counter Incremented.");
                        break;

                        case "2":
                        counter--;
                        Console.WriteLine("Result: Counter decremented.");
                        break;

                        case "3":
                        counter = 0;
                        Console.WriteLine("Result: Counter reset to zero.");
                        break;

                        case "4":
                        File.WriteAllText(filePath, counter.ToString());
                        Console.WriteLine("Exiting... Counter value safely saved");
                        return;

                    default:
                        Console.WriteLine("Invalid input. Please enter 1, 2, 3, or 4");
                        continue;
                }

                // PERSISTENCE
                // We write to the file after every operation so data isn't lost if the power cuts out

                try
                {
                    File.WriteAllText(filePath, counter.ToString());
                }
                catch (IOException e)
                {
                    Console.WriteLine($"Could not save to file: {e.Message}");
                }

            }
            
            
        }
    }
}
