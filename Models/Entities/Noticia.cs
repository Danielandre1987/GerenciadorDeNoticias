using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeNoticias.Models.Entities
{
    public class Noticia
    {
        public Noticia()
        {
            NoticiaTags = new HashSet<NoticiaTag>();
        }

        public int Id { get; set; }

        [Required]
        [StringLength(250)]
        public string? Titulo { get; set; }

        [Required]
        public string? Texto { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public ICollection<NoticiaTag> NoticiaTags { get; set; }
    }
}
