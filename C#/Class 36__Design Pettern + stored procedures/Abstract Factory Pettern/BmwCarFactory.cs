using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_Factory_Pettern
{
    public class BmwCarFactory : CarFactory
    {
        public override Car CreateCar()
        {
            return new Bmw();
        }

        public override Engine CreateEngine()
        {
            return new BmwEngine();
        }

        public override Tire CreateTire()
        {
            return new BmwTire();
        }
    }
}
