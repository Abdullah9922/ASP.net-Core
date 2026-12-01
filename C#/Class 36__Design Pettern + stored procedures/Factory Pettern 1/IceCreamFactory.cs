using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern_1
{
    public class IceCreamFactory
    {
        public static IceCream CreateIceCream (string flavor)
        {
            switch (flavor.ToLower())
            {
                case "vanilla":
                    return new VanillaIceCream();
                case "chocolate":
                    return new ChocolateIceCream();
                case "strawberry":
                    return new StrawberryIceCream();
                default:
                    throw new ArgumentException("Invalid flavor");
            }
        }
    }
}
