using ProdottiApi.Models;

namespace ProdottiApi.Interfaces;

public interface IProdottoService
{
    List<Prodotto> GetAll();
    Prodotto? GetById(int id);
    Prodotto Add(Prodotto prodotto);
    bool Delete(int id);
}
