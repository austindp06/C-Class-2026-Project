namespace InteractiveBestiaryProject
{
    public class ExplorationManager
    {
        private readonly ICreatureSelector selector;

        public Biome CurrentBiome { get; private set; }

        // Blazor's dependency injection sees that this constructor needs an
        // ICreatureSelector and hands it the one registered in Program.cs.
        public ExplorationManager(ICreatureSelector selector)
        {
            this.selector = selector;
            CurrentBiome = Biome.Plains;
        }

        public void MoveBiome(Biome biome)
        {
            CurrentBiome = biome;
        }

        public async Task<Creature> DiscoverCreatureAsync(List<Creature> creatureCatalog)
        {
            List<Creature> eligible = creatureCatalog
                .Where(c => c.Biomes.Contains(CurrentBiome))
                .ToList();

            // Short pause so the "Searching..." state is visible on the page.
            await Task.Delay(800);

            return selector.SelectRandom(eligible);
        }
    }
}
