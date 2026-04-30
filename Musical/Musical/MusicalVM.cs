using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WpfMusicalToys.Infrastructure;
using WpfMusicalToys.Models;

namespace WpfMusicalToys.ViewModels
{
    class MusicalVM : INotifyPropertyChanged
    {
        private readonly ToysContext context = new ToysContext();

        private MusicalToy mtoy;
        private string searchText;
        private string selectedMelodyName;

        public MusicalToy MToy
        {
            get => mtoy;
            set
            {
                mtoy = value;
                OnPropertyChanged();
                UpdateMelodies();
            }
        }

        public string SearchText
        {
            get => searchText;
            set
            {
                searchText = value;
                OnPropertyChanged();
            }
        }

        public string SelectedMelodyName
        {
            get => selectedMelodyName;
            set
            {
                selectedMelodyName = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<string> MelodiesNames { get; set; }
            = new ObservableCollection<string>();

        public ICommand GetNextCommand { get; set; }
        public ICommand GetNextTestCommand { get; set; }

        public MusicalVM()
        {
            MToy = new MusicalToy();
            GetNextCommand = new RelayCommand(GetNextCommandExecute);
            GetNextTestCommand = new RelayCommand(GetNextTestExecute);
        }

        private void UpdateMelodies()
        {
            MelodiesNames.Clear();
            if (MToy?.Melodies != null)
            {
                foreach (var m in MToy.Melodies)
                    MelodiesNames.Add(m.Name);

                if (MelodiesNames.Any() && string.IsNullOrEmpty(SelectedMelodyName))
                    SelectedMelodyName = MelodiesNames.First();
            }
        }

        private void GetNextCommandExecute(object obj)
        {
            MToy = context.FindFirstByCaption(SearchText);
        }

        private void GetNextTestExecute(object param)
        {
            string melodyName = param as string ?? SelectedMelodyName;
            if (MToy == null) return;

            var next = context.FindNextByMelody(melodyName, MToy.Id);
            if (next != null)
                MToy = next;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
