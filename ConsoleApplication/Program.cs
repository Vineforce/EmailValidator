using Vineforce;

namespace App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the email address to check if it's disposable:");
            string? userEmail = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(userEmail))
            {
                EmailValidator emailValidator = new EmailValidator();
                try
                {
                    bool isDisposable = emailValidator.IsDisposableEmail(userEmail);
                    Console.WriteLine(isDisposable
                        ? $"The email '{userEmail}' is disposable."
                        : $"The email '{userEmail}' is not disposable.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else
            {
                Console.WriteLine("Please enter a valid email address.");
            }
        }
    }
}
