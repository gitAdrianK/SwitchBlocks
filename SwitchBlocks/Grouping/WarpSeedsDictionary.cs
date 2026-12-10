namespace SwitchBlocks.Grouping
{
    using System.Collections.Generic;
    using Microsoft.Xna.Framework;

    /// <summary>
    ///     Special dictionary to hold the "position to warp position" seeds.
    /// </summary>
    public class WarpSeedsDictionary : Dictionary<int, Vector2>
    {
        /// <summary>
        ///     Ctor.
        /// </summary>
        public WarpSeedsDictionary() { }

        /// <summary>
        ///     Ctor taking a dictionary.
        /// </summary>
        /// <param name="dictionary">The dictionary.</param>
        public WarpSeedsDictionary(IDictionary<int, Vector2> dictionary) : base(dictionary) { }

        /// <summary>
        ///     Positions of all seeds.
        /// </summary>
        public KeyCollection Positions => this.Keys;

        /// <summary>
        ///     Warp positions of all seeds.
        /// </summary>
        public ValueCollection Warps => this.Values;
    }
}
