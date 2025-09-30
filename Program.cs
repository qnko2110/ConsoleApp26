using System;

namespace ConsoleApp26
{
    class Program
    {
        static void Main(string[] args)
        {
            Circle firstCirc = new Circle(5.6);
            Console.WriteLine("The area is" + firstCirc.Area());
            Circle secondCirc = new Circle();
            Console.WriteLine("The area is" + secondCirc.Area());
            Cylinder firstCylin = new Cylinder(5.6, 1.5);
            Console.WriteLine("The volume is" + firstCylin.Volume());
            Cylinder secondCylin = new Cylinder();
            Console.WriteLine("The volume is" + secondCylin.Volume());
            Cone firstCone = new Cone(5.6, 2.4);
            Console.WriteLine("The volume is" + firstCone.Volume());
            Cone secondCone = new Cone();
            Console.WriteLine("The volume is" + firstCone.Volume());
        }
        class Circle
        {
            private double radius;
            public Circle(double r)
            {
                radius = r;
            }
            public Circle()
            {
                radius = 0.0;
            }
            public double Area()
            {
                return radius * radius * Math.PI;
            }
        }
        class Cylinder : Circle
        {
            private double height;
            public Cylinder(double r, double h) : base(r)
            {
                height = h;
            }
            public Cylinder() : base()
            {
                height = 0.0;
            }
            public double Volume()
            {
                return Area() * height;
            }
        }
        class Cone : Circle
        {
            private double height;
            public Cone(double r, double h) : base(r)
            {
                height = h;
            }
            public Cone() : base()
            {
                height = 0.0;
            }
            public double Volume()
            {
                return (Area() * height * Math.PI) / 3.0;
            }
        }
    }
}
