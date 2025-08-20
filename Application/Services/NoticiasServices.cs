using GerenciadorDeNoticias.Application.Interfaces.IRepository;
using GerenciadorDeNoticias.Application.Interfaces.IServices;
using GerenciadorDeNoticias.Models.Entities;
using GerenciadorDeNoticias.Models.ViewModels;

namespace GerenciadorDeNoticias.Application.Services
{
    public class NoticiasServices(INoticiasRepository noticiasRepository) : INoticiasServices
    {

        #region public async Task<IEnumerable<NoticiaListViewModel>> GetAllAsync()
        public async Task<IEnumerable<NoticiaListViewModel>> GetAllAsync()
        {
            return [.. (await noticiasRepository.GetAllAsync()).Select(table => (NoticiaListViewModel)table)];
        }
        #endregion

        #region public async Task<bool> CreateAsync(NoticiaViewModel noticiaViewModel, int userID)
        public async Task<bool> CreateAsync(NoticiaViewModel noticiaViewModel, int userID)
        {

            if(await noticiasRepository.TituloExistsAsync(noticiaViewModel.Titulo!))
                return false;

            var noticia = new Noticia
            {
                Titulo = noticiaViewModel.Titulo,
                Texto = noticiaViewModel.Texto,
                NoticiaTags = noticiaViewModel.SelectedTags?.Select(tagId => new NoticiaTag { TagId = tagId }).ToList() ?? [],
                UsuarioId = userID
            };

            return await noticiasRepository.CreateAsync(noticia);

        }
        #endregion

        #region public async Task<bool> UpdateAsync(NoticiaViewModel noticiaViewModel)
        public async Task<bool> UpdateAsync(NoticiaViewModel noticiaViewModel)
        {
            
            if(await noticiasRepository.TituloExistsInAnotherNoticiaAsync(noticiaViewModel.Id, noticiaViewModel.Titulo!)) 
                return false;

            var noticiaEntity = await noticiasRepository.GetByIdWithTagsAsync(noticiaViewModel.Id) ?? throw new KeyNotFoundException("Notícia não encontrada.");

            noticiaEntity.Titulo = noticiaViewModel.Titulo;
            noticiaEntity.Texto = noticiaViewModel.Texto;

            noticiaEntity.NoticiaTags.Clear();

            if (noticiaViewModel.SelectedTags != null)
            {
                foreach (var tagId in noticiaViewModel.SelectedTags)
                {
                    noticiaEntity.NoticiaTags.Add(new NoticiaTag { TagId = tagId });
                }
            }

            return await noticiasRepository.UpdateAsync(noticiaEntity);

        }
        #endregion

        #region public async Task<NoticiaViewModel> GetNoticiaByIdAsync(int id)
        public async Task<NoticiaViewModel> GetNoticiaByIdAsync(int id)
        {
            return await noticiasRepository.GetNoticiaByIdAsync(id);
        }
        #endregion

        #region public Task<bool> RemoveAsync(int id)
        public async Task<bool> RemoveAsync(int id)
        {

            var noticiaToDelete = await noticiasRepository.GetNoticiaByIdAsync(id);

            return await noticiasRepository.RemoveAsync(noticiaToDelete);

        }
        #endregion

    }
}
