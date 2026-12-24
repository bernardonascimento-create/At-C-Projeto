using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe08;

public class CoordenadorServicos
{
    // Lista com os dois subtipos misturados
    public List<Servico> Servicos = new List<Servico>();

    // Evento disparado quando um serviço está indisponível
    public event Action<Servico>? NotificarIndisponibilidade;

    // Percorrer a lista sem verificar o tipo de cada serviço
    public void Percorrer()
    {
        foreach (Servico servico in Servicos)
        {
            Console.WriteLine($"{servico.Nome}: {servico.DescreverDisponibilidade()}");

            if (servico.PodeAgendar() == false)
            {
                // Avisar quem estiver inscrito no evento
                NotificarIndisponibilidade?.Invoke(servico);
            }
        }
    }
}
