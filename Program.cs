using Store.Enums;
using Store.Models;
using Store.Utility;

namespace Store
{
    class Program
    {
        static void Main()
        {
            OrderManager manager = new OrderManager();

            Order order1 = new Order(1, "Anin", OrderType.Express, 100);
            Order order2 = new Order(2, "Futa", OrderType.Standard, 50);

            manager.AddOrder(order1);
            manager.AddOrder(order2);

            Console.WriteLine("All Orders:");
            manager.DisplayAllOrders();

            Order foundOrder = manager.FindOrderById(1);

            if (foundOrder != null)//null= empty
            {
                Console.WriteLine("Found Order:");
                foundOrder.DisplayOrder();
            }

            double shipping = OrderCalculator.CalculateShipping(order1.Type);
            Console.WriteLine("Shipping for order1: $" + shipping);
        }
    }
}