
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.Design;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Security;
using System.Xml;
using m; // this is what makes it so the program.cs see the enemy/ player classes
internal class Program
{
    private static void Main(string[] args)
    {

        while (true)
        {

            Enemy enemy = new Enemy();
            enemy.health = Random.Shared.Next(10, 15);
            Enemy enemy2 = new Enemy();
            enemy2.health = Random.Shared.Next(10, 15);
            Enemy enemy3 = new Enemy();
            enemy3.health = Random.Shared.Next(15, 20);

            Player player = new Player();
            player.health = 100;
            player.protection = 0;
            string feedback = "";
            string damageDEALTbyENEMY = "";

            int numberOFenemy = Random.Shared.Next(1, 4);

            while (true)
            {
                Console.Clear();

                if (feedback != "" || damageDEALTbyENEMY != "")
                {
                    Console.WriteLine(feedback);
                    Console.WriteLine(damageDEALTbyENEMY);
                    Console.WriteLine("\t");
                }
                if (player.protection > 0)
                {
                    player.protection = 0;
                    Console.WriteLine($"Health: {player.health}");
                    Console.WriteLine("\t");
                }
                else
                {
                    Console.WriteLine($"Health: {player.health}");
                    Console.WriteLine("\t");
                }
                if (player.health <= 0)
                {
                    Console.WriteLine($"You died!");
                    break;
                }
                if (numberOFenemy == 1 && enemy.health <= 0)
                {
                    Console.WriteLine("The enemy has been defeated! You won!");
                    break;
                }
                if (numberOFenemy == 2 && enemy.health <= 0 && enemy2.health <= 0)
                {
                    Console.WriteLine("The enemies has been defeated! You won!");
                    break;
                }
                if (numberOFenemy == 3 && enemy.health <= 0 && enemy2.health <= 0 && enemy3.health <= 0)
                {
                    Console.WriteLine("The enemies has been defeated! You won!");
                    break;
                }
                switch (numberOFenemy)
                {
                    case 1:
                        Console.WriteLine($"There is {numberOFenemy} enemy!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}!");
                        Console.WriteLine("\t");
                        break;
                    case 2 when enemy2.health <= 0:
                        Console.WriteLine($"There is 1 enemy!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}!");
                        Console.WriteLine("\t");
                        break;
                    case 2 when enemy.health <= 0:
                        Console.WriteLine($"There is 1 enemy!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy2 is {enemy2.health}!");
                        Console.WriteLine("\t");
                        break;
                    case 2:
                        Console.WriteLine($"There are {numberOFenemy} enemies!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}.");
                        Console.WriteLine($"The current health of Enemy2 is {enemy2.health}.");
                        Console.WriteLine("\t");
                        break;
                    case 3 when enemy.health <= 0 && enemy2.health <= 0:
                        Console.WriteLine($"There is 1 enemy!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy3 is {enemy3.health}!");
                        Console.WriteLine("\t");
                        break;
                    case 3 when enemy2.health <= 0 && enemy3.health <= 0:
                        Console.WriteLine($"There is 1 enemy!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}!");
                        Console.WriteLine("\t");
                        break;
                    case 3 when enemy.health <= 0 && enemy3.health <= 0:
                        Console.WriteLine($"There is 1 enemy!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy2 is {enemy2.health}!");
                        Console.WriteLine("\t");
                        break;
                    case 3 when enemy3.health <= 0:
                        Console.WriteLine($"There are 2 enemies!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}.");
                        Console.WriteLine($"The current health of Enemy2 is {enemy2.health}.");
                        Console.WriteLine("\t");
                        break;
                    case 3 when enemy2.health <= 0:
                        Console.WriteLine($"There are 2 enemies!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}.");
                        Console.WriteLine($"The current health of Enemy3 is {enemy3.health}.");
                        Console.WriteLine("\t");
                        break;
                    case 3 when enemy.health <= 0:
                        Console.WriteLine($"There are 2 enemies!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy2 is {enemy2.health}.");
                        Console.WriteLine($"The current health of Enemy3 is {enemy3.health}.");
                        Console.WriteLine("\t");
                        break;
                    case 3:
                        Console.WriteLine($"There are {numberOFenemy} enemies!");
                        Console.WriteLine("\t");
                        Console.WriteLine($"The current health of Enemy1 is {enemy.health}.");
                        Console.WriteLine($"The current health of Enemy2 is {enemy2.health}.");
                        Console.WriteLine($"The current health of Enemy3 is {enemy3.health}.");
                        Console.WriteLine("\t");
                        break;
                }

                Console.WriteLine("Attack/Block/Heal(15 HP)");
                string input = Console.ReadLine().Trim().ToLower();

                if (input != "attack" && input != "heal" && input != "block")
                {
                    feedback = "Please write valid actions!";
                    continue;
                }

                if (input == "block")  //// ------- Blocking code, this is where the player blocks and the enemies attack
                {

                    player.blocking = player.Blocking();
                    player.protection = player.TakeBlocking(player.blocking);
                    feedback = $"You blocked for {player.blocking}!";

                    if (numberOFenemy == 2 && enemy.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy2.damage = enemy2.AttackDamage();

                        if (player.protection - enemy2.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy2.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! You took {enemy2.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy2.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 2 && enemy2.health <= 0)
                    {
                        enemy2.damage = 0;
                        enemy.damage = enemy.AttackDamage();

                        if (player.protection - enemy.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! You took {enemy.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    else if (numberOFenemy == 2)
                    {
                        enemy.damage = enemy.AttackDamage();
                        enemy2.damage = enemy2.AttackDamage();

                        if (player.protection - enemy.damage - enemy2.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage + enemy2.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! You took {enemy.damage + enemy2.damage - player.protection} damage!";

                        }

                        if (player.protection - enemy.damage - enemy2.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 3 && enemy2.health <= 0 && enemy3.health <= 0)
                    {
                        enemy2.damage = 0;
                        enemy3.damage = 0;
                        enemy.damage = enemy.AttackDamage();

                        if (player.protection - enemy.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! You took {enemy.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 3 && enemy.health <= 0 && enemy2.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy2.damage = 0;
                        enemy3.damage = enemy3.AttackDamage();

                        if (player.protection - enemy3.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy3.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy3 dealt {enemy3.damage} damage! You took {enemy3.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy3.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy3 dealt {enemy3.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 3 && enemy.health <= 0 && enemy3.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy3.damage = 0;
                        enemy2.damage = enemy2.AttackDamage();

                        if (player.protection - enemy2.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy2.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! You took {enemy2.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy2.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }
                    if (numberOFenemy == 3 && enemy.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy2.damage = enemy2.AttackDamage();
                        enemy3.damage = enemy3.AttackDamage();

                        if (player.protection - enemy2.damage - enemy3.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy2.damage + enemy3.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage! You took {enemy2.damage + enemy3.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy2.damage - enemy3.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 3 && enemy2.health <= 0)
                    {
                        enemy2.damage = 0;
                        enemy.damage = enemy.AttackDamage();
                        enemy3.damage = enemy3.AttackDamage();

                        if (player.protection - enemy.damage - enemy3.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage + enemy3.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy3 dealt {enemy3.damage} damage! You took {(enemy.damage + enemy3.damage) - player.protection} damage!";

                        }

                        if (player.protection - enemy.damage - enemy3.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy3 dealt {enemy3.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 3 && enemy3.health <= 0)
                    {
                        enemy3.damage = 0;
                        enemy.damage = enemy.AttackDamage();
                        enemy2.damage = enemy2.AttackDamage();

                        if (player.protection - enemy.damage - enemy2.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage + enemy2.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! You took {enemy.damage + enemy2.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy.damage - enemy2.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! You took 0 damage!";

                        }
                        continue;
                    }

                    else if (numberOFenemy == 3)
                    {
                        enemy.damage = enemy.AttackDamage();
                        enemy2.damage = enemy2.AttackDamage();
                        enemy3.damage = enemy3.AttackDamage();

                        if (player.protection - enemy.damage - enemy2.damage - enemy3.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage + enemy2.damage + enemy3.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage! You took {enemy.damage + enemy2.damage + enemy3.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy.damage - enemy2.damage - enemy3.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }

                    if (numberOFenemy == 1)
                    {
                        enemy.damage = enemy.AttackDamage();

                        if (player.protection - enemy.damage <= -1)
                        {
                            player.health = player.TakeDamage(enemy.damage - player.protection);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! You took {enemy.damage - player.protection} damage!";
                        }

                        if (player.protection - enemy.damage >= 0)
                        {
                            player.health = player.TakeDamage(0);
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! You took 0 damage!";
                        }
                        continue;
                    }


                }

                if (input == "heal") // -------------------------- Healing code, this is where the player heals and the enemies attack
                {
                    if (player.health >= 100)
                    {
                        feedback = "You cannot heal when you are max HP!";
                        continue;
                    }

                    player.healing = player.Healing();
                    player.health = player.TakeHealing(player.healing);
                    feedback = $"You healed {player.healing}! You are now {player.health} HP!";

                    if (numberOFenemy == 2 && enemy.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy2.damage = enemy2.AttackDamage();
                        player.health = player.TakeDamage(enemy2.damage);
                        damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                        continue;
                    }
                    else if (numberOFenemy == 2 && enemy2.health <= 0)
                    {
                        enemy2.damage = 0;
                        enemy.damage = enemy.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                        continue;
                    }
                    else if (numberOFenemy == 2)
                    {
                        enemy.damage = enemy.AttackDamage();
                        enemy2.damage = enemy2.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        player.health = player.TakeDamage(enemy2.damage);
                        damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage!";
                        continue;
                    }
                    if (numberOFenemy == 3 && enemy.health <= 0 && enemy2.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy2.damage = 0;
                        enemy3.damage = enemy3.AttackDamage();
                        player.health = player.TakeDamage(enemy3.damage);
                        damageDEALTbyENEMY = $"Enemy3 dealt {enemy3.damage} damage!";
                        continue;
                    }

                    else if (numberOFenemy == 3 && enemy.health <= 0 && enemy3.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy3.damage = 0;
                        enemy2.damage = enemy2.AttackDamage();
                        player.health = player.TakeDamage(enemy2.damage);
                        damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                        continue;
                    }

                    else if (numberOFenemy == 3 && enemy2.health <= 0 && enemy3.health <= 0)
                    {
                        enemy2.damage = 0;
                        enemy3.damage = 0;
                        enemy.damage = enemy.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                        continue;
                    }
                    else if (numberOFenemy == 3 && enemy.health <= 0)
                    {
                        enemy.damage = 0;
                        enemy2.damage = enemy2.AttackDamage();
                        enemy3.damage = enemy3.AttackDamage();
                        player.health = player.TakeDamage(enemy2.damage);
                        player.health = player.TakeDamage(enemy3.damage);
                        damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage and Enemy3 dealt {enemy3.damage}!";
                        continue;
                    }

                    else if (numberOFenemy == 3 && enemy2.health <= 0)
                    {
                        enemy2.damage = 0;
                        enemy.damage = enemy.AttackDamage();
                        enemy3.damage = enemy3.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        player.health = player.TakeDamage(enemy3.damage);
                        damageDEALTbyENEMY = $"Enemy dealt {enemy.damage} damage and Enemy3 dealt {enemy3.damage}!";
                        continue;
                    }

                    else if (numberOFenemy == 3 && enemy3.health <= 0)
                    {
                        enemy3.damage = 0;
                        enemy.damage = enemy.AttackDamage();
                        enemy2.damage = enemy2.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        player.health = player.TakeDamage(enemy2.damage);
                        damageDEALTbyENEMY = $"Enemy dealt {enemy.damage} damage and Enemy2 dealt {enemy2.damage}!";
                        continue;
                    }


                    else if (numberOFenemy == 3)
                    {
                        enemy.damage = enemy.AttackDamage();
                        enemy2.damage = enemy2.AttackDamage();
                        enemy3.damage = enemy3.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        player.health = player.TakeDamage(enemy2.damage);
                        player.health = player.TakeDamage(enemy3.damage);
                        damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        continue;
                    }

                    if (numberOFenemy == 1)
                    {
                        enemy.damage = enemy.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);
                        damageDEALTbyENEMY = $"The enemy dealt {enemy.damage} damage!";
                        continue;
                    }
                }

                //------------------------------

                Console.WriteLine("[Enemy1/Enemy2/Enemy3]");
                string input2 = Console.ReadLine().Trim().ToLower();

                feedback = input2 switch
                {
                    "player1" when input == "attack" => $"You can't attack yourself!",
                    "enemy2" or "enemy3" when numberOFenemy == 1 => $"There is only 1 enemy!",
                    "enemy1" when enemy.health <= 0 => "Enemy1 is dead!",
                    "enemy2" when enemy2.health <= 0 => "Enemy2 is dead!",
                    "enemy3" when enemy3.health <= 0 => "Enemy3 is dead!",
                    "enemy3" when numberOFenemy == 2 => $"There is only 2 enemies!",
                    _ => null,
                };

                if (feedback != null)
                {
                    damageDEALTbyENEMY = "";
                    continue;
                }

                //--------------------------------------------------------------------------------------------------------- Attack when there is 1 enemy
                if (input == "attack" && numberOFenemy == 1)
                {
                    if (input2 != "enemy1")
                    {
                        feedback = "Please write a valid enemy!";
                        continue;
                    }

                    damageDEALTbyENEMY = ""; /* Preventing the damage dealt by enemy to be shown when the player attacks an enemy that is dead */


                    if (input2 == "enemy1" && enemy.health > 0)
                    {
                        player.damage = player.AttackDamage();
                        enemy.health = enemy.TakeDamage(player.damage);

                        if (enemy.health <= 0)
                        {
                            enemy.damage = 0;
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now dead!";
                            damageDEALTbyENEMY = "";
                            continue;
                        }

                        enemy.damage = enemy.AttackDamage();
                        player.health = player.TakeDamage(enemy.damage);

                        feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!";
                        damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                        continue;
                    }

                }
                //---------------------------------------------------------------------------------------------------------

                //--------------------------------------------------------------------------------------------------------- Attack when there is 2 enemies

                if (input == "attack" && numberOFenemy == 2)
                {
                    if (input2 != "enemy1" && input2 != "enemy2")
                    {
                        feedback = "Please write a valid enemy!";
                        continue;
                    }

                    damageDEALTbyENEMY = ""; /* Preventing the damage dealt by enemy to be shown when the player attacks an enemy that is dead */


                    if (input2 == "enemy1" && enemy.health > 0)
                    {
                        player.damage = player.AttackDamage();
                        enemy.health = enemy.TakeDamage(player.damage); /* Enemy takes damage from player */

                        if (enemy.health <= 0) /* If enemy1 is hit and dies, enemy1 damage is set to 0 */
                        {
                            enemy.damage = 0;
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now dead!";

                            if (enemy2.health > 0) /* Enemy2 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy2.damage = enemy2.AttackDamage();
                                player.health = player.TakeDamage(enemy2.damage);
                                damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                            }
                        }

                        if (enemy2.health > 0 && enemy.health > 0) /* If both enemies are alive, they both attack the player */
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!";
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage!";
                        }

                        if (enemy.health > 0 && enemy2.health <= 0)
                        {
                            enemy.damage = enemy.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!"; /* If enemy1 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                        }
                        continue;
                    }

                    if (input2 == "enemy2" && enemy2.health > 0)
                    {
                        player.damage = player.AttackDamage();
                        enemy2.health = enemy2.TakeDamage(player.damage); /* Enemy2 takes damage from player */

                        if (enemy2.health <= 0) /* If enemy2 is hit and dies, enemy2 damage is set to 0 */
                        {
                            enemy2.damage = 0;
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now dead!";

                            if (enemy.health > 0) /* Enemy1 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy.damage = enemy.AttackDamage();
                                player.health = player.TakeDamage(enemy.damage);
                                damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                            }
                        }

                        if (enemy2.health > 0 && enemy.health > 0) /* If both enemies are alive, they both attack the player */
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now {enemy2.health} health!";
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage!";
                        }

                        if (enemy2.health > 0 && enemy.health <= 0)
                        {
                            enemy2.damage = enemy2.AttackDamage();
                            player.health = player.TakeDamage(enemy2.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now {enemy2.health} health!"; /* If enemy2 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                        }
                        continue;
                    }


                }

                //---------------------------------------------------------------------------------------------------------

                //--------------------------------------------------------------------------------------------------------- Attack when there is 3 enemies
                if (input == "attack" && numberOFenemy == 3)
                {
                    if (input2 != "enemy1" && input2 != "enemy2" && input2 != "enemy3")
                    {
                        feedback = "Please write a valid enemy!";
                        continue;
                    }

                    damageDEALTbyENEMY = ""; /* Preventing the damage dealt by enemy to be shown when the player attacks an enemy that is dead */

                    if (input2 == "enemy1" && enemy.health > 0)
                    {
                        player.damage = player.AttackDamage();
                        enemy.health = enemy.TakeDamage(player.damage); /* Enemy takes damage from player */

                        if (enemy.health <= 0) /* If enemy1 is hit and dies, enemy1 damage is set to 0 */
                        {
                            enemy.damage = 0;
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now dead!";

                            if (enemy2.health > 0 && enemy3.health <= 0) /* Enemy2 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy2.damage = enemy2.AttackDamage();
                                player.health = player.TakeDamage(enemy2.damage);
                                damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                            }
                            if (enemy3.health > 0 && enemy2.health <= 0) /* Enemy3 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy3.damage = enemy3.AttackDamage();
                                player.health = player.TakeDamage(enemy3.damage);
                                damageDEALTbyENEMY = $"Enemy3 dealt {enemy3.damage} damage!";
                            }
                            if (enemy2.health > 0 && enemy3.health > 0) /* If both enemies are alive, they both attack the player */
                            {
                                enemy2.damage = enemy2.AttackDamage();
                                enemy3.damage = enemy3.AttackDamage();
                                player.health = player.TakeDamage(enemy2.damage);
                                player.health = player.TakeDamage(enemy3.damage);
                                damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                            }
                        }

                        if (enemy2.health > 0 && enemy.health > 0 && enemy3.health > 0) /* If three enemies are alive, they all attack the player */
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            player.health = player.TakeDamage(enemy3.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!";
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }

                        if (enemy.health > 0 && enemy2.health <= 0 && enemy3.health <= 0)
                        {
                            enemy.damage = enemy.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!"; /* If enemy1 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                        }
                        if (enemy.health > 0 && enemy2.health > 0 && enemy3.health <= 0)
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            player.health = player.TakeDamage(enemy2.damage);
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!"; /* If enemy1 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage!";
                        }
                        if (enemy.health > 0 && enemy2.health <= 0 && enemy3.health > 0)
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy3.damage);
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy1 is now {enemy.health} health!"; /* If enemy1 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }
                        continue;
                    }

                    if (input2 == "enemy2" && enemy2.health > 0)
                    {
                        player.damage = player.AttackDamage();
                        enemy2.health = enemy2.TakeDamage(player.damage); /* Enemy takes damage from player */

                        if (enemy2.health <= 0) /* If enemy2 is hit and dies, enemy2 damage is set to 0 */
                        {
                            enemy2.damage = 0;
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now dead!";

                            if (enemy.health > 0 && enemy3.health <= 0) /* Enemy1 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy.damage = enemy.AttackDamage();
                                player.health = player.TakeDamage(enemy.damage);
                                damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                            }
                            if (enemy3.health > 0 && enemy.health <= 0) /* Enemy3 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy3.damage = enemy3.AttackDamage();
                                player.health = player.TakeDamage(enemy3.damage);
                                damageDEALTbyENEMY = $"Enemy3 dealt {enemy3.damage} damage!";
                            }
                            if (enemy.health > 0 && enemy3.health > 0) /* If both enemies are alive, they both attack the player */
                            {
                                enemy.damage = enemy.AttackDamage();
                                enemy3.damage = enemy3.AttackDamage();
                                player.health = player.TakeDamage(enemy.damage);
                                player.health = player.TakeDamage(enemy3.damage);
                                damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                            }
                        }

                        if (enemy2.health > 0 && enemy.health > 0 && enemy3.health > 0) /* If three enemies are alive, they all attack the player */
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            player.health = player.TakeDamage(enemy3.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now {enemy2.health} health!";
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }

                        if (enemy2.health > 0 && enemy.health <= 0 && enemy3.health <= 0)
                        {
                            enemy2.damage = enemy2.AttackDamage();
                            player.health = player.TakeDamage(enemy2.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now {enemy2.health} health!"; /* If enemy2 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                        }

                        if (enemy2.health > 0 && enemy.health > 0 && enemy3.health <= 0)
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            player.health = player.TakeDamage(enemy2.damage);
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now {enemy2.health} health!"; /* If enemy2 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! Enemy1 dealt {enemy.damage} damage!";
                        }
                        if (enemy2.health > 0 && enemy.health <= 0 && enemy3.health > 0)
                        {
                            enemy2.damage = enemy2.AttackDamage();
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy3.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy2 is now {enemy2.health} health!"; /* If enemy2 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }
                        continue;
                    }

                    if (input2 == "enemy3" && enemy3.health > 0)
                    {
                        player.damage = player.AttackDamage();
                        enemy3.health = enemy3.TakeDamage(player.damage); /* Enemy takes damage from player */

                        if (enemy3.health <= 0) /* If enemy3 is hit and dies, enemy3 damage is set to 0 */
                        {
                            enemy3.damage = 0;
                            feedback = $"You dealt {player.damage} damage, Enemy3 is now dead!";

                            if (enemy.health > 0 && enemy2.health <= 0) /* Enemy1 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy.damage = enemy.AttackDamage();
                                player.health = player.TakeDamage(enemy.damage);
                                damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage!";
                            }
                            if (enemy2.health > 0 && enemy.health <= 0) /* Enemy2 only hits the player if it is alive, if it is dead it does not hit the player */
                            {
                                enemy2.damage = enemy2.AttackDamage();
                                player.health = player.TakeDamage(enemy2.damage);
                                damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage!";
                            }
                            if (enemy.health > 0 && enemy2.health > 0) /* If both enemies are alive, they both attack the player */
                            {
                                enemy.damage = enemy.AttackDamage();
                                enemy2.damage = enemy2.AttackDamage();
                                player.health = player.TakeDamage(enemy.damage);
                                player.health = player.TakeDamage(enemy2.damage);
                                damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage!";
                            }
                        }

                        if (enemy2.health > 0 && enemy.health > 0 && enemy3.health > 0) /* If three enemies are alive, they all attack the player */
                        {
                            enemy.damage = enemy.AttackDamage();
                            enemy2.damage = enemy2.AttackDamage();
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            player.health = player.TakeDamage(enemy3.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy3 is now {enemy3.health} health!";
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }

                        if (enemy3.health > 0 && enemy.health <= 0 && enemy2.health <= 0)
                        {
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy3.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy3 is now {enemy3.health} health!"; /* If enemy3 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy3 dealt {enemy3.damage} damage!";
                        }

                        if (enemy3.health > 0 && enemy.health > 0 && enemy2.health <= 0)
                        {
                            enemy3.damage = enemy3.AttackDamage();
                            enemy.damage = enemy.AttackDamage();
                            player.health = player.TakeDamage(enemy3.damage);
                            player.health = player.TakeDamage(enemy.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy3 is now {enemy3.health} health!"; /* If enemy3 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy1 dealt {enemy.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }
                        if (enemy3.health > 0 && enemy.health <= 0 && enemy2.health > 0)
                        {
                            enemy2.damage = enemy2.AttackDamage();
                            enemy3.damage = enemy3.AttackDamage();
                            player.health = player.TakeDamage(enemy3.damage);
                            player.health = player.TakeDamage(enemy2.damage);
                            feedback = $"You dealt {player.damage} damage, Enemy3 is now {enemy3.health} health!"; /* If enemy3 isn't dead set the feedback to show how much health it has left */
                            damageDEALTbyENEMY = $"Enemy2 dealt {enemy2.damage} damage! Enemy3 dealt {enemy3.damage} damage!";
                        }
                        continue;
                    }

                }
                //---------------------------------------------------------------------------------------------------------
                enemy.TakeDamage(player.damage);
                player.TakeDamage(enemy.damage);
                player.TakeHealing(player.healing);
                player.TakeBlocking(player.blocking);
            }

            if (!PlayAgain())
            {
                Console.WriteLine("Thank you for playing!");
                break;
            }

        }
    }





    private static bool PlayAgain()
    {
        while (true)
        {

            Console.WriteLine("Play again? (yes/no)");
            string answer = (Console.ReadLine() ?? "").Trim().ToLower();
            if (answer == "yes") return true;
            if (answer == "no") return false;

            Console.WriteLine("Please write yes or no!");
        }
    }
}




