namespace PetShops.Resolucoes.Exe04;

public class Exercicio04
{
    public static void Executar()
    {
        Console.WriteLine("===== LEITURA DOS SERVIÇOS =====");
        Console.WriteLine("Digite uma linha por serviço no formato Nome;Categoria;AnoCriacao;CodigoServico");
        Console.WriteLine("Deixe a linha vazia para encerrar.");

        // Ler a primeira linha antes do laço
        string? linha = Console.ReadLine();
        int numeroLinha = 1;

        // Repetir a leitura até receber uma linha vazia
        while (!string.IsNullOrEmpty(linha))
        {
            // Separar a linha em partes
            string[] partes = linha.Split(';');

            // Verificar se a linha tem os quatro campos
            if (partes.Length < 4)
            {
                Console.WriteLine($"Erro na linha {numeroLinha}: esperados 4 campos (Nome;Categoria;AnoCriacao;CodigoServico), mas foram encontrados {partes.Length}.");
            }
            else
            {
                // Resumo formatado com os quatro atributos
                Console.WriteLine($"Serviço: {partes[0]} | Categoria: {partes[1]} | Ano de criação: {partes[2]} | Código: {partes[3]}");
            }

            // Ler a próxima linha
            linha = Console.ReadLine();
            numeroLinha++;
        }

        Console.WriteLine("Leitura encerrada.");
    }
}
