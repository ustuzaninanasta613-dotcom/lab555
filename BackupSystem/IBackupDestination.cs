namespace BackupSystem
{
    public interface IBackupDestination
    {
        string Name { get; }
        bool ForceUnavailable { get; set; }
        bool IsAvailable();
        string Save(string data);
        string Restore(string id);
    }
}