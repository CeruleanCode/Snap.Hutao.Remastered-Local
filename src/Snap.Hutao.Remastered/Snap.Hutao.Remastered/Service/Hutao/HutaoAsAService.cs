// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.Collections.ObjectModel;
using HutaoAnnouncement = Snap.Hutao.Remastered.Web.Hutao.HutaoAsAService.Announcement;

namespace Snap.Hutao.Remastered.Service.Hutao;

[Service(ServiceLifetime.Scoped, typeof(IHutaoAsAService))]
public sealed partial class HutaoAsAService : IHutaoAsAService
{
    private readonly IServiceScopeFactory serviceScopeFactory;

    [GeneratedConstructor]
    public partial HutaoAsAService(IServiceProvider serviceProvider);

    public ValueTask<ObservableCollection<HutaoAnnouncement>?> GetHutaoAnnouncementCollectionAsync(CancellationToken token = default)
    {
        _ = token;
        return ValueTask.FromResult<ObservableCollection<HutaoAnnouncement>?>(null);
    }
}
