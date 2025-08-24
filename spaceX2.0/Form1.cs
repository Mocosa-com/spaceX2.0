using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace spaceX2._0
{
    public partial class nameMision : Form
    {
        private List<Mision> misiones;
        private Mision misionActual;

        public nameMision()
        {
            InitializeComponent();
            misiones = new List<Mision>();
            ConfigurarFormulario();
        }

        private void ConfigurarFormulario()
        {

            tipoMision.Items.Clear();
            tipoMision.Items.AddRange(new string[] { "Orbital", "Interplanetaria", "Prueba", "Exploración" });
            tipoMision.DropDownStyle = ComboBoxStyle.DropDownList;


            fechaLanzamiento.Format = DateTimePickerFormat.Long;
            fechaLanzamiento.MinDate = DateTime.Today;


            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            nombreMision.Clear();
            fechaLanzamiento.Value = DateTime.Today;
            tipoMision.SelectedIndex = -1;
            numTripulantes.Value = 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {

                misionActual = new Mision
                {
                    Nombre = nombreMision.Text.Trim(),
                    FechaLanzamiento = fechaLanzamiento.Value,
                    TipoMision = tipoMision.SelectedItem.ToString(),
                    NumTripulantes = (int)numTripulantes.Value
                };


                Form2 form2 = new Form2(misionActual);
                form2.MisionCompletada += Form2_MisionCompletada;
                form2.ShowDialog();
            }
        }

        private void Form2_MisionCompletada(object sender, Mision misionCompleta)
        {

            misiones.Add(misionCompleta);


            ActualizarDetallesMision();


            LimpiarCampos();

            MessageBox.Show($"Misión '{misionCompleta.Nombre}' agregada exitosamente!",
                          "Misión Completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActualizarDetallesMision()
        {
            detallesMision.Items.Clear();

            foreach (var mision in misiones)
            {
                string[] lineas = mision.ToString().Split('\n');
                foreach (string linea in lineas)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                    {
                        detallesMision.Items.Add(linea);
                    }
                }
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(nombreMision.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre de la misión.", "Campo requerido",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nombreMision.Focus();
                return false;
            }

            if (tipoMision.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione el tipo de misión.", "Campo requerido",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tipoMision.Focus();
                return false;
            }

            if (fechaLanzamiento.Value < DateTime.Today)
            {
                MessageBox.Show("La fecha de lanzamiento no puede ser anterior a hoy.", "Fecha inválida",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fechaLanzamiento.Focus();
                return false;
            }

            return true;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click_1(object sender, EventArgs e)
        {
        }

        private void nombreMision_TextChanged(object sender, EventArgs e)
        {
        }

        private void tipoMision_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nameMision_Load(object sender, EventArgs e)
        {

        }
    }

}
public class Tripulante
{
    public string NombreCompleto { get; set; }
    public int Edad { get; set; }
    public string Nacionalidad { get; set; }
    public string RolMision { get; set; }

    public override string ToString()
    {
        return $"{NombreCompleto} - {Edad} años - {Nacionalidad} - {RolMision}";
    }
}

public class Mision
{
    public string Nombre { get; set; }
    public DateTime FechaLanzamiento { get; set; }
    public string TipoMision { get; set; }
    public int NumTripulantes { get; set; }
    public List<Tripulante> Tripulantes { get; set; }

    public Mision()
    {
        Tripulantes = new List<Tripulante>();
    }

    public override string ToString()
    {
        string tripulantesInfo = "";
        foreach (var tripulante in Tripulantes)
        {
            tripulantesInfo += $"    • {tripulante}\n";
        }

        return $"MISIÓN: {Nombre}\n" +
               $"Fecha: {FechaLanzamiento.ToShortDateString()}\n" +
               $"Tipo: {TipoMision}\n" +
               $"Tripulantes ({NumTripulantes}):\n" +
               $"{tripulantesInfo}\n" +
               $"{"".PadRight(50, '-')}\n";
    }
}

