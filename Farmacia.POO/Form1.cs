using Farmacia.Back;
using System;
using System.Data;
using System.Windows.Forms;

namespace Farmacia.POO
{
    public partial class Form1 : Form
    {
        ControlProductos productos = new ControlProductos();

        public Form1()
        {
            InitializeComponent();
            dgvProductos.DataSource = productos.Lista;

            btnAgregar.Click += btnAgregar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
        }

           

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || txtPrecio.Text == "" || txtStock.Text == "")
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            Producto nuevo = new Producto(
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                Convert.ToDouble(txtPrecio.Text),
                Convert.ToInt32(txtStock.Text)
            );

            productos.Insertar(nuevo);
            MessageBox.Show("Producto agregado.");
            Limpiar();// borra los TextBox
            Refrescar(); // actualiza la tabla para que se vea el cambio
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            DataRow fila = productos.Buscar(txtCodigo.Text.Trim());
            if (fila != null)
            {
                txtNombre.Text = fila["Nombre"].ToString();
                txtPrecio.Text = fila["Precio"].ToString();
                txtStock.Text = fila["Stock"].ToString();
                MessageBox.Show("Producto encontrado.");
            }
            else
            {
                MessageBox.Show("Producto no encontrado.");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Producto p = new Producto(
                txtCodigo.Text.Trim(),
                txtNombre.Text.Trim(),
                Convert.ToDouble(txtPrecio.Text),
                Convert.ToInt32(txtStock.Text)
            );

            productos.Actualizar(p);
            MessageBox.Show("Producto actualizado.");
            Limpiar();
            Refrescar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")
            {
                MessageBox.Show("Selecciona un producto para eliminar.");
                return;
            }

            if (productos.Eliminar(txtCodigo.Text.Trim()))
            {
                MessageBox.Show("Producto eliminado correctamente.");
                Limpiar();
                Refrescar();
            }
            else
            {
                MessageBox.Show("Producto no encontrado.");
            }
        }

        private void Refrescar()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = productos.Lista;
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            txtCodigo.ReadOnly = false;
        }

       
        
    }
}