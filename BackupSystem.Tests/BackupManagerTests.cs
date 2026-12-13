using BackupSystem;
using Xunit;

namespace BackupSystem.Tests
{
    public class BackupManagerTests
    {
        [Fact]
        public void BackupToAll_SavesToEveryAvailableDestination()
        {
            var m1 = new MockDestination("A");
            var m2 = new MockDestination("B");
            var manager = new BackupManager(new[] { m1, m2 });

            var results = manager.BackupToAll("hello");

            Assert.Equal(2, results.Count);
            Assert.All(results, r => Assert.True(r.Success));
            Assert.Single(m1.SavedData);
            Assert.Single(m2.SavedData);
            Assert.Equal("hello", m1.SavedData[0]);
        }

        [Fact]
        public void BackupToAll_SkipsUnavailableDestination()
        {
            var ok = new MockDestination("ok");
            var off = new MockDestination("off") { ForceUnavailable = true };
            var manager = new BackupManager(new[] { ok, off });

            var results = manager.BackupToAll("data");

            Assert.True(results.Single(r => r.DestinationName == "ok").Success);
            Assert.False(results.Single(r => r.DestinationName == "off").Success);
            Assert.Empty(off.SavedData);
        }

        [Fact]
        public void BackupToAll_OneDestinationFails_OthersStillSaved()
        {
            var ok = new MockDestination("ok");
            var manager = new BackupManager(new IBackupDestination[] { new FailingDestination(), ok });

            var results = manager.BackupToAll("data");

            Assert.False(results[0].Success);
            Assert.Contains("disk full", results[0].Message);
            Assert.True(results[1].Success);
            Assert.Single(ok.SavedData);
        }

        [Fact]
        public void Manager_WorksWithNewDestination_WithoutChangingManagerCode()
        {
            var list = new List<IBackupDestination>
            {
                new MockDestination("1"), new MockDestination("2"), new MockDestination("3")
            };
            list.Add(new MockDestination("4-new"));

            var results = new BackupManager(list).BackupToAll("x");

            Assert.Equal(4, results.Count);
            Assert.Contains(results, r => r.DestinationName == "4-new" && r.Success);
        }

        [Fact]
        public void RestoreFrom_ReturnsSavedData()
        {
            var mock = new MockDestination();
            var manager = new BackupManager(new[] { mock });
            var id = manager.BackupToAll("secret").Single().Id;

            Assert.Equal("secret", manager.RestoreFrom(mock, id));
        }

        [Fact]
        public void RestoreFrom_UnavailableDestination_Throws()
        {
            var mock = new MockDestination { ForceUnavailable = true };
            var manager = new BackupManager(new[] { mock });

            Assert.Throws<InvalidOperationException>(() => manager.RestoreFrom(mock, "any"));
        }

        [Fact]
        public void BackupToAll_NullData_Throws()
        {
            var manager = new BackupManager(new[] { new MockDestination() });
            Assert.Throws<ArgumentNullException>(() => manager.BackupToAll(null!));
        }
    }
}