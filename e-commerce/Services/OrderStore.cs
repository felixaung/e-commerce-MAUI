using e_commerce.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_commerce.Services
{
    public static class OrderStore
    {
        private static int nextOrderId = 1;

        public static ObservableCollection<OrderList> Orders { get; } = new();

        public static void Add(OrderList order)
        {
            order.Id = nextOrderId++;
            Orders.Insert(0, order);
        }
    }
}
