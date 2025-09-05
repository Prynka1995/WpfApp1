using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Task10.Models;

namespace Task10.ViewModels
{
    internal class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        private string _username;
        private string _password;
        private string _statusMessage;
        private bool _isSuccess;
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged();
            }
        }
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }
        public bool IsSuccess
        {
            get => _isSuccess;
            set
            {
            _isSuccess = value;
                OnPropertyChanged();
            }
        }
        public ICommand LoginCommand { get; }
        public void OnLoginCommandExecute(object? parameter)
        {
            AuthModel.Authenticate(Username, Password);
            StatusMessage = AuthModel.Authenticate(Username, Password) ? "Успешный вход! Добро пожаловать!" :
            "Введите учетные данные";
            IsSuccess = AuthModel.Authenticate(Username, Password) ? true : false;

        }
        public bool CanLoginCommandExecuted(object? parameter)
        {
            return Username != null || Password != null;
        }
        public MainWindowViewModel()
        {
            LoginCommand = new RelayCommand(OnLoginCommandExecute, CanLoginCommandExecuted);
        }
    }
}
