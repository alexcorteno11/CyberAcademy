using CyberAcademy.Dominio.Ataques;
using CyberAcademy.Dominio.Defensas;
using CyberAcademy.Dominio.Juego;
using CyberAcademy.Dominio.Sistema;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyberAcademy.UI
{
    public class ControladorNivel3 : ControladorNivelBase
    {
        [SerializeField] private GameObject panelDescarga;
        [SerializeField] private TMP_Text nombreTexto;
        [SerializeField] private TMP_Text fuenteTexto;
        [SerializeField] private TMP_Text pistaTexto;
        [SerializeField] private TMP_Text progresoTexto;
        [SerializeField] private TMP_Text escaneoTexto;

        [SerializeField] private Button botonAceptar;
        [SerializeField] private Button botonRechazar;
        [SerializeField] private Button botonEscanear;

        [SerializeField] private PanelResultadosUI panelResultados;
        [SerializeField] private Button botonTerminarNivel;
        [SerializeField] private Button botonReintentarNivel;

        private Nivel nivel;
        private Malware ataque;
        private Antivirus antivirus;
        private int indiceActual;

        public override void Iniciar(Nivel nivelRecibido)
        {
            if (panelDescarga == null || nombreTexto == null ||
                fuenteTexto == null || pistaTexto == null ||
                progresoTexto == null || escaneoTexto == null ||
                botonAceptar == null || botonRechazar == null ||
                botonEscanear == null || panelResultados == null ||
                botonTerminarNivel == null || botonReintentarNivel == null)
            {
                Debug.LogError(
                    "Falta asignar un campo del ControladorNivel3 en el Inspector.");
                return;
            }

            if (nivelRecibido == null)
            {
                Debug.LogError("No se recibió el nivel 3.");
                return;
            }

            nivel = nivelRecibido;
            ataque = nivel.AtaqueNivel as Malware;

            if (ataque == null)
            {
                Debug.LogError("El nivel recibido necesita un ataque Malware.");
                return;
            }

            antivirus = null;

            foreach (IDefensa defensa in nivel.ObtenerDefensasActivas())
            {
                if (defensa is Antivirus)
                {
                    antivirus = (Antivirus)defensa;
                    break;
                }
            }

            indiceActual = 0;

            panelDescarga.SetActive(true);
            panelResultados.gameObject.SetActive(false);
            botonTerminarNivel.gameObject.SetActive(false);
            botonReintentarNivel.gameObject.SetActive(false);

            botonAceptar.interactable = true;
            botonRechazar.interactable = true;
            botonEscanear.interactable = false;

            botonAceptar.onClick.RemoveAllListeners();
            botonRechazar.onClick.RemoveAllListeners();
            botonEscanear.onClick.RemoveAllListeners();
            botonTerminarNivel.onClick.RemoveAllListeners();
            botonReintentarNivel.onClick.RemoveAllListeners();

            botonAceptar.onClick.AddListener(AceptarActual);
            botonRechazar.onClick.AddListener(RechazarActual);
            botonEscanear.onClick.AddListener(EscanearActual);
            botonTerminarNivel.onClick.AddListener(Terminar);
            botonReintentarNivel.onClick.AddListener(Reintentar);

            MostrarSiguiente();
        }

        private void ActualizarProgreso()
        {
            progresoTexto.text =
                "Descarga " + (indiceActual + 1) +
                " de " + ataque.ObtenerDescargas().Count;

            if (antivirus != null)
            {
                progresoTexto.text +=
                    " | Escaneos restantes: " + antivirus.EscaneosRestantes;
            }
        }

        private void MostrarSiguiente()
        {
            if (indiceActual < ataque.ObtenerDescargas().Count)
            {
                Descarga descarga = ataque.ObtenerDescargas()[indiceActual];

                nombreTexto.text = descarga.Nombre;
                fuenteTexto.text = "Fuente: " + descarga.Fuente;
                pistaTexto.text = descarga.Pista;

                ActualizarProgreso();

                botonEscanear.interactable = false;

                if (antivirus == null)
                {
                    escaneoTexto.text = "No hay un antivirus disponible.";
                }
                else if (descarga.FueEscaneada)
                {
                    MostrarResultadoEscaneo(descarga.ContieneMalware);
                }
                else if (antivirus.EscaneosRestantes == 0)
                {
                    escaneoTexto.text =
                        "Ya no quedan escaneos. Revisa la fuente " +
                        "y las pistas antes de decidir.";
                }
                else
                {
                    escaneoTexto.text =
                        "Esta descarga está pendiente de escaneo. " +
                        "Cada escaneo consume un uso.";

                    botonEscanear.interactable =
                        antivirus.PuedeEscanear(descarga);
                }
            }
            else
            {
                MostrarResultado();
            }
        }

        private void AceptarActual()
        {
            if (nivel == null)
            {
                return;
            }

            if (nivel.Fase == FaseNivel.Preparacion &&
                indiceActual < ataque.ObtenerDescargas().Count)
            {
                Descarga descarga = ataque.ObtenerDescargas()[indiceActual];

                descarga.Aceptar();
                indiceActual++;

                MostrarSiguiente();
            }
        }

        private void RechazarActual()
        {
            if (nivel == null)
            {
                return;
            }

            if (nivel.Fase == FaseNivel.Preparacion &&
                indiceActual < ataque.ObtenerDescargas().Count)
            {
                Descarga descarga = ataque.ObtenerDescargas()[indiceActual];

                descarga.Rechazar();
                indiceActual++;

                MostrarSiguiente();
            }
        }

        private void EscanearActual()
        {
            if (nivel == null)
            {
                return;
            }

            if (nivel.Fase != FaseNivel.Preparacion ||
                antivirus == null ||
                indiceActual >= ataque.ObtenerDescargas().Count)
            {
                return;
            }

            Descarga descarga = ataque.ObtenerDescargas()[indiceActual];

            if (!antivirus.PuedeEscanear(descarga))
            {
                botonEscanear.interactable = false;
                return;
            }

            bool contieneMalware = antivirus.Escanear(descarga);

            MostrarResultadoEscaneo(contieneMalware);
            ActualizarProgreso();

            botonEscanear.interactable = false;
        }

        private void MostrarResultadoEscaneo(bool contieneMalware)
        {
            if (contieneMalware)
            {
                escaneoTexto.text =
                    "Amenaza detectada. En esta simulación, " +
                    "el antivirus neutralizó la descarga.";
            }
            else
            {
                escaneoTexto.text =
                    "El escaneo no detectó malware en esta descarga.";
            }
        }

        private void MostrarResultado()
        {
            if (nivel.Fase != FaseNivel.Preparacion)
            {
                return;
            }

            if (!ataque.TodasRevisadas())
            {
                escaneoTexto.text = "Faltan descargas por revisar.";
                return;
            }

            nivel.EjecutarAtaque();

            botonAceptar.interactable = false;
            botonRechazar.interactable = false;
            botonEscanear.interactable = false;

            panelDescarga.SetActive(false);
            panelResultados.Mostrar(nivel);

            if (nivel.Superado())
            {
                botonTerminarNivel.gameObject.SetActive(true);
                botonReintentarNivel.gameObject.SetActive(false);
            }
            else
            {
                botonTerminarNivel.gameObject.SetActive(false);
                botonReintentarNivel.gameObject.SetActive(true);
            }
        }

        private void Terminar()
        {
            if (nivel != null && nivel.Superado())
            {
                NotificarNivelTerminado();
            }
        }

        private void Reintentar()
        {
            if (nivel != null &&
                nivel.Fase == FaseNivel.Resultado &&
                !nivel.Superado())
            {
                NotificarReintento();
            }
        }

        private void OnDestroy()
        {
            if (botonAceptar != null)
            {
                botonAceptar.onClick.RemoveListener(AceptarActual);
            }

            if (botonRechazar != null)
            {
                botonRechazar.onClick.RemoveListener(RechazarActual);
            }

            if (botonEscanear != null)
            {
                botonEscanear.onClick.RemoveListener(EscanearActual);
            }

            if (botonTerminarNivel != null)
            {
                botonTerminarNivel.onClick.RemoveListener(Terminar);
            }

            if (botonReintentarNivel != null)
            {
                botonReintentarNivel.onClick.RemoveListener(Reintentar);
            }
        }
    }
}