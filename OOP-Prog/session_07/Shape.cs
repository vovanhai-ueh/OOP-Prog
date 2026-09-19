using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07
{
    public abstract class Shape
    {
        public abstract string Name { get; set; }
        public abstract int CalcArea();

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Shape: {Name}, Area: {CalcArea()}");
        }

        public void Foo()
        {
            Console.WriteLine("This is a method in the base class.");
        }
    }

    public  class Sphare : Shape
    {
        public override string Name { get; set; } = "Sphare";
        public override int CalcArea()
        {
            return 0;
        }
    }

    public class Circle : Shape
    {
        private int radius;
        public Circle(int radius)
        {
            this.radius = radius;
        }
        public override string Name { get; set; } = "Circle";
        public override int CalcArea()
        {
            return (int)(Math.PI * radius * radius);
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Shape: {Name}, Area: {CalcArea()}");
        }
    }
    public class Rectangle : Shape
    {
        private int width;
        private int height;
        public Rectangle(int width, int height)
        {
            this.width = width;
            this.height = height;
        }
        public override string Name { get; set; } = "Rectangle";
        public override int CalcArea()
        {
            return width * height;
        }
    }

    public class Triangle : Shape
    {
        private int baseLength;
        private int height;
        public Triangle(int baseLength, int height)
        {
            this.baseLength = baseLength;
            this.height = height;
        }
        public override string Name { get; set; } = "Triangle";
        public override int CalcArea()
        {
            return (baseLength * height) / 2;
        }
    }

    public class Square : Shape
    {
        private int sideLength;
        public Square(int sideLength)
        {
            this.sideLength = sideLength;
        }
        public override string Name { get; set; } = "Square";
        public override int CalcArea()
        {
            return sideLength * sideLength;
        }
    }

    public class ShapeUtils
    {
        public double TinhDientich(Shape shape)
        {
            return shape.CalcArea();
        }
       
    }


    public class Program
    {
        static void Main(string[] args)
        {
            Circle c1 = new Circle(5);
            Rectangle r1 = new Rectangle(4, 6);
            Triangle t1 = new Triangle(3, 4);
            Square s1 = new Square(5);

            ShapeUtils shapeUtils = new ShapeUtils();

            Console.WriteLine($"Area of {c1.Name}: {shapeUtils.TinhDientich(c1)}");
            Console.WriteLine($"Area of {r1.Name}: {shapeUtils.TinhDientich(r1)}");
            Console.WriteLine($"Area of {t1.Name}: {shapeUtils.TinhDientich(t1)}");
            Console.WriteLine($"Area of {s1.Name}: {shapeUtils.TinhDientich(s1)}");
            Console.WriteLine();

            
        }
    }
}
