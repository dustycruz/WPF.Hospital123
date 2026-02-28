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
using WPF.Hospital.Service.Interface;

namespace WPF.Hospital
{
    /// <summary>
    /// Interaction logic for DeletePatient.xaml
    /// </summary>


    public partial class DeletePatient : Window
    {
        private readonly IPatientService _patientService;

        public DeletePatient(IPatientService patientService)
        {
            InitializeComponent();
            _patientService = patientService;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            // 1️⃣ Validate input
            if (!int.TryParse(tbPatientId.Text, out int patientId))
            {
                MessageBox.Show("Please enter a valid Patient ID.",
                    "Invalid Input",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // 2️⃣ Confirm delete
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this patient?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            // 3️⃣ Call service
            var result = _patientService.Delete(patientId);

            // 4️⃣ Check result
            if (result.Ok)
            {
                MessageBox.Show(result.Message,
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(result.Message,
                    "Delete Failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}