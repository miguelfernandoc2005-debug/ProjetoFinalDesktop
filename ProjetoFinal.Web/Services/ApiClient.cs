using ProjetoFinal.Web.Models; // DTOs/ViewModels do ProjetoFinal
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ProjetoFinal.Web.Services
{
    public sealed class ApiClient : IApiClient
    {
        private readonly HttpClient _http;

        public ApiClient(HttpClient http)
        {
            _http = http ?? throw new ArgumentNullException(nameof(http));
        }

        public async Task<IReadOnlyList<(int Id, string Nome)>> GetMateriasAsync(CancellationToken ct = default)
        {
            var data = await _http.GetFromJsonAsync<List<Item>>("api/materias", ct)
                       ?? new List<Item>();

            return data.Select(x => (x.Id, x.Nome)).ToList().AsReadOnly();
        }

        public async Task<IReadOnlyList<(int Id, string Nome)>> GetTiposCursoAsync(CancellationToken ct = default)
        {
            var data = await _http.GetFromJsonAsync<List<Item>>("api/tipoDeCursos", ct)
                       ?? new List<Item>();

            return data.Select(x => (x.Id, x.Nome)).ToList().AsReadOnly();
        }

        public async Task<PagedResult<CursoDto>> SearchCursosAsync(CursoFilterVm f, CancellationToken ct = default)
        {
            var qs = BuildQuery(f);
            var res = await _http.GetFromJsonAsync<PagedResult<CursoDto>>($"api/cursos{qs}", ct)
                      ?? new PagedResult<CursoDto>(1, f.PageSize, 0, Array.Empty<CursoDto>());
            return res;
        }

        public Task<CursoDto?> GetCursoAsync(int id, CancellationToken ct = default)
            => _http.GetFromJsonAsync<CursoDto>($"api/cursos/{id}", ct);

        private static string BuildQuery(CursoFilterVm f)
        {
            var sb = new StringBuilder($"?page={f.Page}&pageSize={f.PageSize}");

            if (f.IdMateria is int mid) sb.Append($"&idMateria={mid}");
            if (f.IdTipoCurso is int tid) sb.Append($"&idTipoCurso={tid}");
            if (!string.IsNullOrWhiteSpace(f.Q)) sb.Append($"&q={Uri.EscapeDataString(f.Q)}");
            if (!string.IsNullOrWhiteSpace(f.SortBy)) sb.Append($"&sortBy={f.SortBy}");
            if (!f.Desc) sb.Append("&desc=false");

            return sb.ToString();
        }

        private record Item(int Id, string Nome);
    }
}
