// SPDX-License-Identifier: GPL-3.0-only
namespace SimpLoaderVI.Services;

public static class ProductInfo
{
    public const string Name = "SimpLoaderVI";
    // This app's own release repository. Never upstream: its releases must not replace this fork.
    public static string? UpdateRepository { get; } = "remicks/SimpLoaderVI-Windows";
}
