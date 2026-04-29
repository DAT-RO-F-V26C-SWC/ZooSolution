using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ZooLib.model
{
    public class ZooAnimalsFiles:IZooAnimals
    {


        // instans felter
        private string _name;


        // aggregering
        private List<Animal> _animals;


        // konstruktør
        public ZooAnimalsFiles()
        {
            Name = "Any Zoo";
            Animals = new List<Animal>();
            LoadFromFile();
        }

        public ZooAnimalsFiles(string name, List<Animal> animals)
        {
            Name = name;
            Animals = animals;
            LoadFromFile(); // nok ikke relevant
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
            SaveToFile();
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


        // hjælpe metoder ti fil håndterring
        private void LoadFromFile()
        {
            try
            {
                StreamReader sr = new StreamReader(@"C:\Users\PELE\DataFiler\ZooAnimalsData.json.txt");
                string jsonStr = sr.ReadLine();
                sr.Close();
                List<Animal> animals = JsonSerializer.Deserialize<List<Animal>>(jsonStr);
                _animals = animals;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Kan Ikke læse fil");
                _animals = new List<Animal>();
            }

        }

        private void SaveToFile()
        {
            String jsonStr = JsonSerializer.Serialize(_animals);
            StreamWriter sw = new StreamWriter(@"C:\Users\PELE\DataFiler\ZooAnimalsData.json.txt");
            sw.WriteLine(jsonStr);
            sw.Close();
        }
    }
}
