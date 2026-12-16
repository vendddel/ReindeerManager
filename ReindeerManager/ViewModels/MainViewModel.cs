using ReindeerManager.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            }
        }

        public MainViewModel(ReindeerModel model)
        {
            _model = model;       
            _reindeersList = new ObservableCollection<string>(_model.LoadReindeers());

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

    }
}
