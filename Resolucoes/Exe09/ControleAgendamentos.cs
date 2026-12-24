using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe09;

public class ControleAgendamentos
{
    // Lista dos serviços já marcados como em uso
    public List<Servico> ServicosEmUso = new List<Servico>();

    public void Agendar(Servico servico)
    {
        // Lançar a exceção quando o serviço já estiver em uso
        if (ServicosEmUso.Contains(servico))
        {
            throw new AtendimentoJaAgendadoException($"O serviço {servico.CodigoServico} já está em uso.");
        }

        ServicosEmUso.Add(servico);
        Console.WriteLine($"Serviço {servico.CodigoServico} agendado.");
    }
}
