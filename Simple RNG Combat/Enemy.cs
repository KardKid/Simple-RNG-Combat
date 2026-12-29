using System;
using System.Collections.Generic;
using System.Text;

namespace m
{
    internal class Enemy
    {
        public int health;
        public int damage;

        public int AttackDamage()
        {
            return Random.Shared.Next(10, 20); //CHANGE CHANGE CHANGEGEGEGGEGEGEGE
        }

        public int TakeDamage(int playerDAMAGE)
        {
            return health - playerDAMAGE;
        }
    }
}
