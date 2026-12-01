using Abstract_Factory_Pettern;

CarFactory bmwCarFactory = new BmwCarFactory();

Car bmw = bmwCarFactory.CreateCar();
Engine bmwEngine = bmwCarFactory.CreateEngine();
Tire bmwTire = bmwCarFactory.CreateTire();

bmw.Engine = bmwEngine;
bmw.Tire = bmwTire;
