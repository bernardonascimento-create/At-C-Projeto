namespace PetShops.Resolucoes.Exe03;

public class Exercicio03
{
    public static void Executar()
    {
        const decimal ValorPorDia = 10.00m;
        const int Sentinela = -1;

        Console.WriteLine("===== PENALIDADE POR ATRASO =====");
        Console.WriteLine($"Digite {Sentinela} nos dias de atraso para encerrar.");

        // Ler o primeiro valor antes do laço 
        Console.Write("\nDias de atraso: ");
        int diasAtraso = int.Parse(Console.ReadLine());

        // Repetir o cálculo até receber o valor sentinela
        while (diasAtraso != Sentinela)
        {
            Console.Write("Atrasos anteriores: ");
            int atrasosAnteriores = int.Parse(Console.ReadLine());

            // Valor fixo por dia de atraso
            decimal penalidade = diasAtraso * ValorPorDia;

            // Dobrado quando o tutor já teve dois ou mais atrasos anteriores
            if (atrasosAnteriores >= 2)
            {
                penalidade = penalidade * 2;
            }

            // Classificação do tutor em uma de três situações
            string situacao;

            if (atrasosAnteriores >= 3 || diasAtraso > 30)
            {
                situacao = "suspenso";
            }
            else if (atrasosAnteriores >= 1 || diasAtraso > 7)
            {
                situacao = "em alerta";
            }
            else
            {
                situacao = "regular";
            }

            Console.WriteLine($"Penalidade: R$ {penalidade:F2}");
            Console.WriteLine($"Situação: {situacao}");

            // Ler o próximo tutor
            Console.Write("\nDias de atraso: ");
            diasAtraso = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Cálculo de penalidades encerrado.");
    }
}
