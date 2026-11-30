using Lab5.StudentGradesData.Models;
using Lab5.StudentGradesMAUI.ViewModels;

namespace Lab5.StudentGradesMAUI;

[QueryProperty(nameof(Student), "Student")]
public partial class GradesPage : ContentPage
{
    private GradesPageViewModel _viewModel;

    public GradesPage(GradesPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;
    }

    Student student;
    public Student Student
    {
        get => student;
        set
        {
            student = value;
            _viewModel.Student = value;
            OnPropertyChanged();
        }
    }


}