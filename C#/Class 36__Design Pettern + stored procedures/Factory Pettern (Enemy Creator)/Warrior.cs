using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Enemy_Creator_
{
    public class Warrior : IEnemy
    {
        public void Attack()
        {
            Console.WriteLine("Warrior attack with the sword!");
        }
    }
}
