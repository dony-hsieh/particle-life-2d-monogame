namespace ParticleLife2D.DesktopGL.Simulation.Command;

public sealed record AddParticleTypeCommand : ICommand;
public sealed record RemoveParticleTypeCommand : ICommand;

public sealed record AddParticlesCommand(int Number) : ICommand;
public sealed record RemoveParticlesCommand(int Number) : ICommand;
