using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public class ElectricTransmission : ITransmission
    {
        public void Shift()
        {
            Console.WriteLine("Electric Transmission");
        }
    }
}
