using Store.Enums;
using Store.Utility;

namespace Store.Models
{
    public class Order
    {
        public int OrderId;
        public string CustomerName;
        public OrderType Type;
        public double Price;

        public Order(int orderId, string customerName)
        {
            OrderId = orderId;
            CustomerName = customerName;
            Type = OrderType.Standard;
            Price = 0;
        }

        public Order(int orderId, string customerName, OrderType type, double price)
        {
            OrderId = orderId;
            CustomerName = customerName;
            Type = type;
            Price = price;
        }

        public double CalculateTotal()
        {
            return Price;
        }

        public double CalculateTotal(bool includeShipping)
        {
            if (includeShipping)
            {
                return Price + OrderCalculator.CalculateShipping(Type);
            }

            return Price;
        }

        public void DisplayOrder()
        {
            Console.WriteLine("Order ID: " + OrderId);
            Console.WriteLine("Customer: " + CustomerName);
            Console.WriteLine("Order Type: " + Type);
            Console.WriteLine("Price: $" + Price);
            Console.WriteLine("Total with shipping: $" + CalculateTotal(true));
            Console.WriteLine();
        }
    }
}