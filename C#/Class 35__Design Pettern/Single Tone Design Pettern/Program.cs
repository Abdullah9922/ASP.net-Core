
using Single_Tone_Design_Pettern;

Product p1 = Product.GetInstance();
p1.Id = 1;
p1.Name = "Test";
p1.Price = 100;

Product p2 = Product.GetInstance();

if(p1 == p2) Console.WriteLine("Equal");
else Console.WriteLine("Not Equal");
