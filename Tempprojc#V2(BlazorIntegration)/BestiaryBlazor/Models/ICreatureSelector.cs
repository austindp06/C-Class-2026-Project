
namespace InteractiveBestiaryProject
{
    public interface ICreatureSelector
    {
        Creature SelectRandom(List<Creature> availableCreatures);
    }
}