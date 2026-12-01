//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
using System;

namespace SistemaBiblioteca1
{
    public static class CatalogoPendiente
    {
        public const string TEXTO = "Sin especificar";

        public static bool EsPendiente(string? valor)
        {
            return string.Equals((valor ?? string.Empty).Trim(), TEXTO, StringComparison.OrdinalIgnoreCase);
        }
    }
}
