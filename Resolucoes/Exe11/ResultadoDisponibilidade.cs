namespace PetShops.Resolucoes.Exe11;

// Resultado imutável de uma consulta de disponibilidade
public record ResultadoDisponibilidade(string CodigoServico, string Nome, EstadoDisponibilidade Estado);
