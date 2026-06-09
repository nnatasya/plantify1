using System.Data;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using plantify.Controllers;

namespace plantify
{
    public partial class FormBibit : Form
    {
        int id;
        string imagePath = "";

        public FormBibit()
        {
            InitializeComponent();
        }
        // TAMPIL DATA
        private void TampilData()
        {
            BibitController controller =
                new BibitController();

            dataGridView1.DataSource =
                controller.GetAllBibit();
        }
        // RESET FORM
        private void ResetForm()
        {
            txtNama.Clear();

            cmbJenis.SelectedIndex = -1;

            txtHarga.Clear();
            txtStok.Clear();
            txtSearch.Clear();

            rtbDeskripsi.Clear();

            pictureBox1.Image = null;

            txtNama.Focus();
        }
        // FORM LOAD
        private void FormBibit_Load(object sender, EventArgs e)
        {
            TampilData();
        }
        // TAMBAH DATA
        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (txtNama.Text == "" ||
                cmbJenis.Text == "" ||
                txtHarga.Text == "" ||
                txtStok.Text == "" ||
                rtbDeskripsi.Text == "")
            {
                MessageBox.Show("Data belum lengkap");

                return;
            }

            if (!int.TryParse(txtHarga.Text, out _) ||
                !int.TryParse(txtStok.Text, out _))
            {
                MessageBox.Show("Harga dan stok harus angka");

                return;
            }
            string status = "";

            if (int.Parse(txtStok.Text) < 5)
            {
                status = "Hampir Habis";
            }
            else
            {
                status = "Tersedia";
            }

            BibitController controller =
                new BibitController();

            controller.TambahBibit(
                txtNama.Text,
                cmbJenis.Text,
                int.Parse(txtHarga.Text),
                int.Parse(txtStok.Text),
                rtbDeskripsi.Text,
                imagePath,
                status
            );

            TampilData();

            ResetForm();
        }
        // EDIT DATA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (txtNama.Text == "" ||
                cmbJenis.Text == "" ||
                txtHarga.Text == "" ||
                txtStok.Text == "" ||
                rtbDeskripsi.Text == "")
            {
                MessageBox.Show("Data belum lengkap");

                return;
            }

            if (!int.TryParse(txtHarga.Text, out _) ||
                !int.TryParse(txtStok.Text, out _))
            {
                MessageBox.Show("Harga dan stok harus angka");

                return;
            }

            BibitController controller =
                new BibitController();

            controller.EditBibit(
                id,
                txtNama.Text,
                cmbJenis.Text,
                int.Parse(txtHarga.Text),
                int.Parse(txtStok.Text),
                rtbDeskripsi.Text,
                imagePath
            );

            TampilData();

            ResetForm();
        }
        // HAPUS DATA
        private void btnHapus_Click(object sender, EventArgs e)
        {
            DialogResult hasil = MessageBox.Show(
                "Yakin ingin menghapus data?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil == DialogResult.Yes)
            {
                BibitController controller =
                    new BibitController();

                controller.HapusBibit(id);

                TampilData();

                ResetForm();
            }
        }
        // SEARCH
        private void btnSearch_Click(object sender, EventArgs e)
        {
            BibitController controller =
                new BibitController();

            dataGridView1.DataSource =
                controller.SearchBibit(txtSearch.Text);
        }
        // RESET BUTTON
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();

            TampilData();
        }
        // KLIK DATAGRIDVIEW
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value);

            txtNama.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();

            cmbJenis.Text = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();

            txtHarga.Text = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();

            txtStok.Text = dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

            rtbDeskripsi.Text = dataGridView1.Rows[e.RowIndex].Cells[5].Value.ToString();

            imagePath = dataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();

            if (imagePath != "")
            {
                pictureBox1.Image = Image.FromFile(imagePath);
            }
        }
        // UPLOAD GAMBAR
        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;

                pictureBox1.Image = Image.FromFile(imagePath);
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void txtStok_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtHarga_TextChanged(object sender, EventArgs e)
        {

        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }
    }
}