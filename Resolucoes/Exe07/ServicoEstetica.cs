namespace PetShops.Resolucoes.Exe07;

public class ServicoEstetica : Servico, IAgendavel
{
    private string _estacaoAtendimento = "";

    // Estação identificada por corredor e posição na loja
    public string EstacaoAtendimento
    {
        get { return _estacaoAtendimento; }
        set { _estacaoAtendimento = value; }
    }

    // Indicar se a estação já está ocupada por outro pet no mesmo horário
    public bool EstacaoOcupada { get; set; }

    // Inicializar os dados herdados com base(...)
    public ServicoEstetica(string nome, string categoria, int anoCriacao, string codigoServico, string estacaoAtendimento)
        : base(nome, categoria, anoCriacao, codigoServico)
    {
        EstacaoAtendimento = estacaoAtendimento;
    }

    // Indisponível quando a estação já está ocupada
    public override bool PodeAgendar()
    {
        if (EstacaoOcupada)
        {
            return false;
        }

        return true;
    }

    public override string DescreverDisponibilidade()
    {
        if (PodeAgendar())
        {
            return $"Estação {EstacaoAtendimento} disponível.";
        }

        return $"Estação {EstacaoAtendimento} ocupada.";
    }
}
