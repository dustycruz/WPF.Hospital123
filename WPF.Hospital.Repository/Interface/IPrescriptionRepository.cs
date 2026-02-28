using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF.Hospital.Model;

namespace WPF.Hospital.Repository.Interaface
{
    public interface IPrescriptionRepository : IRepository<Prescription>
    {
        List<Prescription> GetByHistory(int historyId);
    }
}
