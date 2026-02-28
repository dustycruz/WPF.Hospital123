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
using WPF.Hospital.Model;
using WPF.Hospital.Service;
using WPF.Hospital.Service.Interface;
using WPF.Hospital.ViewModel;

namespace WPF.Hospital
{
    /// <summary>
    /// Interaction logic for AddMedicine.xaml
    /// </summary>
    public partial class AddMedicine : Window
    {
        private readonly IMedicineService _medicineService;
        public AddMedicine(IMedicineService medicineService)
        {
            InitializeComponent();
            _medicineService = medicineService;
            DataContext = new MedicineViewModel {};

        }
        private void btnAddMedicine_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MedicineViewModel)DataContext;

            // Validate
            if (string.IsNullOrWhiteSpace(vm.Name) || string.IsNullOrWhiteSpace(vm.Brand))
            {
                MessageBox.Show("Please enter both Name and Brand.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

           
            var medicineModel = new Model.Medicine
            {
                Name = vm.Name,
                Brand = vm.Brand
            };

           
            var result = _medicineService.Create(medicineModel);

            if (result.Ok)
            {
                MessageBox.Show(result.Message, "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Clear fields
                vm.Name = string.Empty;
                vm.Brand = string.Empty;

                // Close window
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show(result.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
