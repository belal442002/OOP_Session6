using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class RegularUser : User
    {
        public override Discount? GetDiscount()
        {
            Discount discount = new PercentageDiscount()
            {
                DiscountType = DiscountType.PercentageDiscount,
                Percentage = 5
            };

            return discount;
        }
    }
}
