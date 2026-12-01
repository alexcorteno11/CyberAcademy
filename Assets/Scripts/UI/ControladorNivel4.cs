using System.Collections.Generic;
using CyberAcademy.Dominio.Ataques;
using CyberAcademy.Dominio.Juego;
using CyberAcademy.Dominio.Sistema;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyberAcademy.UI
{
    public class ControladorNivel4 : ControladorNivelBase
    {
        [SerializeField] private GameObject panelJuego;
        [SerializeField] private Transform contenedorFilas;
        [SerializeField] private FilaArchivoUI prefabFila;
        [SerializeField] private TMP_Text textoTurno;
        [SerializeField] private TMP_Text textoPuntos;
        [SerializeField] private TMP_Text textoAviso;
        [SerializeField] private Button botonIniciarAtaque;
        [SerializeField] private Button botonTerminarTurno;
        [SerializeField] private PanelResultadosUI panelResultados;
        [SerializeField] private Button botonTerminarNivel;
        [SerializeField] private Button botonReintentarNivel;

        private readonly List<FilaArchivoUI> filas = new List<FilaArchivoUI>();
        private Nivel nivel;

        public override void Iniciar(Nivel nivelRecibido)
        {
            nivel = nivelRecibido;

            panelResultados.gameObject.SetActive(false);
            botonTerminarNivel.gameObject.SetActive(false);
            botonReintentarNivel.gameObject.SetActive(false);
            panelJuego.SetActive(true);

            botonIniciarAtaque.onClick.RemoveAllListeners();
            botonTerminarTurno.onClick.RemoveAllListeners();
            botonTerminarNivel.onClick.RemoveAllListeners();
            botonReintentarNivel.onClick.RemoveAllListeners();

            botonIniciarAtaque.onClick.AddListener(IniciarAtaque);
            botonTerminarTurno.onClick.AddListener(TerminarTurno);
            botonTerminarNivel.onClick.AddListener(() => NotificarNivelTerminado());
            botonReintentarNivel.onClick.AddListener(() => NotificarReintento());

            CrearFilas();

            textoAviso.text = "Preparación: respalda los archivos que más le importan a la empresa. Cuando estés listo, inicia el ataque.";
            Refrescar();
        }

        private void CrearFilas()
        {
            for (int i = contenedorFilas.childCount - 1; i >= 0; i--)
            {
                Destroy(contenedorFilas.GetChild(i).gameObject);
            }
            filas.Clear();

            foreach (Archivo archivo in nivel.Sistema.ObtenerArchivos())
            {
                FilaArchivoUI fila = Instantiate(prefabFila, contenedorFilas);
                fila.Configurar(archivo, AlRespaldar, AlRestaurar);
                filas.Add(fila);
            }
        }

        private void AlRespaldar(Archivo archivo)
        {
            if (!nivel.Respaldar(archivo))
            {
                textoAviso.text = $"No se pudo respaldar {archivo.Nombre}: debe estar sano, no tener respaldo y debes tener {nivel.Acciones.CostoRespaldo} punto(s).";
            }
            Refrescar();
        }

        private void AlRestaurar(Archivo archivo)
        {
            if (!nivel.Restaurar(archivo))
            {
                textoAviso.text = $"No se pudo restaurar {archivo.Nombre}: debe estar cifrado, tener respaldo y debes tener {nivel.Acciones.CostoRestauracion} puntos.";
            }
            Refrescar();
        }

        private void IniciarAtaque()
        {
            nivel.IniciarAtaquePorTurnos();
            TerminarTurno();
        }

        private void TerminarTurno()
        {
            ResultadoAtaque resultado = nivel.AvanzarTurno();

            if (nivel.Fase == FaseNivel.Resultado)
            {
                MostrarResultado();
                return;
            }

            textoAviso.text = resultado.Mensaje + " Restaura los archivos cifrados que tengan respaldo.";
            Refrescar();
        }

        private void Refrescar()
        {
            bool enPreparacion = nivel.Fase == FaseNivel.Preparacion;
            bool enAtaque = nivel.Fase == FaseNivel.Ataque;

            textoTurno.text = enPreparacion ? "Preparación" : $"Turno {nivel.TurnoActual} de {nivel.TurnosTotales}";
            textoPuntos.text = $"Puntos: {nivel.Acciones.PuntosDisponibles} de {nivel.Acciones.PuntosPorTurno}"
                + $"   (Respaldar: {nivel.Acciones.CostoRespaldo} · Restaurar: {nivel.Acciones.CostoRestauracion})";

            AccionesTurno acciones = nivel.Acciones;
            foreach (FilaArchivoUI fila in filas)
            {
                Archivo archivo = fila.Archivo;

                bool puedeRespaldar = (enPreparacion || enAtaque)
                    && archivo.Estado == EstadoArchivo.Sano
                    && !archivo.TieneRespaldo
                    && acciones.PuntosDisponibles >= acciones.CostoRespaldo;

                bool puedeRestaurar = enAtaque
                    && archivo.Estado != EstadoArchivo.Sano
                    && archivo.TieneRespaldo
                    && acciones.PuntosDisponibles >= acciones.CostoRestauracion;

                fila.Refrescar(puedeRespaldar, puedeRestaurar);
            }

            botonIniciarAtaque.gameObject.SetActive(enPreparacion);
            botonTerminarTurno.gameObject.SetActive(enAtaque);
        }

        private void MostrarResultado()
        {
            panelJuego.SetActive(false);
            panelResultados.Mostrar(nivel);

            bool superado = nivel.Superado();
            botonTerminarNivel.gameObject.SetActive(superado);
            botonReintentarNivel.gameObject.SetActive(!superado);
        }
    }
}
