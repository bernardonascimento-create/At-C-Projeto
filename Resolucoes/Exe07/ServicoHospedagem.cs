namespace PetShops.Resolucoes.Exe07;

public class ServicoHospedagem : Servico, IAgendavel
{
    private DateTime _dataPrevistaSaida;

    public DateTime DataPrevistaSaida
    {
        get { return _dataPrevistaSaida; }
        set { _dataPrevistaSaida = value; }
    }

    private int _petsHospedados;

    // Capacidade máxima do canil, sem permitir alteração depois
    public int CapacidadeMaxima { get; } = 10;

    // Quantidade de pets já hospedados no canil
    public int PetsHospedados
    {
        get { return _petsHospedados; }
        set
        {
            // Aceitar apenas valores entre zero e a capacidade máxima
            if (value >= 0 && value <= CapacidadeMaxima)
            {
                _petsHospedados = value;
            }
        }
    }

    // Inicializar os dados herdados com base(...)
    public ServicoHospedagem(string nome, string categoria, int anoCriacao, string codigoServico, DateTime dataPrevistaSaida)
        : base(nome, categoria, anoCriacao, codigoServico)
    {
        DataPrevistaSaida = dataPrevistaSaida;
    }

    // Indisponível quando a data de saída expirou ou o canil está cheio
    public override bool PodeAgendar()
    {
        if (DataPrevistaSaida < DateTime.Now)
        {
            return false;
        }

        if (PetsHospedados >= CapacidadeMaxima)
        {
            return false;
        }

        return true;
    }

    public override string DescreverDisponibilidade()
    {
        if (DataPrevistaSaida < DateTime.Now)
        {
            return "Hospedagem indisponível: data prevista de saída expirada.";
        }

        if (PetsHospedados >= CapacidadeMaxima)
        {
            return "Hospedagem indisponível: canil lotado.";
        }

        return "Hospedagem disponível.";
    }
}
