using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TextFileControl
{
    public partial class Form1 : Form
    {
        private List<string[]> csvData;
        private List<string> columnHeaders;

        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
        }

        private void ConfigurarDataGridView()
        {
            dataGridView1.VirtualMode = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = false; // Permitir edición
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            dataGridView1.CellValueNeeded += DataGridView1_CellValueNeeded;
            dataGridView1.CellValuePushed += DataGridView1_CellValuePushed;
        }
        private void DataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                btnDeleteRow_Click(sender, e);
            }
        }
        private void CargarCSV(string rutaArchivo)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                string? firstLine = File.ReadLines(rutaArchivo).FirstOrDefault();

                if (string.IsNullOrEmpty(firstLine))
                {
                    MessageBox.Show("El archivo está vacío.");
                    return;
                }

                string[] firstLineColumns = firstLine.Split(',');
                columnHeaders = firstLineColumns.ToList();

                csvData = File.ReadAllLines(rutaArchivo)
                              .Skip(1)
                              .Select(line => line.Split(','))
                              .ToList();

                dataGridView1.Columns.Clear();
                for (int i = 0; i < firstLineColumns.Length; i++)
                {
                    dataGridView1.Columns.Add($"Column{i}", firstLineColumns[i]);
                }

                dataGridView1.RowCount = csvData.Count;

                this.Text = $"Programa CSV - {csvData.Count} registros cargados";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void DataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (csvData != null && e.RowIndex < csvData.Count)
            {
                var row = csvData[e.RowIndex];
                if (e.ColumnIndex < row.Length)
                {
                    e.Value = row[e.ColumnIndex];
                }
            }
        }

        private void DataGridView1_CellValuePushed(object sender, DataGridViewCellValueEventArgs e)
        {
            if (csvData != null && e.RowIndex < csvData.Count)
            {
                var row = csvData[e.RowIndex];
                if (e.ColumnIndex < row.Length)
                {
                    row[e.ColumnIndex] = e.Value?.ToString() ?? string.Empty;
                }
            }
        } 

        private void LoadFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivos CSV|*.csv|Todos los archivos|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    CargarCSV(ofd.FileName);
                }
            }
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            LoadFile();
        }
        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            if (csvData == null || csvData.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Archivos CSV|*.csv|Todos los archivos|*.*";
                sfd.FileName = "EditedFile.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            if (columnHeaders != null)
                                sw.WriteLine(string.Join(",", columnHeaders));

                            foreach (var filaArray in csvData)
                                sw.WriteLine(string.Join(",", filaArray));
                        }
                        this.Text = "Programa CSV - Archivo guardado correctamente";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo guardar: " + ex.Message);
                    }
                }
            }
        }

        private void btnDeleteRow_Click(object sender, EventArgs e)
        {
            if (csvData == null || csvData.Count == 0) return;
            if (csvData == null || csvData.Count == 0) return;

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila.");
                return;
            }
            int indice = dataGridView1.CurrentRow.Index;
            DialogResult confirmacion = MessageBox.Show(
                "¿Seguro que quieres borrar esta línea?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (confirmacion == DialogResult.Yes)
            {
                csvData.RemoveAt(indice);
                dataGridView1.RowCount = csvData.Count;
                dataGridView1.Invalidate();
                this.Text = $"Programa CSV - {csvData.Count} registros restantes";
            }
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            if (columnHeaders == null || columnHeaders.Count == 0)
            {
                MessageBox.Show("Primero carga un archivo para saber cuántas columnas usar.");
                return;
            }
            if (csvData == null) csvData = new List<string[]>();
            string[] nuevaFila = new string[columnHeaders.Count];

            for (int i = 0; i < nuevaFila.Length; i++)
            {
                nuevaFila[i] = "";
            }
            csvData.Add(nuevaFila);
            dataGridView1.RowCount = csvData.Count;

            int indiceNuevaFila = dataGridView1.RowCount - 1;
            dataGridView1.FirstDisplayedScrollingRowIndex = indiceNuevaFila;
            dataGridView1.CurrentCell = dataGridView1.Rows[indiceNuevaFila].Cells[0];
            this.Text = $"Programa CSV - {csvData.Count} registros (Nueva fila agregada)";
        }
    }

}
//borrar uno completo
//agregar uno nuevo
