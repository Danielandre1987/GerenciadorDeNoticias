using GerenciadorDeNoticias.Application.Interfaces;
using GerenciadorDeNoticias.Application.Interfaces.IRepository;
using GerenciadorDeNoticias.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeNoticias.Infra.Repository
{
    public class NoticiasRepository(IAppDbContext dbContext, ILogger<NoticiasRepository> logger) : INoticiasRepository
    {
        private bool _success = false;

        #region  public async Task<IEnumerable<Noticia>> GetAllAsync()
        public async Task<IEnumerable<Noticia>> GetAllAsync()
        {

            return await dbContext.Noticias!
            .AsNoTracking()
            .Include(n => n.NoticiaTags!).ThenInclude(nt => nt.Tag)
            .OrderByDescending(n => n.Id)
            .ToListAsync();

        }
        #endregion

        #region  public async Task<bool> CreateAsync(Noticia noticia)
        public async Task<bool> CreateAsync(Noticia noticia)
        {

            try
            {

                dbContext.Noticias.Add(noticia);
                _success = await dbContext.SaveChangesAsync() > 0;

            }
            catch (Exception ex)
            {

                _success = false;
                logger.LogError(ex, "Erro ao criar notícia '{Titulo}'.", noticia.Titulo);
            }

            return _success;

        }
        #endregion

        #region public async Task<Noticia?> GetByIdWithTagsAsync(int id)
        public async Task<Noticia?> GetByIdWithTagsAsync(int id)
        {
            return await dbContext.Noticias.Include(n => n.NoticiaTags).FirstOrDefaultAsync(n => n.Id == id);
        }
        #endregion

        #region public async Task<bool> UpdateAsync(Noticia noticia)
        public async Task<bool> UpdateAsync(Noticia noticia)
        {
            dbContext.Update(noticia);
            return await dbContext.SaveChangesAsync() > 0;
        }
        #endregion

        #region public async Task<bool> RemoveAsync(Noticia noticia)
        public async Task<bool> RemoveAsync(Noticia noticia)
        {
            dbContext.Remove(noticia);
            return await dbContext.SaveChangesAsync() > 0;
        }
        #endregion

        #region public async Task<Noticia> GetNoticiaByIdAsync(int id)
        public async Task<Noticia> GetNoticiaByIdAsync(int id)
        {

            var noticia = await dbContext.Noticias.Include(n => n.NoticiaTags)!
                       .ThenInclude(nt => nt.Tag)
                       .FirstOrDefaultAsync(n => n.Id == id);

            return noticia!;
        }
        #endregion

        #region public async Task<bool> TituloExistsInAnotherNoticiaAsync(int id, string titulo)
        public async Task<bool> TituloExistsInAnotherNoticiaAsync(int id, string titulo)
        {
            return await dbContext.Noticias.AnyAsync(n => n.Titulo!.ToUpper() == titulo.ToUpper() && n.Id != id);
        }
        #endregion

        #region public async Task<bool> TituloExistsAsync(string titulo)
        public async Task<bool> TituloExistsAsync(string titulo)
        {
            return await dbContext.Noticias.AnyAsync(n => n.Titulo!.ToUpper() == titulo.ToUpper());
        }
        #endregion

    }
}
