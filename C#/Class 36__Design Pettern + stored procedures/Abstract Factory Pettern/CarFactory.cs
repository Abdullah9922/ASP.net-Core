using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Factory_Pettern
{
    public abstract class CarFactory
    {
        public abstract Car CreateCar();
        public abstract Engine CreateEngine();
        public abstract Tire CreateTire();
    }
}
