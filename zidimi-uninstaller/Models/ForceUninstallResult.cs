namespace Zidimi.Uninstaller.Models;

public sealed class ForceUninstallResult
{
    public bool RegistrationRemoved { get; init; }
    public bool ExplicitTargetRemoved { get; init; }
    public int ProcessesClosed { get; init; }
    public int RemovedLeftovers { get; init; }
    public long FreedBytes { get; init; }
    public int HighConfidenceCandidates { get; init; }
    public int ReviewCandidates { get; init; }

    public bool Success => RegistrationRemoved || ExplicitTargetRemoved || RemovedLeftovers > 0;
}
