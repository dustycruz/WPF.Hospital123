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
    /// Interaction logic for DeleteMedicine.xaml
    /// </summary>
    public partial class DeleteMedicine : Window
    {
        private readonly IMedicineService _medicineService;

        public DeleteMedicine(IMedicineService medicineService)
        {
            InitializeComponent();
            _medicineService = medicineService;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            // 1️⃣ Validate input (Make sure it's a valid integer)
            if (!int.TryParse(tbMedicineId.Text, out int medicineId))
            {
                MessageBox.Show("Please enter a valid Medicine ID.",
                    "Invalid Input",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // 2️⃣ Confirm delete
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this medicine?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            // 3️⃣ Call service to delete the medicine
            var result = _medicineService.Delete(medicineId);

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
