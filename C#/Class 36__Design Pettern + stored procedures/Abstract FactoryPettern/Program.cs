
using Abstract_FactoryPettern;

ICarFactory factory = new ElictricCarFactory();

IEngine engine = factory.CreateEngine();
ITransmission transmission = factory.CreateTransmission();

engine.Start();
transmission.Shift();