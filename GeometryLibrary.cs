using System;
using System.Collections.Generic;
using System.Linq;

namespace GeometryLibrary
{
    public abstract class Shape
    {
        public abstract double CalculateArea();
        public abstract bool isValid();
    }


    public class Circle : Shape
    {
        public double Radius { get; private set; }

        public Circle(double radius)
        {
            if (radius <= 0 )
                throw new ArgumentException("Радиус должен быть положителен");
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override bool isValid()
        {
            return !double.IsInfinity(Radius);
        }


    }

    public class Triangle : Shape
    {
        public double SideA { get; private set; }
        public double SideB { get; private set; }
        public double SideC { get; private set; }

        public Triangle(double sideA, double sideB, double sideC)
        {
            if (sideA <= 0 || sideB <= 0 || sideC <= 0)
                throw new ArgumentException("все стороны должны быть положительными");
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override double CalculateArea()
        {
            if (RightTriangle())
            {
                return RightTriangleArea();
            }
            else
            {
                double s = (SideA + SideB + SideC) / 2;
                return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
            }

        }

        public override bool isValid()
        {
            return SideA + SideB > SideC && SideA + SideC > SideB &&
                    SideB + SideC > SideA &&
                    !double.IsInfinity(SideA) && !double.IsInfinity(SideB) && !double.IsInfinity(SideC);

        }

        public bool RightTriangle(double tolerance = 1e-5)
        {
            if (!isValid())
                return false;

            double[] sides = { SideA, SideB, SideC };
            Array.Sort(sides);

            double a2 = sides[0] * sides[0];
            double b2 = sides[1] * sides[1];
            double c2 = sides[2] * sides[2];

            

            return Math.Abs(a2 + b2 - c2) < tolerance; 

        }

        public double RightTriangleArea()
        {
            double[] sides = { SideA, SideB, SideC };
            Array.Sort(sides);

            return (sides[0] * sides[1]) / 2;
        }

    }

    public static class GeometryCreating
    {
        public static Shape CreateCircle(double radius)
        {
            return new Circle(radius);
        }

        public static Shape CreateTriangle(double sideA, double sideB, double sideC)
        {
            return new Triangle(sideA, sideB, sideC);
        }
    }

    public class GeometryWork
    {
        public static double CalculateArea(Shape shape)
        {
            if (shape == null)
                throw new ArgumentNullException(nameof(shape));

            if (!shape.isValid())
                throw new ArgumentException("Фигура не верна");

            return shape.CalculateArea();
        }

        public static double Dynamic(object shape)
        {
            if (shape is Shape typedShape)
            {
                return CalculateArea(typedShape);
            }
            throw new ArgumentException("объект должен быть унаследоыван от Shape");
        }

    }


}