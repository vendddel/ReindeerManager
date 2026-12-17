using CommunityToolkit.Mvvm.Input;
using ReindeerManager.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ReindeerManager.ViewModels
{
    internal class MainViewModel : ViewModelBase
    {
        
        private readonly ReindeerModel _model;
        private ObservableCollection<string> _reindeersList;
        public ObservableCollection<string> ReindeersList
        {
            get { return _reindeersList; }
            set
            {
                _reindeersList = value;
                OnPropertyChanged(nameof(ReindeersList));
                ClearCommand?.NotifyCanExecuteChanged();
            }
        }

        public MainViewModel(ReindeerModel model)
        {
            _model = model;       
            _reindeersList = new ObservableCollection<string>(_model.LoadReindeers());
            AddCommand = new RelayCommand(Add);
            DeleteCommand = new RelayCommand(Delete, CanDelete);
            ClearCommand = new RelayCommand(Clear, CanClear);
        }

        private string _newItem;
        public string NewItem
        {
            get { return _newItem; }
            set
            {
                _newItem = value;
                OnPropertyChanged(nameof(NewItem));
            }
        }



        public RelayCommand AddCommand { get; private set; }
        private void Add()
        {
            if (!string.IsNullOrWhiteSpace(_newItem) && !_reindeersList.Any(x => x.ToLower() == _newItem.ToLower()))
            {
                _reindeersList.Add(_newItem.Trim());
                _newItem = string.Empty;
                _model.SaveReindeers(_reindeersList.ToList());
                ClearCommand.NotifyCanExecuteChanged();
            }
        }


        private string _selectedItem;
        public string SelectedItem
        {
            get { return _selectedItem; }
            set
            {
                _selectedItem = value;
                OnPropertyChanged(nameof(SelectedItem));
                DeleteCommand?.NotifyCanExecuteChanged();
                
            }
        }

        public RelayCommand DeleteCommand { get; private set; }

        private void Delete()
        {
            if (!string.IsNullOrWhiteSpace(_selectedItem))
            {
                _reindeersList.Remove(_selectedItem);
                SelectedItem = null;
                _model.SaveReindeers(_reindeersList.ToList());
                ClearCommand?.NotifyCanExecuteChanged();
            }
        }


        private bool CanDelete()
        {
            return !string.IsNullOrWhiteSpace(_selectedItem);
        }



        public RelayCommand ClearCommand { get; private set; }
        
        private void Clear()
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to clear the list?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                _reindeersList.Clear();
                SelectedItem = null;
                NewItem = string.Empty;
                _model.SaveReindeers(_reindeersList.ToList());
                ClearCommand?.NotifyCanExecuteChanged();
            }
        }

        private bool CanClear()
        {
            return ReindeersList.Count > 0;
        }
    }
}
