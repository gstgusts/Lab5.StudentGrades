using Lab5.StudentGradesMAUI.ViewModels;

namespace Lab5.StudentGradesMAUI
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
