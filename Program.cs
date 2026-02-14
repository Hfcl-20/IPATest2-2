namespace IPATest2_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("LADERAS ACCOUNT MANAGEMENT SYSTEM");

            string username = "stunninguser";
            string password = "youngstunnabaddie!";

            Console.Write("Enter your username: ");
            string inputUsername = Console.ReadLine();
            Console.Write("Enter your password: ");
            string inputPassword = Console.ReadLine();

            if (inputUsername == username && inputPassword == password)
            {
                Console.WriteLine("Login successful!");
            }
            else
            {
                Console.WriteLine("Incorrect credentials. Please try again.");
            }
        }
    }
}
