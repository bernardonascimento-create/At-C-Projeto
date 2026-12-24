using PetShops.Resolucoes.Exe07;

namespace PetShops.Resolucoes.Exe11;

// Guardar os dois subtipos separados para salvar no arquivo JSON
public class DadosServicos
{
    public List<ServicoEstetica> Esteticas { get; set; } = new List<ServicoEstetica>();
    public List<ServicoHospedagem> Hospedagens { get; set; } = new List<ServicoHospedagem>();
}
