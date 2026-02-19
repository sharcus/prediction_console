# Predicting Football score with ML.NET

This is a sample code for the article [Predicting football score with ML.NET](https://medium.com/@kalpinski/predicting-football-score-with-ml-net-2a4ff81edcc8).
The sample show how to create use ML.NET library for creating logic with predicting football score with minimal training data set.

In the sample there is a group with four teams. Each team plays with each other twice — at home and away. In total, each team in the group plays six games.
Each teams has already played five games, so the logic in the sample will predict results of the last matches for each team.

[![Played games](https://miro.medium.com/v2/resize:fit:640/format:webp/1*d-gxqUFEySMLo7tHRBr96Q.png)](https://medium.com/@kalpinski/predicting-football-score-with-ml-net-2a4ff81edcc8)

[SdcaRegressionTrainer](https://learn.microsoft.com/en-us/dotnet/api/microsoft.ml.trainers.sdcaregressiontrainer?view=ml-dotnet-preview) is used for predicting the score in this sample

