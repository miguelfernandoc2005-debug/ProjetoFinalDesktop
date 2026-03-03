using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Application.DTOs
{
    public record MateriaCreateDto(
        [Required(ErrorMessage = "O nome da matéria é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        string Nome
    );

    public record MateriaUpdateDto(
        [Required]
        int Id, 
        
        [Required(ErrorMessage = "O nome da matéria é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        string Nome
    );

    public record MateriaDto(int Id, string Nome);
}
