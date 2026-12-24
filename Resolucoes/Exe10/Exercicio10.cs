using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe10;

public class Exercicio10
{
    public static void Executar()
    {
        // Criar alguns serviços de estética
        ServicoEstetica estetica1 = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2024, "7891234567890", "Corredor 1 - Posição 1");
        ServicoEstetica estetica2 = new ServicoEstetica("Hidratação de Pelos", "Estética", 2025, "7891234567891", "Corredor 2 - Posição 3");
        ServicoEstetica estetica3 = new ServicoEstetica("Corte de Unhas", "Estética", 2023, "7891234567892", "Corredor 3 - Posição 4");

        // Espaço físico com 3 corredores e 4 posições
        string[,] espaco = new string[3, 4];

        // Deixar todas as posições vazias
        for (int corredor = 0; corredor < espaco.GetLength(0); corredor++)
        {
            for (int posicao = 0; posicao < espaco.GetLength(1); posicao++)
            {
                espaco[corredor, posicao] = "";
            }
        }

        // Preencher algumas posições com o código dos serviços
        espaco[0, 0] = estetica1.CodigoServico;
        espaco[1, 2] = estetica2.CodigoServico;
        espaco[2, 3] = estetica3.CodigoServico;

        // Buscar um código que existe e um que não existe
        string[] codigosBuscados = { "7891234567891", "1111111111111" };

        foreach (string codigo in codigosBuscados)
        {
            (int corredor, int posicao) = BuscarCodigo(espaco, codigo);

            if (corredor == -1)
            {
                Console.WriteLine($"Código {codigo} não existe no espaço físico.");
            }
            else
            {
                Console.WriteLine($"Código {codigo} encontrado no corredor {corredor + 1}, posição {posicao + 1}.");
            }
        }
    }

    // Percorrer a matriz inteira e devolver a posição do código
    public static (int Corredor, int Posicao) BuscarCodigo(string[,] espaco, string codigo)
    {
        for (int corredor = 0; corredor < espaco.GetLength(0); corredor++)
        {
            for (int posicao = 0; posicao < espaco.GetLength(1); posicao++)
            {
                if (espaco[corredor, posicao] == codigo)
                {
                    return (corredor, posicao);
                }
            }
        }

        // Devolver -1 quando o código não existir
        return (-1, -1);
    }
}
