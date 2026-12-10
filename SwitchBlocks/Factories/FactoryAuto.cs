namespace SwitchBlocks.Factories
{
    using System;
    using System.Collections.Generic;
    using Blocks;
    using Blocks.Dummy;
    using JumpKing.API;
    using JumpKing.Level;
    using JumpKing.Level.Sampler;
    using JumpKing.Workshop;
    using Microsoft.Xna.Framework;
    using Setups;
    using Util;

    /// <summary>
    ///     Factory for auto blocks.
    /// </summary>
    public class FactoryAuto : IBlockFactory
    {
        /// <summary>Supported Block Codes.</summary>
        private static readonly HashSet<Color> SupportedBlockCodes = new HashSet<Color>
        {
            ModBlocks.AutoOn,
            ModBlocks.AutoOff,
            ModBlocks.AutoIceOn,
            ModBlocks.AutoIceOff,
            ModBlocks.AutoSnowOn,
            ModBlocks.AutoSnowOff,
            ModBlocks.AutoWaterOn,
            ModBlocks.AutoWaterOff,
            ModBlocks.AutoSandOn,
            ModBlocks.AutoSandOff,
            ModBlocks.AutoSlopeOn,
            ModBlocks.AutoSlopeOff,
            ModBlocks.AutoWarpOn,
            ModBlocks.AutoWarpOff,
            ModBlocks.AutoReset,
            ModBlocks.AutoResetFull,
            ModBlocks.AutoResetSolid,
            ModBlocks.AutoResetFullSolid,
            ModBlocks.AutoChangeDuration,
            ModBlocks.AutoChangeDurationOn,
            ModBlocks.AutoChangeDurationOff,
            ModBlocks.AutoWindEnable,
        };

        /// <summary>Solid Block Codes.</summary>
        private static readonly HashSet<Color> SolidBlocks = new HashSet<Color>
        {
            ModBlocks.AutoOn,
            ModBlocks.AutoOff,
            ModBlocks.AutoIceOn,
            ModBlocks.AutoIceOff,
            ModBlocks.AutoSnowOn,
            ModBlocks.AutoSnowOff,
            ModBlocks.AutoSandOn,
            ModBlocks.AutoSandOff,
            ModBlocks.AutoSlopeOn,
            ModBlocks.AutoSlopeOff,
            ModBlocks.AutoResetSolid,
            ModBlocks.AutoResetFullSolid,
        };

        /// <summary>Dictionary mapping the block-code to a function to properly handle all the possible blocks.</summary>
        private static readonly Dictionary<Color, Func<Rectangle, LevelTexture, int, int, int, IBlock>> BlockFactories
            = new Dictionary<Color, Func<Rectangle, LevelTexture, int, int, int, IBlock>>
            {
                [ModBlocks.AutoOn] = (rect, src, screen, x, y) => new BlockAutoOn(rect),
                [ModBlocks.AutoOff] = (rect, src, screen, x, y) => new BlockAutoOff(rect),
                [ModBlocks.AutoIceOn] = (rect, src, screen, x, y) => new BlockAutoIceOn(rect),
                [ModBlocks.AutoIceOff] = (rect, src, screen, x, y) => new BlockAutoIceOff(rect),
                [ModBlocks.AutoSnowOn] = (rect, src, screen, x, y) => new BlockAutoSnowOn(rect),
                [ModBlocks.AutoSnowOff] = (rect, src, screen, x, y) => new BlockAutoSnowOff(rect),
                [ModBlocks.AutoWaterOn] = (rect, src, screen, x, y) => new BlockAutoWaterOn(rect),
                [ModBlocks.AutoWaterOff] = (rect, src, screen, x, y) => new BlockAutoWaterOff(rect),
                [ModBlocks.AutoSandOn] = (rect, src, screen, x, y) => new BlockAutoSandOn(rect),
                [ModBlocks.AutoSandOff] = (rect, src, screen, x, y) => new BlockAutoSandOff(rect),
                [ModBlocks.AutoSlopeOn] = (rect, src, screen, x, y) =>
                    new BlockAutoSlopeOn(rect, Slopes.GetSlopeType(src, screen, x, y)),
                [ModBlocks.AutoSlopeOff] = (rect, src, screen, x, y) =>
                    new BlockAutoSlopeOff(rect, Slopes.GetSlopeType(src, screen, x, y)),
                [ModBlocks.AutoWarpOn] = (rect, src, screen, x, y) =>
                {
                    var b = new BlockAutoWarpOn(rect);
                    SetupAuto.WarpOn[((screen + 1) * 10000) + (x * 100) + y] = b;
                    return b;
                },
                [ModBlocks.AutoWarpOff] = (rect, src, screen, x, y) =>
                {
                    var b = new BlockAutoWarpOff(rect);
                    SetupAuto.WarpOff[((screen + 1) * 10000) + (x * 100) + y] = b;
                    return b;
                },
                [ModBlocks.AutoReset] = (rect, src, screen, x, y) => new BlockAutoReset(rect),
                [ModBlocks.AutoResetFull] = (rect, src, screen, x, y) => new BlockAutoResetFull(rect),
                [ModBlocks.AutoResetSolid] = (rect, src, screen, x, y) => new BlockAutoResetSolid(rect),
                [ModBlocks.AutoResetFullSolid] = (rect, src, screen, x, y) => new BlockAutoResetFullSolid(rect),
                [ModBlocks.AutoChangeDuration] = (rect, src, screen, x, y) =>
                {
                    var b = new BlockAutoChangeDuration(rect);
                    SetupAuto.ChangeDuration[((screen + 1) * 10000) + (x * 100) + y] = b;
                    return b;
                },
                [ModBlocks.AutoChangeDurationOn] = (rect, src, screen, x, y) =>
                {
                    var b = new BlockAutoChangeDurationOn(rect);
                    SetupAuto.ChangeDuration[((screen + 1) * 10000) + (x * 100) + y] = b;
                    return b;
                },
                [ModBlocks.AutoChangeDurationOff] = (rect, src, screen, x, y) =>
                {
                    var b = new BlockAutoChangeDurationOff(rect);
                    SetupAuto.ChangeDuration[((screen + 1) * 10000) + (x * 100) + y] = b;
                    return b;
                },
                [ModBlocks.AutoWindEnable] = (rect, src, screen, x, y) =>
                {
                    _ = SetupAuto.WindEnabled.Add(screen);
                    return new BlockWind();
                },
            };

        /// <summary>Last maps <c>ulong</c> steam id a block has been created for.</summary>
        public static ulong LastUsedMapId { get; private set; } = ulong.MaxValue;

        /// <inheritdoc />
        public bool CanMakeBlock(Color blockCode, Level level)
            => SupportedBlockCodes.Contains(blockCode)
               || IsConveyorOn(blockCode)
               || IsConveyorOff(blockCode);

        /// <inheritdoc />
        public bool IsSolidBlock(Color blockCode)
            => SolidBlocks.Contains(blockCode)
               || IsConveyorOn(blockCode)
               || IsConveyorOff(blockCode);

        /// <inheritdoc />
        public IBlock GetBlock(Color blockCode, Rectangle blockRect, Level level, LevelTexture textureSrc,
            int currentScreen, int x, int y)
        {
            if (LastUsedMapId != level.ID)
            {
                SetupAuto.ChangeDuration.Clear();
                SetupAuto.WarpOn.Clear();
                SetupAuto.WarpOff.Clear();
                SetupAuto.WindEnabled.Clear();
                LastUsedMapId = level.ID;
            }

            if (BlockFactories.TryGetValue(blockCode, out var factory))
            {
                return factory(blockRect, textureSrc, currentScreen, x, y);
            }

            if (IsConveyorOn(blockCode))
            {
                return new BlockAutoConveyorOn(blockRect, blockCode.B);
            }

            if (IsConveyorOff(blockCode))
            {
                return new BlockAutoConveyorOff(blockRect, blockCode.R);
            }

            throw new InvalidOperationException(
                $"{nameof(FactoryAuto)} cannot create a block with Color ({blockCode.R}, {blockCode.G}, {blockCode.B})");
        }

        /// <summary>
        ///     Check if the block-code is that of a <see cref="BlockAutoConveyorOn" />
        /// </summary>
        /// <param name="blockCode">The block code to check.</param>
        /// <returns><c>true</c> if it is a <see cref="BlockAutoConveyorOn" /> valid color, <c>false</c> otherwise.</returns>
        private static bool IsConveyorOn(Color blockCode) =>
            blockCode.R == ModBlocks.AutoConveyorOn.R
            && blockCode.G == ModBlocks.AutoConveyorOn.G
            && blockCode.B >= 1
            && blockCode.B <= 30;

        /// <summary>
        ///     Check if the block-code is that of a <see cref="BlockAutoConveyorOff" />
        /// </summary>
        /// <param name="blockCode">The block code to check.</param>
        /// <returns><c>true</c> if it is a <see cref="BlockAutoConveyorOff" /> valid color, <c>false</c> otherwise.</returns>
        private static bool IsConveyorOff(Color blockCode) =>
            blockCode.G == ModBlocks.AutoConveyorOff.G
            && blockCode.B == ModBlocks.AutoConveyorOff.B
            && blockCode.R >= 1
            && blockCode.R <= 30;
    }
}
