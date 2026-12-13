using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MiniProject.ViewModels
{
    internal class BaseViewModel: INotifyPropertyChanged
    {
        private bool _isLoading;
        private string _title = string.Empty;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if(_isLoading == value) return;
                IsLoading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(_IsNotLoading));
            }
        }
        public bool _IsNotLoading => !IsLoading;
        public string Title
        {
            get => _title;
            set
            {
                if(_title == value) return;
                _title = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName= "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
    }
}
