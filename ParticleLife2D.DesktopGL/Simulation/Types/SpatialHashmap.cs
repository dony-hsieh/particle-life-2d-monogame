using System;
using System.Collections.Generic;

namespace ParticleLife2D.DesktopGL.Simulation.Types;

public class SpatialHashmap
{
    private readonly Dictionary<(int x, int y), List<Particle>> _cellBuckets;
    private readonly Dictionary<(int x, int y), List<Particle>> _searchableParticles;

    public int SpaceWidth { get; set; }
    public int SpaceHeight { get; set; }
    public int CellSize { get; set; }
    public bool WrappedBoundary { get; set; }

    public SpatialHashmap(int cellSize, int spaceWidth, int spaceHeight , bool wrappedBoundary = false)
    {
        _cellBuckets = [];
        _searchableParticles = [];

        SpaceWidth = spaceWidth;
        SpaceHeight = spaceHeight;
        CellSize = cellSize;
        WrappedBoundary = wrappedBoundary;
    }

    public void Initialize(IEnumerable<Particle> particles)
    {
        _cellBuckets.Clear();
        _searchableParticles.Clear();

        foreach (Particle particle in particles)
        {
            int xIndex = (int)Math.Floor(particle.Position.X / CellSize);
            int yIndex = (int)Math.Floor(particle.Position.Y / CellSize);

            _cellBuckets.TryGetValue((xIndex, yIndex), out var bucket);

            if (bucket != null)
            {
                bucket.Add(particle);
            }
            else
            {
                _cellBuckets[(xIndex, yIndex)] = [particle];
            }
        }

        if (WrappedBoundary)
        {
            FindWrappedCellNeighbors();
        }
        else
        {
            FindCellNeighbors();
        }
    }

    public List<Particle>? GetSearchableParticles(Particle particle)
    {
        int xIndex = (int)Math.Floor(particle.Position.X / CellSize);
        int yIndex = (int)Math.Floor(particle.Position.Y / CellSize);

        _searchableParticles.TryGetValue((xIndex, yIndex), out var particles);

        return particles;
    }

    private void FindCellNeighbors()
    {
        int x, y;
        int xOffset, yOffset;
        int nx, ny;

        foreach (var cell in _cellBuckets.Keys)
        {
            (x, y) = cell;
            List<Particle> neighboringParticles = [];

            for (yOffset = -1; yOffset <= 1; yOffset++)
            {
                for (xOffset = -1; xOffset <= 1; xOffset++)
                {
                    nx = x + xOffset;
                    ny = y + yOffset;
                    if (_cellBuckets.ContainsKey((nx, ny)))
                    {
                        neighboringParticles.AddRange(_cellBuckets[(nx, ny)]);
                    }
                }
            }

            if (neighboringParticles.Count > 0)
            {
                _searchableParticles[cell] = neighboringParticles;
            }
        }
    }

    private void FindWrappedCellNeighbors()
    {
        int x, y;
        int xOffset, yOffset;
        int nx, ny;
        int rowCells = (int)Math.Ceiling((double)SpaceHeight / CellSize);
        int colCells = (int)Math.Ceiling((double)SpaceWidth / CellSize);

        foreach (var cell in _cellBuckets.Keys)
        {
            (x, y) = cell;
            List<Particle> neighboringParticles = [];

            for (yOffset = -1; yOffset <= 1; yOffset++)
            {
                for (xOffset = -1; xOffset <= 1; xOffset++)
                {
                    nx = (x + xOffset) % colCells;
                    ny = (y + yOffset) % rowCells;
                    if (_cellBuckets.ContainsKey((nx, ny)))
                    {
                        neighboringParticles.AddRange(_cellBuckets[(nx, ny)]);
                    }
                }
            }

            if (neighboringParticles.Count > 0)
            {
                _searchableParticles[cell] = neighboringParticles;
            }
        }
    }
}
