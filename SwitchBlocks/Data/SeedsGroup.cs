// ReSharper disable IdentifierTypo

namespace SwitchBlocks.Data
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml.Linq;
    using Grouping;
    using JumpKing;

    /// <summary>
    ///     Contains seed relevant for the group block.
    /// </summary>
    public class SeedsGroup
    {
        /// <summary>
        ///     Private ctor.
        /// </summary>
        private SeedsGroup() => this.SeedsDictionary = new IdSeedsDictionary();

        /// <summary>
        ///     Groups belonging to the respective id.
        ///     A group has the data related to a platform.
        /// </summary>
        public IdSeedsDictionary SeedsDictionary { get; private set; }

        /// <summary>
        ///     Tries to load seeds from file. Default otherwise.
        /// </summary>
        /// <returns>Seeds.</returns>
        public static SeedsGroup TryDeserialize(string path = null)
        {
            var contentManagerRoot = Game1.instance.contentManager.root;
            // The new seeds file is called seeds_group.sav
            var file = path ?? Path.Combine(
                contentManagerRoot,
                ModConstants.Folder,
                ModConstants.Saves,
                $"{ModConstants.PrefixSeeds}{ModConstants.Group}{ModConstants.SuffixSav}");
            if (File.Exists(file))
            {
                using (var fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    XDocument doc;
                    try
                    {
                        doc = XDocument.Load(fs);
                    }
                    catch
                    {
                        return new SeedsGroup();
                    }

                    return GetNewSeeds(doc.Root?.Element(ModConstants.SaveSeeds)
                        ?.Elements(ModConstants.SaveSeed));
                }
            }

            // The legacy seeds file is called cache_group.sav
            file = Path.Combine(
                contentManagerRoot,
                ModConstants.Folder,
                ModConstants.Saves,
                $"{ModConstants.PrefixCache}{ModConstants.Group}{ModConstants.SuffixSav}");
            if (!File.Exists(file))
            {
                return new SeedsGroup();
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
                    return new SeedsGroup();
                }

                return GetLegacySeeds(doc.Root?.Element(ModConstants.SaveSeed)?.Elements("item"));
            }
        }

        private static SeedsGroup GetNewSeeds(IEnumerable<XElement> xels)
        {
            var xElements = xels as XElement[] ?? xels.ToArray();
            if (xElements.Length == 0)
            {
                return new SeedsGroup();
            }

            return new SeedsGroup
            {
                SeedsDictionary = new IdSeedsDictionary(xElements.ToDictionary(
                    key => int.Parse(key.Element(ModConstants.SavePosition)?.Value ??
                                     throw new InvalidOperationException()),
                    value => int.Parse(value.Element(ModConstants.SaveId)?.Value ??
                                       throw new InvalidOperationException()))),
            };
        }

        /// <summary>
        ///     Gets SeedsGroup from the legacy file format.
        /// </summary>
        /// <param name="xels"><see cref="XElement" /> root of the legacy data format.</param>
        /// <returns>Parsed <see cref="BlockGroup" />.</returns>
        private static SeedsGroup GetLegacySeeds(IEnumerable<XElement> xels) => new SeedsGroup
        {
            SeedsDictionary = new IdSeedsDictionary(xels.ToDictionary(
                key => int.Parse(key.Element("key")?.Element("int")?.Value ?? string.Empty),
                value => int.Parse(value.Element("value")?.Element("int")?.Value ?? string.Empty))),
        };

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
                new XElement("SeedsGroup",
                    new XElement(ModConstants.SaveSeeds,
                        this.SeedsDictionary.Count != 0
                            ? this.SeedsDictionary.OrderBy(kv => kv.Key).Select(kv =>
                                new XElement(ModConstants.SaveSeed,
                                    new XElement(ModConstants.SavePosition, kv.Key),
                                    new XElement(ModConstants.SaveId, kv.Value)))
                            : null)));

            using (var fs = new FileStream(
                       Path.Combine(
                           path,
                           $"{ModConstants.PrefixSeeds}{ModConstants.Group}{ModConstants.SuffixSav}"),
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
                           $"{ModConstants.PrefixSeeds}{ModConstants.Group}{ModConstants.SuffixSav}"),
                       FileMode.Create,
                       FileAccess.Write,
                       FileShare.None))
            {
                doc.Save(fs);
            }
        }
    }
}
