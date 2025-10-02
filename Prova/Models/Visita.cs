using System.ComponentModel.DataAnnotations;

namespace Prova.Models
{
    public class Visita
    {
            [Required]
            public string RAAluno { get; set; }

            [Required]
            public DateTime DataVisita { get; set; }

            [Range(10, 99)]
            public int NumeroProjeto { get; set; }

            [Range(0, 5)]
            public int Nota { get; set; }
    }
}
