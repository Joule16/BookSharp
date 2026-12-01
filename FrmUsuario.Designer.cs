//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
namespace SistemaBiblioteca1
{
    partial class FrmUsuario
    {
        private void InitializeComponent()
        {
            lblNombreUsuario = new Label();
            txtNombreUsuario = new TextBox();
            lblApellidoUsuario = new Label();
            txtApellidoUsuario = new TextBox();
            lblEmailUsuario = new Label();
            txtEmailUsuario = new TextBox();
            lblTelefonoUsuario = new Label();
            txtTelefonoUsuario = new TextBox();
            lblIdUniversitarioUsuario = new Label();
            txtIdUniversitarioUsuario = new TextBox();
            lblContrasenaUsuario = new Label();
            txtContrasenaUsuario = new TextBox();
            lblRolUsuario = new Label();
            cmbRolUsuario = new ComboBox();
            chkEstadoUsuario = new CheckBox();
            pnlFormularioBase.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFormularioBase
            // 
            pnlFormularioBase.Controls.Add(lblNombreUsuario);
            pnlFormularioBase.Controls.Add(txtNombreUsuario);
            pnlFormularioBase.Controls.Add(lblApellidoUsuario);
            pnlFormularioBase.Controls.Add(txtApellidoUsuario);
            pnlFormularioBase.Controls.Add(lblEmailUsuario);
            pnlFormularioBase.Controls.Add(txtEmailUsuario);
            pnlFormularioBase.Controls.Add(lblTelefonoUsuario);
            pnlFormularioBase.Controls.Add(txtTelefonoUsuario);
            pnlFormularioBase.Controls.Add(lblIdUniversitarioUsuario);
            pnlFormularioBase.Controls.Add(txtIdUniversitarioUsuario);
            pnlFormularioBase.Controls.Add(lblContrasenaUsuario);
            pnlFormularioBase.Controls.Add(txtContrasenaUsuario);
            pnlFormularioBase.Controls.Add(lblRolUsuario);
            pnlFormularioBase.Controls.Add(cmbRolUsuario);
            pnlFormularioBase.Controls.Add(chkEstadoUsuario);
            pnlFormularioBase.Controls.SetChildIndex(lblId, 0);
            pnlFormularioBase.Controls.SetChildIndex(chkEstadoUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(cmbRolUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblRolUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtContrasenaUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblContrasenaUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtIdUniversitarioUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblIdUniversitarioUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtTelefonoUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblTelefonoUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtEmailUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblEmailUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtApellidoUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblApellidoUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtNombreUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(lblNombreUsuario, 0);
            pnlFormularioBase.Controls.SetChildIndex(txtId, 0);
            // 
            // lblId
            // 
            lblId.Location = new Point(11, 12);
            // 
            // txtId
            // 
            txtId.Location = new Point(161, 12);
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(11, 52);
            lblNombreUsuario.Margin = new Padding(2, 0, 2, 0);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(54, 15);
            lblNombreUsuario.TabIndex = 2;
            lblNombreUsuario.Text = "Nombre:";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(161, 44);
            txtNombreUsuario.Margin = new Padding(2);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(162, 23);
            txtNombreUsuario.TabIndex = 3;
            // 
            // lblApellidoUsuario
            // 
            lblApellidoUsuario.AutoSize = true;
            lblApellidoUsuario.Location = new Point(11, 91);
            lblApellidoUsuario.Margin = new Padding(2, 0, 2, 0);
            lblApellidoUsuario.Name = "lblApellidoUsuario";
            lblApellidoUsuario.Size = new Size(59, 15);
            lblApellidoUsuario.TabIndex = 4;
            lblApellidoUsuario.Text = "Apellidos:";
            // 
            // txtApellidoUsuario
            // 
            txtApellidoUsuario.Location = new Point(161, 83);
            txtApellidoUsuario.Margin = new Padding(2);
            txtApellidoUsuario.Name = "txtApellidoUsuario";
            txtApellidoUsuario.Size = new Size(162, 23);
            txtApellidoUsuario.TabIndex = 5;
            // 
            // lblEmailUsuario
            // 
            lblEmailUsuario.AutoSize = true;
            lblEmailUsuario.Location = new Point(11, 131);
            lblEmailUsuario.Margin = new Padding(2, 0, 2, 0);
            lblEmailUsuario.Name = "lblEmailUsuario";
            lblEmailUsuario.Size = new Size(108, 15);
            lblEmailUsuario.TabIndex = 6;
            lblEmailUsuario.Text = "Correo electronico:";
            // 
            // txtEmailUsuario
            // 
            txtEmailUsuario.Location = new Point(161, 123);
            txtEmailUsuario.Margin = new Padding(2);
            txtEmailUsuario.Name = "txtEmailUsuario";
            txtEmailUsuario.Size = new Size(162, 23);
            txtEmailUsuario.TabIndex = 7;
            // 
            // lblTelefonoUsuario
            // 
            lblTelefonoUsuario.AutoSize = true;
            lblTelefonoUsuario.Location = new Point(11, 172);
            lblTelefonoUsuario.Margin = new Padding(2, 0, 2, 0);
            lblTelefonoUsuario.Name = "lblTelefonoUsuario";
            lblTelefonoUsuario.Size = new Size(117, 15);
            lblTelefonoUsuario.TabIndex = 8;
            lblTelefonoUsuario.Text = "Teléfono (10 dígitos):";
            lblTelefonoUsuario.Click += lblTelefonoUsuario_Click;
            // 
            // txtTelefonoUsuario
            // 
            txtTelefonoUsuario.Location = new Point(161, 164);
            txtTelefonoUsuario.Margin = new Padding(2);
            txtTelefonoUsuario.MaxLength = 10;
            txtTelefonoUsuario.Name = "txtTelefonoUsuario";
            txtTelefonoUsuario.Size = new Size(162, 23);
            txtTelefonoUsuario.TabIndex = 9;
            // 
            // lblIdUniversitarioUsuario
            // 
            lblIdUniversitarioUsuario.AutoSize = true;
            lblIdUniversitarioUsuario.Location = new Point(11, 213);
            lblIdUniversitarioUsuario.Margin = new Padding(2, 0, 2, 0);
            lblIdUniversitarioUsuario.Name = "lblIdUniversitarioUsuario";
            lblIdUniversitarioUsuario.Size = new Size(89, 15);
            lblIdUniversitarioUsuario.TabIndex = 10;
            lblIdUniversitarioUsuario.Text = "ID universitario:";
            // 
            // txtIdUniversitarioUsuario
            // 
            txtIdUniversitarioUsuario.Location = new Point(161, 205);
            txtIdUniversitarioUsuario.Margin = new Padding(2);
            txtIdUniversitarioUsuario.Name = "txtIdUniversitarioUsuario";
            txtIdUniversitarioUsuario.Size = new Size(162, 23);
            txtIdUniversitarioUsuario.TabIndex = 11;
            // 
            // lblContrasenaUsuario
            // 
            lblContrasenaUsuario.AutoSize = true;
            lblContrasenaUsuario.Location = new Point(428, 91);
            lblContrasenaUsuario.Margin = new Padding(2, 0, 2, 0);
            lblContrasenaUsuario.Name = "lblContrasenaUsuario";
            lblContrasenaUsuario.Size = new Size(70, 15);
            lblContrasenaUsuario.TabIndex = 12;
            lblContrasenaUsuario.Text = "Contraseña:";
            // 
            // txtContrasenaUsuario
            // 
            txtContrasenaUsuario.Location = new Point(387, 123);
            txtContrasenaUsuario.Margin = new Padding(2);
            txtContrasenaUsuario.MaxLength = 64;
            txtContrasenaUsuario.Name = "txtContrasenaUsuario";
            txtContrasenaUsuario.Size = new Size(162, 23);
            txtContrasenaUsuario.TabIndex = 13;
            txtContrasenaUsuario.UseSystemPasswordChar = true;
            // 
            // lblRolUsuario
            // 
            lblRolUsuario.AutoSize = true;
            lblRolUsuario.Location = new Point(344, 36);
            lblRolUsuario.Margin = new Padding(2, 0, 2, 0);
            lblRolUsuario.Name = "lblRolUsuario";
            lblRolUsuario.Size = new Size(27, 15);
            lblRolUsuario.TabIndex = 14;
            lblRolUsuario.Text = "Rol:";
            // 
            // cmbRolUsuario
            // 
            cmbRolUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRolUsuario.FormattingEnabled = true;
            cmbRolUsuario.Items.AddRange(new object[] { "Usuario", "Moderador", "Administrador" });
            cmbRolUsuario.Location = new Point(387, 28);
            cmbRolUsuario.Margin = new Padding(2);
            cmbRolUsuario.Name = "cmbRolUsuario";
            cmbRolUsuario.Size = new Size(162, 23);
            cmbRolUsuario.TabIndex = 15;
            // 
            // chkEstadoUsuario
            // 
            chkEstadoUsuario.AutoSize = true;
            chkEstadoUsuario.Location = new Point(438, 172);
            chkEstadoUsuario.Margin = new Padding(2);
            chkEstadoUsuario.Name = "chkEstadoUsuario";
            chkEstadoUsuario.Size = new Size(60, 19);
            chkEstadoUsuario.TabIndex = 16;
            chkEstadoUsuario.Text = "Activo";
            chkEstadoUsuario.UseVisualStyleBackColor = true;
            // 
            // FrmUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 270);
            Name = "FrmUsuario";
            Text = "FrmUsuario";
            pnlFormularioBase.ResumeLayout(false);
            pnlFormularioBase.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblNombreUsuario;
        private TextBox txtNombreUsuario;
        private Label lblApellidoUsuario;
        private TextBox txtApellidoUsuario;
        private Label lblEmailUsuario;
        private TextBox txtEmailUsuario;
        private Label lblTelefonoUsuario;
        private TextBox txtTelefonoUsuario;
        private Label lblIdUniversitarioUsuario;
        private TextBox txtIdUniversitarioUsuario;
        private Label lblContrasenaUsuario;
        private TextBox txtContrasenaUsuario;
        private Label lblRolUsuario;
        private ComboBox cmbRolUsuario;
        private CheckBox chkEstadoUsuario;
    }
}