using System.Collections.Generic;

namespace ParticleLife2D.Core.Simulation.Types;

public class SimSnapshot
{
    public bool ContainsSimulationSetting { get; set; } = false;
    public bool ContainsRuleParameter { get; set; } = false;
    public bool ContainsParticleSnapshot { get; set; } = false;

    public SimulationSetting? SimulationSetting { get; set; }
    public RuleParameter? RuleParameter { get; set; }
    public List<Particle>? Particles { get; set; }
}
