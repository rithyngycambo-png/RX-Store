using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime ExpireDate { get; set; }
    }
}
