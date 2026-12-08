using FluentValidation;

using Microsoft.Extensions.DependencyInjection;

using TBSCore.Application.Common.Behaviors;
using TBSCore.Domain.AI;
using TBSCore.Domain.AI.Construction;
using TBSCore.Domain.AI.Personality;
using TBSCore.Domain.AI.Recruitment;
using TBSCore.Domain.Configurations;
using TBSCore.Domain.Configurations.Armies;
using TBSCore.Domain.Configurations.Cities;
using TBSCore.Domain.Configurations.Factions;
using TBSCore.Domain.Entities.Armies;
using TBSCore.Domain.Entities.Armies.Combat;

namespace TBSCore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services, GameConfigurations configs)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidatorBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton<AiConstructor>();
        services.AddSingleton<AiRecruiter>();
        services.AddSingleton<AiTurnOrchestrator>();
        services.AddSingleton<AutoBattleCalculator>();
        services.AddSingleton<UnitStatsCalculator>();

        AddGameConfigurations(services, configs);

        return services;
    }

    internal static IServiceCollection AddGameConfigurations(this IServiceCollection services, GameConfigurations configs)
    {
        services.AddSingleton(configs);

        services.AddSingleton(new UnitCatalog(configs.Units));
        services.AddSingleton(new FactionCatalog(configs.Factions));
        services.AddSingleton(new BuildingCatalog(configs.Buildings));
        services.AddSingleton(new CityCatalog(configs.Cities));
        services.AddSingleton(new AiCatalog(configs.AiPersonalities));

        services.AddSingleton(configs.WorldConfiguration);
        services.AddSingleton(configs.Movement);
        services.AddSingleton(configs.Diplomacy);
        services.AddSingleton(configs.AutoBattle);
        services.AddSingleton(configs.UnitConfiguration);
        services.AddSingleton(configs.CityConfiguration);

        return services;
    }
}