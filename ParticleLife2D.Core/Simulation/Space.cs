using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using ParticleLife2D.Core.Command;
using ParticleLife2D.Core.Simulation.Collections;
using ParticleLife2D.Core.Simulation.Extensions;
using ParticleLife2D.Core.Simulation.Types;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParticleLife2D.Core.Simulation;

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

    // Particle collections
    private ParticleTypeCollection _particleTypes;
    private List<Particle> _particles;

    // Space partition
    private UniformGrid _uniformGrid;
    private UniformGridBatching _uniformGridBatching;
    private int _ugParallelBatchSize = 12;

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

    // Command flags
    private int _pendingManualSimulationSteps = 0;
    private bool _pendingCellSizeChangeFlag = false;
    private bool _pendingParticleAttractorActiveFlag = false;
    private bool _pendingParticleErasorActiveFlag = false;
    private ParticleAttractor _particleAttractor = new(Vector2.Zero, 0.0f, 0.0f, 1.0f);
    private ParticleEraser _particleEraser = new(Vector2.Zero, 0.0f);
    private List<int> _extendedNeighboringCells = new(32);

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
    public IReadOnlyUniformGridBatching UniformGridBatching => _uniformGridBatching;
    public int UGParallelBatchSize => _ugParallelBatchSize;

    public Space(SpaceOptions options,
                 [FromKeyedServices(CommandHandlerServiceKey.Space)] ICommandHandler commandHandler)
    {
        _width = options.Width;
        _height = options.Height;
        _halfWidth = _width / 2;
        _halfHeight = _height / 2;
        _fixedSimulationTimeStep = options.FixedSimulationTimeStep;

        _particleTypes = ParticleTypeCollection.CreateWithRandomColor(options.ParticleTypeNumber);
        _particles = List<Particle>.CreateRandomParticles(options.ParticleNumber, _particleTypes.Count, _width, _height);
        _minInteractionRadii = new RuleTableFloat(options.ParticleTypeNumber, 20.0f, 40.0f);
        _maxInteractionRadii = new RuleTableFloat(options.ParticleTypeNumber, 60.0f, 80.0f);
        _attractionFactors = new RuleTableFloat(options.ParticleTypeNumber, -1.0f, 1.0f);
        _densityWeights = new RuleTableFloat(options.ParticleTypeNumber, 0.0f, 1.0f);

        _minInteractionRadii.RandomizeValues();
        _maxInteractionRadii.RandomizeValues();
        _attractionFactors.RandomizeValues();
        _densityWeights.DiagonallyFill(1.0f, 0.5f);

        _uniformGrid = new UniformGrid(_width, _height, _maxInteractionRadii.UpperBound, options.ParticleNumber);
        _uniformGridBatching = new UniformGridBatching(_uniformGrid.CellCount, 16);

        _commandHandler = commandHandler;
        ConfigureCommandActions();
    }

    public void ApplySnapshot(SimSnapshot snapshot)
    {
        bool particleTypeCollectionChanged = false;

        if (snapshot.ContainsSimulationSetting
            && snapshot.SimulationSetting is SimulationSetting simulationSetting)
        {
            _wrappedBoundary = simulationSetting.WrappedBoundary;
            _timeStepFactor = simulationSetting.TimeStepFactor;
            _repulsionFactor = simulationSetting.RepulsionFactor;
            _velocityDecayRatio = simulationSetting.VelocityDecayRatio;
        }

        if (snapshot.ContainsRuleParameter
            && snapshot.RuleParameter is RuleParameter ruleParameter)
        {
            _particleTypes = ruleParameter.ParticleTypes;
            _attractionFactors = ruleParameter.AttractionFactors;
            _minInteractionRadii = ruleParameter.MinInteractionRadii;
            _maxInteractionRadii = ruleParameter.MaxInteractionRadii;
            _densityWeights = ruleParameter.DensityWeights;
            _minDensityThreshold = ruleParameter.MinDensityThreshold;
            _maxDensityThreshold = ruleParameter.MaxDensityThreshold;

            particleTypeCollectionChanged = true;
        }

        if (snapshot.ContainsParticleSnapshot
            && snapshot.Particles is List<Particle> particles)
        {
            _particles = particles;
        }

        // Must check type id of every particle if _particleTypes is changed
        if (particleTypeCollectionChanged)
        {
            foreach (Particle p in _particles)
            {
                if (p.TypeId < 0 || p.TypeId >= _particleTypes.Count)
                {
                    p.TypeId = Random.Shared.Next(_particleTypes.Count);
                }
            }
        }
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

            // Set _pendingAttractorActiveFlag false when the simulation is not playing
            _pendingParticleAttractorActiveFlag = false;
        }
        _pendingManualSimulationSteps = 0;

        // Run updates
        if (currentSimulationSteps > 0)
        {
            // Adjust the scale of fixed deltatime
            float scaledDt = _timeStepFactor * _fixedSimulationTimeStep * currentSimulationSteps;

            // Update positions of particles
            UpdatePositions(scaledDt);

            // Partition with the position of particles
            _uniformGrid.Partition(_particles);
            _uniformGridBatching.CreateBatches(_uniformGrid, _ugParallelBatchSize, _uniformGrid.MaxCellParticleCount);

            // Update accelerations and velocities
            UpdatePhysics(scaledDt);

            // Update with particle attractor
            if (_pendingParticleAttractorActiveFlag)
            {
                UpdateAttractorPhysics();
                _pendingParticleAttractorActiveFlag = false;
            }
        }

        if (_pendingParticleErasorActiveFlag)
        {
            /*
             * 當條件 (currentSimulationSteps > 0) 滿足時代表 UniformGrid.Partition() 方法一定有被呼叫，
             * 因此當模擬處於完全暫停狀態時需要確保 UniformGrid.Partition() 方法有被調用，
             * 才不會導致從 UniformGrid 到 Particle List 的查找功能失效。
             */
            if (currentSimulationSteps <= 0)
            {
                _uniformGrid.Partition(_particles);
            }

            ApplyParticleEraser();
            _pendingParticleErasorActiveFlag = false;
        }
    }

    private void UpdatePhysics(float dt)
    {
        Parallel.For(0, _uniformGridBatching.BatchCount, batchIndex =>
        {
            float dx, dy, accX, accY, force;
            float distance, distanceSquared;
            float minInteractionRadius, maxInteractionRadius, attractionFactor;
            float localDensity, densityRegulationFactor;
            ReadOnlySpan<int> neighboringCells;
            Particle p1, p2;

            foreach (int cellIndex in _uniformGridBatching.GetCellIndices(batchIndex))
            {
                if (_uniformGrid.GetCellParticleCount(cellIndex) == 0)
                {
                    continue;
                }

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
                            if (pIndex2 == pIndex1)
                            {
                                continue;
                            }

                            p2 = _particles[pIndex2];
                            dx = p2.Position.X - p1.Position.X;
                            dy = p2.Position.Y - p1.Position.Y;

                            // Ensure nearest distance between p1 and p2 even in wrapped boundary space
                            if (_wrappedBoundary)
                            {
                                if (dx > _halfWidth) { dx -= _width; }
                                else if (dx < -_halfWidth) { dx += _width; }
                                if (dy > _halfHeight) { dy -= _height; }
                                else if (dy < -_halfHeight) { dy += _height; }
                            }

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
                                force = ComputeForce(
                                    distance, attractionFactor, minInteractionRadius, maxInteractionRadius);
                                accX += force * dx / distance;
                                accY += force * dy / distance;

                                // Accumulate local density
                                localDensity +=
                                    (1.0f - distance / maxInteractionRadius) * _densityWeights[p1.TypeId, p2.TypeId];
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
        });
    }

    private void UpdateAttractorPhysics()
    {
        // Query cells with circle range
        bool success = _uniformGrid.GetCellsWithCircleRange(
            _particleAttractor.Position.X,
            _particleAttractor.Position.Y,
            _particleAttractor.MaxInteractionRadius,
            _extendedNeighboringCells);
        if (!success) { return; }

        // Validation
        // When targetParticleType is -1, all types of particles are the target
        int targetParticleType = _particleAttractor.TargetParticleType;
        if (targetParticleType < -1 || targetParticleType >= _particleTypes.Count)
        {
            targetParticleType = -1;
        }

        float minInteractionRadius = _particleAttractor.MinInteractionRadius;
        float maxInteractionRadius = _particleAttractor.MaxInteractionRadius;
        float attractionFactor = _particleAttractor.AttractionFactor;
        float dx, dy, accX, accY, force;
        float distance, distanceSquared;
        Particle p1;  // p2 is attractor

        // Traverse particles which are in the search range of attractor
        foreach (int cellIndex in _extendedNeighboringCells)
        {
            foreach (int pIndex in _uniformGrid.GetParticleIndices(cellIndex))
            {
                p1 = _particles[pIndex];
                if (targetParticleType != -1 && p1.TypeId != targetParticleType) { continue; }

                dx = _particleAttractor.Position.X - p1.Position.X;
                dy = _particleAttractor.Position.Y - p1.Position.Y;

                // Ensure nearest distance between p1 and p2 even in wrapped boundary space
                if (_wrappedBoundary)
                {
                    if (dx > _halfWidth) { dx -= _width; }
                    else if (dx < -_halfWidth) { dx += _width; }
                    if (dy > _halfHeight) { dy -= _height; }
                    else if (dy < -_halfHeight) { dy += _height; }
                }

                distanceSquared = dx * dx + dy * dy;

                if (distanceSquared <= maxInteractionRadius * maxInteractionRadius)
                {
                    distance = Math.Max((float)Math.Sqrt(distanceSquared), float.Epsilon);

                    // Compute force and acceleration 
                    force = ComputeForce(
                        distance,
                        attractionFactor,
                        minInteractionRadius,
                        maxInteractionRadius);
                    accX = force * dx / distance;
                    accY = force * dy / distance;

                    // Compute new velocity (without velecity decay)
                    p1.Velocity = new Vector2(
                        p1.Velocity.X + accX,
                        p1.Velocity.Y + accY);
                }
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
            /*
             * UniformGrid 的左邊界、頂邊界的可檢索條件是「大於等於 0」，右邊界、底邊界的可檢索條件是「小於 Width 或 Height」，
             * 因此在 _wrappedBoundary 為 false 的狀態下必須避免粒子的位置座標值等於 Width 或 Height，
             * 否則該粒子會被 UniformGrid 排除。
             */
            if (posX < 0)
            {
                posX = !_wrappedBoundary ? 0 : posX + _width;
            }
            else if (posX >= _width)
            {
                posX = !_wrappedBoundary ? _width - 0.5f : posX - _width;
            }

            if (posY < 0)
            {
                posY = !_wrappedBoundary ? 0 : posY + _height;
            }
            else if (posY >= _height)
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

        _commandHandler.AddCommandAction<ChangeAllRuleValueCommand>(
            command => ((RuleTableFloat)command.RuleTable).Fill(command.RuleValue));

        _commandHandler.AddCommandAction<RandomizeParticleTypeColorsCommand>(
            command => _particleTypes.RandomizeColors());

        _commandHandler.AddCommandAction<RandomizeRuleTableCommand>(
            command => ((RuleTableFloat)command.RuleTable).RandomizeValues());

        _commandHandler.AddCommandAction<ChangeRuleValueBoundsCommand>(
            command =>
            {
                RuleTableFloat ruletable = (RuleTableFloat)command.RuleTable;
                ruletable.SetValueBounds(command.LowerBound, command.UpperBound);
                if (ruletable == _maxInteractionRadii) { _pendingCellSizeChangeFlag = true; }
            });

        _commandHandler.AddCommandAction<ResetDensityWeightsCommand>(
            command => _densityWeights.DiagonallyFill(1.0f, 0.5f));

        _commandHandler.AddCommandAction<ChangeDensityThresholdsCommand>(
            command =>
            {
                _minDensityThreshold = command.MinDensityThreshold;
                _maxDensityThreshold = command.MaxDensityThreshold;
            });

        _commandHandler.AddCommandAction<ManualSimulationStepCommand>(
            command => _pendingManualSimulationSteps += command.Number);

        _commandHandler.AddCommandAction<RandomizeParticlesCommand>(
            command => _particles.RandomizeParticles(_particleTypes.Count, _width, _height));

        _commandHandler.AddCommandAction<ApplyParticleAttractorCommand>(
            command =>
            {
                _pendingParticleAttractorActiveFlag = true;
                _particleAttractor.Position = command.Position;
                _particleAttractor.MaxInteractionRadius = command.EffectRadius;
                _particleAttractor.AttractionFactor = command.AttractionFactor;
                _particleAttractor.TargetParticleType = command.TargetParticleType;
            });

        _commandHandler.AddCommandAction<ApplyParticleTypeBrushCommand>(ApplyParticleTypeBrush);

        _commandHandler.AddCommandAction<ApplyParticleEraserCommand>(
            command =>
            {
                _pendingParticleErasorActiveFlag = true;
                _particleEraser.Position = command.Position;
                _particleEraser.EraserRadius = command.EffectRadius;
                _particleEraser.TargetParticleType = command.TargetParticleType;
            });

        _commandHandler.AddCommandAction<ApplyParticleBrushCommand>(ApplyParticleBrush);

        _commandHandler.AddCommandAction<ChangeUGParallelBatchSize>(
            command => _ugParallelBatchSize = Math.Clamp(command.UGParallelBatchSize, 1, 32));
    }

    private void AddParticleType()
    {
        _particleTypes.AddNewType(Random.Shared.NextColor());

        // Extend fields of rule table
        _minInteractionRadii.Resize(_minInteractionRadii.FieldCount + 1);
        _maxInteractionRadii.Resize(_maxInteractionRadii.FieldCount + 1);
        _attractionFactors.Resize(_attractionFactors.FieldCount + 1);
        _densityWeights.Resize(_densityWeights.FieldCount + 1);

        _minInteractionRadii.RandomizeExtendedSpace(1);
        _maxInteractionRadii.RandomizeExtendedSpace(1);
        _attractionFactors.RandomizeExtendedSpace(1);
        _densityWeights.DiagonallyFill(1.0f, 0.5f);

        // Reassign the type id of particles
        _particles.ReassignParticleTypeIds(_particleTypes.Count);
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
        _particles.ReassignParticleTypeIds(_particleTypes.Count);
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

    private void ApplyParticleTypeBrush(ApplyParticleTypeBrushCommand command)
    {
        // Query cells with circle range
        bool success = _uniformGrid.GetCellsWithCircleRange(
            command.Position.X,
            command.Position.Y,
            command.EffectRadius,
            _extendedNeighboringCells);
        if (!success) { return; }

        // Validations
        int targetParticleType = command.TargetParticleType;
        bool useFilter = command.UseFilter;
        if (targetParticleType < -1 || targetParticleType >= _particleTypes.Count)
        {
            targetParticleType = -1;
        }
        if (command.FilterParticleType < 0 || command.FilterParticleType >= _particleTypes.Count)
        {
            useFilter = false;
        }

        List<int> targetParticleIndices = new(32);
        float dx, dy;
        Particle p;

        // Get particles which are in the range of brush
        foreach (int cellIndex in _extendedNeighboringCells)
        {
            foreach (int pIndex in _uniformGrid.GetParticleIndices(cellIndex))
            {
                p = _particles[pIndex];
                dx = command.Position.X - p.Position.X;
                dy = command.Position.Y - p.Position.Y;

                if (dx * dx + dy * dy <= command.EffectRadius * command.EffectRadius)
                {
                    targetParticleIndices.Add(pIndex);
                }
            }
        }

        // Modify the particle type of selected particles
        if (useFilter)
        {
            foreach (int pIndex in targetParticleIndices)
            {
                p = _particles[pIndex];
                if (p.TypeId != command.FilterParticleType) { continue; }

                if (targetParticleType != -1)
                {
                    p.TypeId = targetParticleType;
                }
                else
                {
                    // If TargetType is not -1, randomly assign a TypeId other than FilterType.
                    do { p.TypeId = Random.Shared.Next(_particleTypes.Count); }
                    while (p.TypeId == command.FilterParticleType);
                }
            }
        }
        else
        {
            foreach (int pIndex in targetParticleIndices)
            {
                p = _particles[pIndex];
                p.TypeId = (targetParticleType != -1)
                    ? targetParticleType
                    : Random.Shared.Next(_particleTypes.Count);
            }
        }
    }

    private void ApplyParticleEraser()
    {
        // Query cells with circle range
        bool success = _uniformGrid.GetCellsWithCircleRange(
            _particleEraser.Position.X,
            _particleEraser.Position.Y,
            _particleEraser.EraserRadius,
            _extendedNeighboringCells);
        if (!success) { return; }

        // Validation
        int targetParticleType = _particleEraser.TargetParticleType;
        if (targetParticleType < -1 || targetParticleType >= _particleTypes.Count)
        {
            targetParticleType = -1;
        }

        List<int> targetParticleIndices = new(32);
        float dx, dy;
        Particle p;

        // Put target particles into list
        foreach (int cellIndex in _extendedNeighboringCells)
        {
            foreach (int pIndex in _uniformGrid.GetParticleIndices(cellIndex))
            {
                p = _particles[pIndex];
                if (targetParticleType != -1 && p.TypeId != targetParticleType) { continue; }

                dx = _particleEraser.Position.X - p.Position.X;
                dy = _particleEraser.Position.Y - p.Position.Y;

                if (dx * dx + dy * dy <= _particleEraser.EraserRadius * _particleEraser.EraserRadius)
                {
                    targetParticleIndices.Add(pIndex);
                }
            }
        }

        // Sort targetParticleIndices in descending order
        targetParticleIndices.Sort((x, y) => y.CompareTo(x));
        foreach (int pIndex in targetParticleIndices)
        {
            _particles.RemoveAt(pIndex);
        }
    }

    private void ApplyParticleBrush(ApplyParticleBrushCommand command)
    {
        if (command.ParticleNumber < 1) { return; }

        // Validations
        int targetParticleType = command.TargetParticleType;
        if (targetParticleType < -1 || targetParticleType >= _particleTypes.Count)
        {
            targetParticleType = -1;
        }
        float squaredRadius = command.EffectRadius * command.EffectRadius;

        float x, y, dx, dy;

        // Create particles
        for (int i = 0; i < command.ParticleNumber; i++)
        {
            // Generate random position in the circle range
            do
            {
                x = (float)Random.Shared.NextDouble(
                    command.Position.X - command.EffectRadius,
                    command.Position.X + command.EffectRadius);
                y = (float)Random.Shared.NextDouble(
                    command.Position.Y - command.EffectRadius,
                    command.Position.Y + command.EffectRadius);
                dx = command.Position.X - x;
                dy = command.Position.Y - y;
            }
            while (dx * dx + dy * dy > squaredRadius);

            // Ensure the position is not out of the space
            x = Math.Clamp(x, 0, _width);
            y = Math.Clamp(y, 0, _height);

            _particles.Add(new Particle(
                (targetParticleType != -1) ? targetParticleType : Random.Shared.Next(_particleTypes.Count),
                new Vector2(x, y),
                Vector2.Zero));
        }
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
