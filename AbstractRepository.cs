using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Npgsql;

namespace ResponsiA
{
    abstract class AbstractRepository
    {
        private string cs = "Host=localhost;Port=5432;Username=postgres;Password=7rilaXx2$;Database=responsi";
        protected NpgsqlConnection conn;
        protected AbstractRepository()
        {
            conn = new NpgsqlConnection(cs);
        }
        protected void Open()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }
        protected void Close()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }
        public abstract DataTable LoadData();
        public abstract DataTable LoadProyek();
        public abstract void Insert(Developer d);
        public abstract void Update(Developer d);
        public abstract void Delete(string id);
    }
}
