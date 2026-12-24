namespace PetShops.Resolucoes.Exe13;

public class Exercicio13
{
    private static int _acoesDoDia = 0;

    public static void Executar()
    {
        SistemaPetShop sistema = new SistemaPetShop();

        // Inscrever os dois handlers no evento
        sistema.ItemProcessado += GravarLog;
        sistema.ItemProcessado += AtualizarContador;

        sistema.ExecutarMenu();
    }

    // Handler 1: gravar a ação em um arquivo de log
    private static void GravarLog(object? sender, ItemProcessadoEventArgs e)
    {
        string linha = $"{e.Momento:dd/MM/yyyy HH:mm:ss} - Agendamento do serviço {e.Item.CodigoServico} ({e.Item.Nome})";
        File.AppendAllText("log_acoes.txt", linha + Environment.NewLine);
        Console.WriteLine("[Log] Ação gravada em log_acoes.txt.");
    }

    // Handler 2: contar as ações registradas no dia
    private static void AtualizarContador(object? sender, ItemProcessadoEventArgs e)
    {
        _acoesDoDia++;
        Console.WriteLine($"[Contador] Ações registradas hoje: {_acoesDoDia}");
    }
}
