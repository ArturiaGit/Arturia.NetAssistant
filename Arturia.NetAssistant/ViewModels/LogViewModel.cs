using System.Collections.ObjectModel;
using System.Windows;
using Arturia.NetAssistant.Events;
using Arturia.NetAssistant.Models;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

namespace Arturia.NetAssistant.ViewModels;

public sealed class LogViewModel : BindableBase
{
    private LogEntry? _selectedEntry;

    public LogViewModel(IEventAggregator eventAggregator)
    {
        eventAggregator.GetEvent<LogEntryEvent>().Subscribe(AddEntry, ThreadOption.UIThread);
        ClearCommand = new DelegateCommand(Entries.Clear);
        CopyCommand = new DelegateCommand(CopySelectedEntry, CanCopySelectedEntry);
    }

    public ObservableCollection<LogEntry> Entries { get; } = [];

    public LogEntry? SelectedEntry
    {
        get => _selectedEntry;
        set
        {
            if (SetProperty(ref _selectedEntry, value))
            {
                CopyCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand ClearCommand { get; }

    public DelegateCommand CopyCommand { get; }

    private void AddEntry(LogEntry entry)
    {
        Entries.Add(entry);
    }

    private bool CanCopySelectedEntry()
    {
        return SelectedEntry is not null;
    }

    private void CopySelectedEntry()
    {
        if (SelectedEntry is not null)
        {
            Clipboard.SetText(SelectedEntry.Content);
        }
    }
}
