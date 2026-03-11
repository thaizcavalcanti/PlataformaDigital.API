using PlataformaDigital.Domain.Enum;

namespace PlataformaDigital.Domain.Entities;

public class Assinante
{
    public Guid Id { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DataInicioAssinatura { get; set; }
    public PlanoAssinatura Plano { get; set; }
    public decimal ValorMensal { get; set; }
    public StatusAssinatura Status { get; set; }
}
