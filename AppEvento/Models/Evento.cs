namespace AppEvento.Models
{
    public class Evento
    {
        public Periodo Tipo { get; set; }
        public int QntPessoas { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int Duracao
        {
            get => DataFim.Subtract(DataInicio).Days;
        }
        public double ValorTotal
        {
            get
            {
                double valor_unico = QntPessoas * Tipo.ValorDia;
                return valor_unico;
            }
        }
    }
}
