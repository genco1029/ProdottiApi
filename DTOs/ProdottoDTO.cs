using System.ComponentModel.DataAnnotations;

namespace ProdottiApi.DTOs;

public record ProdottoDTO(int Id, string Nome, decimal Prezzo, string Categoria);

public record CreateProdottoDTO
{
    [Required(ErrorMessage = "Il nome è obbligatorio")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Il nome deve essere compreso tra 2 e 100 caratteri.")]
    public string Nome { get; init; } = string.Empty;

    [Range(0.01, 999999.99, ErrorMessage = "Prezzo tra 0.01 e 999999.99")]
    public decimal Prezzo { get; init; }

    [Required(ErrorMessage = "La categoria è obbligatoria.")]
    public string Categoria { get; init; } = string.Empty;
}

public record UpdateProdottoDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? Nome { get; init; }

    [Range(0.01, 99999.99)]
    public decimal? Prezzo { get; init; }

    public string? Categoria { get; init; }
}
