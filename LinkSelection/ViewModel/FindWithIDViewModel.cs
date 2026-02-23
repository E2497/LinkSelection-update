using Autodesk.Revit.DB;
using LinkSelection.MyCommands;
using LinkSelection.RevitCommands.Commands;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Shapes;

public class FindWithIDViewModel : INotifyPropertyChanged
{
    public MyCommand DoneCommand { get; set; }
    public MyCommand LoadLinksCommand { get; set; }
    public ObservableCollection<string> links { get; set; }

    public FindWithIDViewModel()
    {
        DoneCommand = new MyCommand(DoneCommandExcute, CanExecuteDoneCommand);
        ID = "";
        selectedLink = "";
        LoadLinksCommand = new MyCommand(CommandX);
        links = new ObservableCollection<string>();

        CommandX(); // load links on startup
    }

    private bool _isInputValid;
    public bool IsInputValid
    {
        get => _isInputValid;
        set
        {
            if (_isInputValid != value)
            {
                _isInputValid = value;
                OnPropertyChanged(nameof(IsInputValid));
                DoneCommand.RaiseCanExecuteChanged(); // Notify command to re-evaluate
            }
        }
    }

    private string _Id;
    public string ID
    {
        get => _Id;
        set
        {
            if (_Id != value)
            {
                _Id = value;
                OnPropertyChanged(nameof(ID));
                // Update validation immediately when ID changes
                IsInputValid = !string.IsNullOrWhiteSpace(_Id) && _Id.Length >= 5 &&
                   int.TryParse(_Id, out _); ;
            }
        }
    }
    private string _selectedLink;
    public string selectedLink
    {
        get => _selectedLink;
        set
        {
            if (_selectedLink != value)
            {
                _selectedLink = value;
                OnPropertyChanged(nameof(selectedLink));
                 ;
            }
        }
    }

    public void DoneCommandExcute()
    {
        FindWithID.CollectLinkedElements(ID, "IP-INF-076-0000-STC-DDE-EL-A00-0101001_RVT");
    }
    public void CommandX()
    {
        links.Clear();

        var linkNames = FindWithID.GetAllRevitLinkNames();

        foreach (var name in linkNames)
        {
            links.Add(name);
        }
    }


    private bool CanExecuteDoneCommand()
    {
        return IsInputValid;
    }

    public event PropertyChangedEventHandler PropertyChanged;
    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}