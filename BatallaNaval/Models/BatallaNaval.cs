using BatallaNaval.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.Models
{
    public class Batalla
    {
        public int Tamaño { get; } = 8;
        public Celda[,] TableroJugador1 { get; }
        public Celda[,] TableroJugador2 { get; }
        public string Turno { get; private set; } = "J1";
        public string? Ganador { get; private set; }
        public bool Terminado { get; private set; }
        public string Fase { get; private set; } = "Esperando";
        public int Version { get; private set; }
        public bool BarcosListosJ1 { get; private set; }
        public bool BarcosListosJ2 { get; private set; }

        public Batalla()
        {
            TableroJugador1 = CrearTablero();
            TableroJugador2 = CrearTablero();
        }

        public void IniciarPreparacion()
        {
            if (Fase != "Esperando") return;

            Fase = "Colocando";
            Incrementar();
        }

        public void MarcarBarcosListos(string jugador)
        {
            if (jugador == "J1")
            {
                BarcosListosJ1 = true;
            }
            else
            {
                BarcosListosJ2 = true;               
            }
            Incrementar();
        }

        public bool TodosLosBarcosListos()
        {
            return BarcosListosJ1 && BarcosListosJ2;
        }

        public void IniciarPartida()
        {
            if (Fase == "Jugando") return;

            Fase = "Jugando";
            Turno = "J1";
            Incrementar();
        }

        public void CambiarTurno()
        {
            Turno = Turno == "J1" ? "J2" : "J1";
            Incrementar();
        }

        public void Terminar(string ganador)
        {
            Ganador = ganador;
            Terminado = true;
            Incrementar();
        }

        private Celda[,] CrearTablero()
        {
            Celda[,] tablero = new Celda[Tamaño, Tamaño];

            for (int fila = 0; fila < Tamaño; fila++)
            {
                for (int columna = 0; columna < Tamaño; columna++)
                {
                    tablero[fila, columna] = new Celda();
                }
            }

            return tablero;
        }

        public Celda[,] ObtenerTableroJugador(string jugador)
        {
            return jugador == "J1" ? TableroJugador1 : TableroJugador2;
        }

        public Celda[,] ObtenerTableroEnemigo(string jugador)
        {
            return jugador == "J1" ? TableroJugador2 : TableroJugador1;
        }

        public void RegistrarDisparo()
        {
            Incrementar();
        }

        public void Incrementar()
        {
            Version++;
        }
    }
}
