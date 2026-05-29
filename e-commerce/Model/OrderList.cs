using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_commerce.Model
{
    public class OrderList
    {
        public int Id { get; set; }

        public decimal Total { get; set; }

        public string Status { get; set; }=string.Empty;


    }
}
