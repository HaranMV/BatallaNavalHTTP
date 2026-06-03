using BatallaNaval.DTOs;
using BatallaNaval.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.Services
{
    public class JuegoService
    {
        private int[] tamañosBarcos = new[] { 4, 3, 3, 2 };

        public int[] ObtenerTamanosBarcos()
        {
            return tamañosBarcos.ToArray();
        }

        public bool ColocarBarcos(Batalla juego, string jugador, List<BarcoDTO> barcos)
        {
            if (juego.Fase != "Colocando") return false;
            if (!ValidarBarcos(juego, barcos)) return false;

            var tablero = juego.ObtenerTableroJugador(jugador);
            LimpiarBarcos(juego, tablero);
            PintarBarcos(tablero, barcos);
            juego.MarcarBarcosListos(jugador);
            if (juego.TodosLosBarcosListos())
            {
                juego.IniciarPartida();
            }
            return true;
        }

        public void ColocarBarcosFaltantesAutomaticamente(Batalla juego)
        {
            if (juego.Fase != "Colocando") return;

            if (!juego.BarcosListosJ1)
            {
                LimpiarBarcos(juego, juego.TableroJugador1);
                PintarBarcos(juego.TableroJugador1, CrearBarcosAleatorios(juego, 1));
                juego.MarcarBarcosListos("J1");
            }

            if (!juego.BarcosListosJ2)
            {
                LimpiarBarcos(juego, juego.TableroJugador2);
                PintarBarcos(juego.TableroJugador2, CrearBarcosAleatorios(juego, 2));
                juego.MarcarBarcosListos("J2");
            }

            juego.IniciarPartida();
        }

        public bool Disparar(Batalla juego, string jugador, int fila, int columna)
        {
            if (juego.Fase != "Jugando") return false;
            if (juego.Terminado) return false;
            if (jugador != juego.Turno) return false;
            if (fila < 0 || fila >= juego.Tamaño || columna < 0 || columna >= juego.Tamaño) return false;

            var tableroEnemigo = juego.ObtenerTableroEnemigo(jugador);
            if (tableroEnemigo[fila, columna].FueDisparada) return false;

            tableroEnemigo[fila, columna].FueDisparada = true;
            bool acerto = tableroEnemigo[fila, columna].TieneBarco;
            juego.RegistrarDisparo();

            if(TodosLosBarcosHundidos(juego, tableroEnemigo))
            {
                juego.Terminar(jugador);
            }
            else if(!acerto)
            {
                juego.CambiarTurno();
            }

            return true;
        }

        private bool TodosLosBarcosHundidos(Batalla juego, Celda[,] tablero)
        {
            for (int fila = 0; fila < juego.Tamaño; fila++)
            {
                for(int columna = 0; columna < juego.Tamaño; columna++)
                {
                    if (tablero[fila, columna].TieneBarco && !tablero[fila, columna].FueDisparada)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private List<BarcoDTO> CrearBarcosAleatorios(Batalla juego, int semilla)
        {
            Random r = new Random(Environment.TickCount + semilla);
            List<BarcoDTO> colocados = new();

            foreach(int tamaño in tamañosBarcos)
            {
                bool agregado = false;
                while (!agregado)
                {
                    var barco = new BarcoDTO
                    {
                        Tamaño = tamaño,
                        Horizontal = r.Next(0, 2) == 0,
                        Fila = r.Next(0, juego.Tamaño),
                        Columna = r.Next(0, juego.Tamaño),
                    };

                    var intento = colocados.Concat(new[] { barco }).ToList();
                    if(SinChoques(juego, intento))
                    {
                        colocados.Add(barco);
                        agregado = true;
                    }
                }
            }
            return colocados;
        }

        private void PintarBarcos(Celda[,] tablero, List<BarcoDTO> barcos)
        {
            foreach(var barco in barcos)
            {
                for (int i = 0; i < barco.Tamaño; i++)
                {
                    int fila = barco.Fila + (barco.Horizontal ? 0 : i);
                    int columna = barco.Columna + (barco.Horizontal ? i : 0);
                    tablero[fila, columna].TieneBarco = true;
                }
            }
        }

        private void LimpiarBarcos(Batalla juego, Celda[,] tablero)
        {
            for(int fila = 0; fila < juego.Tamaño; fila++)
            {
                for(int columna = 0; columna < juego.Tamaño; columna++)
                {
                    tablero[fila, columna].TieneBarco = false;
                    tablero[fila, columna].FueDisparada = false;
                }
            }
        }

        private bool ValidarBarcos(Batalla juego, List<BarcoDTO> barcos)
        {
            if (barcos.Count != tamañosBarcos.Length) return false;

            var tamaños = barcos.Select(b => b.Tamaño).OrderBy(x => x).ToArray();
            if (!tamaños.SequenceEqual(tamañosBarcos.OrderBy(x => x))) return false;

            return SinChoques(juego, barcos);
        }

        private bool SinChoques(Batalla juego, List<BarcoDTO> barcos)
        {
            bool[,] ocupadas = new bool[juego.Tamaño, juego.Tamaño];
            foreach (var barco in barcos)
            {
                for(int i = 0; i < barco.Tamaño; i++)
                {
                    int fila = barco.Fila + (barco.Horizontal ? 0 : i);
                    int columna = barco.Columna + (barco.Horizontal ? i : 0);

                    if (fila < 0 || fila >= juego.Tamaño || columna < 0 || columna >= juego.Tamaño) return false;
                    if (ocupadas[fila, columna]) return false;

                    ocupadas[fila, columna] = true;
                }
            }
            return true;
        }
    }
}
