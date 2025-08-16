using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class Maths
    {
        public static T Add<T>(T val1, T val2) where T :INumber<T>
        {
            return val1 + val2;
        }

        public static T Subtract<T>(T val1, T val2) where T :INumber<T>
        {
            return val1 - val2;
        }

        public static T Multiply<T>(T val1, T val2) where T : INumber<T>
        {
            return val1 * val2;
        }

        public static T Divide<T>(T val1, T val2) where T : INumber<T>
        {
            if(T.IsZero(val2))
            {
                throw new ArgumentException("Can't divide by zero");
            }
            return val1 / val2;
        }
    }
}
