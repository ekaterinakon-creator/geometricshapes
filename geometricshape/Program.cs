using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace абстракт
{




    abstract class GeometricShape //абстрактный класс
    {

        protected uint countSides;//кол-во сторон
        protected string title;//название геом. фигуры
        protected uint[] side; // массив сторон
        public GeometricShape()
        {
            Console.WriteLine("---Абстрактная фигура. Сработал конструктор :)---");
        }
        protected uint Perimetr()// периметр
        {
            uint result = 0;
            foreach (uint item in side)
                result += item;
            return result;
        }
        protected abstract double Square();// абстрактный метод!
        protected void PrintInfo()
        {

            Console.WriteLine($"Геометрическая фигура: {title}, " +
                $"\nКоличество сторон: {countSides}. " +
                $"\nПериметр:{Perimetr()} , " +
                $"Площадь: {Square()} ");
        }
    }
    class Rectangle : GeometricShape
    {
        public Rectangle()//Наследник
        {
            base.title = "Прямоугольник";
            base.countSides = 4;
            base.side = new uint[4] { 4, 3, 4, 3 };
            base.PrintInfo();
        }
        protected override double Square()//Реализация абстрактного метода
        {
            return side[0] * side[1];
        }
    }
    class Сircle : GeometricShape
    {
        public Сircle()//Наследник
        {
            base.title = "Окружность";
            base.countSides = 1;
            base.side = new uint[1] { 4 };
            base.PrintInfo();
        }
        protected override double Square()//Реализация абстрактного метода
        {
            return Math.PI * Math.Pow(side[0], 2);
        }


    }
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.Clear();
            Rectangle obj = new Rectangle();
            Сircle ci = new Сircle();
            Console.ReadKey();

        }
    }
}
