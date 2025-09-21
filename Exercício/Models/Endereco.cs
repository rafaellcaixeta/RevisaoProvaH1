using System.ComponentModel.DataAnnotations;

namespace Exercício.Models
{
    public class Endereco
    {
        [Required(ErrorMessage = "O campo rua é obrigatório.")]
        public string Rua { get; set; }

        [Required(ErrorMessage = "O campo número é obrigatório.")]
        public int Numero { get; set; }

        [Required(ErrorMessage = "O campo bairro é obrgatório.")]
        public string Bairro { get; set; }

        [Required(ErrorMessage = "O campo cidade é obrigatório.")]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "O campo estado é obrigatório.")]
        [StringLength(2, ErrorMessage = "O estado deve ter 2 caractes (ex: MG, SC, AM, SP")]
        public string Estado { get; set; }

        [Required(ErrorMessage = "O campo CEP é obrigatório.")]
        [RegularExpression(@"^\d{5}-\d{3}$", ErrorMessage = "O CEP deve estar no formato 00000-000")]
        public string CEP { get; set; }
    }
}
