namespace BackupSystem
{
    public class BackupResult
    {
        public string DestinationName { get; set; } = "";
        public string Id { get; set; } = "";
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
}