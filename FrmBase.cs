//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Media;
using System.Text;
using System.Windows.Forms;

namespace SistemaBiblioteca1
{
    public partial class FrmBase : Form
    {
        private enum TipoCampo
        {
            Texto,
            Letras,
            Entero,
            Decimal
        }

        private class ReglaCampo
        {
            public string Nombre = "";
            public TipoCampo Tipo = TipoCampo.Texto;
            public bool Obligatorio = true;
            public Func<string, string?>? ReglaExtra = null;
        }

        private readonly Dictionary<Control, ReglaCampo> reglas = new Dictionary<Control, ReglaCampo>();
        private bool _escaladoAplicado = false;

        public FrmBase()
        {
            InitializeComponent();

            ConfigurarCampoEntero(txtId, "ID");
            txtId.MaxLength = LONGITUD_MAXIMA_ID;

            // El administrador y el moderador ven el campo ID (si lo dejan vacío se genera uno al azar).
            // Las demás cuentas no lo ven: su ID siempre es aleatorio.
            if (!Sesion.EsAdministrador && !Sesion.EsModerador)
            {
                txtId.Visible = false;
                lblId.Visible = false;
            }
        }

        protected const int LONGITUD_MAXIMA_ID = 9;

        protected virtual bool EscaladoAutomatico
        {
            get { return true; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode || !EscaladoAutomatico || _escaladoAplicado)
                return;

            _escaladoAplicado = true;

            if (TieneBarraAcciones())
                EscaladorModulo.Aplicar(this);
            else
                EscaladorUI.Aplicar(this);
        }

        private bool TieneBarraAcciones()
        {
            foreach (Control c in Controls)
            {
                if (c is BarraAccionesPersona3)
                    return true;
            }
            return false;
        }

        protected void ConfigurarCampoLetras(TextBox txt, string nombreCampo, bool obligatorio = true)
        {
            RegistrarRegla(txt, nombreCampo, TipoCampo.Letras, obligatorio, null);
            txt.KeyPress += SoloLetras_KeyPress;
        }

        protected void ConfigurarCampoTexto(TextBox txt, string nombreCampo, Func<string, string?>? reglaExtra = null)
        {
            RegistrarRegla(txt, nombreCampo, TipoCampo.Texto, true, reglaExtra);
        }

        protected void ConfigurarCampoEntero(TextBox txt, string nombreCampo, Func<string, string?>? reglaExtra = null)
        {
            RegistrarRegla(txt, nombreCampo, TipoCampo.Entero, true, reglaExtra);
            txt.KeyPress += SoloNumeros_KeyPress;
        }

        protected void ConfigurarCampoDecimal(TextBox txt, string nombreCampo, Func<string, string?>? reglaExtra = null)
        {
            RegistrarRegla(txt, nombreCampo, TipoCampo.Decimal, true, reglaExtra);
            txt.KeyPress += NumeroDecimal_KeyPress;
        }

        protected void ConfigurarCampoLista(ComboBox cmb, string nombreCampo)
        {
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            RegistrarRegla(cmb, nombreCampo, TipoCampo.Texto, true, null);
        }

        private void RegistrarRegla(Control control, string nombreCampo, TipoCampo tipo,
                                    bool obligatorio, Func<string, string?>? reglaExtra)
        {
            ReglaCampo regla = new ReglaCampo();
            regla.Nombre = nombreCampo;
            regla.Tipo = tipo;
            regla.Obligatorio = obligatorio;
            regla.ReglaExtra = reglaExtra;
            reglas[control] = regla;
        }

