namespace PetShops.Resolucoes.Exe02;

public class Exercicio02
{
    public static void Executar()
    {
        int diaInicial = 340;
        int diaFinal = 356;
        bool datasValidas = diaFinal >= diaInicial;
        int diasPassados = diaFinal - diaInicial;
        Console.WriteLine($"Datas válidas: {datasValidas}");
        Console.WriteLine($"Dias que se passaram: {diasPassados}");
    }
}
