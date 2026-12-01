using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Enemy_Creator_
{
    public class ArcherCreator : EnemyCreator
    {
        public override IEnemy CreateEnemy()
        {
            return new Archer();
        }
    }
}
