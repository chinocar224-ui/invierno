using System;
using System.Windows.Forms;
using ClnInvierno;

namespace CpInvierno
{
    public partial class FrmCanal : Form
    {
        private int idSeleccionado = 0;
        private bool editando = false;

        public FrmCanal()
        {
            InitializeComponent();
            Tema.AplicarFormulario(this);
            Tema.AplicarBoton(btnNuevo, Tema.Primario);
            Tema.AplicarBoton(btnGuardar, Tema.Exito);
            Tema.AplicarBoton(btnEditar, Tema.Secundario);
            Tema.AplicarBoton(btnEliminar, Tema.Alerta);
            Tema.AplicarBoton(btnCancelar, System.Drawing.Color.DimGray);
            Tema.AplicarBoton(btnBuscar, Tema.Secundario);
            Tema.AplicarGrilla(dgvCanales);
        }

        private void FrmCanal_Load(object sender, EventArgs e)
        {
            CargarLista();
            PrepararNuevo();
        }

        private void CargarLista()
        {
            try
            {
                dgvCanales.DataSource = CanalCln.Listar(txtBuscar.Text.Trim());
                dgvCanales.Columns["id"].HeaderText = "ID";
                dgvCanales.Columns["nombre"].HeaderText = "Nombre";
                dgvCanales.Columns["frecuencia"].HeaderText = "Frecuencia";
                dgvCanales.Columns["estado"].HeaderText = "Estado";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al listar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrepararNuevo()
        {
            idSeleccionado = 0;
            editando = false;
            txtNombre.Clear();
            txtFrecuencia.Clear();
            txtNombre.Focus();
            lblModo.Text = "Nuevo registro";
        }

        private CanalDto ObtenerDatosFormulario()
        {
            return new CanalDto
            {
                id = idSeleccionado,
                nombre = txtNombre.Text.Trim(),
                frecuencia = txtFrecuencia.Text.Trim(),
                estado = 1
            };
        }

        private void CargarDatosSeleccionados()
        {
            if (dgvCanales.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un canal de la lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            idSeleccionado = Convert.ToInt32(dgvCanales.CurrentRow.Cells["id"].Value);
            txtNombre.Text = Convert.ToString(dgvCanales.CurrentRow.Cells["nombre"].Value);
            txtFrecuencia.Text = Convert.ToString(dgvCanales.CurrentRow.Cells["frecuencia"].Value);
            editando = true;
            lblModo.Text = "Editando ID: " + idSeleccionado;
            txtNombre.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var canal = ObtenerDatosFormulario();

                if (editando)
                {
                    CanalCln.Actualizar(canal);
                    MessageBox.Show("Canal actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    CanalCln.Insertar(canal);
                    MessageBox.Show("Canal registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                CargarLista();
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            CargarDatosSeleccionados();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCanales.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un canal para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int id = Convert.ToInt32(dgvCanales.CurrentRow.Cells["id"].Value);
                string nombre = Convert.ToString(dgvCanales.CurrentRow.Cells["nombre"].Value);

                var respuesta = MessageBox.Show(
                    "¿Está seguro de eliminar lógicamente el canal: " + nombre + "?\nTambién se inactivarán sus programas.",
                    "Confirmar eliminación lógica",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.No)
                {
                    return;
                }

                CanalCln.EliminarLogico(id);
                MessageBox.Show("Canal eliminado lógicamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarLista();
                PrepararNuevo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            PrepararNuevo();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarLista();
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CargarLista();
                e.SuppressKeyPress = true;
            }
        }

        private void dgvCanales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                CargarDatosSeleccionados();
            }
        }
    }
}
