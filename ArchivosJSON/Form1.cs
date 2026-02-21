using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
namespace ArchivosJSON
{
    public partial class Form1 : Form
    {
        private List<Domicilio> datosJson = new List<Domicilio>();
        private string rutaArchivo = "";

        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGrid();
        }
        private void ConfigurarDataGrid()
        {
            dataGridView1.VirtualMode = true;
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
         
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (dataGridView1.CurrentRow.Index < 0) return;
            if (dataGridView1.CurrentRow.IsNewRow) return;

            int index = dataGridView1.CurrentRow.Index;

            txtCalle.Text = dataGridView1.Rows[index].Cells[0].Value?.ToString() ?? "";
            txtNumero.Text = dataGridView1.Rows[index].Cells[1].Value?.ToString() ?? "";
        }

        private void btnCrearArchivo_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos JSON|*.json";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = sfd.FileName;

                datosJson = new List<Domicilio>();

                string json = JsonSerializer.Serialize(datosJson, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(rutaArchivo, json);
                MessageBox.Show("Archivo JSON creado correctamente.");
            }
        }

        private void btnAbrirArchivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos JSON|*.json";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivo = ofd.FileName;
                CargarJSON(rutaArchivo);
            }
        }

        private void CargarJSON(string ruta)
        {
            try
            {
                string json = File.ReadAllText(ruta);

                datosJson = JsonSerializer.Deserialize<List<Domicilio>>(json)
                            ?? new List<Domicilio>();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = datosJson;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al leer JSON: " + ex.Message);
            }
        }

        private void btnAgregarInfo_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtCalle.Text) || string.IsNullOrWhiteSpace(txtNumero.Text))
            {
                MessageBox.Show("Llena ambos campos.");
                return;
            }

            datosJson.Add(new Domicilio
            {
                Calle = txtCalle.Text,
                Numero = int.Parse(txtNumero.Text)
            });

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = datosJson;

            txtCalle.Clear();
            txtNumero.Clear();
        }

        private void btnEliminarInfo_Click(object sender, EventArgs e)
        {
           
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila.");
                return;
            }

            int index = dataGridView1.CurrentRow.Index;

            var confirm = MessageBox.Show("¿Eliminar este registro?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                datosJson.RemoveAt(index);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = datosJson;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos cargados");
                return;
            }
            string texto = txtBuscar.Text.Trim().ToLower();

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                fila.Selected = false;
                string calle = fila.Cells[0].Value?.ToString()?.Trim().ToLower() ?? "";
                string numero = fila.Cells[1].Value?.ToString()?.Trim().ToLower() ?? "";

                if (calle == texto || numero == texto)
                {
                    fila.Selected = true;
                    dataGridView1.FirstDisplayedScrollingRowIndex = fila.Index;
                    MessageBox.Show("Encontrado en fila " + (fila.Index + 1));
                    return;
                }
            }

            MessageBox.Show("No encontrado.");
        }

        private void btnCambios_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaArchivo))
            {
                MessageBox.Show("No hay archivo abierto.");
                return;
            }

            try
            {
                string json = JsonSerializer.Serialize(datosJson, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(rutaArchivo, json);

                MessageBox.Show("Cambios guardados correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
    }
}
