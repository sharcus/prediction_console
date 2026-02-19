namespace PredictionSample
{
    public class MatchData
    {
        // Teams identifiers
        public float HomeTeam;
        public float AwayTeam;

        // Score Result
        public float HomeGoals;
        public float AwayGoals;

        public float GoalDiff;

        public MatchData() { }

        public MatchData(string home, float homeGoals, float awayGoals, string away)
        {
            HomeTeam = Teams.Get(home);
            HomeGoals = homeGoals;
            AwayGoals = awayGoals;
            AwayTeam = Teams.Get(away);
            GoalDiff = HomeGoals - AwayGoals;
        }
    }
}

