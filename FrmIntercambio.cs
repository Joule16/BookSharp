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
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SistemaBiblioteca1.Models;

namespace SistemaBiblioteca1
{
    public partial class FrmIntercambio : FrmBase, IPanelCRUD
    {
        private sealed class NotaConclusion : Control
        {
            public NotaConclusion()
            {
                SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
                BackColor = Color.Transparent;
                TabStop = false;
            }

            protected override void OnTextChanged(EventArgs e)
            {
                base.OnTextChanged(e);
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
        }

        private readonly ErrorProvider alertaSelector = new ErrorProvider();
        private readonly NotaConclusion lblNotaConclusion = new NotaConclusion();

        public FrmIntercambio()
        {
            InitializeComponent();
            txtIdLibroOfrecidoIntercambio.MaxLength = LimitesCampos.Id;

            ConfigurarCampoEntero(txtIdUsuarioIntercambio, "ID solicitante");
            ConfigurarCampoEntero(txtIdLibroSolicitadoIntercambio, "ID libro solicitado");
            txtIdUsuarioIntercambio.MaxLength = LONGITUD_MAXIMA_ID;
            txtIdLibroSolicitadoIntercambio.MaxLength = LONGITUD_MAXIMA_ID;
            ConfigurarCampoLista(cmbEstatusIntercambio, "Estatus");

            txtIdLibroOfrecidoIntercambio.KeyPress += SoloDigitos_KeyPress;

            chkDonacionIntercambio.CheckedChanged += chkDonacionIntercambio_CheckedChanged;
            cmbEstatusIntercambio.SelectedIndexChanged += cmbEstatusIntercambio_SelectedIndexChanged;

            cmbEstatusIntercambio.SelectedIndex = (int)EstatusIntercambio.Pendiente;
            dtpFechaConclusionIntercambio.Checked = false;

            FijarSolicitanteInvitado();
            ConfigurarModoUsuario();
            ConfigurarConclusion();
        }

        private void ConfigurarConclusion()
        {
            dtpFechaConclusionIntercambio.Enabled = false;

            lblNotaConclusion.Location = lblFechaConclusionIntercambio.Location;
            lblNotaConclusion.Size = new Size(190, 60);
            lblNotaConclusion.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblNotaConclusion.ForeColor = Color.FromArgb(0, 212, 255);
            lblNotaConclusion.Text = Sesion.EsUsuario
                ? "Un administrador dará por concluido el intercambio."
                : "Cambia el estatus a «Concluido» para registrar la fecha de conclusión.";
            lblNotaConclusion.Visible = false;

            if (lblFechaConclusionIntercambio.Parent != null)
            {
                lblFechaConclusionIntercambio.Parent.Controls.Add(lblNotaConclusion);
                lblNotaConclusion.BringToFront();
            }

            txtId.TextChanged += (s, e) => ActualizarVistaConclusion();
            ActualizarVistaConclusion();
        }

        private void ActualizarVistaConclusion()
        {
            bool concluido = cmbEstatusIntercambio.SelectedIndex == (int)EstatusIntercambio.Concluido;
            bool registroListo = txtId.Text.Trim().Length > 0;

            lblFechaConclusionIntercambio.Visible = concluido;
            dtpFechaConclusionIntercambio.Visible = concluido;
            lblNotaConclusion.Visible = !concluido && registroListo;
        }

        private void ConfigurarModoUsuario()
        {
            if (!Sesion.EsUsuario)
                return;

            ActivarIdAutomatico("Mis intercambios:", CargarIntercambioElegido);

            lblIdUsuarioIntercambio.Visible = false;
            txtIdUsuarioIntercambio.Visible = false;
            dtpFechaConclusionIntercambio.Enabled = false;

            RefrescarMisIntercambios(null);
        }

        private void CargarIntercambioElegido(int id)
        {
            if (id == 0)
            {
                LimpiarControles();
                return;
            }

            EjecutarBuscar(id.ToString(), alertaSelector);
        }

