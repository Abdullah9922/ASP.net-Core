using System;
using System.Collections.Generic;
using System.Text;

namespace Factory_Pettern__Enemy_Creator_
{
    public abstract class EnemyCreator
    {
        public abstract IEnemy CreateEnemy();

        public void StartBattle()
        {
            IEnemy enemy = CreateEnemy();
            enemy.Attack();
        }
    }
}
