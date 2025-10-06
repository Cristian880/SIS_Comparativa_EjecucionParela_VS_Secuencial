using System;
using System.Collections.Generic;

namespace Simulación_del_Funcionamiento_de_un_Monoprocesador.Models.ViewModeles
{
    public class TareasViewModel
    {
        public string nombre { get; set; }
        public int duracion { get; set; }
    }

    public class ResultadoEjecucion
    {
        public List<string> Mensajes { get; set; } = new List<string>();
        public double TiempoEjecucion { get; set; }
        public string TipoEjecucion { get; set; }
    }

    public class ComparacionResultados
    {
        public ResultadoEjecucion ResultadoSecuencial { get; set; }
        public ResultadoEjecucion ResultadoParalelo { get; set; }
        public double MejoraRendimiento { get; set; }
    }
}