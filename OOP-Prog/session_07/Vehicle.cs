namespace OOP_Prog.session_07
{
    public abstract class Vehicle
    {
        public abstract void run();
    }
    class Car : Vehicle
    {
        public string Model { get; set; }
        public int Year { get; set; }
        public Car(string model, int year)
        {
            Model = model;
            Year = year;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Car Model: {Model}, Year: {Year}");
        }

        public override void run()
        {
            Console.WriteLine("Car is running");
        }
    }

   

    class Programccc
    {
        static void Main(string[] args)
        {
            Car c1 = new Car("Toyota", 2020);

            //Vehicle v = new Vehicle();
        }
    }
}
