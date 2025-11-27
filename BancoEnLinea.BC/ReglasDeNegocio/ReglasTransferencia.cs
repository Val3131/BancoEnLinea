using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BC.ReglasDeNegocio
{
    public static class ReglasTransferencia
    {
        public static bool CuentaActiva(Cuenta cuenta)
            => cuenta.Estado == "Activa";

        public static bool SaldoSuficiente(Cuenta cuenta, decimal monto)
            => cuenta.Saldo >= monto;

        public static bool MontoDentroLimite(decimal monto, decimal limite)
            => monto <= limite;

        public static bool TerceroConfirmado(Tercero t)
            => t != null && t.Confirmado;
    }
}
