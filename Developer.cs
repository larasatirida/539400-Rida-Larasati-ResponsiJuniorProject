using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResponsiA
{
   public abstract class Developer
    {
        private string _namaDev;
        public string NamaDev
        {
            get { return _namaDev; }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new Exception ("Nama developer tidak boleh kosong");
                _namaDev = value.Trim();
            }
        }

        public string IdDev { get; set; }
        public int IdProyek { get; set; }
        public string NamaProyek { get; set; }
        public string StatusKontrak { get; set; }   
        public int FiturSelesai { get; set; }
        public int JumlahBug { get; set; }
        public decimal BudgetProyek { get; set; }
        public abstract double CalculateSkor();
        public abstract decimal CalculateTotalGaji();

        public static Developer Create (string statusKontrak)
        {
            if (string.Equals(statusKontrak, "Full-time", StringComparison.OrdinalIgnoreCase))
                return new FullTimeDeveloper();
            return new FreelanceDeveloper();
        }
    }

    public class  FreelanceDeveloper : Developer { }
    {
        public override double CalculateSkor() {
        if (FiturSelesai == 0) return 0;
        double Skor= 100 * 
        }
    }
}
