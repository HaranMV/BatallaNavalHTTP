using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.Models
{
    public class Salas
    {
        public List<Sala> ListaSalas { get; set; } = new();

        public Sala? SolicitarSala(string id)
        {
            var existe = ListaSalas.FirstOrDefault(x => x.IdJugador1 == id || x.IdJugador2 == id);
            return existe;
        }

        public Sala SolicitarSala(string nombreJugador, string idJugador)
        {
            var existe = SolicitarSala(idJugador);
            if (existe != null) return existe;

            var reconexion = ListaSalas.FirstOrDefault(s => !s.Juego.Terminado && (s.Jugador1 == nombreJugador || s.Jugador2 == nombreJugador));
            if (reconexion != null)
            {
                if (reconexion.Jugador1 == nombreJugador)
                {
                    reconexion.IdJugador1 = idJugador;
                }
                else
                {
                    reconexion.IdJugador2 = idJugador;
                }

                return reconexion;
            }

            var salaAbierta = ListaSalas.Find(s => s.Jugador2 == null);
            if (salaAbierta == null)
            {
                Sala sala = new Sala
                {
                    Jugador1 = nombreJugador,
                    IdJugador1 = idJugador,
                    Juego = new Batalla(),
                    Numero = ListaSalas.Count == 0 ? 1 : ListaSalas.Max(s => s.Numero) + 1
                };

                ListaSalas.Add(sala);
                return sala;
            }

            salaAbierta.Jugador2 = nombreJugador;
            salaAbierta.IdJugador2 = idJugador;
            return salaAbierta;
        }
    }
}
