# Recover DemonKnight tip draft-cap-land with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip main files directly.
param(
    [string]$ProjectRoot = ""
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 2"
$TipId = "draft-cap-land"
$Repo = "airizarry9938/DemonKnight"
$RepoRaw = "https://raw.githubusercontent.com/" + $Repo + "/main/"
$RepoJsDelivr = "https://cdn.jsdelivr.net/gh/" + $Repo + "@main/"
$RepoApi = "https://api.github.com/repos/" + $Repo + "/contents/"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
$DefaultProject = "C:\Users\airiz\Downloads\DemonKnight-main\DemonKnight-main"
$PersistRel = "Assets/Editor/ArthurianArchitectBuildPersist.cs"
$PersistSha = "13f81496b45f692c86eabd2b555ba4dcf893477d90d54e1d0cdf417d87433724"

$Paths = @(
    "Assets/Editor/SafeModeCs0260Escape/DemonKnightSafeModeCs0260Escape.cs",
    "Assets/Editor/SafeModeCs0260Escape/DemonKnight.SafeModeEscape.asmdef",
    "Assets/Editor/ArthurianSyncFromGitHub.cs",
    "Assets/Editor/ArthurianMenuBootstrap.cs",
    "Assets/Editor/DemonKnightPackageVersion.cs",
    "Assets/Editor/DemonKnightMenuLessBootstrap.cs",
    "Assets/Editor/DemonKnightTipEscape.cs",
    "Assets/Editor/DemonKnightAutoRepairGate.cs",
    "Assets/Scripts/Systems/DemonKnightCompatApi.cs",
    "Assets/Scripts/Data/GameDataTypes.cs",
    "Assets/Scripts/Data/StageLayoutProfile.cs",
    "Assets/Scripts/Data/SceneBackgroundProfile.cs",
    "Assets/Scripts/Data/ClassSpritePoolProfile.cs",
    "Assets/Scripts/Data/LegendPewPortraitProfile.cs",
    "Assets/Scripts/Data/BattleGoodEvilSpritePoolProfile.cs",
    "Assets/Scripts/Data/UnitCombatPresentationProfile.cs",
    "Assets/Scripts/Combat/CombatPresentationPlayer.cs",
    "Assets/Scripts/Data/MusicPlaylistProfile.cs",
    "Assets/Scripts/Systems/MusicPlaylistPlayer.cs",
    "Assets/Scripts/Systems/SomersetAudioSettings.cs",
    "Assets/Scripts/Data/ModularSpriteLibrary.cs",
    "Assets/Scripts/Data/CharacterDatabase.cs",
    "Assets/Scripts/Data/CharacterDefinition.cs",
    "Assets/Editor/ArthurianStageLayoutProfileEnsure.cs",
    "Assets/Editor/ArthurianArtArchitectWindow.cs",
    "Assets/Scripts/UI/SceneBackgroundApplier.cs",
    "Assets/Scripts/UI/ClassSpritePoolApplier.cs",
    "Assets/Scripts/UI/MenuListSortBar.cs",
    "Assets/Scripts/UI/PewSeatHoverHighlight.cs",
    "Assets/Scripts/Systems/StageParallaxController.cs",
    "Assets/Scripts/UI/SomersetChurchUI.cs",
    "Assets/Scripts/UI/PaperDollSeatView.cs",
    "Assets/Scripts/UI/TownsfolkVisualApplier.cs",
    "Assets/Scripts/Systems/GameLoopManager.cs",
    "Assets/Scripts/Combat/AutoBattlerEngine.cs",
    "Assets/Scripts/UI/ChurchStageUIController.cs",
    "Assets/Scripts/UI/WaveBossHudView.cs",
    "Assets/Scripts/Combat/BattlefieldVisualizer.cs",
    "Assets/Scripts/Combat/BattleBossDialogUI.cs",
    "Assets/Scripts/Combat/DemonHordeGenerator.cs",
    "Assets/Scripts/Combat/FloatingCombatText.cs",
    "Assets/Scripts/Combat/BattleCombatLegendHUD.cs",
    "Assets/Scripts/Combat/UnitVisualActor.cs",
    "Assets/Scripts/Data/TownsfolkAppearance.cs",
    "Assets/Scripts/Data/Characters/CharacterDefinition.cs",
    "Assets/Scripts/Data/Characters/CharacterDatabase.cs",
    "Assets/Scripts/Data/SomersetRunes.cs",
    "Assets/Scripts/Data/SomersetVisualDatabase.cs",
    "Assets/Scripts/Persistence/GrudgeSaveManager.cs",
    "Assets/Scripts/Persistence/LegendUnlockManager.cs",
    "Assets/Scripts/Persistence/MerlinResurrectionManager.cs",
    "Assets/Scripts/Persistence/WarbandAutosave.cs",
    "Assets/Scripts/Systems/CardFusionSystem.cs",
    "Assets/Scripts/Systems/DemonicPactManager.cs",
    "Assets/Scripts/Systems/PerkDraftManager.cs",
    "Assets/Scripts/Systems/RelicManager.cs",
    "Assets/Scripts/Systems/SinRuneManager.cs",
    "Assets/Scripts/Systems/TavernDiceMinigame.cs",
    "Assets/Scripts/Systems/TownRNGGenerator.cs",
    "Assets/Scripts/Systems/HiddenPotentialSystem.cs",
    "Assets/Scripts/Systems/ThiefTaxSystem.cs",
    "Assets/Scripts/UI/SomersetPewLayout.cs",
    "Assets/Scripts/UI/ChurchPewLayout.cs",
    "Assets/Scripts/UI/MainMenuUI.cs",
    "Assets/Scripts/UI/LegendCodexUI.cs",
    "Assets/Scripts/UI/TownsfolkPortraitView.cs",
    "Assets/Scripts/UI/VictoryStarBadge.cs",
    "Assets/Scripts/UI/FavoriteHeartBadge.cs",
    "Assets/Scripts/Data/DraftCapRewards.cs",
    "Assets/Scripts/UI/TownSplitUIController.cs",
    "Assets/Editor/ArthurianAlignCrowdPews.cs",
    "Assets/Editor/ArthurianFixMisplacedScripts.cs",
    "Assets/Editor/ArthurianFixMissingScripts.cs",
    "Assets/Editor/ArthurianRepairChurchStage.cs",
    "Assets/Editor/ArthurianSceneBuilder.cs",
    "Assets/Editor/SomersetAssetStudioWindow.cs",
    "Assets/Editor/ArthurianModularSpriteSheetImporterWindow.cs",
    "Assets/Editor/ArthurianBattleSpriteSheetSlicerWindow.cs",
    "Assets/Editor/ArthurianCharacterDatabaseEditor.cs",
    "Assets/Editor/ArthurianCharacterCatalogSeeder.cs",
    "Assets/Data/Characters/README.md"
)

function Resolve-ProjectRoot {
    param([string]$Hint)
    if ($Hint -and (Test-Path (Join-Path $Hint "Assets"))) { return (Resolve-Path $Hint).Path }
    $here = $PSScriptRoot
    if ($here -and (Test-Path (Join-Path $here "Assets"))) { return $here }
    if ($here) {
        $parent = Split-Path $here -Parent
        if ($parent -and (Test-Path (Join-Path $parent "Assets"))) { return $parent }
    }
    if (Test-Path (Join-Path $DefaultProject "Assets")) { return $DefaultProject }
    throw "Could not find the Unity project. Pass -ProjectRoot to the folder that contains Assets."
}

function Get-Sha256([string]$Path) {
    return (Get-FileHash -Algorithm SHA256 -Path $Path).Hash.ToLowerInvariant()
}

function Test-HttpFailureBody([string]$Text) {
    if ([string]::IsNullOrWhiteSpace($Text)) { return $true }
    $trim = $Text.TrimStart()
    if ($trim.StartsWith("<!DOCTYPE", [StringComparison]::OrdinalIgnoreCase)) { return $true }
    if ($trim.StartsWith("<html", [StringComparison]::OrdinalIgnoreCase)) { return $true }
    # Editor sources contain the literal "404: Not Found" in their own detectors.
    # A real GitHub raw 404 body is only a few dozen bytes.
    if ($Text.Length -lt 512 -and $trim.IndexOf("404: Not Found", [StringComparison]::OrdinalIgnoreCase) -ge 0) { return $true }
    return $false
}

function Download-One([string]$Url, [hashtable]$Headers) {
    $tmp = [System.IO.Path]::GetTempFileName()
    try {
        Invoke-WebRequest -Uri $Url -OutFile $tmp -UseBasicParsing -Headers $Headers
        $bytes = [System.IO.File]::ReadAllBytes($tmp)
        if ($bytes.Length -lt 20) { throw "empty download" }
        $text = [System.Text.Encoding]::UTF8.GetString($bytes)
        if (Test-HttpFailureBody $text) { throw "download was HTML or a short 404 body ($($bytes.Length) bytes)" }
        return $text
    }
    finally {
        if (Test-Path $tmp) { Remove-Item $tmp -Force }
    }
}

function Download-Text([string]$Rel) {
    $bust = "t=" + [DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds()
    $ua = @{ "User-Agent" = "DemonKnight-SafeMode-Recover" }
    $apiHeaders = @{
        "User-Agent" = "DemonKnight-SafeMode-Recover"
        "Accept" = "application/vnd.github.raw"
    }
    $attempts = @(
        @{ Url = ($RepoRaw + $Rel + "?" + $bust); Headers = $ua },
        @{ Url = ($RepoRaw + $Rel); Headers = $ua },
        @{ Url = ($RepoJsDelivr + $Rel); Headers = $ua },
        @{ Url = ($RepoApi + $Rel + "?ref=main"); Headers = $apiHeaders }
    )
    $last = $null
    foreach ($attempt in $attempts) {
        try { return Download-One $attempt.Url $attempt.Headers }
        catch { $last = $_ }
    }
    throw $last
}

function Assert-Body([string]$Rel, [string]$Body) {
    if ($Rel.EndsWith("GameLoopManager.cs")) {
        foreach ($need in @(
            "unlockedDraftCap","maxTotalDraftPool","bonusFrontlineSlots","freeDiceRollsRemaining",
            "nextWaveRecruitDiscountActive","nextWavePeaceTreatyActive","peaceTreatyLive",
            "nextWaveBonusTownSeconds","nextWaveHarderHordeActive","bountyTargetSeatIndex",
            "bountyTargetUnitId","nextWaveFrontlineShieldActive","victoryRewardPicked",
            "offeredVictoryReward0","EffectiveFrontlineSize","FormatVictoryGoldLedgerHeader",
            "TryBlockPausedTownAction","draft-cap-land")) {
            if ($Body.IndexOf($need) -lt 0) { throw "GameLoopManager.cs missing $need" }
        }
        if ($Body.Length -lt 50000) { throw "GameLoopManager.cs too short" }
    }
    if ($Rel.EndsWith("GameDataTypes.cs") -and $Body.IndexOf("partial class DraftCapRewards") -lt 0) {
        throw "GameDataTypes.cs missing DraftCapRewards embed"
    }
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "draft-cap-land"') -lt 0) {
        throw "PackageVersion is not draft-cap-land"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs") -and $Body.IndexOf("DraftCapRewards.IsRecruitLocked(boundRecruit)") -lt 0) {
        throw "PaperDollSeatView.cs missing boundRecruit lock"
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs") -and $Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
        throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and $Body.IndexOf("victoryRewardPicked") -lt 0) {
        throw "MerlinResurrectionManager.cs missing victoryRewardPicked"
    }
    if ($Rel.EndsWith("WarbandAutosave.cs") -and $Body.IndexOf("unlockedDraftCap") -lt 0) {
        throw "WarbandAutosave.cs missing unlockedDraftCap"
    }
}

$root = Resolve-ProjectRoot $ProjectRoot
Write-Host "DemonKnight Safe Mode recovery -> tip $TipId"
Write-Host "Project: $root"
Write-Host "Quit Unity before this finishes writing, then reopen it."

$persistPath = Join-Path $root ($PersistRel -replace "/", [IO.Path]::DirectorySeparatorChar)
$persistBefore = $null
if (Test-Path $persistPath) { $persistBefore = Get-Sha256 $persistPath }

$ok = 0
$fail = @()
foreach ($rel in $Paths) {
    try {
        $body = $null
        $last = $null
        for ($i = 0; $i -lt 4; $i++) {
            try { $body = Download-Text $rel; break }
            catch { $last = $_; Start-Sleep -Seconds (2 * ($i + 1)) }
        }
        if (-not $body) { throw $last }
        Assert-Body $rel $body
        $dest = Join-Path $root ($rel -replace "/", [IO.Path]::DirectorySeparatorChar)
        $dir = Split-Path $dest -Parent
        if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
        $utf8 = New-Object System.Text.UTF8Encoding $false
        [System.IO.File]::WriteAllText($dest, $body, $utf8)
        $ok++
        Write-Host "OK  $rel"
    }
    catch {
        $fail += "$rel : $($_.Exception.Message)"
        Write-Host "FAIL $rel : $($_.Exception.Message)"
    }
}

if (Test-Path $persistPath) {
    $persistAfter = Get-Sha256 $persistPath
    if ($persistBefore -and $persistAfter -ne $persistBefore) {
        throw "SoftPromote Persist changed. Recovery must not edit ArthurianArchitectBuildPersist.cs"
    }
    if ($persistAfter -ne $PersistSha) {
        Write-Host "NOTE Persist SHA256 is $persistAfter (expected $PersistSha). File was not written by this recovery."
    }
    else {
        Write-Host "SoftPromote Persist untouched."
    }
}

$gl = Join-Path $root "Assets\Scripts\Systems\GameLoopManager.cs"
if (-not (Test-Path $gl)) { throw "GameLoopManager.cs missing after recovery" }
$glBody = [System.IO.File]::ReadAllText($gl)
Assert-Body "GameLoopManager.cs" $glBody

Write-Host ""
Write-Host "Wrote $ok / $($Paths.Count) tip files."
if ($fail.Count -gt 0) {
    Write-Host "Failures:"
    $fail | ForEach-Object { Write-Host "  $_" }
    exit 1
}
Write-Host "GameLoopManager.cs has unlockedDraftCap and the other draft-cap members."
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read draft-cap-land."
exit 0
