using MedicalRecordSystem.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MedicalRecordSystem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }

        private void AddPatient_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AddPatient();
        }

        private void UpdatePatient_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.UpdatePatient();
        }

        private void DeletePatient_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.DeletePatient();
        }

        private void AddDoctor_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AddDoctor();
        }

        private void UpdateDoctor_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.UpdateDoctor();
        }

        private void DeleteDoctor_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.DeleteDoctor();
        }

        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.AddAppointment();
        }

        private void UpdateAppointment_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.UpdateAppointment();
        }

        private void DeleteAppointment_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.DeleteAppointment();
        }

        private void ShowStatistics_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowStatistics();
        }

        private void ShowUpcomingAppointments_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowUpcomingAppointments();
        }
    }
}