using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProdottiApi.DTOs;
using ProdottiApi.Interfaces;
using ProdottiApi.Mapping;
using ProdottiApi.Models;
using ProdottiApi.Services;

namespace ProdottiApi.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProdottiController (IProdottoService prodottoService) : ControllerBase
{
    private readonly IProdottoService _service = prodottoService;

    [HttpGet]
    [ProducesResponseType(typeof(List<ProdottoDTO>), 200)]
    public ActionResult<List<ProdottoDTO>> GetAll([FromQuery] string? categoria)
    {
        var prodotti = _service.GetAll();
        if (!string.IsNullOrEmpty(categoria))
            prodotti = [.. prodotti
                .Where(p => p.Categoria
                    .Equals(categoria,
                    StringComparison
                    .OrdinalIgnoreCase))];
        return Ok(prodotti
            .Select(p => p.ToDto())
            .ToList());
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProdottoDTO), 200)]
    [ProducesResponseType(404)]
    public ActionResult<Prodotto> GetById(int id)
    {
        var p = _service.GetById(id);
        return p is null
            ? NotFound()
            : Ok(p.ToDto());
    }

    [HttpGet("search")]
    [ProducesResponseType(typeof(ProdottoDTO), 200)]
    [ProducesResponseType(404)]
    public ActionResult<Prodotto> GetByName(string name)
    {
        var p = _service.GetAll().Where(p => p.Nome.ToLower().Contains(name));
        return p is null
            ? NotFound()
            : Ok(p.Select(p => p.ToDto())
            .ToList());
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProdottoDTO), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public ActionResult<ProdottoDTO> Create(CreateProdottoDTO prodotto)
    {
        var nuovo = _service.Add(prodotto.ToEntity());
        return CreatedAtAction(
            nameof(GetById),
            new { id = nuovo.Id },
            nuovo);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public IActionResult Delete(int id)
        => _service.Delete(id)
            ? NoContent()
            : NotFound();

    [HttpPut]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public ActionResult<UpdateProdottoDto> Update(ProdottoDTO prodottoDTO)
    {
        var entity = _service.GetById(prodottoDTO.Id);
        if (entity is null) return NotFound();
        var updatedEntity = new Prodotto(
            entity.Id,
            prodottoDTO.Nome,
            prodottoDTO.Prezzo,
            prodottoDTO.Categoria
        );
        _service.Delete(entity.Id);
        var addedProd = _service.Add(updatedEntity);

        return CreatedAtAction(
            nameof(Update), addedProd.ToUpdateDto());
    }
}
