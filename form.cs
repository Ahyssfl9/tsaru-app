namespace Tsaru
{
    class Form
    {
        public static void GetForm()
        {
            System.Console.WriteLine("enter login:");
            string login = Console.ReadLine()!;
            System.Console.WriteLine("enter email:");
            string email = Console.ReadLine()!;
            System.Console.WriteLine($"your name:{login}\nE-nail: {email}");
        }
    }
}