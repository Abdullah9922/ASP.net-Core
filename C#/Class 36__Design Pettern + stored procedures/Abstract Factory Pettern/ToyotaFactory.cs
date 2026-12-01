using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Factory_Pettern
{
    public class ToyotaFactory : CarFactory
    {
        public override Car CreateCar()
        {
            return new Toyota();
        }

        public override Engine CreateEngine()
        {
            return new ToyotaEngine();
        }

        public override Tire CreateTire()
        {
            return new ToyotaTire();
        }
    }
}
