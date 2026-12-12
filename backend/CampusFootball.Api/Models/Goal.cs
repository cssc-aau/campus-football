namespace CampusFootball.Api.Models;

internal class Goal : MatchEvent
{
    //Optional. Don't force teams to log / opposing team player may be unknown
    public int? ScorerId { get; private set; }
    public Player? Scorer { get; private set; }

    //Goal may not have assister
    public int? AssisterId { get; private set; }
    public Player? Assister { get; private set; }
}