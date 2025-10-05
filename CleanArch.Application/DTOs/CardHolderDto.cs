using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Application.DTOs
{
    public class CardHolderDto
    {
        private string v1;
        private decimal v2;

        public CardHolderDto(string v1, decimal v2)
        {
            this.v1 = v1;
            this.v2 = v2;
        }

        public string Name { get; set; }
        public decimal OutstandingAmount { get; set; }

        //public CardHolder(string name, decimal amount)
        //{
        //    Name = name;
        //    OutstandingAmount = amount;
        //}
    }
}
