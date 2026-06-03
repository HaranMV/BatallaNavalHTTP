using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.DTOs
{
    public class TableroDTO
    {
        public string? MensajeSuperior { get; set; }
        public string? MensajeInferior { get; set; }
        public string? IdTurno { get; set; }
        public string? MiId { get; set; }
        public string? MiNombre { get; set; }
        public string? Oponente { get; set; }
        public string[]? MiTablero { get; set; }
        public string[]? TableroDisparos { get; set; }
        public int[]? TamañosBarcos { get; set; }
        public string? Fase { get; set; }
        public int SegundosRestantes { get; set; }
        public bool MisBarcosColocados { get; set; }        
        public bool Terminado { get; set; }
        public int Version { get; set; }
    }
}
