using GerenciadorDeNoticias.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace GerenciadorDeNoticias.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Usuario> Usuarios { get; set; }
        DbSet<Tag> Tags { get; set; }
        DbSet<Noticia> Noticias { get; set; }
        DbSet<NoticiaTag> NoticiaTags { get; set; }
        EntityEntry<TEntity> Update<TEntity>(TEntity entity) where TEntity : class;
        EntityEntry<TEntity> Remove<TEntity>(TEntity entity) where TEntity : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
