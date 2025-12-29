using Microsoft.AspNetCore.Mvc;
using PlantToxicityApp.Models;
using PlantToxicityApp.Services;
using System.Text.Json;

namespace PlantToxicityApp.Controllers
{
    public class ClassifierController : Controller
    {
        private readonly PlantToxicityService _toxicityService;

        public ClassifierController(PlantToxicityService toxicityService)
        {
            _toxicityService = toxicityService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Analyze(string name, string family, string symptoms)
        {
            var prediction = _toxicityService.Predict(name, family, symptoms);
            
            ViewBag.Name = name;
            ViewBag.Family = family;
            ViewBag.Symptoms = symptoms;
            
            return View("Result", prediction);
        }

        [HttpPost]
        public IActionResult Save(string name, bool isToxicDog, bool isToxicCat, bool isToxicHorse)
        {
            var savedPlantsJson = HttpContext.Session.GetString("SavedPlants");
            var savedPlants = string.IsNullOrEmpty(savedPlantsJson) 
                ? new List<SavedPlant>() 
                : JsonSerializer.Deserialize<List<SavedPlant>>(savedPlantsJson);
            if (savedPlants == null) savedPlants = new List<SavedPlant>();

            savedPlants.Add(new SavedPlant { 
                Name = name, 
                IsToxicDog = isToxicDog, 
                IsToxicCat = isToxicCat, 
                IsToxicHorse = isToxicHorse 
            });
            
            HttpContext.Session.SetString("SavedPlants", JsonSerializer.Serialize(savedPlants));
            
            return RedirectToAction("Saved");
        }

        public IActionResult Saved()
        {
            var savedPlantsJson = HttpContext.Session.GetString("SavedPlants");
            var savedPlants = string.IsNullOrEmpty(savedPlantsJson) 
                ? new List<SavedPlant>() 
                : JsonSerializer.Deserialize<List<SavedPlant>>(savedPlantsJson);
            if (savedPlants == null) savedPlants = new List<SavedPlant>();
                
            return View(savedPlants);
        }
    }
}
