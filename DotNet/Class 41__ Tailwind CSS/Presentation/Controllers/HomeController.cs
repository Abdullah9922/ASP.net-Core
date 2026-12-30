using Application.Features.ProductManagement.Commands;
using Application.Features.ProductManagement.Queries;
using Cortex.Mediator;
using Demo.Application.Features.ProductManagement.Queries;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;
using System.Diagnostics;

namespace Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IMediator _mediator;

        public HomeController( ILogger<HomeController> logger,
            IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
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
            Product p = new Product() { Name = "Test" , Price = 100};
            ProductAddCommand command = new ProductAddCommand();
            command.Product = p;

            var temp = await _mediator.SendCommandAsync(command);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> TestQuery()
        {
            var Id =  new Guid("0086f00a-0623-4e7d-8fa3-1a198a83be54");

            var query = new GetProductByIdQurey() { Id = Id};
            var product = await _mediator.SendQueryAsync(query);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> TestQuerySP()
        {
            var query = new GetAllProductsByPagingSPQuery
            {
                Name = "2",
                PriceFrom = null,
                PriceTo = null,
                SortText = "Id asc",
                PageIndex = 1,
                PageSize = 10
            };
            var result = await _mediator.SendQueryAsync(query);
            return RedirectToAction("Index");
        }
    }
}
