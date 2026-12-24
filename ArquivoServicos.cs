using System.Text.Json;
using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe11;

public class ArquivoServicos
{
    // Salvar todos os serviços em um arquivo JSON
    public static void Salvar(List<Servico> servicos, string caminho)
    {
        DadosServicos dados = new DadosServicos();

        // Separar os serviços pelo subtipo
        foreach (Servico servico in servicos)
        {
            if (servico is ServicoEstetica estetica)
            {
                dados.Esteticas.Add(estetica);
            }
            else if (servico is ServicoHospedagem hospedagem)
            {
                dados.Hospedagens.Add(hospedagem);
            }
        }

        // O using fecha o arquivo ao final do bloco
        using (FileStream stream = File.Create(caminho))
        {
            JsonSerializer.Serialize(stream, dados);
        }
    }

    // Ler o arquivo JSON e reconstruir a lista em memória
    public static List<Servico> Carregar(string caminho)
    {
        List<Servico> servicos = new List<Servico>();

        // O using fecha o arquivo ao final do bloco
        using (FileStream stream = File.OpenRead(caminho))
        {
            DadosServicos? dados = JsonSerializer.Deserialize<DadosServicos>(stream);

            if (dados != null)
            {
                servicos.AddRange(dados.Esteticas);
                servicos.AddRange(dados.Hospedagens);
            }
        }

        return servicos;
    }
}
