namespace InteractiveBestiaryProject
{
    public class WeightedCreatureSelector : ICreatureSelector
    {
        // Higher weight = more likely to be picked. Tweak these to taste.
        private static int GetWeight(Rarity rarity) => rarity switch
        {
            Rarity.Common => 50,
            Rarity.Uncommon => 30,
            Rarity.Rare => 15,
            Rarity.Legendary => 5,
            _ => 1
        };

        public Creature SelectRandom(List<Creature> availableCreatures)
        {
            if (availableCreatures.Count == 0)
            {
                throw new InvalidOperationException("There are no creatures to select from.");
            }

            // Roll a number between 0 and the total weight, then walk the list
            // until the running total passes the roll.
            int totalWeight = availableCreatures.Sum(c => GetWeight(c.Rarity));
            int roll = Random.Shared.Next(totalWeight);

            int runningTotal = 0;
            foreach (Creature creature in availableCreatures)
            {
                runningTotal += GetWeight(creature.Rarity);
                if (roll < runningTotal)
                {
                    return creature;
                }
            }

            return availableCreatures[^1];
        }
    }
}
