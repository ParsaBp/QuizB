using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuizB.DatabaseConnection;
using QuizB.NewFolder;

namespace QuizB.Service
{
    public class Card_to_Card_services
    {
        public class CardService
        {
            private const int MaxFailedAttempts = 3;
            private readonly AppDbContext _context;

            public CardService(AppDbContext context)
            {
                _context = context;
            }

            public bool Authenticate(string cardNumber, string password)
            {
                var card = _context.Cards.FirstOrDefault(c => c.CardNumber == cardNumber);
                if (card == null || !card.IsActive)
                    return false;

                if (card.Password != password)
                {
                    card.FailedAttempts++;
                    if (card.FailedAttempts >= MaxFailedAttempts)
                    {
                        card.IsActive = false;
                    }
                    _context.SaveChanges();
                    return false;
                }

                card.FailedAttempts = 0;
                _context.SaveChanges();
                return true;
            }

            public string Transfer(string sourceCardNumber, string destinationCardNumber, float amount)
            {
                if (sourceCardNumber.Length != 16 || destinationCardNumber.Length != 16)
                    return "Card number must be 16 digits.";

                if (amount <= 0)
                    return "Transfer amount must be greater than zero.";

                var sourceCard = _context.Cards.FirstOrDefault(c => c.CardNumber == sourceCardNumber);
                var destinationCard = _context.Cards.FirstOrDefault(c => c.CardNumber == destinationCardNumber);

                if (sourceCard == null || destinationCard == null)
                    return "One of the cards is invalid.";

                if (!sourceCard.IsActive)
                    return "Source card is blocked.";

                if (sourceCard.Balance < amount)
                    return "Insufficient balance.";

                sourceCard.Balance -= amount;
                destinationCard.Balance += amount;

                var transaction = new Transaction
                {
                    SourceCardNumber = sourceCardNumber,
                    DestinationCardNumber = destinationCardNumber,
                    Amount = amount,
                    TransactionDate = DateTime.Now,
                    isSuccessful = true
                };

                _context.Transactions.Add(transaction);
                _context.SaveChanges();

                return " Transfer completed successfully.";
            }

            public List<Transaction> GetTransactions(string cardNumber)
            {
                return _context.Transactions
                    .Where(t => t.SourceCardNumber == cardNumber || t.DestinationCardNumber == cardNumber)
                    .Include(t => t.SourcCard)
                    .Include(t => t.DestinationCard)
                    .OrderByDescending(t => t.TransactionDate)
                    .ToList();
            }
        }


    }
}