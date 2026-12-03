using CyberAcademy.Dominio.Juego;
using UnityEngine;

namespace CyberAcademy.UI
{
    public class SandboxNivel3 : MonoBehaviour
    {
        [SerializeField] private ControladorNivelBase controlador;

        private void Start()
        {
            if (controlador == null)
            {
                Debug.LogError(
                    "Asigna el controlador del nivel 3 en el Inspector.");
                return;
            }

            controlador.NivelTerminado += AlTerminar;
            controlador.ReintentoSolicitado += AlReintentar;

            IniciarPartida();
        }

        private void IniciarPartida()
        {
            Nivel nivel = CreadorDeNivel3.CrearNivel3();
            controlador.Iniciar(nivel);
        }

        private void AlReintentar()
        {
            IniciarPartida();
        }

        private void AlTerminar()
        {
            Debug.Log(
                "Nivel terminado. Se inicia otra partida para seguir probando.");

            IniciarPartida();
        }

        private void OnDestroy()
        {
            if (controlador != null)
            {
                controlador.NivelTerminado -= AlTerminar;
                controlador.ReintentoSolicitado -= AlReintentar;
            }
        }
    }
}