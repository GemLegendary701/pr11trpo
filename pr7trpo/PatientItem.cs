using pr7trpo;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class PatientItem : INotifyPropertyChanged
{
    private Patient _patient;
    private string _id;
    public Patient Patient
    {
        get => _patient;
        set
        {
            if (_patient != value)
            {
                if (_patient != null)
                {
                    _patient.PropertyChanged -= Patient_PropertyChanged;
                }
                _patient = value;
                if (_patient != null)
                {
                    _patient.PropertyChanged += Patient_PropertyChanged;
                }
                OnPropertyChanged();
                UpdateAllProperties();
            }
        }
    }
    public string Id { get => _id; set { if (_id != value) { _id = value; OnPropertyChanged(); } } }
    public string LastName => Patient?.LastName;
    public string Name => Patient?.Name;
    public string MiddleName => Patient?.MiddleName;
    public long PhoneNumber => Patient?.PhoneNumber ?? 0;
    public PatientItem()
    {
    }
    public PatientItem(Patient patient, string id)
    {
        Patient = patient;
        Id = id;
        if (patient != null)
        {
            patient.PropertyChanged += Patient_PropertyChanged;
        }
    }

    private void Patient_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(Patient.LastName):
                OnPropertyChanged(nameof(LastName));
                break;
            case nameof(Patient.Name):
                OnPropertyChanged(nameof(Name));
                break;
            case nameof(Patient.MiddleName):
                OnPropertyChanged(nameof(MiddleName));
                break;
            case nameof(Patient.PhoneNumber):
                OnPropertyChanged(nameof(PhoneNumber));
                break;
        }
    }

    private void UpdateAllProperties()
    {
        OnPropertyChanged(nameof(LastName));
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(MiddleName));
        OnPropertyChanged(nameof(PhoneNumber));
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}