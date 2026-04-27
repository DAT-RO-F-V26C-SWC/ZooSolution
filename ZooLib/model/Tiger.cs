using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooLib.model
{
    public class Tiger : Animal
    {
        // instans felter

        // konstruktør
        public Tiger() : base()
        {
        }

        public Tiger(string name, string gender) : base(name, gender)
        {
        }

        // properties


        // metoder
        public override string ToString()
        {
            return base.ToString();
        }


        //// uden polimorfi
        //public string Eat()
        //{
        //    return "jeg spiser alle slags dyr også pandaer";
        //}

        // med polimorfi
        public override string Eat()
        {
            return "jeg spiser alle slags dyr også pandaer";
        }

    }
}
