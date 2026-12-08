using Layered_BP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Layered_BP.Service
{
    internal class CartService
    {
        private readonly ToyService _toyService;
        private readonly UserService _userService;
        private readonly SalesService _saleService;
        private readonly HistoryService _historyService;

        public List<CartModel> CartItems;

        public CartService(ToyService toyService, UserService userService,
                           SalesService saleService, HistoryService historyService)
        {
            _toyService = toyService;
            _userService = userService;
            _saleService = saleService;
            _historyService = historyService;
            CartItems = new List<CartModel>();
        }

        public void ClearCart()
        {
            CartItems.Clear();
        }

        public string AddToCart(ToyModel toy, int quantity)
        {
            if (toy == null)
                return "Toy not found.";

            ToyModel freshToy = _toyService.FindToy(toy.GetToyName());
            if (freshToy == null)
                return "Toy not found.";

            if (freshToy.GetStock() == 0)
                return "Sorry, This toy is out of stock.";

            if (quantity <= 0)
                return "Invalid quantity.";

            if (quantity > freshToy.GetStock())
                return "Not enough stock. Max available: " + freshToy.GetStock();

            foreach (CartModel item in CartItems)
            {
                if (item.t.GetToyName() == freshToy.GetToyName())
                {
                    if (item.GetQuantity() + quantity > freshToy.GetStock())
                        return "Total in cart would exceed stock!";

                    item.t.SetStock(freshToy.GetStock());
                    item.SetQuantity(item.GetQuantity() + quantity);
                    return "Updated cart quantity!";
                }
            }

            CartItems.Add(new CartModel(freshToy, quantity));
            return quantity + "x " + freshToy.GetToyName() + " added to cart!";
        }

        public List<CartModel> GetCartItems()
        {
            return CartItems;
        }

        public float CalculateCartTotal()
        {
            float total = 0;
            foreach (CartModel item in CartItems)
            {
                total += item.t.GetPrice() * item.GetQuantity();
            }
            return total;
        }

        public bool RemoveItemAt(int index)
        {
            if (index < 0 || index >= CartItems.Count)
                return false;

            CartItems.RemoveAt(index);
            return true;
        }

        public float CalculateMembershipDiscount(CustomerModel user, float subtotal)
        {
            if (user == null)
                return 0;

            if (user.GetMembership() == "Gold")
                return subtotal * 0.10f;
            else if (user.GetMembership() == "Silver")
                return subtotal * 0.05f;

            return 0;
        }

        public float CalculateTax(float afterDiscount)
        {
            return afterDiscount * 0.05f;
        }

        public float CalculateGrandTotal(CustomerModel user, out float subtotal, out float memberDiscount, out float tax)
        {
            subtotal = CalculateCartTotal();
            memberDiscount = CalculateMembershipDiscount(user, subtotal);
            float afterDiscount = subtotal - memberDiscount;
            tax = CalculateTax(afterDiscount);
            return afterDiscount + tax;
        }

        public bool Checkout(CustomerModel loggedInUser, string date, out string message)
        {
            if (CartItems.Count == 0)
            {
                message = "Your cart is empty. Nothing to checkout.";
                return false;
            }

            if (loggedInUser == null)
            {
                message = "User not found.";
                return false;
            }

            foreach (CartModel item in CartItems)
            {
                ToyModel currentToy = _toyService.FindToy(item.t.GetToyName());
                if (currentToy == null || currentToy.GetStock() < item.GetQuantity())
                {
                    message = "Insufficient live stock for " + item.t.GetToyName() + ". Checkout aborted.";
                    return false;
                }
            }

            float subtotal;
            float memberDiscount;
            float tax;
            float grandTotal = CalculateGrandTotal(loggedInUser, out subtotal, out memberDiscount, out tax);

            foreach (CartModel item in CartItems)
            {
                ToyModel currentToy = _toyService.FindToy(item.t.GetToyName());
                _toyService.RestockToy(currentToy, -item.GetQuantity());

                _historyService.AddRecord(new HistoryModel(
                    loggedInUser.GetUserID(),
                    currentToy.GetToyName(),
                    currentToy.GetPrice(),
                    item.GetQuantity(),
                    date));

                _saleService.AddSale(new SalesModel(
                    date,
                    currentToy.GetToyName(),
                    item.GetQuantity(),
                    currentToy.GetPrice() * item.GetQuantity()));
            }

            _userService.UpdateMembership(loggedInUser, grandTotal);
            CartItems.Clear();

            message = "Purchase successful! Thank you, " + loggedInUser.GetUserName() + "!";
            return true;
        }
    }
}