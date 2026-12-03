
using System;
using System.Collections.Generic;
using CyberAcademy.Dominio.Ataques;
using CyberAcademy.Dominio.Sistema;

namespace CyberAcademy.Dominio.Juego
{
    public static class CreadorDeCampana
    {
        public static Campana CrearCampanaBase()
        {
            var niveles = new List<Func<Nivel>>();

            niveles.Add(CreadorDeNivel1.CrearNivel1);
            niveles.Add(CreadorDeNivel2.CrearNivel2);
            niveles.Add(CreadorDeNivel3.CrearNivel3);
            niveles.Add(CreadorDeNivel4.CrearNivel4);

            return new Campana(niveles);
        }
    }
}
