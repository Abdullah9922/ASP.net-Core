using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public class PetrolEngine : IEngine
    {
        public void Start()
        {
            Console.WriteLine("Petrol Engine Started");
        }
    }
}
