using CyberAcademy.Dominio.Ataques;
using CyberAcademy.Dominio.Defensas;
using CyberAcademy.Dominio.Juego;
using UnityEngine;

namespace CyberAcademy.UI
{
    public class PruebaNivel3 : MonoBehaviour
    {
        private void Start()
        {
            Nivel nivel = CreadorDeNivel3.CrearNivel3();

            Malware ataque = (Malware)nivel.AtaqueNivel;

            Antivirus antivirus = (Antivirus)nivel.ObtenerDefensasActivas()[0];

            ataque.ObtenerDescargas()[0].Aceptar();

            // Escaneamos la factura antes de aceptarla.
            antivirus.Escanear(ataque.ObtenerDescargas()[1]);
            ataque.ObtenerDescargas()[1].Aceptar();

            ataque.ObtenerDescargas()[2].Rechazar();
            ataque.ObtenerDescargas()[3].Aceptar();

            if (ataque.TodasRevisadas())
            {
                nivel.EjecutarAtaque();

                Debug.Log(nivel.ResultadoFinal.Mensaje);
                Debug.Log("Vida del sistema: " +
                    nivel.Sistema.CalcularVidaSistema());
                Debug.Log("Reputación: " +
                    nivel.Sistema.Reputacion);

                if (nivel.Superado())
                {
                    Debug.Log("El nivel fue superado.");
                }
                else
                {
                    Debug.Log("El nivel no fue superado.");
                }
            }
            else
            {
                Debug.Log("Faltan descargas por revisar.");
            }
        }
    }
}