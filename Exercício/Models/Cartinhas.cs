using System.ComponentModel.DataAnnotations;

namespace Exercício.Models
{
    public class Cartinhas
    {
        [Required(ErrorMessage = "O campo nome é obrigatório.")]
        [MinLength(3, ErrorMessage = "Nome deve ter no mínimo 3 caracteres")]
        [MaxLength(256, ErrorMessage = "Nome deve ter no máximo 50 caracteres")] 
        public string Nome { get; set; }

        [Required(ErrorMessage = "O campo idade é obrigatório.")]
        [Range(0, 14, ErrorMessage = "A criança deve ter menor de 15 anos.")]
        public  int Idade { get; set; }

        [Required(ErrorMessage = "O campo mensagem é obrigatório.")]
        [MaxLength(500, ErrorMessage = "A mensagem deve ter no máximo 500 caracteres")]
        public  string Mensagem { get; set; }

        public Endereco Endereco { get; set; }
    }
}
