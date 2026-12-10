namespace SwitchBlocks.Setups
{
    using System.Collections.Generic;
    using System.IO;
    using Behaviours;
    using Behaviours.Dummy;
    using Blocks;
    using Data;
    using Entities;
    using Factories.Drawables;
    using Grouping;
    using JumpKing.Player;
    using Settings;

    /// <summary>
    ///     Setup and cleanup as well as setup related fields.
    /// </summary>
    public static class SetupAuto
    {
        /// <summary>Whether the auto block appears inside the hitbox file and counts as used.</summary>
        public static bool IsUsed { get; set; }

        // We trust that map-makers never place different change blocks next to each other.
        /// <summary>Change duration blocks.</summary>
        public static Dictionary<int, IDuration> ChangeDuration { get; } =
            new Dictionary<int, IDuration>();

        /// <summary>On Warp blocks.</summary>
        public static Dictionary<int, IPosition> WarpOn { get; } =
            new Dictionary<int, IPosition>();

        /// <summary>Off Warp blocks.</summary>
        public static Dictionary<int, IPosition> WarpOff { get; } =
            new Dictionary<int, IPosition>();

        /// <summary>Screens that contain a wind enable block.</summary>
        public static HashSet<int> WindEnabled { get; } = new HashSet<int>();

        /// <summary>
        ///     Sets up data, entities, block behaviours and does other required actions.
        /// </summary>
        /// <param name="behaviourPre"><see cref="BehaviourPre" /> to give data to.</param>
        /// <param name="settings">Settings of the auto type.</param>
        /// <param name="body"><see cref="BodyComp" /> to register block behaviours to.</param>
        /// <param name="foregroundEntities">Entities that are supposed to be moved into the foreground.</param>
        /// <param name="midgroundEntities">Entities that are supposed to be moved into the midground.</param>
        public static void Setup(BehaviourPre behaviourPre, SettingsAuto settings, BodyComp body,
            List<EntityDraw> foregroundEntities, List<EntityDraw> midgroundEntities)
        {
            if (!IsUsed)
            {
                return;
            }

            var data = DataAuto.Instance;
            behaviourPre.Auto = data;

            var seedsDuration = DurationsAuto.TryDeserialize();
            var hasChanged = AssignByDuration(seedsDuration.SeedsDictionary);

            var seedsWarp = WarpAuto.TryDeserialize();
            hasChanged |= AssignByWarp(seedsWarp.SeedsDictionary);

            var entityLogic = new EntityLogicAuto(settings);
            if (data.DurationOn > 0 || data.DurationOff > 0)
            {
                var durationOn = data.DurationOn > 0 ? data.DurationOn : entityLogic.DurationOn;
                var durationOff = data.DurationOff > 0 ? data.DurationOff : entityLogic.DurationOff;
                entityLogic.UpdateDurations(durationOn, durationOff);
            }

            var xmlPath = Path.Combine(ModEntry.RootModFolder, ModConstants.Auto);
            if (Directory.Exists(xmlPath))
            {
                FactoryPlatforms.CreatePlatforms(xmlPath, ModEntry.TexturePath, DataAuto.Instance, entityLogic,
                    foregroundEntities, midgroundEntities);
                FactoryScrolling.CreatePlatformsSand(xmlPath, ModEntry.TexturePath, DataAuto.Instance, entityLogic,
                    foregroundEntities, midgroundEntities);
                FactoryScrolling.CreatePlatformsScrolling(xmlPath, ModEntry.TexturePath, DataAuto.Instance, entityLogic,
                    foregroundEntities, midgroundEntities, false);
            }
            else
            {
                xmlPath = Path.Combine(ModEntry.RootModFolder, "platforms", ModConstants.Auto);
                FactoryPlatforms.CreatePlatforms(xmlPath, Path.Combine(xmlPath, ModConstants.Textures),
                    DataAuto.Instance, entityLogic, foregroundEntities, midgroundEntities);

                xmlPath = Path.Combine(ModEntry.RootModFolder, "sands", ModConstants.Auto);
                FactoryScrolling.CreatePlatformsSand(xmlPath, Path.Combine(xmlPath, ModConstants.Textures),
                    DataAuto.Instance, entityLogic, foregroundEntities, midgroundEntities);

                xmlPath = Path.Combine(ModEntry.RootModFolder, "conveyors", ModConstants.Auto);
                FactoryScrolling.CreatePlatformsScrolling(xmlPath, Path.Combine(xmlPath, ModConstants.Textures),
                    DataAuto.Instance, entityLogic, foregroundEntities, midgroundEntities, false, true);
            }

            _ = body.RegisterBlockBehaviour(typeof(BlockAutoOn), new BehaviourAutoOn());

            _ = body.RegisterBlockBehaviour(typeof(BlockAutoOff), new BehaviourAutoOff());

            var behaviourReset = new BehaviourAutoReset(settings);
            _ = body.RegisterBlockBehaviour(typeof(BlockAutoReset), behaviourReset);

            if (ChangeDuration.Count != 0)
            {
                _ = body.RegisterBlockBehaviour(typeof(BlockAutoChangeDuration),
                    new BehaviourAutoChangeDuration(entityLogic));
            }

            if (WarpOn.Count != 0)
            {
                _ = body.RegisterBlockBehaviour(typeof(BlockAutoWarpOn), new BehaviourAutoWarpOn());
            }

            if (WarpOff.Count != 0)
            {
                _ = body.RegisterBlockBehaviour(typeof(BlockAutoWarpOff), new BehaviourAutoWarpOff());
            }

            if (ModDebug.IsDebug)
            {
                var debugInstance = ModDebug.Instance;
                debugInstance.EntityLogicAuto = entityLogic;
                debugInstance.BehaviourAutoReset = behaviourReset;

                if (!hasChanged)
                {
                    return;
                }

                seedsDuration.SaveToFile();
                seedsWarp.SaveToFile();
            }
            else
            {
                ChangeDuration.Clear();
                WarpOn.Clear();
                WarpOff.Clear();
            }
        }

        /// <summary>
        ///     Cleans up saving data, resetting fields and does other required actions.
        /// </summary>
        public static void Cleanup()
        {
            if (!IsUsed)
            {
                return;
            }

            DataAuto.Instance.SaveToFile();
            DataAuto.Reset();

            IsUsed = false;
        }

        /// <summary>
        ///     Assigns durations to all custom duration blocks.
        /// </summary>
        /// <param name="seedsDictionary">Seeds to use for assignment.</param>
        /// <returns><c>true</c> if the seeds file has changed, <c>false</c> otherwise.</returns>
        public static bool AssignByDuration(DurationSeedsDictionary seedsDictionary)
        {
            var hasChanged = false;
            if (seedsDictionary.Count != 0)
            {
                hasChanged |= Grouping.AssignFromSeed(seedsDictionary, ChangeDuration);
            }

            hasChanged |= Grouping.AssignDefaultToUnassigned(ChangeDuration, seedsDictionary);
            return hasChanged;
        }

        /// <summary>
        ///     Assigns warp positions to all warp blocks.
        /// </summary>
        /// <param name="seedsDictionary">Seeds to use for assignment.</param>
        /// <returns><c>true</c> if the seeds file has changed, <c>false</c> otherwise.</returns>
        public static bool AssignByWarp(WarpSeedsDictionary seedsDictionary)
        {
            var hasChanged = false;
            if (seedsDictionary.Count != 0)
            {
                hasChanged |= Grouping.AssignFromSeed(seedsDictionary, WarpOn, WarpOff);
            }

            hasChanged |= Grouping.AssignDefaultToUnassigned(WarpOn, seedsDictionary);
            hasChanged |= Grouping.AssignDefaultToUnassigned(WarpOff, seedsDictionary);
            return hasChanged;
        }
    }
}
