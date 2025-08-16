using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class Point3dXComparing : IComparer<Point3d>
    {

        public int Compare(Point3d? x, Point3d? y)
        {
            if (x?.x == y?.x) return 0;
            return x?.x > y?.x ? 1 : -1;
        }
    }
}
