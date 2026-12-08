using Microsoft.Xna.Framework;
using ParticleLife2D.Core.FileIO.FileModels;
using ParticleLife2D.Core.Simulation;
using ParticleLife2D.Core.Simulation.Collections;
using ParticleLife2D.Core.Simulation.Types;
using System.Collections.Generic;

namespace ParticleLife2D.Core.Application.SnapshotTools;

public class SnapshotModelConverter
{
    public static SnapshotZip ToSnapshotZip(ISpaceState space, ManifestJson manifest)
    {
        SnapshotZip snapshot = new()
        {
            Manifest = manifest
        };
        ContainedFilenameJson containedFilename = manifest.ContainedFilename;

        if (!string.IsNullOrWhiteSpace(containedFilename.RuleParameter))
        {
            snapshot.RuleParameter = ToRuleParameterJson(space);
        }
        if (!string.IsNullOrWhiteSpace(containedFilename.SimulationSetting))
        {
            snapshot.SimulationSetting = ToSimulationSettingJson(space);
        }
        if (!string.IsNullOrWhiteSpace(containedFilename.ParticleSnapshot))
        {
            snapshot.ParticleSnapshot = ToParticleCsvList(space);
        }

        return snapshot;
    }

    public static SimSnapshot ToSimSnapshot(SnapshotZip snapshotZip)
    {
        SimSnapshot simSnapshot = new();

        if (snapshotZip.SimulationSetting is SimulationSettingJson simulationSettingJson)
        {
            simSnapshot.ContainsSimulationSetting = true;
            simSnapshot.SimulationSetting = new SimulationSetting()
            {
                WrappedBoundary = simulationSettingJson.WrappedBoundary,
                TimeStepFactor = simulationSettingJson.TimeStepFactor,
                RepulsionFactor = simulationSettingJson.RepulsionFactor,
                VelocityDecayRatio = simulationSettingJson.VelocityDecayRatio
            };
        }

        if (snapshotZip.RuleParameter is RuleParameterJson ruleParameterJson)
        {
            simSnapshot.ContainsRuleParameter = true;
            simSnapshot.RuleParameter = new RuleParameter()
            {
                ParticleTypes = new ParticleTypeCollection(ToColorArray(ruleParameterJson.TypeColors)),
                AttractionFactors = ToRuleTableFloat(ruleParameterJson.AttractionFactors),
                MinInteractionRadii = ToRuleTableFloat(ruleParameterJson.MinInteractionRadii),
                MaxInteractionRadii = ToRuleTableFloat(ruleParameterJson.MaxInteractionRadii),
                DensityWeights = ToRuleTableFloat(ruleParameterJson.DensityWeights),
                MinDensityThreshold = ruleParameterJson.MinDensityThreshold,
                MaxDensityThreshold = ruleParameterJson.MaxDensityThreshold
            };
        }

        if (snapshotZip.ParticleSnapshot is List<ParticleCsv> particleCsvs)
        {
            simSnapshot.ContainsParticleSnapshot = true;
            simSnapshot.Particles = ToParticleList(particleCsvs);
        }

        return simSnapshot;
    }

    private static RuleParameterJson ToRuleParameterJson(ISpaceState space)
    {
        return new RuleParameterJson()
        {
            TypeColors = ToColorJsonArray(space.ParticleTypes.GetColorArray()),
            AttractionFactors = new RuleTableJson()
            {
                ValueMatrix = space.AttractionFactors.GetValueMatrix(),
                LowerBound = null,  // User is not allowed to modify the value bounds of this rule table
                UpperBound = null
            },
            MinInteractionRadii = new RuleTableJson()
            {
                ValueMatrix = space.MinInteractionRadii.GetValueMatrix(),
                LowerBound = space.MinInteractionRadii.LowerBound,
                UpperBound = space.MinInteractionRadii.UpperBound
            },
            MaxInteractionRadii = new RuleTableJson()
            {
                ValueMatrix = space.MaxInteractionRadii.GetValueMatrix(),
                LowerBound = space.MaxInteractionRadii.LowerBound,
                UpperBound = space.MaxInteractionRadii.UpperBound
            },
            DensityWeights = new RuleTableJson()
            {
                ValueMatrix = space.DensityWeights.GetValueMatrix(),
                LowerBound = null,  // User is not allowed to modify the value bounds of this rule table
                UpperBound = null
            },
            MinDensityThreshold = space.MinDensityThreshold,
            MaxDensityThreshold = space.MaxDensityThreshold
        };
    }

    private static RuleTableFloat ToRuleTableFloat(RuleTableJson ruleTableJson)
    {
        RuleTableFloat ruleTableFloat = new(
            ruleTableJson.ValueMatrix.GetLength(0),
            (float)ruleTableJson.LowerBound!,
            (float)ruleTableJson.UpperBound!);

        ruleTableFloat.Fill(ruleTableJson.ValueMatrix);

        return ruleTableFloat;
    }

    private static SimulationSettingJson ToSimulationSettingJson(ISpaceState space)
    {
        return new SimulationSettingJson()
        {
            WrappedBoundary = space.WrappedBoundary,
            TimeStepFactor = space.TimeStepFactor,
            RepulsionFactor = space.RepulsionFactor,
            VelocityDecayRatio = space.VelocityDecayRatio
        };
    }

    private static List<ParticleCsv> ToParticleCsvList(ISpaceState space)
    {
        List<ParticleCsv> particleCsvs = new(space.Particles.Count);

        foreach (Particle p in space.Particles)
        {
            particleCsvs.Add(new ParticleCsv()
            {
                TypeId = p.TypeId,
                PositionX = p.Position.X,
                PositionY = p.Position.Y,
                VelocityX = p.Velocity.X,
                VelocityY = p.Velocity.Y,
                LocalDensity = p.LocalDensity
            });
        }

        return particleCsvs;
    }

    private static List<Particle> ToParticleList(List<ParticleCsv> particleCsvs)
    {
        List<Particle> particles = new(particleCsvs.Count);
        Particle p;

        foreach (ParticleCsv pCsv in particleCsvs)
        {
            p = new Particle(
                pCsv.TypeId,
                new Vector2(pCsv.PositionX, pCsv.PositionY),
                new Vector2(pCsv.VelocityX, pCsv.VelocityY))
            {
                LocalDensity = pCsv.LocalDensity
            };

            particles.Add(p);
        }

        return particles;
    }

    private static ColorJson[] ToColorJsonArray(Color[] colors)
    {
        ColorJson[] colorJsons = new ColorJson[colors.Length];

        for (int i = 0; i < colors.Length; i++)
        {
            colorJsons[i] = new ColorJson()
            {
                R = colors[i].R,
                G = colors[i].G,
                B = colors[i].B,
                A = colors[i].A
            };
        }

        return colorJsons;
    }

    private static Color[] ToColorArray(ColorJson[] colorJsons)
    {
        Color[] colors = new Color[colorJsons.Length];

        for (int i = 0; i < colorJsons.Length; i++)
        {
            colors[i] = new Color(
                colorJsons[i].R,
                colorJsons[i].G,
                colorJsons[i].B,
                colorJsons[i].A);
        }

        return colors;
    }
}
