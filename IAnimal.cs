using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    interface IAnimal
    {
        HouseType HouseType { get; set; }

        void GetDetails();
        string MakeSound();
    }
}
