using System;
using CyberAcademy.Dominio.Sistema;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyberAcademy.UI
{
    public class FilaArchivoUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text textoNombre;
        [SerializeField] private TMP_Text textoImportancia;
        [SerializeField] private TMP_Text textoEstado;
        [SerializeField] private Button botonRespaldar;
        [SerializeField] private Button botonRestaurar;

        private Archivo archivo;
        public Archivo Archivo => archivo;

        public void Configurar(Archivo archivoRecibido, Action<Archivo> alRespaldar, Action<Archivo> alRestaurar)
        {
            archivo = archivoRecibido;

            botonRespaldar.onClick.RemoveAllListeners();
            botonRestaurar.onClick.RemoveAllListeners();
            botonRespaldar.onClick.AddListener(() => alRespaldar(archivo));
            botonRestaurar.onClick.AddListener(() => alRestaurar(archivo));
        }

        public void Refrescar(bool permitirRespaldar, bool permitirRestaurar)
        {
            textoNombre.text = archivo.Nombre;
            textoImportancia.text = $"Importancia: {archivo.Importancia}";

            string estado;
            string colorHex;
            if (archivo.Estado == EstadoArchivo.Sano)
            {
                estado = "Sano";
                colorHex = "#2E9E6B";
            }
            else if (archivo.Estado == EstadoArchivo.Cifrado)
            {
                estado = "Cifrado";
                colorHex = "#C8443C";
            }
            else
            {
                estado = "Infectado";
                colorHex = "#C8443C";
            }

            if (archivo.TieneRespaldo)
            {
                estado += " · con respaldo";
            }

            textoEstado.text = estado;
            if (ColorUtility.TryParseHtmlString(colorHex, out Color color))
            {
                textoEstado.color = color;
            }

            botonRespaldar.interactable = permitirRespaldar;
            botonRestaurar.interactable = permitirRestaurar;
        }
    }
}
