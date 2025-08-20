using GerenciadorDeNoticias.Models.Entities;

namespace GerenciadorDeNoticias.Application.Interfaces.IRepository
{
    public interface INoticiasRepository
    {
        Task<IEnumerable<Noticia>> GetAllAsync();
        Task<bool> CreateAsync(Noticia noticia);
        Task<bool> UpdateAsync(Noticia noticia);
        Task<bool> RemoveAsync(Noticia noticia);
        Task<Noticia> GetNoticiaByIdAsync(int id);
        Task<Noticia?> GetByIdWithTagsAsync(int id);
        Task<bool> TituloExistsInAnotherNoticiaAsync(int id, string titulo);
        Task<bool> TituloExistsAsync(string titulo);
    }
}
