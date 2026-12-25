// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Web.Hutao;
using System.Collections.Immutable;

namespace Snap.Hutao.Remastered.Service.Git;

public static class BuiltInRepositoryCatalog
{
    // The local port has exactly one content repository. It is never discovered online.
    private const string Snapshot = """
        {"data":[
          {"Id":4,"name":"Snap.ContentDelivery","friendly_name":"CeruleanCode","https_url":"https://github.com/CeruleanCode/Snap.ContentDelivery.git","web_url":"https://github.com/CeruleanCode/Snap.ContentDelivery","type":"Public","CreatedAt":"2026-12-25T00:00:00","UpdatedAt":"2026-12-25T00:00:00"}
        ],"retcode":0,"code":0,"message":"OK"}
        """;

    public static ImmutableArray<GitRepository> Create()
    {
        return JsonSerializer.Deserialize(Snapshot, InfrastructureJsonContext.Wire.GitRepositoriesResponse)!.Data;
    }
}
