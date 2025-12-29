using Microsoft.ML.Data;

namespace PlantToxicityApp.Models
{
    public class PlantData
    {
        [LoadColumn(0)]
        public string Name { get; set; }

        [LoadColumn(1)]
        public string ScientificName { get; set; }

        [LoadColumn(2)]
        public string Family { get; set; }

        [LoadColumn(3)]
        public string ToxicityDog { get; set; }

        [LoadColumn(4)]
        public string ToxicityCat { get; set; }

        [LoadColumn(5)]
        public string ToxicityHorse { get; set; }

        [LoadColumn(6)]
        public string Symptoms { get; set; }

        [LoadColumn(7)]
        public string ToxicPrinciple { get; set; }
    }

    public class PlantPrediction
    {
        public bool IsToxicDog { get; set; }
        public bool IsToxicCat { get; set; }
        public bool IsToxicHorse { get; set; }
    }

    public class SavedPlant
    {
        public string Name { get; set; }
        public bool IsToxicDog { get; set; }
        public bool IsToxicCat { get; set; }
        public bool IsToxicHorse { get; set; }
    }
}
