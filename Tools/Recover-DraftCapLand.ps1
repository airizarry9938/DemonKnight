# Recover DemonKnight tip victory-card-text with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip files directly.
param(
    [string]$ProjectRoot = "",
    [string]$Ref = "fdfca81a1a73f184613ad42f50597f0198dca836"
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 29"
$TipId = "victory-card-text"
$FallbackRef = "cursor/victory-card-text-04c3"
$MainSha = "fdfca81a1a73f184613ad42f50597f0198dca836"
$Repo = "airizarry9938/DemonKnight"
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

function Convert-GitHubContentsBody([string]$Text) {
    $trim = $Text.TrimStart()
    if (-not $trim.StartsWith("{")) { return $Text }
    if ($trim.IndexOf('"encoding"', [StringComparison]::Ordinal) -lt 0) { return $Text }
    if ($trim.IndexOf('"content"', [StringComparison]::Ordinal) -lt 0) { return $Text }
    # Windows PowerShell can drop Accept: application/vnd.github.raw.
    # The contents API then returns base64 JSON, which does not contain the C# tokens.
    try {
        $obj = $trim | ConvertFrom-Json
    }
    catch {
        throw "GitHub contents JSON could not be parsed"
    }
    if ($obj.encoding -ne "base64" -or [string]::IsNullOrWhiteSpace([string]$obj.content)) {
        throw "GitHub contents JSON was not a base64 file body"
    }
    $b64 = ([string]$obj.content) -replace "\s", ""
    $bytes = [Convert]::FromBase64String($b64)
    if ($bytes.Length -lt 20) { throw "GitHub contents JSON decoded to an empty file" }
    return [System.Text.Encoding]::UTF8.GetString($bytes)
}

function Decode-DownloadBytes([byte[]]$Bytes) {
    if ($Bytes.Length -ge 2 -and $Bytes[0] -eq 0xFF -and $Bytes[1] -eq 0xFE) {
        return [System.Text.Encoding]::Unicode.GetString($Bytes, 2, $Bytes.Length - 2)
    }
    if ($Bytes.Length -ge 2 -and $Bytes[0] -eq 0xFE -and $Bytes[1] -eq 0xFF) {
        return [System.Text.Encoding]::BigEndianUnicode.GetString($Bytes, 2, $Bytes.Length - 2)
    }
    $offset = 0
    if ($Bytes.Length -ge 3 -and $Bytes[0] -eq 0xEF -and $Bytes[1] -eq 0xBB -and $Bytes[2] -eq 0xBF) { $offset = 3 }
    $utf8 = [System.Text.Encoding]::UTF8.GetString($Bytes, $offset, $Bytes.Length - $offset)
    # Windows PowerShell 5.1 can save a text/plain download as UTF-16. Reading those
    # bytes as UTF-8 hides ASCII tokens such as GetEntityId.
    if ($utf8.IndexOf([char]0) -ge 0) {
        return [System.Text.Encoding]::Unicode.GetString($Bytes)
    }
    return $utf8
}

function Download-Bytes([string]$Url, [hashtable]$Headers) {
    $req = [System.Net.HttpWebRequest]::Create($Url)
    $req.Method = "GET"
    $req.UserAgent = "DemonKnight-SafeMode-Recover"
    $req.Timeout = 60000
    $req.ReadWriteTimeout = 60000
    $req.AutomaticDecompression = [System.Net.DecompressionMethods]::GZip -bor [System.Net.DecompressionMethods]::Deflate
    $req.AllowAutoRedirect = $true
    if ($Headers) {
        foreach ($key in @($Headers.Keys)) {
            if ($key -eq "User-Agent") { continue }
            if ($key -eq "Accept") { $req.Accept = [string]$Headers[$key]; continue }
            $req.Headers[[string]$key] = [string]$Headers[$key]
        }
    }
    $resp = $null
    try {
        $resp = $req.GetResponse()
        $stream = $resp.GetResponseStream()
        $ms = New-Object System.IO.MemoryStream
        $stream.CopyTo($ms)
        return $ms.ToArray()
    }
    finally {
        if ($resp) { $resp.Close() }
    }
}

function Download-One([string]$Url, [hashtable]$Headers) {
    # Do not use Invoke-WebRequest -OutFile. Windows PowerShell 5.1 can rewrite a
    # text/plain response, and the later UTF-8 read then misses GetEntityId.
    $bytes = Download-Bytes $Url $Headers
    if ($bytes.Length -lt 20) { throw "empty download" }
    $text = Decode-DownloadBytes $bytes
    if (Test-HttpFailureBody $text) { throw "download was HTML or a short 404 body ($($bytes.Length) bytes)" }
    return Convert-GitHubContentsBody $text
}

function Read-DiskText([string]$Path) {
    return Decode-DownloadBytes ([System.IO.File]::ReadAllBytes($Path))
}

function Write-DiskText([string]$Path, [string]$Body) {
    if (Test-Path $Path) {
        $item = Get-Item -LiteralPath $Path
        if ($item.IsReadOnly) { $item.IsReadOnly = $false }
    }
    $utf8 = New-Object System.Text.UTF8Encoding $false
    [System.IO.File]::WriteAllText($Path, $Body, $utf8)
}

function Download-Api([string]$Rel, [string]$FromRef) {
    $apiHeaders = @{
        "User-Agent" = "DemonKnight-SafeMode-Recover"
        "Accept" = "application/vnd.github.raw"
    }
    $api = "https://api.github.com/repos/" + $Repo + "/contents/" + $Rel + "?ref=" + $FromRef
    return Download-One $api $apiHeaders
}

function Download-Text([string]$Rel, [string]$FromRef, [switch]$PreferApi) {
    $bust = "t=" + [DateTimeOffset]::UtcNow.ToUnixTimeMilliseconds()
    $ua = @{ "User-Agent" = "DemonKnight-SafeMode-Recover" }
    $apiHeaders = @{
        "User-Agent" = "DemonKnight-SafeMode-Recover"
        "Accept" = "application/vnd.github.raw"
    }
    $raw = "https://raw.githubusercontent.com/" + $Repo + "/" + $FromRef + "/"
    $cdn = "https://cdn.jsdelivr.net/gh/" + $Repo + "@" + $FromRef + "/"
    $api = "https://api.github.com/repos/" + $Repo + "/contents/"
    $apiAttempt = @{ Url = ($api + $Rel + "?ref=" + $FromRef); Headers = $apiHeaders }
    $rawAttempts = @(
        @{ Url = ($raw + $Rel + "?" + $bust); Headers = $ua },
        @{ Url = ($raw + $Rel); Headers = $ua },
        @{ Url = ($cdn + $Rel); Headers = $ua }
    )
    # Raw main can lag. If it is stale, GitHub contents API goes first.
    if ($PreferApi) { $attempts = @($apiAttempt) + $rawAttempts }
    else { $attempts = $rawAttempts + @($apiAttempt) }
    $last = $null
    foreach ($attempt in $attempts) {
        try { return Download-One $attempt.Url $attempt.Headers }
        catch { $last = $_ }
    }
    throw $last
}

function Get-PaperDollSeatClass([string]$Body) {
    $seatAt = $Body.IndexOf("class PaperDollSeatView")
    $hoverAt = $Body.IndexOf("class PewSeatHoverHighlight")
    if ($seatAt -lt 0 -or $hoverAt -lt 0 -or $hoverAt -le $seatAt) { return "" }
    return $Body.Substring($seatAt, $hoverAt - $seatAt)
}

function Assert-Body([string]$Rel, [string]$Body) {
    if ($Rel.EndsWith("GameLoopManager.cs")) {
        foreach ($need in @(
            "unlockedDraftCap","maxTotalDraftPool","bonusFrontlineSlots","freeDiceRollsRemaining",
            "nextWaveRecruitDiscountActive","nextWavePeaceTreatyActive","peaceTreatyLive",
            "nextWaveBonusTownSeconds","nextWaveHarderHordeActive","bountyTargetSeatIndex",
            "bountyTargetUnitId","nextWaveFrontlineShieldActive","victoryRewardPicked",
            "offeredVictoryReward0","EffectiveFrontlineSize","FormatVictoryGoldLedgerHeader",
            "TryBlockPausedTownAction","draft-cap-land","draft-cap-seat","draft-cap-hire","church-hud-dock","church-select-dock","march-sprite-highlight","sprite-hug-highlight","hud-horizontal","hud-purse-legends","legends-panel","church-alliances-dice","bribe-plus-2g","CurrentBribeBaseFee","no-gold-on-wipe","ComputeLossGoldTotal","ReclaimEarlyStartBonusIfWaveLost","no-gold-bribe-plus-2g","no-gold-bribe-plus-2g-clean-orange","knights-valor","get-hit-slot","peasant-hit-victory","victory-two-cards","victory-battle-layout","panel-cutoff-slowdown","unity-slow-open","safe-mode-ignore","SettleExperiencedWaveRivalries","EnsureBattleEngineReady")) {
            if ($Body.IndexOf($need) -lt 0) { throw "GameLoopManager.cs missing $need" }
        }
        if ($Body.Length -lt 50000) { throw "GameLoopManager.cs too short" }
    }
    if ($Rel.EndsWith("GameDataTypes.cs")) {
        if ($Body.IndexOf("partial class DraftCapRewards") -lt 0) {
            throw "GameDataTypes.cs missing DraftCapRewards embed"
        }
        if ($Body.IndexOf("draft-cap-hire") -lt 0 -or $Body.IndexOf("IsWarbandFull") -lt 0) {
            throw "GameDataTypes.cs missing hire-only draft cap"
        }
        if ($Body.IndexOf("church-hud-dock") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("PaidBribeFee") -lt 0 -or $Body.IndexOf("BribeSurchargeGold") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("FindGetHitSlot") -lt 0 -or $Body.IndexOf("SettleExperiencedWaveRivalries") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("KNIGHT'S VALOR") -lt 0 -or $Body.IndexOf("class UnitInfoDock") -lt 0 -or $Body.IndexOf("class ChurchStarGlyphs") -lt 0 -or $Body.IndexOf("FaceIsInstalled") -lt 0) {
            throw "GameDataTypes.cs missing victory-two-cards embed"
        }
        if ($Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0) {
            throw "GameDataTypes.cs missing two-card victory shuffle"
        }
        if ($Body.IndexOf("const string Bottom") -ge 0) {
            throw "GameDataTypes.cs still has Bottom dock"
        }
        if ($Body.IndexOf("IsRecruitLocked") -ge 0 -and $Body.IndexOf("IsRecruitLocked(RecruitInstance recruit) => false") -lt 0) {
            throw "GameDataTypes.cs IsRecruitLocked is not false"
        }
        if ($Body.IndexOf("pewSeatIndex >= Cap") -ge 0) {
            throw "GameDataTypes.cs still locks seats by draft cap"
        }
    }
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "victory-card-text"') -lt 0) {
        throw "PackageVersion is not victory-card-text"
    }
    if ($Rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs") -and ($Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("HasAssignedPackageId") -lt 0 -or $Body.IndexOf("SafeModeArthurianRestore OnLoad skip") -lt 0)) {
        throw "DemonKnightSafeModeCs0260Escape.cs missing unity-slow-open OnLoad skip"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs")) {
        $missing = @()
        if ($Body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0) { $missing += "SpriteIdentityKey" }
        if ($Body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) { $missing += "GetEntityId" }
        if ($Body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("victory-card-text", [StringComparison]::Ordinal) -lt 0) { $missing += "safe-mode-ignore" }
        if ($missing.Count -gt 0) {
            throw ("PaperDollSeatView.cs missing GetEntityId CS0619 fix (" + ($missing -join ", ") + ")")
        }
        if ($Body.Length -lt 40000) { throw "PaperDollSeatView.cs too short for a complete HardRestore" }
        $seat = Get-PaperDollSeatClass $Body
        if (-not $seat) { throw "PaperDollSeatView.cs missing the PaperDollSeatView class" }
        if ($seat.IndexOf("public RecruitInstance Bound { get; private set; }") -lt 0) {
            throw "PaperDollSeatView.cs missing Bound"
        }
        if ($seat.IndexOf("boundRecruit") -ge 0 -and $seat.IndexOf("RecruitInstance boundRecruit") -lt 0) {
            throw "PaperDollSeatView.cs references boundRecruit without declaring the field"
        }
        if ($seat.IndexOf("RecruitInstance boundRecruit") -lt 0) {
            throw "PaperDollSeatView.cs missing boundRecruit field"
        }
        if ($seat.IndexOf("IsRecruitLocked") -ge 0 -or $seat.IndexOf("IsSeatLocked") -ge 0 -or $seat.IndexOf('"LOCKED"') -ge 0) {
            throw "PaperDollSeatView.cs still locks seats by draft cap"
        }
        if ($Body.IndexOf("draft-cap-hire") -lt 0) { throw "PaperDollSeatView.cs missing draft-cap-hire" }
        if ($Body.IndexOf("CanReorderSeatSiblings") -lt 0) { throw "PaperDollSeatView.cs missing CanReorderSeatSiblings" }
        if ($Body.IndexOf("RememberSeatIndex") -lt 0) { throw "PaperDollSeatView.cs missing RememberSeatIndex" }
        if ($Body.IndexOf("GetAlphaOutlineSprite") -lt 0 -or $Body.IndexOf("ApplySpriteHugHighlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0) { throw "PaperDollSeatView.cs missing sprite-hug outline" }
        if ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("ThiefGlintSeconds") -lt 0) { throw "PaperDollSeatView.cs missing church-alliances-dice thief flash" }
        if ($Body.IndexOf("bribe-plus-2g") -lt 0) { throw "PaperDollSeatView.cs missing bribe-plus-2g" }
        if ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0) { throw "PaperDollSeatView.cs missing no-gold-bribe-plus-2g" }
        if ($Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("FriendCoverColor") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0) { throw "PaperDollSeatView.cs missing no-gold-bribe-plus-2g-clean-orange friend rim" }
        if ($Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VALOR") -lt 0) { throw "PaperDollSeatView.cs missing get-hit-slot pew label" }
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs")) {
        if ($Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
            throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
        }
        if ($Body.IndexOf("IsWarbandFull") -lt 0 -or $Body.IndexOf("IsRecruitLocked") -ge 0) {
            throw "SomersetChurchUI.cs still locks seats or lost the hire cap"
        }
        if ($Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("Knight's Valor") -lt 0 -or $Body.IndexOf("EnsureHudGoldLabel") -lt 0 -or $Body.IndexOf("EnsureLegendsHudButton") -lt 0 -or $Body.IndexOf("EnsureRuntimeLegendCodexPanel") -lt 0 -or $Body.IndexOf("ApplyReadableHudText") -lt 0 -or $Body.IndexOf("SelectChurchUnit") -lt 0 -or $Body.IndexOf("DeselectChurchUnit") -lt 0 -or $Body.IndexOf("RelayoutChurchSeatsAfterDock") -lt 0 -or $Body.IndexOf("EnsureRuntimeTavernDicePanel") -lt 0 -or $Body.IndexOf("ApplyUnitInfoDockLayout") -lt 0 -or $Body.IndexOf("Horde Arrives") -lt 0 -or $Body.IndexOf("AllianceColorKey") -lt 0 -or $Body.IndexOf("#C78547") -lt 0 -or $Body.IndexOf('"Legends"') -lt 0) {
            throw "SomersetChurchUI.cs missing get-hit-slot HUD / select / dock markers"
        }
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("EnsureUnitInfoDockBuilt") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("Unit Info: Left  [on]") -lt 0 -or $Body.IndexOf("UnitInfoDock.Bottom") -ge 0)) {
        throw "MainMenuUI.cs missing Left/Right unit info dock"
    }
    if ($Rel.EndsWith("AutoBattlerEngine.cs") -and ($Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("ComputeLossGoldTotal") -lt 0 -or $Body.IndexOf("ReclaimEarlyStartBonusIfWaveLost") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("TriggerHitVisual") -lt 0 -or $Body.IndexOf("TriggerWaveVictoryScreen") -lt 0)) {
        throw "AutoBattlerEngine.cs missing EnsureExists / victory-two-cards"
    }
    if ($Rel.EndsWith("TownSplitUIController.cs") -and ($Body.IndexOf("BindRuntimeDicePanel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0)) {
        throw "TownSplitUIController.cs missing BindRuntimeDicePanel / dice ante / no-gold-bribe-plus-2g markers"
    }
    if ($Rel.EndsWith("TavernDiceMinigame.cs") -and ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0 -or $Body.IndexOf("CurrentAnteGold") -lt 0)) {
        throw "TavernDiceMinigame.cs missing church-alliances-dice ante markers"
    }
    if ($Rel.EndsWith("LegendCodexUI.cs") -and ($Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("RewireLegendsToggleButton") -lt 0 -or $Body.IndexOf("class LegendCodexUI") -lt 0)) {
        throw "LegendCodexUI.cs missing legends-panel toggle markers"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and ($Body.IndexOf("victoryRewardPicked") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("No gold this wave") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0 -or $Body.IndexOf("KeepVictoryCanvasAlive") -lt 0 -or $Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("FitCardHelpScroll") -lt 0)) {
        throw "MerlinResurrectionManager.cs missing victoryRewardPicked / victory-two-cards"
    }
    if ($Rel.EndsWith("DemonKnightCompatApi.cs") -and ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("WaveLossGold = 0") -lt 0)) {
        throw "DemonKnightCompatApi.cs missing no-gold-bribe-plus-2g WaveLossGold 0"
    }
    if ($Rel.EndsWith("WarbandAutosave.cs") -and ($Body.IndexOf("unlockedDraftCap") -lt 0 -or $Body.IndexOf("resolvedRivalUnitIds") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0)) {
        throw "WarbandAutosave.cs missing unlockedDraftCap / resolvedRivalUnitIds / earnedPartyRespect"
    }
    if ($Rel.EndsWith("BattlefieldVisualizer.cs") -and ($Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("PlayHitFlash") -lt 0 -or $Body.IndexOf("ResolveActor") -lt 0)) {
        throw "BattlefieldVisualizer.cs missing peasant Get Hit actor resolve"
    }
    if ($Rel.EndsWith("UnitVisualActor.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("CombatPresentationSlots.GetHit") -lt 0)) {
        throw "UnitVisualActor.cs missing Get Hit playback"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("battle Block") -lt 0 -or $Body.IndexOf("Combat Timeline") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Get Hit Tab 7 slot"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("DeferredPromoteId") -lt 0 -or $Body.IndexOf("GetEntityId") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing GetEntityId CS0619 fix"
    }
}


function Get-EmbeddedPaperDoll {
    $b64 = @(
    "Ly8gdGlwOiB2aWN0b3J5LWNhcmQtdGV4dCDigJQgdmljdG9yeSByZXdhcmQgY2FyZHMgdXNlIHJlYWRhYmxlIHdyYXBwZWQg",
    "Y29weTsgbG9uZyB0ZXh0IHNjcm9sbHMgaW5zaWRlIHRoZSBjYXJkOyBFbmQgUnVuIGFuZCBOZXh0IE5pZ2h0IHN0YXkgY2xl",
    "YXI7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNhZmUtbW9kZS1pZ25vcmUg4oCUIFVuaXR5IDYu",
    "NSBHZXRJbnN0YW5jZUlEIENTMDYxOSB1c2VzIEdldEVudGl0eUlkOyBwZXcgb3V0bGluZSBjYWNoZSBhbmQgQXJjaGl0ZWN0",
    "IFNvZnRQcm9tb3RlIGtlZXAgdGhlIHNhbWUgaWRlbnRpdHk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0",
    "aXA6IHVuaXR5LXNsb3ctb3BlbiDigJQgU2FmZU1vZGUgT25Mb2FkIG5vIGxvbmdlciByZS1kb3dubG9hZHMgRWRpdG9yIGhv",
    "c3RzIG9uIGEgaGVhbHRoeSBsYXRlciBwYWNrYWdlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBw",
    "YW5lbC1jdXRvZmYtc2xvd2Rvd24g4oCUIHVuaXQgcGFuZWxzIGFuZCBuZXdzIHNjcm9sbCBmdWxseTsgY2h1cmNoIGV4dHJh",
    "cyBsaXN0IGlzIG5vdCByZWJ1aWx0IGV2ZXJ5IGZyYW1lOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiB2aWN0b3J5LWJhdHRsZS1sYXlvdXQg4oCUIHNtYWxsZXIgdmljdG9yeSBidXR0b25zIGFuZCBjYXJkcywgc2Nyb2xsaW5n",
    "IGluZm8gcGFuZWxzLCBleHRyYSB3YXJiYW5kIHBldyBsaXN0LCBzbWFsbGVyIGJhdHRsZSBzY2VuZSBhbmQgdW5pdHMsIEhQ",
    "IGJhcnMgYWJvdmUgaGVhZHMsIG5hbWVzIG9uIGhvdmVyOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiB2aWN0b3J5LXR3by1jYXJkcyDigJQgZWFjaCB3YXZlIHZpY3Rvcnkgc2hvd3MgdHdvIGRpc3RpbmN0IGNhcmRzLCBSTkct",
    "c2h1ZmZsZWQgZnJvbSB0aGUgZnVsbCAxMi10eXBlIHJld2FyZCBwb29sOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hl",
    "ZC4KLy8gdGlwOiBwZWFzYW50LWhpdC12aWN0b3J5IOKAlCBlbmVteSBoaXRzIG9uIHBlYXNhbnRzIHBsYXkgVGFiIDcgR2V0",
    "IEhpdDsgd29uIHdhdmVzIHNob3cgdGhlIHZpY3Rvcnkgc2NyZWVuOyBleHBlcmllbmNlZCBzdXJ2aXZvcnMgY2xlYXIgc2V0",
    "dGxlZCByaXZhbHJpZXM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGdldC1oaXQtc2xvdCDigJQg",
    "aW5jb21pbmcgaGl0cyBwbGF5IFRhYiA3IEdldCBIaXQ7IGRpY2UgQmxvY2sgcGxheXMgRGVmZW5kOyBlbXB0eSBHZXQgSGl0",
    "IGZhbGxzIGJhY2sgdG8gRGVmZW5kOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBrbmlnaHRzLXZh",
    "bG9yIOKAlCBwbGF5ZXItZmFjaW5nIEZ1bGwgUmVwb3J0IGhpcmUgYm9udXMgaXMgS25pZ2h0J3MgVmFsb3I7IGVmZmVjdCB1",
    "bmNoYW5nZWQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IG5vLWdvbGQtYnJpYmUtcGx1cy0yZy1j",
    "bGVhbi1vcmFuZ2Ug4oCUIG5vIGdvbGQgb24gd2lwZSwgUGF5IEJyaWJlICsyZywgYW5kIGEgY2xlYW5lciBkZWFyLWZyaWVu",
    "ZCBvcmFuZ2UgcmltOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBuby1nb2xkLWJyaWJlLXBsdXMt",
    "Mmcg4oCUIGxvc3Qgb3Igd2lwZWQgd2F2ZXMgcGF5IG5vIGdvbGQ7IFBheSBCcmliZSBzdGlsbCBjaGFyZ2VzIGRpc2NvdW50",
    "ZWQgQnJpYmVGZWUgcGx1cyAyZzsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogYnJpYmUtcGx1cy0y",
    "ZyDigJQgUGF5IEJyaWJlIGNoYXJnZXMgZGlzY291bnRlZCBCcmliZUZlZSBwbHVzIDJnIGV4dHJhOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBuby1nb2xkLW9uLXdpcGUg4oCUIHBld3Mgc3RheSBwdXQ7IGxvc3Qgd2F2ZXMg",
    "cGF5IG5vIGdvbGQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNsZWFuLW9yYW5nZS1oaWdobGln",
    "aHQg4oCUIGRlYXItZnJpZW5kIG9yYW5nZSBpcyBhIGNsZWFuZXIgc3ByaXRlIHJpbSwgbm90IGEgZmlsbGVkIGJveDsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogY2h1cmNoLWFsbGlhbmNlcy1kaWNlIOKAlCBzdWJ0bGVyIHB1",
    "cnBsZS9vcmFuZ2Ugc3ByaXRlIHJpbXM7IHF1aWNrZXIgb25lLXRoaWVmIHJlZCBmbGFzaDsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCi8vIHRpcDogbGVnZW5kcy1wYW5lbCDigJQgcGV3cyBzdGF5IHB1dCB3aGlsZSBIVUQgTGVnZW5kcyBv",
    "cGVucyB0aGUgcGFuZWw7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGh1ZC1wdXJzZS1sZWdlbmRz",
    "IOKAlCBwZXdzIHN0YXkgcHV0IHdoaWxlIFJveWFsIEdvbGQgYW5kIExlZ2VuZHMgcmV0dXJuIHRvIHRoZSBIVUQ7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGh1ZC1ob3Jpem9udGFsIOKAlCBwZXdzIHN0YXkgcHV0IHdoaWxl",
    "IHRoZSBjaHVyY2ggSFVEIHN0cmV0Y2hlczsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc3ByaXRl",
    "LWh1Zy1oaWdobGlnaHQg4oCUIHB1cnBsZS9vcmFuZ2UgbWFya3MgZm9sbG93IGJvZHkgc3ByaXRlIGFscGhhLCBub3QgdGhl",
    "IHBldyByZWN0YW5nbGU7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IG1hcmNoLXNwcml0ZS1oaWdo",
    "bGlnaHQg4oCUIHB1cnBsZSByaXZhbHJ5IGFuZCBvcmFuZ2UgZnJpZW5kIG1hcmtzIGFyZSBzcHJpdGUgb3V0bGluZXMsIG5v",
    "dCBmaWxsZWQgYm94ZXM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNodXJjaC1zZWxlY3QtZG9j",
    "ayDigJQgTE1CIHNlbGVjdHMsIFJNQiBkZXNlbGVjdHM7IHNlYXQgaW5kZXggc3Vydml2ZXMgZG9jayByZWZsb3c7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNodXJjaC1odWQtZG9jayDigJQgc2tpcCBQZXdTZWF0SG92ZXJI",
    "aWdobGlnaHQgc2libGluZyBjaGFuZ2VzIHdoaWxlIHRoZSBzZWF0IGlzIGRpc2FibGluZzsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2FwLWhpcmUg4oCUIHBld3Mgc3RheSBhY2Nlc3NpYmxlOyB3YXJiYW5kIGhp",
    "cmUgY2FwIHN0YXJ0cyBhdCAxMDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2FwLXNl",
    "YXQg4oCUIFBhcGVyRG9sbFNlYXRWaWV3IGRlY2xhcmVzIGJvdW5kUmVjcnVpdCBmb3IgbG9jayBjaHJvbWU7IEJvdW5kIHN0",
    "YXlzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAtbGFuZCDigJQgRm9yY2UgU3lu",
    "YyBIYXJkUmVzdG9yZXMgR2FtZUxvb3AgZHJhZnQtY2FwIGZpZWxkcyB3aXRoIGNhbGxlcnM7IFBhcGVyRG9sbCBsb2NrIHVz",
    "ZXMgYm91bmRSZWNydWl0OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAtcmV3YXJk",
    "cyDigJQgZHJhZnQgY2FwIDEwLzQ4LCBVbml0cyBuL2NhcCBIVUQsIHBvc3Qtd2F2ZSB2aWN0b3J5IHJld2FyZHM7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHZpY3RvcnktZm91ci1wYW5lbHMg4oCUIGdvbGQgbGVkZ2VyIGlz",
    "IGEgZm91cnRoIHNjcm9sbCBwYW5lbCBiZXNpZGUgVE9QIFVOSVRTIC8gRGVhdGhzIC8gU3Vydml2b3JzOyBTb2Z0UHJvbW90",
    "ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBoZWFydHMtaW5saW5lLWxpc3RzIOKAlCB2aWN0b3J5IOKZpSBpbiBlYWNo",
    "IG5hbWUgcm93IChvbmUgVW5pdFJvc3Rlckxpc3QpOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2",
    "ZXRlcmFuLXN0YXJzIOKAlCBlYWNoIHN1cnZpdmVkIHdhdmUgYWRkcyBvbmUg4piFLCB1bmNhcHBlZDsgU29mdFByb21vdGUg",
    "UGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogcml2YWxyeS1oaWdobGlnaHQg4oCUIFNldFJpdmFscnlDb3ZlciBwYWludHMg",
    "YSBwdXJwbGUgcGFydGx5IHRyYW5zcGFyZW50IHdhc2ggb24gbGl2ZSByaXZhbHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50",
    "b3VjaGVkLgovLyB0aXA6IHNlYXR2aWV3LXN5bmMtbGFuZCDigJQgRm9yY2UgU3luYyBtdXN0IGtlZXAgRmxhc2hUaGllZkds",
    "aW50IGluc2lkZSBQYXBlckRvbGxTZWF0VmlldzsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc2Vh",
    "dHZpZXctY29tcGlsZS1zY29wZSDigJQgRmxhc2hUaGllZkdsaW50IGxpdmVzIGluc2lkZSBQYXBlckRvbGxTZWF0Vmlldywg",
    "YmVmb3JlIE1vZHVsYXJTcHJpdGVBbmltYXRvcjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc2Vh",
    "dHZpZXctZmxhc2h0aGllZi1jczAxMDMg4oCUIEVuc3VyZU1vZHVsYXJMYXllcnMgKyBGbGFzaFRoaWVmR2xpbnQgc3RheSBv",
    "biB0aGUgc2VhdCB2aWV3OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBrZXlib2FyZC1zZWxlY3Rv",
    "ciDigJQgU2V0S2V5Ym9hcmRGb2N1c2VkIGZvciBXQVNEL2Fycm93IHBldyBmb2N1czsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCi8vIHRpcDogd2FyYmFuZC1pbnRlbC10aGllZiDigJQgaGlyZSByZXZlYWwgVkZYIG9ubHkgKG5vIGZyZWUg",
    "U2NvdXQgdW5sb2NrKTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZmF2b3JpdGUtaGVhcnQtbGFu",
    "ZCDigJQgRmF2b3JpdGVIZWFydEJhZGdlIGNvbXBpbGVzIGZyb20gR2FtZURhdGFUeXBlcyArIEhhcmRSZXN0b3JlOyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBmaXgtYmF0dGxlLWZhY2luZy1hcHBseSDigJQgQ2h1cmNoIGJv",
    "ZHkgTVVTVCBrZWVwICgpID0+IENsb3NlRmxvYXRpbmdNb2RhbHMoKSB3cmFwcyAoQ1MxNTAzKTsgVGlwTGFkZGVyIEhhcmRU",
    "aXAtcGluIENodXJjaCBGSVJTVDsgU29mdFByb21vdGUgUGVyc2lzdCBuZXZlciBlZGl0LiBUcnlCbG9jayByZXRhaW5lZC4K",
    "Ly8gdGlwOiBmaXgtYmF0dGxlLWZhY2luZy1hcHBseSDigJQgQXJjaGl0ZWN0IEZsaXAgR29vZC9FdmlsIGZhY2luZyBhcHBs",
    "aWVzIGluIGJhdHRsZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93bkFjdGlvbiBy",
    "ZXRhaW5lZC4KLy8gdGlwOiB0aXBsYWRkZXItY2h1cmNoLWxhbWJkYS1waW4g4oCUIENodXJjaCBVbml0eUFjdGlvbiB3cmFw",
    "IENsb3NlRmxvYXRpbmdNb2RhbHMgKENTMTUwMyk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHRp",
    "cGVzY2FwZS1oYXJkdGlwLWZpcnN0IOKAlCBIYXJkVGlwLXBpbiBGSVJTVCB2aWEgVGlwRXNjYXBlIFRpcExhZGRlcjsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc3luYy1waW4taGFyZHRpcC1hY3RvcnMg4oCUIFRpcExhZGRl",
    "ciBNdXN0UmVzdG9yZSBIYXJkVGlwLXBpbiBVVkEvVlNCL0NodXJjaDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu",
    "IFRyeUJsb2NrUGF1c2VkVG93bkFjdGlvbiByZXRhaW5lZC4KLy8gdGlwOiBzeW5jLWFjY2VwdC10aXAtYWN0b3JzIOKAlCBj",
    "b21wYW5pb24gdGlwIGJ1bXA7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJhdHRsZS1iZy1mdWxs",
    "c2NyZWVuIOKAlCBiYXR0bGUgQkcgY292ZXIgZnVsbHNjcmVlbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRy",
    "eUJsb2NrUGF1c2VkVG93bkFjdGlvbiByZXRhaW5lZC4KLy8gdGlwOiBmaXgtc3RhcnMtYmxlZWQtcGFuZWxzIOKAlCBwZXcg",
    "4piFIG5ldmVyIGJsZWVkIHRocm91Z2ggdG93biBtb2RhbHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLiBUcnlC",
    "bG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQuCi8vIHRpcDogZm9yY2Utd3JpdGUtdGlwLWFjdG9ycy1tZW51IOKAlCBl",
    "bWJlZCBBcnRodXJpYW4vISEhIEZvcmNlIFdyaXRlIFRpcCBBY3RvcnMgT25seSAoSGFyZFRpcC1waW4gR2FtZUxvb3ArVVZB",
    "K1ZTQitDaHVyY2g7IG5vIFRpcExhZGRlciBGb3JjZSBTeW5jKTsgU29mdFByb21vdGUgUGVyc2lzdCBuZXZlciBlZGl0Lgp1",
    "c2luZyBTeXN0ZW07CnVzaW5nIFVuaXR5RW5naW5lOwp1c2luZyBVbml0eUVuZ2luZS5FdmVudFN5c3RlbXM7CnVzaW5nIFVu",
    "aXR5RW5naW5lLlVJOwp1c2luZyBUTVBybzsKdXNpbmcgU3lzdGVtLkNvbGxlY3Rpb25zOwp1c2luZyBTeXN0ZW0uQ29sbGVj",
    "dGlvbnMuR2VuZXJpYzsKCm5hbWVzcGFjZSBBcnRodXJpYW5BdXRvYmF0dGxlcgp7CiAgICAvLy8gPHN1bW1hcnk+CiAgICAv",
    "Ly8gUGV3IHNlYXQ6IHNpbmdsZSBTcHJpdGUgb24gQm9keSAobm8gcGFwZXJkb2xsIE91dGZpdC9IZWFkL1Byb3Agc3RhY2sp",
    "LgogICAgLy8vIERyaXZlbiBieSA8c2VlIGNyZWY9IlRvd25zZm9sa0FwcGVhcmFuY2UiLz4ucG9zZUluZGV4IOKGkiBNb2R1",
    "bGFyU3ByaXRlTGlicmFyeS5iYXNlUG9zZXMuCiAgICAvLy8gPC9zdW1tYXJ5PgogICAgcHVibGljIGNsYXNzIFBhcGVyRG9s",
    "bFNlYXRWaWV3IDogTW9ub0JlaGF2aW91cgogICAgewogICAgICAgIHB1YmxpYyBJbWFnZSBib2R5TGF5ZXI7CiAgICAgICAg",
    "cHVibGljIEltYWdlIG91dGZpdExheWVyOwogICAgICAgIHB1YmxpYyBJbWFnZSBoZWFkTGF5ZXI7CiAgICAgICAgcHVibGlj",
    "IEltYWdlIHByb3BMYXllcjsKICAgICAgICBwdWJsaWMgSW1hZ2UgbW9vZExheWVyOwogICAgICAgIHB1YmxpYyBCdXR0b24g",
    "c2VhdEJ1dHRvbjsKICAgICAgICBwdWJsaWMgVGV4dE1lc2hQcm9VR1VJIHNlYXRMYWJlbDsKICAgICAgICBwdWJsaWMgUmVj",
    "cnVpdEluc3RhbmNlIEJvdW5kIHsgZ2V0OyBwcml2YXRlIHNldDsgfQogICAgICAgIC8vIHRpcDogZHJhZnQtY2FwLWhpcmUg",
    "4oCUIGJvdW5kUmVjcnVpdCBzdGF5cyBkZWNsYXJlZCBvbiBQYXBlckRvbGxTZWF0Vmlldy4gUGV3U2VhdEhvdmVySGlnaGxp",
    "Z2h0LmJvdW5kUmVjcnVpdCBpcyBhIGRpZmZlcmVudCBjbGFzcy4gU2VhdHMgYXJlIG5ldmVyIGxvY2tlZCBieSBkcmFmdCBj",
    "YXAuCiAgICAgICAgUmVjcnVpdEluc3RhbmNlIGJvdW5kUmVjcnVpdDsKICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiBjaHVy",
    "Y2gtc2VsZWN0LWRvY2sg4oCUIHBldyBpbmRleCBrZXB0IHNvIGRvY2sgcmVmbG93IG5ldmVyIHJlYnVpbGRzIHNlYXRzLjwv",
    "c3VtbWFyeT4KICAgICAgICBwdWJsaWMgaW50IFNlYXRJbmRleCB7IGdldDsgcHJpdmF0ZSBzZXQ7IH0gPSAtMTsKCiAgICAg",
    "ICAgc3RhdGljIGJvb2wgX2xvZ2dlZEZpcnN0QmluZDsKCiAgICAgICAgcHVibGljIHZvaWQgUmVtZW1iZXJTZWF0SW5kZXgo",
    "aW50IHNlYXRJbmRleCkKICAgICAgICB7CiAgICAgICAgICAgIFNlYXRJbmRleCA9IHNlYXRJbmRleDsKICAgICAgICB9Cgog",
    "ICAgICAgIC8vLyA8c3VtbWFyeT5MZWdhY3k6IGxlZnQtY2xpY2sgPSBzZWxlY3QuIFByZWZlciB0aGUgaG92ZXIvUk1CIG92",
    "ZXJsb2FkLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kKFJlY3J1aXRJbnN0YW5jZSByZWNydWl0LCBTeXN0",
    "ZW0uQWN0aW9uPFJlY3J1aXRJbnN0YW5jZT4gb25DbGljaykgPT4KICAgICAgICAgICAgQmluZCgKICAgICAgICAgICAgICAg",
    "IHJlY3J1aXQsCiAgICAgICAgICAgICAgICBvbkxlZnRDbGljazogKCkgPT4gb25DbGljaz8uSW52b2tlKHJlY3J1aXQpLAog",
    "ICAgICAgICAgICAgICAgb25Ib3ZlcjogbnVsbCwKICAgICAgICAgICAgICAgIG9uUmlnaHRDbGljazogKCkgPT4gb25DbGlj",
    "az8uSW52b2tlKHJlY3J1aXQpKTsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyBIb3ZlciDihpIgdW5pdCBp",
    "bmZvIChubyBsb2NrKS4gTE1CIOKGkiBzZWxlY3QuIFJNQiDihpIgZGVzZWxlY3QuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4K",
    "ICAgICAgICBwdWJsaWMgdm9pZCBCaW5kKAogICAgICAgICAgICBSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCwKICAgICAgICAg",
    "ICAgQWN0aW9uIG9uTGVmdENsaWNrLAogICAgICAgICAgICBBY3Rpb24gb25Ib3ZlciwKICAgICAgICAgICAgQWN0aW9uIG9u",
    "UmlnaHRDbGljaykKICAgICAgICAgICAgPT4gQmluZChyZWNydWl0LCBvbkxlZnRDbGljaywgb25Ib3Zlciwgb25SaWdodENs",
    "aWNrLCB1c2VMaWJyYXJ5QXJ0OiB0cnVlKTsKCiAgICAgICAgLy8vIDxwYXJhbSBuYW1lPSJ1c2VMaWJyYXJ5QXJ0Ij4KICAg",
    "ICAgICAvLy8gRmFsc2UgPSBjaHVyY2ggcGV3czogY2FsbGVyIHBhaW50cyBCT0RZIHZpYSBDbGFzc1Nwcml0ZVBvb2wgLyBT",
    "dGFnZUxheW91dCBhc3NpZ24tZ3VpZGUKICAgICAgICAvLy8gdGhlbiBvcHRpb25hbCBGQUNFIG92ZXJsYXkgdmlhIEFwcGx5",
    "RmFjZU92ZXJsYXkgKFRhYiA1KS4gTmV2ZXIgZmFjZS1hcy1ib2R5LgogICAgICAgIC8vLyA8L3BhcmFtPgogICAgICAgIHB1",
    "YmxpYyB2b2lkIEJpbmQoCiAgICAgICAgICAgIFJlY3J1aXRJbnN0YW5jZSByZWNydWl0LAogICAgICAgICAgICBBY3Rpb24g",
    "b25MZWZ0Q2xpY2ssCiAgICAgICAgICAgIEFjdGlvbiBvbkhvdmVyLAogICAgICAgICAgICBBY3Rpb24gb25SaWdodENsaWNr",
    "LAogICAgICAgICAgICBib29sIHVzZUxpYnJhcnlBcnQpCiAgICAgICAgewogICAgICAgICAgICBCb3VuZCA9IHJlY3J1aXQ7",
    "CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IHJlY3J1aXQ7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1",
    "bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVOb25Nb2R1bGFySW1hZ2VzKGxheWVycyk7CgogICAgICAgICAgICBpZiAo",
    "cmVjcnVpdCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAocmVjcnVpdC5hcHBlYXJhbmNlID09",
    "IG51bGwgJiYgdXNlTGlicmFyeUFydCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgbGliID0g",
    "VG93bnNmb2xrVmlzdWFsQXBwbGllci5MaWJyYXJ5OwogICAgICAgICAgICAgICAgICAgIHJlY3J1aXQuYXBwZWFyYW5jZSA9",
    "IFRvd25zZm9sa0FwcGVhcmFuY2UuR2VuZXJhdGUoCiAgICAgICAgICAgICAgICAgICAgICAgIHJlY3J1aXQudW5pdFR5cGUs",
    "IHJlY3J1aXQudW5pdElELCByZWNydWl0LnBld1NlYXRJbmRleCwgbGliKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgICAgIHJlY3J1aXQuYXBwZWFyYW5jZT8uQmluZFNlYXRTYWx0KHJlY3J1aXQucGV3U2VhdEluZGV4KTsKICAgICAgICAg",
    "ICAgfQoKICAgICAgICAgICAgaWYgKHVzZUxpYnJhcnlBcnQpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIFRvd25z",
    "Zm9sa1Zpc3VhbEFwcGxpZXIuQXBwbHkocmVjcnVpdD8uYXBwZWFyYW5jZSwgbGF5ZXJzLCByZWNydWl0KTsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSAhPSBu",
    "dWxsKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IG51bGw7CiAg",
    "ICAgICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuY29sb3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5ZiwgMC40",
    "MGYpOwogICAgICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LmVuYWJsZWQgPSB0cnVlOwogICAgICAgICAgICAgICAgfQog",
    "ICAgICAgICAgICAgICAgaWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgeyBsYXllcnMub3V0Zml0LnNwcml0ZSA9IG51bGw7",
    "IGxheWVycy5vdXRmaXQuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgICAgICBpZiAobGF5ZXJzLmhlYWQgIT0gbnVs",
    "bCkgeyBsYXllcnMuaGVhZC5zcHJpdGUgPSBudWxsOyBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAg",
    "ICAgICAgIGlmIChsYXllcnMucHJvcCAhPSBudWxsKSB7IGxheWVycy5wcm9wLnNwcml0ZSA9IG51bGw7IGxheWVycy5wcm9w",
    "LmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoIV9sb2dnZWRGaXJzdEJpbmQgJiYg",
    "cmVjcnVpdCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBfbG9nZ2VkRmlyc3RCaW5kID0gdHJ1ZTsK",
    "ICAgICAgICAgICAgICAgIHN0cmluZyBib2R5TmFtZSA9IGxheWVycy5ib2R5ICE9IG51bGwgJiYgbGF5ZXJzLmJvZHkuc3By",
    "aXRlICE9IG51bGwKICAgICAgICAgICAgICAgICAgICA/IGxheWVycy5ib2R5LnNwcml0ZS5uYW1lIDogIk5VTEwiOwogICAg",
    "ICAgICAgICAgICAgRGVidWcuTG9nKAogICAgICAgICAgICAgICAgICAgICQiW0RlbW9uS25pZ2h0XSBGaXJzdCBwZXcgQmlu",
    "ZCAne3JlY3J1aXQuY2hhcmFjdGVyTmFtZX0nIHVzZUxpYnJhcnlBcnQ9e3VzZUxpYnJhcnlBcnR9IGJvZHk9e2JvZHlOYW1l",
    "fSIpOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAobW9vZExheWVyICE9IG51bGwpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIG1vb2RMYXllci5zcHJpdGUgPSByZWNydWl0ICE9IG51bGwgPyByZWNydWl0Lm1vb2RPdmVybGF5U3By",
    "aXRlIDogbnVsbDsKICAgICAgICAgICAgICAgIG1vb2RMYXllci5lbmFibGVkID0gcmVjcnVpdCAhPSBudWxsICYmIHJlY3J1",
    "aXQubW9vZE92ZXJsYXlTcHJpdGUgIT0gbnVsbDsKICAgICAgICAgICAgICAgIG1vb2RMYXllci50cmFuc2Zvcm0uU2V0QXNM",
    "YXN0U2libGluZygpOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoc2VhdExhYmVsICE9IG51bGwpCiAgICAgICAg",
    "ICAgIHsKICAgICAgICAgICAgICAgIGJvb2wgaGFzQXJ0ID0gbGF5ZXJzLmJvZHkgIT0gbnVsbCAmJiBsYXllcnMuYm9keS5z",
    "cHJpdGUgIT0gbnVsbDsKICAgICAgICAgICAgICAgIGlmIChyZWNydWl0ICE9IG51bGwgJiYgcmVjcnVpdC5pc1NpcmVuRW5j",
    "aGFudHJlc3MpIHNlYXRMYWJlbC50ZXh0ID0gIuKZqiI7CiAgICAgICAgICAgICAgICBlbHNlIGlmICghaGFzQXJ0ICYmIHJl",
    "Y3J1aXQgIT0gbnVsbCkgc2VhdExhYmVsLnRleHQgPSByZWNydWl0LnVuaXRUeXBlLlRvU3RyaW5nKClbLi4xXTsKICAgICAg",
    "ICAgICAgICAgIGVsc2Ugc2VhdExhYmVsLnRleHQgPSAiIjsKICAgICAgICAgICAgICAgIGlmIChyZWNydWl0ICE9IG51bGwg",
    "JiYgcmVjcnVpdC5oYXNTcG9uc29yc0VkZ2UpCiAgICAgICAgICAgICAgICAgICAgc2VhdExhYmVsLnRleHQgPSBzdHJpbmcu",
    "SXNOdWxsT3JFbXB0eShzZWF0TGFiZWwudGV4dCkgPyAi4piFIFZBTE9SIiA6IHNlYXRMYWJlbC50ZXh0ICsgIiDimIUiOwog",
    "ICAgICAgICAgICAgICAgaWYgKHJlY3J1aXQgIT0gbnVsbCAmJiBEcmFmdENhcFJld2FyZHMuSXNCb3VudHlTZWF0KHJlY3J1",
    "aXQpKQogICAgICAgICAgICAgICAgICAgIHNlYXRMYWJlbC50ZXh0ID0gc3RyaW5nLklzTnVsbE9yRW1wdHkoc2VhdExhYmVs",
    "LnRleHQpID8gIisxMDBnIiA6IHNlYXRMYWJlbC50ZXh0ICsgIiArMTAwZyI7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAg",
    "IGlmIChyZWNydWl0ICE9IG51bGwgJiYgcmVjcnVpdC5Jc01lbGVlU3R1Y2tJbkJhY2tSb3cgJiYgc2VhdExhYmVsICE9IG51",
    "bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHNlYXRMYWJlbC5jb2xvciA9IG5ldyBDb2xvcigxZiwgMC43MmYs",
    "IDAuMmYpOwogICAgICAgICAgICAgICAgaWYgKHN0cmluZy5Jc051bGxPckVtcHR5KHNlYXRMYWJlbC50ZXh0KSkgc2VhdExh",
    "YmVsLnRleHQgPSAiISI7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZSBpZiAoc2VhdExhYmVsICE9IG51bGwpCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGlmIChib3VuZFJlY3J1aXQgIT0gbnVsbCAmJiBEcmFmdENhcFJld2FyZHMu",
    "SXNCb3VudHlTZWF0KGJvdW5kUmVjcnVpdCkpCiAgICAgICAgICAgICAgICAgICAgc2VhdExhYmVsLmNvbG9yID0gbmV3IENv",
    "bG9yKDFmLCAwLjg0ZiwgMC4yMmYpOwogICAgICAgICAgICAgICAgZWxzZQogICAgICAgICAgICAgICAgICAgIHNlYXRMYWJl",
    "bC5jb2xvciA9IG5ldyBDb2xvcigwLjk1ZiwgMC45ZiwgMC44Zik7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmIChz",
    "ZWF0QnV0dG9uID09IG51bGwpIHNlYXRCdXR0b24gPSBHZXRDb21wb25lbnQ8QnV0dG9uPigpID8/IGdhbWVPYmplY3QuQWRk",
    "Q29tcG9uZW50PEJ1dHRvbj4oKTsKICAgICAgICAgICAgc2VhdEJ1dHRvbi5pbnRlcmFjdGFibGUgPSB0cnVlOwogICAgICAg",
    "ICAgICBpZiAoc2VhdEJ1dHRvbi50YXJnZXRHcmFwaGljID09IG51bGwgJiYgbGF5ZXJzLmJvZHkgIT0gbnVsbCkKICAgICAg",
    "ICAgICAgICAgIHNlYXRCdXR0b24udGFyZ2V0R3JhcGhpYyA9IGxheWVycy5ib2R5OwogICAgICAgICAgICAvLyBObyBDb2xv",
    "clRpbnQgd2FzaCDigJQgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IGRyYXdzIGFuIG91dGxpbmUgc28gYXJ0IHN0YXlzIHJlYWRh",
    "YmxlLgogICAgICAgICAgICBzZWF0QnV0dG9uLnRyYW5zaXRpb24gPSBTZWxlY3RhYmxlLlRyYW5zaXRpb24uTm9uZTsKICAg",
    "ICAgICAgICAgc2VhdEJ1dHRvbi5vbkNsaWNrLlJlbW92ZUFsbExpc3RlbmVycygpOwogICAgICAgICAgICBpZiAob25MZWZ0",
    "Q2xpY2sgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHNlYXRCdXR0b24ub25DbGljay5BZGRMaXN0ZW5lcigoKSA9PiBvbkxl",
    "ZnRDbGljaygpKTsKCiAgICAgICAgICAgIFBld1NlYXRIb3ZlckhpZ2hsaWdodC5FbnN1cmUoCiAgICAgICAgICAgICAgICBn",
    "YW1lT2JqZWN0LAogICAgICAgICAgICAgICAgcmVjcnVpdCAhPSBudWxsLAogICAgICAgICAgICAgICAgb25Ib3ZlckluZm86",
    "IG9uSG92ZXIsCiAgICAgICAgICAgICAgICBvblJpZ2h0Q2xpY2s6IG9uUmlnaHRDbGljayk7CiAgICAgICAgICAgIEdldENv",
    "bXBvbmVudDxQZXdTZWF0SG92ZXJIaWdobGlnaHQ+KCk/LkJpbmRSZWNydWl0KHJlY3J1aXQpOwogICAgICAgICAgICBWaWN0",
    "b3J5U3RhckJhZGdlLkFwcGx5KHRyYW5zZm9ybSwgcmVjcnVpdCk7CiAgICAgICAgICAgIEZhdm9yaXRlSGVhcnRCYWRnZS5B",
    "cHBseSh0cmFuc2Zvcm0sIHJlY3J1aXQpOwoKICAgICAgICAgICAgdmFyIGFuaW0gPSBNb2R1bGFyU3ByaXRlQW5pbWF0b3Iu",
    "RW5zdXJlT24oZ2FtZU9iamVjdCk7CiAgICAgICAgICAgIGlmICh1c2VMaWJyYXJ5QXJ0KQogICAgICAgICAgICAgICAgYW5p",
    "bT8uQ29uZmlndXJlUGFwZXJEb2xsKHRoaXMsIHJlY3J1aXQpOwogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgICAgICBh",
    "bmltPy5Db25maWd1cmVBc3NpZ25lZE9ubHlQYXBlckRvbGwodGhpcywgcmVjcnVpdCk7CiAgICAgICAgfQoKICAgICAgICAv",
    "Ly8gPHN1bW1hcnk+Rm9yY2UgYm9keSB0byBTdGFnZSBQbGFjZXIgLyBUYWIgNCBjbGFzcy1wb29sIHNwcml0ZSAobmV2ZXIg",
    "YSBUYWIgNSBmYWNlKS48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQXBwbHlBc3NpZ25lZEJvZHlTcHJpdGUoU3By",
    "aXRlIHNwKQogICAgICAgIHsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJMYXllcnMoKTsKICAgICAg",
    "ICAgICAgSGlkZU5vbk1vZHVsYXJJbWFnZXMobGF5ZXJzKTsKICAgICAgICAgICAgaWYgKGxheWVycy5ib2R5ID09IG51bGwp",
    "IHJldHVybjsKICAgICAgICAgICAgLy8gU29mdC1mYWlsOiByZWZ1c2UgZmFjZS1wb29sIHNwcml0ZXMgYXMgYm9keS4KICAg",
    "ICAgICAgICAgaWYgKHNwICE9IG51bGwgJiYgTGVnZW5kUGV3UG9ydHJhaXRBcHBsaWVyLklzRmFjZVBvb2xTcHJpdGUoc3Ap",
    "KQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBEZWJ1Zy5Mb2dXYXJuaW5nKCJbRGVtb25LbmlnaHRdIFNvZnQtZmFp",
    "bCBBcHBseUFzc2lnbmVkQm9keVNwcml0ZTogcmVmdXNpbmcgZmFjZS1wb29sIHNwcml0ZSAiICsgc3AubmFtZSk7CiAgICAg",
    "ICAgICAgICAgICBzcCA9IG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgbGF5ZXJzLmJvZHkuc3ByaXRlID0gc3A7",
    "CiAgICAgICAgICAgIGxheWVycy5ib2R5LmNvbG9yID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIGxheWVycy5ib2R5LmVu",
    "YWJsZWQgPSBzcCAhPSBudWxsOwogICAgICAgICAgICBsYXllcnMuYm9keS5wcmVzZXJ2ZUFzcGVjdCA9IHRydWU7CiAgICAg",
    "ICAgICAgIGlmIChsYXllcnMub3V0Zml0ICE9IG51bGwpIHsgbGF5ZXJzLm91dGZpdC5zcHJpdGUgPSBudWxsOyBsYXllcnMu",
    "b3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAobGF5ZXJzLnByb3AgIT0gbnVsbCkgeyBsYXllcnMu",
    "cHJvcC5zcHJpdGUgPSBudWxsOyBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgLy8gS2VlcCBl",
    "eGlzdGluZyBmYWNlIG92ZXJsYXkgaWYgYW55IOKAlCBBcHBseUZhY2VPdmVybGF5IHNldHMgSGVhZCBzZXBhcmF0ZWx5Lgog",
    "ICAgICAgICAgICB2YXIgYW5pbSA9IEdldENvbXBvbmVudDxNb2R1bGFyU3ByaXRlQW5pbWF0b3I+KCk7CiAgICAgICAgICAg",
    "IGlmIChhbmltICE9IG51bGwpIGFuaW0uTG9ja0JvZHlTcHJpdGUodHJ1ZSk7CiAgICAgICAgICAgIEdldENvbXBvbmVudDxQ",
    "ZXdTZWF0SG92ZXJIaWdobGlnaHQ+KCk/LlJlZnJlc2hMaW5rSGlnaGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICAvLy8g",
    "PHN1bW1hcnk+CiAgICAgICAgLy8vIE9wdGlvbmFsIFRhYiA1IGZhY2Utb25seSBvdmVybGF5IG9uIEhlYWQuIE5ldmVyIHdy",
    "aXRlcyBib2R5U3ByaXRlLgogICAgICAgIC8vLyBTb2Z0LWZhaWxzIGJvZHktcG9vbCBzcHJpdGVzIGFzc2lnbmVkIGFzIGZh",
    "Y2VzLgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQXBwbHlGYWNlT3ZlcmxheShTcHJpdGUg",
    "ZmFjZSkKICAgICAgICB7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAg",
    "ICAgIGlmIChsYXllcnMuaGVhZCA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGlmIChmYWNlICE9IG51bGwgJiYgTGVn",
    "ZW5kUGV3UG9ydHJhaXRBcHBsaWVyLklzQm9keVBvb2xTcHJpdGUoZmFjZSkpCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIERlYnVnLkxvZ1dhcm5pbmcoIltEZW1vbktuaWdodF0gU29mdC1mYWlsIEFwcGx5RmFjZU92ZXJsYXk6IHJlZnVzaW5n",
    "IGJvZHktcG9vbCBzcHJpdGUgIiArIGZhY2UubmFtZSk7CiAgICAgICAgICAgICAgICBmYWNlID0gbnVsbDsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICBsYXllcnMuaGVhZC5zcHJpdGUgPSBmYWNlOwogICAgICAgICAgICBsYXllcnMuaGVhZC5jb2xv",
    "ciA9IENvbG9yLndoaXRlOwogICAgICAgICAgICBsYXllcnMuaGVhZC5wcmVzZXJ2ZUFzcGVjdCA9IHRydWU7CiAgICAgICAg",
    "ICAgIGxheWVycy5oZWFkLmVuYWJsZWQgPSBmYWNlICE9IG51bGw7CiAgICAgICAgICAgIGlmIChCb3VuZCAhPSBudWxsKQog",
    "ICAgICAgICAgICAgICAgQm91bmQuaGVhZFNwcml0ZSA9IGZhY2U7CiAgICAgICAgICAgIEdldENvbXBvbmVudDxQZXdTZWF0",
    "SG92ZXJIaWdobGlnaHQ+KCk/LlJlZnJlc2hMaW5rSGlnaGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1h",
    "cnk+U29saWQgLyBlbXB0eSBzZWF0IOKAlCBubyBsaWJyYXJ5IGNvcHkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lk",
    "IENsZWFyQm9keVRvU29saWQoKQogICAgICAgIHsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJMYXll",
    "cnMoKTsKICAgICAgICAgICAgSGlkZU5vbk1vZHVsYXJJbWFnZXMobGF5ZXJzKTsKICAgICAgICAgICAgaWYgKGxheWVycy5i",
    "b2R5ID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgbGF5ZXJzLmJvZHkuc3ByaXRlID0gbnVsbDsKICAgICAgICAgICAg",
    "bGF5ZXJzLmJvZHkuY29sb3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5ZiwgMC40MGYpOwogICAgICAgICAgICBs",
    "YXllcnMuYm9keS5lbmFibGVkID0gdHJ1ZTsKICAgICAgICAgICAgaWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgeyBsYXll",
    "cnMub3V0Zml0LnNwcml0ZSA9IG51bGw7IGxheWVycy5vdXRmaXQuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlm",
    "IChsYXllcnMuaGVhZCAhPSBudWxsKSB7IGxheWVycy5oZWFkLnNwcml0ZSA9IG51bGw7IGxheWVycy5oZWFkLmVuYWJsZWQg",
    "PSBmYWxzZTsgfQogICAgICAgICAgICBpZiAobGF5ZXJzLnByb3AgIT0gbnVsbCkgeyBsYXllcnMucHJvcC5zcHJpdGUgPSBu",
    "dWxsOyBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8",
    "TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBpZiAoYW5pbSAhPSBudWxsKSBhbmltLkxvY2tCb2R5U3By",
    "aXRlKHRydWUpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgQmluZEVtcHR5KCkKICAgICAgICB7CiAgICAgICAg",
    "ICAgIEJvdW5kID0gbnVsbDsKICAgICAgICAgICAgYm91bmRSZWNydWl0ID0gbnVsbDsKICAgICAgICAgICAgdmFyIGxheWVy",
    "cyA9IEVuc3VyZU1vZHVsYXJMYXllcnMoKTsKICAgICAgICAgICAgaWYgKGxheWVycy5ib2R5ICE9IG51bGwpCiAgICAgICAg",
    "ICAgIHsKICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgICAgICBsYXllcnMu",
    "Ym9keS5jb2xvciA9IG5ldyBDb2xvcigwLjEyZiwgMC4xMGYsIDAuMDlmLCAwLjQwZik7CiAgICAgICAgICAgICAgICBsYXll",
    "cnMuYm9keS5lbmFibGVkID0gdHJ1ZTsKICAgICAgICAgICAgfQogICAgICAgICAgICBpZiAobGF5ZXJzLm91dGZpdCAhPSBu",
    "dWxsKSBsYXllcnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKGxheWVycy5oZWFkICE9IG51bGwp",
    "IGxheWVycy5oZWFkLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwpIGxheWVy",
    "cy5wcm9wLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKG1vb2RMYXllciAhPSBudWxsKSBtb29kTGF5ZXIuZW5h",
    "YmxlZCA9IGZhbHNlOwogICAgICAgICAgICBpZiAoc2VhdExhYmVsICE9IG51bGwpIHNlYXRMYWJlbC50ZXh0ID0gIiI7CiAg",
    "ICAgICAgICAgIFZpY3RvcnlTdGFyQmFkZ2UuQ2xlYXIodHJhbnNmb3JtKTsKICAgICAgICAgICAgRmF2b3JpdGVIZWFydEJh",
    "ZGdlLkNsZWFyKHRyYW5zZm9ybSk7CiAgICAgICAgICAgIHZhciBhbmltID0gR2V0Q29tcG9uZW50PE1vZHVsYXJTcHJpdGVB",
    "bmltYXRvcj4oKTsKICAgICAgICAgICAgaWYgKGFuaW0gIT0gbnVsbCkgYW5pbS5lbmFibGVkID0gZmFsc2U7CiAgICAgICAg",
    "ICAgIGlmIChzZWF0QnV0dG9uICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHNlYXRCdXR0b24ub25D",
    "bGljay5SZW1vdmVBbGxMaXN0ZW5lcnMoKTsKICAgICAgICAgICAgICAgIHNlYXRCdXR0b24uaW50ZXJhY3RhYmxlID0gZmFs",
    "c2U7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgUGV3U2VhdEhvdmVySGlnaGxpZ2h0LkVuc3VyZShnYW1lT2JqZWN0LCBm",
    "YWxzZSwgbnVsbCwgbnVsbCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgVG93bnNmb2xrVmlzdWFsQXBwbGllci5MYXll",
    "clNldCBFbnN1cmVNb2R1bGFyTGF5ZXJzKCkKICAgICAgICB7CiAgICAgICAgICAgIC8vIE1pZ3JhdGUgbGVnYWN5IHNpbmds",
    "ZSBJbWFnZSBvbiByb290IOKGkiBCb2R5IGNoaWxkIHdoZW4gbmVlZGVkLgogICAgICAgICAgICBpZiAoYm9keUxheWVyICE9",
    "IG51bGwgJiYgYm9keUxheWVyLnRyYW5zZm9ybSA9PSB0cmFuc2Zvcm0pCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "IC8vIEtlZXAgcmVmZXJlbmNlOyBFbnN1cmVDaGlsZExheWVycyB3aWxsIGNyZWF0ZSBuYW1lZCBjaGlsZHJlbi4KICAgICAg",
    "ICAgICAgICAgIGJvZHlMYXllciA9IG51bGw7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIHZhciBzZXQgPSBUb3duc2Zv",
    "bGtWaXN1YWxBcHBsaWVyLkVuc3VyZUNoaWxkTGF5ZXJzKHRyYW5zZm9ybSwgY3JlYXRlSWZNaXNzaW5nOiB0cnVlKTsKICAg",
    "ICAgICAgICAgYm9keUxheWVyID0gc2V0LmJvZHk7CiAgICAgICAgICAgIG91dGZpdExheWVyID0gc2V0Lm91dGZpdDsKICAg",
    "ICAgICAgICAgaGVhZExheWVyID0gc2V0LmhlYWQ7CiAgICAgICAgICAgIHByb3BMYXllciA9IHNldC5wcm9wOwoKICAgICAg",
    "ICAgICAgLy8gUm9vdCBJbWFnZSAoaWYgYW55KSBzaG91bGQgbm90IGZpZ2h0IHdpdGggbGF5ZXJlZCBjaGlsZHJlbi4KICAg",
    "ICAgICAgICAgdmFyIHJvb3RJbWcgPSBHZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIGlmIChyb290SW1nICE9",
    "IG51bGwgJiYgcm9vdEltZyAhPSBib2R5TGF5ZXIpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJvb3RJbWcuc3By",
    "aXRlID0gbnVsbDsKICAgICAgICAgICAgICAgIHJvb3RJbWcuY29sb3IgPSBuZXcgQ29sb3IoMWYsIDFmLCAxZiwgMGYpOwog",
    "ICAgICAgICAgICAgICAgcm9vdEltZy5yYXljYXN0VGFyZ2V0ID0gZmFsc2U7CiAgICAgICAgICAgICAgICByb290SW1nLmVu",
    "YWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKHNlYXRCdXR0b24gPT0gbnVsbCkgc2VhdEJ1",
    "dHRvbiA9IEdldENvbXBvbmVudDxCdXR0b24+KCk7CiAgICAgICAgICAgIHJldHVybiBzZXQ7CiAgICAgICAgfQoKICAgICAg",
    "ICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIFByZWZhYiBhdmF0YXIgYnV0dG9ucyBvZnRlbiBrZWVwIGEgc29saWQtY29s",
    "b3IgSW1hZ2UgdGhhdCByZWFkcyBhcyB0aGUgb2xkCiAgICAgICAgLy8vICJib3giIGV2ZW4gYWZ0ZXIgbW9kdWxhciBCb2R5",
    "L091dGZpdC9IZWFkIGFyZSBhcHBsaWVkIOKAlCBoaWRlIHRob3NlLgogICAgICAgIC8vLyBOZXZlciBzdHJpcCB2aWN0b3J5",
    "LXN0YXIgLyBob3Zlci1yaW0gY2hyb21lIChCaW5kIGNhbiByZWZyZXNoIHR3aWNlKS4KICAgICAgICAvLy8gPC9zdW1tYXJ5",
    "PgogICAgICAgIHZvaWQgSGlkZU5vbk1vZHVsYXJJbWFnZXMoVG93bnNmb2xrVmlzdWFsQXBwbGllci5MYXllclNldCBsYXll",
    "cnMpCiAgICAgICAgewogICAgICAgICAgICBmb3JlYWNoICh2YXIgaW1nIGluIEdldENvbXBvbmVudHNJbkNoaWxkcmVuPElt",
    "YWdlPih0cnVlKSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgaWYgKGltZyA9PSBudWxsKSBjb250aW51ZTsKICAg",
    "ICAgICAgICAgICAgIGlmIChpbWcgPT0gbGF5ZXJzLmJvZHkgfHwgaW1nID09IGxheWVycy5vdXRmaXQgfHwgaW1nID09IGxh",
    "eWVycy5oZWFkCiAgICAgICAgICAgICAgICAgICAgfHwgaW1nID09IGxheWVycy5wcm9wIHx8IGltZyA9PSBtb29kTGF5ZXIp",
    "CiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgaW1nLnR5cGUgPSBJbWFnZS5UeXBlLlNpbXBsZTsKICAg",
    "ICAgICAgICAgICAgICAgICBpbWcucHJlc2VydmVBc3BlY3QgPSB0cnVlOwogICAgICAgICAgICAgICAgICAgIGNvbnRpbnVl",
    "OwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgLy8gVmljdG9yeSDimIUgYmFkZ2UgKyBwZXcgaG92ZXIgcmlt",
    "IG11c3Qgc3RheSB2aXNpYmxlIGFjcm9zcyBCaW5kIHJlZnJlc2hlcy4KICAgICAgICAgICAgICAgIGlmIChJc1Byb3RlY3Rl",
    "ZFNlYXRDaHJvbWUoaW1nKSkKICAgICAgICAgICAgICAgICAgICBjb250aW51ZTsKICAgICAgICAgICAgICAgIGltZy5zcHJp",
    "dGUgPSBudWxsOwogICAgICAgICAgICAgICAgaW1nLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGltZy5yYXlj",
    "YXN0VGFyZ2V0ID0gZmFsc2U7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIHN0YXRpYyBib29sIElzUHJvdGVj",
    "dGVkU2VhdENocm9tZShJbWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIHJldHVybiBm",
    "YWxzZTsKICAgICAgICAgICAgVHJhbnNmb3JtIHQgPSBpbWcudHJhbnNmb3JtOwogICAgICAgICAgICB3aGlsZSAodCAhPSBu",
    "dWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBzdHJpbmcgbiA9IHQubmFtZTsKICAgICAgICAgICAgICAgIGlm",
    "IChuID09IFZpY3RvcnlTdGFyQmFkZ2UuQ2hpbGROYW1lCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiU3Rhckljb24i",
    "CiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiU3RhckJnIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gRmF2b3Jp",
    "dGVIZWFydEJhZGdlLkNoaWxkTmFtZQogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIkhlYXJ0SWNvbiIKICAgICAgICAg",
    "ICAgICAgICAgICB8fCBuID09ICJQZXdIb3ZlclJpbSIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJSaXZhbHJ5Q292",
    "ZXIiCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiRnJpZW5kQ292ZXIiCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9",
    "PSAiU3ByaXRlTGlua091dGxpbmUiKQogICAgICAgICAgICAgICAgICAgIHJldHVybiB0cnVlOwogICAgICAgICAgICAgICAg",
    "dCA9IHQucGFyZW50OwogICAgICAgICAgICB9CiAgICAgICAgICAgIHJldHVybiBmYWxzZTsKICAgICAgICB9CgogICAgICAg",
    "IC8vLyA8c3VtbWFyeT50aXA6IHNvbWVyc2V0LWdhbWVwbGF5LW92ZXJoYXVsIOKAlCBicmllZiByZWQgcGV3IGdsaW50IHdo",
    "ZW4gYSB0aGllZiBzdGVhbHMuPC9zdW1tYXJ5PgogICAgICAgIC8vLyA8c3VtbWFyeT50aXA6IHNlYXR2aWV3LWNvbXBpbGUt",
    "c2NvcGUg4oCUIEZsYXNoVGhpZWZHbGludCBtdXN0IHN0YXkgaW5zaWRlIFBhcGVyRG9sbFNlYXRWaWV3LCBub3QgTW9kdWxh",
    "clNwcml0ZUFuaW1hdG9yLjwvc3VtbWFyeT4KICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiBjaHVyY2gtYWxsaWFuY2VzLWRp",
    "Y2Ug4oCUIHF1aWNrZXIgcmVkIHRoaWVmIGZsYXNoOyBjaHVyY2ggcGxheXMgb25lIHJhbmRvbSB0aGllZiBhdCBhIHRpbWUu",
    "PC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyBjb25zdCBmbG9hdCBUaGllZkdsaW50U2Vjb25kcyA9IDAuMTBmOwoKICAgICAg",
    "ICBwdWJsaWMgdm9pZCBGbGFzaFRoaWVmR2xpbnQoKQogICAgICAgIHsKICAgICAgICAgICAgU3RvcENvcm91dGluZShuYW1l",
    "b2YoVGhpZWZHbGludFJvdXRpbmUpKTsKICAgICAgICAgICAgU3RhcnRDb3JvdXRpbmUoVGhpZWZHbGludFJvdXRpbmUoKSk7",
    "CiAgICAgICAgfQoKICAgICAgICBTeXN0ZW0uQ29sbGVjdGlvbnMuSUVudW1lcmF0b3IgVGhpZWZHbGludFJvdXRpbmUoKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgLy8gTGF5ZXJTZXQgaXMgYSBzdHJ1Y3Q7IGRvIG5vdCBjb21wYXJlIGl0IHRvIG51bGwu",
    "CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEltYWdlIHRhcmdl",
    "dCA9IGxheWVycy5ib2R5ICE9IG51bGwgPyBsYXllcnMuYm9keSA6IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAg",
    "ICAgaWYgKHRhcmdldCA9PSBudWxsKSB5aWVsZCBicmVhazsKICAgICAgICAgICAgQ29sb3Igb3JpZyA9IHRhcmdldC5jb2xv",
    "cjsKICAgICAgICAgICAgdGFyZ2V0LmNvbG9yID0gbmV3IENvbG9yKDFmLCAwLjE1ZiwgMC4xMmYsIDFmKTsKICAgICAgICAg",
    "ICAgeWllbGQgcmV0dXJuIG5ldyBXYWl0Rm9yU2Vjb25kc1JlYWx0aW1lKFRoaWVmR2xpbnRTZWNvbmRzKTsKICAgICAgICAg",
    "ICAgaWYgKHRhcmdldCAhPSBudWxsKSB0YXJnZXQuY29sb3IgPSBvcmlnOwogICAgICAgIH0KICAgIH0KCiAgICAvLy8gPHN1",
    "bW1hcnk+CiAgICAvLy8gRW1iZWRkZWQgaW4gUGFwZXJEb2xsU2VhdFZpZXcuY3Mgc28gRm9yY2UgU3luYyBhbHdheXMgbGFu",
    "ZHMgdGhlIHR5cGUgd2l0aCBhbgogICAgLy8vIEF0b21pY0NyaXRpY2FsIFVJIGZpbGUuIE5hbWVkIHRoaW4gTW9ub1Njcmlw",
    "dCBhdCBQZXdTZWF0SG92ZXJIaWdobGlnaHQuY3MgYmluZHMgc2NlbmUvcHJlZmFiIG1fU2NyaXB0LgogICAgLy8vIHRpcDog",
    "Zml4LWNodXJjaC1yZWNydWl0LWluc3BlY3Qg4oCUIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8gdGlw",
    "OiBmaXgtZ2FtZWxvb3AtZXhjZXB0aW9uLWNzMDI0NiDigJQgVGlwTGFkZGVyIGNvbXBhbmlvbiAoR2FtZUxvb3AgQ1MwMjQ2",
    "KTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtY2h1cmNoLWJhY2tkcm9wLXNlYXRz",
    "IOKAlCBUaXBMYWRkZXIgUGFwZXJEb2xsU2VhdFZpZXcgaG9zdCBGb3JjZU92ZXJ3cml0ZTsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtdGlwZXNjYXBlLXN5bmMtcGFpciDigJQgU3luYytUaXBFc2NhcGUgcGFp",
    "ciBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LXRpcGVzY2FwZS1j",
    "aGFyZGJwYXRoLWNzMDEyOCDigJQgVGlwRXNjYXBlIENTMDEyOCBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50",
    "b3VjaGVkLgogICAgLy8vIHRpcDogZml4LW1lbnVsZXNzLWNzMTUyNSDigJQgTWVudUxlc3MgQ1MxNTI1IGNvbXBhbmlvbjsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtY2h1cmNoLW1pc3Npbmctc2NyaXB0cyDi",
    "gJQgZW1wdHkgc3R1YiBwcmV2aW91c2x5IOKGkiAicmVmZXJlbmNlZCBzY3JpcHQgKFVua25vd24pIG9uIHRoaXMgQmVoYXZp",
    "b3VyIGlzIG1pc3NpbmchIi4KICAgIC8vLyBIb3Zlci9zZWxlY3QgPSB0aGluIGdvbGQgb3V0bGluZSBmcmFtZSAobm90IGFu",
    "IG9wYXF1ZSBmaWxsKSBzbyB0aGUgYXZhdGFyIHN0YXlzIHZpc2libGUuCiAgICAvLy8gPC9zdW1tYXJ5PgogICAgW0Rpc2Fs",
    "bG93TXVsdGlwbGVDb21wb25lbnRdCiAgICBwdWJsaWMgcGFydGlhbCBjbGFzcyBQZXdTZWF0SG92ZXJIaWdobGlnaHQgOiBN",
    "b25vQmVoYXZpb3VyLCBJUG9pbnRlckVudGVySGFuZGxlciwgSVBvaW50ZXJFeGl0SGFuZGxlciwgSVBvaW50ZXJDbGlja0hh",
    "bmRsZXIKICAgIHsKICAgICAgICBjb25zdCBzdHJpbmcgUmltTmFtZSA9ICJQZXdIb3ZlclJpbSI7CiAgICAgICAgY29uc3Qg",
    "c3RyaW5nIFJpdmFscnlDb3Zlck5hbWUgPSAiUml2YWxyeUNvdmVyIjsKICAgICAgICBjb25zdCBpbnQgT3V0bGluZVRleFNp",
    "emUgPSAzMjsKICAgICAgICBjb25zdCBpbnQgT3V0bGluZVRoaWNrbmVzcyA9IDM7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5",
    "IFZlY3RvcjMgSG92ZXJTY2FsZSA9IG5ldyBWZWN0b3IzKDEuMDZmLCAxLjA2ZiwgMWYpOwogICAgICAgIHN0YXRpYyByZWFk",
    "b25seSBDb2xvciBSaW1JZGxlID0gbmV3IENvbG9yKDFmLCAwLjkyZiwgMC40MGYsIDBmKTsKICAgICAgICBzdGF0aWMgcmVh",
    "ZG9ubHkgQ29sb3IgUmltSG92ZXIgPSBuZXcgQ29sb3IoMWYsIDAuOTJmLCAwLjM1ZiwgMWYpOwogICAgICAgIHN0YXRpYyBy",
    "ZWFkb25seSBDb2xvciBSaW1TZWxlY3RlZCA9IG5ldyBDb2xvcigxZiwgMC44MmYsIDAuMjBmLCAxZik7CiAgICAgICAgLy8g",
    "dGlwOiBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgcHVycGxlIGFscGhhIG91dGxpbmUgdGhhdCBmb2xsb3dzIHRoZSBib2R5",
    "IHNwcml0ZS4KICAgICAgICAvLyB0aXA6IGNodXJjaC1hbGxpYW5jZXMtZGljZSDigJQgc2FtZSBwdXJwbGUgcml2YWxyeSAv",
    "IG9yYW5nZSBmcmllbmQgcmltcywgcXVpZXRlciBhbHBoYS4KICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgUml2YWxy",
    "eUNvdmVyQ29sb3IgPSBuZXcgQ29sb3IoMC41NWYsIDAuMTZmLCAwLjc4ZiwgMC40OGYpOwogICAgICAgIC8vIHRpcDogc3By",
    "aXRlLWh1Zy1oaWdobGlnaHQg4oCUIG9yYW5nZSBhbHBoYSBvdXRsaW5lIHRoYXQgZm9sbG93cyB0aGUgYm9keSBzcHJpdGUu",
    "CiAgICAgICAgLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxpZ2h0IOKAlCBjbGVhbmVyIGFtYmVyLW9yYW5nZSBmcmllbmQg",
    "cmltOyBsZXNzIG5lb24gdGhhbiB0aGUgcHJpb3IgbWFyay4KICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgRnJpZW5k",
    "Q292ZXJDb2xvciA9IG5ldyBDb2xvcigwLjc4ZiwgMC41MmYsIDAuMjhmLCAwLjQwZik7CiAgICAgICAgY29uc3Qgc3RyaW5n",
    "IEZyaWVuZENvdmVyTmFtZSA9ICJGcmllbmRDb3ZlciI7CiAgICAgICAgY29uc3Qgc3RyaW5nIFNwcml0ZUxpbmtPdXRsaW5l",
    "TmFtZSA9ICJTcHJpdGVMaW5rT3V0bGluZSI7CiAgICAgICAgY29uc3QgaW50IEFscGhhT3V0bGluZVJhZGl1cyA9IDE7CiAg",
    "ICAgICAgY29uc3QgZmxvYXQgQWxwaGFPcGFxdWUgPSAwLjEyZjsKCiAgICAgICAgc3RhdGljIFNwcml0ZSBzX291dGxpbmVT",
    "cHJpdGU7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IERpY3Rpb25hcnk8c3RyaW5nLCBTcHJpdGU+IHNfYWxwaGFPdXRsaW5l",
    "cyA9IG5ldyBEaWN0aW9uYXJ5PHN0cmluZywgU3ByaXRlPigpOwoKICAgICAgICBJbWFnZSByaW07CiAgICAgICAgSW1hZ2Ug",
    "cml2YWxyeUNvdmVyOwogICAgICAgIEltYWdlIGZyaWVuZENvdmVyOwogICAgICAgIGludCBsYXN0TGlua1NvdXJjZUhhc2g7",
    "CiAgICAgICAgVmVjdG9yMyBiYXNlU2NhbGUgPSBWZWN0b3IzLm9uZTsKICAgICAgICBib29sIGhvdmVyaW5nOwogICAgICAg",
    "IGJvb2wgbWVudUxvY2tlZDsKICAgICAgICBib29sIGtleWJvYXJkRm9jdXNlZDsKICAgICAgICBib29sIG9jY3VwaWVkID0g",
    "dHJ1ZTsKICAgICAgICBib29sIHJpdmFscnlDb3ZlcmVkOwogICAgICAgIGJvb2wgZnJpZW5kQ292ZXJlZDsKICAgICAgICBS",
    "ZWNydWl0SW5zdGFuY2UgYm91bmRSZWNydWl0OwogICAgICAgIEFjdGlvbiBvbkhvdmVySW5mbzsKICAgICAgICBBY3Rpb24g",
    "b25SaWdodENsaWNrOwoKICAgICAgICBwdWJsaWMgc3RhdGljIFBld1NlYXRIb3ZlckhpZ2hsaWdodCBFbnN1cmUoCiAgICAg",
    "ICAgICAgIEdhbWVPYmplY3QgZ28sCiAgICAgICAgICAgIGJvb2wgaXNPY2N1cGllZCwKICAgICAgICAgICAgQWN0aW9uIG9u",
    "SG92ZXJJbmZvID0gbnVsbCwKICAgICAgICAgICAgQWN0aW9uIG9uUmlnaHRDbGljayA9IG51bGwpCiAgICAgICAgewogICAg",
    "ICAgICAgICBpZiAoZ28gPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIHZhciBoID0gZ28uR2V0Q29tcG9uZW50",
    "PFBld1NlYXRIb3ZlckhpZ2hsaWdodD4oKTsKICAgICAgICAgICAgaWYgKGggPT0gbnVsbCkgaCA9IGdvLkFkZENvbXBvbmVu",
    "dDxQZXdTZWF0SG92ZXJIaWdobGlnaHQ+KCk7CiAgICAgICAgICAgIGguQ29uZmlndXJlKGlzT2NjdXBpZWQsIG9uSG92ZXJJ",
    "bmZvLCBvblJpZ2h0Q2xpY2spOwogICAgICAgICAgICByZXR1cm4gaDsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lk",
    "IENvbmZpZ3VyZShib29sIGlzT2NjdXBpZWQsIEFjdGlvbiBvbkhvdmVySW5mbyA9IG51bGwsIEFjdGlvbiBvblJpZ2h0Q2xp",
    "Y2sgPSBudWxsKQogICAgICAgIHsKICAgICAgICAgICAgb2NjdXBpZWQgPSBpc09jY3VwaWVkOwogICAgICAgICAgICB0aGlz",
    "Lm9uSG92ZXJJbmZvID0gb25Ib3ZlckluZm87CiAgICAgICAgICAgIHRoaXMub25SaWdodENsaWNrID0gb25SaWdodENsaWNr",
    "OwogICAgICAgICAgICBpZiAoIWhvdmVyaW5nICYmICFtZW51TG9ja2VkICYmICFrZXlib2FyZEZvY3VzZWQpIGJhc2VTY2Fs",
    "ZSA9IHRyYW5zZm9ybS5sb2NhbFNjYWxlOwogICAgICAgICAgICBFbnN1cmVSaW0oKTsKICAgICAgICAgICAgQXBwbHlWaXN1",
    "YWwoKTsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgaG92ZXJpbmcg",
    "PSBmYWxzZTsKICAgICAgICAgICAgICAgIG1lbnVMb2NrZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGtleWJvYXJkRm9j",
    "dXNlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAgcml2YWxyeUNvdmVyZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGZy",
    "aWVuZENvdmVyZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IG51bGw7CiAgICAgICAgICAgICAg",
    "ICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IGJhc2VTY2FsZTsKICAgICAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7",
    "CiAgICAgICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIC8v",
    "LyA8c3VtbWFyeT50aXA6IHJpdmFscnktaGlnaGxpZ2h0IOKAlCBjaHVyY2gvd2FyYmFuZCB2aWV3cyByZW1lbWJlciB3aG8g",
    "dGhpcyBjaHJvbWUgYmVsb25ncyB0by48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQmluZFJlY3J1aXQoUmVjcnVp",
    "dEluc3RhbmNlIHJlY3J1aXQpCiAgICAgICAgewogICAgICAgICAgICBib3VuZFJlY3J1aXQgPSByZWNydWl0OwogICAgICAg",
    "ICAgICBSZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIFJlY3J1aXRJbnN0YW5jZSBC",
    "b3VuZFJlY3J1aXQgPT4gYm91bmRSZWNydWl0OwoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIHRpcDogc3By",
    "aXRlLWh1Zy1oaWdobGlnaHQg4oCUIHB1cnBsZSBhbHBoYSBvdXRsaW5lIHRoYXQgaHVncyB0aGUgYm9keSBzcHJpdGUgd2hp",
    "bGUKICAgICAgICAvLy8gdGhpcyB1bml0IGlzIGEgbGl2ZSByaXZhbCBvZiB0aGUgc2VsZWN0ZWQgY2h1cmNoIG9yIHdhcmJh",
    "bmQgdW5pdC4gTm8gcGV3LXJlY3RhbmdsZSBib3guCiAgICAgICAgLy8vIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVk",
    "LgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0Uml2YWxyeUNvdmVyKGJvb2wgY292ZXJl",
    "ZCkKICAgICAgICB7CiAgICAgICAgICAgIHJpdmFscnlDb3ZlcmVkID0gY292ZXJlZCAmJiBvY2N1cGllZDsKICAgICAgICAg",
    "ICAgaWYgKHJpdmFscnlDb3ZlcmVkKSBmcmllbmRDb3ZlcmVkID0gZmFsc2U7CiAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNv",
    "dmVyKCk7CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBib29sIElz",
    "Uml2YWxyeUNvdmVyZWQgPT4gcml2YWxyeUNvdmVyZWQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gdGlw",
    "OiBuZWdvdGlhdGUtYnJpYmUgLyBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgb3JhbmdlIGFscGhhIG91dGxpbmUgdGhhdCBo",
    "dWdzIHRoZSBib2R5IHNwcml0ZS4KICAgICAgICAvLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxpZ2h0IOKAlCBxdWlldGVy",
    "IGNsZWFuZXIgb3JhbmdlIHJpbSBhcm91bmQgdGhlIHNwcml0ZSwgbm90IGEgZmlsbGVkIGJveC4KICAgICAgICAvLy8gUml2",
    "YWwgcHVycGxlIHdpbnMgaWYgYm90aCB3b3VsZCBhcHBseS4gTm8gcGV3LXJlY3RhbmdsZSBib3guCiAgICAgICAgLy8vIDwv",
    "c3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBTZXRGcmllbmRDb3Zlcihib29sIGNvdmVyZWQpCiAgICAgICAgewogICAg",
    "ICAgICAgICBmcmllbmRDb3ZlcmVkID0gY292ZXJlZCAmJiBvY2N1cGllZCAmJiAhcml2YWxyeUNvdmVyZWQ7CiAgICAgICAg",
    "ICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBib29sIElzRnJpZW5kQ292ZXJlZCA9",
    "PiBmcmllbmRDb3ZlcmVkOwoKICAgICAgICAvLy8gPHN1bW1hcnk+UmVidWlsZCByaXZhbHJ5L2ZyaWVuZCBhcnQgYWZ0ZXIg",
    "dGhlIGJvZHkgb3IgZmFjZSBzcHJpdGUgY2hhbmdlcy48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgUmVmcmVzaExp",
    "bmtIaWdobGlnaHQoKQogICAgICAgIHsKICAgICAgICAgICAgbGFzdExpbmtTb3VyY2VIYXNoID0gMDsKICAgICAgICAgICAg",
    "QXBwbHlSaXZhbHJ5Q292ZXIoKTsKICAgICAgICAgICAgQXBwbHlGcmllbmRDb3ZlcigpOwogICAgICAgIH0KCiAgICAgICAg",
    "Ly8vIDxzdW1tYXJ5PktlZXAgcGV3L2F2YXRhciBoaWdobGlnaHQgd2hpbGUgdGhlIExNQiB1bml0IHN0YXRzIG1lbnUgaXMg",
    "b3Blbi48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0TWVudUxvY2tlZChib29sIGxvY2tlZCkKICAgICAgICB7",
    "CiAgICAgICAgICAgIG1lbnVMb2NrZWQgPSBsb2NrZWQgJiYgb2NjdXBpZWQ7CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7",
    "CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgYm9vbCBJc01lbnVMb2NrZWQgPT4gbWVudUxvY2tlZDsKCiAgICAgICAgLy8v",
    "IDxzdW1tYXJ5PgogICAgICAgIC8vLyB0aXA6IGtleWJvYXJkLXNlbGVjdG9yIOKAlCBXQVNEL2Fycm93cyBtb3ZlIHBldyBm",
    "b2N1cyAobW91c2UgaG92ZXIgc3RpbGwgd29ya3MpLgogICAgICAgIC8vLyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hl",
    "ZC4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFNldEtleWJvYXJkRm9jdXNlZChib29sIGZv",
    "Y3VzZWQpCiAgICAgICAgewogICAgICAgICAgICBrZXlib2FyZEZvY3VzZWQgPSBmb2N1c2VkICYmIG9jY3VwaWVkOwogICAg",
    "ICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIGJvb2wgSXNLZXlib2FyZEZvY3VzZWQg",
    "PT4ga2V5Ym9hcmRGb2N1c2VkOwoKICAgICAgICBwdWJsaWMgYm9vbCBJc0hvdmVyaW5nID0+IGhvdmVyaW5nOwoKICAgICAg",
    "ICBib29sIENhblJlb3JkZXJTZWF0U2libGluZ3MoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFpc0FjdGl2ZUFuZEVu",
    "YWJsZWQpIHJldHVybiBmYWxzZTsKICAgICAgICAgICAgaWYgKCFnYW1lT2JqZWN0LmFjdGl2ZUluSGllcmFyY2h5KSByZXR1",
    "cm4gZmFsc2U7CiAgICAgICAgICAgIFRyYW5zZm9ybSBwID0gdHJhbnNmb3JtLnBhcmVudDsKICAgICAgICAgICAgaWYgKHAg",
    "IT0gbnVsbCAmJiAhcC5nYW1lT2JqZWN0LmFjdGl2ZUluSGllcmFyY2h5KSByZXR1cm4gZmFsc2U7CiAgICAgICAgICAgIHJl",
    "dHVybiB0cnVlOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBFbnN1cmVSaW0oKQogICAgICAgIHsKICAgICAgICAgICAgaWYg",
    "KHJpbSA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgZXhpc3RpbmcgPSB0cmFuc2Zvcm0uRmlu",
    "ZChSaW1OYW1lKTsKICAgICAgICAgICAgICAgIGlmIChleGlzdGluZyAhPSBudWxsKQogICAgICAgICAgICAgICAgICAgIHJp",
    "bSA9IGV4aXN0aW5nLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQogICAgICAgICAgICBpZiAocmltID09",
    "IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBnbyA9IG5ldyBHYW1lT2JqZWN0KFJpbU5hbWUsIHR5",
    "cGVvZihSZWN0VHJhbnNmb3JtKSwgdHlwZW9mKEltYWdlKSk7CiAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0UGFy",
    "ZW50KHRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAgICAgICAgICAgLy8gQmVoaW5kIGJvZHkgYXJ0OiBib3JkZXIgc2l0cyBp",
    "biB0aGUgNnB4IGhhbG8gb3V0c2lkZSB0aGUgc3ByaXRlIHJlY3QuCiAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0",
    "QXNGaXJzdFNpYmxpbmcoKTsKICAgICAgICAgICAgICAgIHZhciBydCA9IGdvLkdldENvbXBvbmVudDxSZWN0VHJhbnNmb3Jt",
    "PigpOwogICAgICAgICAgICAgICAgcnQuYW5jaG9yTWluID0gVmVjdG9yMi56ZXJvOwogICAgICAgICAgICAgICAgcnQuYW5j",
    "aG9yTWF4ID0gVmVjdG9yMi5vbmU7CiAgICAgICAgICAgICAgICBydC5vZmZzZXRNaW4gPSBuZXcgVmVjdG9yMigtNmYsIC02",
    "Zik7CiAgICAgICAgICAgICAgICBydC5vZmZzZXRNYXggPSBuZXcgVmVjdG9yMig2ZiwgNmYpOwogICAgICAgICAgICAgICAg",
    "cmltID0gZ28uR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICB9CgogICAgICAgICAgICAvLyBVcGdyYWRlIGxl",
    "Z2FjeSBzb2xpZC1maWxsIHJpbXMg4oaSIHNsaWNlZCBvdXRsaW5lICh0cmFuc3BhcmVudCBjZW50ZXIpLgogICAgICAgICAg",
    "ICBBcHBseU91dGxpbmVTdHlsZShyaW0pOwogICAgICAgICAgICByaW0uZW5hYmxlZCA9IG9jY3VwaWVkOwogICAgICAgICAg",
    "ICByaW0ucmF5Y2FzdFRhcmdldCA9IGZhbHNlOwogICAgICAgICAgICBpZiAocmltLmNvbG9yLmEgPiAwLjAxZiAmJiAhaG92",
    "ZXJpbmcgJiYgIW1lbnVMb2NrZWQgJiYgIWtleWJvYXJkRm9jdXNlZCkKICAgICAgICAgICAgICAgIHJpbS5jb2xvciA9IFJp",
    "bUlkbGU7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgdm9pZCBBcHBseU91dGxpbmVTdHlsZShJbWFnZSBpbWcpCiAgICAg",
    "ICAgewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgaW1nLnNwcml0ZSA9IEdldE91",
    "dGxpbmVTcHJpdGUoKTsKICAgICAgICAgICAgaW1nLnR5cGUgPSBJbWFnZS5UeXBlLlNsaWNlZDsKICAgICAgICAgICAgaW1n",
    "LnByZXNlcnZlQXNwZWN0ID0gZmFsc2U7CiAgICAgICAgICAgIGltZy5maWxsQ2VudGVyID0gZmFsc2U7IC8vIGJlbHQtYW5k",
    "LXN1c3BlbmRlcnM6IG5ldmVyIHBhaW50IG9wYXF1ZSBjZW50ZXIKICAgICAgICAgICAgaW1nLnBpeGVsc1BlclVuaXRNdWx0",
    "aXBsaWVyID0gMWY7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+UnVudGltZSA5LXNsaWNlIHdoaXRlIGJvcmRl",
    "cjsgdGludGVkIHZpYSBJbWFnZS5jb2xvci4gQ2VudGVyIHN0YXlzIGNsZWFyLjwvc3VtbWFyeT4KICAgICAgICBzdGF0aWMg",
    "U3ByaXRlIEdldE91dGxpbmVTcHJpdGUoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNfb3V0bGluZVNwcml0ZSAhPSBu",
    "dWxsKSByZXR1cm4gc19vdXRsaW5lU3ByaXRlOwoKICAgICAgICAgICAgdmFyIHRleCA9IG5ldyBUZXh0dXJlMkQoT3V0bGlu",
    "ZVRleFNpemUsIE91dGxpbmVUZXhTaXplLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIG5hbWUgPSAiUGV3SG92ZXJPdXRsaW5lVGV4IiwKICAgICAgICAgICAgICAgIGZpbHRlck1vZGUgPSBG",
    "aWx0ZXJNb2RlLkJpbGluZWFyLAogICAgICAgICAgICAgICAgd3JhcE1vZGUgPSBUZXh0dXJlV3JhcE1vZGUuQ2xhbXAsCiAg",
    "ICAgICAgICAgICAgICBoaWRlRmxhZ3MgPSBIaWRlRmxhZ3MuSGlkZUFuZERvbnRTYXZlCiAgICAgICAgICAgIH07CgogICAg",
    "ICAgICAgICB2YXIgY2xlYXIgPSBuZXcgQ29sb3IoMWYsIDFmLCAxZiwgMGYpOwogICAgICAgICAgICB2YXIgc29saWQgPSBD",
    "b2xvci53aGl0ZTsKICAgICAgICAgICAgaW50IHQgPSBPdXRsaW5lVGhpY2tuZXNzOwogICAgICAgICAgICBmb3IgKGludCB5",
    "ID0gMDsgeSA8IE91dGxpbmVUZXhTaXplOyB5KyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZvciAoaW50IHgg",
    "PSAwOyB4IDwgT3V0bGluZVRleFNpemU7IHgrKykKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBib29s",
    "IGVkZ2UgPSB4IDwgdCB8fCB5IDwgdCB8fCB4ID49IE91dGxpbmVUZXhTaXplIC0gdCB8fCB5ID49IE91dGxpbmVUZXhTaXpl",
    "IC0gdDsKICAgICAgICAgICAgICAgICAgICB0ZXguU2V0UGl4ZWwoeCwgeSwgZWRnZSA/IHNvbGlkIDogY2xlYXIpOwogICAg",
    "ICAgICAgICAgICAgfQogICAgICAgICAgICB9CiAgICAgICAgICAgIHRleC5BcHBseShmYWxzZSwgZmFsc2UpOyAvLyBrZWVw",
    "IHJlYWRhYmxlIGZvciBTcHJpdGUuQ3JlYXRlCgogICAgICAgICAgICAvLyBib3JkZXIgPSBML0IvUi9UIGluIHBpeGVscyBm",
    "b3IgSW1hZ2UuVHlwZS5TbGljZWQKICAgICAgICAgICAgc19vdXRsaW5lU3ByaXRlID0gU3ByaXRlLkNyZWF0ZSgKICAgICAg",
    "ICAgICAgICAgIHRleCwKICAgICAgICAgICAgICAgIG5ldyBSZWN0KDBmLCAwZiwgT3V0bGluZVRleFNpemUsIE91dGxpbmVU",
    "ZXhTaXplKSwKICAgICAgICAgICAgICAgIG5ldyBWZWN0b3IyKDAuNWYsIDAuNWYpLAogICAgICAgICAgICAgICAgMTAwZiwK",
    "ICAgICAgICAgICAgICAgIDAsCiAgICAgICAgICAgICAgICBTcHJpdGVNZXNoVHlwZS5GdWxsUmVjdCwKICAgICAgICAgICAg",
    "ICAgIG5ldyBWZWN0b3I0KHQsIHQsIHQsIHQpKTsKICAgICAgICAgICAgc19vdXRsaW5lU3ByaXRlLm5hbWUgPSAiUGV3SG92",
    "ZXJPdXRsaW5lIjsKICAgICAgICAgICAgcmV0dXJuIHNfb3V0bGluZVNwcml0ZTsKICAgICAgICB9CgogICAgICAgIHB1Ymxp",
    "YyB2b2lkIE9uUG9pbnRlckVudGVyKFBvaW50ZXJFdmVudERhdGEgZXZlbnREYXRhKQogICAgICAgIHsKICAgICAgICAgICAg",
    "aWYgKCFvY2N1cGllZCkgcmV0dXJuOwogICAgICAgICAgICBob3ZlcmluZyA9IHRydWU7CiAgICAgICAgICAgIEFwcGx5Vmlz",
    "dWFsKCk7CiAgICAgICAgICAgIC8vIEJvdHRvbSBkaWFsb2d1ZSBvbmx5IOKAlCBuZXZlciBvcGVucyBzZWxlY3Rpb24gbWVu",
    "dSAvIG5ldmVyIGxvY2tzIGhpcmUgc2VsZWN0LgogICAgICAgICAgICBvbkhvdmVySW5mbz8uSW52b2tlKCk7CiAgICAgICAg",
    "fQoKICAgICAgICBwdWJsaWMgdm9pZCBPblBvaW50ZXJFeGl0KFBvaW50ZXJFdmVudERhdGEgZXZlbnREYXRhKQogICAgICAg",
    "IHsKICAgICAgICAgICAgaG92ZXJpbmcgPSBmYWxzZTsKICAgICAgICAgICAgLy8gTWVudSBsb2NrIGtlZXBzIHJpbS9zY2Fs",
    "ZSB3aGlsZSBzdGF0cyBwYW5lbCBpcyBvcGVuIChMTUIgc2VsZWN0KS4KICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAg",
    "ICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIE9uUG9pbnRlckNsaWNrKFBvaW50ZXJFdmVudERhdGEgZXZlbnREYXRhKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoZXZlbnREYXRhICE9",
    "IG51bGwgJiYgZXZlbnREYXRhLmJ1dHRvbiA9PSBQb2ludGVyRXZlbnREYXRhLklucHV0QnV0dG9uLlJpZ2h0KQogICAgICAg",
    "ICAgICAgICAgb25SaWdodENsaWNrPy5JbnZva2UoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgT25EaXNhYmxlKCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIGhvdmVyaW5nID0gZmFsc2U7CiAgICAgICAgICAgIC8vIEtlZXAgbWVudUxvY2tlZCBzbyBy",
    "ZS1lbmFibGUgYWZ0ZXIgYnJpZWYgZGlzYWJsZSBzdGlsbCBzaG93cyBzZWxlY3Rpb24uCiAgICAgICAgICAgIC8vIFNraXAg",
    "QXBwbHlWaXN1YWwgc2libGluZyBjaGFuZ2VzIOKAlCBSaXZhbHJ5Q292ZXIgLyBQZXdIb3ZlclJpbSBTZXRBc0xhc3RTaWJs",
    "aW5nCiAgICAgICAgICAgIC8vIHRocm93cyB3aGlsZSB0aGUgc2VhdCAob3IgcGFyZW50KSBpcyBkZWFjdGl2YXRpbmcgb24g",
    "cXVpdC4KICAgICAgICAgICAgaWYgKCFDYW5SZW9yZGVyU2VhdFNpYmxpbmdzKCkpCiAgICAgICAgICAgICAgICByZXR1cm47",
    "CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIEFwcGx5VmlzdWFsKCkKICAgICAg",
    "ICB7CiAgICAgICAgICAgIEVuc3VyZVJpbSgpOwogICAgICAgICAgICBib29sIGxpdCA9IG9jY3VwaWVkICYmIChob3Zlcmlu",
    "ZyB8fCBtZW51TG9ja2VkIHx8IGtleWJvYXJkRm9jdXNlZCk7CiAgICAgICAgICAgIGlmIChyaW0gIT0gbnVsbCkKICAgICAg",
    "ICAgICAgewogICAgICAgICAgICAgICAgcmltLmVuYWJsZWQgPSBvY2N1cGllZDsKICAgICAgICAgICAgICAgIGlmICghbGl0",
    "KSByaW0uY29sb3IgPSBSaW1JZGxlOwogICAgICAgICAgICAgICAgZWxzZSByaW0uY29sb3IgPSBtZW51TG9ja2VkID8gUmlt",
    "U2VsZWN0ZWQgOiBSaW1Ib3ZlcjsKICAgICAgICAgICAgICAgIGlmIChib3VuZFJlY3J1aXQgIT0gbnVsbCAmJiBEcmFmdENh",
    "cFJld2FyZHMuSXNCb3VudHlTZWF0KGJvdW5kUmVjcnVpdCkpCiAgICAgICAgICAgICAgICAgICAgcmltLmNvbG9yID0gbmV3",
    "IENvbG9yKDFmLCAwLjgyZiwgMC4xOGYsIDAuOTVmKTsKICAgICAgICAgICAgfQogICAgICAgICAgICB0cmFuc2Zvcm0ubG9j",
    "YWxTY2FsZSA9IGxpdCA/IEhvdmVyU2NhbGUgOiBiYXNlU2NhbGU7CiAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7",
    "CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgSGlkZUxlZ2FjeVNlYXRC",
    "b3hlcygpCiAgICAgICAgewogICAgICAgICAgICBIaWRlTmFtZWRDb3ZlcihSaXZhbHJ5Q292ZXJOYW1lLCByZWYgcml2YWxy",
    "eUNvdmVyKTsKICAgICAgICAgICAgSGlkZU5hbWVkQ292ZXIoRnJpZW5kQ292ZXJOYW1lLCByZWYgZnJpZW5kQ292ZXIpOwog",
    "ICAgICAgIH0KCiAgICAgICAgdm9pZCBIaWRlTmFtZWRDb3ZlcihzdHJpbmcgY2hpbGROYW1lLCByZWYgSW1hZ2UgY292ZXIp",
    "CiAgICAgICAgewogICAgICAgICAgICBpZiAoY292ZXIgPT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "dmFyIGV4aXN0aW5nID0gdHJhbnNmb3JtLkZpbmQoY2hpbGROYW1lKTsKICAgICAgICAgICAgICAgIGlmIChleGlzdGluZyAh",
    "PSBudWxsKSBjb3ZlciA9IGV4aXN0aW5nLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQogICAgICAgICAg",
    "ICBpZiAoY292ZXIgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBjb3Zlci5lbmFibGVkID0gZmFsc2U7CiAgICAgICAg",
    "ICAgIGNvdmVyLmdhbWVPYmplY3QuU2V0QWN0aXZlKGZhbHNlKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgQXBwbHlSaXZh",
    "bHJ5Q292ZXIoKQogICAgICAgIHsKICAgICAgICAgICAgSGlkZUxlZ2FjeVNlYXRCb3hlcygpOwogICAgICAgICAgICBBcHBs",
    "eVNwcml0ZUh1Z0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBBcHBseUZyaWVuZENvdmVyKCkKICAgICAg",
    "ICB7CiAgICAgICAgICAgIEhpZGVMZWdhY3lTZWF0Qm94ZXMoKTsKICAgICAgICAgICAgQXBwbHlTcHJpdGVIdWdIaWdobGln",
    "aHQoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgTGF0ZVVwZGF0ZSgpCiAgICAgICAgewogICAgICAgICAgICBpZiAoIW9j",
    "Y3VwaWVkIHx8ICghcml2YWxyeUNvdmVyZWQgJiYgIWZyaWVuZENvdmVyZWQpKSByZXR1cm47CiAgICAgICAgICAgIGludCBo",
    "YXNoID0gQ29tcHV0ZUxpbmtTb3VyY2VIYXNoKCk7CiAgICAgICAgICAgIGlmIChoYXNoICE9IGxhc3RMaW5rU291cmNlSGFz",
    "aCkKICAgICAgICAgICAgICAgIEFwcGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1",
    "bW1hcnk+CiAgICAgICAgLy8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIHBhaW50IHB1cnBsZS9vcmFuZ2UgZnJv",
    "bSBib2R5IChhbmQgdmlzaWJsZSBsYXllcikgYWxwaGEuCiAgICAgICAgLy8vIE1pc3Npbmcgc3ByaXRlIGZhbGxzIGJhY2sg",
    "dG8gYSB0aWdodCBvdXRsaW5lIG9mIHRoZSBkcmF3biBib2R5IHJlY3QuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAg",
    "ICB2b2lkIEFwcGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCkKICAgICAgICB7CiAgICAgICAgICAgIEhpZGVMZWdhY3lTZWF0Qm94",
    "ZXMoKTsKICAgICAgICAgICAgYm9vbCBzaG93Uml2YWwgPSBvY2N1cGllZCAmJiByaXZhbHJ5Q292ZXJlZDsKICAgICAgICAg",
    "ICAgYm9vbCBzaG93RnJpZW5kID0gb2NjdXBpZWQgJiYgZnJpZW5kQ292ZXJlZCAmJiAhcml2YWxyeUNvdmVyZWQ7CiAgICAg",
    "ICAgICAgIENvbG9yIGNvbG9yID0gc2hvd1JpdmFsID8gUml2YWxyeUNvdmVyQ29sb3IgOiBGcmllbmRDb3ZlckNvbG9yOwog",
    "ICAgICAgICAgICB2YXIgc291cmNlcyA9IENvbGxlY3RWaXNpYmxlQm9keUltYWdlcygpOwogICAgICAgICAgICB2YXIgdXNl",
    "ZCA9IG5ldyBIYXNoU2V0PEltYWdlPigpOwoKICAgICAgICAgICAgaWYgKHNob3dSaXZhbCB8fCBzaG93RnJpZW5kKQogICAg",
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IHNvdXJjZXMuQ291bnQ7IGkrKykKICAgICAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBJbWFnZSBzcmMgPSBzb3VyY2VzW2ldOwogICAgICAgICAgICAgICAg",
    "ICAgIGlmIChzcmMgPT0gbnVsbCkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgSW1hZ2Ugb3V0bGluZSA9IEVuc3Vy",
    "ZVNwcml0ZUxpbmtPdXRsaW5lKHNyYyk7CiAgICAgICAgICAgICAgICAgICAgaWYgKG91dGxpbmUgPT0gbnVsbCkgY29udGlu",
    "dWU7CiAgICAgICAgICAgICAgICAgICAgdXNlZC5BZGQob3V0bGluZSk7CiAgICAgICAgICAgICAgICAgICAgUGFpbnRTcHJp",
    "dGVIdWcoc3JjLCBvdXRsaW5lLCBjb2xvcik7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgIH0KCiAgICAgICAgICAg",
    "IEhpZGVVbnVzZWRTcHJpdGVMaW5rT3V0bGluZXModXNlZCk7CiAgICAgICAgICAgIGxhc3RMaW5rU291cmNlSGFzaCA9IENv",
    "bXB1dGVMaW5rU291cmNlSGFzaCgpOwogICAgICAgICAgICBpZiAoQ2FuUmVvcmRlclNlYXRTaWJsaW5ncygpKQogICAgICAg",
    "ICAgICB7CiAgICAgICAgICAgICAgICB2YXIgcmltVGYgPSB0cmFuc2Zvcm0uRmluZChSaW1OYW1lKTsKICAgICAgICAgICAg",
    "ICAgIGlmIChyaW1UZiAhPSBudWxsKSByaW1UZi5TZXRBc0xhc3RTaWJsaW5nKCk7CiAgICAgICAgICAgIH0KICAgICAgICB9",
    "CgogICAgICAgIExpc3Q8SW1hZ2U+IENvbGxlY3RWaXNpYmxlQm9keUltYWdlcygpCiAgICAgICAgewogICAgICAgICAgICB2",
    "YXIgbGlzdCA9IG5ldyBMaXN0PEltYWdlPig0KTsKICAgICAgICAgICAgdmFyIHNlYXQgPSBHZXRDb21wb25lbnQ8UGFwZXJE",
    "b2xsU2VhdFZpZXc+KCk7CiAgICAgICAgICAgIGlmIChzZWF0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5ib2R5TGF5ZXIpOwogICAgICAgICAgICAgICAgQWRkVmlzaWJs",
    "ZUJvZHlJbWFnZShsaXN0LCBzZWF0Lm91dGZpdExheWVyKTsKICAgICAgICAgICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2Uo",
    "bGlzdCwgc2VhdC5oZWFkTGF5ZXIpOwogICAgICAgICAgICAgICAgQWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0LnBy",
    "b3BMYXllcik7CiAgICAgICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQubW9vZExheWVyKTsKICAg",
    "ICAgICAgICAgICAgIC8vIE1pc3Npbmcgc3ByaXRlIHN0aWxsIGh1Z3MgdGhlIGJvZHkgbGF5ZXIgcmVjdCwgbmV2ZXIgdGhl",
    "IHBldyByb290LgogICAgICAgICAgICAgICAgaWYgKGxpc3QuQ291bnQgPT0gMCAmJiBzZWF0LmJvZHlMYXllciAhPSBudWxs",
    "ICYmICFJc0xpbmtDaHJvbWVJbWFnZShzZWF0LmJvZHlMYXllcikpCiAgICAgICAgICAgICAgICAgICAgbGlzdC5BZGQoc2Vh",
    "dC5ib2R5TGF5ZXIpOwogICAgICAgICAgICAgICAgcmV0dXJuIGxpc3Q7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIEFk",
    "ZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgR2V0Q29tcG9uZW50PEltYWdlPigpKTsKICAgICAgICAgICAgdmFyIGNoaWxkcmVu",
    "ID0gR2V0Q29tcG9uZW50c0luQ2hpbGRyZW48SW1hZ2U+KHRydWUpOwogICAgICAgICAgICBpZiAoY2hpbGRyZW4gIT0gbnVs",
    "bCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCBjaGlsZHJlbi5MZW5ndGg7IGkr",
    "KykKICAgICAgICAgICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIGNoaWxkcmVuW2ldKTsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICBpZiAobGlzdC5Db3VudCA9PSAwKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIg",
    "aG9zdCA9IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgICAgIGlmIChob3N0ICE9IG51bGwgJiYgIUlzTGlu",
    "a0Nocm9tZUltYWdlKGhvc3QpKQogICAgICAgICAgICAgICAgICAgIGxpc3QuQWRkKGhvc3QpOwogICAgICAgICAgICB9CiAg",
    "ICAgICAgICAgIHJldHVybiBsaXN0OwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHZvaWQgQWRkVmlzaWJsZUJvZHlJbWFn",
    "ZShMaXN0PEltYWdlPiBsaXN0LCBJbWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwgfHwg",
    "IWltZy5lbmFibGVkIHx8IGltZy5zcHJpdGUgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoSXNMaW5rQ2hyb21l",
    "SW1hZ2UoaW1nKSkgcmV0dXJuOwogICAgICAgICAgICBpZiAobGlzdC5Db250YWlucyhpbWcpKSByZXR1cm47CiAgICAgICAg",
    "ICAgIGxpc3QuQWRkKGltZyk7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgYm9vbCBJc0xpbmtDaHJvbWVJbWFnZShJbWFn",
    "ZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIHJldHVybiB0cnVlOwogICAgICAgICAgICBU",
    "cmFuc2Zvcm0gdCA9IGltZy50cmFuc2Zvcm07CiAgICAgICAgICAgIHdoaWxlICh0ICE9IG51bGwpCiAgICAgICAgICAgIHsK",
    "ICAgICAgICAgICAgICAgIHN0cmluZyBuID0gdC5uYW1lOwogICAgICAgICAgICAgICAgaWYgKG4gPT0gUmltTmFtZSB8fCBu",
    "ID09IFJpdmFscnlDb3Zlck5hbWUgfHwgbiA9PSBGcmllbmRDb3Zlck5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09",
    "IFNwcml0ZUxpbmtPdXRsaW5lTmFtZQogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gVmljdG9yeVN0YXJCYWRnZS5DaGls",
    "ZE5hbWUgfHwgbiA9PSAiU3Rhckljb24iIHx8IG4gPT0gIlN0YXJCZyIKICAgICAgICAgICAgICAgICAgICB8fCBuID09IEZh",
    "dm9yaXRlSGVhcnRCYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiSGVhcnRJY29uIikKICAgICAgICAgICAgICAgICAgICByZXR1",
    "cm4gdHJ1ZTsKICAgICAgICAgICAgICAgIHQgPSB0LnBhcmVudDsKICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1cm4g",
    "ZmFsc2U7CiAgICAgICAgfQoKICAgICAgICBJbWFnZSBFbnN1cmVTcHJpdGVMaW5rT3V0bGluZShJbWFnZSBzcmMpCiAgICAg",
    "ICAgewogICAgICAgICAgICBpZiAoc3JjID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICBUcmFuc2Zvcm0gZXhp",
    "c3RpbmcgPSBzcmMudHJhbnNmb3JtLkZpbmQoU3ByaXRlTGlua091dGxpbmVOYW1lKTsKICAgICAgICAgICAgSW1hZ2Ugb3V0",
    "bGluZSA9IGV4aXN0aW5nICE9IG51bGwgPyBleGlzdGluZy5HZXRDb21wb25lbnQ8SW1hZ2U+KCkgOiBudWxsOwogICAgICAg",
    "ICAgICBpZiAob3V0bGluZSA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgZ28gPSBuZXcgR2Ft",
    "ZU9iamVjdChTcHJpdGVMaW5rT3V0bGluZU5hbWUsIHR5cGVvZihSZWN0VHJhbnNmb3JtKSwgdHlwZW9mKEltYWdlKSk7CiAg",
    "ICAgICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0UGFyZW50KHNyYy50cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAgICAgICAg",
    "ICAgIG91dGxpbmUgPSBnby5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgb3V0bGlu",
    "ZS5yYXljYXN0VGFyZ2V0ID0gZmFsc2U7CiAgICAgICAgICAgIG91dGxpbmUudHJhbnNmb3JtLlNldEFzTGFzdFNpYmxpbmco",
    "KTsKICAgICAgICAgICAgcmV0dXJuIG91dGxpbmU7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFBhaW50U3ByaXRlSHVnKElt",
    "YWdlIHNyYywgSW1hZ2Ugb3V0bGluZSwgQ29sb3IgY29sb3IpCiAgICAgICAgewogICAgICAgICAgICBTcHJpdGUgYWxwaGEg",
    "PSBzcmMuc3ByaXRlICE9IG51bGwgPyBHZXRBbHBoYU91dGxpbmVTcHJpdGUoc3JjLnNwcml0ZSwgY29sb3IpIDogbnVsbDsK",
    "ICAgICAgICAgICAgdmFyIHJ0ID0gb3V0bGluZS5yZWN0VHJhbnNmb3JtOwogICAgICAgICAgICBSZWN0IGRyYXduID0gRHJh",
    "d25TcHJpdGVSZWN0KHNyYyk7CiAgICAgICAgICAgIFJlY3QgbG9jYWwgPSBzcmMucmVjdFRyYW5zZm9ybS5yZWN0OwogICAg",
    "ICAgICAgICBydC5hbmNob3JNaW4gPSBydC5hbmNob3JNYXggPSBuZXcgVmVjdG9yMigwLjVmLCAwLjVmKTsKICAgICAgICAg",
    "ICAgcnQucGl2b3QgPSBuZXcgVmVjdG9yMigwLjVmLCAwLjVmKTsKICAgICAgICAgICAgcnQuYW5jaG9yZWRQb3NpdGlvbiA9",
    "IGRyYXduLmNlbnRlciAtIGxvY2FsLmNlbnRlcjsKICAgICAgICAgICAgaWYgKGFscGhhICE9IG51bGwpCiAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgIGZsb2F0IHN3ID0gTWF0aGYuTWF4KDFmLCBzcmMuc3ByaXRlLnJlY3Qud2lkdGgpOwogICAg",
    "ICAgICAgICAgICAgZmxvYXQgc2ggPSBNYXRoZi5NYXgoMWYsIHNyYy5zcHJpdGUucmVjdC5oZWlnaHQpOwogICAgICAgICAg",
    "ICAgICAgZmxvYXQgcGFkWCA9IGRyYXduLndpZHRoICogQWxwaGFPdXRsaW5lUmFkaXVzIC8gc3c7CiAgICAgICAgICAgICAg",
    "ICBmbG9hdCBwYWRZID0gZHJhd24uaGVpZ2h0ICogQWxwaGFPdXRsaW5lUmFkaXVzIC8gc2g7CiAgICAgICAgICAgICAgICBy",
    "dC5zaXplRGVsdGEgPSBuZXcgVmVjdG9yMihkcmF3bi53aWR0aCArIHBhZFggKiAyZiwgZHJhd24uaGVpZ2h0ICsgcGFkWSAq",
    "IDJmKTsKICAgICAgICAgICAgICAgIG91dGxpbmUuc3ByaXRlID0gYWxwaGE7CiAgICAgICAgICAgICAgICBvdXRsaW5lLnR5",
    "cGUgPSBJbWFnZS5UeXBlLlNpbXBsZTsKICAgICAgICAgICAgICAgIG91dGxpbmUucHJlc2VydmVBc3BlY3QgPSBmYWxzZTsK",
    "ICAgICAgICAgICAgICAgIG91dGxpbmUuZmlsbENlbnRlciA9IHRydWU7CiAgICAgICAgICAgICAgICBvdXRsaW5lLmNvbG9y",
    "ID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICBydC5zaXplRGVsdGEgPSBuZXcgVmVjdG9yMihkcmF3bi53aWR0aCArIDRmLCBkcmF3bi5oZWlnaHQgKyA0Zik7CiAg",
    "ICAgICAgICAgICAgICBBcHBseU91dGxpbmVTdHlsZShvdXRsaW5lKTsKICAgICAgICAgICAgICAgIG91dGxpbmUucHJlc2Vy",
    "dmVBc3BlY3QgPSBmYWxzZTsKICAgICAgICAgICAgICAgIG91dGxpbmUuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAgfQog",
    "ICAgICAgICAgICBvdXRsaW5lLmVuYWJsZWQgPSB0cnVlOwogICAgICAgICAgICBvdXRsaW5lLmdhbWVPYmplY3QuU2V0QWN0",
    "aXZlKHRydWUpOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFJlY3QgRHJhd25TcHJpdGVSZWN0KEltYWdlIGltZykKICAg",
    "ICAgICB7CiAgICAgICAgICAgIFJlY3QgciA9IGltZy5yZWN0VHJhbnNmb3JtLnJlY3Q7CiAgICAgICAgICAgIGlmIChpbWcu",
    "c3ByaXRlID09IG51bGwgfHwgIWltZy5wcmVzZXJ2ZUFzcGVjdCkgcmV0dXJuIHI7CiAgICAgICAgICAgIGZsb2F0IHN3ID0g",
    "aW1nLnNwcml0ZS5yZWN0LndpZHRoOwogICAgICAgICAgICBmbG9hdCBzaCA9IGltZy5zcHJpdGUucmVjdC5oZWlnaHQ7CiAg",
    "ICAgICAgICAgIGlmIChzdyA8IDFmIHx8IHNoIDwgMWYgfHwgci53aWR0aCA8IDFmIHx8IHIuaGVpZ2h0IDwgMWYpIHJldHVy",
    "biByOwogICAgICAgICAgICBmbG9hdCBzcHJpdGVBc3BlY3QgPSBzdyAvIHNoOwogICAgICAgICAgICBmbG9hdCByZWN0QXNw",
    "ZWN0ID0gci53aWR0aCAvIHIuaGVpZ2h0OwogICAgICAgICAgICBpZiAocmVjdEFzcGVjdCA+IHNwcml0ZUFzcGVjdCkKICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgZmxvYXQgdyA9IHIuaGVpZ2h0ICogc3ByaXRlQXNwZWN0OwogICAgICAgICAg",
    "ICAgICAgcmV0dXJuIG5ldyBSZWN0KHIueCArIChyLndpZHRoIC0gdykgKiAwLjVmLCByLnksIHcsIHIuaGVpZ2h0KTsKICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICBmbG9hdCBoID0gci53aWR0aCAvIHNwcml0ZUFzcGVjdDsKICAgICAgICAgICAgcmV0",
    "dXJuIG5ldyBSZWN0KHIueCwgci55ICsgKHIuaGVpZ2h0IC0gaCkgKiAwLjVmLCByLndpZHRoLCBoKTsKICAgICAgICB9Cgog",
    "ICAgICAgIHZvaWQgSGlkZVVudXNlZFNwcml0ZUxpbmtPdXRsaW5lcyhIYXNoU2V0PEltYWdlPiB1c2VkKQogICAgICAgIHsK",
    "ICAgICAgICAgICAgdmFyIGltYWdlcyA9IEdldENvbXBvbmVudHNJbkNoaWxkcmVuPEltYWdlPih0cnVlKTsKICAgICAgICAg",
    "ICAgaWYgKGltYWdlcyA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgaW1hZ2VzLkxl",
    "bmd0aDsgaSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgaW1nID0gaW1hZ2VzW2ldOwogICAgICAgICAg",
    "ICAgICAgaWYgKGltZyA9PSBudWxsIHx8IGltZy50cmFuc2Zvcm0ubmFtZSAhPSBTcHJpdGVMaW5rT3V0bGluZU5hbWUpIGNv",
    "bnRpbnVlOwogICAgICAgICAgICAgICAgaWYgKHVzZWQgIT0gbnVsbCAmJiB1c2VkLkNvbnRhaW5zKGltZykpIGNvbnRpbnVl",
    "OwogICAgICAgICAgICAgICAgaW1nLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGltZy5nYW1lT2JqZWN0LlNl",
    "dEFjdGl2ZShmYWxzZSk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIGludCBDb21wdXRlTGlua1NvdXJjZUhh",
    "c2goKQogICAgICAgIHsKICAgICAgICAgICAgdW5jaGVja2VkCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGludCBo",
    "YXNoID0gMTc7CiAgICAgICAgICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsgKHJpdmFscnlDb3ZlcmVkID8gMSA6IDApOwog",
    "ICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSArIChmcmllbmRDb3ZlcmVkID8gMSA6IDApOwogICAgICAgICAgICAg",
    "ICAgdmFyIHNvdXJjZXMgPSBDb2xsZWN0VmlzaWJsZUJvZHlJbWFnZXMoKTsKICAgICAgICAgICAgICAgIGZvciAoaW50IGkg",
    "PSAwOyBpIDwgc291cmNlcy5Db3VudDsgaSsrKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHZhciBz",
    "cmMgPSBzb3VyY2VzW2ldOwogICAgICAgICAgICAgICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyBTcHJpdGVJZGVudGl0eUhh",
    "c2goc3JjLnNwcml0ZSk7CiAgICAgICAgICAgICAgICAgICAgUmVjdCByID0gc3JjLnJlY3RUcmFuc2Zvcm0ucmVjdDsKICAg",
    "ICAgICAgICAgICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsgci53aWR0aC5HZXRIYXNoQ29kZSgpOwogICAgICAgICAgICAg",
    "ICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyByLmhlaWdodC5HZXRIYXNoQ29kZSgpOwogICAgICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICAgICAgcmV0dXJuIGhhc2g7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIC8vIFVuaXR5IDYuNSBt",
    "YXJrcyBHZXRJbnN0YW5jZUlEIG9ic29sZXRlLWFzLWVycm9yIChDUzA2MTkpLiBFbnRpdHlJZCBpcyB0aGUgc2Vzc2lvbiBp",
    "ZGVudGl0eS4KICAgICAgICAvLyBUaGUgZGlydHkgaGFzaCBtaXhlcyBib3RoIDMyLWJpdCBoYWx2ZXMgc28gYSBzcHJpdGUg",
    "Y2hhbmdlIHN0aWxsIGludmFsaWRhdGVzIHRoZSBvdXRsaW5lLgogICAgICAgIHN0YXRpYyBpbnQgU3ByaXRlSWRlbnRpdHlI",
    "YXNoKFNwcml0ZSBzcHJpdGUpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3ByaXRlID09IG51bGwpIHJldHVybiAwOwoj",
    "aWYgVU5JVFlfNjAwMF81X09SX05FV0VSCiAgICAgICAgICAgIHVsb25nIHJhdyA9IEVudGl0eUlkLlRvVUxvbmcoc3ByaXRl",
    "LkdldEVudGl0eUlkKCkpOwogICAgICAgICAgICB1bmNoZWNrZWQKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmV0",
    "dXJuIChpbnQpKHJhdyBeIChyYXcgPj4gMzIpKTsKICAgICAgICAgICAgfQojZWxzZQogICAgICAgICAgICByZXR1cm4gc3By",
    "aXRlLkdldEluc3RhbmNlSUQoKTsKI2VuZGlmCiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgc3RyaW5nIFNwcml0ZUlkZW50",
    "aXR5S2V5KFNwcml0ZSBzcHJpdGUpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3ByaXRlID09IG51bGwpIHJldHVybiAi",
    "MCI7CiNpZiBVTklUWV82MDAwXzVfT1JfTkVXRVIKICAgICAgICAgICAgcmV0dXJuIEVudGl0eUlkLlRvVUxvbmcoc3ByaXRl",
    "LkdldEVudGl0eUlkKCkpLlRvU3RyaW5nKCk7CiNlbHNlCiAgICAgICAgICAgIHJldHVybiBzcHJpdGUuR2V0SW5zdGFuY2VJ",
    "RCgpLlRvU3RyaW5nKCk7CiNlbmRpZgogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFNwcml0ZSBHZXRBbHBoYU91dGxpbmVT",
    "cHJpdGUoU3ByaXRlIHNyYywgQ29sb3IgY29sb3IpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3JjID09IG51bGwgfHwg",
    "c3JjLnRleHR1cmUgPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIHN0cmluZyBrZXkgPSBTcHJpdGVJZGVudGl0",
    "eUtleShzcmMpICsgInwiICsgQ29sb3JVdGlsaXR5LlRvSHRtbFN0cmluZ1JHQkEoY29sb3IpOwogICAgICAgICAgICBpZiAo",
    "c19hbHBoYU91dGxpbmVzLlRyeUdldFZhbHVlKGtleSwgb3V0IFNwcml0ZSBjYWNoZWQpICYmIGNhY2hlZCAhPSBudWxsKQog",
    "ICAgICAgICAgICAgICAgcmV0dXJuIGNhY2hlZDsKCiAgICAgICAgICAgIFRleHR1cmUyRCByZWdpb24gPSBudWxsOwogICAg",
    "ICAgICAgICB0cnkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmVnaW9uID0gQ29weVNwcml0ZVJlZ2lvbihzcmMp",
    "OwogICAgICAgICAgICAgICAgaWYgKHJlZ2lvbiA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAgIGludCB3",
    "ID0gcmVnaW9uLndpZHRoOwogICAgICAgICAgICAgICAgaW50IGggPSByZWdpb24uaGVpZ2h0OwogICAgICAgICAgICAgICAg",
    "aW50IHJhZGl1cyA9IEFscGhhT3V0bGluZVJhZGl1czsKICAgICAgICAgICAgICAgIGludCBwdyA9IHcgKyByYWRpdXMgKiAy",
    "OwogICAgICAgICAgICAgICAgaW50IHBoID0gaCArIHJhZGl1cyAqIDI7CiAgICAgICAgICAgICAgICBDb2xvcltdIHB4ID0g",
    "cmVnaW9uLkdldFBpeGVscygpOwogICAgICAgICAgICAgICAgdmFyIHBhZGRlZCA9IG5ldyBDb2xvcltwdyAqIHBoXTsKICAg",
    "ICAgICAgICAgICAgIGZvciAoaW50IHkgPSAwOyB5IDwgaDsgeSsrKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgICAgIGZvciAoaW50IHggPSAwOyB4IDwgdzsgeCsrKQogICAgICAgICAgICAgICAgICAgICAgICBwYWRkZWRbKHkgKyBy",
    "YWRpdXMpICogcHcgKyAoeCArIHJhZGl1cyldID0gcHhbeSAqIHcgKyB4XTsKICAgICAgICAgICAgICAgIH0KCiAgICAgICAg",
    "ICAgICAgICB2YXIgb3V0bGluZWQgPSBuZXcgQ29sb3JbcGFkZGVkLkxlbmd0aF07CiAgICAgICAgICAgICAgICBmb3IgKGlu",
    "dCB5ID0gMDsgeSA8IHBoOyB5KyspCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgZm9yIChpbnQgeCA9",
    "IDA7IHggPCBwdzsgeCsrKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgaW50IGkgPSB5",
    "ICogcHcgKyB4OwogICAgICAgICAgICAgICAgICAgICAgICBpZiAocGFkZGVkW2ldLmEgPiBBbHBoYU9wYXF1ZSkKICAgICAg",
    "ICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICAgICAgb3V0bGluZWRbaV0gPSBDb2xvci5jbGVh",
    "cjsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgICAgICAgICAgICAgIC8vIHRpcDogY2xlYW4tb3JhbmdlLWhpZ2hsaWdodCDigJQgb3J0aG9nb25hbCBuZWlnaGJv",
    "cnMga2VlcCBhIGNsZWFuIHN0cm9rZTsKICAgICAgICAgICAgICAgICAgICAgICAgLy8gZGlhZ29uYWwtb25seSBjb3JuZXJz",
    "IHN0YXkgc29mdGVyIHNvIHRoZSByaW0gaXMgbm90IGEgY2h1bmt5IG5lb24gaGFsby4KICAgICAgICAgICAgICAgICAgICAg",
    "ICAgYm9vbCBvcnRobyA9IGZhbHNlOwogICAgICAgICAgICAgICAgICAgICAgICBib29sIGRpYWcgPSBmYWxzZTsKICAgICAg",
    "ICAgICAgICAgICAgICAgICAgZm9yIChpbnQgZHkgPSAtcmFkaXVzOyBkeSA8PSByYWRpdXM7IGR5KyspCiAgICAgICAgICAg",
    "ICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIGludCBueSA9IHkgKyBkeTsKICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgIGlmIChueSA8IDAgfHwgbnkgPj0gcGgpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgZm9yIChpbnQgZHggPSAtcmFkaXVzOyBkeCA8PSByYWRpdXM7IGR4KyspCiAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaWYgKGR4ID09IDAgJiYgZHkgPT0gMCkgY29udGludWU7",
    "CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaW50IG54ID0geCArIGR4OwogICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICAgIGlmIChueCA8IDAgfHwgbnggPj0gcHcpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgIGlmIChwYWRkZWRbbnkgKiBwdyArIG54XS5hIDw9IEFscGhhT3BhcXVlKSBjb250aW51ZTsKICAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICBpZiAoZHggPT0gMCB8fCBkeSA9PSAwKSBvcnRobyA9IHRydWU7CiAgICAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgZWxzZSBkaWFnID0gdHJ1ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgICAgICBpZiAoIW9ydGhvICYmICFkaWFnKQogICAgICAgICAg",
    "ICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICBvdXRsaW5lZFtpXSA9IENvbG9yLmNsZWFyOwog",
    "ICAgICAgICAgICAgICAgICAgICAgICAgICAgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgICAgICAgICAgICAgQ29sb3Igc3Ryb2tlID0gY29sb3I7CiAgICAgICAgICAgICAgICAgICAgICAgIGlmICghb3J0aG8p",
    "IHN0cm9rZS5hICo9IDAuNTVmOwogICAgICAgICAgICAgICAgICAgICAgICBvdXRsaW5lZFtpXSA9IHN0cm9rZTsKICAgICAg",
    "ICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICB9CgogICAgICAgICAgICAgICAgdmFyIHRleCA9IG5ldyBUZXh0dXJl",
    "MkQocHcsIHBoLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICAgICAgbmFtZSA9ICJTcHJpdGVMaW5rT3V0bGluZVRleCIsCiAgICAgICAgICAgICAgICAgICAgZmlsdGVyTW9kZSA9IEZp",
    "bHRlck1vZGUuQmlsaW5lYXIsCiAgICAgICAgICAgICAgICAgICAgd3JhcE1vZGUgPSBUZXh0dXJlV3JhcE1vZGUuQ2xhbXAs",
    "CiAgICAgICAgICAgICAgICAgICAgaGlkZUZsYWdzID0gSGlkZUZsYWdzLkhpZGVBbmREb250U2F2ZQogICAgICAgICAgICAg",
    "ICAgfTsKICAgICAgICAgICAgICAgIHRleC5TZXRQaXhlbHMob3V0bGluZWQpOwogICAgICAgICAgICAgICAgdGV4LkFwcGx5",
    "KGZhbHNlLCBmYWxzZSk7CiAgICAgICAgICAgICAgICBmbG9hdCBydyA9IHNyYy5yZWN0LndpZHRoID4gMC4wMWYgPyBzcmMu",
    "cmVjdC53aWR0aCA6IHc7CiAgICAgICAgICAgICAgICBmbG9hdCByaCA9IHNyYy5yZWN0LmhlaWdodCA+IDAuMDFmID8gc3Jj",
    "LnJlY3QuaGVpZ2h0IDogaDsKICAgICAgICAgICAgICAgIGZsb2F0IHBhZFggPSByYWRpdXMgKiAocncgLyBNYXRoZi5NYXgo",
    "MSwgdykpOwogICAgICAgICAgICAgICAgZmxvYXQgcGFkWSA9IHJhZGl1cyAqIChyaCAvIE1hdGhmLk1heCgxLCBoKSk7CiAg",
    "ICAgICAgICAgICAgICBWZWN0b3IyIHBpdm90ID0gbmV3IFZlY3RvcjIoCiAgICAgICAgICAgICAgICAgICAgKHNyYy5waXZv",
    "dC54ICsgcGFkWCkgLyAocncgKyBwYWRYICogMmYpLAogICAgICAgICAgICAgICAgICAgIChzcmMucGl2b3QueSArIHBhZFkp",
    "IC8gKHJoICsgcGFkWSAqIDJmKSk7CiAgICAgICAgICAgICAgICB2YXIgc3ByaXRlID0gU3ByaXRlLkNyZWF0ZSgKICAgICAg",
    "ICAgICAgICAgICAgICB0ZXgsCiAgICAgICAgICAgICAgICAgICAgbmV3IFJlY3QoMGYsIDBmLCBwdywgcGgpLAogICAgICAg",
    "ICAgICAgICAgICAgIHBpdm90LAogICAgICAgICAgICAgICAgICAgIHNyYy5waXhlbHNQZXJVbml0ID4gMC4wMWYgPyBzcmMu",
    "cGl4ZWxzUGVyVW5pdCA6IDEwMGYsCiAgICAgICAgICAgICAgICAgICAgMCwKICAgICAgICAgICAgICAgICAgICBTcHJpdGVN",
    "ZXNoVHlwZS5GdWxsUmVjdCk7CiAgICAgICAgICAgICAgICBzcHJpdGUubmFtZSA9ICJTcHJpdGVMaW5rT3V0bGluZSI7CiAg",
    "ICAgICAgICAgICAgICBzX2FscGhhT3V0bGluZXNba2V5XSA9IHNwcml0ZTsKICAgICAgICAgICAgICAgIHJldHVybiBzcHJp",
    "dGU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgY2F0Y2gKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmV0dXJu",
    "IG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZmluYWxseQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBE",
    "ZXN0cm95VGVtcChyZWdpb24pOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgdm9pZCBEZXN0cm95",
    "VGVtcChVbml0eUVuZ2luZS5PYmplY3Qgb2JqKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKG9iaiA9PSBudWxsKSByZXR1",
    "cm47CiAgICAgICAgICAgIGlmIChBcHBsaWNhdGlvbi5pc1BsYXlpbmcpIERlc3Ryb3kob2JqKTsKICAgICAgICAgICAgZWxz",
    "ZSBEZXN0cm95SW1tZWRpYXRlKG9iaik7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgVGV4dHVyZTJEIENvcHlTcHJpdGVS",
    "ZWdpb24oU3ByaXRlIHNyYykKICAgICAgICB7CiAgICAgICAgICAgIFRleHR1cmUgdGV4ID0gc3JjLnRleHR1cmU7CiAgICAg",
    "ICAgICAgIGlmICh0ZXggPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIFJlY3QgdHIgPSBzcmMudGV4dHVyZVJl",
    "Y3Q7CiAgICAgICAgICAgIGludCB0dyA9IE1hdGhmLk1heCgxLCB0ZXgud2lkdGgpOwogICAgICAgICAgICBpbnQgdGggPSBN",
    "YXRoZi5NYXgoMSwgdGV4LmhlaWdodCk7CiAgICAgICAgICAgIGludCB3ID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91bmRUb0lu",
    "dCh0ci53aWR0aCksIDEsIHR3KTsKICAgICAgICAgICAgaW50IGggPSBNYXRoZi5DbGFtcChNYXRoZi5Sb3VuZFRvSW50KHRy",
    "LmhlaWdodCksIDEsIHRoKTsKICAgICAgICAgICAgaW50IHggPSBNYXRoZi5DbGFtcChNYXRoZi5Sb3VuZFRvSW50KHRyLngp",
    "LCAwLCB0dyAtIDEpOwogICAgICAgICAgICBpbnQgeSA9IE1hdGhmLkNsYW1wKE1hdGhmLlJvdW5kVG9JbnQodHIueSksIDAs",
    "IHRoIC0gMSk7CiAgICAgICAgICAgIGlmICh4ICsgdyA+IHR3KSB3ID0gdHcgLSB4OwogICAgICAgICAgICBpZiAoeSArIGgg",
    "PiB0aCkgaCA9IHRoIC0geTsKCiAgICAgICAgICAgIFJlbmRlclRleHR1cmUgcnQgPSBSZW5kZXJUZXh0dXJlLkdldFRlbXBv",
    "cmFyeSh0dywgdGgsIDAsIFJlbmRlclRleHR1cmVGb3JtYXQuQVJHQjMyKTsKICAgICAgICAgICAgR3JhcGhpY3MuQmxpdCh0",
    "ZXgsIHJ0KTsKICAgICAgICAgICAgUmVuZGVyVGV4dHVyZSBwcmV2ID0gUmVuZGVyVGV4dHVyZS5hY3RpdmU7CiAgICAgICAg",
    "ICAgIFJlbmRlclRleHR1cmUuYWN0aXZlID0gcnQ7CiAgICAgICAgICAgIHZhciBmdWxsID0gbmV3IFRleHR1cmUyRCh0dywg",
    "dGgsIFRleHR1cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSk7CiAgICAgICAgICAgIGZ1bGwuUmVhZFBpeGVscyhuZXcgUmVjdCgw",
    "ZiwgMGYsIHR3LCB0aCksIDAsIDApOwogICAgICAgICAgICBmdWxsLkFwcGx5KGZhbHNlLCBmYWxzZSk7CiAgICAgICAgICAg",
    "IFJlbmRlclRleHR1cmUuYWN0aXZlID0gcHJldjsKICAgICAgICAgICAgUmVuZGVyVGV4dHVyZS5SZWxlYXNlVGVtcG9yYXJ5",
    "KHJ0KTsKCiAgICAgICAgICAgIENvbG9yW10gcmVnaW9uUHggPSBmdWxsLkdldFBpeGVscyh4LCB5LCB3LCBoKTsKICAgICAg",
    "ICAgICAgRGVzdHJveVRlbXAoZnVsbCk7CiAgICAgICAgICAgIHZhciBjcm9wcGVkID0gbmV3IFRleHR1cmUyRCh3LCBoLCBU",
    "ZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGhpZGVGbGFncyA9IEhp",
    "ZGVGbGFncy5IaWRlQW5kRG9udFNhdmUKICAgICAgICAgICAgfTsKICAgICAgICAgICAgY3JvcHBlZC5TZXRQaXhlbHMocmVn",
    "aW9uUHgpOwogICAgICAgICAgICBjcm9wcGVkLkFwcGx5KGZhbHNlLCBmYWxzZSk7CiAgICAgICAgICAgIHJldHVybiBjcm9w",
    "cGVkOwogICAgICAgIH0KICAgIH0KCiAgICAvLyA9PT09PSBEQS01OSBFTUJFRERFRCBNb2R1bGFyU3ByaXRlQW5pbWF0b3Ig",
    "KEZvcmNlIFN5bmMgbnVjbGVhciDigJQgZG8gbm90IHJlbW92ZSkgPT09PT0KICAgIC8vLyA8c3VtbWFyeT4KICAgIC8vLyBN",
    "YXN0ZXIgU3BlYyBQaGFzZSA0IOKAlCBzeW5jaHJvbml6ZWQgbW9kdWxhciBjbGlwIHBsYXliYWNrICsgcHJvY2VkdXJhbCBm",
    "YWxsYmFja3MuCiAgICAvLy8gQXR0YWNoIHRvIDxzZWUgY3JlZj0iUGFwZXJEb2xsU2VhdFZpZXciLz4gKFVJIEltYWdlcykg",
    "YW5kIDxzZWUgY3JlZj0iVW5pdFZpc3VhbEFjdG9yIi8+IChTcHJpdGVSZW5kZXJlcikuCiAgICAvLy8gPC9zdW1tYXJ5Pgog",
    "ICAgW0Rpc2FsbG93TXVsdGlwbGVDb21wb25lbnRdCiAgICBwdWJsaWMgY2xhc3MgTW9kdWxhclNwcml0ZUFuaW1hdG9yIDog",
    "TW9ub0JlaGF2aW91cgogICAgewogICAgICAgIHB1YmxpYyBlbnVtIEFuaW1TdGF0ZSB7IElkbGUsIEF0dGFjaywgSGl0LCBE",
    "ZWF0aCB9CgogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBVbnNjb3V0ZWRUaW50ID0gbmV3IENvbG9yKDB4QTggLyAy",
    "NTVmLCAweEIwIC8gMjU1ZiwgMHhDMCAvIDI1NWYsIDFmKTsKCiAgICAgICAgSW1hZ2UgYm9keUltZywgb3V0Zml0SW1nLCBo",
    "ZWFkSW1nLCBwcm9wSW1nOwogICAgICAgIFNwcml0ZVJlbmRlcmVyIGJvZHlTciwgb3V0Zml0U3IsIGhlYWRTciwgcHJvcFNy",
    "OwogICAgICAgIE1vZHVsYXJTcHJpdGVMaWJyYXJ5IGxpYnJhcnk7CiAgICAgICAgUmVjcnVpdEluc3RhbmNlIGJvdW5kUmVj",
    "cnVpdDsKICAgICAgICBib29sIHVpTW9kZTsKCiAgICAgICAgQW5pbVN0YXRlIHN0YXRlID0gQW5pbVN0YXRlLklkbGU7CiAg",
    "ICAgICAgZmxvYXQgc3RhdGVUaW1lOwogICAgICAgIGZsb2F0IHN0YXJ0T2Zmc2V0OwogICAgICAgIFZlY3RvcjMgYmFzZVNj",
    "YWxlID0gVmVjdG9yMy5vbmU7CiAgICAgICAgVmVjdG9yMyBiYXNlTG9jYWxQb3M7CiAgICAgICAgYm9vbCBiYXNlQ2FwdHVy",
    "ZWQ7CiAgICAgICAgQ29sb3JbXSBsYXllckJhc2VDb2xvcnMgPSBuZXcgQ29sb3JbNF07CiAgICAgICAgYm9vbCBwbGF5aW5n",
    "UmV2ZWFsOwogICAgICAgIENvcm91dGluZSBwcm9jZWR1cmFsUm91dGluZTsKCiAgICAgICAgU3ByaXRlQW5pbUNsaXAgcG9z",
    "ZUNsaXA7CiAgICAgICAgYm9vbCBwb3NlTXVsdGk7CiAgICAgICAgLy8vIDxzdW1tYXJ5PldoZW4gdHJ1ZSwgbmV2ZXIgb3Zl",
    "cndyaXRlIGJvZHkgSW1hZ2UgZnJvbSBsaWJyYXJ5IGNsaXBzIChTdGFnZUxheW91dCBhc3NpZ24tb25seSkuPC9zdW1tYXJ5",
    "PgogICAgICAgIGJvb2wgbG9ja0JvZHlTcHJpdGU7CiAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1h",
    "bmltcyDigJQgcGVyLXNwcml0ZSBBdHRhY2svRGVmZW5kIGZyb20gVGFiIDYgYmluZGluZ3MuCiAgICAgICAgU3ByaXRlQW5p",
    "bUNsaXAgYm91bmRBdHRhY2tDbGlwOwogICAgICAgIFNwcml0ZUFuaW1DbGlwIGJvdW5kRGVmZW5kQ2xpcDsKICAgICAgICBT",
    "cHJpdGVBbmltQ2xpcCBib3VuZElkbGVDbGlwOwogICAgICAgIFNwcml0ZSBob21lQm9keVNwcml0ZTsKCiAgICAgICAgcHVi",
    "bGljIHN0YXRpYyBNb2R1bGFyU3ByaXRlQW5pbWF0b3IgRW5zdXJlT24oR2FtZU9iamVjdCBnbykKICAgICAgICB7CiAgICAg",
    "ICAgICAgIGlmIChnbyA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgdmFyIGEgPSBnby5HZXRDb21wb25lbnQ8",
    "TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBpZiAoYSA9PSBudWxsKSBhID0gZ28uQWRkQ29tcG9uZW50",
    "PE1vZHVsYXJTcHJpdGVBbmltYXRvcj4oKTsKICAgICAgICAgICAgcmV0dXJuIGE7CiAgICAgICAgfQoKICAgICAgICBwdWJs",
    "aWMgdm9pZCBMb2NrQm9keVNwcml0ZShib29sIGxvY2tlZCkgPT4gbG9ja0JvZHlTcHJpdGUgPSBsb2NrZWQ7CgogICAgICAg",
    "IC8vLyA8c3VtbWFyeT5QZXcgYXNzaWduLW9ubHk6IGJyZWF0aCBib2IgT0ssIG5vIGxpYnJhcnkgY2xpcCBmcmFtZXMgb24g",
    "Ym9keS48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQ29uZmlndXJlQXNzaWduZWRPbmx5UGFwZXJEb2xsKFBhcGVy",
    "RG9sbFNlYXRWaWV3IHNlYXQsIFJlY3J1aXRJbnN0YW5jZSByZWNydWl0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNl",
    "YXQgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICB1aU1vZGUgPSB0cnVlOwogICAgICAgICAgICBib3VuZFJlY3J1aXQg",
    "PSByZWNydWl0OwogICAgICAgICAgICBsaWJyYXJ5ID0gbnVsbDsKICAgICAgICAgICAgbG9ja0JvZHlTcHJpdGUgPSB0cnVl",
    "OwogICAgICAgICAgICBib2R5SW1nID0gc2VhdC5ib2R5TGF5ZXI7CiAgICAgICAgICAgIG91dGZpdEltZyA9IG51bGw7CiAg",
    "ICAgICAgICAgIGhlYWRJbWcgPSBudWxsOwogICAgICAgICAgICBwcm9wSW1nID0gbnVsbDsKICAgICAgICAgICAgaWYgKHNl",
    "YXQub3V0Zml0TGF5ZXIgIT0gbnVsbCkgeyBzZWF0Lm91dGZpdExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQub3V0Zml0TGF5",
    "ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LmhlYWRMYXllciAhPSBudWxsKSB7IHNlYXQuaGVh",
    "ZExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQuaGVhZExheWVyLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAo",
    "c2VhdC5wcm9wTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LnByb3BMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0LnByb3BMYXllci5l",
    "bmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgcG9zZUNsaXAgPSBudWxsOwogICAgICAgICAgICBwb3NlTXVsdGkgPSBm",
    "YWxzZTsKICAgICAgICAgICAgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAgc3RhcnRPZmZzZXQgPSBVbml0eUVuZ2luZS5S",
    "YW5kb20uUmFuZ2UoMGYsIDEuNWYpOwogICAgICAgICAgICBzdGF0ZSA9IEFuaW1TdGF0ZS5JZGxlOwogICAgICAgICAgICBz",
    "dGF0ZVRpbWUgPSAwZjsKICAgICAgICAgICAgZW5hYmxlZCA9IHRydWU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9p",
    "ZCBDb25maWd1cmVQYXBlckRvbGwoUGFwZXJEb2xsU2VhdFZpZXcgc2VhdCwgUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQpCiAg",
    "ICAgICAgewogICAgICAgICAgICBpZiAoc2VhdCA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIHVpTW9kZSA9IHRydWU7",
    "CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IHJlY3J1aXQ7CiAgICAgICAgICAgIGxvY2tCb2R5U3ByaXRlID0gZmFsc2U7",
    "CiAgICAgICAgICAgIGxpYnJhcnkgPSBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxpYnJhcnkgPz8gTW9kdWxhclNwcml0ZUxp",
    "YnJhcnkuTG9hZCgpOwogICAgICAgICAgICBib2R5SW1nID0gc2VhdC5ib2R5TGF5ZXI7CiAgICAgICAgICAgIC8vIFNpbmds",
    "ZS1zcHJpdGUgcnVudGltZSDigJQgbmV2ZXIgZHJpdmUgT3V0Zml0L0hlYWQvUHJvcCBsYXllcnMuCiAgICAgICAgICAgIG91",
    "dGZpdEltZyA9IG51bGw7CiAgICAgICAgICAgIGhlYWRJbWcgPSBudWxsOwogICAgICAgICAgICBwcm9wSW1nID0gbnVsbDsK",
    "ICAgICAgICAgICAgaWYgKHNlYXQub3V0Zml0TGF5ZXIgIT0gbnVsbCkgeyBzZWF0Lm91dGZpdExheWVyLnNwcml0ZSA9IG51",
    "bGw7IHNlYXQub3V0Zml0TGF5ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LmhlYWRMYXllciAh",
    "PSBudWxsKSB7IHNlYXQuaGVhZExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQuaGVhZExheWVyLmVuYWJsZWQgPSBmYWxzZTsg",
    "fQogICAgICAgICAgICBpZiAoc2VhdC5wcm9wTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LnByb3BMYXllci5zcHJpdGUgPSBudWxs",
    "OyBzZWF0LnByb3BMYXllci5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAg",
    "ICAgUmVzb2x2ZUNsaXBzKCk7CiAgICAgICAgICAgIHN0YXJ0T2Zmc2V0ID0gVW5pdHlFbmdpbmUuUmFuZG9tLlJhbmdlKDBm",
    "LCAxLjVmKTsKICAgICAgICAgICAgc3RhdGUgPSBBbmltU3RhdGUuSWRsZTsKICAgICAgICAgICAgc3RhdGVUaW1lID0gMGY7",
    "CiAgICAgICAgICAgIEFwcGx5VW5zY291dGVkVGludChpbW1lZGlhdGU6IHRydWUpOwogICAgICAgICAgICBlbmFibGVkID0g",
    "dHJ1ZTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIENvbmZpZ3VyZUJhdHRsZUFjdG9yKFVuaXRWaXN1YWxBY3Rv",
    "ciBhY3RvcikKICAgICAgICB7CiAgICAgICAgICAgIGlmIChhY3RvciA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIHVp",
    "TW9kZSA9IGZhbHNlOwogICAgICAgICAgICBib3VuZFJlY3J1aXQgPSBudWxsOwogICAgICAgICAgICAvLyB0aXA6IHRhYjYt",
    "YmF0dGxlLXRva2VuLWxvY2sg4oCUIE5FVkVSIGxvYWQgTW9kdWxhclNwcml0ZUxpYnJhcnkgZm9yIGJhdHRsZSB0b2tlbnMu",
    "CiAgICAgICAgICAgIC8vIExpYnJhcnkgSWRsZS9Qb3NlIG11bHRpLWZyYW1lIGNsaXBzIG92ZXJ3cm90ZSBUYWIgNiBjbGFz",
    "cyBzbG90cyBldmVyeSB0aWNrCiAgICAgICAgICAgIC8vIChsb29rZWQgbGlrZSBjaHVyY2gvc3BsaWNlZCBjaGFyYWN0ZXIg",
    "Y3ljbGluZyBhZnRlciBSZXNvbHZlQmF0dGxlU3ByaXRlIHdhcyBzdGF0aWMpLgogICAgICAgICAgICAvLyBBdHRhY2svRGVm",
    "ZW5kIHN0aWxsIGJpbmQgZnJvbSBleGFjdC1zcHJpdGUgVGFiIDYgY29tYmF0IGFuaW1zIG9ubHkuCiAgICAgICAgICAgIGxp",
    "YnJhcnkgPSBudWxsOwogICAgICAgICAgICBib2R5U3IgPSBhY3Rvci5zcHJpdGVSZW5kZXJlcjsKICAgICAgICAgICAgLy8g",
    "U2luZ2xlLXNwcml0ZSBiYXR0bGUg4oCUIGlnbm9yZSBPdXRmaXQvSGVhZC9Qcm9wIGNoaWxkcmVuLgogICAgICAgICAgICBv",
    "dXRmaXRTciA9IG51bGw7CiAgICAgICAgICAgIGhlYWRTciA9IG51bGw7CiAgICAgICAgICAgIHByb3BTciA9IG51bGw7CiAg",
    "ICAgICAgICAgIGhvbWVCb2R5U3ByaXRlID0gYm9keVNyICE9IG51bGwgPyBib2R5U3Iuc3ByaXRlIDogbnVsbDsKICAgICAg",
    "ICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgcmVzb2x2ZSBleGFjdC1zcHJpdGUgQXR0",
    "YWNrL0RlZmVuZCBhZnRlciBhcnR3b3JrIGFzc2lnbmVkLgogICAgICAgICAgICBUcnlCaW5kQ29tYmF0QW5pbXNGcm9tU3By",
    "aXRlKGhvbWVCb2R5U3ByaXRlKTsKICAgICAgICAgICAgLy8gdGlwOiB0YWI2LWJhdHRsZS10b2tlbi1sb2NrIOKAlCBUYWIg",
    "NiBzdGF0aWMgY2xhc3Mgc3ByaXRlcyBzdGF5IG9uIGJvZHk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAg",
    "ICAgICAgICAvLyB0aXA6IHN0YWJsZS10YWI2LWJhdHRsZS1zcHJpdGVzIOKAlCBUYWIgNiBzdGF0aWMgY2xhc3Mgc3ByaXRl",
    "cyBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgICAgICAvLyB0aXA6IGJhdHRsZS1j",
    "bGFzcy1zcHJpdGUtc2xvdHMg4oCUIGNvbXBhbmlvbiB0aXAgYnVtcDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu",
    "CiAgICAgICAgICAgIC8vIHRpcDogZml4LW1hbnVhbC1mYWNpbmctYnV0dG9ucyDigJQgY2FwdHVyZSBhZnRlciBVbml0Vmlz",
    "dWFsQWN0b3IuQXBwbHlGYWNpbmdTY2FsZQogICAgICAgICAgICAvLyB0aXA6IGZpeC1zZXBhcmF0ZS1nb29kLWV2aWwtZmFj",
    "aW5nIOKAlCBjYXB0dXJlIGFmdGVyIFVuaXRWaXN1YWxBY3Rvci5BcHBseUZhY2luZ1NjYWxlCiAgICAgICAgICAgIC8vIHNv",
    "IGJyZWF0aCBib2IgLyBkZWF0aCBsZXJwIGtlZXAgaW5kZXBlbmRlbnQgZmFjaW5nIChnb29kICt4IGVhc3QgLyBldmlsIOKI",
    "knggd2VzdCkuCiAgICAgICAgICAgIENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIC8vIElkbGUgbXVsdGktZnJhbWUgT05M",
    "WSBmcm9tIGV4YWN0LXNwcml0ZSBUYWIgNiBiaW5kaW5nIOKAlCBuZXZlciBNb2R1bGFyU3ByaXRlTGlicmFyeS4KICAgICAg",
    "ICAgICAgcG9zZUNsaXAgPSBib3VuZElkbGVDbGlwICE9IG51bGwgJiYgYm91bmRJZGxlQ2xpcC5GcmFtZUNvdW50ID4gMSA/",
    "IGJvdW5kSWRsZUNsaXAgOiBudWxsOwogICAgICAgICAgICBwb3NlTXVsdGkgPSBwb3NlQ2xpcCAhPSBudWxsOwogICAgICAg",
    "ICAgICBzdGFydE9mZnNldCA9IFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwZiwgMS41Zik7CiAgICAgICAgICAgIHN0YXRl",
    "ID0gQW5pbVN0YXRlLklkbGU7CiAgICAgICAgICAgIHN0YXRlVGltZSA9IDBmOwogICAgICAgICAgICAvLyBSZS1hc3NlcnQg",
    "VGFiIDYgZGVzaWduYXRlZCBhcnR3b3JrIChsaWJyYXJ5IGN5Y2xlIHBhdGggcmVtb3ZlZCkuCiAgICAgICAgICAgIGlmICho",
    "b21lQm9keVNwcml0ZSAhPSBudWxsKQogICAgICAgICAgICAgICAgU2V0TGF5ZXJTcHJpdGUoMCwgaG9tZUJvZHlTcHJpdGUp",
    "OwogICAgICAgICAgICBlbmFibGVkID0gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAv",
    "Ly8gQXR0YWNoIEFyY2hpdGVjdCBUYWIgNiBBdHRhY2svRGVmZW5kIGZsaXBib29rcyBmb3IgdGhpcyBleGFjdCBiYXR0bGUg",
    "c3ByaXRlLgogICAgICAgIC8vLyB0aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zCiAgICAgICAgLy8vIDwvc3Vt",
    "bWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kU3ByaXRlQ29tYmF0QW5pbXMoU3ByaXRlQ29tYmF0QW5pbUJpbmRpbmcg",
    "YmluZGluZykKICAgICAgICB7CiAgICAgICAgICAgIGJvdW5kQXR0YWNrQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5k",
    "RGVmZW5kQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5kSWRsZUNsaXAgPSBudWxsOwogICAgICAgICAgICBpZiAoYmlu",
    "ZGluZyA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGJpbmRpbmcuRW5zdXJlTGlzdHMoKTsKICAgICAgICAgICAgaWYg",
    "KGJpbmRpbmcuSGFzQXR0YWNrKSBib3VuZEF0dGFja0NsaXAgPSBiaW5kaW5nLmF0dGFja0NsaXA7CiAgICAgICAgICAgIGlm",
    "IChiaW5kaW5nLkhhc0RlZmVuZCkgYm91bmREZWZlbmRDbGlwID0gYmluZGluZy5kZWZlbmRDbGlwOwogICAgICAgICAgICBp",
    "ZiAoYmluZGluZy5hbmNob3JTcHJpdGUgIT0gbnVsbCkKICAgICAgICAgICAgICAgIGhvbWVCb2R5U3ByaXRlID0gYmluZGlu",
    "Zy5hbmNob3JTcHJpdGU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBUcnlCaW5kQ29tYmF0QW5pbXNGcm9tU3By",
    "aXRlKFNwcml0ZSBzcCkKICAgICAgICB7CiAgICAgICAgICAgIGJvdW5kQXR0YWNrQ2xpcCA9IG51bGw7CiAgICAgICAgICAg",
    "IGJvdW5kRGVmZW5kQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5kSWRsZUNsaXAgPSBudWxsOwogICAgICAgICAgICBp",
    "ZiAoc3AgIT0gbnVsbCkgaG9tZUJvZHlTcHJpdGUgPSBzcDsKICAgICAgICAgICAgaWYgKHNwID09IG51bGwpIHJldHVybjsK",
    "ICAgICAgICAgICAgdHJ5CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBiaW5kaW5nID0gQmF0dGxlR29vZEV2",
    "aWxTcHJpdGVQb29sQXBwbGllci5GaW5kQ29tYmF0QW5pbUJpbmRpbmcoc3ApOwogICAgICAgICAgICAgICAgQmluZFNwcml0",
    "ZUNvbWJhdEFuaW1zKGJpbmRpbmcpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGNhdGNoIHsgLyogc29mdC1mYWlsIOKG",
    "kiBsaWJyYXJ5IC8gcHJvY2VkdXJhbCAqLyB9CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+UmUtcmVhZCBsb2Nh",
    "bFNjYWxlIGFmdGVyIFVuaXRWaXN1YWxBY3RvciByZS1hc3NlcnRzIGZhY2luZyAoYXJ0LWxlZnQgcnVsZSkuPC9zdW1tYXJ5",
    "PgogICAgICAgIHB1YmxpYyB2b2lkIFJlY2FwdHVyZUJhc2VTY2FsZSgpCiAgICAgICAgewogICAgICAgICAgICBDYXB0dXJl",
    "QmFzZSgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgUGxheShBbmltU3RhdGUgbmV4dCkKICAgICAgICB7CiAg",
    "ICAgICAgICAgIGlmIChuZXh0ID09IHN0YXRlICYmIG5leHQgPT0gQW5pbVN0YXRlLklkbGUpIHJldHVybjsKICAgICAgICAg",
    "ICAgc3RhdGUgPSBuZXh0OwogICAgICAgICAgICBzdGF0ZVRpbWUgPSAwZjsKICAgICAgICAgICAgaWYgKHByb2NlZHVyYWxS",
    "b3V0aW5lICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIFN0b3BDb3JvdXRpbmUocHJvY2VkdXJhbFJv",
    "dXRpbmUpOwogICAgICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBudWxsOwogICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHJlc3RvcmUgaWRsZS9ib2R5IHNwcml0ZSB3",
    "aGVuIEF0dGFjay9EZWZlbmQgZW5kcy4KICAgICAgICAgICAgaWYgKG5leHQgPT0gQW5pbVN0YXRlLklkbGUgJiYgaG9tZUJv",
    "ZHlTcHJpdGUgIT0gbnVsbCAmJiAhcG9zZU11bHRpKQogICAgICAgICAgICAgICAgU2V0TGF5ZXJTcHJpdGUoMCwgaG9tZUJv",
    "ZHlTcHJpdGUpOwogICAgICAgICAgICBpZiAoIUhhc011bHRpRnJhbWVGb3IobmV4dCkpCiAgICAgICAgICAgICAgICBwcm9j",
    "ZWR1cmFsUm91dGluZSA9IFN0YXJ0Q29yb3V0aW5lKFByb2NlZHVyYWxSb3V0aW5lKG5leHQpKTsKICAgICAgICB9CgogICAg",
    "ICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gSGlyZSByZXZlYWwgVkZYIG9ubHkgKHRpbnQg4oaSIHdoaXRlLCAxLjA4",
    "w5cgcG9wLCBnb2xkIGNvaW4gYnVyc3QpLgogICAgICAgIC8vLyB0aXA6IHdhcmJhbmQtaW50ZWwtdGhpZWYg4oCUIG11c3Qg",
    "Tk9UIGZyZWUtdW5sb2NrIFNjb3V0IC8gaW50ZWwgdGllcnMgKGhpcmUg4omgIFNjb3V0IDEwZykuCiAgICAgICAgLy8vIDwv",
    "c3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBQbGF5UmVjcnVpdFJldmVhbCgpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAoIWlzQWN0aXZlQW5kRW5hYmxlZCkgcmV0dXJuOwogICAgICAgICAgICAvLyB0aXA6IHdhcmJhbmQtaW50ZWwtdGhpZWYg",
    "4oCUIGhpcmUgcmV2ZWFsIGRvZXMgTk9UIGZyZWUtdW5sb2NrIFNjb3V0IC8gaW50ZWwgKGdhdGVzIG1hdGNoIGNodXJjaCku",
    "CiAgICAgICAgICAgIGlmIChwcm9jZWR1cmFsUm91dGluZSAhPSBudWxsKSBTdG9wQ29yb3V0aW5lKHByb2NlZHVyYWxSb3V0",
    "aW5lKTsKICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBTdGFydENvcm91dGluZShSZWNydWl0UmV2ZWFsUm91dGlu",
    "ZSgpKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgVXBkYXRlKCkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghYmFzZUNh",
    "cHR1cmVkKSBDYXB0dXJlQmFzZSgpOwogICAgICAgICAgICBpZiAocGxheWluZ1JldmVhbCkgcmV0dXJuOwogICAgICAgICAg",
    "ICBzdGF0ZVRpbWUgKz0gVGltZS51bnNjYWxlZERlbHRhVGltZTsKICAgICAgICAgICAgaWYgKHN0YXRlID09IEFuaW1TdGF0",
    "ZS5JZGxlKQogICAgICAgICAgICAgICAgVGlja0lkbGUoc3RhdGVUaW1lICsgc3RhcnRPZmZzZXQpOwogICAgICAgICAgICBl",
    "bHNlIGlmIChIYXNNdWx0aUZyYW1lRm9yKHN0YXRlKSkKICAgICAgICAgICAgICAgIFRpY2tDbGlwU3RhdGUoc3RhdGUsIHN0",
    "YXRlVGltZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFRpY2tJZGxlKGZsb2F0IHQpCiAgICAgICAgewogICAgICAgICAg",
    "ICBpZiAocG9zZU11bHRpKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAvLyBTaW5nbGUgU3ByaXRlIGNhdGVnb3J5",
    "IGNsaXAgb24gYm9keSBvbmx5LgogICAgICAgICAgICAgICAgQXBwbHlDbGlwRnJhbWUocG9zZUNsaXAsIHBvc2VNdWx0aSwg",
    "MCwgdCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAvLyBQ",
    "cm9jZWR1cmFsIGJyZWF0aCBib2IgMS4wIOKGlCAxLjAzCiAgICAgICAgICAgICAgICBmbG9hdCBib2IgPSAxZiArIDAuMDNm",
    "ICogTWF0aGYuU2luKHQgKiAyLjJmKTsKICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gbmV3IFZlY3Rv",
    "cjMoYmFzZVNjYWxlLngsIGJhc2VTY2FsZS55ICogYm9iLCBiYXNlU2NhbGUueik7CiAgICAgICAgICAgIH0KICAgICAgICB9",
    "CgogICAgICAgIHZvaWQgVGlja0NsaXBTdGF0ZShBbmltU3RhdGUgcywgZmxvYXQgdCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IHN0cmluZyBuYW1lID0gQ2xpcE5hbWUocyk7CiAgICAgICAgICAgIHZhciBwID0gRmluZFNwcml0ZUNsaXAobmFtZSkgPz8g",
    "cG9zZUNsaXA7CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIGFsbG93IDEt",
    "ZnJhbWUgQXR0YWNrL0RlZmVuZCBob2xkcy4KICAgICAgICAgICAgQXBwbHlDbGlwRnJhbWUocCwgcCAhPSBudWxsICYmIHAu",
    "RnJhbWVDb3VudCA+IDAsIDAsIHQpOwogICAgICAgICAgICBmbG9hdCBkdXIgPSBFc3RpbWF0ZUNsaXBEdXJhdGlvbihwKTsK",
    "ICAgICAgICAgICAgaWYgKCFJc0xvb3BpbmcocykgJiYgdCA+PSBkdXIpCiAgICAgICAgICAgICAgICBQbGF5KEFuaW1TdGF0",
    "ZS5JZGxlKTsKICAgICAgICB9CgogICAgICAgIElFbnVtZXJhdG9yIFByb2NlZHVyYWxSb3V0aW5lKEFuaW1TdGF0ZSBzKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgc3dpdGNoIChzKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBjYXNlIEFuaW1T",
    "dGF0ZS5BdHRhY2s6CiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgLy8gTHVuZ2UgdG93YXJkIG9wcG9u",
    "ZW50OiBnb29kICgrc2NhbGUueCBlYXN0KSDihpIgK1g7IGV2aWwgKOKIknNjYWxlLngpIOKGkiDiiJJYLgogICAgICAgICAg",
    "ICAgICAgICAgIC8vIHRpcDogZml4LXNlcGFyYXRlLWdvb2QtZXZpbC1mYWNpbmcKICAgICAgICAgICAgICAgICAgICBmbG9h",
    "dCBmYWNpbmcgPSBNYXRoZi5TaWduKGJhc2VTY2FsZS54KTsKICAgICAgICAgICAgICAgICAgICBpZiAoTWF0aGYuQXBwcm94",
    "aW1hdGVseShmYWNpbmcsIDBmKSkgZmFjaW5nID0gMWY7CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgbHVuZ2VkID0gdWlN",
    "b2RlID8gMThmIDogMC4zNWY7CiAgICAgICAgICAgICAgICAgICAgVmVjdG9yMyBwZWFrID0gYmFzZUxvY2FsUG9zICsgbmV3",
    "IFZlY3RvcjMoZmFjaW5nICogbHVuZ2VkLCAwZiwgMGYpOwogICAgICAgICAgICAgICAgICAgIGZsb2F0IHQgPSAwZjsKICAg",
    "ICAgICAgICAgICAgICAgICB3aGlsZSAodCA8IDAuMWYpCiAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "ICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IFZlY3RvcjMuTGVycChiYXNlTG9jYWxQb3MsIHBlYWssIHQgLyAw",
    "LjFmKTsKICAgICAgICAgICAgICAgICAgICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAg",
    "ICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgIHQgPSAwZjsK",
    "ICAgICAgICAgICAgICAgICAgICB3aGlsZSAodCA8IDAuMTJmKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBWZWN0b3IzLkxlcnAocGVhaywgYmFzZUxvY2FsUG9zLCB0",
    "IC8gMC4xMmYpOwogICAgICAgICAgICAgICAgICAgICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAgICAgICAg",
    "ICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgdHJh",
    "bnNmb3JtLmxvY2FsUG9zaXRpb24gPSBiYXNlTG9jYWxQb3M7CiAgICAgICAgICAgICAgICAgICAgUGxheShBbmltU3RhdGUu",
    "SWRsZSk7CiAgICAgICAgICAgICAgICAgICAgYnJlYWs7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBjYXNl",
    "IEFuaW1TdGF0ZS5IaXQ6CiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgRmxhc2hMYXllcnMoQ29sb3Iu",
    "d2hpdGUpOwogICAgICAgICAgICAgICAgICAgIGZsb2F0IGZhY2luZ0hpdCA9IE1hdGhmLlNpZ24oYmFzZVNjYWxlLngpOwog",
    "ICAgICAgICAgICAgICAgICAgIGlmIChNYXRoZi5BcHByb3hpbWF0ZWx5KGZhY2luZ0hpdCwgMGYpKSBmYWNpbmdIaXQgPSAx",
    "ZjsKICAgICAgICAgICAgICAgICAgICBWZWN0b3IzIGtub2NrID0gYmFzZUxvY2FsUG9zICsgbmV3IFZlY3RvcjMoZmFjaW5n",
    "SGl0ICogKHVpTW9kZSA/IC0xMGYgOiAtMC4yZiksIDBmLCAwZik7CiAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxv",
    "Y2FsUG9zaXRpb24gPSBrbm9jazsKICAgICAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbmV3IFdhaXRGb3JTZWNvbmRz",
    "KDAuMDdmKTsKICAgICAgICAgICAgICAgICAgICBSZXN0b3JlTGF5ZXJDb2xvcnMoKTsKICAgICAgICAgICAgICAgICAgICBm",
    "bG9hdCB0ID0gMGY7CiAgICAgICAgICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjEyZikKICAgICAgICAgICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gVmVjdG9yMy5MZXJwKGtub2NrLCBi",
    "YXNlTG9jYWxQb3MsIHQgLyAwLjEyZik7CiAgICAgICAgICAgICAgICAgICAgICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAg",
    "ICAgICAgICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IGJhc2VMb2NhbFBvczsKICAgICAgICAgICAgICAgICAgICBQ",
    "bGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICAgICAgICAgICAgICBicmVhazsKICAgICAgICAgICAgICAgIH0KICAgICAg",
    "ICAgICAgICAgIGNhc2UgQW5pbVN0YXRlLkRlYXRoOgogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIFNw",
    "YXduQnVyc3QobmV3IENvbG9yKDAuN2YsIDAuNzVmLCAwLjg1ZiwgMWYpLCAxMCk7CiAgICAgICAgICAgICAgICAgICAgZmxv",
    "YXQgdCA9IDBmOwogICAgICAgICAgICAgICAgICAgIFF1YXRlcm5pb24gc3RhcnQgPSB0cmFuc2Zvcm0ubG9jYWxSb3RhdGlv",
    "bjsKICAgICAgICAgICAgICAgICAgICBRdWF0ZXJuaW9uIHRpbHQgPSBRdWF0ZXJuaW9uLkV1bGVyKDBmLCAwZiwgdWlNb2Rl",
    "ID8gLTI4ZiA6IC00MGYpOwogICAgICAgICAgICAgICAgICAgIHdoaWxlICh0IDwgMC4zNWYpCiAgICAgICAgICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgICAgICAgICBmbG9hdCB1ID0gdCAvIDAuMzVmOwogICAgICAgICAgICAgICAgICAgICAg",
    "ICB0cmFuc2Zvcm0ubG9jYWxSb3RhdGlvbiA9IFF1YXRlcm5pb24uU2xlcnAoc3RhcnQsIHRpbHQsIHUpOwogICAgICAgICAg",
    "ICAgICAgICAgICAgICBTZXRMYXllcnNBbHBoYSgxZiAtIHUpOwogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0u",
    "bG9jYWxTY2FsZSA9IFZlY3RvcjMuTGVycChiYXNlU2NhbGUsIGJhc2VTY2FsZSAqIDAuODVmLCB1KTsKICAgICAgICAgICAg",
    "ICAgICAgICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51",
    "bGw7CiAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgIFNldExheWVyc0FscGhhKDBmKTsKICAgICAg",
    "ICAgICAgICAgICAgICBicmVhazsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGRlZmF1bHQ6CiAgICAgICAg",
    "ICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAgICAgICAgICAgICAgYnJlYWs7CiAgICAgICAgICAg",
    "IH0KICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBudWxsOwogICAgICAgIH0KCiAgICAgICAgSUVudW1lcmF0b3Ig",
    "UmVjcnVpdFJldmVhbFJvdXRpbmUoKQogICAgICAgIHsKICAgICAgICAgICAgcGxheWluZ1JldmVhbCA9IHRydWU7CiAgICAg",
    "ICAgICAgIFNwYXduR29sZENvaW5CdXJzdCgpOwogICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAgIENvbG9y",
    "IGZyb20gPSBVbnNjb3V0ZWRUaW50OwogICAgICAgICAgICBDb2xvciB0byA9IENvbG9yLndoaXRlOwogICAgICAgICAgICBW",
    "ZWN0b3IzIHBvcCA9IGJhc2VTY2FsZSAqIDEuMDhmOwogICAgICAgICAgICB3aGlsZSAodCA8IDAuMjhmKQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBmbG9hdCB1ID0gdCAvIDAuMjhmOwogICAgICAgICAgICAgICAgTXVsdGlwbHlMYXllclRp",
    "bnRzKENvbG9yLkxlcnAoZnJvbSwgdG8sIHUpKTsKICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gVmVj",
    "dG9yMy5MZXJwKGJhc2VTY2FsZSwgcG9wLCBNYXRoZi5TaW4odSAqIE1hdGhmLlBJKSk7CiAgICAgICAgICAgICAgICB0ICs9",
    "IFRpbWUudW5zY2FsZWREZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAg",
    "fQogICAgICAgICAgICBNdWx0aXBseUxheWVyVGludHMoQ29sb3Iud2hpdGUpOwogICAgICAgICAgICB0cmFuc2Zvcm0ubG9j",
    "YWxTY2FsZSA9IGJhc2VTY2FsZTsKICAgICAgICAgICAgcGxheWluZ1JldmVhbCA9IGZhbHNlOwogICAgICAgICAgICBwcm9j",
    "ZWR1cmFsUm91dGluZSA9IG51bGw7CiAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRlLklkbGUpOwogICAgICAgIH0KCiAgICAg",
    "ICAgdm9pZCBSZXNvbHZlQ2xpcHMoKQogICAgICAgIHsKICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNv",
    "bWJhdC1hbmltcyDigJQgcHJlZmVyIHBlci1zcHJpdGUgaWRsZSB3aGVuIGJvdW5kOyBlbHNlIGxpYnJhcnkuCiAgICAgICAg",
    "ICAgIC8vIHRpcDogdGFiNi1iYXR0bGUtdG9rZW4tbG9jayDigJQgYmF0dGxlIGFjdG9ycyBzZXQgbGlicmFyeT1udWxsOyBw",
    "ZXdzIG1heSBzdGlsbCB1c2UgbGlicmFyeSBJZGxlLgogICAgICAgICAgICBwb3NlQ2xpcCA9IGJvdW5kSWRsZUNsaXAgIT0g",
    "bnVsbCAmJiBib3VuZElkbGVDbGlwLkZyYW1lQ291bnQgPiAwCiAgICAgICAgICAgICAgICA/IGJvdW5kSWRsZUNsaXAKICAg",
    "ICAgICAgICAgICAgIDogRmluZFNwcml0ZUNsaXAoU3ByaXRlQW5pbUNsaXAuSWRsZSk7CiAgICAgICAgICAgIHBvc2VNdWx0",
    "aSA9IHBvc2VDbGlwICE9IG51bGwgJiYgcG9zZUNsaXAuRnJhbWVDb3VudCA+IDE7CiAgICAgICAgfQoKICAgICAgICBTcHJp",
    "dGVBbmltQ2xpcCBGaW5kU3ByaXRlQ2xpcChzdHJpbmcgY2xpcE5hbWUpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3Ry",
    "aW5nLklzTnVsbE9yRW1wdHkoY2xpcE5hbWUpKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qt",
    "c3ByaXRlLWNvbWJhdC1hbmltcyDigJQgZXhhY3Qtc3ByaXRlIG92ZXJyaWRlcyBiZWF0IGdsb2JhbCBsaWJyYXJ5IGNsaXBz",
    "LgogICAgICAgICAgICBpZiAoc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNsaXAuQXR0YWNrLCBTdHJpbmdD",
    "b21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKQogICAgICAgICAgICAgICAgJiYgYm91bmRBdHRhY2tDbGlwICE9IG51bGwg",
    "JiYgYm91bmRBdHRhY2tDbGlwLkZyYW1lQ291bnQgPiAwKQogICAgICAgICAgICAgICAgcmV0dXJuIGJvdW5kQXR0YWNrQ2xp",
    "cDsKICAgICAgICAgICAgaWYgKChzdHJpbmcuRXF1YWxzKGNsaXBOYW1lLCBTcHJpdGVBbmltQ2xpcC5IaXQsIFN0cmluZ0Nv",
    "bXBhcmlzb24uT3JkaW5hbElnbm9yZUNhc2UpCiAgICAgICAgICAgICAgICAgfHwgc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwg",
    "U3ByaXRlQW5pbUNsaXAuRGVmZW5kLCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKSkKICAgICAgICAgICAg",
    "ICAgICYmIGJvdW5kRGVmZW5kQ2xpcCAhPSBudWxsICYmIGJvdW5kRGVmZW5kQ2xpcC5GcmFtZUNvdW50ID4gMCkKICAgICAg",
    "ICAgICAgICAgIHJldHVybiBib3VuZERlZmVuZENsaXA7CiAgICAgICAgICAgIGlmIChzdHJpbmcuRXF1YWxzKGNsaXBOYW1l",
    "LCBTcHJpdGVBbmltQ2xpcC5JZGxlLCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKQogICAgICAgICAgICAg",
    "ICAgJiYgYm91bmRJZGxlQ2xpcCAhPSBudWxsICYmIGJvdW5kSWRsZUNsaXAuRnJhbWVDb3VudCA+IDApCiAgICAgICAgICAg",
    "ICAgICByZXR1cm4gYm91bmRJZGxlQ2xpcDsKICAgICAgICAgICAgaWYgKGxpYnJhcnkgPT0gbnVsbCkgcmV0dXJuIG51bGw7",
    "CiAgICAgICAgICAgIHZhciBmcm9tTGliID0gbGlicmFyeS5GaW5kQW5pbUNsaXAoIlNwcml0ZSIsIGNsaXBOYW1lKQogICAg",
    "ICAgICAgICAgICAgICAgICAgICAgID8/IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJQb3NlIiwgY2xpcE5hbWUpOwogICAgICAg",
    "ICAgICAvLyBEZWZlbmQgYmluZGluZ3MgYWxzbyBhbnN3ZXIgSGl0IGxvb2t1cHMgd2hlbiBsaWJyYXJ5IG9ubHkgaGFzIEhp",
    "dC4KICAgICAgICAgICAgaWYgKGZyb21MaWIgPT0gbnVsbAogICAgICAgICAgICAgICAgJiYgc3RyaW5nLkVxdWFscyhjbGlw",
    "TmFtZSwgU3ByaXRlQW5pbUNsaXAuSGl0LCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKSkKICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgZnJvbUxpYiA9IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJTcHJpdGUiLCBTcHJpdGVBbmlt",
    "Q2xpcC5EZWZlbmQpCiAgICAgICAgICAgICAgICAgICAgICAgICAgPz8gbGlicmFyeS5GaW5kQW5pbUNsaXAoIlBvc2UiLCBT",
    "cHJpdGVBbmltQ2xpcC5EZWZlbmQpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIHJldHVybiBmcm9tTGliOwogICAgICAg",
    "IH0KCiAgICAgICAgYm9vbCBIYXNNdWx0aUZyYW1lRm9yKEFuaW1TdGF0ZSBzKQogICAgICAgIHsKICAgICAgICAgICAgdmFy",
    "IHAgPSBGaW5kU3ByaXRlQ2xpcChDbGlwTmFtZShzKSk7CiAgICAgICAgICAgIC8vIFNpbmdsZS1mcmFtZSBBdHRhY2svRGVm",
    "ZW5kIHN0aWxsIGNvdW50cyDigJQgcHJvY2VkdXJhbCBsdW5nZSBvbmx5IHdoZW4gdW5ib3VuZC4KICAgICAgICAgICAgaWYg",
    "KHMgPT0gQW5pbVN0YXRlLkF0dGFjayB8fCBzID09IEFuaW1TdGF0ZS5IaXQpCiAgICAgICAgICAgICAgICByZXR1cm4gcCAh",
    "PSBudWxsICYmIHAuRnJhbWVDb3VudCA+IDA7CiAgICAgICAgICAgIHJldHVybiBwICE9IG51bGwgJiYgcC5GcmFtZUNvdW50",
    "ID4gMTsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBzdHJpbmcgQ2xpcE5hbWUoQW5pbVN0YXRlIHMpID0+IHMgc3dpdGNo",
    "CiAgICAgICAgewogICAgICAgICAgICBBbmltU3RhdGUuQXR0YWNrID0+IFNwcml0ZUFuaW1DbGlwLkF0dGFjaywKICAgICAg",
    "ICAgICAgQW5pbVN0YXRlLkhpdCA9PiBTcHJpdGVBbmltQ2xpcC5IaXQsCiAgICAgICAgICAgIEFuaW1TdGF0ZS5EZWF0aCA9",
    "PiBTcHJpdGVBbmltQ2xpcC5EZWF0aCwKICAgICAgICAgICAgXyA9PiBTcHJpdGVBbmltQ2xpcC5JZGxlCiAgICAgICAgfTsK",
    "CiAgICAgICAgc3RhdGljIGJvb2wgSXNMb29waW5nKEFuaW1TdGF0ZSBzKSA9PiBzID09IEFuaW1TdGF0ZS5JZGxlOwoKICAg",
    "ICAgICBzdGF0aWMgZmxvYXQgRXN0aW1hdGVDbGlwRHVyYXRpb24ocGFyYW1zIFNwcml0ZUFuaW1DbGlwW10gY2xpcHMpCiAg",
    "ICAgICAgewogICAgICAgICAgICBmbG9hdCBiZXN0ID0gMC4yNWY7CiAgICAgICAgICAgIGZvcmVhY2ggKHZhciBjIGluIGNs",
    "aXBzKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAoYyA9PSBudWxsIHx8IGMuRnJhbWVDb3VudCA8PSAwKSBj",
    "b250aW51ZTsKICAgICAgICAgICAgICAgIGZsb2F0IGQgPSBjLkZyYW1lQ291bnQgLyBNYXRoZi5NYXgoMC4xZiwgYy5mcmFt",
    "ZXNQZXJTZWNvbmQpOwogICAgICAgICAgICAgICAgaWYgKGQgPiBiZXN0KSBiZXN0ID0gZDsKICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICByZXR1cm4gYmVzdDsKICAgICAgICB9CgogICAgICAgIHZvaWQgQXBwbHlDbGlwRnJhbWUoU3ByaXRlQW5pbUNs",
    "aXAgY2xpcCwgYm9vbCBtdWx0aSwgaW50IGxheWVyLCBmbG9hdCB0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFtdWx0",
    "aSB8fCBjbGlwID09IG51bGwgfHwgY2xpcC5GcmFtZUNvdW50ID09IDApIHJldHVybjsKICAgICAgICAgICAgaW50IGZyYW1l",
    "ID0gTWF0aGYuRmxvb3JUb0ludCh0ICogTWF0aGYuTWF4KDAuMWYsIGNsaXAuZnJhbWVzUGVyU2Vjb25kKSk7CiAgICAgICAg",
    "ICAgIGlmIChjbGlwLmxvb3ApIGZyYW1lICU9IGNsaXAuRnJhbWVDb3VudDsKICAgICAgICAgICAgZWxzZSBmcmFtZSA9IE1h",
    "dGhmLk1pbihmcmFtZSwgY2xpcC5GcmFtZUNvdW50IC0gMSk7CiAgICAgICAgICAgIFNwcml0ZSBzcCA9IGNsaXAuRnJhbWVB",
    "dChmcmFtZSk7CiAgICAgICAgICAgIFNldExheWVyU3ByaXRlKGxheWVyLCBzcCk7CiAgICAgICAgfQoKICAgICAgICB2b2lk",
    "IFNldExheWVyU3ByaXRlKGludCBsYXllciwgU3ByaXRlIHNwKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNwID09IG51",
    "bGwpIHJldHVybjsKICAgICAgICAgICAgLy8gU3RhZ2VMYXlvdXQgYXNzaWduLW9ubHkgcGV3czogbmV2ZXIgcmUtcGFpbnQg",
    "Ym9keSBmcm9tIGxpYnJhcnkgY2xpcHMuCiAgICAgICAgICAgIGlmIChsb2NrQm9keVNwcml0ZSAmJiBsYXllciA9PSAwKSBy",
    "ZXR1cm47CiAgICAgICAgICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIEltYWdlIGltZyA9",
    "IExheWVySW1hZ2UobGF5ZXIpOwogICAgICAgICAgICAgICAgaWYgKGltZyAhPSBudWxsKSB7IGltZy5zcHJpdGUgPSBzcDsg",
    "aW1nLmVuYWJsZWQgPSB0cnVlOyB9CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICBTcHJpdGVSZW5kZXJlciBzciA9IExheWVyU3IobGF5ZXIpOwogICAgICAgICAgICAgICAgaWYgKHNyICE9",
    "IG51bGwpIHsgc3Iuc3ByaXRlID0gc3A7IHNyLmVuYWJsZWQgPSB0cnVlOyB9CiAgICAgICAgICAgIH0KICAgICAgICB9Cgog",
    "ICAgICAgIEltYWdlIExheWVySW1hZ2UoaW50IGkpID0+IGkgc3dpdGNoIHsgMCA9PiBib2R5SW1nLCAxID0+IG91dGZpdElt",
    "ZywgMiA9PiBoZWFkSW1nLCAzID0+IHByb3BJbWcsIF8gPT4gbnVsbCB9OwogICAgICAgIFNwcml0ZVJlbmRlcmVyIExheWVy",
    "U3IoaW50IGkpID0+IGkgc3dpdGNoIHsgMCA9PiBib2R5U3IsIDEgPT4gb3V0Zml0U3IsIDIgPT4gaGVhZFNyLCAzID0+IHBy",
    "b3BTciwgXyA9PiBudWxsIH07CgogICAgICAgIHZvaWQgQ2FwdHVyZUJhc2UoKQogICAgICAgIHsKICAgICAgICAgICAgYmFz",
    "ZVNjYWxlID0gdHJhbnNmb3JtLmxvY2FsU2NhbGU7CiAgICAgICAgICAgIGlmIChiYXNlU2NhbGUgPT0gVmVjdG9yMy56ZXJv",
    "KSBiYXNlU2NhbGUgPSBWZWN0b3IzLm9uZTsKICAgICAgICAgICAgYmFzZUxvY2FsUG9zID0gdHJhbnNmb3JtLmxvY2FsUG9z",
    "aXRpb247CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKQogICAgICAgICAgICAgICAgbGF5ZXJCYXNl",
    "Q29sb3JzW2ldID0gUmVhZExheWVyQ29sb3IoaSk7CiAgICAgICAgICAgIGJhc2VDYXB0dXJlZCA9IHRydWU7CiAgICAgICAg",
    "fQoKICAgICAgICBDb2xvciBSZWFkTGF5ZXJDb2xvcihpbnQgaSkKICAgICAgICB7CiAgICAgICAgICAgIGlmICh1aU1vZGUp",
    "CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBpbWcgPSBMYXllckltYWdlKGkpOwogICAgICAgICAgICAgICAg",
    "cmV0dXJuIGltZyAhPSBudWxsID8gaW1nLmNvbG9yIDogQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAg",
    "dmFyIHNyID0gTGF5ZXJTcihpKTsKICAgICAgICAgICAgcmV0dXJuIHNyICE9IG51bGwgPyBzci5jb2xvciA6IENvbG9yLndo",
    "aXRlOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBXcml0ZUxheWVyQ29sb3IoaW50IGksIENvbG9yIGMpCiAgICAgICAgewog",
    "ICAgICAgICAgICBpZiAodWlNb2RlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgaW1nID0gTGF5ZXJJbWFn",
    "ZShpKTsKICAgICAgICAgICAgICAgIGlmIChpbWcgIT0gbnVsbCkgaW1nLmNvbG9yID0gYzsKICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBzciA9IExheWVyU3IoaSk7CiAgICAgICAg",
    "ICAgICAgICBpZiAoc3IgIT0gbnVsbCkgc3IuY29sb3IgPSBjOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICB2",
    "b2lkIEFwcGx5VW5zY291dGVkVGludChib29sIGltbWVkaWF0ZSkKICAgICAgICB7CiAgICAgICAgICAgIGJvb2wgc2NvdXRl",
    "ZCA9IGJvdW5kUmVjcnVpdCA9PSBudWxsCiAgICAgICAgICAgICAgICAgICAgICAgICAgIHx8IGJvdW5kUmVjcnVpdC5pc1Nj",
    "b3V0ZWQKICAgICAgICAgICAgICAgICAgICAgICAgICAgfHwgYm91bmRSZWNydWl0LmludGVsVGllclVubG9ja2VkID49IDE7",
    "CiAgICAgICAgICAgIENvbG9yIHRpbnQgPSBzY291dGVkID8gQ29sb3Iud2hpdGUgOiBVbnNjb3V0ZWRUaW50OwogICAgICAg",
    "ICAgICBpZiAoaW1tZWRpYXRlKSBNdWx0aXBseUxheWVyVGludHModGludCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIE11",
    "bHRpcGx5TGF5ZXJUaW50cyhDb2xvciB0aW50KQogICAgICAgIHsKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0",
    "OyBpKyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIENvbG9yIGJhc2VDID0gbGF5ZXJCYXNlQ29sb3JzW2ldOwog",
    "ICAgICAgICAgICAgICAgaWYgKGJhc2VDLmEgPD0gMC4wMWYgJiYgdWlNb2RlKQogICAgICAgICAgICAgICAgewogICAgICAg",
    "ICAgICAgICAgICAgIC8vIEtlZXAgZGlzYWJsZWQgbGF5ZXJzIHVudG91Y2hlZC4KICAgICAgICAgICAgICAgICAgICB2YXIg",
    "aW1nID0gTGF5ZXJJbWFnZShpKTsKICAgICAgICAgICAgICAgICAgICBpZiAoaW1nID09IG51bGwgfHwgIWltZy5lbmFibGVk",
    "KSBjb250aW51ZTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIENvbG9yIGMgPSBiYXNlQzsKICAgICAgICAg",
    "ICAgICAgIGMuciA9IGJhc2VDLnIgKiB0aW50LnI7CiAgICAgICAgICAgICAgICBjLmcgPSBiYXNlQy5nICogdGludC5nOwog",
    "ICAgICAgICAgICAgICAgYy5iID0gYmFzZUMuYiAqIHRpbnQuYjsKICAgICAgICAgICAgICAgIFdyaXRlTGF5ZXJDb2xvcihp",
    "LCBjKTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgdm9pZCBGbGFzaExheWVycyhDb2xvciBmbGFzaCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKSBXcml0ZUxheWVyQ29sb3IoaSwgZmxhc2gp",
    "OwogICAgICAgIH0KCiAgICAgICAgdm9pZCBSZXN0b3JlTGF5ZXJDb2xvcnMoKQogICAgICAgIHsKICAgICAgICAgICAgZm9y",
    "IChpbnQgaSA9IDA7IGkgPCA0OyBpKyspIFdyaXRlTGF5ZXJDb2xvcihpLCBsYXllckJhc2VDb2xvcnNbaV0pOwogICAgICAg",
    "ICAgICBBcHBseVVuc2NvdXRlZFRpbnQoaW1tZWRpYXRlOiB0cnVlKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgU2V0TGF5",
    "ZXJzQWxwaGEoZmxvYXQgYSkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKQogICAg",
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICBDb2xvciBjID0gUmVhZExheWVyQ29sb3IoaSk7CiAgICAgICAgICAgICAgICBj",
    "LmEgPSBhICogbGF5ZXJCYXNlQ29sb3JzW2ldLmE7CiAgICAgICAgICAgICAgICBXcml0ZUxheWVyQ29sb3IoaSwgYyk7CiAg",
    "ICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIHZvaWQgU3Bhd25Hb2xkQ29pbkJ1cnN0KCkKICAgICAgICB7CiAgICAg",
    "ICAgICAgIFNwYXduQnVyc3QobmV3IENvbG9yKDFmLCAwLjg0ZiwgMC4yZiwgMWYpLCAxNCk7CiAgICAgICAgfQoKICAgICAg",
    "ICB2b2lkIFNwYXduQnVyc3QoQ29sb3IgY29sb3IsIGludCBjb3VudCkKICAgICAgICB7CiAgICAgICAgICAgIHZhciByb290",
    "ID0gbmV3IEdhbWVPYmplY3QoIkRLX0ZYX0J1cnN0Iik7CiAgICAgICAgICAgIHJvb3QudHJhbnNmb3JtLlNldFBhcmVudCh0",
    "cmFuc2Zvcm0ucGFyZW50ICE9IG51bGwgPyB0cmFuc2Zvcm0ucGFyZW50IDogdHJhbnNmb3JtLCBmYWxzZSk7CiAgICAgICAg",
    "ICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBydCA9IHJvb3QuQWRkQ29tcG9uZW50",
    "PFJlY3RUcmFuc2Zvcm0+KCk7CiAgICAgICAgICAgICAgICB2YXIgc2VsZlJ0ID0gdHJhbnNmb3JtIGFzIFJlY3RUcmFuc2Zv",
    "cm07CiAgICAgICAgICAgICAgICBpZiAoc2VsZlJ0ICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICAgICAgcnQuYW5jaG9yTWluID0gc2VsZlJ0LmFuY2hvck1pbjsKICAgICAgICAgICAgICAgICAgICBydC5hbmNob3JNYXgg",
    "PSBzZWxmUnQuYW5jaG9yTWF4OwogICAgICAgICAgICAgICAgICAgIHJ0LnBpdm90ID0gc2VsZlJ0LnBpdm90OwogICAgICAg",
    "ICAgICAgICAgICAgIHJ0LmFuY2hvcmVkUG9zaXRpb24gPSBzZWxmUnQuYW5jaG9yZWRQb3NpdGlvbjsKICAgICAgICAgICAg",
    "ICAgICAgICBydC5zaXplRGVsdGEgPSBzZWxmUnQuc2l6ZURlbHRhOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICB9",
    "CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcm9vdC50cmFuc2Zvcm0ucG9zaXRpb24g",
    "PSB0cmFuc2Zvcm0ucG9zaXRpb247CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgY291",
    "bnQ7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGdvID0gbmV3IEdhbWVPYmplY3QoInAiLCB0eXBl",
    "b2YoUmVjdFRyYW5zZm9ybSkpOwogICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLlNldFBhcmVudChyb290LnRyYW5zZm9y",
    "bSwgZmFsc2UpOwogICAgICAgICAgICAgICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICB2YXIgaW1nID0gZ28uQWRkQ29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICAgICAgICAgIGltZy5jb2xvciA9",
    "IGNvbG9yOwogICAgICAgICAgICAgICAgICAgIGltZy5yYXljYXN0VGFyZ2V0ID0gZmFsc2U7CiAgICAgICAgICAgICAgICAg",
    "ICAgdmFyIHJ0ID0gZ28uR2V0Q29tcG9uZW50PFJlY3RUcmFuc2Zvcm0+KCk7CiAgICAgICAgICAgICAgICAgICAgcnQuc2l6",
    "ZURlbHRhID0gbmV3IFZlY3RvcjIoNmYsIDZmKTsKICAgICAgICAgICAgICAgICAgICBydC5hbmNob3JlZFBvc2l0aW9uID0g",
    "VmVjdG9yMi56ZXJvOwogICAgICAgICAgICAgICAgICAgIFN0YXJ0Q29yb3V0aW5lKEJ1cnN0UGFydGljbGVVSShydCwgVW5p",
    "dHlFbmdpbmUuUmFuZG9tLmluc2lkZVVuaXRDaXJjbGUubm9ybWFsaXplZCAqIFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgy",
    "NGYsIDcwZikpKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgICAgICB2YXIgc3IgPSBnby5BZGRDb21wb25lbnQ8U3ByaXRlUmVuZGVyZXI+KCk7CiAgICAgICAgICAg",
    "ICAgICAgICAgc3IuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAgICAgICAgICBzci5zcHJpdGUgPSBTb2Z0UXVhZCgpOwog",
    "ICAgICAgICAgICAgICAgICAgIHNyLnNvcnRpbmdPcmRlciA9IDIwMDsKICAgICAgICAgICAgICAgICAgICBnby50cmFuc2Zv",
    "cm0ubG9jYWxTY2FsZSA9IFZlY3RvcjMub25lICogMC4xMmY7CiAgICAgICAgICAgICAgICAgICAgU3RhcnRDb3JvdXRpbmUo",
    "QnVyc3RQYXJ0aWNsZVdvcmxkKGdvLnRyYW5zZm9ybSwgVW5pdHlFbmdpbmUuUmFuZG9tLmluc2lkZVVuaXRDaXJjbGUubm9y",
    "bWFsaXplZCAqIFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwLjRmLCAxLjJmKSkpOwogICAgICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICB9CiAgICAgICAgICAgIERlc3Ryb3kocm9vdCwgMC44NWYpOwogICAgICAgIH0KCiAgICAgICAgSUVudW1lcmF0",
    "b3IgQnVyc3RQYXJ0aWNsZVVJKFJlY3RUcmFuc2Zvcm0gcnQsIFZlY3RvcjIgdmVsKQogICAgICAgIHsKICAgICAgICAgICAg",
    "ZmxvYXQgdCA9IDBmOwogICAgICAgICAgICB2YXIgaW1nID0gcnQuR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAg",
    "ICB3aGlsZSAodCA8IDAuNTVmICYmIHJ0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJ0LmFuY2hv",
    "cmVkUG9zaXRpb24gKz0gdmVsICogVGltZS51bnNjYWxlZERlbHRhVGltZTsKICAgICAgICAgICAgICAgIHZlbCAqPSAwLjky",
    "ZjsKICAgICAgICAgICAgICAgIGlmIChpbWcgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAg",
    "ICB2YXIgYyA9IGltZy5jb2xvcjsKICAgICAgICAgICAgICAgICAgICBjLmEgPSAxZiAtIHQgLyAwLjU1ZjsKICAgICAgICAg",
    "ICAgICAgICAgICBpbWcuY29sb3IgPSBjOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgdCArPSBUaW1lLnVu",
    "c2NhbGVkRGVsdGFUaW1lOwogICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIH0KICAgICAg",
    "ICB9CgogICAgICAgIElFbnVtZXJhdG9yIEJ1cnN0UGFydGljbGVXb3JsZChUcmFuc2Zvcm0gdHIsIFZlY3RvcjIgdmVsKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICB2YXIgc3IgPSB0ci5HZXRDb21wb25lbnQ8",
    "U3ByaXRlUmVuZGVyZXI+KCk7CiAgICAgICAgICAgIFZlY3RvcjMgdiA9IG5ldyBWZWN0b3IzKHZlbC54LCB2ZWwueSwgMGYp",
    "OwogICAgICAgICAgICB3aGlsZSAodCA8IDAuNTVmICYmIHRyICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIHRyLnBvc2l0aW9uICs9IHYgKiBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgIHYgKj0gMC45MmY7CiAgICAg",
    "ICAgICAgICAgICBpZiAoc3IgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgYyA9",
    "IHNyLmNvbG9yOwogICAgICAgICAgICAgICAgICAgIGMuYSA9IDFmIC0gdCAvIDAuNTVmOwogICAgICAgICAgICAgICAgICAg",
    "IHNyLmNvbG9yID0gYzsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAg",
    "ICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGlj",
    "IFNwcml0ZSBzX3F1YWQ7CiAgICAgICAgc3RhdGljIFNwcml0ZSBTb2Z0UXVhZCgpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAoc19xdWFkICE9IG51bGwpIHJldHVybiBzX3F1YWQ7CiAgICAgICAgICAgIHZhciB0ZXggPSBuZXcgVGV4dHVyZTJEKDgs",
    "IDgsIFRleHR1cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSk7CiAgICAgICAgICAgIHZhciBwaXhlbHMgPSBuZXcgQ29sb3JbNjRd",
    "OwogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IDY0OyBpKyspIHBpeGVsc1tpXSA9IENvbG9yLndoaXRlOwogICAg",
    "ICAgICAgICB0ZXguU2V0UGl4ZWxzKHBpeGVscyk7CiAgICAgICAgICAgIHRleC5BcHBseSgpOwogICAgICAgICAgICBzX3F1",
    "YWQgPSBTcHJpdGUuQ3JlYXRlKHRleCwgbmV3IFJlY3QoMCwgMCwgOCwgOCksIG5ldyBWZWN0b3IyKDAuNWYsIDAuNWYpLCA4",
    "Zik7CiAgICAgICAgICAgIHJldHVybiBzX3F1YWQ7CiAgICAgICAgfQogICAgfQoKfQoKI2lmIFVOSVRZX0VESVRPUgovLy8g",
    "PHN1bW1hcnk+Ci8vLyB0aXA6IGZvcmNlLWNodXJjaC1lbnRlci1oYXJkd3JpdGUg4oCUIFRpcEVzY2FwZSBUaXBMYWRkZXIg",
    "LyBRdWlldCBSZW1hcCBzeW5jIGNvbXBhbmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAgICAgLy8v",
    "IHRpcDogZm9yY2Utc3luYy10aXAtbGF0Y2gg4oCUIFRpcExhZGRlciBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLy8gdGlwOiBmaXgtY2h1cmNoLWVudGVyLXJlbWFwLXJlbG9hZCDigJQgZG9tYWluLXJlbG9hZCBRdWll",
    "dCBSZW1hcCBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLy8gdGlwOiBmaXgtY2h1cmNoLXN0",
    "YWdlbGF5b3V0LXJlbWFwIOKAlCBRdWlldCBSZW1hcCBXYWl0R2F0ZSBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLy8gdGlwOiBmb3JjZS1lbnN1cmUtd2FpdGdhdGUtcXVpZXQg4oCUIFBhcGVyRG9sbCBUaXBFc2NhcGUg",
    "T25Mb2FkIERJU0FCTEVEIChGb3JjZU92ZXJ3cml0ZSBGSVJTVCBvbiBTeW5jKS4KLy8vIFByaW9yIE9uTG9hZCBkZWxheUNh",
    "bGwgRXNjYXBlTm93IC8gcmF3QG1haW4gV3JpdGVBbGxUZXh0ICsgUmVmcmVzaCBjYXVzZWQgY29tcGlsZSB0aHJhc2gKLy8v",
    "IGFmdGVyICM5NCBlbXB0aWVkIEVkaXRvciBUaXBFc2NhcGUgT25Mb2FkLiBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hl",
    "ZC4gTWVudSBGb3JjZSBTeW5jIG9ubHkuCi8vLyA8L3N1bW1hcnk+CnN0YXRpYyBjbGFzcyBEZW1vbktuaWdodFBhcGVyRG9s",
    "bFRpcEVzY2FwZUhvb2sKewogICAgW1VuaXR5RWRpdG9yLkluaXRpYWxpemVPbkxvYWRNZXRob2RdCiAgICBzdGF0aWMgdm9p",
    "ZCBIb29rKCkKICAgIHsKICAgICAgICAvLyBJbnRlbnRpb25hbGx5IGVtcHR5IOKAlCB0aXAgZml4LWVudGVyLWNodXJjaC1m",
    "dWxsLWhvc3RzLgogICAgICAgIC8vIEtlZXAgbWV0aG9kICsgYXR0cmlidXRlIHNvIHN0YWxlIGNvbXBpbGVkIGhvc3RzIHN0",
    "aWxsIGJpbmQ7IGJvZHkgbXVzdCBuZXZlciB3cml0ZSAuY3MvLm1ldGEvLmFzc2V0LgogICAgICAgIC8vIE5FVkVSIEVzY2Fw",
    "ZU5vdyAvIERvd25sb2FkU3RyaW5nIC8gV3JpdGVBbGxUZXh0IC8gQXNzZXREYXRhYmFzZS5SZWZyZXNoIGZyb20gT25Mb2Fk",
    "IC8gZGVsYXlDYWxsLgogICAgICAgIFVuaXR5RW5naW5lLkRlYnVnLkxvZygKICAgICAgICAgICAgIltEZW1vbktuaWdodF0g",
    "UGFwZXJEb2xsIFRpcEVzY2FwZSBPbkxvYWQgRElTQUJMRUQgKHRpcCBmaXgtZW50ZXItY2h1cmNoLWZ1bGwtaG9zdHMpLiAi",
    "CiAgICAgICAgICAgICsgIlVzZSBGb3JjZSBTeW5jIC8gVGlwIEVzY2FwZSAvIERpYWdub3NlIG9ubHkuIik7CiAgICB9Cn0K",
    "I2VuZGlmCg=="
    ) -join ""
    $bytes = [Convert]::FromBase64String($b64)
    if ($bytes.Length -lt 40000) { throw "Embedded PaperDollSeatView.cs is too short" }
    $body = [System.Text.Encoding]::UTF8.GetString($bytes)
    if ($body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0) {
        throw "Embedded PaperDollSeatView.cs is missing the GetEntityId fix"
    }
    return $body
}

function Write-EmbeddedPaperDoll([string]$Root) {
    $dest = Join-Path $Root "Assets\Scripts\UI\PaperDollSeatView.cs"
    $dir = Split-Path $dest -Parent
    if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
    $body = Get-EmbeddedPaperDoll
    Write-DiskText $dest $body
    $written = Read-DiskText $dest
    $head = $written.Split("`n")[0].Trim()
    if ($written.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $written.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $head.IndexOf("victory-card-text", [StringComparison]::Ordinal) -lt 0) {
        throw "PaperDollSeatView.cs write did not stick. Disk starts: $head"
    }
    Write-Host "PaperDollSeatView.cs replaced from embedded main file."
    Write-Host ("PaperDollSeatView.cs on disk starts: " + $head)
}

$root = Resolve-ProjectRoot $ProjectRoot
Write-EmbeddedPaperDoll $root
$dupMenu = Join-Path $root "Assets\Editor\DemonKnightForceWriteTipActors.cs"
if (Test-Path $dupMenu) {
    Remove-Item $dupMenu -Force
    Write-Host "Removed duplicate menu host DemonKnightForceWriteTipActors.cs"
}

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
            try { $body = Download-Text $rel $Ref; break }
            catch { $last = $_; Start-Sleep -Seconds (2 * ($i + 1)) }
        }
        if (-not $body) { throw $last }
        try { Assert-Body $rel $body }
        catch {
            Write-Host "RETRY $rel from commit $MainSha because the first body failed: $($_.Exception.Message)"
            try {
                $body = Download-Text $rel $MainSha
                Assert-Body $rel $body
            }
            catch {
                Write-Host "RETRY $rel via GitHub contents API at $MainSha because commit raw failed: $($_.Exception.Message)"
                try {
                    $body = Download-Api $rel $MainSha
                    Assert-Body $rel $body
                }
                catch {
                    if ($Ref -eq $FallbackRef) { throw }
                    Write-Host "RETRY $rel from $FallbackRef because $MainSha failed: $($_.Exception.Message)"
                    $body = Download-Text $rel $FallbackRef
                    Assert-Body $rel $body
                }
            }
        }
        $dest = Join-Path $root ($rel -replace "/", [IO.Path]::DirectorySeparatorChar)
        $dir = Split-Path $dest -Parent
        if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Path $dir | Out-Null }
        Write-DiskText $dest $body
        if ($rel.EndsWith("PaperDollSeatView.cs")) {
            $written = Read-DiskText $dest
            Assert-Body "PaperDollSeatView.cs" $written
            Write-Host ("PaperDollSeatView.cs on disk starts: " + ($written.Split("`n")[0].Trim()))
        }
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

