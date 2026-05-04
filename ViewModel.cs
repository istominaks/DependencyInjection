using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfApp1.Model;
using WpfApp1.Services;

namespace WpfApp1
{
    public class ViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogService;
        private string _name;
        private string _phone;

        public ObservableCollection<Contact> Contacts { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }

        public string Phone
        {
            get => _phone;
            set
            {
                _phone = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public ViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService;
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(_ => AddContact(), _ => CanAddContact());
            DeleteCommand = new RelayCommand(DeleteContact, CanDeleteContact);
        }

        private bool CanAddContact() => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Phone);

        private void AddContact()
        {
            if (Contacts.Any(c => c.Phone == Phone))
            {
                _dialogService.ShowWarning("Контакт с таким номером уже существует!");
                return;
            }

            Contacts.Add(new Contact { Name = Name, Phone = Phone });
            _dialogService.ShowInfo("Контакт успешно добавлен!");
            Name = string.Empty;
            Phone = string.Empty;
        }

        private bool CanDeleteContact(object parameter) => parameter is Contact;

        private void DeleteContact(object parameter)
        {
            if (parameter is Contact contact)
            {
                if (_dialogService.ShowConfirmation($"Удалить контакт \"{contact.Name}\"?"))
                {
                    Contacts.Remove(contact);
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}