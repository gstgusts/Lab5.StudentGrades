using Lab5.StudentGradesData.Interfaces;
using Lab5.StudentGradesData.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lab5.StudentGradesMAUI.ViewModels
{
    public class GradesPageViewModel : ViewModelBase
    {
        private readonly IStudentDataRepository _studentDataRepository;

        public GradesPageViewModel()
        {
            
        }

        public GradesPageViewModel(IStudentDataRepository studentDataRepository)
        {
            _studentDataRepository = studentDataRepository;
        }

        Student student;
        public Student Student
        {
            get => student;
            set
            {
                student = value;

                //IsDeleteEnabled = false;

                OnPropertyChanged();

                LoadData();
            }
        }

        private Grade[] _grades;

        public Grade[] Grades
        {
            get => _grades;
            set
            {
                _grades = value;
                OnPropertyChanged();
            }
        }

        public async Task LoadData()
        {
            var data = await _studentDataRepository.GetGradesAsync(Student.Id);
            Grades = data;
        }
    }
}
