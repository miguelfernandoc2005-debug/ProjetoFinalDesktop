namespace ProjetoFinal.Application.DTOs
{
    public record RegisterDto(
        string Email,
        string Password,
        string ConfirmPassword,
        string Role
    );
}
