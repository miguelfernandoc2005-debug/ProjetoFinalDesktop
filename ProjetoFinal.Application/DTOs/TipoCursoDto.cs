using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Application.DTOs
{
    public record TipoCursoCreateDto(
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        string Nome, 
        
        [StringLength(255, ErrorMessage = "A descrição deve ter no máximo 255 caracteres.")]
        string Descricao
    );

    public record TipoCursoUpdateDto(
        [Required]
        int Id, 

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
        string Nome, 

        [StringLength(255, ErrorMessage = "A descrição deve ter no máximo 255 caracteres.")]
        string Descricao
    );

    public record TipoCursoDto(int Id, string Nome, string Descricao);

}


