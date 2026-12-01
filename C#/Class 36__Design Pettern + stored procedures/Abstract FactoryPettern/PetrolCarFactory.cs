using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public class PetrolCarFactory : ICarFactory
    {
        public IEngine CreateEngine()
        {
            return new PetrolEngine();
        }

        public ITransmission CreateTransmission()
        {
            return new PetrolTransmission();
        }
    }
}
