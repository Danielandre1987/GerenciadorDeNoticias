using GerenciadorDeNoticias.Models.ViewModels;

namespace GerenciadorDeNoticias.Application.Interfaces.IServices
{
    public interface ITagServices
    {
        Task<bool> CreateAsync(TagViewModel tagViewModel);
        Task<bool> UpdateAsync(TagViewModel tagViewModel);
        Task<bool> RemoveAsync(TagViewModel tagViewModel);

        Task<bool> TagExistsAsync(string descricao);
        Task<bool> TagExistsAsync(int id = 0);

        Task<TagViewModel> GetTagByIdAsync(int id = 0);
        Task<IEnumerable<TagViewModel>> GetAllAsync();
    }
}
