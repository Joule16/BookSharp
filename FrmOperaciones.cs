//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SistemaBiblioteca1.Datos;
using SistemaBiblioteca1.Models;

namespace SistemaBiblioteca1
{
    public class FrmOperaciones : Form
    {
        private class Operacion
        {
            public DateTime Fecha;
            public string Tipo = "";
            public int IdOperacion;
            public int? IdUsuario;
            public string Usuario = "";
            public string Detalle = "";
        }

        private static readonly CultureInfo cultura = new CultureInfo("es-MX");

        private readonly Label lblTitulo = new Label();
        private readonly Label lblBuscar = new Label();
        private readonly TextBox txtBuscar = new TextBox();
        private readonly Label lblOrden = new Label();
        private readonly ComboBox cmbOrden = new ComboBox();
        private readonly BotonPersona3 btnRefrescar = new BotonPersona3();
        private readonly DataGridView dgvOperaciones = new DataGridView();
        private readonly Label lblResumen = new Label();

        public FrmOperaciones()
        {
            Text = "Operaciones";
            ClientSize = new Size(860, 480);
            Font = new Font("Segoe UI", 10F);

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.Location = new Point(16, 12);
            lblTitulo.Text = "Operaciones (doble clic en una fila para abrirla)";

            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(24, 58);
            lblBuscar.Text = "Buscar por nombre de usuario:";

            txtBuscar.Location = new Point(250, 54);
            txtBuscar.Size = new Size(230, 27);
            txtBuscar.MaxLength = 100;
            txtBuscar.TextChanged += (s, e) => CargarOperaciones();

            lblOrden.AutoSize = true;
            lblOrden.Location = new Point(500, 58);
            lblOrden.Text = "Orden:";

            cmbOrden.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrden.Items.AddRange(new object[] { "Más antiguos primero", "Más recientes primero" });
            cmbOrden.SelectedIndex = 0;
            cmbOrden.Location = new Point(560, 54);
            cmbOrden.Size = new Size(160, 27);
            cmbOrden.SelectedIndexChanged += (s, e) => CargarOperaciones();

            btnRefrescar.Location = new Point(736, 48);
            btnRefrescar.Size = new Size(100, 36);
            btnRefrescar.Text = "Refrescar";
            btnRefrescar.Click += (s, e) => CargarOperaciones();

            ConfigurarTabla();

            lblResumen.Location = new Point(24, 408);
            lblResumen.Size = new Size(812, 40);

            Controls.AddRange(new Control[]
            {
                lblTitulo, lblBuscar, txtBuscar, lblOrden, cmbOrden, btnRefrescar, dgvOperaciones, lblResumen
            });

            foreach (Control c in Controls)
                c.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            dgvOperaciones.CellDoubleClick += dgvOperaciones_CellDoubleClick;
        }

        private void dgvOperaciones_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvOperaciones.Rows[e.RowIndex];
            string tipo = Convert.ToString(fila.Cells["Tipo"].Value) ?? string.Empty;

            if (tipo.Length == 0 || !int.TryParse(Convert.ToString(fila.Cells["IdOperacion"].Value), out int id))
                return;

            if (tipo == "Portada por aprobar")
            {
                RevisarPortada(id);
                return;
            }

            if (tipo == "Foto de perfil por aprobar")
            {
                RevisarFotoPerfil(id);
                return;
            }

            if (MdiParent is FrmMaestro maestro)
                maestro.AbrirOperacion(tipo, id);
            else
                lblResumen.Text = "No se pudo abrir la operación.";
        }

