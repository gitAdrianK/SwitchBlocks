namespace SwitchBlocks.Data
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;
    using Grouping;
    using JumpKing;

    /// <summary>
    ///     Contains seed relevant for the countdown block.
    /// </summary>
    public class DurationsCountdown
    {
        /// <summary>
        ///     Private ctor.
        /// </summary>
        private DurationsCountdown() => this.SeedsDictionary = new DurationSeedsDictionary();

        /// <summary>
        ///     Mapping of the blocks position and duration.
        /// </summary>
        public DurationSeedsDictionary SeedsDictionary { get; private set; }

        /// <summary>
        ///     Tries to load seeds from file. Default otherwise.
        /// </summary>
        /// <returns>Seeds.</returns>
        public static DurationsCountdown TryDeserialize(string path = null)
        {
            var contentManagerRoot = Game1.instance.contentManager.root;
            var file = path ?? Path.Combine(
                contentManagerRoot,
                ModConstants.Folder,
                ModConstants.Saves,
                $"{ModConstants.PrefixDurations}{ModConstants.Countdown}{ModConstants.SuffixSav}");
            if (!File.Exists(file))
            {
                return new DurationsCountdown();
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
                    return new DurationsCountdown();
                }

                var xels = doc.Root?.Element(ModConstants.SaveSeeds)?.Elements(ModConstants.SaveSeed);
                if (xels == null)
                {
                    return new DurationsCountdown();
                }

                return new DurationsCountdown
                {
                    SeedsDictionary = new DurationSeedsDictionary(xels.ToDictionary(
                        key => int.Parse(
                            key.Element(ModConstants.SavePosition)?.Value
                            ?? throw new InvalidOperationException()),
                        value => (int)(
                            (float.Parse(
                                 value.Element(ModConstants.SaveDuration)?.Value
                                 ?? throw new InvalidOperationException(),
                                 CultureInfo.InvariantCulture)
                             / ModConstants.DeltaTime) + 0.5f))),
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
                new XElement("DurationsCountdown",
                    new XElement(ModConstants.SaveSeeds,
                        this.SeedsDictionary.Count != 0
                            ? this.SeedsDictionary.OrderBy(kv => kv.Key).Select(kv =>
                                new XElement(ModConstants.SaveSeed,
                                    new XElement(ModConstants.SavePosition, kv.Key),
                                    new XElement(
                                        ModConstants.SaveDuration,
                                        kv.Value * ModConstants.DeltaTime)))
                            : null)));

            using (var fs = new FileStream(
                       Path.Combine(
                           path,
                           $"{ModConstants.PrefixDurations}{ModConstants.Countdown}{ModConstants.SuffixSav}"),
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
                           $"{ModConstants.PrefixDurations}{ModConstants.Countdown}{ModConstants.SuffixSav}"),
                       FileMode.Create,
                       FileAccess.Write,
                       FileShare.None))
            {
                doc.Save(fs);
            }
        }
    }
}
