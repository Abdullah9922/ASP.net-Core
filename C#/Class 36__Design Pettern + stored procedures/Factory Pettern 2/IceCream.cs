using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern_2
{
    public class IceCream
    {
        private IceCream() { }

        public static IceCream CreateIntance(string flavor, int size, string topping)
        {
            if (flavor == "vanillah" && size > 3)
                return new IceCream() { }; // set property type by using this condition
            else if (flavor == "chocolate" && topping == "meltedChoclate")
                return new IceCream() { };
            else 
                throw new ArgumentException("Invalid Choice of property");
        }
    }
}