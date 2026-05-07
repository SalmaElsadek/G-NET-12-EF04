
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF04.Models
{
    public enum OwnershipRole 
    {   Primary = 1,
        CoHolder }
    internal class CustomerAccount
    {
        public Customer Customer { get; set; }
        public int CustomerId { get; set; }
        public Account Account { get; set; }
        public int AccountNumber { get; set; }
        public OwnershipRole OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
    }
}
