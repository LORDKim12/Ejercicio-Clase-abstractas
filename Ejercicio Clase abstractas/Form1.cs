using System.Text;

namespace Ejercicio_Clase_abstractas
{
    public partial class Form1 : Form
    {
        List<Vehiculo> garage = new List<Vehiculo>();

        public Form1()
        {
            InitializeComponent();

            garage = new List<Vehiculo>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            comboVehiculos.Items.Add("Auto");
            comboVehiculos.Items.Add("Moto");
            comboVehiculos.Items.Add("Camion");

        }




        private void btnAgregar_Click(object sender, EventArgs e)
        { }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            //validaciones
            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                  string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show("Por favor, complete Marca y Modelo.");
                return;
            }


            if (!int.TryParse(txtAño.Text, out int anio))

            {
                MessageBox.Show("favor de llenar todos los espacios");
                return;
            }
            


            if (comboVehiculos.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccione un tipo de vehículo.");
                return;
            }
            //agregar vehiculos
            if (comboVehiculos.SelectedItem.ToString() == "Auto")
            {
                Auto auto = new Auto(txtMarca.Text, txtModelo.Text, anio,0);
                garage.Add(auto);
            }
            else if (comboVehiculos.SelectedItem.ToString() == "Moto")
            {
                Moto moto = new Moto(txtMarca.Text, txtModelo.Text, anio,0);
                garage.Add(moto);
            }
            else if (comboVehiculos.SelectedItem.ToString() == "Camion")
            {
                Camion camion = new Camion(txtMarca.Text, txtModelo.Text, anio, 0, 0); 
                garage.Add(camion);
            }
        }


        private void btnCalcular_Click(object sender, EventArgs e)
        {

        }
    }
}