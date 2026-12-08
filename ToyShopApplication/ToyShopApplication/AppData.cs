using Layered_BP.Model;
using Layered_BP.Service;

namespace ToyShopApp
{
    internal static class AppData
    {
        public static ToyService Toys;
        public static UserService Users;
        public static SalesService Sales;
        public static HistoryService History;
        public static CartService Cart;

        // The customer who is logged in right now
        public static CustomerModel CurrentCustomer;

        public static void Init()
        {
            Toys = new ToyService();
            Users = new UserService();
            Sales = new SalesService();
            History = new HistoryService();
            Cart = new CartService(Toys, Users, Sales, History);
        }
    }
}