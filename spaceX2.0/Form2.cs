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
    public partial class Form2 : Form
    {
        public event EventHandler<Mision> MisionCompletada;

        private Mision misionActual;
        private List<Tripulante> tripulantesIngresados;

        public Form2(Mision mision)
        {
            InitializeComponent();

          
            if (mision == null)
            {
                MessageBox.Show("Error: Misión es null");
                return;
            }

            misionActual = mision;
            tripulantesIngresados = new List<Tripulante>();
            ConfigurarFormulario();

            
            agregarTri.Click += agregarTri_Click;
            eliminarTri.Click += eliminarTri_Click;
            terminar.Click += terminar_Click;
        }

        private void ConfigurarFormulario()
        {
          
            nacionalidad.Items.Clear();
            nacionalidad.Items.AddRange(new string[]
            {
                "Estados Unidos", "Rusia", "China", "España", "Francia",
                "Alemania", "Japón", "Canadá", "Italia", "Reino Unido"
            });
            nacionalidad.DropDownStyle = ComboBoxStyle.DropDownList;

           
            rolMision.Items.Clear();
            rolMision.Items.AddRange(new string[]
            {
                "Comandante", "Piloto", "Ingeniero", "Científico", "Especialista en misión"
            });
            rolMision.DropDownStyle = ComboBoxStyle.DropDownList;

           
            edad.Minimum = 18;
            edad.Maximum = 70;
            edad.Value = 30;

            
            this.Text = $"Tripulantes para: {misionActual.Nombre} - Faltan: {misionActual.NumTripulantes}";

            LimpiarCamposTripulante();
            ActualizarEstadoBotones();
        }

        private void LimpiarCamposTripulante()
        {
            fullName.Clear();
            edad.Value = 30;
            nacionalidad.SelectedIndex = -1;
            rolMision.SelectedIndex = -1;
        }

        private void agregarTri_Click(object sender, EventArgs e)
        {
            if (ValidarCamposTripulante())
            {
                
                if (tripulantesIngresados.Count >= misionActual.NumTripulantes)
                {
                    MessageBox.Show($"Ya se han ingresado todos los tripulantes ({misionActual.NumTripulantes}).",
                                  "Límite alcanzado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                Tripulante nuevoTripulante = new Tripulante
                {
                    NombreCompleto = fullName.Text.Trim(),
                    Edad = (int)edad.Value,
                    Nacionalidad = nacionalidad.SelectedItem.ToString(),
                    RolMision = rolMision.SelectedItem.ToString()
                };

                if (VerificarRolUnico(nuevoTripulante.RolMision))
                {
                    tripulantesIngresados.Add(nuevoTripulante);
                    ActualizarListaTripulantes();
                    LimpiarCamposTripulante();
                    ActualizarEstadoBotones();

                   
                    int restantes = misionActual.NumTripulantes - tripulantesIngresados.Count;
                    this.Text = $"Tripulantes para: {misionActual.Nombre} - Faltan: {restantes}";

                  
                    fullName.Focus();
                }
            }
        }

        private bool VerificarRolUnico(string rolSeleccionado)
        {
            
            string[] rolesUnicos = { "Comandante" };

            if (rolesUnicos.Contains(rolSeleccionado))
            {
                bool yaExiste = tripulantesIngresados.Any(t => t.RolMision == rolSeleccionado);
                if (yaExiste)
                {
                    MessageBox.Show($"Ya existe un tripulante con el rol '{rolSeleccionado}'. " +
                                  "Este rol debe ser único en la misión.",
                                  "Rol duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        private void ActualizarListaTripulantes()
        {
            informacionTripulantes.Items.Clear();

            for (int i = 0; i < tripulantesIngresados.Count; i++)
            {
                informacionTripulantes.Items.Add($"{i + 1}. {tripulantesIngresados[i]}");
            }
        }

        private void ActualizarEstadoBotones()
        {
           
            eliminarTri.Enabled = tripulantesIngresados.Count > 0;

            
            terminar.Enabled = tripulantesIngresados.Count == misionActual.NumTripulantes;

           
            agregarTri.Enabled = tripulantesIngresados.Count < misionActual.NumTripulantes;
        }

        private void eliminarTri_Click(object sender, EventArgs e)
        {
            if (informacionTripulantes.SelectedIndex >= 0)
            {
                int indice = informacionTripulantes.SelectedIndex;
                string nombreTripulante = tripulantesIngresados[indice].NombreCompleto;

                DialogResult resultado = MessageBox.Show($"¿Está seguro que desea eliminar a {nombreTripulante}?",
                                                       "Confirmar eliminación",
                                                       MessageBoxButtons.YesNo,
                                                       MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    tripulantesIngresados.RemoveAt(indice);
                    ActualizarListaTripulantes();
                    ActualizarEstadoBotones();

                    int restantes = misionActual.NumTripulantes - tripulantesIngresados.Count;
                    this.Text = $"Tripulantes para: {misionActual.Nombre} - Faltan: {restantes}";
                }
            }
            else
            {
                MessageBox.Show("Por favor seleccione un tripulante para eliminar.",
                              "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void terminar_Click(object sender, EventArgs e)
        {
            if (tripulantesIngresados.Count == misionActual.NumTripulantes)
            {
                
                misionActual.Tripulantes = new List<Tripulante>(tripulantesIngresados);

                
                MisionCompletada?.Invoke(this, misionActual);

               
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"Debe ingresar exactamente {misionActual.NumTripulantes} tripulantes. " +
                              $"Faltan {misionActual.NumTripulantes - tripulantesIngresados.Count} tripulantes.",
                              "Tripulantes incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidarCamposTripulante()
        {
            if (string.IsNullOrWhiteSpace(fullName.Text))
            {
                MessageBox.Show("Por favor ingrese el nombre completo del tripulante.",
                              "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fullName.Focus();
                return false;
            }

            if (nacionalidad.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione la nacionalidad del tripulante.",
                              "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nacionalidad.Focus();
                return false;
            }

            if (rolMision.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor seleccione el rol del tripulante en la misión.",
                              "Campo requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rolMision.Focus();
                return false;
            }

            return true;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void nacionalidad_TextChanged(object sender, EventArgs e)
        {
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult != DialogResult.OK)
            {
                if (tripulantesIngresados.Count > 0)
                {
                    DialogResult resultado = MessageBox.Show("¿Está seguro que desea cancelar? Se perderán los datos ingresados.",
                                                           "Confirmar cancelación",
                                                           MessageBoxButtons.YesNo,
                                                           MessageBoxIcon.Question);

                    if (resultado == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }

            base.OnFormClosing(e);
        }

        private void eliminarTri_Click_1(object sender, EventArgs e)
        {

        }
    }
}