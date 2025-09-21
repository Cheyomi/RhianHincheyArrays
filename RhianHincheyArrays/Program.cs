using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RhianHincheyArrays
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] weaponNames = { "Mediblaster", "Biotic Rifle", "Storm Bow" }; //Array of strings
            int[] ammo = { 180, 15, 4 }; //Array of numbers

            int currentWeapon = 0; //Using the first weapon in the array


            Console.WriteLine("You pick up a Mediblaster!");
            ShowHUD(weaponNames, ammo, currentWeapon);
            clearText();

            Console.WriteLine("An enemy approaches! You fire the Mediblaster.");
            Fire(ammo, currentWeapon);
            clearText();

            ShowHUD(weaponNames, ammo, currentWeapon);
            clearText();

            Console.WriteLine("You reload your Mediblaster!");
            Reload(ammo, currentWeapon, 180); //200 is the value I'm giving 'max'
            clearText();

            ShowHUD(weaponNames, ammo, currentWeapon);
            clearText();

        }

        static void Reload(int[] ammo, int currentWeapon, int max) //Method needs the ammo array
        {
            ammo[currentWeapon] = max; //Max represents the maximum ammo for the weapon, this sets the ammo of the current weapon to max.
            Console.WriteLine("Reloaded to max: " + ammo[currentWeapon]); //redisplay the ammo of the current weapon
        }

        static void Fire(int[] ammo, int currentWeapon) //int currentWeapon tells the method which weapon you are firing
        {
            if (ammo[currentWeapon] > 0) //Checks if you still have ammo by 'if ammo (of current weapon) is more than 0, fire.
            {
                ammo[currentWeapon] -= 12; //If there's ammo left, subtract 12 (The amount of ammo Juno's Mediblaster can shoot at a time)
                Console.WriteLine("Shots hit! Ammo left: " + ammo[currentWeapon]); //Display the remaining ammo after subtracting
            }
            else
            {
                Console.WriteLine("Out of ammo!"); //If there's no ammo left, print 'Out of ammo!'
            }
        }
        

        static void ShowHUD(string[] names, int[] ammo, int currentWeapon)
        {
            Console.WriteLine("Current Weapon: " + names[currentWeapon]); //Displays the name of the current weapon
            Console.WriteLine("Ammo: " + ammo[currentWeapon]); //Displays the ammo of the current weapon
        }

        static void clearText()
        {
            Console.ReadKey();
            Console.Clear();
        }


    }
}
