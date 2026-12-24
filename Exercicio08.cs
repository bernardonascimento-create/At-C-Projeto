using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe08;

public class Exercicio08
{
    public static void Executar()
    {
        CoordenadorServicos coordenador = new CoordenadorServicos();

        // Criar dois serviços de cada subtipo
        ServicoEstetica estetica1 = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2024, "7891234567890", "Corredor A - Posição 3");
        ServicoEstetica estetica2 = new ServicoEstetica("Hidratação de Pelos", "Estética", 2025, "7891234567891", "Corredor B - Posição 1");
        estetica2.EstacaoOcupada = true;

        ServicoHospedagem hospedagem1 = new ServicoHospedagem("Hospedagem Diária", "Hospedagem", 2023, "1234567890123", DateTime.Now.AddDays(5));
        ServicoHospedagem hospedagem2 = new ServicoHospedagem("Hospedagem Fim de Semana", "Hospedagem", 2022, "1234567890124", DateTime.Now.AddDays(-2));

        // Adicionar os serviços na lista
        coordenador.Servicos.Add(estetica1);
        coordenador.Servicos.Add(hospedagem1);
        coordenador.Servicos.Add(estetica2);
        coordenador.Servicos.Add(hospedagem2);

        // Inscrever o handler antes de percorrer a lista
        coordenador.NotificarIndisponibilidade += AvisarIndisponibilidade;

        coordenador.Percorrer();
    }

    // Imprimir um aviso com o identificador do serviço
    public static void AvisarIndisponibilidade(Servico servico)
    {
        Console.WriteLine($"Aviso: o serviço {servico.CodigoServico} está indisponível.");
    }
}
