using System;
using System.Collections.Generic;
using System.Text;

namespace m
{
    internal class Player
    {
        public int health;
        public int protection;
        public int damage;
        public int healing;
        public int blocking; // 

        public int AttackDamage()
        {
            return Random.Shared.Next(5, 20); // CHANGEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE
        }
        public int Healing()
        {
            return 15;
        }
        public int Blocking() // 
        {
            return Random.Shared.Next(10, 20);
        }
        public int TakeHealing(int healingHP)
        {

            if (health + healingHP > 100)
            {
                return 100;
            }

            return health + healingHP;
        }
        public int TakeBlocking(int blocking) // 
        {

            return protection + blocking;
        }

        public int TakeDamage(int enemyDAMAGE)
        {
            return health - enemyDAMAGE;
        }

    }
}
