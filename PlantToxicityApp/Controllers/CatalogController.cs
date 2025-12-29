using Microsoft.AspNetCore.Mvc;
using PlantToxicityApp.Models;
using System.IO;

namespace PlantToxicityApp.Controllers
{
    public class CatalogController : Controller
    {
        private readonly string _dataPath;

        public CatalogController(IWebHostEnvironment env)
        {
            _dataPath = Path.Combine(env.ContentRootPath, "PlantData_Enriched.csv");
        }

        public IActionResult Index(string search)
        {
            var plants = new List<PlantData>();
            
            if (System.IO.File.Exists(_dataPath))
            {
                using (var reader = new StreamReader(_dataPath))
                {
                    reader.ReadLine();
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var parts = line?.Split(',');
                        if (parts != null && parts.Length >= 8)
                        {
                            var plant = new PlantData
                            {
                                Name = parts[0],
                                ScientificName = parts[1],
                                Family = parts[2],
                                ToxicityDog = parts[3],
                                ToxicityCat = parts[4],
                                ToxicityHorse = parts[5],
                                Symptoms = parts[6],
                                ToxicPrinciple = parts[7]
                            };
                            
                            if (string.IsNullOrEmpty(search) || 
                                plant.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                            {
                                plants.Add(plant);
                            }
                        }
                        if (plants.Count > 100) break;
                    }
                }
            }
            
            return View(plants);
        }
    }
}
