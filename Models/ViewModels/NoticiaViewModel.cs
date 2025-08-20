using GerenciadorDeNoticias.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeNoticias.Models.ViewModels
{
    public class NoticiaViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(250, ErrorMessage = "O título deve ter no máximo 250 caracteres")]
        public string? Titulo { get; set; }

        [Required(ErrorMessage = "O texto é obrigatório")]
        public string? Texto { get; set; }

        [Required(ErrorMessage = "É obrigatório selecionar ao menos uma tag.")]
        [MinLength(1, ErrorMessage = "É obrigatório selecionar ao menos uma tag.")]
        public List<int> SelectedTags { get; set; } = [];
        public IEnumerable<TagViewModel> AvailableTags { get; set; } = [];

        public static implicit operator NoticiaViewModel(Noticia noticia)
        {

            if (noticia == null)
                return new();

            return new()
            {
                Id = noticia.Id,
                Titulo = noticia.Titulo,
                Texto = noticia.Texto,
                AvailableTags = noticia.NoticiaTags?.Where(nt => nt.Tag != null).Select(nt => new TagViewModel
                {
                    Id = nt.Tag!.Id,
                    Descricao = nt.Tag.Descricao
                }).ToList() ?? [],
                SelectedTags = noticia.NoticiaTags?.Select(nt => nt.TagId).ToList() ?? []
            };
        }
    }
}
