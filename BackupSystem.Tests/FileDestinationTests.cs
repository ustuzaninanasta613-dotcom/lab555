using BackupSystem;
using Xunit;

namespace BackupSystem.Tests
{
    public class FileDestinationTests : IDisposable
    {
        private readonly string _root =
            Path.Combine(Path.GetTempPath(), "BackupTests_" + Guid.NewGuid());

        private IBackupDestination Create(string kind)
        {
            string path = Path.Combine(_root, kind);
            return kind switch
            {
                "local" => new LocalBackup(path),
                "s3" => new S3Backup(path),
                "ftp" => new FtpBackup(path),
                "network" => new NetworkFolderBackup(path),
                _ => throw new ArgumentException(kind)
            };
        }

        [Theory]
        [InlineData("local")]
        [InlineData("s3")]
        [InlineData("ftp")]
        [InlineData("network")]
        public void SaveThenRestore_ReturnsOriginalData(string kind)
        {
            var dest = Create(kind);

            string id = dest.Save("that's REDRED");

            Assert.Equal("that's REDRED", dest.Restore(id));
        }

        [Theory]
        [InlineData("local")]
        [InlineData("s3")]
        [InlineData("ftp")]
        [InlineData("network")]
        public void Restore_UnknownId_ThrowsFileNotFound(string kind)
        {
            var dest = Create(kind);

            Assert.Throws<FileNotFoundException>(() => dest.Restore("no-such-id"));
        }

        [Theory]
        [InlineData("local")]
        [InlineData("s3")]
        [InlineData("ftp")]
        [InlineData("network")]
        public void ForceUnavailable_MakesIsAvailableFalse(string kind)
        {
            var dest = Create(kind);
            Assert.True(dest.IsAvailable());

            dest.ForceUnavailable = true;

            Assert.False(dest.IsAvailable());
        }

        [Fact]
        public void Manager_WithRealDestinations_SavesAndRestoresFromEach()
        {
            var dests = new List<IBackupDestination>
            {
                Create("local"), Create("s3"), Create("ftp"), Create("network")
            };
            var manager = new BackupManager(dests);

            var results = manager.BackupToAll("payload");

            Assert.All(results, r => Assert.True(r.Success));
            for (int i = 0; i < dests.Count; i++)
                Assert.Equal("payload", manager.RestoreFrom(dests[i], results[i].Id));
        }

        public void Dispose()
        {
            if (Directory.Exists(_root))
                Directory.Delete(_root, true);
        }
    }
}