        private void RefrescarMisIntercambios(int? seleccionado)
        {
            if (!IdAutomatico)
                return;

            int yo = Sesion.UsuarioActual?.Id ?? -1;

            List<KeyValuePair<int, string>> lista = new List<KeyValuePair<int, string>>();
            foreach (Intercambio i in Intercambio.ObtenerTodos()
                         .Where(x => x.IdUsuarioSolicitante == yo)
                         .OrderByDescending(x => x.FechaSolicitud))
            {
                Libro? libro = new Libro().ConsultarRegistro(i.IdLibroSolicitado.ToString()) as Libro;
                string titulo = libro != null ? libro.Titulo : "libro solicitado";
                lista.Add(new KeyValuePair<int, string>(i.Id,
                    i.FechaSolicitud.ToString("dd/MM/yyyy") + " · " + titulo + " · " + i.Estatus));
            }

            CargarMisRegistros(lista, seleccionado);
        }

        public void EjecutarGuardar()
        {
            if (!ValidarReglasInvitado())
                return;

            AsegurarIdNuevo(candidatoId => Intercambio.ObtenerTodos().Any(reg => reg.Id == candidatoId));

            if (!ValidarFormulario())
                return;

            if (!ValidarLibroOfrecido())
                return;

            try
            {
                Intercambio intercambio = CrearIntercambioDesdeControles();

                bool generaPrestamo = Intercambio.EstatusGeneraPrestamo(intercambio.Estatus);
                if (generaPrestamo)
                    Intercambio.ExigirEjemplarLibre(intercambio.IdLibroSolicitado);

                intercambio.InsertarRegistro(intercambio);
                Prestamo? nuevo = generaPrestamo ? Intercambio.GenerarPrestamo(intercambio) : null;

                MessageBox.Show("Intercambio guardado correctamente." + TextoPrestamoGenerado(nuevo, intercambio),
                                "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarControles();
                RefrescarMisIntercambios(null);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException)
            {
                MessageBox.Show(ex.Message, "No se pudo guardar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void EjecutarBuscar(string id, ErrorProvider alerta)
        {
            alerta.SetError(txtId, string.Empty);

            try
            {
                Intercambio? intercambio = new Intercambio().ConsultarRegistro(id) as Intercambio;

                if (intercambio == null)
                {
                    MostrarErrorBusqueda(alerta, "No existe un intercambio con ese id.");
                    return;
                }

                if (Sesion.EsUsuario && intercambio.IdUsuarioSolicitante != (Sesion.UsuarioActual?.Id ?? -1))
                {
                    MostrarErrorBusqueda(alerta, "Solo puedes consultar tus propios intercambios.");
                    return;
                }

                txtId.Text = intercambio.Id.ToString();
                txtIdUsuarioIntercambio.Text = intercambio.IdUsuarioSolicitante.ToString();
                txtIdLibroSolicitadoIntercambio.Text = intercambio.IdLibroSolicitado.ToString();

                chkDonacionIntercambio.Checked = intercambio.EsDonacion;
                txtIdLibroOfrecidoIntercambio.Text = intercambio.IdLibroOfrecido.HasValue
                    ? intercambio.IdLibroOfrecido.Value.ToString()
                    : string.Empty;

                dtpFechaSolicitudIntercambio.Value = intercambio.FechaSolicitud.Date;
                cmbEstatusIntercambio.SelectedIndex = (int)intercambio.Estatus;

                if (intercambio.FechaConclusion.HasValue)
                {
                    dtpFechaConclusionIntercambio.Value = intercambio.FechaConclusion.Value.Date;
                    dtpFechaConclusionIntercambio.Checked = true;
                }
                else
                {
                    dtpFechaConclusionIntercambio.Checked = false;
                }

                txtPuntoEncuentroIntercambio.Text = intercambio.PuntoEncuentro;
                MarcarRegistro(intercambio.Id);
                BloquearSalvoEstatus(true);
            }
            catch (ArgumentException ex)
            {
                MostrarErrorBusqueda(alerta, ex.Message);
            }
        }

        public void EjecutarActualizar()
        {
            if (!ExigirRegistroAbierto())
                return;

            if (!ValidarFormulario())
                return;

            if (!ValidarLibroOfrecido())
                return;

            try
            {
                Intercambio intercambio = CrearIntercambioDesdeControles();

                Intercambio? existente = new Intercambio().ConsultarRegistro(txtId.Text) as Intercambio;

                if (Sesion.EsUsuario &&
                    (existente == null || existente.IdUsuarioSolicitante != (Sesion.UsuarioActual?.Id ?? -1)))
                    throw new InvalidOperationException("Solo puedes actualizar tus propios intercambios.");

                if (existente != null)
                    intercambio.FechaRegistro = existente.FechaRegistro;

                bool generaPrestamo = Intercambio.EstatusGeneraPrestamo(intercambio.Estatus) &&
                                      (existente == null || !Intercambio.EstatusGeneraPrestamo(existente.Estatus));
                if (generaPrestamo)
                    Intercambio.ExigirEjemplarLibre(intercambio.IdLibroSolicitado);

                intercambio.ActualizarRegistro(intercambio);
                Prestamo? nuevo = generaPrestamo ? Intercambio.GenerarPrestamo(intercambio) : null;

                MessageBox.Show("Intercambio actualizado correctamente." + TextoPrestamoGenerado(nuevo, intercambio),
                                "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarMisIntercambios(intercambio.Id);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is FormatException)
            {
                MessageBox.Show(ex.Message, "No se pudo actualizar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void EjecutarEliminar(StatusStrip barraEstado)
        {
            if (!ExigirRegistroAbierto())
                return;

            if (!ValidarIdObligatorio())
            {
                MostrarEstado(barraEstado, "Escribe o busca el ID del registro que deseas eliminar.");
                return;
            }

            try
            {
                new Intercambio().EliminarRegistro(txtId.Text);
                LimpiarControles();
                MostrarEstado(barraEstado, "Intercambio eliminado correctamente.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "No se pudo eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MostrarEstado(barraEstado, ex.Message);
            }
        }

        private Intercambio CrearIntercambioDesdeControles()
        {
            int id = LeerEntero(txtId, "El id");
            int idSolicitante = LeerEntero(txtIdUsuarioIntercambio, "El ID solicitante");
            int idSolicitado = LeerEntero(txtIdLibroSolicitadoIntercambio, "El ID del libro solicitado");

            int? idOfrecido = null;
            if (!chkDonacionIntercambio.Checked)
                idOfrecido = LeerEntero(txtIdLibroOfrecidoIntercambio, "El ID del libro ofrecido");

            EstatusIntercambio estatus = (EstatusIntercambio)cmbEstatusIntercambio.SelectedIndex;

            DateTime? fechaConclusion = null;
            if (estatus == EstatusIntercambio.Concluido && dtpFechaConclusionIntercambio.Checked)
                fechaConclusion = dtpFechaConclusionIntercambio.Value.Date;

            return new Intercambio(id, idSolicitante, idSolicitado, idOfrecido,
                                   dtpFechaSolicitudIntercambio.Value.Date,
                                   estatus,
                                   fechaConclusion,
                                   txtPuntoEncuentroIntercambio.Text);
        }

        private static string TextoPrestamoGenerado(Prestamo? prestamo, Intercambio intercambio)
        {
            if (prestamo == null)
                return string.Empty;

            return "\n\nEl libro #" + intercambio.IdLibroSolicitado + " ya aparece en «Mis préstamos» del usuario #" +
                   intercambio.IdUsuarioSolicitante + " (fecha límite: " +
                   prestamo.FechaLimite.ToString("dd/MM/yyyy") + ").";
        }

        private void FijarSolicitanteInvitado()
        {
            if (!Sesion.EsUsuario || Sesion.UsuarioActual == null)
                return;

            txtIdUsuarioIntercambio.Text = Sesion.UsuarioActual.Id.ToString();
            txtIdUsuarioIntercambio.ReadOnly = true;

            cmbEstatusIntercambio.SelectedIndex = (int)EstatusIntercambio.Pendiente;
            cmbEstatusIntercambio.Enabled = false;
        }

        private bool ValidarReglasInvitado()
        {
            if (!Sesion.EsUsuario)
                return true;

            Usuario? yo = Sesion.UsuarioActual;
            if (yo == null)
            {
                MessageBox.Show("Tu sesión de demostración no tiene una cuenta registrada.\n" +
                                "Entra con una cuenta creada en «Regístrate» para pedir intercambios.",
                                "Intercambio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!Libro.ObtenerTodos().Any(l => l.IdPropietario == yo.Id && l.EsActivo))
            {
                MessageBox.Show("Para pedir un intercambio primero debes tener al menos un libro registrado.\n\n" +
                                "Regístralo en el módulo Libro y vuelve a intentarlo.",
                                "Registra un libro primero", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            txtIdUsuarioIntercambio.Text = yo.Id.ToString();
            cmbEstatusIntercambio.SelectedIndex = (int)EstatusIntercambio.Pendiente;

            if (!chkDonacionIntercambio.Checked &&
                int.TryParse(txtIdLibroOfrecidoIntercambio.Text.Trim(), out int idOfrecido))
            {
                Libro? ofrecido = new Libro().ConsultarRegistro(idOfrecido.ToString()) as Libro;
                if (ofrecido == null || ofrecido.IdPropietario != yo.Id)
                    return MostrarErrorCampo(txtIdLibroOfrecidoIntercambio,
                        "El libro que ofreces debe ser uno de los que registraste tú.");
            }

            if (int.TryParse(txtIdLibroSolicitadoIntercambio.Text.Trim(), out int idSolicitado))
            {
                Libro? solicitado = new Libro().ConsultarRegistro(idSolicitado.ToString()) as Libro;
                if (solicitado != null && solicitado.IdPropietario == yo.Id)
                    return MostrarErrorCampo(txtIdLibroSolicitadoIntercambio,
                        "No puedes solicitar un libro que ya es tuyo.");
            }

            return true;
        }

        private static int LeerEntero(TextBox txt, string nombre)
        {
            if (!int.TryParse(txt.Text.Trim(), out int valor))
                throw new FormatException(nombre + " debe ser un número entero.");
            return valor;
        }

        private bool ValidarLibroOfrecido()
        {
            if (chkDonacionIntercambio.Checked)
            {
                return true;
            }

            string texto = txtIdLibroOfrecidoIntercambio.Text.Trim();
            string? mensaje = null;

            if (texto.Length == 0)
                mensaje = "Escribe el ID del libro ofrecido o marca la casilla de donación.";
            else if (!int.TryParse(texto, out int idOfrecido) || idOfrecido <= 0)
                mensaje = "El ID del libro ofrecido debe ser un número entero mayor que cero.";

            if (mensaje != null)
                return MostrarErrorCampo(txtIdLibroOfrecidoIntercambio, mensaje);

            return true;
        }

        private void chkDonacionIntercambio_CheckedChanged(object? sender, EventArgs e)
        {
            bool esDonacion = chkDonacionIntercambio.Checked;

            txtIdLibroOfrecidoIntercambio.Enabled = !esDonacion;

            if (esDonacion)
            {
                txtIdLibroOfrecidoIntercambio.Clear();
            }
        }

        private void cmbEstatusIntercambio_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool concluido = cmbEstatusIntercambio.SelectedIndex == (int)EstatusIntercambio.Concluido;

            dtpFechaConclusionIntercambio.Checked = concluido;
            if (concluido)
                dtpFechaConclusionIntercambio.Value = DateTime.Today;

            ActualizarVistaConclusion();
        }

        private void SoloDigitos_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                System.Media.SystemSounds.Beep.Play();
            }
        }

        private void LimpiarControles()
        {
            txtId.Clear();
            MarcarRegistro(0);
            txtIdUsuarioIntercambio.Clear();
            FijarSolicitanteInvitado();
            txtIdLibroSolicitadoIntercambio.Clear();
            chkDonacionIntercambio.Checked = false;
            txtIdLibroOfrecidoIntercambio.Clear();
            dtpFechaSolicitudIntercambio.Value = DateTime.Today;
            cmbEstatusIntercambio.SelectedIndex = (int)EstatusIntercambio.Pendiente;
            dtpFechaConclusionIntercambio.Checked = false;
            txtPuntoEncuentroIntercambio.Clear();
            ActualizarVistaConclusion();
            BloquearSalvoEstatus(false);
        }

        private void BloquearSalvoEstatus(bool bloquear)
        {
            if (Sesion.EsUsuario)
                return;

            txtId.Enabled = !bloquear;
            txtIdUsuarioIntercambio.Enabled = !bloquear;
            txtIdLibroSolicitadoIntercambio.Enabled = !bloquear;
            chkDonacionIntercambio.Enabled = !bloquear;
            txtIdLibroOfrecidoIntercambio.Enabled = !bloquear && !chkDonacionIntercambio.Checked;
            dtpFechaSolicitudIntercambio.Enabled = !bloquear;
            txtPuntoEncuentroIntercambio.Enabled = !bloquear;
        }

        private void MostrarEstado(StatusStrip barraEstado, string mensaje)
        {
            if (barraEstado.Items.Count > 0)
                barraEstado.Items[0].Text = mensaje;
        }
    }
}