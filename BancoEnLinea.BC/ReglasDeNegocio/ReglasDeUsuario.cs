using System.Text.RegularExpressions;

namespace BancoEnLinea.BC.ReglasDeNegocio
{
    public static class ReglasDeUsuario
    {

        private static readonly Regex TieneMayuscula = new Regex("[A-Z]");
        private static readonly Regex TieneNumero = new Regex("\\d");
        private static readonly Regex TieneSimbolo = new Regex("[^A-Za-z0-9]");


        public static bool ContrasenaEsValida(string contrasena)
        {
            if (string.IsNullOrWhiteSpace(contrasena))
            {
                return false;
            }

            return contrasena.Length >= 8
                && TieneMayuscula.IsMatch(contrasena)
                && TieneNumero.IsMatch(contrasena)
                && TieneSimbolo.IsMatch(contrasena);
        }
    }
}