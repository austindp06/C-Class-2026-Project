namespace InteractiveBestiaryProject
{
    public partial class JournalManager
    {
        public double GetCompletionPercentage(List<Creature> creatureCatalog)
        {
            if (creatureCatalog.Count == 0)
            {
                return 0;
            }
            return (double)discoveredCreatures.Count / creatureCatalog.Count * 100;
        }

        public int GetRemainingCreatures(Biome biome, List<Creature> creatureCatalog)
        {
            return creatureCatalog.Count(c => c.Biomes.Contains(biome) && !discoveredCreatures.Contains(c));
        }

        public List<Creature> SortDiscoveredCreatures(List<Creature> creatures, string sortOption)
        {
            return sortOption switch
            {
                "rarity" => creatures.OrderByDescending(c => c.Rarity).ThenBy(c => c.Name).ToList(),
                "biome" => creatures.OrderBy(c => c.Biomes.First()).ThenBy(c => c.Rarity).ToList(),
                _ => creatures.ToList() // "discovery": the order they were found
            };
        }
    }
}
