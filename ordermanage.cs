namespace Store.Models
{
    public class OrderManager
    {
        private List<Order> orders = new List<Order>();

        public void AddOrder(Order order)
        {
            orders.Add(order);
        }

        public Order FindOrderById(int id)
        {
            foreach (Order order in orders)
            {
                if (order.OrderId == id)
                {
                    return order;
                }
            }

            return null;
        }

        public void DisplayAllOrders()
        {
            foreach (Order order in orders)
            {
                order.DisplayOrder();
            }
        }
    }
}