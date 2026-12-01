using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public class PetrolTransmission : ITransmission
    {
        public void Shift()
        {
            Console.WriteLine("Petrol Gear Shifting");
        }
    }
}
