using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Npgsql;
using System.Windows.Forms;

namespace ResponsiA
{
    internal class DeveloperRepository
    {
        DataTable Query (string sql)
        {
            DataTable dt = new DataTable();
            try { OpenConnection(); using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                { dt.Load (cmd.ExecuteReader()); } }
            finally { CloseConnection(); }
            return dt;
        }
        void Exec (string sql, Developer d, string id)
        {
            try OpenConnection(); using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("nama_dev", d.NamaDev);
                cmd.Parameters.AddWithValue("id_proyek", d.IdProyek);
                cmd.Parameters.AddWithValue("status_kontrak", d.StatusKontrak);
                cmd.Parameters.AddWithValue("fitur_selesai", d.FiturSelesai);
                cmd.Parameters.AddWithValue("jumlah_bug", d.JumlahBug);
                cmd.Parameters.AddWithValue("budget_proyek", d.BudgetProyek);
                if (!string.IsNullOrEmpty(id))
                    cmd.Parameters.AddWithValue("id_dev", id);
                cmd.ExecuteNonQuery();
            }
            finally { CloseConnection(); }
        }
        public override DataTable LoadData() {  return Query("SELECT * FROM developer"); }
    }
    }
}
