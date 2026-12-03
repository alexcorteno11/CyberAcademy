using System;
using System.Collections.Generic;
using CyberAcademy.Dominio.Juego;
using UnityEngine;

namespace CyberAcademy.UI
{
    public class SandboxNivel4 : MonoBehaviour
    {
        [SerializeField] private ControladorNivelBase controlador;
        private Campana campana;

        private void Start()
        {
            campana = new Campana(new List<Func<Nivel>> { CreadorDeNivel4.CrearNivel4 });
            controlador.NivelTerminado += AlTerminar;
            controlador.ReintentoSolicitado += AlReintentar;
            controlador.Iniciar(campana.NivelActual);
        }

        private void OnDestroy()
        {
            if (controlador != null)
            {
                controlador.NivelTerminado -= AlTerminar;
                controlador.ReintentoSolicitado -= AlReintentar;
            }
        }

        private void AlTerminar()
        {
            Debug.Log("Nivel 4 terminado");
            AlReintentar();
        }

        private void AlReintentar()
        {
            campana.ReiniciarNivelActual();
            controlador.Iniciar(campana.NivelActual);
        }
    }
}
