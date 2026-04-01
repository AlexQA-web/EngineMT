using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace OsEngine.Ui.New.ViewModels
{
    public class LogEntryViewModel : BaseViewModel
    {
        public DateTime Time { get; set; }
        public string Level { get; set; }
        public string Source { get; set; }
        public string Message { get; set; }
        
        public LogEntryViewModel()
        {
            // Конструктор по умолчанию
        }
        
        public LogEntryViewModel(DateTime time, string level, string source, string message)
        {
            Time = time;
            Level = level;
            Source = source;
            Message = message;
        }
    }
}