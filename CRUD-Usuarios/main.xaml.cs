using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CRUD_Usuarios
{
    /// <summary>
    /// Lógica de interacción para main.xaml
    /// </summary>
    public partial class main : Window


    {
        private ClienteService clienteService = new ClienteService();
        public main()
        {
            InitializeComponent();
            CargarClientes();
        }

        // 🔹 Listar todos los clientes
        private void CargarClientes()
        {
            List<Cliente> clientes = clienteService.ListarClientes();
            dgClientes.ItemsSource = clientes;
        }

        // 🔹 Limpiar formulario
        private void LimpiarCampos()
        {
            txtIdCliente.Text = "";
            txtNombreCompañia.Text = "";
            txtNombreContacto.Text = "";
            txtCargoContacto.Text = "";
            txtDireccion.Text = "";
            txtCiudad.Text = "";
            txtRegion.Text = "";
            txtCodPostal.Text = "";
            txtPais.Text = "";
            txtTelefono.Text = "";
            txtFax.Text = "";
        }

        private void dgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente clienteSeleccionado)
            {
                txtIdCliente.Text = clienteSeleccionado.IdCliente;
                txtNombreCompañia.Text = clienteSeleccionado.NombreCompañia;
                txtNombreContacto.Text = clienteSeleccionado.NombreContacto;
                txtCargoContacto.Text = clienteSeleccionado.CargoContacto;
                txtDireccion.Text = clienteSeleccionado.Direccion;
                txtCiudad.Text = clienteSeleccionado.Ciudad;
                txtRegion.Text = clienteSeleccionado.Region;
                txtCodPostal.Text = clienteSeleccionado.CodPostal;
                txtPais.Text = clienteSeleccionado.Pais;
                txtTelefono.Text = clienteSeleccionado.Telefono;
                txtFax.Text = clienteSeleccionado.Fax;
            }
        }

        private void btnAgregar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Cliente cliente = new Cliente
                {
                    IdCliente = txtIdCliente.Text,
                    NombreCompañia = txtNombreCompañia.Text,
                    NombreContacto = txtNombreContacto.Text,
                    CargoContacto = txtCargoContacto.Text,
                    Direccion = txtDireccion.Text,
                    Ciudad = txtCiudad.Text,
                    Region = txtRegion.Text,
                    CodPostal = txtCodPostal.Text,
                    Pais = txtPais.Text,
                    Telefono = txtTelefono.Text,
                    Fax = txtFax.Text
                };

                clienteService.InsertarCliente(cliente);
                MessageBox.Show("Cliente agregado correctamente ✅");
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Cliente cliente = new Cliente
                {
                    IdCliente = txtIdCliente.Text,
                    NombreCompañia = txtNombreCompañia.Text,
                    NombreContacto = txtNombreContacto.Text,
                    CargoContacto = txtCargoContacto.Text,
                    Direccion = txtDireccion.Text,
                    Ciudad = txtCiudad.Text,
                    Region = txtRegion.Text,
                    CodPostal = txtCodPostal.Text,
                    Pais = txtPais.Text,
                    Telefono = txtTelefono.Text,
                    Fax = txtFax.Text
                };

                clienteService.ActualizarCliente(cliente);
                MessageBox.Show("Cliente actualizado correctamente ✏️");
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtIdCliente.Text))
                {
                    MessageBox.Show("Debes ingresar un IdCliente para eliminar.");
                    return;
                }

                clienteService.EliminarCliente(txtIdCliente.Text);
                MessageBox.Show("Cliente eliminado (lógico) correctamente ❌");
                CargarClientes();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnListar_Click(object sender, RoutedEventArgs e)
        {
            CargarClientes();
        }

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNombreContacto.Text))
                {
                    MessageBox.Show("Debes ingresar un Nombre de Contacto para buscar.");
                    return;
                }

                Cliente cliente = clienteService.ObtenerClientePorContacto(txtNombreContacto.Text);

                if (cliente != null)
                {
                    dgClientes.ItemsSource = new List<Cliente> { cliente };
                }
                else
                {
                    MessageBox.Show("Cliente no encontrado ❓");
                    dgClientes.ItemsSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar: " + ex.Message);
            }
        }
    }
}
