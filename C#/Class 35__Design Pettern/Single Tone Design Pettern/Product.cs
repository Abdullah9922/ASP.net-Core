using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;

namespace Single_Tone_Design_Pettern
{
    public class Product
    {
        public static Product _instance;
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Price { get; set; }

        private Product() { }

        public static Product GetInstance()
        {
            if(_instance == null)
            {
                _instance = new Product();
            }
            return _instance;
        }
    }
}
