namespace Mauiagenda15DSII.Models;

public class Evento
{
    public string NomeEvento { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime DataFim { get; set; }

    public int NumeroParticipantes { get; set; }

    public string LocalEvento { get; set; }

    public double CustoPorParticipante { get; set; }

    // TimeSpan
    public TimeSpan Duracao
    {
        get => DataFim - DataInicio;
    }

    // Dias
    public int DuracaoDias
    {
        get => Duracao.Days;
    }

    // Valor Total
    public double CustoTotal
    {
        get => NumeroParticipantes * CustoPorParticipante;
    }
}