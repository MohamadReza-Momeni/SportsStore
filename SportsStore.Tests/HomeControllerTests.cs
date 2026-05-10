using Microsoft.AspNetCore.Mvc;
using Moq;
using SportsStore.Controllers;
using SportsStore.Models;

namespace SportsStore.Tests
{
    public class HomeControllerTests
    {
        [Fact]
        public void Can_Use_Repository()
        {
            //Arrange
            Mock<IStoreRepository> mock = new();
            mock.Setup(m => m.Products).Returns((new Product[]{
                new() {ProductID = 1, Name = "P1"},
                new() {ProductID = 2, Name = "P2"}
            }).AsQueryable<Product>);

            HomeController controller = new(mock.Object);

            //Act
            IEnumerable<Product>? results = (controller.Index() as ViewResult)?.ViewData.Model as IEnumerable<Product>;

            //Assert
            Product [] prodArray = results?.ToArray() ?? Array.Empty<Product>();
            Assert.Equal(2, prodArray.Length);
            Assert.Equal("P1", prodArray[0].Name);
            Assert.Equal("P2", prodArray[1].Name);
        }
        [Fact]
        public void Can_Paginate()
        {
            //Arange
            Mock<IStoreRepository> mock = new();
            mock.Setup(m => m.Products).Returns((new Product[]
            {
                new() {ProductID = 1, Name = "P1"},
                new() {ProductID = 2, Name = "P2"},
                new() {ProductID = 3, Name = "P3"},
                new() {ProductID = 4, Name = "P4"},
                new() {ProductID = 5, Name = "P5"}
            }).AsQueryable<Product>);

            HomeController controller = new(mock.Object)
            {
                pageSize = 3
            };

            //Act
            IEnumerable<Product> result = 
                (controller.Index(2) as ViewResult)?.ViewData.Model
                    as IEnumerable<Product> 
                        ?? [];

            //Assert
            Product[] prodArray = [.. result];
            Assert.Equal(2, prodArray.Length);
            Assert.Equal("P4", prodArray[0].Name);
            Assert.Equal("P5", prodArray[1].Name);
        }
    }
}