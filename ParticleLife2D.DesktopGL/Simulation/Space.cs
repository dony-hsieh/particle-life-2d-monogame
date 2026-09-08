using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.DesktopGL.Command;
using ParticleLife2D.DesktopGL.Extensions;
using ParticleLife2D.DesktopGL.Simulation.Collections;
using ParticleLife2D.DesktopGL.Simulation.DataGenerators;
using ParticleLife2D.DesktopGL.Simulation.Types;
using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation;

public class Space : ISpaceState
{
    // Space info
    private int _width;
    private int _height;
    private int _halfWidth;
    private int _halfHeight;
    private float _fixedSimulationTimeStep;
    private float _simulationTimeStepCounter = 0.0f;
    private bool _wrappedBoundary = true;
    private bool _simulationPlaying = true;

    // Command flags
    private int _pendingManualSimulationSteps = 0;
    private bool _pendingCellSizeChangeFlag = false;

    // Particle collections
    private ParticleTypeCollection _particleTypes;
    private List<Particle> _particles;

    // Space partition
    private UniformGrid _uniformGrid;

    // Rule tables
    private RuleTableFloat _minInteractionRadii;
    private RuleTableFloat _maxInteractionRadii;
    private RuleTableFloat _attractionFactors;
    private RuleTableFloat _densityWeights;

    // Physics factors
    private float _timeStepFactor = 10.0f;
    private float _repulsionFactor = 1.0f;
    private float _velocityDecayRatio = 0.1f;
    private float _minDensityThreshold = 25.0f;
    private float _maxDensityThreshold = 40.0f;

    // Command
    private ICommandHandler _commandHandler;

    // Random generators
    private ParticleTypeGenerator _particleTypeGenerator;
    private ParticleGenerator _particleGenerator;
    private RuleTableGenerator _ruleTableGenerator;
    private DensityWeightGenerator _densityWeightGenerator;

    // Space states
    public int Width => _width;
    public int Height => _height;
    public bool SimulationPlaying => _simulationPlaying;
    public bool WrappedBoundary => _wrappedBoundary;
    public float TimeStepFactor => _timeStepFactor;
    public float RepulsionFactor => _repulsionFactor;
    public float VelocityDecayRatio => _velocityDecayRatio;
    public float MinDensityThreshold => _minDensityThreshold;
    public float MaxDensityThreshold => _maxDensityThreshold;
    public IReadOnlyParticleTypeCollection ParticleTypes => _particleTypes;
    public IReadOnlyList<Particle> Particles => _particles;
    public IReadOnlyRuleTableFloat MinInteractionRadii => _minInteractionRadii;
    public IReadOnlyRuleTableFloat MaxInteractionRadii => _maxInteractionRadii;
    public IReadOnlyRuleTableFloat AttractionFactors => _attractionFactors;
    public IReadOnlyRuleTableFloat DensityWeights => _densityWeights;
    public IReadOnlyUniformGrid UniformGrid => _uniformGrid;

