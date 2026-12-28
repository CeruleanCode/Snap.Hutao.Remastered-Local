// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Core;
using Snap.Hutao.Remastered.Core.Setting;
using Snap.Hutao.Remastered.Service.Game;
using Snap.Hutao.Remastered.Service.Plugin;
using Snap.Hutao.Remastered.UI.Input.HotKey;
using System.Collections.Immutable;

namespace Snap.Hutao.Remastered.ViewModel.Overlay;

[BindableCustomPropertyProvider]
[Service(ServiceLifetime.Singleton)]
public sealed partial class OverlayViewModel : Abstraction.ViewModel
{
    private readonly ITaskContext taskContext;
    private readonly PluginService pluginService;

    [GeneratedConstructor]
    public partial OverlayViewModel(IServiceProvider serviceProvider);

    public partial HotKeyOptions HotKeyOptions { get; }

    public partial RuntimeOptions RuntimeOptions { get; }

    public partial LaunchOptions LaunchOptions { get; }

    public ImmutableArray<OverlayCatalog> Catalogs
    {
        get => field;
        private set => SetProperty(ref field, value);
    } =
    [
        new("HotKey", "\uE92E", SH.ViewModelOverlayCatalogHotKeyDisplayName),
    ];

    public OverlayCatalog? SelectedCatalog
    {
        get;
        set
        {
            if (SetProperty(ref field, value))
            {
                LocalSetting.Set(SettingKeys.LaunchOverlaySelectedCatalogId, field?.Id);
            }
        }
    }

    public void HandleMouseWheel(int lines)
    {
        if (lines is 0)
        {
            return;
        }

        if (SelectedCatalog is null)
        {
            return;
        }

        int index = Catalogs.IndexOf(SelectedCatalog);
        if (lines < 0)
        {
            index++;
        }
        else
        {
            index--;
        }

        index = (index + Catalogs.Length) % Catalogs.Length;
        SelectedCatalog = Catalogs[index];
    }

    protected override ValueTask<bool> LoadOverrideAsync(CancellationToken token)
    {
        pluginService.Changed -= OnPluginServiceChanged;
        pluginService.Changed += OnPluginServiceChanged;

        Catalogs = CreateCatalogs();

        string selectedId = LocalSetting.Get(SettingKeys.LaunchOverlaySelectedCatalogId, "HotKey");
        SelectedCatalog = Catalogs.SingleOrDefault(c => c.Id == selectedId) ?? Catalogs[0];
        return ValueTask.FromResult(true);
    }

    protected override void UninitializeOverride()
    {
        pluginService.Changed -= OnPluginServiceChanged;
    }

    private void OnPluginServiceChanged()
    {
        taskContext.InvokeOnMainThread(RefreshCatalogs);
    }

    private void RefreshCatalogs()
    {
        ImmutableArray<OverlayCatalog> catalogs = CreateCatalogs();
        Catalogs = catalogs;
        if (SelectedCatalog is null || !catalogs.Any(c => c.Id == SelectedCatalog.Id))
        {
            SelectedCatalog = catalogs[0];
        }
    }

    private ImmutableArray<OverlayCatalog> CreateCatalogs()
    {
        ImmutableArray<OverlayCatalog>.Builder builder = ImmutableArray.CreateBuilder<OverlayCatalog>();
        builder.Add(new("HotKey", "\uE92E", SH.ViewModelOverlayCatalogHotKeyDisplayName));
        if (pluginService.IsIslandInjectionAvailable)
        {
            builder.Add(new("Island", "\uEC7A", SH.ViewModelOverlayCatalogIslandSwitchName));
        }

        return builder.ToImmutable();
    }

    [Command("SwitchToNextCatalogCommand")]
    private void SwitchToNextCatalog()
    {
        if (SelectedCatalog is null)
        {
            return;
        }

        int index = Catalogs.IndexOf(SelectedCatalog);
        index++;
        index = (index + Catalogs.Length) % Catalogs.Length;
        SelectedCatalog = Catalogs[index];
    }
}
