using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WPF.Hospital.DTO;
using WPF.Hospital.Service.Interface;
using WPF.Hospital.ViewModel;

namespace WPF.Hospital
{
    /// <summary>
    /// Interaction logic for UpdatePatient.xaml
    /// </summary>
    public partial class UpdatePatient : Window
    {
        private readonly IPatientService _patientService;

        public UpdatePatient(IPatientService patientService, PatientViewModel patient)
        {
            InitializeComponent();
            _patientService = patientService;

            // Use selected patient for editing
            DataContext = patient;
        }

        private void btnUpdatePatient_Click(object sender, RoutedEventArgs e)
        {
            var vm = (PatientViewModel)DataContext;

            var dto = new DTO.Patient
            {
                Id = vm.Id,  // VERY IMPORTANT
                FirstName = vm.FirstName,
                LastName = vm.LastName,
                Age = vm.Age,
                BirthDate = vm.Birthdate
            };

            // MUST call Update (NOT Create)
            var result = _patientService.Update(dto);

            if (result.Ok)
            {
                MessageBox.Show("Patient updated successfully.",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(result.Message,
                    "Update Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}