using CommunityToolkit.Mvvm.Input;
using Lab5.StudentGradesData.Interfaces;
using Lab5.StudentGradesData.Models;
using System.Windows.Input;

namespace Lab5.StudentGradesMAUI.ViewModels
{

    public class MainPageViewModel : ViewModelBase
    {
        private readonly IStudentDataRepository _studentDataRepository;

        public MainPageViewModel()
        {

        }

        public MainPageViewModel(IStudentDataRepository studentDataRepository)
        {
            Title = "Loading ...";
            _studentDataRepository = studentDataRepository;

            LoadCommand = new RelayCommand(LoadData);

            LoadData();
        }

        private string _title;

        public string Title
        {
            get
            {
                return _title;
            }
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        private Student[] _students;

        public Student[] Students
        {
            get
            {
                return _students;
            }
            set
            {
                _students = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoadCommand { get; }

        public async void LoadData()
        {
            Title = "Loading ...";

            var data = await _studentDataRepository.GetListAsync();
            Students = data;
            Title = "Number of students: " + data.Length;
        }
    }
}
