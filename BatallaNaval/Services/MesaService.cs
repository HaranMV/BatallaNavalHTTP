using BatallaNaval.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.Services
{
    public class MesaService
    {
        private readonly JuegoService service;
        private readonly Dictionary<int, System.Threading.Timer> timers = new();
        private readonly Dictionary<int, DateTime> finales = new();
        private readonly object sincronizador = new object();

        public MesaService(JuegoService service)
        {
            this.service = service;
        }

        public string[] ConvertirTablero(Batalla juego, string jugador, bool mostrarBarcos)
        {
            var tablero = mostrarBarcos ? juego.ObtenerTableroJugador(jugador) 
                : juego.ObtenerTableroEnemigo(jugador);

            string[] datos = new string[juego.Tamaño * juego.Tamaño];

            for(int fila = 0; fila < juego.Tamaño; fila++)
            {
                for (int columna = 0; columna < juego.Tamaño; columna++)
                {
                    var celda = tablero[fila, columna];
                    string valor = "";

                    if (celda.FueDisparada && celda.TieneBarco) valor = "X";
                    else if (celda.FueDisparada) valor = "O";
                    else if (mostrarBarcos && celda.TieneBarco) valor = "B";

                    datos[fila * juego.Tamaño + columna] = valor;
                }
            }
            return datos;
        }

        public void IniciarPreparacionSiCorresponde(Sala sala)
        {
            if (!sala.EstaLlena || sala.Juego.Fase != "Esperando") return;

            sala.Juego.IniciarPreparacion();

            var timer = new System.Threading.Timer(_ =>
            {
                lock (sala)
                {
                    service.ColocarBarcosFaltantesAutomaticamente(sala.Juego);
                    DetenerTimer(sala);
                }
            }, null, TimeSpan.FromSeconds(60), System.Threading.Timeout.InfiniteTimeSpan);
            lock (sincronizador)
            {
                finales[sala.Numero] = DateTime.Now.AddSeconds(60);
                timers[sala.Numero] = timer;
            }
        }

        public int ObtenerSegundosRestantes(Sala sala)
        {
            DateTime final;
            lock (sincronizador)
            {
                if (!finales.TryGetValue(sala.Numero, out final)) return 0;
            }

            int segundos = (int)Math.Ceiling((final - DateTime.Now).TotalSeconds);
            return Math.Max(0, segundos);
        }

        public void DetenerTimer(Sala sala)
        {
            System.Threading.Timer? timer = null;
            lock (sincronizador)
            {
                if (timers.TryGetValue(sala.Numero, out timer))
                {
                    timers.Remove(sala.Numero);
                }

                finales.Remove(sala.Numero);
            }

            timer?.Dispose();
        }

        public void DetenerTodos()
        {
            List<System.Threading.Timer> copia;
            lock (sincronizador)
            {
                copia = new List<System.Threading.Timer>(timers.Values);
                timers.Clear();
                finales.Clear();
            }

            foreach (var timer in copia)
            {
                timer.Dispose();
            }
        }
    }
}
