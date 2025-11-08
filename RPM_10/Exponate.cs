using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;

namespace RPM_10
{
    abstract class Exponate
    {
        public string Name { get; protected set; }
        public int Age { get; protected set; }
        public string Country { get; protected set; }
        public abstract string Type { get; }

        public abstract void SetParams(string name, int age, string country);

        public override string ToString()
        {
            return $"{Type}: '{Name}' возрастом {Age} из страны {Country}";
        }
    }

    class Picture : Exponate
    {
        public override string Type
        {
            get { return "Картина"; }
        }

        public override void SetParams(string name, int age, string country)
        {
            Name = name;
            Age = age;
            Country = country;
        }
    }

    class Sculpture : Exponate
    {
        public override string Type
        {
            get { return "Скульптура"; }
        }

        public override void SetParams(string name, int age, string country)
        {
            Name = name;
            Age = age;
            Country = country;
        }
    }

    class Artefact : Exponate
    {
        public override string Type
        {
            get { return "Артефакт"; }
        }

        public override void SetParams(string name, int age, string country)
        {
            Name = name;
            Age = age;
            Country = country;
        }
    }

    class Museum
    {
        public List<Exponate> exponates { get; private set; }

        public Museum()
        {
            exponates = new List<Exponate>();
        }

        public void Add(Exponate exponate)
        {
            exponates.Add(exponate);
        }

        public void Update(int n, string name, int age, string country)
        {
            if (exponates.Count > n)
            {
                exponates[n].SetParams(name, age, country);
            }
            else throw new Exception("параметр n не должен выходить за границы массива");         
        }

        public void RemoveAt(int n)
        {
            if (exponates.Count > n)
            {
                exponates.RemoveAt(n);
            }
            else throw new Exception("параметр n не должен выходить за границы массива");
        }

        public void Output(ListBox lb)
        {
            lb.ItemsSource = null;
            lb.ItemsSource = exponates;
        }
    }
}
