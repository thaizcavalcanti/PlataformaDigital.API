namespace PlataformaDigital.API.Models.Requests;

public record CriarAssinanteRequest(
    string NomeCompleto,
    string Email,
    DateTime DataInicioAssinatura,
    int Plano,
    decimal ValorMensal);
