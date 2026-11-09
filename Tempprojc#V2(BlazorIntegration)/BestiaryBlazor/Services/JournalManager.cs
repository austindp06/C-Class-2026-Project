namespace InteractiveBestiaryProject
{
    public partial class JournalManager
    {
        private List<Creature> discoveredCreatures = new List<Creature>();
        private List<Creature> creatureCatalog;

        public JournalManager(List<Creature> catalog)
        {
            creatureCatalog = catalog;
        }

        // Console version printed its result with Console.WriteLine.
        // A web page has no console, so this now RETURNS whether it was new
        // and the page decides what message to show.
        public bool RecordDiscovery(Creature creature)
        {
            if (!discoveredCreatures.Contains(creature))
            {
                discoveredCreatures.Add(creature);
                return true;
            }
            return false;
        }

        public bool IsDiscovered(Creature creature) => discoveredCreatures.Contains(creature);

        public List<Creature> GetDiscoveredCreatures()
        {
            // Return discovered creatures in discovery order. For other ordering, consult SortDiscoveredCreatures().
            return discoveredCreatures;
        }
    }
}
