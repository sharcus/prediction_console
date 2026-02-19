using Microsoft.ML;
using PredictionSample;

var mlContext = new MLContext(seed: 1);

var matches = new List<MatchData>
{
    // Playday 1
     new MatchData("FCB", 3, 0, "MNU"),
     new MatchData("INT", 4, 1, "LEV"),

    // Playday 2
    new MatchData("FCB", 1, 1, "INT"),
    new MatchData("MNU", 1, 3, "LEV"),

    // Playday 3
    new MatchData("INT", 4, 3, "FCB"),
    new MatchData("LEV", 1, 1, "MNU"),

    // Playday 4
    new MatchData("MNU", 0, 2, "FCB"),
    new MatchData("LEV", 0, 3, "INT"),

    // Playday 5
    new MatchData("MNU", 0, 1, "INT"),
    new MatchData("LEV", 0, 2, "FCB")
};

// load dataset
var data = mlContext.Data.LoadFromEnumerable(matches);

// create pipeline
var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(
        new[]
        {
                    new InputOutputColumnPair("HomeTeamEncoded", nameof(MatchData.HomeTeam)),
                    new InputOutputColumnPair("AwayTeamEncoded", nameof(MatchData.AwayTeam))
        })
    .Append(mlContext.Transforms.Concatenate("Features", "HomeTeamEncoded", "AwayTeamEncoded"))
    .Append(mlContext.Regression.Trainers.Sdca(labelColumnName: nameof(MatchData.GoalDiff)));



//train
var model = pipeline.Fit(data);

//predictor
var predictor = mlContext.Model.CreatePredictionEngine<MatchData, GoalDiffPrediction>(model);

// Predict score
Teams.Predict(predictor, "FCB", "LEV");
Teams.Predict(predictor, "INT", "MNU");
