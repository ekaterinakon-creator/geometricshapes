using System;


namespace Class
{



    class Transport
    {
        protected double speed;
        protected string model;

        public Transport (double speed, string model)
        {
            this.speed = speed;
            this.model = model;
           
        }
        public void Printinfo()
        {

            Console.WriteLine($"Модель {model} движется со скоростью {speed} км/ч. ");

        }
    }
    class Car : Transport //наследник 1
    {
        protected double trunkVolumn;
        public Car(double speed,string model, double trunkVolumn): base (speed,model) 
        {
          
          this.trunkVolumn = trunkVolumn;
        }
        public new void Printinfo()
        {
          
            Console.WriteLine($"Объем багажника {trunkVolumn}");

        }
    }
    class Airplane : Transport //наследник 2
    {
        protected double high;
        public Airplane(double speed, string model, double high) : base(speed, model)
        {
            {


                this.high = high;
            }
        }
        public new void Printinfo()
        {
            base.Printinfo();
            Console.WriteLine($"Самолет летит на высоте {high} км ");

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Car bmw = new Car(375.0, "BMW M6",12);
            bmw.Printinfo();
            Car merc = new Car(318.0, "Mercedes AMG GT3",10);
            merc.Printinfo();
            Airplane qwe = new Airplane(10000.0,"S78 Airplane", 12000.0);
            qwe.Printinfo();


            Console.ReadKey();
        }
    }
    
}
