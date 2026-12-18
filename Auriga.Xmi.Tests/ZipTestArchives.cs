// ------------------------------------------------------------------------------------------------
// <copyright file="ZipTestArchives.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace Auriga.Xmi.Tests
{
    using System.IO;
    using System.IO.Compression;
    using System.Text;

    /// <summary>
    /// Builds zip archives in memory for the tests.
    /// </summary>
    internal static class ZipTestArchives
    {
        public static ZipArchive ZipDirectory(string directory, string prefix)
        {
            return new ZipArchive(new MemoryStream(ZipDirectoryBytes(directory, prefix)), ZipArchiveMode.Read);
        }

        public static byte[] ZipDirectoryBytes(string directory, string prefix)
        {
            using var stream = new MemoryStream();

            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
                {
                    var relative = Path.GetRelativePath(directory, file).Replace(Path.DirectorySeparatorChar, '/');
                    archive.CreateEntryFromFile(file, prefix.Length == 0 ? relative : prefix + "/" + relative);
                }
            }

            return stream.ToArray();
        }

        public static ZipArchive CreateArchive(params (string Name, string Content)[] entries)
        {
            return new ZipArchive(new MemoryStream(CreateArchiveBytes(entries)), ZipArchiveMode.Read);
        }

        public static byte[] CreateArchiveBytes(params (string Name, string Content)[] entries)
        {
            using var stream = new MemoryStream();

            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (var (name, content) in entries)
                {
                    using var writer = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false));
                    writer.Write(content);
                }
            }

            return stream.ToArray();
        }
    }
}
