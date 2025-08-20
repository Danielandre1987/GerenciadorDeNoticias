using GerenciadorDeNoticias.Application.Interfaces.IRepository;
using GerenciadorDeNoticias.Application.Interfaces.IServices;
using GerenciadorDeNoticias.Models.Entities;
using GerenciadorDeNoticias.Models.ViewModels;

namespace GerenciadorDeNoticias.Application.Services
{
    public class TagServices(ITagRepository tagRepository) : ITagServices
    {

        #region public async Task<bool> CreateAsync(TagViewModel tagViewModel)
        public async Task<bool> CreateAsync(TagViewModel tagViewModel) => await tagRepository.CreateAsync(new Tag { Descricao = tagViewModel.Descricao });
        #endregion

        #region Task<bool> UpdateAsync(TagViewModel tagViewModel)
        public async Task<bool> UpdateAsync(TagViewModel tagViewModel)
        {

            if (await tagRepository.DescricaoExistsInAnotherTagAsync(tagViewModel.Id, tagViewModel.Descricao!))
                return false;

            var tag = new Tag
            {
                Id = tagViewModel.Id,
                Descricao = tagViewModel.Descricao
            };

            return await tagRepository.UpdateAsync(tag);

        }
        #endregion

        #region Task<bool> RemoveAsync(TagViewModel tagViewModel)
        public async Task<bool> RemoveAsync(TagViewModel tagViewModel)
        {

            var tagToDelete = await tagRepository.GetTagByIdAsync(tagViewModel.Id);    
            return await tagRepository.RemoveAsync(tagToDelete);

        }
        #endregion

        #region public async Task<bool> TagExistsAsync(string descricao)
        public async Task<bool> TagExistsAsync(string descricao)
        {
            return await tagRepository.TagExistsAsync(descricao);
        }
        #endregion

        #region public async Task<bool> TagExistsAsync(int id = 0)
        public async Task<bool> TagExistsAsync(int id = 0)
        {
            return await tagRepository.TagExistsAsync(id);
        }
        #endregion

        #region public Task<TagViewModel> GetTagByIdAsync(int id = 0)
        public async Task<TagViewModel> GetTagByIdAsync(int id = 0)
        {
            return await tagRepository.GetTagByIdAsync(id);
        }
        #endregion

        #region public async Task<IEnumerable<TagViewModel>> GetAllAsync()
        public async Task<IEnumerable<TagViewModel>> GetAllAsync() => [.. (await tagRepository.GetAllAsync()).Select(table => (TagViewModel)table)];
        #endregion

    }
}
