using Microsoft.AspNetCore.Mvc;
using SportsStore.Models;
using SportsStore.Models.ViewModels;

namespace SportsStore.Controllers
{
    public class HomeController(IStoreRepository repo) : Controller
    {
        public int pageSize = 4;

        private readonly IStoreRepository repository = repo;

        public ViewResult Index(string? category, int productPage = 1)
            => View(new ProductsListViewModel
            {
                Products = repository.Products
                    .Where(p => category == null ||
                        p.Category == category)
                    .OrderBy(p => p.ProductID)
                    .Skip((productPage - 1) * pageSize)
                    .Take(pageSize),
                    
                PagingInfo = new PagingInfo
                {
                    CurrentPage = productPage,
                    ItemsPerPage = pageSize,
                    TotalItems = category == null ?
                        repository.Products.Count() : 
                        repository.Products
                            .Where(e => e.Category == category).Count()
                },
                CurrentCategory = category
            });
    }
}