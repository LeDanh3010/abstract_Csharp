using System;

namespace Code
{
    abstract class Shape
    {

        public abstract double Area();
        public override string ToString()
        {
            return $"Shape: {this.GetType().Name}, Area: {Area()}";
        }
    }

    class Circle : Shape
    {
        private double radius;
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public override double Area()
        {
            return Math.PI * Math.Pow(radius, 2);
        }
    }

    class Rectangle : Shape
    {
        private double width;
        private double height;
        public Rectangle(double h, double w)
        {
            this.height = h;
            this.width = w;
        }
        public override double Area()
        {
            return width * height;
        }

    }
   
    class Program
    {

        static void Main(string[] args)
        {
            Shape[] shapes = new Shape[]{
                new Circle(2.5),
                new Rectangle(4.5,54)
            };

            foreach (Shape s in shapes)
            {
                Console.WriteLine(s);
            }
        }
    }
}