using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Prog.session_07.mul_inherit
{
    public class Pickup : Truck, ICar
    {
    }


    public class Sample()
    {
        public static void Main(string[] args)
        {
            Pickup pickup = new Pickup();
            pickup.Run(); // Calls the Run method from Truck class
        }
    }
}