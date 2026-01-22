using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using Microsoft.Reporting.WinForms;

namespace EwidencjaPojazdow
{
    public partial class Form1 : Form
    {
        // Tu zmieniamy logikę: Używamy BindingSource jako bezpiecznika
        private List<Pojazd> listaPojazdow = new List<Pojazd>();
        private BindingSource bezpiecznik = new BindingSource();

        public Form1()
        {
            InitializeComponent();
            PrzygotujTabele();
        }

        private void PrzygotujTabele()
        {
            // Podpinamy listę pod bezpiecznik, a bezpiecznik pod tabelę
            // Dzięki temu nigdy nie robimy "DataSource = null", co powodowało błąd!
            bezpiecznik.DataSource = listaPojazdow;
            dgvPojazdy.DataSource = bezpiecznik;

            // Stylizacja
            dgvPojazdy.RowHeadersVisible = false;
            dgvPojazdy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvPojazdy.Columns.Count > 0)
            {
                dgvPojazdy.Columns["NrRejestracyjny"].HeaderText = "Nr rejestracyjny";
                dgvPojazdy.Columns["Marka"].HeaderText = "Marka";
                dgvPojazdy.Columns["Model"].HeaderText = "Model";
                dgvPojazdy.Columns["RokProdukcji"].HeaderText = "Rok produkcji";
                dgvPojazdy.Columns["DataPrzegladu"].HeaderText = "Data przeglądu";
                dgvPojazdy.Columns["Wlasciciel"].HeaderText = "Właściciel";
                dgvPojazdy.Columns["DataPrzegladu"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtRok.Text, out int rok))
                {
                    MessageBox.Show("Rok produkcji musi być liczbą!", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Dodajemy do listy
                listaPojazdow.Add(new Pojazd
                {
                    NrRejestracyjny = txtNrRejestracyjny.Text,
                    Marka = txtMarka.Text,
                    Model = txtModel.Text,
                    RokProdukcji = rok,
                    DataPrzegladu = dtpDataPrzegladu.Value,
                    Wlasciciel = txtWlasciciel.Text
                });

                // --- TO JEST NAPRAWA ---
                // Zamiast resetować tabelę, mówimy bezpiecznikowi: "odśwież się"
                bezpiecznik.ResetBindings(false);

                WyczyscPola();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Wystąpił błąd: " + ex.Message);
            }
        }

        private void WyczyscPola()
        {
            txtNrRejestracyjny.Clear();
            txtMarka.Clear();
            txtModel.Clear();
            txtRok.Clear();
            txtWlasciciel.Clear();
            dtpDataPrzegladu.Value = DateTime.Now;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var raportDane = listaPojazdow.Where(p =>
                p.DataPrzegladu.Month == DateTime.Now.Month &&
                p.DataPrzegladu.Year == DateTime.Now.Year).ToList();

            if (raportDane.Count == 0)
            {
                MessageBox.Show("Brak danych do raportu.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FormRaport oknoRaportu = new FormRaport();
            ReportDataSource rds = new ReportDataSource("DataSet1", raportDane);
            oknoRaportu.reportViewer1.LocalReport.DataSources.Clear();
            oknoRaportu.reportViewer1.LocalReport.DataSources.Add(rds);
            oknoRaportu.reportViewer1.RefreshReport();
            oknoRaportu.Show();
        }

        // --- PUSTE METODY DLA BEZPIECZEŃSTWA ---

        private void dgvPojazdy_CellClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvPojazdy_RowEnter(object sender, DataGridViewCellEventArgs e) { }
        private void dgvPojazdy_DataError(object sender, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; }
        private void txtRok_TextChanged(object sender, EventArgs e) { }
        private void txtWlasciciel_TextChanged(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}