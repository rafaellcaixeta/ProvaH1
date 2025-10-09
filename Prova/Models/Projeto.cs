using Microsoft.OpenApi.MicrosoftExtensions;
using System.ComponentModel.DataAnnotations;

namespace Prova.Models
{
    public class Projeto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(50, MinimumLength = 3)]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress]
        public string Email { get; set; }

        [Range(1, 8, ErrorMessage = "A turma deve ser entre 1 e 8")]
        public int Turma { get; set; }

        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MaxLength(500)]
        public string Descricao { get; set; }

        [Range(10, 99, ErrorMessage = "O número do projeto deve ser entre 10 e 99")]
        public int NumeroProjeto { get; set; }
    }
}