        private void SoloLetras_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
                SystemSounds.Beep.Play();
            }
        }

        private void SoloNumeros_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                SystemSounds.Beep.Play();
            }
        }

        private void NumeroDecimal_KeyPress(object? sender, KeyPressEventArgs e)
        {
            TextBox? txt = sender as TextBox;
            if (txt == null)
                return;

            if (char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '.')
            {
                bool yaTienePunto = txt.Text.Contains('.') && !txt.SelectedText.Contains('.');
                if (!yaTienePunto)
                    return;
            }

            e.Handled = true;
            SystemSounds.Beep.Play();
        }

        private string? ObtenerMensajeError(Control control)
        {
            if (!reglas.TryGetValue(control, out ReglaCampo? regla))
                return null;

            if (control is ComboBox combo)
            {
                if (combo.SelectedIndex == -1)
                    return "Seleccione una opción en '" + regla.Nombre + "'.";
                return null;
            }

            if (string.IsNullOrWhiteSpace(control.Text))
            {
                if (regla.Obligatorio)
                    return "El campo '" + regla.Nombre + "' es obligatorio.";
                return null;
            }

            string texto = control.Text.Trim();

            if (regla.Tipo == TipoCampo.Letras)
            {
                foreach (char c in texto)
                {
                    if (!char.IsLetter(c) && c != ' ')
                        return "'" + regla.Nombre + "' solo admite letras.";
                }
            }
            else if (regla.Tipo == TipoCampo.Entero)
            {
                foreach (char c in texto)
                {
                    if (!char.IsDigit(c))
                        return "'" + regla.Nombre + "' solo admite números.";
                }
            }
            else if (regla.Tipo == TipoCampo.Decimal)
            {
                int puntos = 0;
                int digitos = 0;
                foreach (char c in texto)
                {
                    if (c == '.')
                        puntos++;
                    else if (char.IsDigit(c))
                        digitos++;
                    else
                        return "'" + regla.Nombre + "' solo admite números y un punto decimal.";
                }
                if (puntos > 1 || digitos == 0)
                    return "'" + regla.Nombre + "' no es un número decimal válido.";
            }

            if (regla.ReglaExtra != null)
                return regla.ReglaExtra(texto);

            return null;
        }

        private sealed class ItemRegistro
        {
            public int Id;
            public string Texto = "";

            public override string ToString()
            {
                return Texto;
            }
        }

        private ComboBox? cmbMisRegistros;
        private bool cargandoSelector;
        private Action<int>? alElegirRegistro;

        protected bool IdAutomatico
        {
            get { return cmbMisRegistros != null; }
        }

        protected void ActivarIdAutomatico(string etiqueta, Action<int> alElegir)
        {
            if (cmbMisRegistros != null || txtId.Parent == null)
                return;

            alElegirRegistro = alElegir;
            lblId.Text = etiqueta;
            lblId.Visible = true;
            txtId.Visible = false;

            cmbMisRegistros = new ComboBox();
            cmbMisRegistros.Name = "cmbMisRegistros";
            cmbMisRegistros.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMisRegistros.Font = txtId.Font;
            cmbMisRegistros.Location = txtId.Location;
            cmbMisRegistros.Width = txtId.Width;
            cmbMisRegistros.DropDownWidth = 380;
            cmbMisRegistros.TabIndex = txtId.TabIndex;
            cmbMisRegistros.CausesValidation = false;
            cmbMisRegistros.SelectedIndexChanged += cmbMisRegistros_SelectedIndexChanged;

            txtId.Parent.Controls.Add(cmbMisRegistros);
            cmbMisRegistros.BringToFront();
        }

        private void cmbMisRegistros_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cargandoSelector)
                return;

            ItemRegistro? item = cmbMisRegistros?.SelectedItem as ItemRegistro;
            alElegirRegistro?.Invoke(item == null ? 0 : item.Id);
        }

        protected void CargarMisRegistros(IEnumerable<KeyValuePair<int, string>> registros, int? seleccionado)
        {
            if (cmbMisRegistros == null)
                return;

            cargandoSelector = true;
            try
            {
                cmbMisRegistros.Items.Clear();

                ItemRegistro nuevo = new ItemRegistro();
                nuevo.Id = 0;
                nuevo.Texto = "(Nuevo registro)";
                cmbMisRegistros.Items.Add(nuevo);

                ItemRegistro elegido = nuevo;
                foreach (KeyValuePair<int, string> par in registros)
                {
                    ItemRegistro item = new ItemRegistro();
                    item.Id = par.Key;
                    item.Texto = par.Value;
                    cmbMisRegistros.Items.Add(item);

                    if (seleccionado.HasValue && seleccionado.Value == par.Key)
                        elegido = item;
                }

                cmbMisRegistros.SelectedItem = elegido;
            }
            finally
            {
                cargandoSelector = false;
            }
        }

        protected void MarcarRegistro(int id)
        {
            if (cmbMisRegistros == null)
                return;

            cargandoSelector = true;
            try
            {
                foreach (object o in cmbMisRegistros.Items)
                {
                    ItemRegistro? item = o as ItemRegistro;
                    if (item != null && item.Id == id)
                    {
                        cmbMisRegistros.SelectedItem = item;
                        return;
                    }
                }

                if (cmbMisRegistros.Items.Count > 0)
                    cmbMisRegistros.SelectedIndex = 0;
            }
            finally
            {
                cargandoSelector = false;
            }
        }

        protected int NuevoIdAleatorio(Func<int, bool> yaExiste)
        {
            int id = GeneradorId.Nuevo(yaExiste);
            txtId.Text = id.ToString();
            return id;
        }

        // Genera un ID aleatorio solo si todavía no hay uno (registro nuevo).
        protected void AsegurarIdNuevo(Func<int, bool> yaExiste)
        {
            if (txtId.Text.Trim().Length == 0)
                NuevoIdAleatorio(yaExiste);
        }

        // Para Actualizar y Eliminar: exige que ya haya un registro abierto.
        protected bool ExigirRegistroAbierto()
        {
            if (txtId.Text.Trim().Length > 0 && int.TryParse(txtId.Text.Trim(), out _))
                return true;

            MessageBox.Show(IdAutomatico
                    ? "Elige primero un registro de la lista de arriba."
                    : "Primero busca el registro con «ID a buscar» o ábrelo desde Procesos › Operaciones.",
                "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cmbMisRegistros?.Focus();
            return false;
        }

        protected bool ExigirRegistroElegido(string mensaje)
        {
            if (!IdAutomatico)
                return true;

            if (txtId.Text.Trim().Length > 0 && int.TryParse(txtId.Text.Trim(), out _))
                return true;

            MessageBox.Show(mensaje, "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cmbMisRegistros?.Focus();
            return false;
        }

        protected bool ValidarFormulario()
        {
            List<string> mensajes = new List<string>();
            Control? primerConError = null;

            foreach (KeyValuePair<Control, ReglaCampo> par in reglas)
            {
                Control control = par.Key;

                if (!control.CausesValidation || !control.CanSelect)
                    continue;

                string? mensaje = ObtenerMensajeError(control);
                if (mensaje == null)
                    continue;

                mensajes.Add(mensaje);
                if (primerConError == null)
                    primerConError = control;
            }

            if (mensajes.Count == 0)
                return true;

            StringBuilder texto = new StringBuilder("Hay campos con errores. Corríjalos antes de continuar.");
            texto.AppendLine();
            foreach (string mensaje in mensajes)
            {
                texto.AppendLine();
                texto.Append("• " + mensaje);
            }

            MessageBox.Show(texto.ToString(), "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            primerConError?.Focus();
            return false;
        }

        protected bool MostrarErrorCampo(Control control, string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
            return false;
        }

        protected bool ValidarIdObligatorio()
        {
            string? mensaje = ObtenerMensajeError(txtId);

            if (mensaje != null)
            {
                MessageBox.Show(mensaje, "ID no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return false;
            }

            return true;
        }

        protected void MostrarErrorBusqueda(ErrorProvider alerta, string mensaje)
        {
            alerta.SetError(txtId, mensaje);
            MessageBox.Show(mensaje, "No se pudo buscar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtId.Focus();
        }

        private void pnlFormularioBase_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}