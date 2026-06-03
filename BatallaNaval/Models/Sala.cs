using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.Models
{
    public class Sala
    {
        public string? Jugador1 { get; set; }
        public string? IdJugador1 { get; set; }
        public string? Jugador2 { get; set; }
        public string? IdJugador2 { get; set; }
        public Batalla Juego { get; set; } = new Batalla();
        public int Numero { get; set; }        
        public bool EstaLlena => Jugador1 != null && Jugador2 != null;        
    }
}
