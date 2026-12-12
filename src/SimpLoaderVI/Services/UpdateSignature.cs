// SPDX-License-Identifier: GPL-3.0-only
using System.Security.Cryptography;
using System.Text;

namespace SimpLoaderVI.Services;

/// <summary>
/// Signed update checksums. Each release's SHA256SUMS.txt is signed offline on the maintainer's PC with an ECDSA P-256
/// key that never goes to GitHub (see Sign-Release.ps1), and the signature is published as SHA256SUMS.txt.sig.
/// The self-updater refuses a release whose checksum list doesn't verify against <see cref="PublicKey"/>.
/// What this protects: files changed or added after signing (a replaced release asset, a new release published by hand or
/// by someone else who gets into the GitHub account) are refused, because nobody without the offline key can sign them.
/// The signed text names the repository and the release tag, so a signature can't be reused for another release.
/// What it does not protect: the signature vouches for what CI built, not for an independent build. Sign-Release.ps1 checks
/// that the draft was built from the commit it has checked out and that the files match the CI-written SHA256SUMS.txt, but
/// it doesn't rebuild them. Someone who can change what CI produces (a poisoned runner or pinned action, a malicious commit
/// that gets tagged, or draft files swapped together with a matching SHA256SUMS.txt before signing) gets their files signed.
/// </summary>
public static class UpdateSignature
{
    public const string FileName = "SHA256SUMS.txt.sig";
    public const int MaximumBytes = 1024, MaximumSumsBytes = 65536;
    public const string PublicKey = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEF3SNJotmdEhYzfYCpCxuphySBrGPbLuL+ORP3DPI43ntsNd5NBpn9WyaYnYxxODhpJU6EQhZHUf9c5xPsviPzA==";

    /// <summary>Must match Get-Payload in Sign-Release.ps1.</summary>
    public static byte[] Payload(string repository, string tag, byte[] sums) =>
        [.. Encoding.UTF8.GetBytes(repository + " update signature v1\n" + tag + "\n"), .. sums];

    public static bool Verify(string repository, string tag, byte[] sums, string signature, string publicKey = PublicKey)
    {
        if (string.IsNullOrWhiteSpace(signature) || signature.Length > MaximumBytes || sums.Length > MaximumSumsBytes) return false;
        byte[] raw;
        try { raw = Convert.FromBase64String(signature.Trim()); }
        catch (FormatException) { return false; }
        if (raw.Length != 64) return false;
        using var key = ECDsa.Create();
        key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey), out _);
        return key.KeySize == 256 && key.VerifyData(Payload(repository, tag, sums), raw, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
    }
}
