//   Equipo 2
//   NUÑEZ Martinez Marco Antonio
//   SUÑIGA Maciel Joule Alexander
//   VILLA Olivares Ariel
// =============================
using System;
using System.Security.Cryptography;

namespace SistemaBiblioteca1
{
    public static class GeneradorId
    {
        private const int MINIMO = 10000000;
        private const int MAXIMO = 99999999;
        private const int INTENTOS_MAXIMOS = 1000;

        public static int Nuevo(Func<int, bool> yaExiste)
        {
            if (yaExiste == null)
                throw new ArgumentNullException(nameof(yaExiste));

            for (int intento = 0; intento < INTENTOS_MAXIMOS; intento++)
            {
                int candidato = RandomNumberGenerator.GetInt32(MINIMO, MAXIMO + 1);
                if (!yaExiste(candidato))
                    return candidato;
            }

            throw new InvalidOperationException("No se pudo generar un ID libre. Intenta de nuevo.");
        }
    }
}
