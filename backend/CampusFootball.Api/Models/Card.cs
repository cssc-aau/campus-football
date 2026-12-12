using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CampusFootball.Api.Models;

internal class Card : MatchEvent
{
    //Optional. Don't force teams to log / opposing team person may be unknown
    public int? ReceiverId { get; private set; }
    // Coach/Leader can receive cards
    public TeamRole? Receiver { get; private set; }
    public CardType Type { get; private set; }
}

internal enum CardType
{
    YellowCard, RedCard
}

internal class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        //Store CardType enum as string, rather than the backing integer. Fragility if addition, e.g. SecondYellow
        builder.Property(card => card.Type)
            .HasConversion<string>();
    }
}