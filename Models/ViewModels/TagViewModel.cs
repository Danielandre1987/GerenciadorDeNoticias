using GerenciadorDeNoticias.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorDeNoticias.Models.ViewModels
{
    public class TagViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [StringLength(100)]
        public string? Descricao { get; set; }

        public static implicit operator TagViewModel(Tag tag)
        {

            if (tag == null)
                return new();

            return new()
            {
                Id = tag.Id,
                Descricao = tag.Descricao
            };
        }
    }
}
