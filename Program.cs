namespace LoginSystemrep
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Your Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Your Password: ");
            string password = Console.ReadLine();

            if (email == "Monahassan@gmail.com" && password == "12345")
            {
                Console.WriteLine("Welcome back Mona");
            }
            else
            {
                Console.WriteLine("Incorrect email or password");
            }

            Console.ReadLine();
        }
    }
}
