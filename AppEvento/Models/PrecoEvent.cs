
namespace AppEvento.Models
{
    public class Periodo
    {
        public string Tipo { get; set; }
        public override string ToString()
        {
            return Tipo;
        }
        public double ValorDia { get; set; }
    }
}