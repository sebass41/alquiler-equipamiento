
namespace Entidades
{
    public class Contratacion
    {
        public int IdContratacion { get; set; }
        public int IdCliente { get; set; }
        public int IdPedido { get; set; }
        public int Puntuacion { get; set; }
        public double? Monto { get; set; }
        public string? Comentario { get; set; }
        public int IdSolicitud { get; set; }
    }
}
