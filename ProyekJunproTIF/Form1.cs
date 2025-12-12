using Npgsql;
using System.Data;

namespace ProyekJunproTIF
{
    public partial class Form1 : Form
    {
        // **OOP Concept: Encapsulation** - Private fields untuk koneksi database
        // Update connection string dengan konfigurasi baru
        private string connectionString = "Host=localhost;Port=5433;Username=postgres;Password=fufufafa;Database=ResponsiKevin;";
        private int selectedDeveloperId = -1;

        public Form1()
        {
            InitializeComponent();
            LoadDataGrid();
            ConfigureDataGridView();
        }

        // **OOP Concept: Abstraction** - Method untuk konfigurasi DataGridView
        private void ConfigureDataGridView()
        {
            dgvPerforma.AutoGenerateColumns = false;
            dgvPerforma.Columns.Clear();

            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "id_dev", HeaderText = "ID", DataPropertyName = "id_dev", Visible = false });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "nama_dev", HeaderText = "Nama Developer", DataPropertyName = "nama_dev", Width = 150 });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "nama_proyek", HeaderText = "Proyek", DataPropertyName = "nama_proyek", Width = 180 });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "status_kontrak", HeaderText = "Status Kontrak", DataPropertyName = "status_kontrak", Width = 120 });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "fitur_selesai", HeaderText = "Fitur Selesai", DataPropertyName = "fitur_selesai", Width = 100 });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "jumlah_bug", HeaderText = "Jumlah Bug", DataPropertyName = "jumlah_bug", Width = 100 });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "skor", HeaderText = "Skor", DataPropertyName = "skor", Width = 80 });
            dgvPerforma.Columns.Add(new DataGridViewTextBoxColumn { Name = "total_gaji", HeaderText = "Total Gaji", DataPropertyName = "total_gaji", Width = 120 });

            dgvPerforma.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerforma.MultiSelect = false;
            dgvPerforma.ReadOnly = true;
        }

        // **OOP Concept: Encapsulation** - Method untuk load data ke DataGridView
        private void LoadDataGrid()
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT d.id_dev, d.nama_dev, p.nama_proyek, d.status_kontrak, 
                                    d.fitur_selesai, d.jumlah_bug
                                    FROM developers d
                                    INNER JOIN projects p ON d.id_proyek = p.id_proyek
                                    ORDER BY d.id_dev";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    using (var adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // **OOP Concept: Polymorphism** - Menambahkan kolom kalkulasi
                        dt.Columns.Add("skor", typeof(double));
                        dt.Columns.Add("total_gaji", typeof(decimal));

                        foreach (DataRow row in dt.Rows)
                        {
                            int fitur = Convert.ToInt32(row["fitur_selesai"]);
                            int bug = Convert.ToInt32(row["jumlah_bug"]);
                            string status = row["status_kontrak"].ToString();

                            // Hitung skor menggunakan class DeveloperPerformance
                            DeveloperPerformance perf = new DeveloperPerformance(fitur, bug, status);
                            row["skor"] = perf.HitungSkor();
                            row["total_gaji"] = perf.HitungGaji();
                        }

                        dgvPerforma.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // **OOP Concept: Abstraction** - Method untuk mendapatkan ID proyek
        private int GetProjectId(string projectName)
        {
            try
            {
                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id_proyek FROM projects WHERE nama_proyek = @nama";
                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nama", projectName);
                        var result = cmd.ExecuteScalar();
                        return result != null ? Convert.ToInt32(result) : -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting project ID: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        // **OOP Concept: Encapsulation** - Method untuk validasi input
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txbNamaDev.Text))
            {
                MessageBox.Show("Nama developer harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProyek.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih proyek terlebih dahulu!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbKontrak.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih status kontrak terlebih dahulu!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(tbFitur.Text, out int fitur) || fitur < 0)
            {
                MessageBox.Show("Fitur selesai harus berupa angka positif!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(tbBug.Text, out int bug) || bug < 0)
            {
                MessageBox.Show("Jumlah bug harus berupa angka positif!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Button Insert - CREATE operation
        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                int projectId = GetProjectId(cmbProyek.SelectedItem.ToString());
                if (projectId == -1)
                {
                    MessageBox.Show("Proyek tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO developers (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
                                   VALUES (@id_proyek, @nama, @status, @fitur, @bug)";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_proyek", projectId);
                        cmd.Parameters.AddWithValue("@nama", txbNamaDev.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", cmbKontrak.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@fitur", int.Parse(tbFitur.Text));
                        cmd.Parameters.AddWithValue("@bug", int.Parse(tbBug.Text));

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataGrid();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error inserting data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Button Update - UPDATE operation
        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedDeveloperId == -1)
            {
                MessageBox.Show("Pilih developer dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            try
            {
                int projectId = GetProjectId(cmbProyek.SelectedItem.ToString());
                if (projectId == -1)
                {
                    MessageBox.Show("Proyek tidak ditemukan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (var conn = new NpgsqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE developers 
                                   SET id_proyek = @id_proyek, 
                                       nama_dev = @nama, 
                                       status_kontrak = @status, 
                                       fitur_selesai = @fitur, 
                                       jumlah_bug = @bug
                                   WHERE id_dev = @id_dev";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_dev", selectedDeveloperId);
                        cmd.Parameters.AddWithValue("@id_proyek", projectId);
                        cmd.Parameters.AddWithValue("@nama", txbNamaDev.Text.Trim());
                        cmd.Parameters.AddWithValue("@status", cmbKontrak.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@fitur", int.Parse(tbFitur.Text));
                        cmd.Parameters.AddWithValue("@bug", int.Parse(tbBug.Text));

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataGrid();
                        ClearForm();
                        selectedDeveloperId = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Button Delete - DELETE operation
        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedDeveloperId == -1)
            {
                MessageBox.Show("Pilih developer dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new NpgsqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM developers WHERE id_dev = @id_dev";

                        using (var cmd = new NpgsqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id_dev", selectedDeveloperId);
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Data berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataGrid();
                            ClearForm();
                            selectedDeveloperId = -1;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Event handler untuk selection DataGridView
        private void dgvPerforma_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPerforma.Rows[e.RowIndex];
                selectedDeveloperId = Convert.ToInt32(row.Cells["id_dev"].Value);
                txbNamaDev.Text = row.Cells["nama_dev"].Value.ToString();
                cmbProyek.SelectedItem = row.Cells["nama_proyek"].Value.ToString();
                cmbKontrak.SelectedItem = row.Cells["status_kontrak"].Value.ToString();
                tbFitur.Text = row.Cells["fitur_selesai"].Value.ToString();
                tbBug.Text = row.Cells["jumlah_bug"].Value.ToString();
            }
        }

        // **OOP Concept: Abstraction** - Method untuk membersihkan form
        private void ClearForm()
        {
            txbNamaDev.Clear();
            cmbProyek.SelectedIndex = -1;
            cmbKontrak.SelectedIndex = -1;
            tbFitur.Clear();
            tbBug.Clear();
            selectedDeveloperId = -1;
        }

        // Event handlers yang sudah ada dari designer
        private void label1_Click(object sender, EventArgs e) { }
        private void lblLogo_Click(object sender, EventArgs e) { }
        private void txbNamaDev_TextChanged(object sender, EventArgs e) { }
        private void cmbProyek_SelectedIndexChanged(object sender, EventArgs e) { }
        private void cmbKontrak_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void tbFitur_TextChanged(object sender, EventArgs e) { }
        private void tbBug_TextChanged(object sender, EventArgs e) { }
    }

    // **OOP Concept: Class & Encapsulation** - Class untuk menghitung performa developer
    public class DeveloperPerformance
    {
        // **OOP Concept: Encapsulation** - Private properties
        private int FiturSelesai { get; set; }
        private int JumlahBug { get; set; }
        private string StatusKontrak { get; set; }

        // **OOP Concept: Constructor**
        public DeveloperPerformance(int fitur, int bug, string status)
        {
            FiturSelesai = fitur;
            JumlahBug = bug;
            StatusKontrak = status;
        }

        // **OOP Concept: Method** - Menghitung skor berdasarkan status kontrak
        public double HitungSkor()
        {
            if (StatusKontrak == "Fulltime")
            {
                // Skor Fulltime = (10 * fitur) - (5 * bug)
                return (10 * FiturSelesai) - (5 * JumlahBug);
            }
            else // Freelance
            {
                // Skor Freelance = 100 * (1 - ((2 * bug) / (3 * fitur)))
                if (FiturSelesai == 0) return 0;
                return 100 * (1 - ((2.0 * JumlahBug) / (3.0 * FiturSelesai)));
            }
        }

        // **OOP Concept: Method** - Menghitung gaji berdasarkan skor
        public decimal HitungGaji()
        {
            double skor = HitungSkor();
            decimal gajiPerFitur;

            if (skor >= 80)
            {
                gajiPerFitur = 500000;
            }
            else if (skor >= 50)
            {
                gajiPerFitur = 400000;
            }
            else
            {
                gajiPerFitur = 250000;
            }

            return gajiPerFitur * FiturSelesai;
        }
    }
}