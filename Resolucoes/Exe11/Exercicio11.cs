using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe11;

public class Exercicio11
{
    public static void Executar()
    {
        // Criar o conjunto de serviços
        ServicoEstetica estetica1 = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2024, "7891234567890", "Corredor 1 - Posição 1");
        ServicoEstetica estetica2 = new ServicoEstetica("Hidratação de Pelos", "Estética", 2025, "7891234567891", "Corredor 1 - Posição 2");
        ServicoEstetica estetica3 = new ServicoEstetica("Corte de Unhas", "Estética", 2022, "7891234567892", "Corredor 2 - Posição 1");
        ServicoEstetica estetica4 = new ServicoEstetica("Consulta Veterinária", "Veterinário", 2023, "7891234567893", "Corredor 3 - Posição 1");
        ServicoHospedagem hospedagem1 = new ServicoHospedagem("Hospedagem Diária", "Hospedagem", 2023, "1234567890123", DateTime.Now.AddDays(5));
        ServicoHospedagem hospedagem2 = new ServicoHospedagem("Hospedagem Fim de Semana", "Hospedagem", 2021, "1234567890124", DateTime.Now.AddDays(3));

        estetica2.EstacaoOcupada = true;
        hospedagem2.PetsHospedados = hospedagem2.CapacidadeMaxima;

        List<Servico> servicos = new List<Servico> { estetica1, estetica2, estetica3, estetica4, hospedagem1, hospedagem2 };

        // 1. Agrupar os serviços pela categoria
        Console.WriteLine("===== SERVIÇOS POR CATEGORIA =====");

        Dictionary<string, List<Servico>> porCategoria = new Dictionary<string, List<Servico>>();

        foreach (Servico servico in servicos)
        {
            if (!porCategoria.ContainsKey(servico.Categoria))
            {
                porCategoria[servico.Categoria] = new List<Servico>();
            }

            porCategoria[servico.Categoria].Add(servico);
        }

        string categoriaComMais = "";
        int maiorQuantidade = 0;

        foreach (KeyValuePair<string, List<Servico>> grupo in porCategoria)
        {
            Console.WriteLine($"{grupo.Key}: {grupo.Value.Count} serviço(s)");

            // Guardar a categoria com mais serviços
            if (grupo.Value.Count > maiorQuantidade)
            {
                maiorQuantidade = grupo.Value.Count;
                categoriaComMais = grupo.Key;
            }
        }

        Console.WriteLine($"Categoria com mais serviços: {categoriaComMais} ({maiorQuantidade})");

        // 2. Salvar e recarregar os serviços pelo arquivo JSON
        Console.WriteLine("\n===== ARQUIVO JSON =====");

        ArquivoServicos.Salvar(servicos, "servicos.json");
        Console.WriteLine("Serviços salvos em servicos.json.");

        List<Servico> servicosCarregados = ArquivoServicos.Carregar("servicos.json");
        Console.WriteLine($"Serviços recarregados: {servicosCarregados.Count}");

        foreach (Servico servico in servicosCarregados)
        {
            Console.WriteLine(servico);
        }

        // 3. Consultar a disponibilidade pelo código
        Console.WriteLine("\n===== CONSULTA DE DISPONIBILIDADE =====");

        string[] codigos = { "7891234567890", "7891234567891", "1234567890124", "0000000000000" };

        foreach (string codigo in codigos)
        {
            ResultadoDisponibilidade? resultado = BuscarPorCodigo(servicosCarregados, codigo);

            // Decidir a mensagem com switch de pattern matching
            string mensagem = resultado switch
            {
                null => "não encontrado.",
                { Estado: EstadoDisponibilidade.Disponivel } => "Disponível.",
                { Estado: EstadoDisponibilidade.EmAtendimento } => "Em Atendimento.",
                { Estado: EstadoDisponibilidade.Reservado } => "Reservado.",
                _ => "estado desconhecido."
            };

            Console.WriteLine($"Serviço {codigo}: {mensagem}");
        }

        // 4. Filtrar, ordenar e imprimir com lambdas
        Console.WriteLine("\n===== SERVIÇOS DE ESTÉTICA POR ANO =====");

        Func<Servico, bool> filtrarEstetica = item => item.Categoria == "Estética";
        Action<Servico> imprimirResumo = item => Console.WriteLine($"{item.AnoCriacao} - {item.Nome} ({item.CodigoServico})");

        List<Servico> filtrados = new List<Servico>();

        foreach (Servico servico in servicosCarregados)
        {
            if (filtrarEstetica(servico))
            {
                filtrados.Add(servico);
            }
        }

        // Ordenar pelo ano de criação antes de imprimir
        filtrados.Sort((a, b) => a.AnoCriacao.CompareTo(b.AnoCriacao));

        foreach (Servico servico in filtrados)
        {
            imprimirResumo(servico);
        }
    }

    // Buscar o serviço pelo código e devolver o resultado da consulta
    public static ResultadoDisponibilidade? BuscarPorCodigo(List<Servico> servicos, string codigo)
    {
        foreach (Servico servico in servicos)
        {
            if (servico.CodigoServico == codigo)
            {
                EstadoDisponibilidade estado;

                if (servico.PodeAgendar())
                {
                    estado = EstadoDisponibilidade.Disponivel;
                }
                else if (servico is ServicoEstetica)
                {
                    estado = EstadoDisponibilidade.EmAtendimento;
                }
                else
                {
                    estado = EstadoDisponibilidade.Reservado;
                }

                return new ResultadoDisponibilidade(servico.CodigoServico, servico.Nome, estado);
            }
        }

        // Devolver nulo quando o código não existir
        return null;
    }
}
