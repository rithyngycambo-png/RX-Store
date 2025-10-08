using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public int CustomerID { get; set; }
        public int StaffID { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string PaymentMethod { get; set; }
        public decimal InvoiceTotal { get; set; }
    }
}
