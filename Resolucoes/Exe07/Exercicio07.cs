namespace PetShops.Resolucoes.Exe07;

public class Exercicio07
{
    public static void Executar()
    {
        // Criar um serviço de cada subtipo
        ServicoEstetica estetica = new ServicoEstetica("Banho e Tosa Completo", "Estética", 2024, "7891234567890", "Corredor A - Posição 3");
        ServicoHospedagem hospedagem = new ServicoHospedagem("Hospedagem Diária", "Hospedagem", 2023, "1234567890123", DateTime.Now.AddDays(5));

        // Mostrar a disponibilidade de cada um
        Console.WriteLine($"{estetica.DescreverDisponibilidade()} Pode agendar: {estetica.PodeAgendar()}");
        Console.WriteLine($"{hospedagem.DescreverDisponibilidade()} Pode agendar: {hospedagem.PodeAgendar()}");

        // Acessar o atributo próprio com is
        ExibirEstacaoComIs(estetica);
        ExibirEstacaoComIs(hospedagem);

        // Acessar o atributo próprio com as
        ExibirEstacaoComAs(estetica);
        ExibirEstacaoComAs(hospedagem);
    }

    // O is com padrão é mais legível quando a checagem e o uso do subtipo ficam juntos em um único if
    public static void ExibirEstacaoComIs(Servico servico)
    {
        if (servico is ServicoEstetica estetica)
        {
            Console.WriteLine($"{servico.Nome}: estação {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"{servico.Nome}: não é um serviço de estética.");
        }
    }

    // O as com checagem de null é mais legível quando a variável convertida será usada em vários pontos depois da checagem
    public static void ExibirEstacaoComAs(Servico servico)
    {
        ServicoEstetica? estetica = servico as ServicoEstetica;

        if (estetica != null)
        {
            Console.WriteLine($"{servico.Nome}: estação {estetica.EstacaoAtendimento}");
        }
        else
        {
            Console.WriteLine($"{servico.Nome}: não é um serviço de estética.");
        }
    }
}