$arch = Join-Path $root "Assets\Editor\ArthurianArtArchitectWindow.cs"
if (-not (Test-Path $arch)) { throw "ArthurianArtArchitectWindow.cs missing after recovery" }
$archBody = Read-DiskText $arch
Assert-Body "ArthurianArtArchitectWindow.cs" $archBody
if ($archBody.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) {
    throw "ArthurianArtArchitectWindow.cs on disk is missing GetEntityId"
}
Write-Host ("ArthurianArtArchitectWindow.cs on disk starts: " + ($archBody.Split("`n")[0].Trim()))

$gl = Join-Path $root "Assets\Scripts\Systems\GameLoopManager.cs"
if (-not (Test-Path $gl)) { throw "GameLoopManager.cs missing after recovery" }
$glBody = Read-DiskText $gl
Assert-Body "GameLoopManager.cs" $glBody

Write-EmbeddedPaperDoll $root
$paper = Join-Path $root "Assets\Scripts\UI\PaperDollSeatView.cs"
if (-not (Test-Path $paper)) { throw "PaperDollSeatView.cs missing after recovery" }
$paperBody = Read-DiskText $paper
try { Assert-Body "PaperDollSeatView.cs" $paperBody }
catch {
    $head = ""
    if ($paperBody) { $head = $paperBody.Split("`n")[0].Trim() }
    throw "PaperDollSeatView.cs disk check failed. Disk starts: $head. $($_.Exception.Message)"
}

Write-Host ""
Write-Host "Wrote $ok / $($Paths.Count) tip files."
if ($fail.Count -gt 0) {
    Write-Host "Failures:"
    $fail | ForEach-Object { Write-Host "  $_" }
    exit 1
}
Write-Host "GameLoopManager.cs has unlockedDraftCap and the other draft-cap members."
Write-Host "PaperDollSeatView.cs declares boundRecruit, still has Bound, and does not lock seats by draft cap."
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read victory-card-text."
exit 0
