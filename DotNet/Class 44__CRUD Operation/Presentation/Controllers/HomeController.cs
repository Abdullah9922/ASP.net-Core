using Application.Contracts;
using Application.Features.ProductManagement.Commands;
using Application.Features.ProductManagement.Queries;
using Cortex.Mediator;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;
using System.Diagnostics;

namespace Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMediator _mediatior;

        public HomeController(IMediator meaditor)
        {
            _mediatior = meaditor ;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public async Task<IActionResult> TestCommand()
        {
            Product p = new Product() { Name = "Mobile", Price = 20000 };
            ProductAddCommand command = new ProductAddCommand();
            command.Product = p;

            var temp = await _mediatior.SendCommandAsync(command);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> TestQuery()
        {
            Guid id = new Guid("1a62c635-7ed0-48e9-b178-4fc67fd8cd56");
            GetProductByIdQuery query = new GetProductByIdQuery();
            query.Id = id;
            var product = await _mediatior.SendQueryAsync(query);
            return RedirectToAction("Index");
        }
    }
}
