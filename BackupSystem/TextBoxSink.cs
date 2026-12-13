using Serilog.Core;
using Serilog.Events;

namespace BackupSystem
{
    public class TextBoxSink : ILogEventSink
    {
        private readonly TextBox _box;

        public TextBoxSink(TextBox box)
        {
            _box = box;
        }

        public void Emit(LogEvent logEvent)
        {
            if (_box.IsDisposed) return;

            string line = $"{logEvent.Timestamp:HH:mm:ss} [{logEvent.Level}] " +
                          $"{logEvent.RenderMessage()}{Environment.NewLine}";

            if (_box.InvokeRequired)
                _box.BeginInvoke(new Action(() => _box.AppendText(line)));
            else
                _box.AppendText(line);
        }
    }
}