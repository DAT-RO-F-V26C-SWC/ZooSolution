using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooLib.model
{
    public class ZooAnimals : IZooAnimals
    {
        // instans felter
        private string _name;


        // aggregering
        private List<Animal> _animals;


        // konstruktør
        public ZooAnimals()
        {
            Name = "Any Zoo";
            Animals = new List<Animal>();
        }

        public ZooAnimals(string name, List<Animal> animals)
        {
            Name = name;
            Animals = animals;
        }




        // properties
        public List<Animal> Animals
        {
            get { return _animals; }
            set { _animals = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }



        //metoder
        public void Add(Animal animal)
        {
            _animals.Add(animal);
        }
        public List<Animal> ListAll()
        {
            return new List<Animal>(_animals);
        }



        public override string ToString()
        {
            String dyreStr = "[";
            foreach (var animal in _animals)
            {
                dyreStr = dyreStr + "\n" + animal;
            }
                dyreStr = dyreStr + "\n]";
            return dyreStr;
        }
    }
}
