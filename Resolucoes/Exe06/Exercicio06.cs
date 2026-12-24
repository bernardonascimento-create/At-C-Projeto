namespace PetShops.Resolucoes.Exe06;

public class Exercicio06
{
    public static void Executar()
    {
        Console.WriteLine("===== SERVIÇO COMO OBJETO =====");

        // Criar o serviço pelo construtor
        Servico servico = new Servico("Banho e Tosa Completo", "Estética", 2024, "0127893456787");
        Console.WriteLine(servico);

        // Tentar definir um ano futuro
        servico.AnoCriacao = DateTime.Now.Year + 1;
        Console.WriteLine($"Após tentar um ano futuro: {servico}");

        // Definir um ano válido
        servico.AnoCriacao = 2025;
        Console.WriteLine($"Após definir um ano válido: {servico}");
    }
}
