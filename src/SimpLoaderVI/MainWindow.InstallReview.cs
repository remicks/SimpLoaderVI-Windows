// SPDX-License-Identifier: GPL-3.0-only
using SimpLoaderVI.Models;
using SimpLoaderVI.Services;

namespace SimpLoaderVI;

public partial class MainWindow
{
    internal static string PackageReviewText(string runner, string build, string channel, string gpu, long? bytes, string checksum, string target) =>
        Localizer.T("Runner:") + " " + runner + "\n" + Localizer.T("Build:") + " " + build + "\n" +
        Localizer.T("Release channel:") + " " + channel + "\n" + Localizer.T("GPU variant:") + " " + gpu + "\n" +
        Localizer.T("Download size:") + " " + (bytes is > 0 ? RunnerService.FormatBytes(bytes.Value) : Localizer.T("Not reported")) + "\n" +
        Localizer.T("Checksum:") + " " + checksum + "\n" + Localizer.T("Destination:") + " " + target;

    private static string ReleaseChannel(bool? preview) => Localizer.T(preview == null ? "Not reported" : preview.Value ? "Preview" : "Stable");

    internal static string NativeInstallReview(RunnerProfile profile, NativePackages.Asset asset) =>
        PackageReviewText(profile.Name, asset.Tag + " - " + asset.Name, ReleaseChannel(asset.Preview), Localizer.T(NativePackages.GpuLabel(asset.Name)),
            asset.Bytes, Localizer.T("Published SHA-256; checked after download.") + "\n" + asset.Sha256, NativePackages.DirectoryFor(profile));

    private bool ConfirmSourceOperation(RunnerProfile profile, bool build)
    {
        var before = RunnerDefinition(profile);
        var path = RunnerService.SourceDir(profile);
        var buildDescription = build ? "Local source build" : "Source update only";
        var summary = PackageReviewText(profile.Name, buildDescription + " - " + (profile.Branch ?? "default branch"),
            "Source checkout, not a publisher binary", "Determined by the source and build settings", null,
            "No publisher binary checksum applies", path) +
            "\n\n" + (build && _config.ReviewBeforeBuild ? "Builds your existing checkout. Review Before Build stays enabled." :
                "The resulting commit depends on the repository when the source is fetched.") +
            "\n" + (build ? "This can run the selected repository’s build toolchain." : "This updates the source without launching the runner.");
        return ShowTextPreview(build ? "Review source build" : "Review source update", summary, false,
            build ? "Build from source" : "Update source", cancelDefault: true, allowCopy: false) != null &&
            before == RunnerDefinition(profile);
    }

    private bool ConfirmBinaryOffer(string name, RunnerBinaryOffer offer, string variant, string target, string checksum) =>
        ShowTextPreview("Review runner install", PackageReviewText(name, offer.Tag + " - " + offer.Name, ReleaseChannel(offer.Preview),
            variant, offer.Bytes, checksum, target), false, "Install selected package", cancelDefault: true, allowCopy: false) != null;
}
