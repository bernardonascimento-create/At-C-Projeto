using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe13;

// Dados enviados junto com o evento ItemProcessado
public class ItemProcessadoEventArgs : EventArgs
{
    public Servico Item { get; }
    public DateTime Momento { get; }

    public ItemProcessadoEventArgs(Servico item, DateTime momento)
    {
        Item = item;
        Momento = momento;
    }
}
