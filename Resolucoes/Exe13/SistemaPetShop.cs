using PetShops.Resolucoes.Exe07;
using PetShops.Resolucoes.Exe09;
using PetShops.Resolucoes.Exe11;

namespace PetShops.Resolucoes.Exe13;

public class SistemaPetShop
{
    private const string CaminhoArquivo = "servicos.json";

    private List<Servico> _servicos = new List<Servico>();
    private ControleAgendamentos _controle = new ControleAgendamentos();

    // Evento disparado sempre que um agendamento é registrado
    public event EventHandler<ItemProcessadoEventArgs>? ItemProcessado;

    public void ExecutarMenu()
    {
        string opcao = "";

        // Repetir o menu até o operador escolher sair
        while (opcao != "0")
        {
            Console.WriteLine("\n===== SISTEMA DE AGENDAMENTOS - REDE DE PET SHOPS =====");
            Console.WriteLine("1 - Cadastrar serviço de estética");
            Console.WriteLine("2 - Cadastrar serviço de hospedagem");
            Console.WriteLine("3 - Listar serviços");
            Console.WriteLine("4 - Agendar serviço");
            Console.WriteLine("5 - Buscar serviço pelo código");
            Console.WriteLine("6 - Salvar em JSON");
            Console.WriteLine("7 - Carregar do JSON");
            Console.WriteLine("8 - Consultar serviços por categoria");
            Console.WriteLine("0 - Sair");

            opcao = LerTexto("Opção: ");

            switch (opcao)
            {
                case "1":
                    CadastrarEstetica();
                    break;
                case "2":
                    CadastrarHospedagem();
                    break;
                case "3":
                    ListarServicos();
                    break;
                case "4":
                    AgendarServico();
                    break;
                case "5":
                    BuscarServico();
                    break;
                case "6":
                    SalvarServicos();
                    break;
                case "7":
                    CarregarServicos();
                    break;
                case "8":
                    ConsultarPorCategoria();
                    break;
                case "0":
                    Console.WriteLine("Sistema encerrado.");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    private void CadastrarEstetica()
    {
        string nome = LerTexto("Nome: ");
        string categoria = LerTexto("Categoria: ");
        int ano = LerAno();
        string codigo = LerCodigo();
        string estacao = LerTexto("Estação (corredor e posição): ");

        _servicos.Add(new ServicoEstetica(nome, categoria, ano, codigo, estacao));
        Console.WriteLine("Serviço de estética cadastrado.");
    }

    private void CadastrarHospedagem()
    {
        string nome = LerTexto("Nome: ");
        string categoria = LerTexto("Categoria: ");
        int ano = LerAno();
        string codigo = LerCodigo();
        DateTime dataSaida = LerData();

        _servicos.Add(new ServicoHospedagem(nome, categoria, ano, codigo, dataSaida));
        Console.WriteLine("Serviço de hospedagem cadastrado.");
    }

    private void ListarServicos()
    {
        if (_servicos.Count == 0)
        {
            Console.WriteLine("Nenhum serviço cadastrado.");
            return;
        }

        // Mostrar cada serviço sem verificar o subtipo
        foreach (Servico servico in _servicos)
        {
            Console.WriteLine($"{servico} | {servico.DescreverDisponibilidade()}");
        }
    }

    private void AgendarServico()
    {
        string codigo = LerTexto("Código do serviço: ");
        Servico? servico = BuscarPorCodigo(codigo);

        if (servico == null)
        {
            Console.WriteLine("Serviço não encontrado.");
            return;
        }

        if (!servico.PodeAgendar())
        {
            Console.WriteLine($"Não é possível agendar: {servico.DescreverDisponibilidade()}");
            return;
        }

        try
        {
            _controle.Agendar(servico);

            // Avisar os handlers que o agendamento foi registrado
            ItemProcessado?.Invoke(this, new ItemProcessadoEventArgs(servico, DateTime.Now));
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Erro: {ex.Message} Escolha outro serviço.");
        }
        finally
        {
            Console.WriteLine("Tentativa de agendamento concluída.");
        }
    }

    private void BuscarServico()
    {
        string codigo = LerTexto("Código do serviço: ");
        Servico? servico = BuscarPorCodigo(codigo);

        if (servico == null)
        {
            Console.WriteLine("Serviço não encontrado.");
        }
        else
        {
            Console.WriteLine($"{servico} | {servico.DescreverDisponibilidade()}");
        }
    }

    // Busca linear: comparar o código com cada serviço da lista
    private Servico? BuscarPorCodigo(string codigo)
    {
        foreach (Servico servico in _servicos)
        {
            if (servico.CodigoServico == codigo)
            {
                return servico;
            }
        }

        return null;
    }

    private void SalvarServicos()
    {
        ArquivoServicos.Salvar(_servicos, CaminhoArquivo);
        Console.WriteLine($"{_servicos.Count} serviço(s) salvos em {CaminhoArquivo}.");
    }

    private void CarregarServicos()
    {
        if (!File.Exists(CaminhoArquivo))
        {
            Console.WriteLine("Nenhum arquivo salvo encontrado.");
            return;
        }

        _servicos = ArquivoServicos.Carregar(CaminhoArquivo);
        _controle = new ControleAgendamentos();
        Console.WriteLine($"{_servicos.Count} serviço(s) carregados de {CaminhoArquivo}.");
    }

    private void ConsultarPorCategoria()
    {
        Dictionary<string, List<Servico>> porCategoria = new Dictionary<string, List<Servico>>();

        // Agrupar os serviços pela categoria
        foreach (Servico servico in _servicos)
        {
            if (!porCategoria.ContainsKey(servico.Categoria))
            {
                porCategoria[servico.Categoria] = new List<Servico>();
            }

            porCategoria[servico.Categoria].Add(servico);
        }

        if (porCategoria.Count == 0)
        {
            Console.WriteLine("Nenhum serviço cadastrado.");
            return;
        }

        foreach (KeyValuePair<string, List<Servico>> grupo in porCategoria)
        {
            Console.WriteLine($"{grupo.Key}: {grupo.Value.Count} serviço(s)");

            foreach (Servico servico in grupo.Value)
            {
                Console.WriteLine($"   - {servico.Nome} ({servico.CodigoServico})");
            }
        }
    }

    // Ler um texto digitado pelo operador
    private string LerTexto(string pergunta)
    {
        Console.Write(pergunta);
        return Console.ReadLine() ?? "";
    }

    // Repetir a leitura até receber um ano válido
    private int LerAno()
    {
        while (true)
        {
            string texto = LerTexto("Ano de criação: ");

            if (int.TryParse(texto, out int ano) && ano <= DateTime.Now.Year)
            {
                return ano;
            }

            Console.WriteLine("Ano inválido. Digite um ano que não seja futuro.");
        }
    }

    // Repetir a leitura até receber um código com 13 números
    private string LerCodigo()
    {
        while (true)
        {
            string texto = LerTexto("Código do serviço (13 números): ");

            if (Exercicio09.TryValidarCodigo(texto, out string codigo))
            {
                return codigo;
            }

            Console.WriteLine("Código inválido. Ele deve ter exatamente 13 números.");
        }
    }

    // Repetir a leitura até receber uma data válida
    private DateTime LerData()
    {
        while (true)
        {
            string texto = LerTexto("Data prevista de saída (dd/mm/aaaa): ");

            if (DateTime.TryParse(texto, out DateTime data))
            {
                return data;
            }

            Console.WriteLine("Data inválida.");
        }
    }
}
