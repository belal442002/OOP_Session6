using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class Point3dYComparing : IComparer<Point3d>
    {
        public int Compare(Point3d? p1, Point3d? p2)
        {
            if (p1?.y == p2?.y) return 0;
            return p1?.y < p2?.y ? -1 : 1;
        }
    }
}
