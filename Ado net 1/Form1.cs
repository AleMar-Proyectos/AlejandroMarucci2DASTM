using System;
using System.Data.SqlClient;

namespace Ado_net_1
{
    public partial class Form1 : Form
    {
        private RepositorioAlumnos repo = new RepositorioAlumnos();
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = repo.Listar;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            repo.Agregar(new Alumnos
            {
                Nombre = txtNombre.Text,
                Nota = int.Parse(txtNota.Text)
            });
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
              int id = int.Parse(dataGridView1.SelectedRows[0].Cells["Id"].Value.ToString());
                repo.Eliminar(id);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = repo.Listar;
            }
            else
            {
                MessageBox.Show("Selecciona un alumno para eliminar.");
            }
        }
    }
}
