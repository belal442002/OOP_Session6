using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public override decimal calculateDiscount(decimal price, int quantity)
        {
            if (quantity <= 0) return 0;

            return (price / 2) * (quantity / 2);
        }
    }
}
