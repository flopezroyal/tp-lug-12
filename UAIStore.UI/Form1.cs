using System;
using System.Collections.Generic;
using System.Windows.Forms;
using UAIStore.Entity;
using UAIStore.Entity.Exceptions;
using UAIStore.BLL;

namespace UAIStore.UI
{
    public partial class Form1 : Form
    {
        private AplicacionBLL _aplicacionBLL;
        private CategoriaBLL _categoriaBLL;
        private List<Aplicacion> _aplicacionesEnMemoria;
        private List<Categoria>? _categorias;

        public Form1()
        {
            InitializeComponent();
            _aplicacionBLL = new AplicacionBLL();
            _categoriaBLL = new CategoriaBLL();
            _aplicacionesEnMemoria = new List<Aplicacion>();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CargarCategorias();
                CargarAplicaciones();
                ConfigurarDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al inicializar la aplicación: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCategorias()
        {
            try
            {
                _categorias = _categoriaBLL.ObtenerTodas();
                cbCategoria.DataSource = new List<Categoria>(_categorias);
                cbCategoria.DisplayMember = "Descripcion";
                cbCategoria.ValueMember = "Id";
                cbCategoria.SelectedIndex = -1;
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarAplicaciones()
        {
            try
            {
                List<Aplicacion> aplicaciones = _aplicacionBLL.ObtenerTodas();
                dgvAplicaciones.DataSource = aplicaciones;
                AjustarColumnasDataGrid();
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show("Error al cargar aplicaciones: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarDataGridView()
        {
            dgvAplicaciones.AutoGenerateColumns = false;
            dgvAplicaciones.ReadOnly = true;
            dgvAplicaciones.AllowUserToAddRows = false;
        }

        private void AjustarColumnasDataGrid()
        {
            dgvAplicaciones.Columns.Clear();
            dgvAplicaciones.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Width = 50 });
            dgvAplicaciones.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Titulo", HeaderText = "Título", Width = 150 });
            dgvAplicaciones.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Descripcion", HeaderText = "Descripción", Width = 200 });
            dgvAplicaciones.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Desarrolladora", HeaderText = "Desarrolladora", Width = 120 });
            dgvAplicaciones.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Precio", HeaderText = "Precio", Width = 80, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            dgvAplicaciones.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdCategoria", HeaderText = "ID Categoría", Width = 100 });
        }

        private void btnAgregarAplicacion_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar que todos los campos estén completos
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Debe ingresar un título", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("Debe ingresar una descripción", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDesarrolladora.Text))
                {
                    MessageBox.Show("Debe ingresar la desarrolladora", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                {
                    MessageBox.Show("El precio debe ser un número válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbCategoria.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar una categoría", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Aplicacion nueva = new Aplicacion(
                    txtTitulo.Text,
                    txtDescripcion.Text,
                    txtDesarrolladora.Text,
                    precio,
                    (int)cbCategoria.SelectedValue
                );

                // Validar con la BLL (esto genera excepciones si no cumple las reglas)
                _aplicacionBLL.Insertar(nueva);

                // Si pasa la validación, agregar a la lista en memoria sin ID
                Aplicacion aplicacionEnMemoria = new Aplicacion(
                    txtTitulo.Text,
                    txtDescripcion.Text,
                    txtDesarrolladora.Text,
                    precio,
                    (int)cbCategoria.SelectedValue
                );

                _aplicacionesEnMemoria.Add(aplicacionEnMemoria);

                // Limpiar campos
                LimpiarCampos();

                MessageBox.Show("Aplicación agregada a la lista en memoria. Presione 'Confirmar Cambios' para guardar en la base de datos", 
                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show("Error en los datos: " + ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConfirmarCambios_Click(object sender, EventArgs e)
        {
            if (_aplicacionesEnMemoria.Count == 0)
            {
                MessageBox.Show("No hay aplicaciones para guardar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _aplicacionBLL.InsertarMultiple(_aplicacionesEnMemoria);
                _aplicacionesEnMemoria.Clear();
                CargarAplicaciones();
                MessageBox.Show("Aplicaciones guardadas exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtIdModificar.Text, out int id) || id <= 0)
                {
                    MessageBox.Show("Debe ingresar un ID válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Obtener aplicación existente
                Aplicacion aplicacion = _aplicacionBLL.ObtenerPorId(id);

                // Crear nueva aplicación con los datos actualizados
                string titulo = string.IsNullOrWhiteSpace(txtNuevoTitulo.Text) ? aplicacion.Titulo : txtNuevoTitulo.Text;
                string descripcion = string.IsNullOrWhiteSpace(txtNuevaDescripcion.Text) ? aplicacion.Descripcion : txtNuevaDescripcion.Text;
                string desarrolladora = string.IsNullOrWhiteSpace(txtNuevaDesarrolladora.Text) ? aplicacion.Desarrolladora : txtNuevaDesarrolladora.Text;
                decimal precio = string.IsNullOrWhiteSpace(txtNuevoPrecio.Text) ? aplicacion.Precio : decimal.Parse(txtNuevoPrecio.Text);
                int idCategoria = cbNuevaCategoria.SelectedValue == null ? aplicacion.IdCategoria : (int)cbNuevaCategoria.SelectedValue;

                Aplicacion actualizada = new Aplicacion(id, titulo, descripcion, desarrolladora, precio, idCategoria);

                _aplicacionBLL.Actualizar(actualizada);
                CargarAplicaciones();
                LimpiarCamposModificacion();
                MessageBox.Show("Aplicación modificada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ApplicationNotFoundException ex)
            {
                MessageBox.Show("Error: " + ex.Message, "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtIdEliminar.Text, out int id) || id <= 0)
                {
                    MessageBox.Show("Debe ingresar un ID válido", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult resultado = MessageBox.Show("¿Está seguro de que desea eliminar esta aplicación?", 
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    _aplicacionBLL.Eliminar(id);
                    CargarAplicaciones();
                    txtIdEliminar.Clear();
                    MessageBox.Show("Aplicación eliminada exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ApplicationNotFoundException ex)
            {
                MessageBox.Show("Error: " + ex.Message, "No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (BusinessRuleException ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtTitulo.Clear();
            txtDescripcion.Clear();
            txtDesarrolladora.Clear();
            txtPrecio.Clear();
            cbCategoria.SelectedIndex = -1;
        }

        private void LimpiarCamposModificacion()
        {
            txtIdModificar.Clear();
            txtNuevoTitulo.Clear();
            txtNuevaDescripcion.Clear();
            txtNuevaDesarrolladora.Clear();
            txtNuevoPrecio.Clear();
            cbNuevaCategoria.SelectedIndex = -1;
        }
    }
}
