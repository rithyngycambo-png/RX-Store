using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store
{
    public class Staff
    {
        public int StaffID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }
        public DateTime DOB { get; set; }
        public DateTime Start { get; set; }
        public DateTime Stop { get; set; }
        public decimal Salary { get; set; }
        public string Address { get; set; }
    }
}
