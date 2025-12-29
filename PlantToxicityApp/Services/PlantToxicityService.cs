using Microsoft.ML;
using PlantToxicityApp.Models;
using Microsoft.ML.Data;
using Microsoft.Extensions.ML;
using System.IO;

namespace PlantToxicityApp.Services
{
    public class PlantToxicityService
    {
        private readonly MLContext _mlContext;
        private readonly PredictionEnginePool<PlantData, PlantMulticlassPrediction> _predictionEnginePool;
        private readonly string _dataPath;
        private readonly string _modelFolderPath;

        public PlantToxicityService(IWebHostEnvironment env, PredictionEnginePool<PlantData, PlantMulticlassPrediction> predictionEnginePool)
        {
            _mlContext = new MLContext(seed: 0);
            _predictionEnginePool = predictionEnginePool;
            _dataPath = Path.Combine(env.ContentRootPath, "PlantData_Enriched.csv");
            _modelFolderPath = Path.Combine(env.ContentRootPath, "Models", "Trained");
            
            if (!Directory.Exists(_modelFolderPath))
            {
                Directory.CreateDirectory(_modelFolderPath);
            }
        }

        public void TrainModels()
        {
            if (!File.Exists(_dataPath)) return;

            IDataView dataView = _mlContext.Data.LoadFromTextFile<PlantData>(
                path: _dataPath,
                hasHeader: true,
                separatorChar: ',');

            TrainModelForAnimal(dataView, "ToxicityDog", "DogModel.zip");
            TrainModelForAnimal(dataView, "ToxicityCat", "CatModel.zip");
            TrainModelForAnimal(dataView, "ToxicityHorse", "HorseModel.zip");
        }

        private void TrainModelForAnimal(IDataView dataView, string labelColumn, string modelName)
        {
            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("Label", labelColumn)
                .Append(_mlContext.Transforms.Text.FeaturizeText("FeatName", nameof(PlantData.Name)))
                .Append(_mlContext.Transforms.Text.FeaturizeText("FeatFamily", nameof(PlantData.Family)))
                .Append(_mlContext.Transforms.Text.FeaturizeText("FeatSymptoms", nameof(PlantData.Symptoms)))
                .Append(_mlContext.Transforms.Concatenate("Features", "FeatName", "FeatFamily", "FeatSymptoms"))
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy("Label", "Features"))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel", "PredictedLabel"));

            var model = pipeline.Fit(dataView);
            _mlContext.Model.Save(model, dataView.Schema, Path.Combine(_modelFolderPath, modelName));
        }

        public PlantPrediction Predict(string name, string family, string symptoms)
        {
            var sample = new PlantData { Name = name, Family = family, Symptoms = symptoms ?? "" };
            
            var dogPrediction = _predictionEnginePool.Predict(modelName: "DogModel", example: sample);
            var catPrediction = _predictionEnginePool.Predict(modelName: "CatModel", example: sample);
            var horsePrediction = _predictionEnginePool.Predict(modelName: "HorseModel", example: sample);

            return new PlantPrediction
            {
                IsToxicDog = dogPrediction.PredictedLabel == "toxic",
                IsToxicCat = catPrediction.PredictedLabel == "toxic",
                IsToxicHorse = horsePrediction.PredictedLabel == "toxic"
            };
        }
    }

    public class PlantMulticlassPrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; }
    }
}
