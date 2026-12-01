using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public class ElictricCarFactory : ICarFactory
    {
        public IEngine CreateEngine()
        {
            return new ElectricEngine();
        }

        public ITransmission CreateTransmission()
        {
            return new ElectricTransmission();
        }
    }
}