        private DialogResult MostrarRevisionImagen(string textoTitulo, string rutaImagen)
        {
            using (Form dialogo = new Form())
            {
                dialogo.Text = "Revisar imagen";
                dialogo.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialogo.StartPosition = FormStartPosition.CenterParent;
                dialogo.MaximizeBox = false;
                dialogo.MinimizeBox = false;
                dialogo.ShowInTaskbar = false;
                dialogo.ClientSize = new Size(360, 470);
                dialogo.Font = new Font("Segoe UI", 9.5F);

                Label titulo = new Label { Text = textoTitulo, Location = new Point(14, 12), Size = new Size(332, 40) };
                PictureBox imagen = new PictureBox
                {
                    Location = new Point(14, 56), Size = new Size(332, 350), BorderStyle = BorderStyle.FixedSingle
                };
                GestorImagenes.CargarGuardada(imagen, rutaImagen);
                imagen.SizeMode = PictureBoxSizeMode.Zoom;

                Button aprobar = new Button { Text = "Aprobar", DialogResult = DialogResult.Yes, Location = new Point(14, 422), Size = new Size(104, 32) };
                Button rechazar = new Button { Text = "Rechazar", DialogResult = DialogResult.No, Location = new Point(128, 422), Size = new Size(104, 32) };
                Button cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(242, 422), Size = new Size(104, 32) };

                dialogo.Controls.AddRange(new Control[] { titulo, imagen, aprobar, rechazar, cancelar });
                dialogo.CancelButton = cancelar;

                DialogResult decision = dialogo.ShowDialog(this);
                imagen.Image?.Dispose();
                return decision;
            }
        }

        private string? ResolverImagen(DialogResult decision, string rutaPendiente)
        {
            if (decision == DialogResult.Yes)
                return GestorImagenes.AprobarPendiente(rutaPendiente);

            if (decision == DialogResult.No)
            {
                GestorImagenes.EliminarImagen(rutaPendiente);
                return string.Empty;
            }

            return null;
        }

        private void TerminarRevision(string mensaje)
        {
            CargarOperaciones();
            lblResumen.Text = mensaje;
        }

        private void RevisarPortada(int idLibro)
        {
            Libro? libro = new Libro().ConsultarRegistro(idLibro.ToString()) as Libro;
            if (libro == null || !GestorImagenes.EsPendiente(libro.RutaImagen))
            {
                TerminarRevision("Esa portada ya fue revisada.");
                return;
            }

            DialogResult decision = MostrarRevisionImagen(
                "Portada de «" + libro.Titulo + "» (libro #" + libro.Id + ")", libro.RutaImagen);

            try
            {
                string? resultado = ResolverImagen(decision, libro.RutaImagen);
                if (resultado == null)
                    return;

                libro.RutaImagen = resultado;
                libro.ActualizarRegistro(libro);
                TerminarRevision(resultado.Length > 0
                    ? "Portada del libro #" + libro.Id + " aprobada."
                    : "Portada del libro #" + libro.Id + " rechazada y eliminada.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "No se pudo revisar la portada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RevisarFotoPerfil(int idUsuario)
        {
            Usuario? cuenta = new Usuario().ConsultarRegistro(idUsuario.ToString()) as Usuario;
            if (cuenta == null || !GestorImagenes.EsPendiente(cuenta.RutaImagen))
            {
                TerminarRevision("Esa foto ya fue revisada.");
                return;
            }

            DialogResult decision = MostrarRevisionImagen(
                "Foto de perfil de " + (cuenta.Nombre + " " + cuenta.Apellido).Trim() + " (usuario #" + cuenta.Id + ")",
                cuenta.RutaImagen);

            try
            {
                string? resultado = ResolverImagen(decision, cuenta.RutaImagen);
                if (resultado == null)
                    return;

                cuenta.RutaImagen = resultado;
                cuenta.ActualizarRegistro(cuenta);
                TerminarRevision(resultado.Length > 0
                    ? "Foto de perfil del usuario #" + cuenta.Id + " aprobada."
                    : "Foto de perfil del usuario #" + cuenta.Id + " rechazada y eliminada.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                MessageBox.Show(ex.Message, "No se pudo revisar la foto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarOperaciones();
        }

        private void ConfigurarTabla()
        {
            dgvOperaciones.Location = new Point(24, 94);
            dgvOperaciones.Size = new Size(812, 298);
            dgvOperaciones.ReadOnly = true;
            dgvOperaciones.AllowUserToAddRows = false;
            dgvOperaciones.AllowUserToDeleteRows = false;
            dgvOperaciones.AllowUserToResizeRows = false;
            dgvOperaciones.MultiSelect = false;
            dgvOperaciones.RowHeadersVisible = false;
            dgvOperaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOperaciones.BackgroundColor = Color.FromArgb(14, 28, 64);
            dgvOperaciones.GridColor = Color.FromArgb(40, 70, 130);
            dgvOperaciones.EnableHeadersVisualStyles = false;
            dgvOperaciones.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(8, 24, 60);
            dgvOperaciones.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(0, 212, 255);
            dgvOperaciones.DefaultCellStyle.BackColor = Color.FromArgb(14, 28, 64);
            dgvOperaciones.DefaultCellStyle.ForeColor = Color.White;
            dgvOperaciones.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 170);
            dgvOperaciones.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvOperaciones.Columns.Add("Fecha", "Fecha y hora");
            dgvOperaciones.Columns.Add("Tipo", "Operación");
            dgvOperaciones.Columns.Add("IdOperacion", "ID operación");
            dgvOperaciones.Columns.Add("IdUsuario", "ID usuario");
            dgvOperaciones.Columns.Add("Usuario", "Usuario");
            dgvOperaciones.Columns.Add("Detalle", "Detalle");
            dgvOperaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private static string Normalizar(string texto)
        {
            string descompuesto = texto.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().ToLowerInvariant();
        }

        private List<Operacion> ReunirOperaciones(out string aviso)
        {
            aviso = string.Empty;

            Dictionary<int, string> libros = Libro.ObtenerTodos().ToDictionary(l => l.Id, l => l.Titulo);
            Dictionary<int, int> libroDeEjemplar = Ejemplar.ObtenerTodos().ToDictionary(ej => ej.Id, ej => ej.IdLibro);
            Dictionary<int, string> nombres = Usuario.ObtenerTodos()
                .ToDictionary(u => u.Id, u => (u.Nombre + " " + u.Apellido).Trim());

            Func<int, string> titulo = id => libros.TryGetValue(id, out string? t) ? t : "libro #" + id;
            Func<int?, string> nombre = id =>
                id.HasValue && nombres.TryGetValue(id.Value, out string? n) ? n : "Usuario #" + id;

            List<Operacion> lista = new List<Operacion>();

            foreach (Libro l in Libro.ObtenerTodos())
            {
                int? dueno = l.IdPropietario;
                bool deUsuario = dueno.HasValue && dueno.Value > 0;

                lista.Add(new Operacion
                {
                    Fecha = l.FechaRegistro, Tipo = "Libro registrado", IdOperacion = l.Id,
                    IdUsuario = deUsuario ? dueno : null,
                    Usuario = deUsuario ? nombre(dueno) : "Administración",
                    Detalle = (deUsuario ? "Registró «" : "Se agregó el libro «") + l.Titulo + "»"
                });
            }

            foreach (Usuario up in Usuario.ObtenerTodos().Where(x => GestorImagenes.EsPendiente(x.RutaImagen)))
                lista.Add(new Operacion
                {
                    Fecha = up.FechaRegistro, Tipo = "Foto de perfil por aprobar", IdOperacion = up.Id,
                    IdUsuario = up.Id, Usuario = nombre(up.Id),
                    Detalle = "Subió una foto de perfil. Falta aprobarla o rechazarla."
                });

            foreach (Libro lp in Libro.ObtenerTodos().Where(x => GestorImagenes.EsPendiente(x.RutaImagen)))
                lista.Add(new Operacion
                {
                    Fecha = lp.FechaRegistro, Tipo = "Portada por aprobar", IdOperacion = lp.Id,
                    IdUsuario = lp.IdPropietario, Usuario = nombre(lp.IdPropietario),
                    Detalle = "Subió una portada para «" + lp.Titulo + "». Falta aprobarla o rechazarla."
                });

            foreach (Editorial ed in Editorial.ObtenerTodos())
            {
                bool pendiente = CatalogoPendiente.EsPendiente(ed.PaisOrigen);
                lista.Add(new Operacion
                {
                    Fecha = ed.FechaRegistro, Tipo = pendiente ? "Editorial nueva" : "Editorial", IdOperacion = ed.Id,
                    Usuario = "Administración",
                    Detalle = pendiente
                        ? "Se agregó la editorial «" + ed.Nombre + "». Falta completar país y año de fundación."
                        : "Editorial «" + ed.Nombre + "»"
                });
            }

            foreach (Autor au in Autor.ObtenerTodos())
            {
                bool pendiente = CatalogoPendiente.EsPendiente(au.Nacionalidad);
                lista.Add(new Operacion
                {
                    Fecha = au.FechaRegistro, Tipo = pendiente ? "Autor nuevo" : "Autor", IdOperacion = au.Id,
                    Usuario = "Administración",
                    Detalle = pendiente
                        ? "Se agregó el autor «" + au.Nombre + " " + au.Apellido + "». Falta completar nacionalidad y fecha de nacimiento."
                        : "Autor «" + au.Nombre + " " + au.Apellido + "»"
                });
            }

            foreach (Categoria ca in Categoria.ObtenerTodos())
            {
                bool pendiente = CatalogoPendiente.EsPendiente(ca.Descripcion);
                lista.Add(new Operacion
                {
                    Fecha = ca.FechaRegistro, Tipo = pendiente ? "Categoría nueva" : "Categoría", IdOperacion = ca.Id,
                    Usuario = "Administración",
                    Detalle = pendiente
                        ? "Se agregó la categoría «" + ca.Nombre + "». Falta completar la descripción."
                        : "Categoría «" + ca.Nombre + "»"
                });
            }

            foreach (Ejemplar ej in Ejemplar.ObtenerTodos())
                lista.Add(new Operacion
                {
                    Fecha = ej.FechaRegistro, Tipo = "Ejemplar", IdOperacion = ej.Id, Usuario = "Administración",
                    Detalle = "Ejemplar " + ej.CodigoInventario + " de «" + titulo(ej.IdLibro) + "» · " +
                              (ej.Disponible ? "disponible" : "prestado")
                });

            foreach (Sancion sa in Sancion.ObtenerTodos())
                lista.Add(new Operacion
                {
                    Fecha = sa.FechaRegistro, Tipo = "Sanción", IdOperacion = sa.Id,
                    IdUsuario = sa.IdUsuario, Usuario = nombre(sa.IdUsuario),
                    Detalle = "Sanción por " + sa.Motivo + " · " + sa.Monto.ToString("C2", cultura)
                });

            foreach (Usuario cu in Usuario.ObtenerTodos())
                lista.Add(new Operacion
                {
                    Fecha = cu.FechaRegistro, Tipo = "Cuenta de usuario", IdOperacion = cu.Id,
                    IdUsuario = cu.Id, Usuario = nombre(cu.Id),
                    Detalle = "Cuenta " + cu.Rol + (cu.EsActivo ? "" : " (inactiva)") + " · " + cu.Email
                });

            if (Sesion.EsAdministrador)
            {
                foreach (Administrador ad in Administrador.ObtenerTodos())
                    lista.Add(new Operacion
                    {
                        Fecha = ad.FechaRegistro, Tipo = "Administrador", IdOperacion = ad.Id,
                        Usuario = (ad.Nombre + " " + ad.Apellido).Trim(),
                        Detalle = "Administrador del sistema (" + ad.UsuarioAcceso + ")"
                    });
            }

            foreach (Intercambio i in Intercambio.ObtenerTodos())
            {
                string detalle = "Solicitó «" + titulo(i.IdLibroSolicitado) + "»" +
                                 (i.IdLibroOfrecido.HasValue
                                     ? " a cambio de «" + titulo(i.IdLibroOfrecido.Value) + "»"
                                     : " como donación") +
                                 " · " + i.Estatus;

                lista.Add(new Operacion
                {
                    Fecha = i.FechaRegistro, Tipo = "Intercambio", IdOperacion = i.Id,
                    IdUsuario = i.IdUsuarioSolicitante, Usuario = nombre(i.IdUsuarioSolicitante),
                    Detalle = detalle
                });
            }

            foreach (Prestamo p in Prestamo.ObtenerTodos())
            {
                string libro = libroDeEjemplar.TryGetValue(p.IdEjemplar, out int idLibro)
                    ? titulo(idLibro)
                    : "ejemplar #" + p.IdEjemplar;

                lista.Add(new Operacion
                {
                    Fecha = p.FechaPrestamo, Tipo = "Préstamo", IdOperacion = p.Id,
                    IdUsuario = p.IdUsuario, Usuario = nombre(p.IdUsuario),
                    Detalle = "Préstamo de «" + libro + "» · " + (p.Devuelto ? "devuelto" : "vigente")
                });
            }

            if (ConexionBD.Habilitada)
            {
                try
                {
                    foreach (PedidoDoc pedido in PedidosBD.ListarEncabezados())
                    {
                        string quien = pedido.IdUsuario.HasValue && nombres.ContainsKey(pedido.IdUsuario.Value)
                            ? nombres[pedido.IdUsuario.Value]
                            : (pedido.Cliente.Length > 0 ? pedido.Cliente : "Invitado");

                        lista.Add(new Operacion
                        {
                            Fecha = pedido.Fecha, Tipo = "Compra", IdOperacion = pedido.IdPedido,
                            IdUsuario = pedido.IdUsuario, Usuario = quien,
                            Detalle = "Compra por " + pedido.Total.ToString("C2", cultura)
                        });
                    }
                }
                catch (InvalidOperationException)
                {
                    aviso = " (No se pudieron leer las compras de MariaDB.)";
                }
            }

            return lista;
        }

        private void CargarOperaciones()
        {
            string filtro = Normalizar(txtBuscar.Text.Trim());
            bool buscando = filtro.Length > 0;
            bool recientesPrimero = cmbOrden.SelectedIndex == 1;

            List<Operacion> operaciones = ReunirOperaciones(out string aviso);

            if (buscando)
            {
                operaciones = operaciones.Where(o =>
                    Normalizar(o.Usuario).Contains(filtro) ||
                    (o.IdUsuario.HasValue && o.IdUsuario.Value.ToString() == filtro) ||
                    o.IdOperacion.ToString() == filtro).ToList();
            }

            operaciones = recientesPrimero
                ? operaciones.OrderByDescending(o => o.Fecha).ToList()
                : operaciones.OrderBy(o => o.Fecha).ToList();

            dgvOperaciones.Rows.Clear();

            if (buscando)
            {
                foreach (Operacion o in operaciones)
                    AgregarFila(o);
            }
            else
            {
                foreach (IGrouping<DateTime, Operacion> dia in operaciones.GroupBy(o => o.Fecha.Date))
                {
                    AgregarEncabezadoDia(dia.Key, dia.Count());
                    foreach (Operacion o in dia)
                        AgregarFila(o);
                }
            }

            AyudaTablas.Ajustar(dgvOperaciones);

            if (operaciones.Count == 0)
            {
                lblResumen.Text = (buscando ? "No hay operaciones para «" + txtBuscar.Text.Trim() + "»." : "Todavía no hay operaciones registradas.") + aviso;
                return;
            }

            int usuarios = operaciones.Select(o => o.Usuario).Distinct().Count();
            lblResumen.Text = operaciones.Count + " operación(es) de " + usuarios + " usuario(s)" +
                              (buscando ? " que coinciden con «" + txtBuscar.Text.Trim() + "»."
                                        : ", agrupadas por día.") + aviso;
        }

        private void AgregarFila(Operacion o)
        {
            dgvOperaciones.Rows.Add(o.Fecha.ToString("dd/MM/yyyy HH:mm", cultura), o.Tipo, o.IdOperacion,
                                    o.IdUsuario.HasValue ? o.IdUsuario.Value.ToString() : "—",
                                    o.Usuario, o.Detalle);
        }

        private void AgregarEncabezadoDia(DateTime dia, int cantidad)
        {
            string texto = dia.ToString("dddd dd/MM/yyyy", cultura);
            texto = char.ToUpper(texto[0], cultura) + texto.Substring(1);

            int indice = dgvOperaciones.Rows.Add(texto, "", "", "", "", cantidad + " operación(es)");
            DataGridViewRow fila = dgvOperaciones.Rows[indice];

            Color fondo = Color.FromArgb(8, 60, 110);
            fila.DefaultCellStyle.BackColor = fondo;
            fila.DefaultCellStyle.SelectionBackColor = fondo;
            fila.DefaultCellStyle.ForeColor = Color.FromArgb(0, 212, 255);
            fila.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 212, 255);
            fila.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }
    }
}
