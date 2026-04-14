using System.Diagnostics;
using ABCPharma.Models;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharma.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var listMedicene= new List<PhramaMedicine>
            {
                new PhramaMedicine
                {
                    MedicineName = "Paracetamol",
                    Notes = "Used for pain relief and fever reduction.",
                    ExpiryDate = DateTime.Now.AddDays(6),
                    Quantity = 100,
                    Price = 5.99m,
                    Brand = "ABC Pharma"
                },
                new PhramaMedicine
                {
                    MedicineName = "Ibuprofen",
                    Notes = "Used for pain relief, inflammation reduction, and fever reduction.",
                    ExpiryDate = DateTime.Now.AddDays(12),
                    Quantity = 50,
                    Price = 8.99m,
                    Brand = "XYZ Pharma"
                },
                new PhramaMedicine
                {
                    MedicineName = "Amoxicillin",
                    Notes = "Used for treating bacterial infections.",
                    ExpiryDate = DateTime.Now.AddDays(45),
                    Quantity = 200,
                    Price = 12.99m,
                    Brand = "ABC Pharma"
                },
                 new PhramaMedicine
                {
                    MedicineName = "Cetirizine",
                    Notes = "Used for relieving allergy symptoms.",
                    ExpiryDate = DateTime.Now.AddDays(60),
                    Quantity = 150,
                    Price = 6.99m,
                    Brand = "XYZ Pharma"
                },
                new PhramaMedicine
                    {
                        MedicineName = "Metformin",
                        Notes = "Used for managing type 2 diabetes.",
                        ExpiryDate = DateTime.Now.AddDays(100),
                        Quantity = 9,
                        Price = 9.99m,
                        Brand = "ABC Pharma"
                    }
            };
            return View(listMedicene);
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
