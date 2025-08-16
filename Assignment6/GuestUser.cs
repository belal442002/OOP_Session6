using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class GuestUser : User
    {
        public override Discount? GetDiscount()
        {
            return null;
        }
    }
}
