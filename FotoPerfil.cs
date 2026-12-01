//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
using System;
using System.IO;
using SistemaBiblioteca1.Models;

namespace SistemaBiblioteca1
{
    // Foto de perfil con aprobación. La foto nueva se guarda aparte, en ImagenesDatos/Pendientes,
    // y la foto actual del usuario sigue intacta hasta que un administrador apruebe la nueva.
    public static class FotoPerfil
    {
        private static string Prefijo(int idUsuario)
        {
            return "usuario_" + idUsuario;
        }

        private static string CarpetaPendientes()
        {
            return Path.Combine(GestorImagenes.NombreCarpeta, GestorImagenes.SubcarpetaPendientes);
        }

        // Ruta relativa de la foto que espera aprobación (cadena vacía si no hay).
        public static string RutaPendiente(Usuario usuario)
        {
            // Compatibilidad: antes la ruta pendiente se guardaba directamente en el usuario.
            if (GestorImagenes.EsPendiente(usuario.RutaImagen))
                return usuario.RutaImagen;

            string carpeta = GestorImagenes.ObtenerRutaCompleta(CarpetaPendientes());
            if (!Directory.Exists(carpeta))
                return string.Empty;

            foreach (string archivo in Directory.GetFiles(carpeta, Prefijo(usuario.Id) + ".*"))
                return Path.Combine(CarpetaPendientes(), Path.GetFileName(archivo));

            return string.Empty;
        }

        public static bool TienePendiente(Usuario usuario)
        {
            return RutaPendiente(usuario).Length > 0;
        }

        // Día y hora en que el usuario mandó la foto (para ordenarla en Operaciones).
        public static DateTime FechaSolicitud(string rutaPendiente)
        {
            try
            {
                return File.GetLastWriteTime(GestorImagenes.ObtenerRutaCompleta(rutaPendiente));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return DateTime.Now;
            }
        }

        // Guarda la foto nueva como pendiente sin tocar la foto actual. Devuelve la ruta o null si falló.
        public static string? Solicitar(int idUsuario, string rutaOrigen)
        {
            string? ruta = GestorImagenes.GuardarImagen(rutaOrigen, Prefijo(idUsuario), string.Empty, pendiente: true);
            if (ruta == null)
                return null;

            // Si había otra pendiente con distinta extensión (por ejemplo .jpg y ahora .png), se borra.
            string carpeta = GestorImagenes.ObtenerRutaCompleta(CarpetaPendientes());
            foreach (string archivo in Directory.GetFiles(carpeta, Prefijo(idUsuario) + ".*"))
            {
                string relativa = Path.Combine(CarpetaPendientes(), Path.GetFileName(archivo));
                if (!string.Equals(relativa, ruta, StringComparison.OrdinalIgnoreCase))
                    GestorImagenes.EliminarImagen(relativa);
            }

            return ruta;
        }

        // Aprueba: la pendiente pasa a ser la foto del usuario y la anterior se borra.
        // Devuelve la nueva ruta aprobada, o null si no se pudo mover el archivo.
        public static string? Aprobar(Usuario usuario, string rutaPendiente)
        {
            string anterior = usuario.RutaImagen;

            string? aprobada = GestorImagenes.AprobarPendiente(rutaPendiente);
            if (aprobada == null)
                return null;

            if (anterior.Length > 0 && !GestorImagenes.EsPendiente(anterior) &&
                !string.Equals(anterior, aprobada, StringComparison.OrdinalIgnoreCase))
                GestorImagenes.EliminarImagen(anterior);

            return aprobada;
        }

        // Rechaza: se borra la pendiente y el usuario conserva su foto actual (si tenía).
        public static void Rechazar(Usuario usuario, string rutaPendiente)
        {
            GestorImagenes.EliminarImagen(rutaPendiente);

            if (GestorImagenes.EsPendiente(usuario.RutaImagen))
                usuario.RutaImagen = string.Empty;
        }

        // El usuario quita su foto: se borran la actual y cualquier pendiente.
        public static void QuitarTodas(Usuario usuario)
        {
            string pendiente = RutaPendiente(usuario);
            if (pendiente.Length > 0)
                GestorImagenes.EliminarImagen(pendiente);

            if (usuario.RutaImagen.Length > 0 && usuario.RutaImagen != pendiente)
                GestorImagenes.EliminarImagen(usuario.RutaImagen);

            usuario.RutaImagen = string.Empty;
        }
    }
}
