using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooLib.model
{
    public class Panda : Animal
    {
        // instans felter

        // konstruktør
        public Panda() : base()
        {
        }

        public Panda(string name, string gender) : base(name, gender)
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
        //    return "jeg spiser bambus";
        //}

        // med polimorfi
        public override string Eat()
        {
            return "jeg spiser bambus";
        }

    }
    }
