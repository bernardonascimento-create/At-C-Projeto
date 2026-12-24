namespace PetShops.Resolucoes.Exe07;

public abstract class Servico : IAgendavel
{
    // Campos privados dos quatro atributos
    private string _nome = "";
    private string _categoria = "";
    private int _anoCriacao;
    private string _codigoServico = "";

    public string Nome
    {
        get { return _nome; }
        set { _nome = value; }
    }

    public string Categoria
    {
        get { return _categoria; }
        set { _categoria = value; }
    }

    public int AnoCriacao
    {
        get { return _anoCriacao; }
        set
        {
            // Rejeitar anos futuros e manter o valor anterior
            if (value <= DateTime.Now.Year)
            {
                _anoCriacao = value;
            }
        }
    }

    public string CodigoServico
    {
        get { return _codigoServico; }
        set { _codigoServico = value; }
    }

    public Servico(string nome, string categoria, int anoCriacao, string codigoServico)
    {
        Nome = nome;
        Categoria = categoria;
        AnoCriacao = anoCriacao;
        CodigoServico = codigoServico;
    }

    // Descrever a disponibilidade de forma diferente em cada subclasse
    public abstract string DescreverDisponibilidade();

    // Verificar a disponibilidade de forma diferente em cada subclasse
    public abstract bool PodeAgendar();

    // Representação legível do serviço
    public override string ToString()
    {
        return $"Serviço: {Nome} | Categoria: {Categoria} | Ano de criação: {AnoCriacao} | Código: {CodigoServico}";
    }
}
