using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class FlatDicount : Discount
    {
        public decimal Amount { get; set; }

        public override decimal calculateDiscount(decimal price, int quantity)
        {
            return Amount * Math.Min(quantity, 1);
        }

    }
}
