using Application.Features.StudentManagement.Commands;
using Application.Features.StudentManagement.Quries;
using Cortex.Mediator;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Presentation.Models;
using System.Diagnostics;

namespace Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMediator _mediator;
        public HomeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Add()
        {
            Student student = new Student() { Name = "Asif", Age = 24 };
            StudentAddCommand command = new StudentAddCommand();
            command.Student = student;

            var result = await _mediator.SendCommandAsync(command);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Get()
        {
            Guid id = new Guid("b4a941fa-083a-4e20-9f18-9d15c630d655");
            GetStudentById query = new GetStudentById();
            query.Id = id;

            var result = await _mediator.SendCommandAsync(query);
            return RedirectToAction("Index");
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
    }
}
