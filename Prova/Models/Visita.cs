using System.ComponentModel.DataAnnotations;

namespace Prova.Models
{
    public class Visita
    {
            [Required(ErrorMessage = "O RA deve ter 8 digitos")]
            public string RAAluno { get; set; }

            [Required(ErrorMessage = "A data da visita deve ser no formato (dd/mm/aaaa)")]
            public DateTime DataVisita { get; set; }

            [Range(10, 99, ErrorMessage = "O número do projeto deve ser entre 10 e 99")]
            public int NumeroProjeto { get; set; }

            [Range(0, 5, ErrorMessage = "A nota deve ser entre 0 e 5")]
            public int Nota { get; set; }
    }
}
