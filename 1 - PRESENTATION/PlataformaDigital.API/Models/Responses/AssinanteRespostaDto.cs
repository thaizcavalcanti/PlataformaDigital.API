namespace PlataformaDigital.API.Models.Responses;

public record AssinanteRespostaDto(
    Guid Id,
    string NomeCompleto,
    string Email,
    DateTime DataInicioAssinatura,
    int Plano,
    decimal ValorMensal,
    int Status,
    int TempoAssinaturaMeses);
