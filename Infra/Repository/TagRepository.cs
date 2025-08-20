using GerenciadorDeNoticias.Application.Interfaces;
using GerenciadorDeNoticias.Application.Interfaces.IRepository;
using GerenciadorDeNoticias.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeNoticias.Infra.Repository
{
    public class TagRepository(IAppDbContext dbContext, ILogger<TagRepository> logger) : ITagRepository
    {
        private bool _success = false;

        #region public async Task<bool> CreateAsync(Tag tag)
        public async Task<bool> CreateAsync(Tag tag)
        {

            try
            {

                dbContext.Tags.Add(tag);
                _success = await dbContext.SaveChangesAsync() > 0;

            }
            catch (Exception ex)
            {

                _success = false;
                logger.LogError(ex, "Erro ao criar tag '{Descrição}'.", tag.Descricao);
            }

            return _success;

        }
        #endregion

        #region public async Task<bool> UpdateAsync(Tag tag)
        public async Task<bool> UpdateAsync(Tag tag)
        {
            dbContext.Update(tag);
            return await dbContext.SaveChangesAsync() > 0;
        }
        #endregion

        #region public async Task<bool> RemoveAsync(Tag tag)
        public async Task<bool> RemoveAsync(Tag tag)
        {
            dbContext.Remove(tag);
            return await dbContext.SaveChangesAsync() > 0;
        }
        #endregion

        #region public async Task<bool> DescricaoExistsInAnotherTagAsync(int id, string descricao)
        public async Task<bool> DescricaoExistsInAnotherTagAsync(int id, string descricao)
        {
            return await dbContext.Tags.AnyAsync(t => t.Descricao!.ToUpper() == descricao.ToUpper() && t.Id != id);
        }
        #endregion

        #region public async Task<bool> TagExistsAsync(string descricao) 
        public async Task<bool> TagExistsAsync(string descricao) => await dbContext.Tags.AnyAsync(t => t.Descricao!.ToLower() == descricao!.ToLower());
        #endregion

        #region public async Task<bool> TagExistsAsync(int id) 
        public async Task<bool> TagExistsAsync(int id) => await dbContext.Tags.AnyAsync(t => t.Id == id);
        #endregion

        #region public async Task<Tag> GetTagByIdAsync(int id)
        public async Task<Tag> GetTagByIdAsync(int id)
        {
            return (await dbContext.Tags.FirstOrDefaultAsync(m => m.Id == id))!;
        }
        #endregion

        #region public async Task<IEnumerable<Tag>> GetAllAsync()
        public async Task<IEnumerable<Tag>> GetAllAsync()
        {
            try
            {
                return await dbContext.Tags.AsNoTracking().OrderBy(t => t.Descricao).ToListAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro ao recuperar a lista de Tags de Notícias.");
                return [];
            }
        }
        #endregion

    }
}
