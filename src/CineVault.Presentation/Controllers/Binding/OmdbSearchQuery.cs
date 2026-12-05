using CineVault.Application.DTOs.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CineVault.Presentation.Controllers.Binding;

// ЛР17, завдання 5. Прив'язка зовнішніх параметрів s і y у Web API. Єгор Садковий.
public sealed class OmdbSearchQuery : OmdbSearchRequest
{
    [FromQuery(Name = "s")]
    public override string? SearchFilter { get; set; }

    [FromQuery(Name = "y")]
    public override int? YearOfRelease { get; set; }
}
