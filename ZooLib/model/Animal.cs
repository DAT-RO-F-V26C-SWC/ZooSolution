using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ZooLib.model
{
    public class Animal
    {
        // instans felter
        private string _name;
        private string _gender;

        // konstruktør
        public Animal()
        {
            _name = "";
            _gender = "";
        }
        public Animal(string name, string gender)
        {
            _name = name;
            _gender = gender;
        }

        // properties
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Gender
        {
            get { return _gender; }
            set { _gender = value; }
        }




        // metoder
        public override string ToString()
        {
            return "Name= " + _name + ", Gender= " + _gender;
        }

        //// uden polimorfi
        //public string Eat()
        //{
        //    return "Animal spiser";
        //}

        // med polimorfi
        public virtual string Eat()
        {
            return "Animal spiser";
        }

    }
}
