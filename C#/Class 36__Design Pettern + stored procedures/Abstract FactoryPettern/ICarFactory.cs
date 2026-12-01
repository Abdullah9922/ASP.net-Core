using System;
using System.Collections.Generic;
using System.Text;

namespace Abstract_FactoryPettern
{
    public interface ICarFactory
    {
        IEngine CreateEngine();
        ITransmission CreateTransmission();
    }
}
