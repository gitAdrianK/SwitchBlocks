namespace SwitchBlocks.Menus
{
    using System.IO;
    using BehaviorTree;
    using Blocks;
    using Data;
    using JumpKing;
    using Setups;

    /// <summary>
    ///     A <see cref="IBTnode" /> responsible for reloading various seeds/resets/durations files.
    /// </summary>
    public class NodeReloadSeeds : IBTnode
    {
        /// <inheritdoc />
        protected override BTresult MyRun(TickData tickData)
        {
            var directoryBin = new DirectoryInfo(Game1.instance.contentManager.root);
            if (directoryBin.Name != "bin" || directoryBin.Parent == null)
            {
                Game1.instance.contentManager.audio.menu.MenuFail.Play();
                return BTresult.Failure;
            }

            var directorySaves = Path.Combine(directoryBin.Parent.FullName, ModConstants.Folder, ModConstants.Saves);
            if (!Directory.Exists(directorySaves))
            {
                Game1.instance.contentManager.audio.menu.MenuFail.Play();
                return BTresult.Failure;
            }

            this.ReloadSeedsAuto(directorySaves);
            this.ReloadSeedsBasic(directorySaves);
            this.ReloadSeedsCountdown(directorySaves);
            this.ReloadSeedsGroup(directorySaves);
            this.ReloadSeedsSequence(directorySaves);

            Game1.instance.contentManager.audio.menu.Select.Play();
            return BTresult.Success;
        }

        private void ReloadSeedsAuto(string directorySaves)
        {
            if (!SetupAuto.IsUsed)
            {
                return;
            }

            foreach (var block in SetupAuto.ChangeDuration.Values)
            {
                block.Value = ModBlockDuration.NotAssigned;
            }

            var seedsDuration = DurationsAuto.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixDurations}{ModConstants.Auto}{ModConstants.SuffixSav}"));
            if (SetupAuto.AssignByDuration(seedsDuration.SeedsDictionary))
            {
                seedsDuration.SaveToFile();
            }

            foreach (var blocks in SetupAuto.WarpOn.Values)
            {
                blocks.Value = ModBlockPosition.NotAssigned;
            }

            foreach (var blocks in SetupAuto.WarpOff.Values)
            {
                blocks.Value = ModBlockPosition.NotAssigned;
            }

            var seedsWarp = WarpAuto.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixWarp}{ModConstants.Auto}{ModConstants.SuffixSav}"));
            if (SetupAuto.AssignByWarp(seedsWarp.SeedsDictionary))
            {
                seedsWarp.SaveToFile();
            }
        }

        private void ReloadSeedsBasic(string directorySaves)
        {
            if (!SetupBasic.IsUsed)
            {
                return;
            }

            foreach (var block in SetupBasic.SingleUseLevers.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupBasic.Resets.Values)
            {
                block.Value = new int[0];
            }

            var seedsId = SeedsBasic.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixSeeds}{ModConstants.Basic}{ModConstants.SuffixSav}"));
            var resets = ResetsBasic.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixResets}{ModConstants.Basic}{ModConstants.SuffixSav}"));
            if (!SetupBasic.AssignByGroups(seedsId.SeedsDictionary, resets.Resets))
            {
                return;
            }

            seedsId.SaveToFile();
            resets.SaveToFile();
        }

        private void ReloadSeedsCountdown(string directorySaves)
        {
            if (!SetupCountdown.IsUsed)
            {
                return;
            }

            foreach (var block in SetupCountdown.SingleUseLevers.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupCountdown.Resets.Values)
            {
                block.Value = new int[0];
            }

            foreach (var block in SetupCountdown.CustomDurationLevers.Values)
            {
                block.Value = ModBlockDuration.NotAssigned;
            }

            var seedsId = SeedsCountdown.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixSeeds}{ModConstants.Countdown}{ModConstants.SuffixSav}"));
            var resets = ResetsCountdown.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixResets}{ModConstants.Countdown}{ModConstants.SuffixSav}"));

            if (SetupCountdown.AssignByGroups(seedsId.SeedsDictionary, resets.Resets))
            {
                seedsId.SaveToFile();
                resets.SaveToFile();
            }

            var seedsDuration = DurationsCountdown.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixDurations}{ModConstants.Countdown}{ModConstants.SuffixSav}"));
            if (SetupCountdown.AssignByDuration(seedsDuration.SeedsDictionary))
            {
                seedsDuration.SaveToFile();
            }
        }

        private void ReloadSeedsGroup(string directorySaves)
        {
            if (!SetupGroup.IsUsed)
            {
                return;
            }

            foreach (var block in SetupGroup.BlocksGroupA.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupGroup.BlocksGroupB.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupGroup.BlocksGroupC.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupGroup.BlocksGroupD.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupGroup.Deactivates.Values)
            {
                block.Value = new int[0];
            }

            foreach (var block in SetupGroup.Resets.Values)
            {
                block.Value = new int[0];
            }

            var instance = DataGroup.Instance;
            instance.Groups.Clear();

            var seeds = SeedsGroup.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixSeeds}{ModConstants.Group}{ModConstants.SuffixSav}"));
            var resets = ResetsGroup.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixResets}{ModConstants.Group}{ModConstants.SuffixSav}"));
            var deactivates = DeactivatesGroup.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixDeactivates}{ModConstants.Group}{ModConstants.SuffixSav}"));
            if (!SetupGroup.AssignGroupIds(DataGroup.Instance.Groups, seeds.SeedsDictionary, resets.Resets,
                    deactivates.Deactivates))
            {
                return;
            }

            seeds.SaveToFile();
            resets.SaveToFile();
            deactivates.SaveToFile();
        }

        private void ReloadSeedsSequence(string directorySaves)
        {
            if (!SetupSequence.IsUsed)
            {
                return;
            }

            foreach (var block in SetupSequence.BlocksSequenceA.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupSequence.BlocksSequenceB.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupSequence.BlocksSequenceC.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupSequence.BlocksSequenceD.Values)
            {
                block.Value = ModBlockId.NotAssigned;
            }

            foreach (var block in SetupSequence.Resets.Values)
            {
                block.Value = new int[0];
            }

            var instance = DataSequence.Instance;
            instance.Groups.Clear();

            var seeds = SeedsSequence.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixSeeds}{ModConstants.Sequence}{ModConstants.SuffixSav}"));
            var resets = ResetsSequence.TryDeserialize(Path.Combine(directorySaves,
                $"{ModConstants.PrefixResets}{ModConstants.Sequence}{ModConstants.SuffixSav}"));

            if (SetupSequence.AssignSequenceIds(instance.Groups, seeds.SeedsDictionary, resets.Resets))
            {
                seeds.SaveToFile();
                resets.SaveToFile();
            }

            foreach (var defaultId in ModDebug.Instance.DefaultActiveSequence)
            {
                if (instance.Groups.TryGetValue(defaultId, out var group))
                {
                    group.ActivatedTick = int.MaxValue;
                }

                _ = instance.Active.Add(defaultId);
            }
        }
    }
}
