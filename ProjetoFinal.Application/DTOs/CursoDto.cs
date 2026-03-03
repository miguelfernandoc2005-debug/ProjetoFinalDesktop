using System.ComponentModel.DataAnnotations;

namespace ProjetoFinal.Application.DTOs;

/// <summary>
/// DTO enxuto para listagem de cursos no catálogo.
/// </summary>
public record CursoDto(
    int Id,
    string Nome,
    string? Descricao,
    string? ImagemCapaUrl,
    int CargaHoraria,
    DateTime DataDeCriacao,
    int? IdMateria,
    string? NomeMateria,
    int? IdTipoCurso,
    string? NomeTipoCurso
);

public record CursoCreateDto(
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    string Nome,

    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    string? Descricao,

    string? ImagemCapaUrl,

    [Required(ErrorMessage = "A carga horária é obrigatória.")]
    [Range(1, 1000, ErrorMessage = "A carga horária deve estar entre 1 e 1000 horas.")]
    int CargaHoraria,

    [Required(ErrorMessage = "Selecione uma matéria.")]
    int IdMateria,

    [Required(ErrorMessage = "Selecione um tipo de curso.")]
    int IdTipoCurso
);

public record CursoUpdateDto(
    [Required]
    int Id,

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    string Nome,

    [StringLength(300, ErrorMessage = "A descrição deve ter no máximo 300 caracteres.")]
    string? Descricao, 

    string? ImagemCapaUrl, 

    [Required(ErrorMessage = "A carga horária é obrigatória.")]
    [Range(1, 1000, ErrorMessage = "A carga horária deve estar entre 1 e 1000 horas.")]
    int CargaHoraria,

    [Required(ErrorMessage = "Selecione uma matéria.")]
    int IdMateria, 

    [Required(ErrorMessage = "Selecione um tipo de curso.")]
    int IdTipoCurso
);

