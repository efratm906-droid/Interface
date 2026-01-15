using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    internal class Cat:IAnimal
    {
        public HouseType HouseType { get; set; } = HouseType.street;

        public void GetDetails()
        {
            Console.WriteLine(MakeSound() + "I live in:" + HouseType);
        }

        public string MakeSound()
        {
            return "Miahu";
        }

      
    }
}