    public Space(SpaceOptions options,
                 [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandHandler commandHandler)
    {
        _width = options.Width;
        _height = options.Height;
        _halfWidth = _width / 2;
        _halfHeight = _height / 2;
        _fixedSimulationTimeStep = options.FixedSimulationTimeStep;

        _particleTypeGenerator = new ParticleTypeGenerator();
        _particleGenerator = new ParticleGenerator();
        _ruleTableGenerator = new RuleTableGenerator();
        _densityWeightGenerator = new DensityWeightGenerator();

        _particleTypes = _particleTypeGenerator.CreateWithRandomColor(options.ParticleTypeNumber);
        _particles = _particleGenerator.CreateRandomParticles(_particleTypes, options.ParticleNumber, _width, _height);
        _minInteractionRadii = new RuleTableFloat(options.ParticleTypeNumber, 20.0f, 40.0f);
        _maxInteractionRadii = new RuleTableFloat(options.ParticleTypeNumber, 60.0f, 80.0f);
        _attractionFactors = new RuleTableFloat(options.ParticleTypeNumber, -1.0f, 1.0f);
        _densityWeights = new RuleTableFloat(options.ParticleTypeNumber, 0.0f, 1.0f);

        _ruleTableGenerator.RandomizeValues(_minInteractionRadii);
        _ruleTableGenerator.RandomizeValues(_maxInteractionRadii);
        _ruleTableGenerator.RandomizeValues(_attractionFactors);
        _densityWeightGenerator.CreateDefault(_densityWeights);

        _uniformGrid = new UniformGrid(_width, _height, _maxInteractionRadii.UpperBound, options.ParticleNumber);

        _commandHandler = commandHandler;
        ConfigureCommandActions();
    }

    public void Update(float dt)
    {
        // Handle commands that were dispatched from last frame
        _commandHandler.HandleCommands();

        // Check the cell size change of the uniform grid
        if (_pendingCellSizeChangeFlag)
        {
            _uniformGrid.SetCellSize(_maxInteractionRadii.UpperBound);
            _pendingCellSizeChangeFlag = false;
        }

        int currentSimulationSteps = 0;

        // Compute simulation steps
        if (_simulationPlaying)
        {
            _simulationTimeStepCounter += dt;

            if (_simulationTimeStepCounter >= _fixedSimulationTimeStep)
            {
                // Take the integer quotient
                currentSimulationSteps = (int)(_simulationTimeStepCounter / _fixedSimulationTimeStep);
                _simulationTimeStepCounter -= currentSimulationSteps * _fixedSimulationTimeStep;
            }
        }
        else
        {
            // Get simulation steps from _pendingManualSimulationSteps when the simulation was paused
            currentSimulationSteps = _pendingManualSimulationSteps;
        }
        _pendingManualSimulationSteps = 0;

        // Run updates
        if (currentSimulationSteps > 0)
        {
            // Adjust the scale of fixed deltatime
            float scaledDt = _timeStepFactor * _fixedSimulationTimeStep * currentSimulationSteps;

            // Partition with the position of particles
            _uniformGrid.Partition(_particles);

            // Update accelerations and velocities
            UpdatePhysics(scaledDt);

            // Update positions of particles
            UpdatePositions(scaledDt);
        }
    }

    private void UpdatePhysics(float dt)
    {
        float dx, dy, accX, accY, force;
        float distance, distanceSquared;
        float minInteractionRadius, maxInteractionRadius, attractionFactor;
        float localDensity, densityRegulationFactor;
        ReadOnlySpan<int> neighboringCells;
        Particle p1, p2;

        for (int cellIndex = 0; cellIndex < _uniformGrid.CellCount; cellIndex++)
        {
            if (_uniformGrid.GetParticleCountOfCell(cellIndex) == 0) { continue; }

            // Get neighboring cells of current cell
            neighboringCells = _uniformGrid.GetNeighboringCells(cellIndex, _wrappedBoundary);

            // Traverse particles of current cell
            foreach (int pIndex1 in _uniformGrid.GetParticleIndices(cellIndex))
            {
                p1 = _particles[pIndex1];
                accX = 0.0f;
                accY = 0.0f;
                localDensity = 0.0f;

                // Compute density regulation factor according to local densities of last frame
                densityRegulationFactor = ComputeDensityRegulationFactor(p1.LocalDensity);

                // Traverse neighboring cells of current cell
                foreach (int nbrCellIndex in neighboringCells)
                {
                    // Traverse particles in current neighboring cell
                    foreach (int pIndex2 in _uniformGrid.GetParticleIndices(nbrCellIndex))
                    {
                        if (pIndex2 == pIndex1) { continue; }

                        p2 = _particles[pIndex2];
                        dx = p2.Position.X - p1.Position.X;
                        dy = p2.Position.Y - p1.Position.Y;

                        // Ensure nearest distance between p1 and p2 even in wrapped boundary space
                        if (dx > _halfWidth) { dx -= _width; }
                        else if (dx < -_halfWidth) { dx += _width; }
                        if (dy > _halfHeight) { dy -= _height; }
                        else if (dy < -_halfHeight) { dy += _height; }

                        distanceSquared = dx * dx + dy * dy;
                        maxInteractionRadius = _maxInteractionRadii[p1.TypeId, p2.TypeId];

                        // Accumulate accelerations
                        if (distanceSquared <= maxInteractionRadius * maxInteractionRadius)
                        {
                            // The distance cannot be zero
                            distance = Math.Max((float)Math.Sqrt(distanceSquared), float.Epsilon);
                            minInteractionRadius = _minInteractionRadii[p1.TypeId, p2.TypeId];
                            attractionFactor = _attractionFactors[p1.TypeId, p2.TypeId];

                            // Apply repulsion density factor
                            if (attractionFactor > 0.0f)
                            {
                                attractionFactor *= densityRegulationFactor;
                            }

                            // Compute force and acceleration 
                            force = ComputeForce(distance, attractionFactor, minInteractionRadius, maxInteractionRadius);
                            accX += force * dx / distance;
                            accY += force * dy / distance;

                            // Accumulate local density
                            localDensity += (1.0f - distance / maxInteractionRadius) * _densityWeights[p1.TypeId, p2.TypeId];
                        }
                    }
                }

                // Compute new velocity
                p1.Velocity = new Vector2(
                    (1.0f - _velocityDecayRatio) * p1.Velocity.X + accX * dt,
                    (1.0f - _velocityDecayRatio) * p1.Velocity.Y + accY * dt);

                // Update local density smoothly
                p1.LocalDensity = p1.LocalDensity * 0.2f + localDensity * 0.8f;
            }
        }
    }

    private void UpdatePositions(float dt)
    {
        float posX, posY;

        foreach (Particle p in _particles)
        {
            posX = p.Position.X + p.Velocity.X * dt;
            posY = p.Position.Y + p.Velocity.Y * dt;

            // Check bounds
            /**
             * UniformGrid 的左邊界、頂邊界的可檢索條件是「大於等於 0」，右邊界、底邊界的可檢索條件是「小於 Width 或 Height」，
             * 因此在 _wrappedBoundary 為 false 的狀態下必須避免粒子的位置座標值等於 Width 或 Height，
             * 否則該粒子會被 UniformGrid 排除。
             */
            if (posX < 0)
            {
                posX = !_wrappedBoundary ? 0 : posX + _width;
            }
            else if (posX > _width)
            {
                posX = !_wrappedBoundary ? _width - 0.5f : posX - _width;
            }

            if (posY < 0)
            {
                posY = !_wrappedBoundary ? 0 : posY + _height;
            }
            else if (posY > _height)
            {
                posY = !_wrappedBoundary ? _height - 0.5f : posY - _height;
            }

            p.Position = new Vector2(posX, posY);
        }
    }

    private void ConfigureCommandActions()
    {
        _commandHandler.AddCommandAction<ChangeSimulationControlCommand>(
            command =>
            {
                _simulationPlaying = command.SimulationPlaying;
                _wrappedBoundary = command.WrappedBoundary;
                _timeStepFactor = command.TimeStepFactor;
            });

        _commandHandler.AddCommandAction<ChangePhysicsParameterCommand>(
            command =>
            {
                _repulsionFactor = command.RepulsionFactor;
                _velocityDecayRatio = command.VelocityDecayRatio;
            });

        _commandHandler.AddCommandAction<AddParticleTypeCommand>(
            command => AddParticleType());

        _commandHandler.AddCommandAction<RemoveParticleTypeCommand>(
            command => RemoveParticleType());

        _commandHandler.AddCommandAction<AddParticlesCommand>(
            command => AddParticles(command.Number));

        _commandHandler.AddCommandAction<RemoveParticlesCommand>(
            command => RemoveParticles(command.Number));

        _commandHandler.AddCommandAction<ChangeParticleTypeColorCommand>(
            command => _particleTypes[command.ParticleTypeId] = command.Color);

        _commandHandler.AddCommandAction<ChangeRuleValueCommand>(
            command => ((RuleTableFloat)command.RuleTable)[command.RowIndex, command.ColIndex] = command.RuleValue);

        _commandHandler.AddCommandAction<RandomizeParticleTypeColorsCommand>(
            command => _particleTypeGenerator.RandomizeColors(_particleTypes));

        _commandHandler.AddCommandAction<RandomizeRuleTableCommand>(
            command => _ruleTableGenerator.RandomizeValues((RuleTableFloat)command.RuleTable));

        _commandHandler.AddCommandAction<ChangeRuleValueBoundsCommand>(
            command =>
            {
                RuleTableFloat ruletable = (RuleTableFloat)command.RuleTable;
                ruletable.SetValueBounds(command.LowerBound, command.UpperBound);
                if (ruletable == _maxInteractionRadii) { _pendingCellSizeChangeFlag = true; }
            });

        _commandHandler.AddCommandAction<ResetDensityWeightsCommand>(
            command => _densityWeightGenerator.CreateDefault(_densityWeights));

        _commandHandler.AddCommandAction<ChangeDensityThresholdsCommand>(
            command =>
            {
                _minDensityThreshold = command.MinDensityThreshold;
                _maxDensityThreshold = command.MaxDensityThreshold;
            });

        _commandHandler.AddCommandAction<ManualSimulationStepCommand>(
            command => _pendingManualSimulationSteps += command.Number);

        _commandHandler.AddCommandAction<RandomizeParticlesCommand>(
            command => _particleGenerator.RandomizeParticles(_particleTypes, _particles, _width, _height));
    }

    private void AddParticleType()
    {
        _particleTypes.AddNewType(Random.Shared.NextColor());

        // Extend fields of rule table
        _minInteractionRadii.Resize(_minInteractionRadii.FieldCount + 1);
        _maxInteractionRadii.Resize(_maxInteractionRadii.FieldCount + 1);
        _attractionFactors.Resize(_attractionFactors.FieldCount + 1);
        _densityWeights.Resize(_densityWeights.FieldCount + 1);

        _ruleTableGenerator.RandomizeExtendedSpace(_minInteractionRadii, 1);
        _ruleTableGenerator.RandomizeExtendedSpace(_maxInteractionRadii, 1);
        _ruleTableGenerator.RandomizeExtendedSpace(_attractionFactors, 1);
        _densityWeightGenerator.CreateDefault(_densityWeights);

        // Reassign the type id of particles
        _particleGenerator.ReassignParticleTypeIds(_particles, _particleTypes);
    }

    private void RemoveParticleType()
    {
        _particleTypes.RemoveLastType();

        // Shrink fields of rule table
        _minInteractionRadii.Resize(_minInteractionRadii.FieldCount - 1);
        _maxInteractionRadii.Resize(_maxInteractionRadii.FieldCount - 1);
        _attractionFactors.Resize(_attractionFactors.FieldCount - 1);
        _densityWeights.Resize(_densityWeights.FieldCount - 1);

        // Reassign the type id of particles
        _particleGenerator.ReassignParticleTypeIds(_particles, _particleTypes);
    }

    private void AddParticles(int number)
    {
        if (number <= 0) { return; }

        for (int i = 0; i < number; i++)
        {
            _particles.Add(new Particle(
                Random.Shared.Next(_particleTypes.Count),
                Random.Shared.NextVector2(0, _width, 0, _height),
                Vector2.Zero));
        }
    }

    private void RemoveParticles(int number)
    {
        if (number <= 0) { return; }

        if (number > _particles.Count)
        {
            number = _particles.Count;
        }

        _particles.RemoveRange(_particles.Count - number, number);
    }

    /// <summary>
    /// Compute the force scalar between two particles
    /// </summary>
    /// <param name="distance">Distance between two particles.</param>
    /// <param name="a">Attraction factor.</param>
    /// <param name="minRadius">Minimum interaction radius.</param>
    /// <param name="maxRadius">Maximum interaction radius.</param>
    /// <returns>Force scalar between two particles.</returns>
    private float ComputeForce(float distance,
                               float a,
                               float minRadius,
                               float maxRadius)
    {
        // Repulsion case (particles are too close each other)
        if (distance <= minRadius)
        {
            return _repulsionFactor * (distance / minRadius - 1);
        }

        // Attraction case (distance is between minInteractionRadius and maxInteractionRadius)
        if (minRadius < distance && distance <= maxRadius)
        {
            return a * (1 - Math.Abs(2 * distance - minRadius - maxRadius) / (maxRadius - minRadius));
        }

        // The distance is out of maxRadius
        return 0.0f;
    }

    /// <summary>
    /// Compute the factor of density regulation that adjust the strength of attraction factor
    /// according to the local density of a particle.
    /// </summary>
    /// <param name="localDensity">Local density of the particle.</param>
    /// <param name="minDensityThreshold">Second highest acceptable local density value.</param>
    /// <param name="maxDensityThreshold">The highest acceptable local density value.</param>
    /// <returns></returns>
    private float ComputeDensityRegulationFactor(float localDensity)
    {
        // Low density, attraction factor will not be affected
        if (localDensity < _minDensityThreshold)
        {
            return 1.0f;
        }

        // Very high density, attraction factor will decrease to zero
        if (localDensity >= _maxDensityThreshold)
        {
            return 0.0f;
        }

        // High density between minDensityThreshold and maxDensityThreshold,
        // attraction factor will decrease in proportion
        return (_maxDensityThreshold - localDensity) / (_maxDensityThreshold - _minDensityThreshold);
    }
}
