using GerenciadorDeNoticias.Models.ViewModels;

namespace GerenciadorDeNoticias.Application.Interfaces.IServices
{
    public interface INoticiasServices
    {
        Task<IEnumerable<NoticiaListViewModel>> GetAllAsync();
        Task<bool> CreateAsync(NoticiaViewModel viewModel, int userID);
        Task<bool> UpdateAsync(NoticiaViewModel viewModel);
        Task<NoticiaViewModel> GetNoticiaByIdAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
