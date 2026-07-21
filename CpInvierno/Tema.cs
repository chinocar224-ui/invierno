using System.Drawing;
using System.Windows.Forms;

namespace CpInvierno
{
    public static class Tema
    {
        public static readonly Color Fondo = Color.FromArgb(244, 248, 252);
        public static readonly Color Primario = Color.FromArgb(28, 92, 160);
        public static readonly Color Secundario = Color.FromArgb(54, 132, 210);
        public static readonly Color Exito = Color.FromArgb(60, 155, 100);
        public static readonly Color Alerta = Color.FromArgb(220, 80, 80);
        public static readonly Color Texto = Color.FromArgb(30, 40, 50);

        public static void AplicarFormulario(Form form)
        {
            form.BackColor = Fondo;
            form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void AplicarBoton(Button boton, Color color)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.BackColor = color;
            boton.ForeColor = Color.White;
            boton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;
        }

        public static void AplicarGrilla(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgv.DefaultCellStyle.SelectionBackColor = Secundario;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(232, 240, 248);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
