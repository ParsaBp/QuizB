// Program.cs
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using QuizB.DatabaseConnection;
using QuizB.Service; 
class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();
        var service = new Card_to_Card_services.CardService(context);

        Console.Write("Card Number: ");
        string cardNumber = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        if (!service.Authenticate(cardNumber, password))
        {
            Console.WriteLine(" Authentication failed.");
            return;
        }

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("\n Menu:");
            Console.WriteLine("1. View Balance");
            Console.WriteLine("2. Transfer Money");
            Console.WriteLine("3. Exit");
            Console.Write("Select an option (1-3): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    var card = context.Cards.FirstOrDefault(c => c.CardNumber == cardNumber);
                    Console.WriteLine($" Your current balance: {card.Balance} Rials");
                    break;

                case "2":
                    Console.Write("Destination Card Number: ");
                    string destCard = Console.ReadLine();

                    Console.Write("Transfer Amount: ");
                    if (!float.TryParse(Console.ReadLine(), out float amount))
                    {
                        Console.WriteLine(" Invalid amount.");
                        break;
                    }

                    string result = service.Transfer(cardNumber, destCard, amount);
                    Console.WriteLine(result);
                    break;

                case "3":
                    exit = true;
                    Console.WriteLine(" Goodbye!");
                    break;

                default:
                    Console.WriteLine(" Invalid option. Please choose 1, 2, or 3.");
                    break;
            }
        }
    }
}