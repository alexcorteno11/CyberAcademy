using System;
using CyberAcademy.Dominio.Ataques;
using CyberAcademy.Dominio.Sistema;

namespace CyberAcademy.Dominio.Defensas
{
    public class Antivirus : IDefensa
    {
        public string Nombre { get; private set; }
        public int Costo { get; private set; }
        public int EscaneosRestantes { get; private set; }

        public Antivirus(int costo, int cantidadEscaneos = 2)
        {
            if (costo < 0)
            {
                throw new ArgumentException(
                    "El costo debe ser cero o mayor.", nameof(costo));
            }

            if (cantidadEscaneos < 1)
            {
                throw new ArgumentException(
                    "Debe existir al menos un escaneo.", nameof(cantidadEscaneos));
            }

            Nombre = "Antivirus";
            Costo = costo;
            EscaneosRestantes = cantidadEscaneos;
        }

        public bool PuedeBloquear(TipoAtaque tipoAtaque)
        {
            return false;
        }

        public bool PuedeEscanear(Descarga descarga)
        {
            if (descarga == null)
            {
                return false;
            }

            if (EscaneosRestantes <= 0)
            {
                return false;
            }

            if (descarga.FueEscaneada)
            {
                return false;
            }

            if (descarga.Decision != DecisionDescarga.SinDecidir)
            {
                return false;
            }

            return true;
        }
        public bool Escanear(Descarga descarga)
        {
            if (descarga == null)
            {
                throw new ArgumentNullException(nameof(descarga));
            }

            if (descarga.Decision != DecisionDescarga.SinDecidir)
            {
                throw new InvalidOperationException(
                    "Debes escanear antes de aceptar o rechazar.");
            }

            if (descarga.FueEscaneada)
            {
                return descarga.ContieneMalware;
            }

            if (EscaneosRestantes == 0)
            {
                throw new InvalidOperationException(
                    "Ya no quedan escaneos disponibles.");
            }

            descarga.RegistrarEscaneo();
            EscaneosRestantes--;

            return descarga.ContieneMalware;
        }
    }
}