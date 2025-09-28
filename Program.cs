using System;


namespace GeometryLibrary.Examples
{
    public class Program
    {
        public static void Main()
        {
            
            var circle = GeometryCreating.CreateCircle(5);
            var triangle = GeometryCreating.CreateTriangle(3, 4, 5);

            Console.WriteLine($"Площадь круга: {GeometryWork.CalculateArea(circle):F2}");
            Console.WriteLine($"Площадь треугольника: {GeometryWork.CalculateArea(triangle):F2}");

            
            if (triangle is Triangle t)
            {
                Console.WriteLine($"Треугольник прямоугольный: {t.RightTriangle()}");
            }

            //Shape[] shapes = { circle, triangle };
            //foreach (var shape in shapes)
            //{
            //    double area = GeometryWork.Dynamic(shape);
            //    Console.WriteLine($"Площадь фигуры: {area:F2}");
            //}

        }
    }
}