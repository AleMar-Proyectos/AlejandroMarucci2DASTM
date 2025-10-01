namespace EjParcial
{
    public partial class Form1 : Form
    {
        RSocios rSocios = new RSocios();
        public Form1()
        {
            InitializeComponent();
            dataGridView1.DataSource = rSocios.ObtenerSocios();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            rSocios.AgregarSocio(new Socios()
            {
                nombre = txtNombre.Text,
                apellido = txtApellido.Text,
                dni = txtDNI.Text,
                fecha_nacimiento = dtpFechaNacimiento.Value,
                numero_socio = int.Parse(txtNumSocio.Text),
                cuota_al_dia = checkBox1.Checked
            });
            dataGridView1.DataSource = rSocios.ObtenerSocios();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            rSocios.EditarSocios(new Socios());
            dataGridView1.DataSource = rSocios.ObtenerSocios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int id = (int)dataGridView1.SelectedRows[0].Cells["id"].Value;
                rSocios.EliminarSocios(id);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = rSocios.ObtenerSocios();
            }
        }

        private void btnCuotaDia_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = rSocios.ObtenerSociosConCuotaAlDia();
        }

        private void btnFechaNacimiento_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtEdad.Text, out int edadMinima))
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = rSocios.ObtenerSociosPorEdadMinima(edadMinima);
            }
            else
            {
                MessageBox.Show("Ingrese una edad válida.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                txtNombre.Text = dataGridView1.SelectedRows[0].Cells["nombre"].Value.ToString();
                txtApellido.Text = dataGridView1.SelectedRows[0].Cells["apellido"].Value.ToString();
                txtDNI.Text = dataGridView1.SelectedRows[0].Cells["dni"].Value.ToString();
                dtpFechaNacimiento.Value = (DateTime)dataGridView1.SelectedRows[0].Cells["fecha_nacimiento"].Value;
                txtNumSocio.Text = dataGridView1.SelectedRows[0].Cells["numero_socio"].Value.ToString();
                checkBox1.Checked = (bool)dataGridView1.SelectedRows[0].Cells["cuota_al_dia"].Value;
            }
            else
            {
                MessageBox.Show("Seleccione una fila.");
            }
        }
    }
}
