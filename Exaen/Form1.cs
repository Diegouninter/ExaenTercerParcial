using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exaen
{
    public partial class Botaciones : Form
    {
        Acciones acc = new Acciones();
        public Botaciones()
        {
            InitializeComponent();
            CargarEstados();
            ActualizarGrid(dgvrepublicanos, acc.republicanos);
            ActualizarGrid(dgvdemocratas, acc.democratas);
            CheckAndAnnounceWinner();
        }
        private void CargarEstados()
        {
            cbestados.DataSource = new BindingSource(acc.estados, null);
            cbestados.DisplayMember = "Key";
            cbestados.ValueMember = "Value";
        }
        private void RefreshCobo()
        {
            cbestados.DataSource = null;
            cbestados.DataSource = new BindingSource(acc.estados, null);
            cbestados.DisplayMember = "Key";
            cbestados.ValueMember = "Value";
        }
        private void ActualizarGrid(DataGridView dgv,Dictionary<string, int> dic)
        {
            dgv.DataSource = dic.ToList();
            dgv.Columns[0].HeaderText = "Estado";
            dgv.Columns[1].HeaderText = "Votos Electorales";
        }

        private void btnagregarR_Click(object sender, EventArgs e)
        {
            if (cbestados.SelectedItem == null)return;
            {
                string estado = ((KeyValuePair<string, int>)cbestados.SelectedItem).Key;
                if (acc.agregarestados(acc.republicanos, estado))
                {
                   ActualizarGrid(dgvrepublicanos, acc.republicanos);
                    RefreshCobo();
                }
                else
                {
                    MessageBox.Show("Este estado ya se asigno a un partido.");
                }
                CheckAndAnnounceWinner();
            }
        }

        private void btnagregarD_Click(object sender, EventArgs e)
        {
            if (cbestados.SelectedItem == null) return;
            {
                string estado = ((KeyValuePair<string, int>)cbestados.SelectedItem).Key;
                if (acc.agregarestados(acc.democratas, estado))
                {
                    ActualizarGrid(dgvdemocratas, acc.democratas);
                    RefreshCobo();
                }
                else
                {
                    MessageBox.Show("Este estado ya se asigno a un partido.");
                }
                CheckAndAnnounceWinner();
            }
        }
        

        private void btneliinarR_Click(object sender, EventArgs e)
        {
            if (dgvrepublicanos.CurrentRow == null) return;
            {
                string estado = dgvrepublicanos.CurrentRow.Cells[0].Value.ToString();
                if (acc.eliminarestado(acc.republicanos, estado))
                {
                    ActualizarGrid(dgvrepublicanos, acc.republicanos);
                    RefreshCobo();
                }
            }
            CheckAndAnnounceWinner();
        }

        private void btneliinarD_Click(object sender, EventArgs e)
        {
            if (dgvdemocratas.CurrentRow == null) return;
            {
                string estado = dgvdemocratas.CurrentRow.Cells[0].Value.ToString();
                if (acc.eliminarestado(acc.democratas, estado))
                {
                    ActualizarGrid(dgvdemocratas, acc.democratas);
                    RefreshCobo();
                }
            }
            CheckAndAnnounceWinner();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int sumaR, sumaD;
            acc.CalcularVotos(out sumaR, out sumaD);

            if (sumaR >= 270)
            {
                lblResultado.Text = $"Ganan los Republicanos con {sumaR} votos electorales.";
                MessageBox.Show(lblResultado.Text);
            }
            else if (sumaD >= 270)
            {
                lblResultado.Text = $"Ganan los Demócratas con {sumaD} votos electorales.";
                MessageBox.Show(lblResultado.Text);
            }
            else
            {
                lblResultado.Text = "Aún no hay ganador.";
                MessageBox.Show($"Republicanos: {sumaR}, Demócratas: {sumaD}. Ningún partido alcanzó 270.");
            }
        }
        private void CheckAndAnnounceWinner()
        {
            int sumaR, sumaD;
            acc.CalcularVotos(out sumaR, out sumaD);

            if (sumaR >= 270)
            {
                string msg = $"Republicanos alcanzaron {sumaR} votos electorales. Han ganado.";
                lblResultado.Text = msg;
                MessageBox.Show(msg, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (sumaD >= 270)
            {
                string msg = $"Demócratas alcanzaron {sumaD} votos electorales. Han ganado.";
                lblResultado.Text = msg;
                MessageBox.Show(msg, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Botaciones_Load(object sender, EventArgs e)
        {
            pbRep.Image = Image.FromFile("C:\\Users\\dieed\\source\\repos\\Exaen\\Exaen\\Republicanosjpg.jpg");
            pbDem.Image = Image.FromFile("C:\\Users\\dieed\\source\\repos\\Exaen\\Exaen\\Democratasjpg.jpg");
        }
    }
}

