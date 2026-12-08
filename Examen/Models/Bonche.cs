namespace Examen.Models
{
    public class Bonche
    {
        public int Id { get; set; }
        public int CajaId { get; set; }
        public int VariedadId { get; set; }
        public string Bloque { get; set; } = string.Empty;
        public string Cosechador { get; set; } = string.Empty;
        public int Tallos { get; set; }
        public int LongitudCm { get; set; }
        public bool Rechazado { get; set; }
        public string CausaRechazo { get; set; } = string.Empty;

        
        public string VariedadNombre { get; set; } = string.Empty;
        public string VariedadColor { get; set; } = string.Empty;
        public string CajaCodigo { get; set; } = string.Empty;
        public string CajaCliente { get; set; } = string.Empty;

        public string EstadoTexto => Rechazado ? $"RECHAZADO: {CausaRechazo}" : "Aprobado";
        public string DetalleResumen => $"{Tallos} tallos · {LongitudCm} cm · Bloque {Bloque} · {Cosechador}";
    }
}
