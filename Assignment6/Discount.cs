using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal abstract class Discount
    {
        public DiscountType DiscountType { get; set; }

        public abstract decimal calculateDiscount(decimal price, int quantity);
    }
}
