using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using SportsStore.Models;

namespace SportsStore.Controllers
{
    public class OrderController(IOrderRepository orderRepo, Cart cartService) : Controller
    {
        private readonly IOrderRepository orderRepository = orderRepo;

        private readonly Cart cart = cartService; // Gets filled automatically because of dependecy injection

        // Get : Order/Checkout
        [HttpGet]
        public ViewResult Checkout() => View(new Order());

        // Post : Order/Checkout
        [HttpPost]
        public IActionResult Checkout(Order order)
        {
            if (cart.Lines.Count == 0)
            {
                ModelState.AddModelError("", "Sorry, your cart is empty.");
            }
            if (ModelState.IsValid)
            {
                order.Lines = cart.Lines.ToArray();
                orderRepository.SaveOrder(order);
                cart.Clear();
                return RedirectToPage("/Complete", order);
            }
            else
            {
                return View();
            }

        }
    }
}