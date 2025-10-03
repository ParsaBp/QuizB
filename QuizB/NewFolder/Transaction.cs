using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizB.NewFolder
{
   public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }
        [Required]
        [MaxLength(16)]
        public string SourceCardNumber { get; set; }
        [Required]
        [MaxLength(16)]
        public string DestinationCardNumber { get; set; }
        public float Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool isSuccessful { get; set; }

        public Card SourcCard { get; set; }
        public Card DestinationCard { get; set; }


    }
}
