//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
using System;
using SistemaBiblioteca1.Models;

namespace SistemaBiblioteca1
{
    public static class Sesion
    {
        public static Usuario? UsuarioActual { get; private set; }

        public static bool HaySesion
        {
            get { return UsuarioActual != null || SesionSistema.HaySesion; }
        }

        public static bool EsAdministrador
        {
            get { return SesionSistema.RolActivo == UsuariosSistema.ROL_ADMINISTRADOR; }
        }

        public static bool EsModerador
        {
            get { return SesionSistema.RolActivo == UsuariosSistema.ROL_MODERADOR; }
        }

        public static bool EsUsuario
        {
            get { return SesionSistema.RolActivo == UsuariosSistema.ROL_USUARIO; }
        }

        public static bool EsInvitado
        {
            get { return SesionSistema.RolActivo == UsuariosSistema.ROL_INVITADO; }
        }

        public static void IniciarInvitado()
        {
            UsuarioActual = null;
            SesionSistema.Iniciar("Invitado", UsuariosSistema.ROL_INVITADO);
        }

        public static void Iniciar(Usuario usuario)
        {
            if (usuario == null)
                throw new ArgumentNullException(nameof(usuario), "No hay usuario para iniciar sesión.");

            UsuarioActual = usuario;

            string rol = UsuariosSistema.ROL_USUARIO;
            if (usuario.EsAdministrador())
                rol = UsuariosSistema.ROL_ADMINISTRADOR;
            else if (usuario.EsModerador())
                rol = UsuariosSistema.ROL_MODERADOR;

            SesionSistema.Iniciar(usuario.Nombre + " " + usuario.Apellido, rol);
        }

        public static void Cerrar()
        {
            UsuarioActual = null;
            SesionSistema.Cerrar();
        }
    }
}