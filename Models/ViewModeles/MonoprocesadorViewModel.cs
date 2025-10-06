using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Simulación_del_Funcionamiento_de_un_Monoprocesador.Models.ViewModeles
{
    public class MonoprocesadorViewModel
    {
        public List<TareasViewModel> Tareas { get; set; } = new List<TareasViewModel>();

        public ResultadoEjecucion EjecutarTareasSecuencial()
        {
            var resultados = new List<string>();
            var cronometro = Stopwatch.StartNew();

            resultados.Add("== EJECUCIÓN SECUENCIAL (Monoprocesador) ==");

            foreach (var tarea in Tareas)
            {
                resultados.Add($"[{DateTime.Now:HH:mm:ss}] Iniciando: {tarea.nombre} ({tarea.duracion}s)");
                System.Threading.Thread.Sleep(tarea.duracion * 1000);
                resultados.Add($"[{DateTime.Now:HH:mm:ss}]  Finalizó: {tarea.nombre}");
            }

            cronometro.Stop();
            var tiempo = cronometro.Elapsed.TotalSeconds;
            resultados.Add($"\n*** TIEMPO TOTAL: {tiempo:F2} segundos ***");

            return new ResultadoEjecucion
            {
                Mensajes = resultados,
                TiempoEjecucion = tiempo,
                TipoEjecucion = "Secuencial"
            };
        }

        public ResultadoEjecucion EjecutarTareasParalelo()
        {
            var resultados = new List<string>();
            var cronometro = Stopwatch.StartNew();

            resultados.Add("=== EJECUCIÓN PARALELA (Multiprocesador) ===");

            Parallel.ForEach(Tareas, tarea =>
            {
                lock (resultados)
                {
                    resultados.Add($"[{DateTime.Now:HH:mm:ss}] Iniciando: {tarea.nombre} ({tarea.duracion}s)");
                }

                System.Threading.Thread.Sleep(tarea.duracion * 1000);

                lock (resultados)
                {
                    resultados.Add($"[{DateTime.Now:HH:mm:ss}] ✓ Finalizó: {tarea.nombre}");
                }
            });

            cronometro.Stop();
            var tiempo = cronometro.Elapsed.TotalSeconds;
            resultados.Add($"\n*** TIEMPO TOTAL: {tiempo:F2} segundos ***");

            return new ResultadoEjecucion
            {
                Mensajes = resultados,
                TiempoEjecucion = tiempo,
                TipoEjecucion = "Paralelo"
            };
        }

        public ComparacionResultados EjecutarYComparar()
        {
            var secuencial = EjecutarTareasSecuencial();
            var paralelo = EjecutarTareasParalelo();

            var mejora = secuencial.TiempoEjecucion > 0
                ? ((secuencial.TiempoEjecucion - paralelo.TiempoEjecucion) / secuencial.TiempoEjecucion) * 100
                : 0;

            return new ComparacionResultados
            {
                ResultadoSecuencial = secuencial,
                ResultadoParalelo = paralelo,
                MejoraRendimiento = mejora
            };
        }
    }
}
