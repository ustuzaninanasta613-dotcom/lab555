using BackupSystem;

namespace BackupSystem.Tests
{
    public class MockDestination : IBackupDestination
    {
        private readonly Dictionary<string, string> _store = new();

        public MockDestination(string name = "Mock") { Name = name; }

        public string Name { get; }
        public bool ForceUnavailable { get; set; }
        public List<string> SavedData { get; } = new();

        public bool IsAvailable() => !ForceUnavailable;

        public string Save(string data)
        {
            SavedData.Add(data);
            string id = Guid.NewGuid().ToString();
            _store[id] = data;
            return id;
        }

        public string Restore(string id) =>
            _store.TryGetValue(id, out var d) ? d : throw new KeyNotFoundException(id);
    }

    public class FailingDestination : IBackupDestination
    {
        public string Name => "Failing";
        public bool ForceUnavailable { get; set; }
        public bool IsAvailable() => true;
        public string Save(string data) => throw new IOException("disk full");
        public string Restore(string id) => throw new IOException("disk full");
    }
}