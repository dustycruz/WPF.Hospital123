using System.Collections.Generic;
using System.Linq;
using WPF.Hospital.Model;
using WPF.Hospital.Repository.Interface;
using WPF.Hospital.Service.Interface;

namespace WPF.Hospital.Service
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _medicineRepository;

        public MedicineService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }


        public Medicine? Get(int id)
        {
            return _medicineRepository.Get(id);
        }

        public (bool Ok, string Message) Create(Medicine medicine)
        {
            if (string.IsNullOrWhiteSpace(medicine.Name) || string.IsNullOrWhiteSpace(medicine.Brand))
                return (false, "Name and Brand are required.");

            _medicineRepository.Add(medicine);
            _medicineRepository.Save();
            return (true, "Medicine added successfully.");
        }

        public (bool Ok, string Message) Update(Medicine medicine)
        {
            var existing = _medicineRepository.Get(medicine.Id);
            if (existing == null)
                return (false, "Medicine not found.");

            existing.Name = medicine.Name;
            existing.Brand = medicine.Brand;

            _medicineRepository.Save();
            return (true, "Medicine updated successfully.");
        }

        public (bool Ok, string Message) Delete(int id)
        {
            var existing = _medicineRepository.Get(id);
            if (existing == null)
                return (false, "Medicine not found.");

            _medicineRepository.Delete(id);
            _medicineRepository.Save();
            return (true, "Medicine deleted successfully.");
        }

        public List<Medicine> GetAll()
        {
            return _medicineRepository.GetAll().ToList();
        }
    }
}