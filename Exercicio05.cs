namespace PetShops.Resolucoes.Exe05;

public class Exercicio05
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
            // Separar a linha em suas quatro partes
            var dados = ParsearLinha(linha);

            if (dados == null)
            {
                Console.WriteLine($"Erro na linha {numeroLinha}: esperados 4 campos (Nome;Categoria;AnoCriacao;CodigoServico).");
            }
            else
            {
                // Mostrar o resumo completo
                Console.WriteLine(FormatarResumo(dados.Value));

                // Mostrar o resumo sem o identificador único
                Console.WriteLine(FormatarResumo(dados.Value, false));
            }

            // Ler a próxima linha
            linha = Console.ReadLine();
            numeroLinha++;
        }

        Console.WriteLine("Leitura encerrada.");
    }

    // Separar a linha e devolver as quatro partes em uma tupla
    public static (string Nome, string Categoria, string AnoCriacao, string CodigoServico)? ParsearLinha(string linha)
    {
        string[] partes = linha.Split(';');

        // Devolver nulo quando a linha tiver menos de quatro campos
        if (partes.Length < 4)
        {
            return null;
        }

        return (partes[0], partes[1], partes[2], partes[3]);
    }

    // Resumo com os quatro atributos
    public static string FormatarResumo((string Nome, string Categoria, string AnoCriacao, string CodigoServico) dados)
    {
        return $"Serviço: {dados.Nome} | Categoria: {dados.Categoria} | Ano de criação: {dados.AnoCriacao} | Código: {dados.CodigoServico}";
    }

    // Sobrecarga: Resumo com ou sem o identificador único
    public static string FormatarResumo((string Nome, string Categoria, string AnoCriacao, string CodigoServico) dados, bool incluirCodigo)
    {
        if (incluirCodigo)
        {
            return FormatarResumo(dados);
        }

        return $"Serviço: {dados.Nome} | Categoria: {dados.Categoria} | Ano de criação: {dados.AnoCriacao}";
    }
}
