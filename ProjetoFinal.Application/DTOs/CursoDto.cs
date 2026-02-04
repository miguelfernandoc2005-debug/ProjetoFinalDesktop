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
    string Nome,
    string? Descricao,
    string? ImagemCapaUrl,
    int CargaHoraria,
    int IdMateria,
    int IdTipoCurso
);

public record CursoUpdateDto(
    int Id,
    string Nome,
    string? Descricao, 
    string? ImagemCapaUrl, 
    int CargaHoraria,
    int IdMateria, 
    int IdTipoCurso
);

