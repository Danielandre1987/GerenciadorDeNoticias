using GerenciadorDeNoticias.Models.Entities;

namespace GerenciadorDeNoticias.Application.Interfaces.IRepository
{
    public interface ITagRepository
    {
        Task<bool> CreateAsync(Tag tag);
        Task<bool> UpdateAsync(Tag tag);
        Task<bool> RemoveAsync(Tag tag);
        Task<bool> DescricaoExistsInAnotherTagAsync(int id, string descricao);
        Task<bool> TagExistsAsync(string descricao);
        Task<bool> TagExistsAsync(int id);
        Task<Tag> GetTagByIdAsync(int id);
        Task<IEnumerable<Tag>> GetAllAsync();

    }
}
