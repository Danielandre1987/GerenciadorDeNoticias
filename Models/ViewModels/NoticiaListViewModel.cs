using GerenciadorDeNoticias.Models.Entities;

namespace GerenciadorDeNoticias.Models.ViewModels
{
    public class NoticiaListViewModel
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public List<string> Tags { get; set; } = [];

        public static explicit operator NoticiaListViewModel(Noticia noticia)
        {
            if (noticia == null)
                return new();

            return new()
            {
                Id = noticia.Id,
                Titulo = noticia.Titulo,
                Tags = noticia.NoticiaTags?.Select(nt => nt.Tag?.Descricao ?? string.Empty).ToList() ?? []
            };
        }
    }
}
