namespace SwitchBlocks.Behaviours
{
    using System.Linq;
    using Blocks;
    using Data;
    using JumpKing;
    using JumpKing.API;
    using JumpKing.BodyCompBehaviours;
    using JumpKing.Level;

    /// <summary>
    ///     Behaviour attached to the <see cref="BlockAutoWarpOff" />.
    /// </summary>
    public class BehaviourAutoWarpOff : IBlockBehaviour
    {
        /// <summary>Ctor.</summary>
        public BehaviourAutoWarpOff() => this.Data = DataAuto.Instance;

        /// <summary>Auto data.</summary>
        private DataAuto Data { get; }

        /// <inheritdoc />
        public float BlockPriority => ModConstants.PrioNormal;

        /// <inheritdoc />
        public bool IsPlayerOnBlock { get; set; }

        /// <inheritdoc />
        public bool AdditionalXCollisionCheck(AdvCollisionInfo info, BehaviourContext behaviourContext) => false;

        /// <inheritdoc />
        public bool AdditionalYCollisionCheck(AdvCollisionInfo info, BehaviourContext behaviourContext) => false;

        /// <inheritdoc />
        public float ModifyGravity(float inputGravity, BehaviourContext behaviourContext) => inputGravity;

        /// <inheritdoc />
        public float ModifyXVelocity(float inputXVelocity, BehaviourContext behaviourContext) => inputXVelocity;

        /// <inheritdoc />
        public float ModifyYVelocity(float inputYVelocity, BehaviourContext behaviourContext) => inputYVelocity;

        /// <inheritdoc />
        public bool ExecuteBlockBehaviour(BehaviourContext behaviourContext)
        {
            var advCollisionInfo = behaviourContext?.CollisionInfo?.PreResolutionCollisionInfo;
            if (advCollisionInfo == null)
            {
                return true;
            }

            this.IsPlayerOnBlock = advCollisionInfo.IsCollidingWith<BlockAutoWarpOff>();
            if (!this.IsPlayerOnBlock || this.Data.State)
            {
                return true;
            }

            var block = (ModBlockPosition)advCollisionInfo.GetCollidedBlocks<BlockAutoWarpOff>().First();
            var position = block.Value;

            var bodyComp = behaviourContext.BodyComp;
            bodyComp.Position.X = position.X;
            bodyComp.Position.Y = position.Y - (LevelManager.PIXEL_HEIGHT * Camera.CurrentScreen);

            return true;
        }
    }
}
