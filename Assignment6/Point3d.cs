using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6
{
    internal class Point3d : ICloneable, IComparable<Point3d>
    {
        public int x, y, z;

        public Point3d()
        {
            
        }

        public Point3d(int x, int y, int z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Point3d(int x, int y) : this(x, y, 5) { }
        public Point3d(int x) : this(x, 5) { }

        public override string ToString()
        {
            return $"X= {x}, Y= {y}, Z= {z}";
        }

        public object Clone()
        {
            return new Point3d(this.x, this.y, this.z);
        }

        public static bool operator ==(Point3d p1, Point3d p2)
        {
            return p1.x == p2.x && p1.y == p2.y && p1.z == p2.z;
        }

        public static bool operator !=(Point3d p1, Point3d p2)
        {
            return !(p1 == p2);
        }

        public override bool Equals(object? obj)
        {
            if(obj is Point3d p)
            {
                return p == this;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return this.x.GetHashCode() ^ this.y.GetHashCode() ^ this.z.GetHashCode();
        }

        public int CompareTo(Point3d? other)
        {
            if (other is null) return 1;
            if (other is null) return 1;

            int cmpX = this.x.CompareTo(other.x);
            if (cmpX != 0) return cmpX;

            int cmpY = this.y.CompareTo(other.y);
            if (cmpY != 0) return cmpY;

            return 0;
        }
    }
}
