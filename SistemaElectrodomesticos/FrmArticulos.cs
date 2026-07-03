using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemaElectrodomesticos
{
    public partial class FrmArticulos : Form
    {
        SqlConnection conexion = new SqlConnection(
            @"Data Source=DESKTOP-IITRQ04\SQLEXPRESS01;Initial Catalog=Electrodomesticos;Integrated Security=True");

        int idElectrodomesticoSeleccionado = 0;

        public FrmArticulos()
        {
            InitializeComponent();
        }

        private void FrmArticulos_Load(object sender, EventArgs e)
        {
            MostrarArticulosConStock();
        }

        private void MostrarArticulosConStock()
        {
            string consulta = "SELECT * FROM Electrodomestico WHERE electrodomesticos_cantidad_stock > 1";

            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable tabla = new DataTable();

            adaptador.Fill(tabla);

            dgvElectrodomesticos.DataSource = tabla;

            CambiarEncabezados();
        }

        private void MostrarTodos()
        {
            string consulta = "SELECT * FROM Electrodomestico";

            SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
            DataTable tabla = new DataTable();

            adaptador.Fill(tabla);

            dgvElectrodomesticos.DataSource = tabla;
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtTipo.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtCaracteristicas.Clear();
            txtStock.Clear();
            txtPrecio.Clear();

            dtpFechaIngreso.Value = DateTime.Now;

            txtCodigo.Enabled = true;
            txtCodigo.Focus();

            idElectrodomesticoSeleccionado = 0;
        }

        private bool ValidarCampos()
        {
            if (txtCodigo.Text.Trim() == "" ||
                txtTipo.Text.Trim() == "" ||
                txtMarca.Text.Trim() == "" ||
                txtModelo.Text.Trim() == "" ||
                txtCaracteristicas.Text.Trim() == "" ||
                txtStock.Text.Trim() == "" ||
                txtPrecio.Text.Trim() == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return false;
            }

            if (txtCodigo.Text.Length != 4)
            {
                MessageBox.Show("El código debe tener 4 dígitos. Ejemplo: 0001");
                txtCodigo.Focus();
                return false;
            }

            int codigoNumerico;

            if (!int.TryParse(txtCodigo.Text, out codigoNumerico))
            {
                MessageBox.Show("El código debe contener solo números.");
                txtCodigo.Focus();
                return false;
            }

            return true;
        }

        private bool ExisteCodigo()
        {
            string consulta = "SELECT COUNT(*) FROM Electrodomestico WHERE electrodomesticos_codigo = @codigo";

            SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@codigo", txtCodigo.Text);

            conexion.Open();
            int cantidad = Convert.ToInt32(comando.ExecuteScalar());
            conexion.Close();

            return cantidad > 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            if (ExisteCodigo())
            {
                MessageBox.Show("Ese código ya existe.");
                txtCodigo.Focus();
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Ingrese un stock válido.");
                txtStock.Focus();
                return;
            }

            string consulta = "INSERT INTO Electrodomestico " +
                "(electrodomesticos_codigo, electrodomesticos_tipo, electrodomesticos_marca, electrodomesticos_modelo, electrodomesticos_caracteristicas, electrodomesticos_cantidad_stock, electrodomesticos_precio, electrodomesticos_fecha_ingreso) " +
                "VALUES (@codigo, @tipo, @marca, @modelo, @caracteristicas, @stock, @precio, @fecha)";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@codigo", txtCodigo.Text);
            comando.Parameters.AddWithValue("@tipo", txtTipo.Text);
            comando.Parameters.AddWithValue("@marca", txtMarca.Text);
            comando.Parameters.AddWithValue("@modelo", txtModelo.Text);
            comando.Parameters.AddWithValue("@caracteristicas", txtCaracteristicas.Text);
            comando.Parameters.AddWithValue("@stock", stock);
            comando.Parameters.AddWithValue("@precio", precio);
            comando.Parameters.AddWithValue("@fecha", dtpFechaIngreso.Value);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            MostrarArticulosConStock();
            LimpiarCampos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idElectrodomesticoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un electrodoméstico.");
                return;
            }

            decimal precio;
            int stock;

            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio válido.");
                txtPrecio.Focus();
                return;
            }

            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Ingrese un stock válido.");
                txtStock.Focus();
                return;
            }

            string consulta = "UPDATE Electrodomestico SET " +
                "electrodomesticos_tipo = @tipo, " +
                "electrodomesticos_marca = @marca, " +
                "electrodomesticos_modelo = @modelo, " +
                "electrodomesticos_caracteristicas = @caracteristicas, " +
                "electrodomesticos_cantidad_stock = @stock, " +
                "electrodomesticos_precio = @precio, " +
                "electrodomesticos_fecha_ingreso = @fecha " +
                "WHERE Id = @id";

            SqlCommand comando = new SqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@tipo", txtTipo.Text);
            comando.Parameters.AddWithValue("@marca", txtMarca.Text);
            comando.Parameters.AddWithValue("@modelo", txtModelo.Text);
            comando.Parameters.AddWithValue("@caracteristicas", txtCaracteristicas.Text);
            comando.Parameters.AddWithValue("@stock", stock);
            comando.Parameters.AddWithValue("@precio", precio);
            comando.Parameters.AddWithValue("@fecha", dtpFechaIngreso.Value);
            comando.Parameters.AddWithValue("@id", idElectrodomesticoSeleccionado);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            MostrarArticulosConStock();
            LimpiarCampos();
        }

        private void btnBajaLogica_Click(object sender, EventArgs e)
        {
            if (idElectrodomesticoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un electrodoméstico.");
                return;
            }

            string consulta = "UPDATE Electrodomestico SET electrodomesticos_cantidad_stock = 0 WHERE Id = @id";

            SqlCommand comando = new SqlCommand(consulta, conexion);
            comando.Parameters.AddWithValue("@id", idElectrodomesticoSeleccionado);

            conexion.Open();
            comando.ExecuteNonQuery();
            conexion.Close();

            MostrarArticulosConStock();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idElectrodomesticoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un electrodoméstico.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea eliminar definitivamente este electrodoméstico?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                string consulta = "DELETE FROM Electrodomestico WHERE Id = @id";

                SqlCommand comando = new SqlCommand(consulta, conexion);
                comando.Parameters.AddWithValue("@id", idElectrodomesticoSeleccionado);

                conexion.Open();
                comando.ExecuteNonQuery();
                conexion.Close();

                MostrarArticulosConStock();
                LimpiarCampos();
            }
        }

        private void btnMostrarStock_Click(object sender, EventArgs e)
        {
            MostrarArticulosConStock();
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            MostrarTodos();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvElectrodomesticos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvElectrodomesticos.CurrentRow == null)
                return;

            if (dgvElectrodomesticos.CurrentRow.Cells["Id"].Value == null ||
                dgvElectrodomesticos.CurrentRow.Cells["Id"].Value == DBNull.Value)
                return;

            idElectrodomesticoSeleccionado = Convert.ToInt32(dgvElectrodomesticos.CurrentRow.Cells["Id"].Value);

            txtCodigo.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_codigo"].Value.ToString();
            txtTipo.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_tipo"].Value.ToString();
            txtMarca.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_marca"].Value.ToString();
            txtModelo.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_modelo"].Value.ToString();
            txtCaracteristicas.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_caracteristicas"].Value.ToString();
            txtStock.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_cantidad_stock"].Value.ToString();
            txtPrecio.Text = dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_precio"].Value.ToString();
            //dtpFechaIngreso.Value = Convert.ToDateTime(dgvElectrodomesticos.CurrentRow.Cells["electrodomesticos_fecha_ingreso"].Value);

            txtCodigo.Enabled = false;
        }
            private void label1_Click(object sender, EventArgs e)
            {
            }

            private void groupBox1_Enter(object sender, EventArgs e)
            {
            }

            private void dgvElectrodomesticos_CellContentClick(object sender, DataGridViewCellEventArgs e)
            {
            }

            private void dgvElectrodomesticos_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
            {

            }
            private void CambiarEncabezados()
            {
                dgvElectrodomesticos.Columns["Id"].HeaderText = "ID";
                dgvElectrodomesticos.Columns["electrodomesticos_codigo"].HeaderText = "Código";
                dgvElectrodomesticos.Columns["electrodomesticos_tipo"].HeaderText = "Tipo";
                dgvElectrodomesticos.Columns["electrodomesticos_marca"].HeaderText = "Marca";
                dgvElectrodomesticos.Columns["electrodomesticos_modelo"].HeaderText = "Modelo";
                dgvElectrodomesticos.Columns["electrodomesticos_caracteristicas"].HeaderText = "Características";
                dgvElectrodomesticos.Columns["electrodomesticos_cantidad_stock"].HeaderText = "Stock";
                dgvElectrodomesticos.Columns["electrodomesticos_precio"].HeaderText = "Precio";
                dgvElectrodomesticos.Columns["electrodomesticos_fecha_ingreso"].HeaderText = "Fecha ingreso";

              

            }

            private void dtpFechaIngreso_ValueChanged(object sender, EventArgs e)
            {

            }

            private void radioButton1_CheckedChanged(object sender, EventArgs e)
            {
                dgvElectrodomesticos.Enabled = false;

                btnAgregar.Enabled = rdb_AgregarRegistro.Checked;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
                btnBajaLogica.Enabled = false;
            }

            private void gvbSeleccionarAccion_Enter(object sender, EventArgs e)
            {

            }

            private void rdb_ModificarRegistro_CheckedChanged(object sender, EventArgs e)
            {
                dgvElectrodomesticos.Enabled = true;

                btnAgregar.Enabled = false;
                btnModificar.Enabled = rdb_ModificarRegistro.Checked;
                btnEliminar.Enabled = false;
                btnBajaLogica.Enabled = false;
            }

            private void rdb_EliminarRegistro_CheckedChanged(object sender, EventArgs e)
            {
                dgvElectrodomesticos.Enabled = true;

                btnAgregar.Enabled = false;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = rdb_EliminarRegistro.Checked;
                btnBajaLogica.Enabled = false;
            }

            private void rdbBajaLogica_CheckedChanged(object sender, EventArgs e)
            {
                dgvElectrodomesticos.Enabled = true;

                btnAgregar.Enabled = false;
                btnModificar.Enabled = false;
                btnEliminar.Enabled = false;
                btnBajaLogica.Enabled = rdbBajaLogica.Checked;
            }

            
    }
}
