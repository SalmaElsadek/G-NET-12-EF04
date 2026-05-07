using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04.Models
{
    public enum AccountType
    {   Savings = 1,
        Current,
        Business }
    public enum AccountStatus 
    {   Active = 1,
        Closed }
    internal class Account
    {
        [Key]
        public int AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; }
        public DateTime OpiningDate { get; set; }
        public AccountStatus AccountStatus { get; set; }
        public Branch Branch { get; set; }
        public int BranchCode { get; set; }
        public ICollection<CustomerAccount>? CustomerAccounts { get; set; }
        public ICollection<Transaction>? Transactions { get; set; }
    }
}
