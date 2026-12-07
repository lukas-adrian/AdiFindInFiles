using System.ComponentModel;

namespace AdiFindInFiles.Model;

public class PathItem : INotifyPropertyChanged
{
    private string _value = "";

    public string Value
    {
        get { return _value; }
        set
        {
            if (_value == value) return;
            _value = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}