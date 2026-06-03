using System;
using System.Collections.Generic;
using System.Text;

namespace BatallaNaval.DTOs
{
    public class ColocarBarcosDTO
    {
        public string Id { get; set; } = null!;
        public List<BarcoDTO> Barcos { get; set; } = new();
    }
}
