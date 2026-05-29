using Store.Enums;

namespace Store.Utility
{
    public static class OrderCalculator
    {
        public static double CalculateShipping(OrderType type)
        {
            switch (type)
            {
                case OrderType.Standard:
                    return 5;

                case OrderType.Express:
                    return 15;

                case OrderType.Pickup:
                    return 0;

                default:
                    return 0;
            }
        }
    }
}