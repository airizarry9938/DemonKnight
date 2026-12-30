// tip: areliverivals-compile — RecruitInstance.AreLiveRivals compiles from GameDataTypes so thief-intel-stop Force Sync can grade rivalries; SoftPromote Persist untouched.
// tip: missing-profile-types — profile types compile from GameDataTypes so the thief-intel-stop Force Sync host can restore CS0103; SoftPromote Persist untouched.
// tip: missing-profile-types — thin partial. Full HardcoreRunDirector lives in GameDataTypes.cs.
// A stale Force Sync that does not list this file still compiles callers from the GameDataTypes embed.
// Diagnose markers: BeginWaveTenVictory Save Warband Replace Oldest WarbandGrade.FormatBreakdown
// SoftPromote Persist untouched.
namespace ArthurianAutobattler
{
    // Base type stays on the GameDataTypes partial (MonoBehaviour).
    public partial class HardcoreRunDirector
    {
    }
}
