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
            SearchCommand = new RelayCommand(SearchData);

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
        public ICommand SearchCommand { get; }

        public async void LoadData()
        {
            Title = "Loading ...";

            var data = await _studentDataRepository.GetListAsync();
            Students = data;
            Title = "Number of students: " + data.Length;
        }

        public async void SearchData()
        {
            Title = "Loading ...";

            var data = await _studentDataRepository.SearchAsync(SearchCode, SearchName, SearchSurname);
            Students = data;
            Title = "Number of students: " + data.Length;
        }

        private string _searchCode;

        public string SearchCode
        {
            get
            {
                return _searchCode;
            }
            set
            {
                _searchCode = value;
                OnPropertyChanged();
            }
        }

        private string _searchName;

        public string SearchName
        {
            get
            {
                return _searchName;
            }
            set
            {
                _searchName = value;
                OnPropertyChanged();
            }
        }

        private string _searchSurname;

        public string SearchSurname
        {
            get
            {
                return _searchSurname;
            }
            set
            {
                _searchSurname = value;
                OnPropertyChanged();
            }
        }

        private Student _selectedStudent;
        public Student SelectedStudent
        {
            get
            {
                return _selectedStudent;
            }
            set
            {
                _selectedStudent = value;
                OnPropertyChanged();

                ShowDetails();
            }
        }

        public async void ShowDetails()
        {
            var navigationParameter = new ShellNavigationQueryParameters
            {
                { "Student", SelectedStudent }
            };

            await Shell.Current.GoToAsync("//GradesPage", navigationParameter);
        }
    }
}
