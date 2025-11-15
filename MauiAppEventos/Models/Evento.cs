using System;

namespace MauiAppEventos.Models
{
    public class Evento
    {
        // Dados do evento com inicialização para evitar warnings
        public string Nome { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; } = string.Empty;
        public decimal CustoPorParticipante { get; set; }

        // Propriedades calculadas
        public int DuracaoDias => (DataFim - DataInicio).Days + 1;
        public decimal CustoTotal => NumeroParticipantes * CustoPorParticipante;
    }
}
