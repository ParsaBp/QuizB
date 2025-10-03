using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizB.NewFolder
{
    public class Card
    {
        [Key]
        [Required]
        [MaxLength(16)]
        public string CardNumber { get; set; }
        [Required]
        public string HolderName { get; set; }
        public float Balance { get; set; }
        public bool IsActive { get; set; }
        [Required]
        public string Password { get; set; }

        public int FailedAttempts { get; set; } = 0;

        public List<Transaction> SourceTransactions { get; set; }
        public List<Transaction> DestinationTransactions { get; set; }
    }
}
