using System.Windows;
using WPF.Hospital.Service.Interface;

namespace WPF.Hospital
{
    public partial class AllMedicines : Window
    {
        private readonly IMedicineService _medicineService;

        public AllMedicines(IMedicineService medicineService)
        {
            _medicineService = medicineService;
            InitializeComponent();
            LoadMedicines();
        }

        private void LoadMedicines()
        {
            var medicines = _medicineService.GetAll();
            MedicineGrid.ItemsSource = medicines;
        }
    }
}