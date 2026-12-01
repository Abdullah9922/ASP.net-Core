using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Enemy_Creator_
{
    public class Archer : IEnemy
    {
        public void Attack()
        {
            Console.WriteLine("Archer Attack with the bow!");
        }
    }
}
