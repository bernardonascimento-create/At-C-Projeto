using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe12;

public class Exercicio12
{
    public static void Executar()
    {
        ServicoHospedagem hospedagem = new ServicoHospedagem("Hospedagem Diária", "Hospedagem", 2023, "1234567890123", DateTime.Now.AddDays(5));

        hospedagem.PetsHospedados = 4;
        Console.WriteLine($"Pets hospedados: {hospedagem.PetsHospedados} de {hospedagem.CapacidadeMaxima}");

        // Tentar um valor negativo
        hospedagem.PetsHospedados = -3;
        Console.WriteLine($"Após tentar -3: {hospedagem.PetsHospedados} de {hospedagem.CapacidadeMaxima}");

        // Tentar um valor acima da capacidade
        hospedagem.PetsHospedados = 15;
        Console.WriteLine($"Após tentar 15: {hospedagem.PetsHospedados} de {hospedagem.CapacidadeMaxima}");

        // A capacidade não pode mais ser alterada
        // hospedagem.CapacidadeMaxima = 50;

        Console.WriteLine(hospedagem.DescreverDisponibilidade());
    }
}
