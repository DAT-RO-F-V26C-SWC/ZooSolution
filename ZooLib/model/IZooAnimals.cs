using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooLib.model
{
    public interface IZooAnimals
    {
        public String Name { get; set; }
        public void Add(Animal animal);
        public List<Animal> ListAll();
    }
}
