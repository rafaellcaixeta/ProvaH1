using System.ComponentModel.DataAnnotations;

namespace Prova.Models
{
    public class Projeto
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Nome { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Range(1, 8)]
        public int Turma { get; set; }

        [Required]
        [MaxLength(500)]
        public string Descricao { get; set; }

        [Range(10, 99)]
        public int NumeroProjeto { get; set; }
    }
}
