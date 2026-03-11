namespace PlataformaDigital.API.Models.Requests;

public record EditarAssinanteRequest(
    string NomeCompleto,
    string Email,
    DateTime DataInicioAssinatura,
    int Plano,
    decimal ValorMensal);
