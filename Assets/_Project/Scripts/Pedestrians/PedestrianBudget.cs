namespace AutoSim.Pedestrians
{
    /// <summary>
    /// Spawn radii match TrafficSpawner convention (M4): spawn ~120 m, despawn ~160 m from player.
    /// </summary>
    public static class PedestrianBudget
    {
        public const int MaxPooledAgents = 30;
        public const float SpawnRadiusMeters = 120f;
        public const float DespawnRadiusMeters = 160f;
        public const float SpawnRadiusSq = SpawnRadiusMeters * SpawnRadiusMeters;
        public const float DespawnRadiusSq = DespawnRadiusMeters * DespawnRadiusMeters;

        /// <summary>Agents time-sliced per frame for AI tick (PERFORMANCE_BUDGET).</summary>
        public const int DefaultAgentsPerFrame = 6;
    }
}
