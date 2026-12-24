using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe09;

public class Exercicio09
{
    public static void Executar()
    {
        ControleAgendamentos controle = new ControleAgendamentos();
        ServicoEstetica estetica = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2024, "7891234567890", "Corredor A - Posição 3");

        // Tentar usar o mesmo serviço duas vezes
        try
        {
            controle.Agendar(estetica);
            controle.Agendar(estetica);
        }
        catch (AtendimentoJaAgendadoException ex)
        {
            Console.WriteLine($"Erro: {ex.Message} Escolha outro serviço.");
        }
        finally
        {
            Console.WriteLine("Tentativa de agendamento concluída.");
        }

        // Validar códigos com o padrão TryXxx
        string[] entradas = { "7891234567890", "12345", "78912345678AB" };

        foreach (string entrada in entradas)
        {
            if (TryValidarCodigo(entrada, out string codigo))
            {
                Console.WriteLine($"Código {codigo} válido.");
            }
            else
            {
                Console.WriteLine($"Código {entrada} inválido: deve ter exatamente 13 números.");
            }
        }
    }

    // Validar se o código tem exatamente 13 caracteres numéricos
    public static bool TryValidarCodigo(string entrada, out string codigo)
    {
        codigo = "";

        if (entrada.Length != 13)
        {
            return false;
        }

        foreach (char caractere in entrada)
        {
            if (!char.IsDigit(caractere))
            {
                return false;
            }
        }

        codigo = entrada;
        return true;
    }
}
