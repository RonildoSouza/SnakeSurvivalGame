using Curupira2D.ECS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SnakeSurvivalGame.Shared.Infrastructure
{
    /// <summary>
    /// Responsible for managing the rankings of players in the Snake Survival Game. 
    /// It provides methods to add new rankings, retrieve all rankings, and get the minimum player score.
    /// </summary>
    internal sealed class RankingService
    {
        const int MaxRankings = 23;

        readonly Scene _scene;
        static List<Ranking> _rankings = new(MaxRankings);

        public RankingService(Scene scene)
        {
            _scene = scene;

            // Initialize
            _rankings = [.. GetAll()];
        }

        public IReadOnlyList<Ranking> Add(string playerName, int playerScore)
        {
            var ranking = new Ranking(playerName, playerScore);

            if (_rankings.Count == MaxRankings)
            {
                var minScore = _rankings.Min(_ => _.PlayerScore);
                var lastRanking = _rankings.LastOrDefault(_ => _.PlayerScore == minScore);
                var index = _rankings.IndexOf(lastRanking);

                _rankings[index] = ranking;
            }
            else
                _rankings.Add(ranking);

            var rankingsJson = JsonSerializer.Serialize(_rankings, RankingJsonContext.Default.ListRanking);
            File.WriteAllText(GetRankingFilePath(), Convert.ToBase64String(Encoding.UTF8.GetBytes(rankingsJson)));

            return _rankings.OrderByDescending(_ => _.PlayerScore).Take(MaxRankings).ToList();
        }

        public IReadOnlyList<Ranking> GetAll()
        {
            var rankingsJson = File.ReadAllText(GetRankingFilePath());

            if (string.IsNullOrEmpty(rankingsJson))
                return [.. _rankings];

            _rankings = JsonSerializer.Deserialize(
                Encoding.UTF8.GetString(Convert.FromBase64String(rankingsJson)),
                RankingJsonContext.Default.ListRanking) ?? new List<Ranking>(MaxRankings);
            return [.. _rankings.OrderByDescending(_ => _.PlayerScore).Take(MaxRankings)];
        }

        public int GetMinPlayerScore() => GetAll().Min(_ => _.PlayerScore);

        /// <summary>
        /// THIS IS NOT THE BETTER SOLUTION TO SAVE REGISTERS, BUT TO A SIMPLE GAME IT'S OK
        /// </summary>
        string GetRankingFilePath() => $"{_scene.GameCore.Content.RootDirectory}/Infra/ranking.ss";
    }

    /// <summary>
    /// Models the ranking of a player in the game
    /// </summary>
    /// <param name="playerName">The name of the player</param>
    /// <param name="playerScore">The score of the player</param>
    internal sealed class Ranking(string playerName, int playerScore)
    {
        [JsonPropertyName("playerName")]
        public string PlayerName { get; } = playerName;

        [JsonPropertyName("playerScore")]
        public int PlayerScore { get; } = playerScore;
    }

    /// <summary>
    /// Json serialization context for the RankingService, used to optimize serialization and deserialization of the Ranking list.
    /// </summary>
    [JsonSerializable(typeof(List<Ranking>))]
    internal partial class RankingJsonContext : JsonSerializerContext { }
}
