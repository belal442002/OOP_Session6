using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class PremiumUser : User
    {
        public override Discount? GetDiscount()
        {
            Discount discount = new FlatDicount()
            {
                DiscountType = DiscountType.FlatDiscount,
                Amount = 100
            };
            return discount;
        }
    }
}
