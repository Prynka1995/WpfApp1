using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task8
{
    public enum Categories
    {
        Food,
        Apliances
    }
    public class Product
    {
        public string ProductName { get; set; }
        public int ProductCost { get; set; }
        public string ImagePath { get; set; }
        public Categories Category { get; set; }
    }
}
