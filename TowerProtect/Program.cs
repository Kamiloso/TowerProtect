using Microsoft.Extensions.DependencyInjection;
using Microsoft.Xna.Framework;
using System;
using TowerProtect.App.Backend;
using TowerProtect.App.Client;
using TowerProtect.App.Networking.Backend;
using TowerProtect.App.Networking.Client;
using TowerProtect.App.Networking.Connectors;
using TowerProtect.App.Root.App;
using TowerProtect.App.Root.Display;
using TowerProtect.Domain.Backend.Worldgen;
using TowerProtect.Framework.App;
using TowerProtect.Framework.Other;
using TowerProtect.Framework.Rendering;
using TowerProtect.Framework.Rendering.Textures;
using TowerProtect.Registry;
using TowerProtect.Scopes;
using TowerProtect.Domain.Inventions.Synchronization;
using TowerProtect.Domain.Inventions.Networking;
using TowerProtect.App.Networking.Routing.Backend;
using TowerProtect.App.Networking.Routing.Client;
using TowerProtect.App.Client.Input;
using TowerProtect.App.Backend.Composition;
using TowerProtect.Domain.Client.Entities;
using TowerProtect.App.Client.Receivers;
using TowerProtect.App.Client.Camera;
using TowerProtect.Domain.Client.Rendering.Camera;
using TowerProtect.App.Client.Interfaces;
using TowerProtect.Domain.Backend.Worldgen.Mazes;
using TowerProtect.Domain.Backend.Worldgen.Rooms;
using TowerProtect.Domain.Config;
using TowerProtect.App.Backend.Entities;
using TowerProtect.App.Backend.Progress;
using TowerProtect.App.Backend.Physics;
using TowerProtect.App.Backend.Tiles;
using TowerProtect.App.Client.Display;

namespace TowerProtect;

public static class Program
{
    [STAThread]
    private static void Main()
    {
        var srv = new ServiceCollection();

        srv.InitializeScopes();
        srv.InitializeMonoGame();

        srv.AddMonoGameServices();
        srv.AddSingletonServices();
        srv.AddScopedServices();

        using var provider = srv.BuildServiceProvider();
        using var game = provider.GetRequiredService<Game>();

        game.AttachComponents(provider);
        game.Run();
    }

    private static void AddMonoGameServices(this IServiceCollection srv)
    {
        // --- Add components in execution order ---

        // 1. Early
        srv.AddMonoGameSingleton<SynchronizationComponent>();
        srv.AddMonoGameSingleton<InputComponent>();

        // 2. Logic (app & domain)
        srv.AddMonoGameSingleton<AppComponent>();

        // 3. Rendering
        srv.AddMonoGameSingleton<ScreenResizeComponent>();
        srv.AddMonoGameSingleton<RenderingComponent>();
        srv.AddMonoGameSingleton<LetterboxComponent>();
        srv.AddMonoGameSingleton<DiagnosticsComponent>();

        // 4. No update methods (no ordering required)
        srv.AddMonoGameSingleton<ITextureComponent, TextureComponent>();
        srv.AddMonoGameSingleton<IContourTextureComponent, ContourTextureComponent>();
        srv.AddMonoGameSingleton<IRepeatTextureComponent, RepeatTextureComponent>();
        srv.AddMonoGameSingleton<IUpscaleTextureComponent, UpscaleTextureComponent>();

        // 5. Late
        srv.AddMonoGameSingleton<ScopeComponent>();
    }

    private static void AddSingletonServices(this IServiceCollection srv)
    {
        // Rendering
        srv.AddSingleton<ICameraView, CameraView>();

        // Input / Output
        srv.ReassignSingleton<IInputSystem, InputComponent>();

        // Technical
        srv.AddSingleton<GameSynchronizationContext>();

        // Configs
        srv.AddSingleton<CameraConfig>();
        srv.AddSingleton<LoopConfig>();
        srv.AddSingleton<ScreenConfig>();
        srv.AddSingleton<DifficultyConfig>();
        srv.AddSingleton<EntityConfig>();
        srv.AddSingleton<PhysicsConfig>();

        // Utilities
        srv.AddSingleton<INetInstance, NetInstance>();
        srv.AddSingleton<IPacketSerializer, PacketSerializer>();
        srv.AddSingleton<Random>();
    }

    private static void AddScopedServices(this IServiceCollection srv)
    {
        // Roots
        {
            srv.UseFullScoped<IAppRoot, LocalAppRoot, RemoteAppRoot, MenuAppRoot>();
            srv.UseFullScoped<IDisplayRoot, GameplayDisplayRoot, MenuDisplayRoot>();
        }

        // Networking
        {
            // Client networking
            srv.UseLocalScoped<IBackendRouter, BackendRouter>();
            {
                srv.UseLocalScoped<IBackendPipe, BackendPipe>();
                srv.ReassignScoped<IBackendFrontPipe, IBackendPipe>();
                srv.ReassignScoped<IBackendBackPipe, IBackendPipe>();
            }

            // Backend networking
            srv.UseGameplayScoped<IClientRouter, ClientRouter>();
            {
                srv.UseGameplayScoped<IClientPipe, ClientPipe>();
                srv.ReassignScoped<IClientFrontPipe, IClientPipe>();
                srv.ReassignScoped<IClientBackPipe, IClientPipe>();
            }

            // Connectors
            srv.UseLocalScoped<ILocalConnector, LocalConnector>();
        }

        // Backend
        {
            // Application
            srv.UseLocalScoped<IBackendOrchestrator, BackendOrchestrator>();
            srv.UseLocalScoped<IPlayerInvoker, PlayerInvoker>();
            srv.UseLocalScoped<IEntityInvoker, EntityInvoker>();
            srv.UseLocalScoped<IBroadcastSender, BroadcastSender>();

            // Domain
            srv.UseLocalScoped<IEntityManager, EntityManager>();
            srv.UseLocalScoped<IPlayerManager, PlayerManager>();
            srv.UseLocalScoped<ISpawnSystem, SpawnSystem>();
            srv.UseLocalScoped<IEntityFactory, EntityFactory>();
            srv.UseLocalScoped<IEntityEnvironment, EntityEnvironment>();
            srv.UseLocalScoped<ITileManager, TileManager>();
            srv.UseLocalScoped<ITileFactory, TileFactory>();
            srv.UseLocalScoped<IMap, GeneratedMap>();
            srv.UseLocalScoped<IMazeGenerator, WilsonMazeGenerator>();
            srv.UseLocalScoped<IRoomPlacer, RoomPlacer>();
            srv.UseLocalScoped<IProgressSystem, ProgressSystem>();
            srv.UseLocalScoped<IPhysicsManager, PhysicsManager>();
            srv.UseLocalScoped<ICollisionGrid, CollisionGrid>();
        }

        // Client
        {
            // Application
            srv.UseGameplayScoped<IClientOrchestrator, ClientOrchestrator>();
            srv.UseGameplayScoped<IInformationDivider, InformationDivider>();
            srv.UseGameplayScoped<ICameraControl, CameraControl>();
            srv.UseGameplayScoped<IInputSender, InputSender>();

            // Domain
            srv.UseGameplayScoped<ITerrainDisplayManager, TerrainDisplayManager>();
            srv.UseGameplayScoped<IEntityDisplayManager, EntityDisplayManager>();
            srv.UseGameplayScoped<ICameraFollow, CameraFollow>();
            srv.UseGameplayScoped<ICameraZoom, CameraZoom>();
        }
    }
}
