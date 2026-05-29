// Controllers/ProdottiV2Controller.cs
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProdottiApi.DTOs;
using ProdottiApi.Helpers;
using ProdottiApi.Interfaces;
using ProdottiApi.Mapping;
using ProdottiApi.Models;
using ProdottiApi.Services;
using System.Text.Json;

[ApiVersion(2.0)]
[Route("api/v{version:apiVersion}/prodotti")]
[ApiController]
public class ProdottiV2Controller : ControllerBase
{
    private readonly IProdottoService _svc;

    public ProdottiV2Controller(IProdottoService svc) => _svc = svc;

    [HttpGet]
    public ActionResult<List<ProdottoDTO>> GetAll([FromQuery] ProdottiParamsQuery query)
    {
        var prodotti = _svc.GetAll();
        var filteredProdotti = prodotti.Where(p =>
                p.Categoria.Equals(
                    query.Categoria,
                    StringComparison
                    .OrdinalIgnoreCase));
        //if (query.MaxPrice.HasValue is not 0 ) filteredProdotti.Where(p => query.MaxPrice < p.Prezzo);
        //if (query.MinPrice is not 0) filteredProdotti.Where(p => query.MinPrice > p.Prezzo);

        // Filtering
        if (!string.IsNullOrEmpty(query.Categoria))
            prodotti = prodotti.Where(p =>
                p.Categoria.Equals(
                    query.Categoria,
                    StringComparison
                    .OrdinalIgnoreCase))
                .ToList();
                
        // Sorting (whitelist!)
        IEnumerable<Prodotto> sorted =
            query.OrderBy?.ToLower() switch
            {
                "prezzo" => prodotti
                .OrderBy(p => p.Prezzo),
                "prezzo desc" => prodotti
                .OrderByDescending(p => p.Prezzo),
                "nome" => prodotti
                .OrderBy(p => p.Nome),
                _ => prodotti
                .OrderBy(p => p.Id)
            };
        var paged = PagedList<Prodotto>.Create(
            sorted, query.Page, query.PageSize
            );
        Response.Headers.Append(
            "X-Pagination",
            JsonSerializer.Serialize(new
            {
                paged.TotalCount,
                paged.PageSize,
                paged.CurrentPage,
                paged.TotalPages,
                paged.HasNext,
                paged.HasPrevious
            }));

        return Ok(paged
            .Select(p => p.ToDto())
            .ToList());
    }
}
