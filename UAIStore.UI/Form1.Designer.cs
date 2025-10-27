namespace UAIStore.UI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Text = "UAIStore - Gestor de Aplicaciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Crear TabControl
            System.Windows.Forms.TabControl tabControl = new System.Windows.Forms.TabControl();
            tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            tabControl.ItemSize = new System.Drawing.Size(150, 30);

            // Tab 1: Alta de Aplicaciones
            System.Windows.Forms.TabPage tabAlta = new System.Windows.Forms.TabPage("Alta de Aplicación");
            CrearTabAlta(tabAlta);
            tabControl.TabPages.Add(tabAlta);

            // Tab 2: Modificar Aplicación
            System.Windows.Forms.TabPage tabModificar = new System.Windows.Forms.TabPage("Modificar Aplicación");
            CrearTabModificar(tabModificar);
            tabControl.TabPages.Add(tabModificar);

            // Tab 3: Eliminar Aplicación
            System.Windows.Forms.TabPage tabEliminar = new System.Windows.Forms.TabPage("Eliminar Aplicación");
            CrearTabEliminar(tabEliminar);
            tabControl.TabPages.Add(tabEliminar);

            // Tab 4: Ver Aplicaciones
            System.Windows.Forms.TabPage tabConsulta = new System.Windows.Forms.TabPage("Ver Aplicaciones");
            CrearTabConsulta(tabConsulta);
            tabControl.TabPages.Add(tabConsulta);

            this.Controls.Add(tabControl);
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        private void CrearTabAlta(System.Windows.Forms.TabPage tab)
        {
            System.Windows.Forms.GroupBox groupAlta = new System.Windows.Forms.GroupBox();
            groupAlta.Text = "Nueva Aplicación";
            groupAlta.Dock = System.Windows.Forms.DockStyle.Top;
            groupAlta.Height = 250;

            int y = 20;
            const int espacio = 30;

            // Título
            System.Windows.Forms.Label lblTitulo = new System.Windows.Forms.Label { Text = "Título:", Left = 20, Top = y, Width = 100 };
            txtTitulo = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300 };
            groupAlta.Controls.Add(lblTitulo);
            groupAlta.Controls.Add(txtTitulo);

            y += espacio;

            // Descripción
            System.Windows.Forms.Label lblDescripcion = new System.Windows.Forms.Label { Text = "Descripción:", Left = 20, Top = y, Width = 100 };
            txtDescripcion = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300, Height = 60, Multiline = true };
            groupAlta.Controls.Add(lblDescripcion);
            groupAlta.Controls.Add(txtDescripcion);

            y += 70;

            // Desarrolladora
            System.Windows.Forms.Label lblDesarrolladora = new System.Windows.Forms.Label { Text = "Desarrolladora:", Left = 20, Top = y, Width = 100 };
            txtDesarrolladora = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300 };
            groupAlta.Controls.Add(lblDesarrolladora);
            groupAlta.Controls.Add(txtDesarrolladora);

            y += espacio;

            // Precio
            System.Windows.Forms.Label lblPrecio = new System.Windows.Forms.Label { Text = "Precio:", Left = 20, Top = y, Width = 100 };
            txtPrecio = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300 };
            groupAlta.Controls.Add(lblPrecio);
            groupAlta.Controls.Add(txtPrecio);

            // Categoría
            System.Windows.Forms.Label lblCategoria = new System.Windows.Forms.Label { Text = "Categoría:", Left = 500, Top = 20, Width = 100 };
            cbCategoria = new System.Windows.Forms.ComboBox { Left = 610, Top = 20, Width = 200, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
            groupAlta.Controls.Add(lblCategoria);
            groupAlta.Controls.Add(cbCategoria);

            // Botón Agregar
            btnAgregarAplicacion = new System.Windows.Forms.Button { Text = "Agregar a Lista", Left = 130, Top = 200, Width = 120, Height = 30 };
            btnAgregarAplicacion.Click += new System.EventHandler(this.btnAgregarAplicacion_Click);
            groupAlta.Controls.Add(btnAgregarAplicacion);

            // Botón Confirmar Cambios
            btnConfirmarCambios = new System.Windows.Forms.Button { Text = "Confirmar Cambios", Left = 260, Top = 200, Width = 140, Height = 30 };
            btnConfirmarCambios.Click += new System.EventHandler(this.btnConfirmarCambios_Click);
            groupAlta.Controls.Add(btnConfirmarCambios);

            tab.Controls.Add(groupAlta);
        }

        private void CrearTabModificar(System.Windows.Forms.TabPage tab)
        {
            System.Windows.Forms.GroupBox groupModificar = new System.Windows.Forms.GroupBox();
            groupModificar.Text = "Modificar Aplicación";
            groupModificar.Dock = System.Windows.Forms.DockStyle.Top;
            groupModificar.Height = 280;

            int y = 20;
            const int espacio = 30;

            // ID
            System.Windows.Forms.Label lblIdModificar = new System.Windows.Forms.Label { Text = "ID Aplicación:", Left = 20, Top = y, Width = 100 };
            txtIdModificar = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 150 };
            groupModificar.Controls.Add(lblIdModificar);
            groupModificar.Controls.Add(txtIdModificar);

            y += espacio;

            // Nuevo Título
            System.Windows.Forms.Label lblNuevoTitulo = new System.Windows.Forms.Label { Text = "Nuevo Título:", Left = 20, Top = y, Width = 100 };
            txtNuevoTitulo = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300 };
            groupModificar.Controls.Add(lblNuevoTitulo);
            groupModificar.Controls.Add(txtNuevoTitulo);

            y += espacio;

            // Nueva Descripción
            System.Windows.Forms.Label lblNuevaDescripcion = new System.Windows.Forms.Label { Text = "Nueva Descripción:", Left = 20, Top = y, Width = 100 };
            txtNuevaDescripcion = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300, Height = 60, Multiline = true };
            groupModificar.Controls.Add(lblNuevaDescripcion);
            groupModificar.Controls.Add(txtNuevaDescripcion);

            y += 70;

            // Nueva Desarrolladora
            System.Windows.Forms.Label lblNuevaDesarrolladora = new System.Windows.Forms.Label { Text = "Nueva Desarrolladora:", Left = 20, Top = y, Width = 130 };
            txtNuevaDesarrolladora = new System.Windows.Forms.TextBox { Left = 160, Top = y, Width = 270 };
            groupModificar.Controls.Add(lblNuevaDesarrolladora);
            groupModificar.Controls.Add(txtNuevaDesarrolladora);

            y += espacio;

            // Nuevo Precio
            System.Windows.Forms.Label lblNuevoPrecio = new System.Windows.Forms.Label { Text = "Nuevo Precio:", Left = 20, Top = y, Width = 100 };
            txtNuevoPrecio = new System.Windows.Forms.TextBox { Left = 130, Top = y, Width = 300 };
            groupModificar.Controls.Add(lblNuevoPrecio);
            groupModificar.Controls.Add(txtNuevoPrecio);

            // Nueva Categoría
            System.Windows.Forms.Label lblNuevaCategoria = new System.Windows.Forms.Label { Text = "Nueva Categoría:", Left = 500, Top = 20, Width = 120 };
            cbNuevaCategoria = new System.Windows.Forms.ComboBox { Left = 630, Top = 20, Width = 200, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
            groupModificar.Controls.Add(lblNuevaCategoria);
            groupModificar.Controls.Add(cbNuevaCategoria);

            // Botón Modificar
            btnModificar = new System.Windows.Forms.Button { Text = "Modificar", Left = 130, Top = 220, Width = 120, Height = 30 };
            btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            groupModificar.Controls.Add(btnModificar);

            tab.Controls.Add(groupModificar);
        }

        private void CrearTabEliminar(System.Windows.Forms.TabPage tab)
        {
            System.Windows.Forms.GroupBox groupEliminar = new System.Windows.Forms.GroupBox();
            groupEliminar.Text = "Eliminar Aplicación";
            groupEliminar.Dock = System.Windows.Forms.DockStyle.Top;
            groupEliminar.Height = 120;

            // ID
            System.Windows.Forms.Label lblIdEliminar = new System.Windows.Forms.Label { Text = "ID Aplicación:", Left = 20, Top = 30, Width = 100 };
            txtIdEliminar = new System.Windows.Forms.TextBox { Left = 130, Top = 30, Width = 150 };
            groupEliminar.Controls.Add(lblIdEliminar);
            groupEliminar.Controls.Add(txtIdEliminar);

            // Botón Eliminar
            btnEliminar = new System.Windows.Forms.Button { Text = "Eliminar", Left = 130, Top = 65, Width = 120, Height = 30 };
            btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            groupEliminar.Controls.Add(btnEliminar);

            tab.Controls.Add(groupEliminar);
        }

        private void CrearTabConsulta(System.Windows.Forms.TabPage tab)
        {
            dgvAplicaciones = new System.Windows.Forms.DataGridView { Dock = System.Windows.Forms.DockStyle.Fill };
            tab.Controls.Add(dgvAplicaciones);
        }

        #endregion

        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtDesarrolladora;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.ComboBox cbCategoria;
        private System.Windows.Forms.Button btnAgregarAplicacion;
        private System.Windows.Forms.Button btnConfirmarCambios;
        private System.Windows.Forms.TextBox txtIdModificar;
        private System.Windows.Forms.TextBox txtNuevoTitulo;
        private System.Windows.Forms.TextBox txtNuevaDescripcion;
        private System.Windows.Forms.TextBox txtNuevaDesarrolladora;
        private System.Windows.Forms.TextBox txtNuevoPrecio;
        private System.Windows.Forms.ComboBox cbNuevaCategoria;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.TextBox txtIdEliminar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.DataGridView dgvAplicaciones;
    }
}
