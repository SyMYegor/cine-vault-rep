using CineVault.Presentation.Controllers.V3;
using Mapster;

namespace CineVault.Presentation.Configurations;

// ЛР17, завдання 5. Конфігурація мапінгу середовища Web API. Єгор Садковий.
public sealed class EnvironmentMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<IWebHostEnvironment, EnvironmentV3Response>()
            .MapToConstructor(true)
            .Map(dest => dest.Environment, src => src.EnvironmentName)
            .Map(dest => dest.ApiVersion, _ => "3.0");
    }
}
