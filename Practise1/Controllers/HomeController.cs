using Microsoft.AspNetCore.Mvc;
using Practise1.Models;
using Microsoft.EntityFrameworkCore;

namespace Practise1.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IActionResult> Index()
        {
            var cars = await _dbContext.Cars
                .Include(x => x.Category)
                .ToListAsync();

            var categories = await _dbContext.Categories.ToListAsync();

            var carModel = new HomeViewModel
            {
                Cars = cars,
                Categories = categories,
            };

            return View(carModel);
        }
    }
}
