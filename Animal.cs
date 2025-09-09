using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalApp
{
    internal class Animal
    {
        private string name;
        private string species;
        private string description;
        private string noise;

        //Constructor
        public Animal()
        {
            name = "unknown";
            species = "None specified";
            noise = "Awoooooooo!";
        }
        public Animal(string mySpecies)
        {
            species = mySpecies;
            noise = "Awoooooooo!";
        }
        public Animal(string mySpecies, string myName)
        {
            species = mySpecies;
            name = myName;
        }
        public Animal(string mySpecies, string myName, string myNoise)
        {
            species = mySpecies;
            name = myName;
            noise = myNoise;
        }
        public string Species
        {
            get { return species; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string makeNoise()
        {
            //Console.WriteLine(noise);
            return noise;
        }

        public string makeNoise(int howManyTimes)
        {
            int count = 0;
            while (count < howManyTimes)
            {
                //Console.WriteLine(noise);
                count++;
            }
            return noise;
        }

    }
}
