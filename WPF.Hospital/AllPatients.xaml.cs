using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WPF.Hospital.Service.Interface;
using WPF.Hospital.ViewModel;

namespace WPF.Hospital
{
    public partial class AllPatients : Window
    {
        private readonly IPatientService _patientService;
        private List<PatientViewModel> _patients;

        public AllPatients(IPatientService patientService)
        {
            InitializeComponent();
            _patientService = patientService;

            RefreshPatients();
        }

        private void RefreshPatients()
        {
            _patients = _patientService.GetAll()
                .Select(p => new PatientViewModel
                {
                    Id = p.Id,
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Age = p.Age,
                    Birthdate = p.BirthDate
                })
                .ToList();

            dgPatients.ItemsSource = _patients;
        }

        private void UpdatePatient_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgPatients.SelectedItem as PatientViewModel;

            if (selected == null)
            {
                MessageBox.Show("Please select a patient first.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var updateWindow = new UpdatePatient(_patientService, selected);

            if (updateWindow.ShowDialog() == true)
            {
                RefreshPatients();
            }
        }

        private void DeletePatient_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgPatients.SelectedItem as PatientViewModel;

            if (selected == null)
            {
                MessageBox.Show("Please select a patient first.",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to delete {selected.FirstName} {selected.LastName}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            var result = _patientService.Delete(selected.Id);

            if (!result.Ok)
            {
                MessageBox.Show(result.Message,
                    "Delete Blocked",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show(result.Message,
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            RefreshPatients();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddPatient(_patientService);

            if (addWindow.ShowDialog() == true)
            {
                RefreshPatients();
            }
        }
    }
}