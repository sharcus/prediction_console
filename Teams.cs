using Microsoft.ML;

namespace PredictionSample
{
    public static class Teams
    {
        public static float Get(string name) => name switch
        {
            "FCB" => 0,
            "MNU" => 1,
            "INT" => 2,
            "LEV" => 3,
            _ => throw new ArgumentException("Unknown team")
        };

        public static void Predict(
        PredictionEngine<MatchData, GoalDiffPrediction> predictor,
        string home,
        string away)
        {
            var input = new MatchData
            {
                HomeTeam = Get(home),
                AwayTeam = Get(away)
            };

            var diff = predictor.Predict(input).Score;

            // Simple conversion to score
            int homeGoals = Math.Max(0, (int)Math.Round(diff + 1));
            int awayGoals = Math.Max(0, homeGoals - (int)Math.Round(diff));

            Console.WriteLine(
                $"{home} {homeGoals}:{awayGoals} {away} (diff={diff:F2})");
        }
    }
}

