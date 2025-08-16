namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Project 1
            // Project 1
            //Point3d point1 = new Point3d(4, 5, 6);
            //Console.WriteLine(point1);

            //point:
            //Console.WriteLine("Enter Point1 coordinates");
            //Console.Write("X1: ");
            //bool x1Parse = int.TryParse(Console.ReadLine(), out int x1);
            //Console.Write("Y1: ");
            //bool y1Parse = int.TryParse(Console.ReadLine(), out int y1);
            //Console.Write("Z1: ");
            //bool z1Parse = int.TryParse(Console.ReadLine(), out int z1);

            //Console.WriteLine("Enter Point2 coordinates");
            //Console.Write("X2: ");
            //bool x2Parse = int.TryParse(Console.ReadLine(), out int x2);
            //Console.Write("Y2: ");
            //bool y2Parse = int.TryParse(Console.ReadLine(), out int y2);
            //Console.Write("Z2: ");
            //bool z2Parse = int.TryParse(Console.ReadLine(), out int z2);

            //if(x1Parse && y1Parse && z1Parse && x2Parse && y2Parse && z2Parse)
            //{
            //    Point3d p1 = new Point3d(x1, y1, z1);
            //    Point3d p2 = new Point3d(x2, y2, z2);

            //    bool arePointsEqual = p1 == p2;
            //    if(arePointsEqual) Console.WriteLine("Points are equal");
            //    else Console.WriteLine("Points are not equal");
            //}
            //else
            //{
            //    goto point;
            //}

            //Point3d[] points1 =
            //    [
            //        new Point3d(1, 3, 2),
            //        new Point3d(5, 4, 8),
            //        new Point3d (6, 7, 9),
            //        new Point3d(5,4,7),
            //        new Point3d(6,2,4)
            //    ];

            //Point3d[] points2 =
            //    [
            //        new Point3d(1, 3, 2),
            //        new Point3d(5, 4, 8),
            //        new Point3d (6, 7, 9),
            //        new Point3d(5,4,7),
            //        new Point3d(6,2,4)
            //    ];

            //Point3d[] points3 =
            //    [
            //        new Point3d(1, 3, 2),
            //        new Point3d(5, 4, 8),
            //        new Point3d (6, 7, 9),
            //        new Point3d(5,4,7),
            //        new Point3d(6,2,4)
            //    ];

            //List<Point3d> points = new List<Point3d>()
            //{
            //    new Point3d(1, 3, 2),
            //    new Point3d(5, 4, 8),
            //    new Point3d (6, 7, 9),
            //    new Point3d(5,4,7),
            //    new Point3d(6,2,4)
            //};



            //Array.Sort(points1, new Point3dXComparing());
            //Array.Sort(points2, new Point3dYComparing());
            //Array.Sort(points3);
            //points.Sort();


            //Console.WriteLine("Points1: ");
            //foreach (Point3d point in points1)
            //{
            //    Console.WriteLine(point);
            //}

            //Console.WriteLine();
            //Console.WriteLine("Points2: ");
            //foreach (Point3d point in points2)
            //{
            //    Console.WriteLine(point);
            //}

            //Console.WriteLine();
            //Console.WriteLine("Points3: ");
            //foreach (Point3d point in points3)
            //{
            //    Console.WriteLine(point);
            //}

            //Console.WriteLine();
            //Console.WriteLine("Points: ");
            //points.ForEach(p => Console.WriteLine(p));

            #endregion

            #region Project 2
            //// Project 2
            //Console.WriteLine(Maths.Subtract(10, 5));
            //Console.WriteLine(Maths.Multiply(2,5));
            //Console.WriteLine(Maths.Add(4,6));
            //Console.WriteLine(Maths.Subtract(15, 5));
            //try
            //{
            //    Console.WriteLine(Maths.Divide(2, 0));
            //}catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}
            #endregion

            #region Project 3
            // Project 3
            string? name;
            do
            {
                Console.Write("Enter your name: ");
                name = Console.ReadLine();
            } while (name is null);
            

            List<int> UserOptions = new List<int> { 1, 2, 3 };
            int userType = 0;

            displayUserType();
            bool isInt = int.TryParse(Console.ReadLine(), out userType);
            while(!isInt || !UserOptions.Contains(userType))
            {
                Console.WriteLine("Wrong choice!");
                displayUserType();
                isInt = int.TryParse(Console.ReadLine(), out userType);
            }

            Console.WriteLine("Select Product Details");
            Console.Write("Price: ");
            bool isDec = Decimal.TryParse(Console.ReadLine(), out decimal price);
            Console.Write("Quantity: ");
            bool isIntQuantity = int.TryParse(Console.ReadLine(),out int quantity);

            while(!isDec || !isIntQuantity || price <= 0 ||  quantity <= 0)
            {
                Console.WriteLine("Wrong data!");
                Console.Write("Price: ");
                isDec = Decimal.TryParse(Console.ReadLine(), out  price);
                Console.Write("Quantity: ");
                isIntQuantity = int.TryParse(Console.ReadLine(), out quantity);
            }

            decimal discount = userType switch
            {
                1 => new RegularUser() { Name = name }.GetDiscount()?.calculateDiscount(price, quantity) ?? 0,
                2 => new PremiumUser() { Name = name }.GetDiscount()?.calculateDiscount(price, quantity) ?? 0,
                3 => new GuestUser() { Name = name }.GetDiscount()?.calculateDiscount(price, quantity) ?? 0,
                _ => throw new Exception("Wrong Choice")
            };

            //Console.Clear();

            decimal totalPrice = price * quantity;
            Console.WriteLine($"Product Price: {price}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total Price: {totalPrice}");
            Console.WriteLine($"dicount: {discount}");
            Console.WriteLine($"Price after applying dicount: {totalPrice - discount}");
            
            #endregion
        }

        static void displayUserType()
        {
            Console.WriteLine("Select User Type:...");
            Console.WriteLine("1-Regular");
            Console.WriteLine("2-Premium");
            Console.WriteLine("3-Guest");
            Console.Write("Type(1, 2, 3): ");
        }
    }
}
