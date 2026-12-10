namespace SwitchBlocks.Blocks
{
    using Grouping;
    using JumpKing;
    using Microsoft.Xna.Framework;

    /// <summary>
    ///     A mod block with the additional ability to store a position.
    /// </summary>
    public abstract class ModBlockPosition : ModBlock, IPosition
    {
        /// <inheritdoc />
        protected ModBlockPosition(Rectangle collider) : base(collider) { }

        /// <summary>Value representing that a block was not assigned a position.</summary>
        public static Vector2 NotAssigned { get; } = new Vector2(float.MinValue, float.MinValue);

        /// <summary>Default position to assign blocks to when not assigned from seed.</summary>
        private static Vector2 DefaultPosition { get; } = new Vector2(Game1.WIDTH / 2, Game1.HEIGHT / 2);

        /// <inheritdoc />
        public bool IsSet => this.Value != NotAssigned;

        /// <inheritdoc />
        public Vector2 DefaultValue => DefaultPosition;

        /// <inheritdoc />
        public Vector2 Value { get; set; } = NotAssigned;
    }
}
