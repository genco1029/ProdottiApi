using ProdottiApi.Models;
using ProdottiApi.DTOs;

namespace ProdottiApi.Mapping;

public static class ProdottoMapping
{
    public static ProdottoDTO ToDto(this Prodotto prodotto)
    {
        return new ProdottoDTO(
            prodotto.Id,
            prodotto.Nome,
            prodotto.Prezzo,
            prodotto.Categoria
        );
    }

    public static UpdateProdottoDto ToUpdateDto(this Prodotto prodotto)
    {
        return new UpdateProdottoDto()
        {
            Nome = prodotto.Nome,
            Prezzo = prodotto.Prezzo,
            Categoria = prodotto.Categoria
        };
    }

    public static Prodotto ToEntity(this CreateProdottoDTO dto) =>
        new(0, dto.Nome, dto.Prezzo, dto.Categoria);

    public static Prodotto ToEntity(this UpdateProdottoDto dto) =>
        new(0, dto.Nome, dto.Prezzo ?? -1m, dto.Categoria);
}
