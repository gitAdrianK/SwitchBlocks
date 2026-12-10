namespace SwitchBlocks.Data
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;
    using Grouping;
    using JumpKing;
    using Microsoft.Xna.Framework;

    /// <summary>
    ///     Contains seed relevant for the auto warp block.
    /// </summary>
    public class WarpAuto
    {
        /// <summary>
        ///     Private ctor.
        /// </summary>
        private WarpAuto() => this.SeedsDictionary = new WarpSeedsDictionary();

        /// <summary>
        ///     Mapping of the blocks position and warp positions.
        /// </summary>
        public WarpSeedsDictionary SeedsDictionary { get; private set; }

        /// <summary>
        ///     Tries to load seeds from file. Default otherwise.
        /// </summary>
        /// <returns>Seeds.</returns>
        public static WarpAuto TryDeserialize(string path = null)
        {
            var contentManagerRoot = Game1.instance.contentManager.root;
            var file = path ?? Path.Combine(
                contentManagerRoot,
                ModConstants.Folder,
                ModConstants.Saves,
                $"{ModConstants.PrefixWarp}{ModConstants.Auto}{ModConstants.SuffixSav}");
            if (!File.Exists(file))
            {
                return new WarpAuto();
            }

            using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                XDocument doc;
                try
                {
                    doc = XDocument.Load(fs);
                }
                catch
                {
                    return new WarpAuto();
                }

                var xels = doc.Root?.Element(ModConstants.SaveSeeds)?.Elements(ModConstants.SaveSeed);
                if (xels == null)
                {
                    return new WarpAuto();
                }

                return new WarpAuto
                {
                    SeedsDictionary = new WarpSeedsDictionary(xels.ToDictionary(
                        key => int.Parse(
                            key.Element(ModConstants.SavePosition)?.Value
                            ?? throw new InvalidOperationException()),
                        value =>
                        {
                            var warp = value.Element(ModConstants.SaveWarp);
                            return new Vector2(
                                float.Parse(
                                    warp.Element("X")?.Value
                                    ?? throw new InvalidOperationException(),
                                    CultureInfo.InvariantCulture),
                                float.Parse(
                                    warp.Element("Y")?.Value
                                    ?? throw new InvalidOperationException(),
                                    CultureInfo.InvariantCulture));
                        })),
                };
            }
        }

        /// <summary>
        ///     Saves the data to file. Given there is something to save.
        /// </summary>
        public void SaveToFile()
        {
            if (this.SeedsDictionary.Count == 0)
            {
                return;
            }

            var path = Path.Combine(
                Game1.instance.contentManager.root,
                ModConstants.Folder,
                ModConstants.Saves);
            if (!Directory.Exists(path))
            {
                _ = Directory.CreateDirectory(path);
            }

            var doc = new XDocument(
                new XElement("WarpsAuto",
                    new XElement(ModConstants.SaveSeeds,
                        this.SeedsDictionary.Count != 0
                            ? this.SeedsDictionary.OrderBy(kv => kv.Key).Select(kv =>
                                new XElement(ModConstants.SaveSeed,
                                    new XElement(ModConstants.SavePosition, kv.Key), new XElement(ModConstants.SaveWarp,
                                        new XElement("X", kv.Value.X.ToString(CultureInfo.InvariantCulture)),
                                        new XElement("Y", kv.Value.Y.ToString(CultureInfo.InvariantCulture)))))
                            : null)));

            using (var fs = new FileStream(
                       Path.Combine(
                           path,
                           $"{ModConstants.PrefixWarp}{ModConstants.Auto}{ModConstants.SuffixSav}"),
                       FileMode.Create,
                       FileAccess.Write,
                       FileShare.None))
            {
                doc.Save(fs);
            }

            // Additionally, if the WS folder structure can be found, we also save to that folder,
            // that way they should be included in steam uploads.
            var root = new DirectoryInfo(Game1.instance.contentManager.root);
            if (root.Name != "bin" || root.Parent == null)
            {
                return;
            }

            // The switchBlocksMod folder has to exist so we can be double sure.
            path = Path.Combine(root.Parent.FullName, ModConstants.Folder);
            if (!Directory.Exists(path))
            {
                return;
            }

            path = Path.Combine(path, ModConstants.Saves);
            if (!Directory.Exists(path))
            {
                _ = Directory.CreateDirectory(path);
            }

            using (var fs = new FileStream(
                       Path.Combine(
                           path,
                           $"{ModConstants.PrefixWarp}{ModConstants.Auto}{ModConstants.SuffixSav}"),
                       FileMode.Create,
                       FileAccess.Write,
                       FileShare.None))
            {
                doc.Save(fs);
            }
        }
    }
}
