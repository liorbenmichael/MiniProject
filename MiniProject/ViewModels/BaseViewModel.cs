// מחלקת בסיס לכל ה-ViewModels.
// מממשת INotifyPropertyChanged ומספקת מאפיינים משותפים: מצב טעינה וכותרת.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace MiniProject.ViewModels
{
    public class BaseViewModel: INotifyPropertyChanged
    {
        private bool _isLoading;
        private string _title = string.Empty;
        // האם מתבצעת כרגע פעולה (טעינה/שמירה) – משמש להצגת אינדיקטור ולחסימת לחיצות כפולות
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                if(_isLoading == value) return;
                _isLoading = value;
                OnPropertyChanged();
                // מעדכן גם את המאפיין ההפוך
                OnPropertyChanged(nameof(IsNotLoading));
            }
        }
        // ההפך מ-IsLoading – נוח ל-Binding (למשל IsEnabled של כפתור)
        public bool IsNotLoading => !IsLoading;
        // כותרת המסך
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
        // אירוע שמודיע למסך שערך של מאפיין השתנה
        public event PropertyChangedEventHandler? PropertyChanged;
        // מפעילה את PropertyChanged; שם המאפיין נלקח אוטומטית מהמקום שקרא לה
        protected void OnPropertyChanged([CallerMemberName] string propertyName= "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        
    }
}
