using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public class ElectricEngine : IEngine
    {
        public void Start()
        {
            Console.WriteLine("Electric Motor Started");
        }
    }
}
