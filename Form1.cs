using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResponsiA
{
    public partial class Form1 : Form
    {
        private AbstractRepository repo = new DeveloperRepository();
        private Developer selected;

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                repo.Insert(BacaInput()); MessageBox.Show("Berhasil!");
                TampilData(); ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selected == null)
            {
                MessageBox.Show("Pilih developer");
                return;
            }
            try { Dev Developer d = BacaInput(); d.IdDev = selected.IdDev; repo.Update(d); MessageBox.Show("Berhasil!"); TampilData(); ClearForm(); }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selected == null)
            {
                MessageBox.Show("Pilih developer");
                return;
            }
            if (MessageBox.Show("Yakin hapus?", "Konfirmasi", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                repo.Delete(selected.IdDev);
                MessageBox.Show("Berhasil!");
                TampilData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void tbNamaDev_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbPilihProyek_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbStatusKontrak_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tbFiturSelesai_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbJmlBug_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <0) return;
            selected = (Developer)dataGridView1.Rows[e.RowIndex].DataBoundItem;
        }
    }
}
