namespace SwitchBlocks
{
    using Blocks;
    using Blocks.Dummy;
    using Factories;
    using Microsoft.Xna.Framework;

    /// <summary>
    ///     Collection of block-colors that are used by the mod.
    /// </summary>
    public static class ModBlocks
    {
        /*
            Colour patterns are:

            1_ = Auto
            2_ = Basic
            3_ = Countdown
            4_ = Sand
            5_ = Group
            6_ = Sequence
            7_ = Jump (possesses a legacy variant)
            8_ = Threshold

            R: 238, G: 124, B:   _ = On
            R: 238, G: 125, B:   _ = On, from other mod/Other
            R:   _, G: 124, B: 238 = Off
            R:   _, G: 125, B: 238 = Off, from other mod/Other
            R: 238, G:   _, B: 124 = Levers/Other
            R: 238, G:   _, B: 125 = More Levers/Other

            R:  238, G: 110, B: 1-30 = On, Auto, conveyor speeds
            R: 1-30, G: 110, B:  238 = Off, Auto, conveyor speeds
            R:  238, G: 120, B: 1-30 = On, Basic, conveyor speeds
            R: 1-30, G: 120, B:  238 = Off, Basic, conveyor speeds
            R:  238, G: 130, B: 1-30 = On, Countdown, conveyor speeds
            R: 1-30, G: 130, B:  238 = Off, Countdown, conveyor speeds
            R:  238, G: 170, B: 1-30 = On, Basic, conveyor speeds
            R: 1-30, G: 170, B:  238 = Off, Basic, conveyor speeds
        */


        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoOn" />.</summary>
        public static readonly Color AutoOn = new Color(238, 124, 10);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoOff" />.</summary>
        public static readonly Color AutoOff = new Color(10, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoIceOn" />.</summary>
        public static readonly Color AutoIceOn = new Color(238, 124, 11);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoIceOff" />.</summary>
        public static readonly Color AutoIceOff = new Color(11, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoSnowOn" />.</summary>
        public static readonly Color AutoSnowOn = new Color(238, 124, 12);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoSnowOff" />.</summary>
        public static readonly Color AutoSnowOff = new Color(12, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoWaterOn" />.</summary>
        public static readonly Color AutoWaterOn = new Color(238, 124, 13);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoWaterOff" />.</summary>
        public static readonly Color AutoWaterOff = new Color(13, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoSandOn" />.</summary>
        public static readonly Color AutoSandOn = new Color(238, 124, 14);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoSandOff" />.</summary>
        public static readonly Color AutoSandOff = new Color(14, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoSlopeOn" />.</summary>
        public static readonly Color AutoSlopeOn = new Color(238, 124, 15);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoSlopeOff" />.</summary>
        public static readonly Color AutoSlopeOff = new Color(15, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoWarpOn" /></summary>
        public static readonly Color AutoWarpOn = new Color(238, 125, 10);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoWarpOff" /></summary>
        public static readonly Color AutoWarpOff = new Color(10, 125, 238);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockAutoConveyorOn" />.
        ///     The valid blue values are from 1 to 30 and will be checked for in the <see cref="FactoryAuto" />.
        /// </summary>
        public static readonly Color AutoConveyorOn = new Color(238, 110, 0);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockAutoConveyorOff" />.
        ///     The valid red values are from 1 to 30 and will be checked for in the <see cref="FactoryAuto" />.
        /// </summary>
        public static readonly Color AutoConveyorOff = new Color(0, 110, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoReset" />.</summary>
        public static readonly Color AutoReset = new Color(238, 11, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoResetFull" />.</summary>
        public static readonly Color AutoResetFull = new Color(238, 12, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoResetSolid" />.</summary>
        public static readonly Color AutoResetSolid = new Color(238, 11, 125);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoResetFullSolid" />.</summary>
        public static readonly Color AutoResetFullSolid = new Color(238, 12, 125);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoChangeDuration" />.</summary>
        public static readonly Color AutoChangeDuration = new Color(238, 13, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoChangeDurationOn" />.</summary>
        public static readonly Color AutoChangeDurationOn = new Color(238, 14, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockAutoChangeDurationOff" />.</summary>
        public static readonly Color AutoChangeDurationOff = new Color(238, 15, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockWind" />. Enabling wind on the screen its placed.</summary>
        public static readonly Color AutoWindEnable = new Color(238, 17, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicOn" />.</summary>
        public static readonly Color BasicOn = new Color(238, 124, 20);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicOff" />.</summary>
        public static readonly Color BasicOff = new Color(20, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicIceOn" />.</summary>
        public static readonly Color BasicIceOn = new Color(238, 124, 21);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicIceOff" />.</summary>
        public static readonly Color BasicIceOff = new Color(21, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSnowOn" />.</summary>
        public static readonly Color BasicSnowOn = new Color(238, 124, 22);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSnowOff" />.</summary>
        public static readonly Color BasicSnowOff = new Color(22, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicWaterOn" />.</summary>
        public static readonly Color BasicWaterOn = new Color(238, 124, 23);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicWaterOff" />.</summary>
        public static readonly Color BasicWaterOff = new Color(23, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSandOn" />.</summary>
        public static readonly Color BasicSandOn = new Color(238, 124, 24);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSandOff" />.</summary>
        public static readonly Color BasicSandOff = new Color(24, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSlopeOn" />.</summary>
        public static readonly Color BasicSlopeOn = new Color(238, 124, 25);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSlopeOff" />.</summary>
        public static readonly Color BasicSlopeOff = new Color(25, 124, 238);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicConveyorOn" />.
        ///     The valid blue values are from 1 to 30 and will be checked for in the <see cref="FactoryBasic" />.
        /// </summary>
        public static readonly Color BasicConveyorOn = new Color(238, 120, 0);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicConveyorOff" />.
        ///     The valid red values are from 1 to 30 and will be checked for in the <see cref="FactoryBasic" />.
        /// </summary>
        public static readonly Color BasicConveyorOff = new Color(0, 120, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicMoveUpOn" />.</summary>
        public static readonly Color BasicMoveUpOn = new Color(238, 125, 21);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicMoveUpOff" />.</summary>
        public static readonly Color BasicMoveUpOff = new Color(21, 125, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicInfinityJumpOn" />.</summary>
        public static readonly Color BasicInfinityJumpOn = new Color(238, 125, 22);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicInfinityJumpOff" />.</summary>
        public static readonly Color BasicInfinityJumpOff = new Color(22, 125, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicLever" />.</summary>
        public static readonly Color BasicLever = new Color(238, 21, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicLeverOn" />, that can only turn the state on.</summary>
        public static readonly Color BasicLeverOn = new Color(238, 22, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicLeverOff" />, that can only turn the state off.</summary>
        public static readonly Color BasicLeverOff = new Color(238, 23, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicLeverSolid" />.</summary>
        public static readonly Color BasicLeverSolid = new Color(238, 24, 124);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicLeverSolidOn" />, that can only turn the state
        ///     on.
        /// </summary>
        public static readonly Color BasicLeverSolidOn = new Color(238, 25, 124);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicLeverSolidOff" />, that can only turn the state
        ///     off.
        /// </summary>
        public static readonly Color BasicLeverSolidOff = new Color(238, 26, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSingleUse" />.</summary>
        public static readonly Color BasicSingleUse = new Color(238, 21, 125);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicSingleUseOn" />, that can only turn the state
        ///     on.
        /// </summary>
        public static readonly Color BasicSingleUseOn = new Color(238, 22, 125);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicSingleUseOff" />, that can only turn the state
        ///     off.
        /// </summary>
        public static readonly Color BasicSingleUseOff = new Color(238, 23, 125);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicSingleUseSolid" />.</summary>
        public static readonly Color BasicSingleUseSolid = new Color(238, 24, 125);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicSingleUseSolidOn" />, that can only turn the state
        ///     on.
        /// </summary>
        public static readonly Color BasicSingleUseSolidOn = new Color(238, 25, 125);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockBasicSingleUseSolidOff" />, that can only turn the state
        ///     off.
        /// </summary>
        public static readonly Color BasicSingleUseSolidOff = new Color(238, 26, 125);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicReset" />.</summary>
        public static readonly Color BasicReset = new Color(238, 27, 125);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockBasicResetSolid" />.</summary>
        public static readonly Color BasicResetSolid = new Color(238, 28, 125);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockWind" />. Enabling wind on the screen its placed.</summary>
        public static readonly Color BasicWindEnable = new Color(238, 27, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownOn" />.</summary>
        public static readonly Color CountdownOn = new Color(238, 124, 30);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownOff" />.</summary>
        public static readonly Color CountdownOff = new Color(30, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownIceOn" />.</summary>
        public static readonly Color CountdownIceOn = new Color(238, 124, 31);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownIceOff" />.</summary>
        public static readonly Color CountdownIceOff = new Color(31, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSnowOn" />.</summary>
        public static readonly Color CountdownSnowOn = new Color(238, 124, 32);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSnowOff" />.</summary>
        public static readonly Color CountdownSnowOff = new Color(32, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownWaterOn" />.</summary>
        public static readonly Color CountdownWaterOn = new Color(238, 124, 33);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownWaterOff" />.</summary>
        public static readonly Color CountdownWaterOff = new Color(33, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSandOn" />.</summary>
        public static readonly Color CountdownSandOn = new Color(238, 124, 34);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSandOff" />.</summary>
        public static readonly Color CountdownSandOff = new Color(34, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSlopeOn" />.</summary>
        public static readonly Color CountdownSlopeOn = new Color(238, 124, 35);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSlopeOff" />.</summary>
        public static readonly Color CountdownSlopeOff = new Color(35, 124, 238);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockCountdownConveyorOn" />.
        ///     The valid blue values are from 1 to 30 and will be checked for in the <see cref="FactoryCountdown" />.
        /// </summary>
        public static readonly Color CountdownConveyorOn = new Color(238, 130, 0);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockCountdownConveyorOff" />.
        ///     The valid red values are from 1 to 30 and will be checked for in the <see cref="FactoryCountdown" />.
        /// </summary>
        public static readonly Color CountdownConveyorOff = new Color(0, 130, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownLever" />.</summary>
        public static readonly Color CountdownLever = new Color(238, 31, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSingleUse" />.</summary>
        public static readonly Color CountdownSingleUse = new Color(238, 32, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownCustomDuration" />.</summary>
        public static readonly Color CountdownCustomDuration = new Color(238, 33, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownLeverSolid" />.</summary>
        public static readonly Color CountdownLeverSolid = new Color(238, 34, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownSingleUseSolid" />.</summary>
        public static readonly Color CountdownSingleUseSolid = new Color(238, 35, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownCustomDurationSolid" />.</summary>
        public static readonly Color CountdownCustomDurationSolid = new Color(238, 36, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownReset" />.</summary>
        public static readonly Color CountdownReset = new Color(238, 38, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockCountdownResetSolid" />.</summary>
        public static readonly Color CountdownResetSolid = new Color(238, 39, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockWind" />. Enabling wind on the screen its placed.</summary>
        public static readonly Color CountdownWindEnable = new Color(238, 37, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupA" />.</summary>
        public static readonly Color GroupA = new Color(238, 124, 50);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupB" />.</summary>
        public static readonly Color GroupB = new Color(50, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupC" />.</summary>
        public static readonly Color GroupC = new Color(124, 238, 50);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupD" />.</summary>
        public static readonly Color GroupD = new Color(50, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupIceA" />.</summary>
        public static readonly Color GroupIceA = new Color(238, 124, 51);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupIceB" />.</summary>
        public static readonly Color GroupIceB = new Color(51, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupIceC" />.</summary>
        public static readonly Color GroupIceC = new Color(124, 238, 51);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupIceD" />.</summary>
        public static readonly Color GroupIceD = new Color(51, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSnowA" />.</summary>
        public static readonly Color GroupSnowA = new Color(238, 124, 52);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSnowB" />.</summary>
        public static readonly Color GroupSnowB = new Color(52, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSnowC" />.</summary>
        public static readonly Color GroupSnowC = new Color(124, 238, 52);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSnowD" />.</summary>
        public static readonly Color GroupSnowD = new Color(52, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSlopeA" />.</summary>
        public static readonly Color GroupSlopeA = new Color(238, 124, 55);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSlopeB" />.</summary>
        public static readonly Color GroupSlopeB = new Color(55, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSlopeC" />.</summary>
        public static readonly Color GroupSlopeC = new Color(124, 238, 55);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupSlopeD" />.</summary>
        public static readonly Color GroupSlopeD = new Color(55, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupStructureA" />.</summary>
        public static readonly Color GroupStructureA = new Color(238, 124, 56);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupStructureB" />.</summary>
        public static readonly Color GroupStructureB = new Color(56, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupStructureC" />.</summary>
        public static readonly Color GroupStructureC = new Color(124, 238, 56);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupStructureD" />.</summary>
        public static readonly Color GroupStructureD = new Color(56, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupReset" />.</summary>
        public static readonly Color GroupReset = new Color(238, 51, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupResetSolid" />.</summary>
        public static readonly Color GroupResetSolid = new Color(238, 54, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupDeactivate" />.</summary>
        public static readonly Color GroupDeactivate = new Color(238, 52, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockGroupDeactivateSolid" />.</summary>
        public static readonly Color GroupDeactivateSolid = new Color(238, 55, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpOn" />.</summary>
        public static readonly Color JumpOn = new Color(238, 124, 70);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpOff" />.</summary>
        public static readonly Color JumpOff = new Color(70, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpIceOn" />.</summary>
        public static readonly Color JumpIceOn = new Color(238, 124, 71);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpIceOff" />.</summary>
        public static readonly Color JumpIceOff = new Color(71, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSnowOn" />.</summary>
        public static readonly Color JumpSnowOn = new Color(238, 124, 72);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSnowOff" />.</summary>
        public static readonly Color JumpSnowOff = new Color(72, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpWaterOn" />.</summary>
        public static readonly Color JumpWaterOn = new Color(238, 124, 73);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpWaterOff" />.</summary>
        public static readonly Color JumpWaterOff = new Color(73, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSandOn" />.</summary>
        public static readonly Color JumpSandOn = new Color(238, 124, 74);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSandOff" />.</summary>
        public static readonly Color JumpSandOff = new Color(74, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSlopeOn" />.</summary>
        public static readonly Color JumpSlopeOn = new Color(238, 124, 75);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSlopeOff" />.</summary>
        public static readonly Color JumpSlopeOff = new Color(75, 124, 238);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockJumpConveyorOn" />.
        ///     The valid blue values are from 1 to 30 and will be checked for in the <see cref="FactoryJump" />.
        /// </summary>
        public static readonly Color JumpConveyorOn = new Color(238, 170, 0);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockJumpConveyorOff" />.
        ///     The valid red values are from 1 to 30 and will be checked for in the <see cref="FactoryJump" />.
        /// </summary>
        public static readonly Color JumpConveyorOff = new Color(0, 170, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpInfinityJumpOn" />.</summary>
        public static readonly Color JumpInfinityJumpOn = new Color(238, 125, 71);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpInfinityJumpOff" />.</summary>
        public static readonly Color JumpInfinityJumpOff = new Color(71, 125, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpReset" />.</summary>
        public static readonly Color JumpReset = new Color(238, 71, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpResetSolid" />.</summary>
        public static readonly Color JumpResetSolid = new Color(238, 74, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockWind" />. Enabling wind on the screen its placed.</summary>
        public static readonly Color JumpWindEnable = new Color(238, 77, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpOn" />.</summary>
        public static readonly Color JumpOnLegacy = new Color(31, 31, 31);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpOff" />.</summary>
        public static readonly Color JumpOffLegacy = new Color(95, 95, 95);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpIceOn" />.</summary>
        public static readonly Color JumpIceOnLegacy = new Color(31, 32, 31);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpIceOff" />.</summary>
        public static readonly Color JumpIceOffLegacy = new Color(95, 96, 95);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSnowOn" />.</summary>
        public static readonly Color JumpSnowOnLegacy = new Color(31, 33, 31);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpSnowOff" />.</summary>
        public static readonly Color JumpSnowOffLegacy = new Color(95, 97, 95);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpWaterOn" />.</summary>
        public static readonly Color JumpWaterOnLegacy = new Color(31, 34, 31);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpWaterOff" />.</summary>
        public static readonly Color JumpWaterOffLegacy = new Color(95, 98, 95);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpInfinityJumpOn" />.</summary>
        public static readonly Color JumpInfinityJumpOnLegacy = new Color(32, 31, 31);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockJumpInfinityJumpOff" />.</summary>
        public static readonly Color JumpInfinityJumpOffLegacy = new Color(96, 95, 95);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockWind" />. Enabling wind on the screen its placed.</summary>
        public static readonly Color JumpWindEnableLegacy = new Color(95, 95, 96);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSandOn" />.</summary>
        public static readonly Color SandOn = new Color(238, 124, 40);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSandOff" />.</summary>
        public static readonly Color SandOff = new Color(40, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSandLever" />.</summary>
        public static readonly Color SandLever = new Color(238, 41, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSandLeverOn" />, that can only turn the state on.</summary>
        public static readonly Color SandLeverOn = new Color(238, 42, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSandLeverOff" />, that can only turn the state off.</summary>
        public static readonly Color SandLeverOff = new Color(238, 43, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSandLeverSolid" />.</summary>
        public static readonly Color SandLeverSolid = new Color(238, 44, 124);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockSandLeverSolidOn" />, that can only turn the state
        ///     on.
        /// </summary>
        public static readonly Color SandLeverSolidOn = new Color(238, 45, 124);

        /// <summary>
        ///     <see cref="Color" /> that represents the <see cref="BlockSandLeverSolidOff" />, that can only turn the state
        ///     off.
        /// </summary>
        public static readonly Color SandLeverSolidOff = new Color(238, 46, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceA" />.</summary>
        public static readonly Color SequenceA = new Color(238, 124, 60);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceB" />.</summary>
        public static readonly Color SequenceB = new Color(60, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceC" />.</summary>
        public static readonly Color SequenceC = new Color(124, 238, 60);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceD" />.</summary>
        public static readonly Color SequenceD = new Color(60, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceIceA" />.</summary>
        public static readonly Color SequenceIceA = new Color(238, 124, 61);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceIceB" />.</summary>
        public static readonly Color SequenceIceB = new Color(61, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceIceC" />.</summary>
        public static readonly Color SequenceIceC = new Color(124, 238, 61);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceIceD" />.</summary>
        public static readonly Color SequenceIceD = new Color(61, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSnowA" />.</summary>
        public static readonly Color SequenceSnowA = new Color(238, 124, 62);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSnowB" />.</summary>
        public static readonly Color SequenceSnowB = new Color(62, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSnowC" />.</summary>
        public static readonly Color SequenceSnowC = new Color(124, 238, 62);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSnowD" />.</summary>
        public static readonly Color SequenceSnowD = new Color(62, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSlopeA" />.</summary>
        public static readonly Color SequenceSlopeA = new Color(238, 124, 65);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSlopeB" />.</summary>
        public static readonly Color SequenceSlopeB = new Color(65, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSlopeC" />.</summary>
        public static readonly Color SequenceSlopeC = new Color(124, 238, 65);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceSlopeD" />.</summary>
        public static readonly Color SequenceSlopeD = new Color(65, 238, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceReset" />.</summary>
        public static readonly Color SequenceReset = new Color(238, 61, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockSequenceResetSolid" />.</summary>
        public static readonly Color SequenceResetSolid = new Color(238, 64, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdOn" />.</summary>
        public static readonly Color ThresholdOn = new Color(238, 124, 80);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdOff" />.</summary>
        public static readonly Color ThresholdOff = new Color(80, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdIceOn" />.</summary>
        public static readonly Color ThresholdIceOn = new Color(238, 124, 81);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdIceOff" />.</summary>
        public static readonly Color ThresholdIceOff = new Color(81, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdSnowOn" />.</summary>
        public static readonly Color ThresholdSnowOn = new Color(238, 124, 82);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdSnowOff" />.</summary>
        public static readonly Color ThresholdSnowOff = new Color(82, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdWaterOn" />.</summary>
        public static readonly Color ThresholdWaterOn = new Color(238, 124, 83);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdWaterOff" />.</summary>
        public static readonly Color ThresholdWaterOff = new Color(83, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdSandOn" />.</summary>
        public static readonly Color ThresholdSandOn = new Color(238, 124, 84);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdSandOff" />.</summary>
        public static readonly Color ThresholdSandOff = new Color(84, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdSlopeOn" />.</summary>
        public static readonly Color ThresholdSlopeOn = new Color(238, 124, 85);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdSlopeOff" />.</summary>
        public static readonly Color ThresholdSlopeOff = new Color(85, 124, 238);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdReset" />.</summary>
        public static readonly Color ThresholdReset = new Color(238, 81, 124);

        /// <summary><see cref="Color" /> that represents the <see cref="BlockThresholdReset" />.</summary>
        public static readonly Color ThresholdResetSolid = new Color(238, 84, 124);
    }
}
