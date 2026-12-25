# Recover DemonKnight tip battle-visualizer-cs0136 with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip files directly.
param(
    [string]$ProjectRoot = "",
    [string]$Ref = "317ad258a9de4a473f644134b9ae8becb3d24da2"
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 34"
$TipId = "battle-visualizer-cs0136"
$FallbackRef = "cursor/battle-visualizer-cs0136-6952"
$MainSha = "317ad258a9de4a473f644134b9ae8becb3d24da2"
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
            "TryBlockPausedTownAction","draft-cap-land","draft-cap-seat","draft-cap-hire","church-hud-dock","church-select-dock","march-sprite-highlight","sprite-hug-highlight","hud-horizontal","hud-purse-legends","legends-panel","church-alliances-dice","bribe-plus-2g","CurrentBribeBaseFee","no-gold-on-wipe","ComputeLossGoldTotal","ReclaimEarlyStartBonusIfWaveLost","no-gold-bribe-plus-2g","no-gold-bribe-plus-2g-clean-orange","knights-valor","get-hit-slot","peasant-hit-victory","victory-two-cards","victory-battle-layout","panel-cutoff-slowdown","unity-slow-open","safe-mode-ignore","battle-visualizer-cs0136","fight-background-video","pew-bookmark","victory-card-text","battle-video-display","fast-force-delete","SettleExperiencedWaveRivalries","EnsureBattleEngineReady")) {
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
        if ($Body.IndexOf("church-hud-dock") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("PaidBribeFee") -lt 0 -or $Body.IndexOf("BribeSurchargeGold") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("FindGetHitSlot") -lt 0 -or $Body.IndexOf("SettleExperiencedWaveRivalries") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("KNIGHT'S VALOR") -lt 0 -or $Body.IndexOf("class BookmarkPewBadge") -lt 0 -or $Body.IndexOf("isBookmarked") -lt 0 -or $Body.IndexOf("class UnitInfoDock") -lt 0 -or $Body.IndexOf("class ChurchStarGlyphs") -lt 0 -or $Body.IndexOf("FaceIsInstalled") -lt 0) {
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
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "battle-visualizer-cs0136"') -lt 0) {
        throw "PackageVersion is not battle-visualizer-cs0136"
    }
    if ($Rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs") -and ($Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("HasAssignedPackageId") -lt 0 -or $Body.IndexOf("SafeModeArthurianRestore OnLoad skip") -lt 0)) {
        throw "DemonKnightSafeModeCs0260Escape.cs missing unity-slow-open OnLoad skip"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs")) {
        $missing = @()
        if ($Body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0) { $missing += "SpriteIdentityKey" }
        if ($Body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) { $missing += "GetEntityId" }
        if ($Body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("fight-background-video", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("pew-bookmark", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-video-display", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("victory-card-text", [StringComparison]::Ordinal) -lt 0) { $missing += "safe-mode-ignore" }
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
        if ($Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VALOR") -lt 0) { throw "PaperDollSeatView.cs missing get-hit-slot pew label" }
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs")) {
        if ($Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
            throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
        }
        if ($Body.IndexOf("IsWarbandFull") -lt 0 -or $Body.IndexOf("IsRecruitLocked") -ge 0) {
            throw "SomersetChurchUI.cs still locks seats or lost the hire cap"
        }
        if ($Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("Knight's Valor") -lt 0 -or $Body.IndexOf("ToggleSelectedBookmark") -lt 0 -or $Body.IndexOf("ShowNegotiateOverlay") -lt 0 -or $Body.IndexOf("EnsureHudGoldLabel") -lt 0 -or $Body.IndexOf("EnsureLegendsHudButton") -lt 0 -or $Body.IndexOf("EnsureRuntimeLegendCodexPanel") -lt 0 -or $Body.IndexOf("ApplyReadableHudText") -lt 0 -or $Body.IndexOf("SelectChurchUnit") -lt 0 -or $Body.IndexOf("DeselectChurchUnit") -lt 0 -or $Body.IndexOf("RelayoutChurchSeatsAfterDock") -lt 0 -or $Body.IndexOf("EnsureRuntimeTavernDicePanel") -lt 0 -or $Body.IndexOf("ApplyUnitInfoDockLayout") -lt 0 -or $Body.IndexOf("Horde Arrives") -lt 0 -or $Body.IndexOf("AllianceColorKey") -lt 0 -or $Body.IndexOf("#C78547") -lt 0 -or $Body.IndexOf('"Legends"') -lt 0) {
            throw "SomersetChurchUI.cs missing get-hit-slot HUD / select / dock markers"
        }
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("EnsureUnitInfoDockBuilt") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("Unit Info: Left  [on]") -lt 0 -or $Body.IndexOf("UnitInfoDock.Bottom") -ge 0)) {
        throw "MainMenuUI.cs missing Left/Right unit info dock"
    }
    if ($Rel.EndsWith("AutoBattlerEngine.cs") -and ($Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("ComputeLossGoldTotal") -lt 0 -or $Body.IndexOf("ReclaimEarlyStartBonusIfWaveLost") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("TriggerHitVisual") -lt 0 -or $Body.IndexOf("TriggerWaveVictoryScreen") -lt 0)) {
        throw "AutoBattlerEngine.cs missing EnsureExists / victory-two-cards"
    }
    if ($Rel.EndsWith("TownSplitUIController.cs") -and ($Body.IndexOf("BindRuntimeDicePanel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0)) {
        throw "TownSplitUIController.cs missing BindRuntimeDicePanel / dice ante / no-gold-bribe-plus-2g markers"
    }
    if ($Rel.EndsWith("TavernDiceMinigame.cs") -and ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0 -or $Body.IndexOf("CurrentAnteGold") -lt 0)) {
        throw "TavernDiceMinigame.cs missing church-alliances-dice ante markers"
    }
    if ($Rel.EndsWith("LegendCodexUI.cs") -and ($Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("RewireLegendsToggleButton") -lt 0 -or $Body.IndexOf("class LegendCodexUI") -lt 0)) {
        throw "LegendCodexUI.cs missing legends-panel toggle markers"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and ($Body.IndexOf("victoryRewardPicked") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("No gold this wave") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0 -or $Body.IndexOf("KeepVictoryCanvasAlive") -lt 0 -or $Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("FitCardHelpScroll") -lt 0)) {
        throw "MerlinResurrectionManager.cs missing victoryRewardPicked / victory-two-cards"
    }
    if ($Rel.EndsWith("DemonKnightCompatApi.cs") -and ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("WaveLossGold = 0") -lt 0)) {
        throw "DemonKnightCompatApi.cs missing no-gold-bribe-plus-2g WaveLossGold 0"
    }
    if ($Rel.EndsWith("WarbandAutosave.cs") -and ($Body.IndexOf("unlockedDraftCap") -lt 0 -or $Body.IndexOf("resolvedRivalUnitIds") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0)) {
        throw "WarbandAutosave.cs missing unlockedDraftCap / resolvedRivalUnitIds / earnedPartyRespect"
    }
    if ($Rel.EndsWith("BattlefieldVisualizer.cs") -and ($Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("PlayHitFlash") -lt 0 -or $Body.IndexOf("ResolveActor") -lt 0 -or $Body.IndexOf("videoNativeW") -lt 0)) {
        throw "BattlefieldVisualizer.cs missing peasant Get Hit actor resolve"
    }
    if ($Rel.EndsWith("UnitVisualActor.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("CombatPresentationSlots.GetHit") -lt 0)) {
        throw "UnitVisualActor.cs missing Get Hit playback"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("battle Block") -lt 0 -or $Body.IndexOf("Combat Timeline") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Get Hit Tab 7 slot"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("DeferredPromoteId") -lt 0 -or $Body.IndexOf("GetEntityId") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing GetEntityId CS0619 fix"
    }
}


function Get-EmbeddedPaperDoll {
    $b64 = @(
    "Ly8gdGlwOiBmYXN0LWZvcmNlLWRlbGV0ZSDigJQgRm9yY2UgRGVsZXRlIGFuZCBEaWFnbm9zZSBk",
    "b3dubG9hZCBlYWNoIHNjcmlwdCBvbmNlIGZyb20gdGhlIGN1cnJlbnQgbWFpbiBTSEEsIHdpdGgg",
    "YSBzaG9ydCB0aW1lb3V0OyBEaWFnbm9zZSByZXBvcnRzIGZpcnN0IGFuZCBkb3dubG9hZHMgb25s",
    "eSB3aGVuIGRpc2sgaXMgc3RhbGU7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0",
    "aXA6IHZpY3RvcnktY2FyZC10ZXh0IOKAlCB2aWN0b3J5IHJld2FyZCBjYXJkcyB1c2UgcmVhZGFi",
    "bGUgd3JhcHBlZCBjb3B5OyBsb25nIHRleHQgc2Nyb2xscyBpbnNpZGUgdGhlIGNhcmQ7IEVuZCBS",
    "dW4gYW5kIE5leHQgTmlnaHQgc3RheSBjbGVhcjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNo",
    "ZWQuCi8vIHRpcDogc2FmZS1tb2RlLWlnbm9yZSDigJQgVW5pdHkgNi41IEdldEluc3RhbmNlSUQg",
    "Q1MwNjE5IHVzZXMgR2V0RW50aXR5SWQ7IHBldyBvdXRsaW5lIGNhY2hlIGFuZCBBcmNoaXRlY3Qg",
    "U29mdFByb21vdGUga2VlcCB0aGUgc2FtZSBpZGVudGl0eTsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCi8vIHRpcDogdW5pdHktc2xvdy1vcGVuIOKAlCBTYWZlTW9kZSBPbkxvYWQgbm8g",
    "bG9uZ2VyIHJlLWRvd25sb2FkcyBFZGl0b3IgaG9zdHMgb24gYSBoZWFsdGh5IGxhdGVyIHBhY2th",
    "Z2U7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHBhbmVsLWN1dG9mZi1z",
    "bG93ZG93biDigJQgdW5pdCBwYW5lbHMgYW5kIG5ld3Mgc2Nyb2xsIGZ1bGx5OyBjaHVyY2ggZXh0",
    "cmFzIGxpc3QgaXMgbm90IHJlYnVpbHQgZXZlcnkgZnJhbWU7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLyB0aXA6IHZpY3RvcnktYmF0dGxlLWxheW91dCDigJQgc21hbGxlciB2aWN0",
    "b3J5IGJ1dHRvbnMgYW5kIGNhcmRzLCBzY3JvbGxpbmcgaW5mbyBwYW5lbHMsIGV4dHJhIHdhcmJh",
    "bmQgcGV3IGxpc3QsIHNtYWxsZXIgYmF0dGxlIHNjZW5lIGFuZCB1bml0cywgSFAgYmFycyBhYm92",
    "ZSBoZWFkcywgbmFtZXMgb24gaG92ZXI7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgov",
    "LyB0aXA6IHZpY3RvcnktdHdvLWNhcmRzIOKAlCBlYWNoIHdhdmUgdmljdG9yeSBzaG93cyB0d28g",
    "ZGlzdGluY3QgY2FyZHMsIFJORy1zaHVmZmxlZCBmcm9tIHRoZSBmdWxsIDEyLXR5cGUgcmV3YXJk",
    "IHBvb2w7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHBlYXNhbnQtaGl0",
    "LXZpY3Rvcnkg4oCUIGVuZW15IGhpdHMgb24gcGVhc2FudHMgcGxheSBUYWIgNyBHZXQgSGl0OyB3",
    "b24gd2F2ZXMgc2hvdyB0aGUgdmljdG9yeSBzY3JlZW47IGV4cGVyaWVuY2VkIHN1cnZpdm9ycyBj",
    "bGVhciBzZXR0bGVkIHJpdmFscmllczsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8v",
    "IHRpcDogZ2V0LWhpdC1zbG90IOKAlCBpbmNvbWluZyBoaXRzIHBsYXkgVGFiIDcgR2V0IEhpdDsg",
    "ZGljZSBCbG9jayBwbGF5cyBEZWZlbmQ7IGVtcHR5IEdldCBIaXQgZmFsbHMgYmFjayB0byBEZWZl",
    "bmQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGtuaWdodHMtdmFsb3Ig",
    "4oCUIHBsYXllci1mYWNpbmcgRnVsbCBSZXBvcnQgaGlyZSBib251cyBpcyBLbmlnaHQncyBWYWxv",
    "cjsgZWZmZWN0IHVuY2hhbmdlZDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRp",
    "cDogbm8tZ29sZC1icmliZS1wbHVzLTJnLWNsZWFuLW9yYW5nZSDigJQgbm8gZ29sZCBvbiB3aXBl",
    "LCBQYXkgQnJpYmUgKzJnLCBhbmQgYSBjbGVhbmVyIGRlYXItZnJpZW5kIG9yYW5nZSByaW07IFNv",
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IG5vLWdvbGQtYnJpYmUtcGx1cy0y",
    "ZyDigJQgbG9zdCBvciB3aXBlZCB3YXZlcyBwYXkgbm8gZ29sZDsgUGF5IEJyaWJlIHN0aWxsIGNo",
    "YXJnZXMgZGlzY291bnRlZCBCcmliZUZlZSBwbHVzIDJnOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu",
    "dG91Y2hlZC4KLy8gdGlwOiBicmliZS1wbHVzLTJnIOKAlCBQYXkgQnJpYmUgY2hhcmdlcyBkaXNj",
    "b3VudGVkIEJyaWJlRmVlIHBsdXMgMmcgZXh0cmE7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3Vj",
    "aGVkLgovLyB0aXA6IG5vLWdvbGQtb24td2lwZSDigJQgcGV3cyBzdGF5IHB1dDsgbG9zdCB3YXZl",
    "cyBwYXkgbm8gZ29sZDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogY2xl",
    "YW4tb3JhbmdlLWhpZ2hsaWdodCDigJQgZGVhci1mcmllbmQgb3JhbmdlIGlzIGEgY2xlYW5lciBz",
    "cHJpdGUgcmltLCBub3QgYSBmaWxsZWQgYm94OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hl",
    "ZC4KLy8gdGlwOiBjaHVyY2gtYWxsaWFuY2VzLWRpY2Ug4oCUIHN1YnRsZXIgcHVycGxlL29yYW5n",
    "ZSBzcHJpdGUgcmltczsgcXVpY2tlciBvbmUtdGhpZWYgcmVkIGZsYXNoOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBsZWdlbmRzLXBhbmVsIOKAlCBwZXdzIHN0YXkgcHV0",
    "IHdoaWxlIEhVRCBMZWdlbmRzIG9wZW5zIHRoZSBwYW5lbDsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCi8vIHRpcDogaHVkLXB1cnNlLWxlZ2VuZHMg4oCUIHBld3Mgc3RheSBwdXQgd2hp",
    "bGUgUm95YWwgR29sZCBhbmQgTGVnZW5kcyByZXR1cm4gdG8gdGhlIEhVRDsgU29mdFByb21vdGUg",
    "UGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogaHVkLWhvcml6b250YWwg4oCUIHBld3Mgc3RheSBw",
    "dXQgd2hpbGUgdGhlIGNodXJjaCBIVUQgc3RyZXRjaGVzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu",
    "dG91Y2hlZC4KLy8gdGlwOiBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgcHVycGxlL29yYW5nZSBt",
    "YXJrcyBmb2xsb3cgYm9keSBzcHJpdGUgYWxwaGEsIG5vdCB0aGUgcGV3IHJlY3RhbmdsZTsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogbWFyY2gtc3ByaXRlLWhpZ2hsaWdo",
    "dCDigJQgcHVycGxlIHJpdmFscnkgYW5kIG9yYW5nZSBmcmllbmQgbWFya3MgYXJlIHNwcml0ZSBv",
    "dXRsaW5lcywgbm90IGZpbGxlZCBib3hlczsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu",
    "Ci8vIHRpcDogY2h1cmNoLXNlbGVjdC1kb2NrIOKAlCBMTUIgc2VsZWN0cywgUk1CIGRlc2VsZWN0",
    "czsgc2VhdCBpbmRleCBzdXJ2aXZlcyBkb2NrIHJlZmxvdzsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCi8vIHRpcDogY2h1cmNoLWh1ZC1kb2NrIOKAlCBza2lwIFBld1NlYXRIb3Zlckhp",
    "Z2hsaWdodCBzaWJsaW5nIGNoYW5nZXMgd2hpbGUgdGhlIHNlYXQgaXMgZGlzYWJsaW5nOyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAtaGlyZSDigJQgcGV3",
    "cyBzdGF5IGFjY2Vzc2libGU7IHdhcmJhbmQgaGlyZSBjYXAgc3RhcnRzIGF0IDEwOyBTb2Z0UHJv",
    "bW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAtc2VhdCDigJQgUGFwZXJE",
    "b2xsU2VhdFZpZXcgZGVjbGFyZXMgYm91bmRSZWNydWl0IGZvciBsb2NrIGNocm9tZTsgQm91bmQg",
    "c3RheXM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGRyYWZ0LWNhcC1s",
    "YW5kIOKAlCBGb3JjZSBTeW5jIEhhcmRSZXN0b3JlcyBHYW1lTG9vcCBkcmFmdC1jYXAgZmllbGRz",
    "IHdpdGggY2FsbGVyczsgUGFwZXJEb2xsIGxvY2sgdXNlcyBib3VuZFJlY3J1aXQ7IFNvZnRQcm9t",
    "b3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGRyYWZ0LWNhcC1yZXdhcmRzIOKAlCBkcmFm",
    "dCBjYXAgMTAvNDgsIFVuaXRzIG4vY2FwIEhVRCwgcG9zdC13YXZlIHZpY3RvcnkgcmV3YXJkczsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogdmljdG9yeS1mb3VyLXBhbmVs",
    "cyDigJQgZ29sZCBsZWRnZXIgaXMgYSBmb3VydGggc2Nyb2xsIHBhbmVsIGJlc2lkZSBUT1AgVU5J",
    "VFMgLyBEZWF0aHMgLyBTdXJ2aXZvcnM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgov",
    "LyB0aXA6IGhlYXJ0cy1pbmxpbmUtbGlzdHMg4oCUIHZpY3Rvcnkg4pmlIGluIGVhY2ggbmFtZSBy",
    "b3cgKG9uZSBVbml0Um9zdGVyTGlzdCk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgov",
    "LyB0aXA6IHZldGVyYW4tc3RhcnMg4oCUIGVhY2ggc3Vydml2ZWQgd2F2ZSBhZGRzIG9uZSDimIUs",
    "IHVuY2FwcGVkOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiByaXZhbHJ5",
    "LWhpZ2hsaWdodCDigJQgU2V0Uml2YWxyeUNvdmVyIHBhaW50cyBhIHB1cnBsZSBwYXJ0bHkgdHJh",
    "bnNwYXJlbnQgd2FzaCBvbiBsaXZlIHJpdmFsczsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNo",
    "ZWQuCi8vIHRpcDogc2VhdHZpZXctc3luYy1sYW5kIOKAlCBGb3JjZSBTeW5jIG11c3Qga2VlcCBG",
    "bGFzaFRoaWVmR2xpbnQgaW5zaWRlIFBhcGVyRG9sbFNlYXRWaWV3OyBTb2Z0UHJvbW90ZSBQZXJz",
    "aXN0IHVudG91Y2hlZC4KLy8gdGlwOiBzZWF0dmlldy1jb21waWxlLXNjb3BlIOKAlCBGbGFzaFRo",
    "aWVmR2xpbnQgbGl2ZXMgaW5zaWRlIFBhcGVyRG9sbFNlYXRWaWV3LCBiZWZvcmUgTW9kdWxhclNw",
    "cml0ZUFuaW1hdG9yOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBzZWF0",
    "dmlldy1mbGFzaHRoaWVmLWNzMDEwMyDigJQgRW5zdXJlTW9kdWxhckxheWVycyArIEZsYXNoVGhp",
    "ZWZHbGludCBzdGF5IG9uIHRoZSBzZWF0IHZpZXc7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3Vj",
    "aGVkLgovLyB0aXA6IGtleWJvYXJkLXNlbGVjdG9yIOKAlCBTZXRLZXlib2FyZEZvY3VzZWQgZm9y",
    "IFdBU0QvYXJyb3cgcGV3IGZvY3VzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8g",
    "dGlwOiB3YXJiYW5kLWludGVsLXRoaWVmIOKAlCBoaXJlIHJldmVhbCBWRlggb25seSAobm8gZnJl",
    "ZSBTY291dCB1bmxvY2spOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBm",
    "YXZvcml0ZS1oZWFydC1sYW5kIOKAlCBGYXZvcml0ZUhlYXJ0QmFkZ2UgY29tcGlsZXMgZnJvbSBH",
    "YW1lRGF0YVR5cGVzICsgSGFyZFJlc3RvcmU7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVk",
    "LgovLyB0aXA6IGZpeC1iYXR0bGUtZmFjaW5nLWFwcGx5IOKAlCBDaHVyY2ggYm9keSBNVVNUIGtl",
    "ZXAgKCkgPT4gQ2xvc2VGbG9hdGluZ01vZGFscygpIHdyYXBzIChDUzE1MDMpOyBUaXBMYWRkZXIg",
    "SGFyZFRpcC1waW4gQ2h1cmNoIEZJUlNUOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IG5ldmVyIGVkaXQu",
    "IFRyeUJsb2NrIHJldGFpbmVkLgovLyB0aXA6IGZpeC1iYXR0bGUtZmFjaW5nLWFwcGx5IOKAlCBB",
    "cmNoaXRlY3QgRmxpcCBHb29kL0V2aWwgZmFjaW5nIGFwcGxpZXMgaW4gYmF0dGxlOyBTb2Z0UHJv",
    "bW90ZSBQZXJzaXN0IHVudG91Y2hlZC4gVHJ5QmxvY2tQYXVzZWRUb3duQWN0aW9uIHJldGFpbmVk",
    "LgovLyB0aXA6IHRpcGxhZGRlci1jaHVyY2gtbGFtYmRhLXBpbiDigJQgQ2h1cmNoIFVuaXR5QWN0",
    "aW9uIHdyYXAgQ2xvc2VGbG9hdGluZ01vZGFscyAoQ1MxNTAzKTsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCi8vIHRpcDogdGlwZXNjYXBlLWhhcmR0aXAtZmlyc3Qg4oCUIEhhcmRUaXAt",
    "cGluIEZJUlNUIHZpYSBUaXBFc2NhcGUgVGlwTGFkZGVyOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu",
    "dG91Y2hlZC4KLy8gdGlwOiBzeW5jLXBpbi1oYXJkdGlwLWFjdG9ycyDigJQgVGlwTGFkZGVyIE11",
    "c3RSZXN0b3JlIEhhcmRUaXAtcGluIFVWQS9WU0IvQ2h1cmNoOyBTb2Z0UHJvbW90ZSBQZXJzaXN0",
    "IHVudG91Y2hlZC4gVHJ5QmxvY2tQYXVzZWRUb3duQWN0aW9uIHJldGFpbmVkLgovLyB0aXA6IHN5",
    "bmMtYWNjZXB0LXRpcC1hY3RvcnMg4oCUIGNvbXBhbmlvbiB0aXAgYnVtcDsgU29mdFByb21vdGUg",
    "UGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogYmF0dGxlLWJnLWZ1bGxzY3JlZW4g4oCUIGJhdHRs",
    "ZSBCRyBjb3ZlciBmdWxsc2NyZWVuOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4gVHJ5",
    "QmxvY2tQYXVzZWRUb3duQWN0aW9uIHJldGFpbmVkLgovLyB0aXA6IGZpeC1zdGFycy1ibGVlZC1w",
    "YW5lbHMg4oCUIHBldyDimIUgbmV2ZXIgYmxlZWQgdGhyb3VnaCB0b3duIG1vZGFsczsgU29mdFBy",
    "b21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93bkFjdGlvbiByZXRhaW5l",
    "ZC4KLy8gdGlwOiBmb3JjZS13cml0ZS10aXAtYWN0b3JzLW1lbnUg4oCUIGVtYmVkIEFydGh1cmlh",
    "bi8hISEgRm9yY2UgV3JpdGUgVGlwIEFjdG9ycyBPbmx5IChIYXJkVGlwLXBpbiBHYW1lTG9vcCtV",
    "VkErVlNCK0NodXJjaDsgbm8gVGlwTGFkZGVyIEZvcmNlIFN5bmMpOyBTb2Z0UHJvbW90ZSBQZXJz",
    "aXN0IG5ldmVyIGVkaXQuCnVzaW5nIFN5c3RlbTsKdXNpbmcgVW5pdHlFbmdpbmU7CnVzaW5nIFVu",
    "aXR5RW5naW5lLkV2ZW50U3lzdGVtczsKdXNpbmcgVW5pdHlFbmdpbmUuVUk7CnVzaW5nIFRNUHJv",
    "Owp1c2luZyBTeXN0ZW0uQ29sbGVjdGlvbnM7CnVzaW5nIFN5c3RlbS5Db2xsZWN0aW9ucy5HZW5l",
    "cmljOwoKbmFtZXNwYWNlIEFydGh1cmlhbkF1dG9iYXR0bGVyCnsKICAgIC8vLyA8c3VtbWFyeT4K",
    "ICAgIC8vLyBQZXcgc2VhdDogc2luZ2xlIFNwcml0ZSBvbiBCb2R5IChubyBwYXBlcmRvbGwgT3V0",
    "Zml0L0hlYWQvUHJvcCBzdGFjaykuCiAgICAvLy8gRHJpdmVuIGJ5IDxzZWUgY3JlZj0iVG93bnNm",
    "b2xrQXBwZWFyYW5jZSIvPi5wb3NlSW5kZXgg4oaSIE1vZHVsYXJTcHJpdGVMaWJyYXJ5LmJhc2VQ",
    "b3Nlcy4KICAgIC8vLyA8L3N1bW1hcnk+CiAgICBwdWJsaWMgY2xhc3MgUGFwZXJEb2xsU2VhdFZp",
    "ZXcgOiBNb25vQmVoYXZpb3VyCiAgICB7CiAgICAgICAgcHVibGljIEltYWdlIGJvZHlMYXllcjsK",
    "ICAgICAgICBwdWJsaWMgSW1hZ2Ugb3V0Zml0TGF5ZXI7CiAgICAgICAgcHVibGljIEltYWdlIGhl",
    "YWRMYXllcjsKICAgICAgICBwdWJsaWMgSW1hZ2UgcHJvcExheWVyOwogICAgICAgIHB1YmxpYyBJ",
    "bWFnZSBtb29kTGF5ZXI7CiAgICAgICAgcHVibGljIEJ1dHRvbiBzZWF0QnV0dG9uOwogICAgICAg",
    "IHB1YmxpYyBUZXh0TWVzaFByb1VHVUkgc2VhdExhYmVsOwogICAgICAgIHB1YmxpYyBSZWNydWl0",
    "SW5zdGFuY2UgQm91bmQgeyBnZXQ7IHByaXZhdGUgc2V0OyB9CiAgICAgICAgLy8gdGlwOiBkcmFm",
    "dC1jYXAtaGlyZSDigJQgYm91bmRSZWNydWl0IHN0YXlzIGRlY2xhcmVkIG9uIFBhcGVyRG9sbFNl",
    "YXRWaWV3LiBQZXdTZWF0SG92ZXJIaWdobGlnaHQuYm91bmRSZWNydWl0IGlzIGEgZGlmZmVyZW50",
    "IGNsYXNzLiBTZWF0cyBhcmUgbmV2ZXIgbG9ja2VkIGJ5IGRyYWZ0IGNhcC4KICAgICAgICBSZWNy",
    "dWl0SW5zdGFuY2UgYm91bmRSZWNydWl0OwogICAgICAgIC8vLyA8c3VtbWFyeT50aXA6IGNodXJj",
    "aC1zZWxlY3QtZG9jayDigJQgcGV3IGluZGV4IGtlcHQgc28gZG9jayByZWZsb3cgbmV2ZXIgcmVi",
    "dWlsZHMgc2VhdHMuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyBpbnQgU2VhdEluZGV4IHsgZ2V0",
    "OyBwcml2YXRlIHNldDsgfSA9IC0xOwoKICAgICAgICBzdGF0aWMgYm9vbCBfbG9nZ2VkRmlyc3RC",
    "aW5kOwoKICAgICAgICBwdWJsaWMgdm9pZCBSZW1lbWJlclNlYXRJbmRleChpbnQgc2VhdEluZGV4",
    "KQogICAgICAgIHsKICAgICAgICAgICAgU2VhdEluZGV4ID0gc2VhdEluZGV4OwogICAgICAgIH0K",
    "CiAgICAgICAgLy8vIDxzdW1tYXJ5PkxlZ2FjeTogbGVmdC1jbGljayA9IHNlbGVjdC4gUHJlZmVy",
    "IHRoZSBob3Zlci9STUIgb3ZlcmxvYWQuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEJp",
    "bmQoUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQsIFN5c3RlbS5BY3Rpb248UmVjcnVpdEluc3RhbmNl",
    "PiBvbkNsaWNrKSA9PgogICAgICAgICAgICBCaW5kKAogICAgICAgICAgICAgICAgcmVjcnVpdCwK",
    "ICAgICAgICAgICAgICAgIG9uTGVmdENsaWNrOiAoKSA9PiBvbkNsaWNrPy5JbnZva2UocmVjcnVp",
    "dCksCiAgICAgICAgICAgICAgICBvbkhvdmVyOiBudWxsLAogICAgICAgICAgICAgICAgb25SaWdo",
    "dENsaWNrOiAoKSA9PiBvbkNsaWNrPy5JbnZva2UocmVjcnVpdCkpOwoKICAgICAgICAvLy8gPHN1",
    "bW1hcnk+CiAgICAgICAgLy8vIEhvdmVyIOKGkiB1bml0IGluZm8gKG5vIGxvY2spLiBMTUIg4oaS",
    "IHNlbGVjdC4gUk1CIOKGkiBkZXNlbGVjdC4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAg",
    "IHB1YmxpYyB2b2lkIEJpbmQoCiAgICAgICAgICAgIFJlY3J1aXRJbnN0YW5jZSByZWNydWl0LAog",
    "ICAgICAgICAgICBBY3Rpb24gb25MZWZ0Q2xpY2ssCiAgICAgICAgICAgIEFjdGlvbiBvbkhvdmVy",
    "LAogICAgICAgICAgICBBY3Rpb24gb25SaWdodENsaWNrKQogICAgICAgICAgICA9PiBCaW5kKHJl",
    "Y3J1aXQsIG9uTGVmdENsaWNrLCBvbkhvdmVyLCBvblJpZ2h0Q2xpY2ssIHVzZUxpYnJhcnlBcnQ6",
    "IHRydWUpOwoKICAgICAgICAvLy8gPHBhcmFtIG5hbWU9InVzZUxpYnJhcnlBcnQiPgogICAgICAg",
    "IC8vLyBGYWxzZSA9IGNodXJjaCBwZXdzOiBjYWxsZXIgcGFpbnRzIEJPRFkgdmlhIENsYXNzU3By",
    "aXRlUG9vbCAvIFN0YWdlTGF5b3V0IGFzc2lnbi1ndWlkZQogICAgICAgIC8vLyB0aGVuIG9wdGlv",
    "bmFsIEZBQ0Ugb3ZlcmxheSB2aWEgQXBwbHlGYWNlT3ZlcmxheSAoVGFiIDUpLiBOZXZlciBmYWNl",
    "LWFzLWJvZHkuCiAgICAgICAgLy8vIDwvcGFyYW0+CiAgICAgICAgcHVibGljIHZvaWQgQmluZCgK",
    "ICAgICAgICAgICAgUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQsCiAgICAgICAgICAgIEFjdGlvbiBv",
    "bkxlZnRDbGljaywKICAgICAgICAgICAgQWN0aW9uIG9uSG92ZXIsCiAgICAgICAgICAgIEFjdGlv",
    "biBvblJpZ2h0Q2xpY2ssCiAgICAgICAgICAgIGJvb2wgdXNlTGlicmFyeUFydCkKICAgICAgICB7",
    "CiAgICAgICAgICAgIEJvdW5kID0gcmVjcnVpdDsKICAgICAgICAgICAgYm91bmRSZWNydWl0ID0g",
    "cmVjcnVpdDsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJMYXllcnMoKTsK",
    "ICAgICAgICAgICAgSGlkZU5vbk1vZHVsYXJJbWFnZXMobGF5ZXJzKTsKCiAgICAgICAgICAgIGlm",
    "IChyZWNydWl0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGlmIChyZWNy",
    "dWl0LmFwcGVhcmFuY2UgPT0gbnVsbCAmJiB1c2VMaWJyYXJ5QXJ0KQogICAgICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgICAgIHZhciBsaWIgPSBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxp",
    "YnJhcnk7CiAgICAgICAgICAgICAgICAgICAgcmVjcnVpdC5hcHBlYXJhbmNlID0gVG93bnNmb2xr",
    "QXBwZWFyYW5jZS5HZW5lcmF0ZSgKICAgICAgICAgICAgICAgICAgICAgICAgcmVjcnVpdC51bml0",
    "VHlwZSwgcmVjcnVpdC51bml0SUQsIHJlY3J1aXQucGV3U2VhdEluZGV4LCBsaWIpOwogICAgICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICAgICAgcmVjcnVpdC5hcHBlYXJhbmNlPy5CaW5kU2VhdFNh",
    "bHQocmVjcnVpdC5wZXdTZWF0SW5kZXgpOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAo",
    "dXNlTGlicmFyeUFydCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgVG93bnNmb2xrVmlz",
    "dWFsQXBwbGllci5BcHBseShyZWNydWl0Py5hcHBlYXJhbmNlLCBsYXllcnMsIHJlY3J1aXQpOwog",
    "ICAgICAgICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgaWYgKGxheWVycy5ib2R5ICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICAgICAgbGF5ZXJzLmJvZHkuc3ByaXRlID0gbnVsbDsKICAgICAgICAgICAgICAgICAgICBs",
    "YXllcnMuYm9keS5jb2xvciA9IG5ldyBDb2xvcigwLjEyZiwgMC4xMGYsIDAuMDlmLCAwLjQwZik7",
    "CiAgICAgICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuZW5hYmxlZCA9IHRydWU7CiAgICAgICAg",
    "ICAgICAgICB9CiAgICAgICAgICAgICAgICBpZiAobGF5ZXJzLm91dGZpdCAhPSBudWxsKSB7IGxh",
    "eWVycy5vdXRmaXQuc3ByaXRlID0gbnVsbDsgbGF5ZXJzLm91dGZpdC5lbmFibGVkID0gZmFsc2U7",
    "IH0KICAgICAgICAgICAgICAgIGlmIChsYXllcnMuaGVhZCAhPSBudWxsKSB7IGxheWVycy5oZWFk",
    "LnNwcml0ZSA9IG51bGw7IGxheWVycy5oZWFkLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAg",
    "ICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwpIHsgbGF5ZXJzLnByb3Auc3ByaXRlID0gbnVs",
    "bDsgbGF5ZXJzLnByb3AuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIH0KCiAgICAgICAg",
    "ICAgIGlmICghX2xvZ2dlZEZpcnN0QmluZCAmJiByZWNydWl0ICE9IG51bGwpCiAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgIF9sb2dnZWRGaXJzdEJpbmQgPSB0cnVlOwogICAgICAgICAgICAg",
    "ICAgc3RyaW5nIGJvZHlOYW1lID0gbGF5ZXJzLmJvZHkgIT0gbnVsbCAmJiBsYXllcnMuYm9keS5z",
    "cHJpdGUgIT0gbnVsbAogICAgICAgICAgICAgICAgICAgID8gbGF5ZXJzLmJvZHkuc3ByaXRlLm5h",
    "bWUgOiAiTlVMTCI7CiAgICAgICAgICAgICAgICBEZWJ1Zy5Mb2coCiAgICAgICAgICAgICAgICAg",
    "ICAgJCJbRGVtb25LbmlnaHRdIEZpcnN0IHBldyBCaW5kICd7cmVjcnVpdC5jaGFyYWN0ZXJOYW1l",
    "fScgdXNlTGlicmFyeUFydD17dXNlTGlicmFyeUFydH0gYm9keT17Ym9keU5hbWV9Iik7CiAgICAg",
    "ICAgICAgIH0KCiAgICAgICAgICAgIGlmIChtb29kTGF5ZXIgIT0gbnVsbCkKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgbW9vZExheWVyLnNwcml0ZSA9IHJlY3J1aXQgIT0gbnVsbCA/IHJl",
    "Y3J1aXQubW9vZE92ZXJsYXlTcHJpdGUgOiBudWxsOwogICAgICAgICAgICAgICAgbW9vZExheWVy",
    "LmVuYWJsZWQgPSByZWNydWl0ICE9IG51bGwgJiYgcmVjcnVpdC5tb29kT3ZlcmxheVNwcml0ZSAh",
    "PSBudWxsOwogICAgICAgICAgICAgICAgbW9vZExheWVyLnRyYW5zZm9ybS5TZXRBc0xhc3RTaWJs",
    "aW5nKCk7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmIChzZWF0TGFiZWwgIT0gbnVsbCkK",
    "ICAgICAgICAgICAgewogICAgICAgICAgICAgICAgYm9vbCBoYXNBcnQgPSBsYXllcnMuYm9keSAh",
    "PSBudWxsICYmIGxheWVycy5ib2R5LnNwcml0ZSAhPSBudWxsOwogICAgICAgICAgICAgICAgaWYg",
    "KHJlY3J1aXQgIT0gbnVsbCAmJiByZWNydWl0LmlzU2lyZW5FbmNoYW50cmVzcykgc2VhdExhYmVs",
    "LnRleHQgPSAi4pmqIjsKICAgICAgICAgICAgICAgIGVsc2UgaWYgKCFoYXNBcnQgJiYgcmVjcnVp",
    "dCAhPSBudWxsKSBzZWF0TGFiZWwudGV4dCA9IHJlY3J1aXQudW5pdFR5cGUuVG9TdHJpbmcoKVsu",
    "LjFdOwogICAgICAgICAgICAgICAgZWxzZSBzZWF0TGFiZWwudGV4dCA9ICIiOwogICAgICAgICAg",
    "ICAgICAgaWYgKHJlY3J1aXQgIT0gbnVsbCAmJiByZWNydWl0Lmhhc1Nwb25zb3JzRWRnZSkKICAg",
    "ICAgICAgICAgICAgICAgICBzZWF0TGFiZWwudGV4dCA9IHN0cmluZy5Jc051bGxPckVtcHR5KHNl",
    "YXRMYWJlbC50ZXh0KSA/ICLimIUgVkFMT1IiIDogc2VhdExhYmVsLnRleHQgKyAiIOKYhSI7CiAg",
    "ICAgICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxsICYmIERyYWZ0Q2FwUmV3YXJkcy5Jc0Jv",
    "dW50eVNlYXQocmVjcnVpdCkpCiAgICAgICAgICAgICAgICAgICAgc2VhdExhYmVsLnRleHQgPSBz",
    "dHJpbmcuSXNOdWxsT3JFbXB0eShzZWF0TGFiZWwudGV4dCkgPyAiKzEwMGciIDogc2VhdExhYmVs",
    "LnRleHQgKyAiICsxMDBnIjsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKHJlY3J1aXQg",
    "IT0gbnVsbCAmJiByZWNydWl0LklzTWVsZWVTdHVja0luQmFja1JvdyAmJiBzZWF0TGFiZWwgIT0g",
    "bnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgc2VhdExhYmVsLmNvbG9yID0gbmV3",
    "IENvbG9yKDFmLCAwLjcyZiwgMC4yZik7CiAgICAgICAgICAgICAgICBpZiAoc3RyaW5nLklzTnVs",
    "bE9yRW1wdHkoc2VhdExhYmVsLnRleHQpKSBzZWF0TGFiZWwudGV4dCA9ICIhIjsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICBlbHNlIGlmIChzZWF0TGFiZWwgIT0gbnVsbCkKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgaWYgKGJvdW5kUmVjcnVpdCAhPSBudWxsICYmIERyYWZ0Q2FwUmV3",
    "YXJkcy5Jc0JvdW50eVNlYXQoYm91bmRSZWNydWl0KSkKICAgICAgICAgICAgICAgICAgICBzZWF0",
    "TGFiZWwuY29sb3IgPSBuZXcgQ29sb3IoMWYsIDAuODRmLCAwLjIyZik7CiAgICAgICAgICAgICAg",
    "ICBlbHNlCiAgICAgICAgICAgICAgICAgICAgc2VhdExhYmVsLmNvbG9yID0gbmV3IENvbG9yKDAu",
    "OTVmLCAwLjlmLCAwLjhmKTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKHNlYXRCdXR0",
    "b24gPT0gbnVsbCkgc2VhdEJ1dHRvbiA9IEdldENvbXBvbmVudDxCdXR0b24+KCkgPz8gZ2FtZU9i",
    "amVjdC5BZGRDb21wb25lbnQ8QnV0dG9uPigpOwogICAgICAgICAgICBzZWF0QnV0dG9uLmludGVy",
    "YWN0YWJsZSA9IHRydWU7CiAgICAgICAgICAgIGlmIChzZWF0QnV0dG9uLnRhcmdldEdyYXBoaWMg",
    "PT0gbnVsbCAmJiBsYXllcnMuYm9keSAhPSBudWxsKQogICAgICAgICAgICAgICAgc2VhdEJ1dHRv",
    "bi50YXJnZXRHcmFwaGljID0gbGF5ZXJzLmJvZHk7CiAgICAgICAgICAgIC8vIE5vIENvbG9yVGlu",
    "dCB3YXNoIOKAlCBQZXdTZWF0SG92ZXJIaWdobGlnaHQgZHJhd3MgYW4gb3V0bGluZSBzbyBhcnQg",
    "c3RheXMgcmVhZGFibGUuCiAgICAgICAgICAgIHNlYXRCdXR0b24udHJhbnNpdGlvbiA9IFNlbGVj",
    "dGFibGUuVHJhbnNpdGlvbi5Ob25lOwogICAgICAgICAgICBzZWF0QnV0dG9uLm9uQ2xpY2suUmVt",
    "b3ZlQWxsTGlzdGVuZXJzKCk7CiAgICAgICAgICAgIGlmIChvbkxlZnRDbGljayAhPSBudWxsKQog",
    "ICAgICAgICAgICAgICAgc2VhdEJ1dHRvbi5vbkNsaWNrLkFkZExpc3RlbmVyKCgpID0+IG9uTGVm",
    "dENsaWNrKCkpOwoKICAgICAgICAgICAgUGV3U2VhdEhvdmVySGlnaGxpZ2h0LkVuc3VyZSgKICAg",
    "ICAgICAgICAgICAgIGdhbWVPYmplY3QsCiAgICAgICAgICAgICAgICByZWNydWl0ICE9IG51bGws",
    "CiAgICAgICAgICAgICAgICBvbkhvdmVySW5mbzogb25Ib3ZlciwKICAgICAgICAgICAgICAgIG9u",
    "UmlnaHRDbGljazogb25SaWdodENsaWNrKTsKICAgICAgICAgICAgR2V0Q29tcG9uZW50PFBld1Nl",
    "YXRIb3ZlckhpZ2hsaWdodD4oKT8uQmluZFJlY3J1aXQocmVjcnVpdCk7CiAgICAgICAgICAgIFZp",
    "Y3RvcnlTdGFyQmFkZ2UuQXBwbHkodHJhbnNmb3JtLCByZWNydWl0KTsKICAgICAgICAgICAgRmF2",
    "b3JpdGVIZWFydEJhZGdlLkFwcGx5KHRyYW5zZm9ybSwgcmVjcnVpdCk7CgogICAgICAgICAgICB2",
    "YXIgYW5pbSA9IE1vZHVsYXJTcHJpdGVBbmltYXRvci5FbnN1cmVPbihnYW1lT2JqZWN0KTsKICAg",
    "ICAgICAgICAgaWYgKHVzZUxpYnJhcnlBcnQpCiAgICAgICAgICAgICAgICBhbmltPy5Db25maWd1",
    "cmVQYXBlckRvbGwodGhpcywgcmVjcnVpdCk7CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAg",
    "ICAgIGFuaW0/LkNvbmZpZ3VyZUFzc2lnbmVkT25seVBhcGVyRG9sbCh0aGlzLCByZWNydWl0KTsK",
    "ICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT5Gb3JjZSBib2R5IHRvIFN0YWdlIFBsYWNl",
    "ciAvIFRhYiA0IGNsYXNzLXBvb2wgc3ByaXRlIChuZXZlciBhIFRhYiA1IGZhY2UpLjwvc3VtbWFy",
    "eT4KICAgICAgICBwdWJsaWMgdm9pZCBBcHBseUFzc2lnbmVkQm9keVNwcml0ZShTcHJpdGUgc3Ap",
    "CiAgICAgICAgewogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9kdWxhckxheWVycygp",
    "OwogICAgICAgICAgICBIaWRlTm9uTW9kdWxhckltYWdlcyhsYXllcnMpOwogICAgICAgICAgICBp",
    "ZiAobGF5ZXJzLmJvZHkgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICAvLyBTb2Z0LWZhaWw6",
    "IHJlZnVzZSBmYWNlLXBvb2wgc3ByaXRlcyBhcyBib2R5LgogICAgICAgICAgICBpZiAoc3AgIT0g",
    "bnVsbCAmJiBMZWdlbmRQZXdQb3J0cmFpdEFwcGxpZXIuSXNGYWNlUG9vbFNwcml0ZShzcCkpCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIERlYnVnLkxvZ1dhcm5pbmcoIltEZW1vbktuaWdo",
    "dF0gU29mdC1mYWlsIEFwcGx5QXNzaWduZWRCb2R5U3ByaXRlOiByZWZ1c2luZyBmYWNlLXBvb2wg",
    "c3ByaXRlICIgKyBzcC5uYW1lKTsKICAgICAgICAgICAgICAgIHNwID0gbnVsbDsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICBsYXllcnMuYm9keS5zcHJpdGUgPSBzcDsKICAgICAgICAgICAgbGF5",
    "ZXJzLmJvZHkuY29sb3IgPSBDb2xvci53aGl0ZTsKICAgICAgICAgICAgbGF5ZXJzLmJvZHkuZW5h",
    "YmxlZCA9IHNwICE9IG51bGw7CiAgICAgICAgICAgIGxheWVycy5ib2R5LnByZXNlcnZlQXNwZWN0",
    "ID0gdHJ1ZTsKICAgICAgICAgICAgaWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgeyBsYXllcnMu",
    "b3V0Zml0LnNwcml0ZSA9IG51bGw7IGxheWVycy5vdXRmaXQuZW5hYmxlZCA9IGZhbHNlOyB9CiAg",
    "ICAgICAgICAgIGlmIChsYXllcnMucHJvcCAhPSBudWxsKSB7IGxheWVycy5wcm9wLnNwcml0ZSA9",
    "IG51bGw7IGxheWVycy5wcm9wLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICAvLyBLZWVw",
    "IGV4aXN0aW5nIGZhY2Ugb3ZlcmxheSBpZiBhbnkg4oCUIEFwcGx5RmFjZU92ZXJsYXkgc2V0cyBI",
    "ZWFkIHNlcGFyYXRlbHkuCiAgICAgICAgICAgIHZhciBhbmltID0gR2V0Q29tcG9uZW50PE1vZHVs",
    "YXJTcHJpdGVBbmltYXRvcj4oKTsKICAgICAgICAgICAgaWYgKGFuaW0gIT0gbnVsbCkgYW5pbS5M",
    "b2NrQm9keVNwcml0ZSh0cnVlKTsKICAgICAgICAgICAgR2V0Q29tcG9uZW50PFBld1NlYXRIb3Zl",
    "ckhpZ2hsaWdodD4oKT8uUmVmcmVzaExpbmtIaWdobGlnaHQoKTsKICAgICAgICB9CgogICAgICAg",
    "IC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gT3B0aW9uYWwgVGFiIDUgZmFjZS1vbmx5IG92ZXJs",
    "YXkgb24gSGVhZC4gTmV2ZXIgd3JpdGVzIGJvZHlTcHJpdGUuCiAgICAgICAgLy8vIFNvZnQtZmFp",
    "bHMgYm9keS1wb29sIHNwcml0ZXMgYXNzaWduZWQgYXMgZmFjZXMuCiAgICAgICAgLy8vIDwvc3Vt",
    "bWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBBcHBseUZhY2VPdmVybGF5KFNwcml0ZSBmYWNlKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJMYXllcnMoKTsK",
    "ICAgICAgICAgICAgaWYgKGxheWVycy5oZWFkID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAg",
    "aWYgKGZhY2UgIT0gbnVsbCAmJiBMZWdlbmRQZXdQb3J0cmFpdEFwcGxpZXIuSXNCb2R5UG9vbFNw",
    "cml0ZShmYWNlKSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgRGVidWcuTG9nV2Fybmlu",
    "ZygiW0RlbW9uS25pZ2h0XSBTb2Z0LWZhaWwgQXBwbHlGYWNlT3ZlcmxheTogcmVmdXNpbmcgYm9k",
    "eS1wb29sIHNwcml0ZSAiICsgZmFjZS5uYW1lKTsKICAgICAgICAgICAgICAgIGZhY2UgPSBudWxs",
    "OwogICAgICAgICAgICB9CiAgICAgICAgICAgIGxheWVycy5oZWFkLnNwcml0ZSA9IGZhY2U7CiAg",
    "ICAgICAgICAgIGxheWVycy5oZWFkLmNvbG9yID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIGxh",
    "eWVycy5oZWFkLnByZXNlcnZlQXNwZWN0ID0gdHJ1ZTsKICAgICAgICAgICAgbGF5ZXJzLmhlYWQu",
    "ZW5hYmxlZCA9IGZhY2UgIT0gbnVsbDsKICAgICAgICAgICAgaWYgKEJvdW5kICE9IG51bGwpCiAg",
    "ICAgICAgICAgICAgICBCb3VuZC5oZWFkU3ByaXRlID0gZmFjZTsKICAgICAgICAgICAgR2V0Q29t",
    "cG9uZW50PFBld1NlYXRIb3ZlckhpZ2hsaWdodD4oKT8uUmVmcmVzaExpbmtIaWdobGlnaHQoKTsK",
    "ICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT5Tb2xpZCAvIGVtcHR5IHNlYXQg4oCUIG5v",
    "IGxpYnJhcnkgY29weS48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQ2xlYXJCb2R5VG9T",
    "b2xpZCgpCiAgICAgICAgewogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9kdWxhckxh",
    "eWVycygpOwogICAgICAgICAgICBIaWRlTm9uTW9kdWxhckltYWdlcyhsYXllcnMpOwogICAgICAg",
    "ICAgICBpZiAobGF5ZXJzLmJvZHkgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBsYXllcnMu",
    "Ym9keS5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICBsYXllcnMuYm9keS5jb2xvciA9IG5ldyBD",
    "b2xvcigwLjEyZiwgMC4xMGYsIDAuMDlmLCAwLjQwZik7CiAgICAgICAgICAgIGxheWVycy5ib2R5",
    "LmVuYWJsZWQgPSB0cnVlOwogICAgICAgICAgICBpZiAobGF5ZXJzLm91dGZpdCAhPSBudWxsKSB7",
    "IGxheWVycy5vdXRmaXQuc3ByaXRlID0gbnVsbDsgbGF5ZXJzLm91dGZpdC5lbmFibGVkID0gZmFs",
    "c2U7IH0KICAgICAgICAgICAgaWYgKGxheWVycy5oZWFkICE9IG51bGwpIHsgbGF5ZXJzLmhlYWQu",
    "c3ByaXRlID0gbnVsbDsgbGF5ZXJzLmhlYWQuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAg",
    "IGlmIChsYXllcnMucHJvcCAhPSBudWxsKSB7IGxheWVycy5wcm9wLnNwcml0ZSA9IG51bGw7IGxh",
    "eWVycy5wcm9wLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICB2YXIgYW5pbSA9IEdldENv",
    "bXBvbmVudDxNb2R1bGFyU3ByaXRlQW5pbWF0b3I+KCk7CiAgICAgICAgICAgIGlmIChhbmltICE9",
    "IG51bGwpIGFuaW0uTG9ja0JvZHlTcHJpdGUodHJ1ZSk7CiAgICAgICAgfQoKICAgICAgICBwdWJs",
    "aWMgdm9pZCBCaW5kRW1wdHkoKQogICAgICAgIHsKICAgICAgICAgICAgQm91bmQgPSBudWxsOwog",
    "ICAgICAgICAgICBib3VuZFJlY3J1aXQgPSBudWxsOwogICAgICAgICAgICB2YXIgbGF5ZXJzID0g",
    "RW5zdXJlTW9kdWxhckxheWVycygpOwogICAgICAgICAgICBpZiAobGF5ZXJzLmJvZHkgIT0gbnVs",
    "bCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuc3ByaXRlID0gbnVs",
    "bDsKICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LmNvbG9yID0gbmV3IENvbG9yKDAuMTJmLCAw",
    "LjEwZiwgMC4wOWYsIDAuNDBmKTsKICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LmVuYWJsZWQg",
    "PSB0cnVlOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGlmIChsYXllcnMub3V0Zml0ICE9IG51",
    "bGwpIGxheWVycy5vdXRmaXQuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICBpZiAobGF5ZXJz",
    "LmhlYWQgIT0gbnVsbCkgbGF5ZXJzLmhlYWQuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICBp",
    "ZiAobGF5ZXJzLnByb3AgIT0gbnVsbCkgbGF5ZXJzLnByb3AuZW5hYmxlZCA9IGZhbHNlOwogICAg",
    "ICAgICAgICBpZiAobW9vZExheWVyICE9IG51bGwpIG1vb2RMYXllci5lbmFibGVkID0gZmFsc2U7",
    "CiAgICAgICAgICAgIGlmIChzZWF0TGFiZWwgIT0gbnVsbCkgc2VhdExhYmVsLnRleHQgPSAiIjsK",
    "ICAgICAgICAgICAgVmljdG9yeVN0YXJCYWRnZS5DbGVhcih0cmFuc2Zvcm0pOwogICAgICAgICAg",
    "ICBGYXZvcml0ZUhlYXJ0QmFkZ2UuQ2xlYXIodHJhbnNmb3JtKTsKICAgICAgICAgICAgdmFyIGFu",
    "aW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBp",
    "ZiAoYW5pbSAhPSBudWxsKSBhbmltLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKHNl",
    "YXRCdXR0b24gIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgc2VhdEJ1dHRv",
    "bi5vbkNsaWNrLlJlbW92ZUFsbExpc3RlbmVycygpOwogICAgICAgICAgICAgICAgc2VhdEJ1dHRv",
    "bi5pbnRlcmFjdGFibGUgPSBmYWxzZTsKICAgICAgICAgICAgfQogICAgICAgICAgICBQZXdTZWF0",
    "SG92ZXJIaWdobGlnaHQuRW5zdXJlKGdhbWVPYmplY3QsIGZhbHNlLCBudWxsLCBudWxsKTsKICAg",
    "ICAgICB9CgogICAgICAgIHB1YmxpYyBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxheWVyU2V0IEVu",
    "c3VyZU1vZHVsYXJMYXllcnMoKQogICAgICAgIHsKICAgICAgICAgICAgLy8gTWlncmF0ZSBsZWdh",
    "Y3kgc2luZ2xlIEltYWdlIG9uIHJvb3Qg4oaSIEJvZHkgY2hpbGQgd2hlbiBuZWVkZWQuCiAgICAg",
    "ICAgICAgIGlmIChib2R5TGF5ZXIgIT0gbnVsbCAmJiBib2R5TGF5ZXIudHJhbnNmb3JtID09IHRy",
    "YW5zZm9ybSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gS2VlcCByZWZlcmVuY2U7",
    "IEVuc3VyZUNoaWxkTGF5ZXJzIHdpbGwgY3JlYXRlIG5hbWVkIGNoaWxkcmVuLgogICAgICAgICAg",
    "ICAgICAgYm9keUxheWVyID0gbnVsbDsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgdmFyIHNl",
    "dCA9IFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuRW5zdXJlQ2hpbGRMYXllcnModHJhbnNmb3JtLCBj",
    "cmVhdGVJZk1pc3Npbmc6IHRydWUpOwogICAgICAgICAgICBib2R5TGF5ZXIgPSBzZXQuYm9keTsK",
    "ICAgICAgICAgICAgb3V0Zml0TGF5ZXIgPSBzZXQub3V0Zml0OwogICAgICAgICAgICBoZWFkTGF5",
    "ZXIgPSBzZXQuaGVhZDsKICAgICAgICAgICAgcHJvcExheWVyID0gc2V0LnByb3A7CgogICAgICAg",
    "ICAgICAvLyBSb290IEltYWdlIChpZiBhbnkpIHNob3VsZCBub3QgZmlnaHQgd2l0aCBsYXllcmVk",
    "IGNoaWxkcmVuLgogICAgICAgICAgICB2YXIgcm9vdEltZyA9IEdldENvbXBvbmVudDxJbWFnZT4o",
    "KTsKICAgICAgICAgICAgaWYgKHJvb3RJbWcgIT0gbnVsbCAmJiByb290SW1nICE9IGJvZHlMYXll",
    "cikKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcm9vdEltZy5zcHJpdGUgPSBudWxsOwog",
    "ICAgICAgICAgICAgICAgcm9vdEltZy5jb2xvciA9IG5ldyBDb2xvcigxZiwgMWYsIDFmLCAwZik7",
    "CiAgICAgICAgICAgICAgICByb290SW1nLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAg",
    "ICAgICAgIHJvb3RJbWcuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICB9CgogICAgICAgICAg",
    "ICBpZiAoc2VhdEJ1dHRvbiA9PSBudWxsKSBzZWF0QnV0dG9uID0gR2V0Q29tcG9uZW50PEJ1dHRv",
    "bj4oKTsKICAgICAgICAgICAgcmV0dXJuIHNldDsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3Vt",
    "bWFyeT4KICAgICAgICAvLy8gUHJlZmFiIGF2YXRhciBidXR0b25zIG9mdGVuIGtlZXAgYSBzb2xp",
    "ZC1jb2xvciBJbWFnZSB0aGF0IHJlYWRzIGFzIHRoZSBvbGQKICAgICAgICAvLy8gImJveCIgZXZl",
    "biBhZnRlciBtb2R1bGFyIEJvZHkvT3V0Zml0L0hlYWQgYXJlIGFwcGxpZWQg4oCUIGhpZGUgdGhv",
    "c2UuCiAgICAgICAgLy8vIE5ldmVyIHN0cmlwIHZpY3Rvcnktc3RhciAvIGhvdmVyLXJpbSBjaHJv",
    "bWUgKEJpbmQgY2FuIHJlZnJlc2ggdHdpY2UpLgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAg",
    "ICAgdm9pZCBIaWRlTm9uTW9kdWxhckltYWdlcyhUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxheWVy",
    "U2V0IGxheWVycykKICAgICAgICB7CiAgICAgICAgICAgIGZvcmVhY2ggKHZhciBpbWcgaW4gR2V0",
    "Q29tcG9uZW50c0luQ2hpbGRyZW48SW1hZ2U+KHRydWUpKQogICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICBpZiAoaW1nID09IG51bGwpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgaWYgKGlt",
    "ZyA9PSBsYXllcnMuYm9keSB8fCBpbWcgPT0gbGF5ZXJzLm91dGZpdCB8fCBpbWcgPT0gbGF5ZXJz",
    "LmhlYWQKICAgICAgICAgICAgICAgICAgICB8fCBpbWcgPT0gbGF5ZXJzLnByb3AgfHwgaW1nID09",
    "IG1vb2RMYXllcikKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBpbWcudHlw",
    "ZSA9IEltYWdlLlR5cGUuU2ltcGxlOwogICAgICAgICAgICAgICAgICAgIGltZy5wcmVzZXJ2ZUFz",
    "cGVjdCA9IHRydWU7CiAgICAgICAgICAgICAgICAgICAgY29udGludWU7CiAgICAgICAgICAgICAg",
    "ICB9CiAgICAgICAgICAgICAgICAvLyBWaWN0b3J5IOKYhSBiYWRnZSArIHBldyBob3ZlciByaW0g",
    "bXVzdCBzdGF5IHZpc2libGUgYWNyb3NzIEJpbmQgcmVmcmVzaGVzLgogICAgICAgICAgICAgICAg",
    "aWYgKElzUHJvdGVjdGVkU2VhdENocm9tZShpbWcpKQogICAgICAgICAgICAgICAgICAgIGNvbnRp",
    "bnVlOwogICAgICAgICAgICAgICAgaW1nLnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgICAgICBp",
    "bWcuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAgaW1nLnJheWNhc3RUYXJnZXQgPSBm",
    "YWxzZTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGljIGJvb2wgSXNQcm90",
    "ZWN0ZWRTZWF0Q2hyb21lKEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChpbWcg",
    "PT0gbnVsbCkgcmV0dXJuIGZhbHNlOwogICAgICAgICAgICBUcmFuc2Zvcm0gdCA9IGltZy50cmFu",
    "c2Zvcm07CiAgICAgICAgICAgIHdoaWxlICh0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIHN0cmluZyBuID0gdC5uYW1lOwogICAgICAgICAgICAgICAgaWYgKG4gPT0gVmlj",
    "dG9yeVN0YXJCYWRnZS5DaGlsZE5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJTdGFy",
    "SWNvbiIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJTdGFyQmciCiAgICAgICAgICAgICAg",
    "ICAgICAgfHwgbiA9PSBGYXZvcml0ZUhlYXJ0QmFkZ2UuQ2hpbGROYW1lCiAgICAgICAgICAgICAg",
    "ICAgICAgfHwgbiA9PSAiSGVhcnRJY29uIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIlBl",
    "d0hvdmVyUmltIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIlJpdmFscnlDb3ZlciIKICAg",
    "ICAgICAgICAgICAgICAgICB8fCBuID09ICJGcmllbmRDb3ZlciIKICAgICAgICAgICAgICAgICAg",
    "ICB8fCBuID09ICJTcHJpdGVMaW5rT3V0bGluZSIpCiAgICAgICAgICAgICAgICAgICAgcmV0dXJu",
    "IHRydWU7CiAgICAgICAgICAgICAgICB0ID0gdC5wYXJlbnQ7CiAgICAgICAgICAgIH0KICAgICAg",
    "ICAgICAgcmV0dXJuIGZhbHNlOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PnRpcDog",
    "c29tZXJzZXQtZ2FtZXBsYXktb3ZlcmhhdWwg4oCUIGJyaWVmIHJlZCBwZXcgZ2xpbnQgd2hlbiBh",
    "IHRoaWVmIHN0ZWFscy48L3N1bW1hcnk+CiAgICAgICAgLy8vIDxzdW1tYXJ5PnRpcDogc2VhdHZp",
    "ZXctY29tcGlsZS1zY29wZSDigJQgRmxhc2hUaGllZkdsaW50IG11c3Qgc3RheSBpbnNpZGUgUGFw",
    "ZXJEb2xsU2VhdFZpZXcsIG5vdCBNb2R1bGFyU3ByaXRlQW5pbWF0b3IuPC9zdW1tYXJ5PgogICAg",
    "ICAgIC8vLyA8c3VtbWFyeT50aXA6IGNodXJjaC1hbGxpYW5jZXMtZGljZSDigJQgcXVpY2tlciBy",
    "ZWQgdGhpZWYgZmxhc2g7IGNodXJjaCBwbGF5cyBvbmUgcmFuZG9tIHRoaWVmIGF0IGEgdGltZS48",
    "L3N1bW1hcnk+CiAgICAgICAgcHVibGljIGNvbnN0IGZsb2F0IFRoaWVmR2xpbnRTZWNvbmRzID0g",
    "MC4xMGY7CgogICAgICAgIHB1YmxpYyB2b2lkIEZsYXNoVGhpZWZHbGludCgpCiAgICAgICAgewog",
    "ICAgICAgICAgICBTdG9wQ29yb3V0aW5lKG5hbWVvZihUaGllZkdsaW50Um91dGluZSkpOwogICAg",
    "ICAgICAgICBTdGFydENvcm91dGluZShUaGllZkdsaW50Um91dGluZSgpKTsKICAgICAgICB9Cgog",
    "ICAgICAgIFN5c3RlbS5Db2xsZWN0aW9ucy5JRW51bWVyYXRvciBUaGllZkdsaW50Um91dGluZSgp",
    "CiAgICAgICAgewogICAgICAgICAgICAvLyBMYXllclNldCBpcyBhIHN0cnVjdDsgZG8gbm90IGNv",
    "bXBhcmUgaXQgdG8gbnVsbC4KICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJM",
    "YXllcnMoKTsKICAgICAgICAgICAgSW1hZ2UgdGFyZ2V0ID0gbGF5ZXJzLmJvZHkgIT0gbnVsbCA/",
    "IGxheWVycy5ib2R5IDogR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICBpZiAodGFy",
    "Z2V0ID09IG51bGwpIHlpZWxkIGJyZWFrOwogICAgICAgICAgICBDb2xvciBvcmlnID0gdGFyZ2V0",
    "LmNvbG9yOwogICAgICAgICAgICB0YXJnZXQuY29sb3IgPSBuZXcgQ29sb3IoMWYsIDAuMTVmLCAw",
    "LjEyZiwgMWYpOwogICAgICAgICAgICB5aWVsZCByZXR1cm4gbmV3IFdhaXRGb3JTZWNvbmRzUmVh",
    "bHRpbWUoVGhpZWZHbGludFNlY29uZHMpOwogICAgICAgICAgICBpZiAodGFyZ2V0ICE9IG51bGwp",
    "IHRhcmdldC5jb2xvciA9IG9yaWc7CiAgICAgICAgfQogICAgfQoKICAgIC8vLyA8c3VtbWFyeT4K",
    "ICAgIC8vLyBFbWJlZGRlZCBpbiBQYXBlckRvbGxTZWF0Vmlldy5jcyBzbyBGb3JjZSBTeW5jIGFs",
    "d2F5cyBsYW5kcyB0aGUgdHlwZSB3aXRoIGFuCiAgICAvLy8gQXRvbWljQ3JpdGljYWwgVUkgZmls",
    "ZS4gTmFtZWQgdGhpbiBNb25vU2NyaXB0IGF0IFBld1NlYXRIb3ZlckhpZ2hsaWdodC5jcyBiaW5k",
    "cyBzY2VuZS9wcmVmYWIgbV9TY3JpcHQuCiAgICAvLy8gdGlwOiBmaXgtY2h1cmNoLXJlY3J1aXQt",
    "aW5zcGVjdCDigJQgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLyB0aXA6IGZp",
    "eC1nYW1lbG9vcC1leGNlcHRpb24tY3MwMjQ2IOKAlCBUaXBMYWRkZXIgY29tcGFuaW9uIChHYW1l",
    "TG9vcCBDUzAyNDYpOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgIC8vLyB0aXA6",
    "IGZpeC1jaHVyY2gtYmFja2Ryb3Atc2VhdHMg4oCUIFRpcExhZGRlciBQYXBlckRvbGxTZWF0Vmll",
    "dyBob3N0IEZvcmNlT3ZlcndyaXRlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAg",
    "IC8vLyB0aXA6IGZpeC10aXBlc2NhcGUtc3luYy1wYWlyIOKAlCBTeW5jK1RpcEVzY2FwZSBwYWly",
    "IGNvbXBhbmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBm",
    "aXgtdGlwZXNjYXBlLWNoYXJkYnBhdGgtY3MwMTI4IOKAlCBUaXBFc2NhcGUgQ1MwMTI4IGNvbXBh",
    "bmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtbWVu",
    "dWxlc3MtY3MxNTI1IOKAlCBNZW51TGVzcyBDUzE1MjUgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KICAgIC8vLyB0aXA6IGZpeC1jaHVyY2gtbWlzc2luZy1zY3JpcHRz",
    "IOKAlCBlbXB0eSBzdHViIHByZXZpb3VzbHkg4oaSICJyZWZlcmVuY2VkIHNjcmlwdCAoVW5rbm93",
    "bikgb24gdGhpcyBCZWhhdmlvdXIgaXMgbWlzc2luZyEiLgogICAgLy8vIEhvdmVyL3NlbGVjdCA9",
    "IHRoaW4gZ29sZCBvdXRsaW5lIGZyYW1lIChub3QgYW4gb3BhcXVlIGZpbGwpIHNvIHRoZSBhdmF0",
    "YXIgc3RheXMgdmlzaWJsZS4KICAgIC8vLyA8L3N1bW1hcnk+CiAgICBbRGlzYWxsb3dNdWx0aXBs",
    "ZUNvbXBvbmVudF0KICAgIHB1YmxpYyBwYXJ0aWFsIGNsYXNzIFBld1NlYXRIb3ZlckhpZ2hsaWdo",
    "dCA6IE1vbm9CZWhhdmlvdXIsIElQb2ludGVyRW50ZXJIYW5kbGVyLCBJUG9pbnRlckV4aXRIYW5k",
    "bGVyLCBJUG9pbnRlckNsaWNrSGFuZGxlcgogICAgewogICAgICAgIGNvbnN0IHN0cmluZyBSaW1O",
    "YW1lID0gIlBld0hvdmVyUmltIjsKICAgICAgICBjb25zdCBzdHJpbmcgUml2YWxyeUNvdmVyTmFt",
    "ZSA9ICJSaXZhbHJ5Q292ZXIiOwogICAgICAgIGNvbnN0IGludCBPdXRsaW5lVGV4U2l6ZSA9IDMy",
    "OwogICAgICAgIGNvbnN0IGludCBPdXRsaW5lVGhpY2tuZXNzID0gMzsKICAgICAgICBzdGF0aWMg",
    "cmVhZG9ubHkgVmVjdG9yMyBIb3ZlclNjYWxlID0gbmV3IFZlY3RvcjMoMS4wNmYsIDEuMDZmLCAx",
    "Zik7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IENvbG9yIFJpbUlkbGUgPSBuZXcgQ29sb3IoMWYs",
    "IDAuOTJmLCAwLjQwZiwgMGYpOwogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBSaW1Ib3Zl",
    "ciA9IG5ldyBDb2xvcigxZiwgMC45MmYsIDAuMzVmLCAxZik7CiAgICAgICAgc3RhdGljIHJlYWRv",
    "bmx5IENvbG9yIFJpbVNlbGVjdGVkID0gbmV3IENvbG9yKDFmLCAwLjgyZiwgMC4yMGYsIDFmKTsK",
    "ICAgICAgICAvLyB0aXA6IHNwcml0ZS1odWctaGlnaGxpZ2h0IOKAlCBwdXJwbGUgYWxwaGEgb3V0",
    "bGluZSB0aGF0IGZvbGxvd3MgdGhlIGJvZHkgc3ByaXRlLgogICAgICAgIC8vIHRpcDogY2h1cmNo",
    "LWFsbGlhbmNlcy1kaWNlIOKAlCBzYW1lIHB1cnBsZSByaXZhbHJ5IC8gb3JhbmdlIGZyaWVuZCBy",
    "aW1zLCBxdWlldGVyIGFscGhhLgogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBSaXZhbHJ5",
    "Q292ZXJDb2xvciA9IG5ldyBDb2xvcigwLjU1ZiwgMC4xNmYsIDAuNzhmLCAwLjQ4Zik7CiAgICAg",
    "ICAgLy8gdGlwOiBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgb3JhbmdlIGFscGhhIG91dGxpbmUg",
    "dGhhdCBmb2xsb3dzIHRoZSBib2R5IHNwcml0ZS4KICAgICAgICAvLyB0aXA6IGNsZWFuLW9yYW5n",
    "ZS1oaWdobGlnaHQg4oCUIGNsZWFuZXIgYW1iZXItb3JhbmdlIGZyaWVuZCByaW07IGxlc3MgbmVv",
    "biB0aGFuIHRoZSBwcmlvciBtYXJrLgogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBGcmll",
    "bmRDb3ZlckNvbG9yID0gbmV3IENvbG9yKDAuNzhmLCAwLjUyZiwgMC4yOGYsIDAuNDBmKTsKICAg",
    "ICAgICBjb25zdCBzdHJpbmcgRnJpZW5kQ292ZXJOYW1lID0gIkZyaWVuZENvdmVyIjsKICAgICAg",
    "ICBjb25zdCBzdHJpbmcgU3ByaXRlTGlua091dGxpbmVOYW1lID0gIlNwcml0ZUxpbmtPdXRsaW5l",
    "IjsKICAgICAgICBjb25zdCBpbnQgQWxwaGFPdXRsaW5lUmFkaXVzID0gMTsKICAgICAgICBjb25z",
    "dCBmbG9hdCBBbHBoYU9wYXF1ZSA9IDAuMTJmOwoKICAgICAgICBzdGF0aWMgU3ByaXRlIHNfb3V0",
    "bGluZVNwcml0ZTsKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgRGljdGlvbmFyeTxzdHJpbmcsIFNw",
    "cml0ZT4gc19hbHBoYU91dGxpbmVzID0gbmV3IERpY3Rpb25hcnk8c3RyaW5nLCBTcHJpdGU+KCk7",
    "CgogICAgICAgIEltYWdlIHJpbTsKICAgICAgICBJbWFnZSByaXZhbHJ5Q292ZXI7CiAgICAgICAg",
    "SW1hZ2UgZnJpZW5kQ292ZXI7CiAgICAgICAgaW50IGxhc3RMaW5rU291cmNlSGFzaDsKICAgICAg",
    "ICBWZWN0b3IzIGJhc2VTY2FsZSA9IFZlY3RvcjMub25lOwogICAgICAgIGJvb2wgaG92ZXJpbmc7",
    "CiAgICAgICAgYm9vbCBtZW51TG9ja2VkOwogICAgICAgIGJvb2wga2V5Ym9hcmRGb2N1c2VkOwog",
    "ICAgICAgIGJvb2wgb2NjdXBpZWQgPSB0cnVlOwogICAgICAgIGJvb2wgcml2YWxyeUNvdmVyZWQ7",
    "CiAgICAgICAgYm9vbCBmcmllbmRDb3ZlcmVkOwogICAgICAgIFJlY3J1aXRJbnN0YW5jZSBib3Vu",
    "ZFJlY3J1aXQ7CiAgICAgICAgQWN0aW9uIG9uSG92ZXJJbmZvOwogICAgICAgIEFjdGlvbiBvblJp",
    "Z2h0Q2xpY2s7CgogICAgICAgIHB1YmxpYyBzdGF0aWMgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IEVu",
    "c3VyZSgKICAgICAgICAgICAgR2FtZU9iamVjdCBnbywKICAgICAgICAgICAgYm9vbCBpc09jY3Vw",
    "aWVkLAogICAgICAgICAgICBBY3Rpb24gb25Ib3ZlckluZm8gPSBudWxsLAogICAgICAgICAgICBB",
    "Y3Rpb24gb25SaWdodENsaWNrID0gbnVsbCkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChnbyA9",
    "PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgdmFyIGggPSBnby5HZXRDb21wb25lbnQ8",
    "UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpOwogICAgICAgICAgICBpZiAoaCA9PSBudWxsKSBoID0g",
    "Z28uQWRkQ29tcG9uZW50PFBld1NlYXRIb3ZlckhpZ2hsaWdodD4oKTsKICAgICAgICAgICAgaC5D",
    "b25maWd1cmUoaXNPY2N1cGllZCwgb25Ib3ZlckluZm8sIG9uUmlnaHRDbGljayk7CiAgICAgICAg",
    "ICAgIHJldHVybiBoOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgQ29uZmlndXJlKGJv",
    "b2wgaXNPY2N1cGllZCwgQWN0aW9uIG9uSG92ZXJJbmZvID0gbnVsbCwgQWN0aW9uIG9uUmlnaHRD",
    "bGljayA9IG51bGwpCiAgICAgICAgewogICAgICAgICAgICBvY2N1cGllZCA9IGlzT2NjdXBpZWQ7",
    "CiAgICAgICAgICAgIHRoaXMub25Ib3ZlckluZm8gPSBvbkhvdmVySW5mbzsKICAgICAgICAgICAg",
    "dGhpcy5vblJpZ2h0Q2xpY2sgPSBvblJpZ2h0Q2xpY2s7CiAgICAgICAgICAgIGlmICghaG92ZXJp",
    "bmcgJiYgIW1lbnVMb2NrZWQgJiYgIWtleWJvYXJkRm9jdXNlZCkgYmFzZVNjYWxlID0gdHJhbnNm",
    "b3JtLmxvY2FsU2NhbGU7CiAgICAgICAgICAgIEVuc3VyZVJpbSgpOwogICAgICAgICAgICBBcHBs",
    "eVZpc3VhbCgpOwogICAgICAgICAgICBpZiAoIW9jY3VwaWVkKQogICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICBob3ZlcmluZyA9IGZhbHNlOwogICAgICAgICAgICAgICAgbWVudUxvY2tlZCA9",
    "IGZhbHNlOwogICAgICAgICAgICAgICAga2V5Ym9hcmRGb2N1c2VkID0gZmFsc2U7CiAgICAgICAg",
    "ICAgICAgICByaXZhbHJ5Q292ZXJlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAgZnJpZW5kQ292",
    "ZXJlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAgYm91bmRSZWNydWl0ID0gbnVsbDsKICAgICAg",
    "ICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gYmFzZVNjYWxlOwogICAgICAgICAgICAg",
    "ICAgQXBwbHlSaXZhbHJ5Q292ZXIoKTsKICAgICAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIo",
    "KTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PnRpcDogcml2",
    "YWxyeS1oaWdobGlnaHQg4oCUIGNodXJjaC93YXJiYW5kIHZpZXdzIHJlbWVtYmVyIHdobyB0aGlz",
    "IGNocm9tZSBiZWxvbmdzIHRvLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kUmVj",
    "cnVpdChSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCkKICAgICAgICB7CiAgICAgICAgICAgIGJvdW5k",
    "UmVjcnVpdCA9IHJlY3J1aXQ7CiAgICAgICAgICAgIFJlZnJlc2hMaW5rSGlnaGxpZ2h0KCk7CiAg",
    "ICAgICAgfQoKICAgICAgICBwdWJsaWMgUmVjcnVpdEluc3RhbmNlIEJvdW5kUmVjcnVpdCA9PiBi",
    "b3VuZFJlY3J1aXQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gdGlwOiBzcHJp",
    "dGUtaHVnLWhpZ2hsaWdodCDigJQgcHVycGxlIGFscGhhIG91dGxpbmUgdGhhdCBodWdzIHRoZSBi",
    "b2R5IHNwcml0ZSB3aGlsZQogICAgICAgIC8vLyB0aGlzIHVuaXQgaXMgYSBsaXZlIHJpdmFsIG9m",
    "IHRoZSBzZWxlY3RlZCBjaHVyY2ggb3Igd2FyYmFuZCB1bml0LiBObyBwZXctcmVjdGFuZ2xlIGJv",
    "eC4KICAgICAgICAvLy8gU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAgICAgLy8v",
    "IDwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBTZXRSaXZhbHJ5Q292ZXIoYm9vbCBjb3Zl",
    "cmVkKQogICAgICAgIHsKICAgICAgICAgICAgcml2YWxyeUNvdmVyZWQgPSBjb3ZlcmVkICYmIG9j",
    "Y3VwaWVkOwogICAgICAgICAgICBpZiAocml2YWxyeUNvdmVyZWQpIGZyaWVuZENvdmVyZWQgPSBm",
    "YWxzZTsKICAgICAgICAgICAgQXBwbHlSaXZhbHJ5Q292ZXIoKTsKICAgICAgICAgICAgQXBwbHlG",
    "cmllbmRDb3ZlcigpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIGJvb2wgSXNSaXZhbHJ5Q292",
    "ZXJlZCA9PiByaXZhbHJ5Q292ZXJlZDsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8v",
    "LyB0aXA6IG5lZ290aWF0ZS1icmliZSAvIHNwcml0ZS1odWctaGlnaGxpZ2h0IOKAlCBvcmFuZ2Ug",
    "YWxwaGEgb3V0bGluZSB0aGF0IGh1Z3MgdGhlIGJvZHkgc3ByaXRlLgogICAgICAgIC8vLyB0aXA6",
    "IGNsZWFuLW9yYW5nZS1oaWdobGlnaHQg4oCUIHF1aWV0ZXIgY2xlYW5lciBvcmFuZ2UgcmltIGFy",
    "b3VuZCB0aGUgc3ByaXRlLCBub3QgYSBmaWxsZWQgYm94LgogICAgICAgIC8vLyBSaXZhbCBwdXJw",
    "bGUgd2lucyBpZiBib3RoIHdvdWxkIGFwcGx5LiBObyBwZXctcmVjdGFuZ2xlIGJveC4KICAgICAg",
    "ICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFNldEZyaWVuZENvdmVyKGJvb2wg",
    "Y292ZXJlZCkKICAgICAgICB7CiAgICAgICAgICAgIGZyaWVuZENvdmVyZWQgPSBjb3ZlcmVkICYm",
    "IG9jY3VwaWVkICYmICFyaXZhbHJ5Q292ZXJlZDsKICAgICAgICAgICAgQXBwbHlGcmllbmRDb3Zl",
    "cigpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIGJvb2wgSXNGcmllbmRDb3ZlcmVkID0+IGZy",
    "aWVuZENvdmVyZWQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT5SZWJ1aWxkIHJpdmFscnkvZnJpZW5k",
    "IGFydCBhZnRlciB0aGUgYm9keSBvciBmYWNlIHNwcml0ZSBjaGFuZ2VzLjwvc3VtbWFyeT4KICAg",
    "ICAgICBwdWJsaWMgdm9pZCBSZWZyZXNoTGlua0hpZ2hsaWdodCgpCiAgICAgICAgewogICAgICAg",
    "ICAgICBsYXN0TGlua1NvdXJjZUhhc2ggPSAwOwogICAgICAgICAgICBBcHBseVJpdmFscnlDb3Zl",
    "cigpOwogICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgfQoKICAgICAgICAv",
    "Ly8gPHN1bW1hcnk+S2VlcCBwZXcvYXZhdGFyIGhpZ2hsaWdodCB3aGlsZSB0aGUgTE1CIHVuaXQg",
    "c3RhdHMgbWVudSBpcyBvcGVuLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBTZXRNZW51",
    "TG9ja2VkKGJvb2wgbG9ja2VkKQogICAgICAgIHsKICAgICAgICAgICAgbWVudUxvY2tlZCA9IGxv",
    "Y2tlZCAmJiBvY2N1cGllZDsKICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAgICAgICB9Cgog",
    "ICAgICAgIHB1YmxpYyBib29sIElzTWVudUxvY2tlZCA9PiBtZW51TG9ja2VkOwoKICAgICAgICAv",
    "Ly8gPHN1bW1hcnk+CiAgICAgICAgLy8vIHRpcDoga2V5Ym9hcmQtc2VsZWN0b3Ig4oCUIFdBU0Qv",
    "YXJyb3dzIG1vdmUgcGV3IGZvY3VzIChtb3VzZSBob3ZlciBzdGlsbCB3b3JrcykuCiAgICAgICAg",
    "Ly8vIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgIC8vLyA8L3N1bW1hcnk+",
    "CiAgICAgICAgcHVibGljIHZvaWQgU2V0S2V5Ym9hcmRGb2N1c2VkKGJvb2wgZm9jdXNlZCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIGtleWJvYXJkRm9jdXNlZCA9IGZvY3VzZWQgJiYgb2NjdXBpZWQ7",
    "CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgYm9v",
    "bCBJc0tleWJvYXJkRm9jdXNlZCA9PiBrZXlib2FyZEZvY3VzZWQ7CgogICAgICAgIHB1YmxpYyBi",
    "b29sIElzSG92ZXJpbmcgPT4gaG92ZXJpbmc7CgogICAgICAgIGJvb2wgQ2FuUmVvcmRlclNlYXRT",
    "aWJsaW5ncygpCiAgICAgICAgewogICAgICAgICAgICBpZiAoIWlzQWN0aXZlQW5kRW5hYmxlZCkg",
    "cmV0dXJuIGZhbHNlOwogICAgICAgICAgICBpZiAoIWdhbWVPYmplY3QuYWN0aXZlSW5IaWVyYXJj",
    "aHkpIHJldHVybiBmYWxzZTsKICAgICAgICAgICAgVHJhbnNmb3JtIHAgPSB0cmFuc2Zvcm0ucGFy",
    "ZW50OwogICAgICAgICAgICBpZiAocCAhPSBudWxsICYmICFwLmdhbWVPYmplY3QuYWN0aXZlSW5I",
    "aWVyYXJjaHkpIHJldHVybiBmYWxzZTsKICAgICAgICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAg",
    "fQoKICAgICAgICB2b2lkIEVuc3VyZVJpbSgpCiAgICAgICAgewogICAgICAgICAgICBpZiAocmlt",
    "ID09IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBleGlzdGluZyA9IHRy",
    "YW5zZm9ybS5GaW5kKFJpbU5hbWUpOwogICAgICAgICAgICAgICAgaWYgKGV4aXN0aW5nICE9IG51",
    "bGwpCiAgICAgICAgICAgICAgICAgICAgcmltID0gZXhpc3RpbmcuR2V0Q29tcG9uZW50PEltYWdl",
    "PigpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGlmIChyaW0gPT0gbnVsbCkKICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgdmFyIGdvID0gbmV3IEdhbWVPYmplY3QoUmltTmFtZSwgdHlw",
    "ZW9mKFJlY3RUcmFuc2Zvcm0pLCB0eXBlb2YoSW1hZ2UpKTsKICAgICAgICAgICAgICAgIGdvLnRy",
    "YW5zZm9ybS5TZXRQYXJlbnQodHJhbnNmb3JtLCBmYWxzZSk7CiAgICAgICAgICAgICAgICAvLyBC",
    "ZWhpbmQgYm9keSBhcnQ6IGJvcmRlciBzaXRzIGluIHRoZSA2cHggaGFsbyBvdXRzaWRlIHRoZSBz",
    "cHJpdGUgcmVjdC4KICAgICAgICAgICAgICAgIGdvLnRyYW5zZm9ybS5TZXRBc0ZpcnN0U2libGlu",
    "ZygpOwogICAgICAgICAgICAgICAgdmFyIHJ0ID0gZ28uR2V0Q29tcG9uZW50PFJlY3RUcmFuc2Zv",
    "cm0+KCk7CiAgICAgICAgICAgICAgICBydC5hbmNob3JNaW4gPSBWZWN0b3IyLnplcm87CiAgICAg",
    "ICAgICAgICAgICBydC5hbmNob3JNYXggPSBWZWN0b3IyLm9uZTsKICAgICAgICAgICAgICAgIHJ0",
    "Lm9mZnNldE1pbiA9IG5ldyBWZWN0b3IyKC02ZiwgLTZmKTsKICAgICAgICAgICAgICAgIHJ0Lm9m",
    "ZnNldE1heCA9IG5ldyBWZWN0b3IyKDZmLCA2Zik7CiAgICAgICAgICAgICAgICByaW0gPSBnby5H",
    "ZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIC8vIFVwZ3Jh",
    "ZGUgbGVnYWN5IHNvbGlkLWZpbGwgcmltcyDihpIgc2xpY2VkIG91dGxpbmUgKHRyYW5zcGFyZW50",
    "IGNlbnRlcikuCiAgICAgICAgICAgIEFwcGx5T3V0bGluZVN0eWxlKHJpbSk7CiAgICAgICAgICAg",
    "IHJpbS5lbmFibGVkID0gb2NjdXBpZWQ7CiAgICAgICAgICAgIHJpbS5yYXljYXN0VGFyZ2V0ID0g",
    "ZmFsc2U7CiAgICAgICAgICAgIGlmIChyaW0uY29sb3IuYSA+IDAuMDFmICYmICFob3ZlcmluZyAm",
    "JiAhbWVudUxvY2tlZCAmJiAha2V5Ym9hcmRGb2N1c2VkKQogICAgICAgICAgICAgICAgcmltLmNv",
    "bG9yID0gUmltSWRsZTsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyB2b2lkIEFwcGx5T3V0bGlu",
    "ZVN0eWxlKEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCkg",
    "cmV0dXJuOwogICAgICAgICAgICBpbWcuc3ByaXRlID0gR2V0T3V0bGluZVNwcml0ZSgpOwogICAg",
    "ICAgICAgICBpbWcudHlwZSA9IEltYWdlLlR5cGUuU2xpY2VkOwogICAgICAgICAgICBpbWcucHJl",
    "c2VydmVBc3BlY3QgPSBmYWxzZTsKICAgICAgICAgICAgaW1nLmZpbGxDZW50ZXIgPSBmYWxzZTsg",
    "Ly8gYmVsdC1hbmQtc3VzcGVuZGVyczogbmV2ZXIgcGFpbnQgb3BhcXVlIGNlbnRlcgogICAgICAg",
    "ICAgICBpbWcucGl4ZWxzUGVyVW5pdE11bHRpcGxpZXIgPSAxZjsKICAgICAgICB9CgogICAgICAg",
    "IC8vLyA8c3VtbWFyeT5SdW50aW1lIDktc2xpY2Ugd2hpdGUgYm9yZGVyOyB0aW50ZWQgdmlhIElt",
    "YWdlLmNvbG9yLiBDZW50ZXIgc3RheXMgY2xlYXIuPC9zdW1tYXJ5PgogICAgICAgIHN0YXRpYyBT",
    "cHJpdGUgR2V0T3V0bGluZVNwcml0ZSgpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc19vdXRs",
    "aW5lU3ByaXRlICE9IG51bGwpIHJldHVybiBzX291dGxpbmVTcHJpdGU7CgogICAgICAgICAgICB2",
    "YXIgdGV4ID0gbmV3IFRleHR1cmUyRChPdXRsaW5lVGV4U2l6ZSwgT3V0bGluZVRleFNpemUsIFRl",
    "eHR1cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "bmFtZSA9ICJQZXdIb3Zlck91dGxpbmVUZXgiLAogICAgICAgICAgICAgICAgZmlsdGVyTW9kZSA9",
    "IEZpbHRlck1vZGUuQmlsaW5lYXIsCiAgICAgICAgICAgICAgICB3cmFwTW9kZSA9IFRleHR1cmVX",
    "cmFwTW9kZS5DbGFtcCwKICAgICAgICAgICAgICAgIGhpZGVGbGFncyA9IEhpZGVGbGFncy5IaWRl",
    "QW5kRG9udFNhdmUKICAgICAgICAgICAgfTsKCiAgICAgICAgICAgIHZhciBjbGVhciA9IG5ldyBD",
    "b2xvcigxZiwgMWYsIDFmLCAwZik7CiAgICAgICAgICAgIHZhciBzb2xpZCA9IENvbG9yLndoaXRl",
    "OwogICAgICAgICAgICBpbnQgdCA9IE91dGxpbmVUaGlja25lc3M7CiAgICAgICAgICAgIGZvciAo",
    "aW50IHkgPSAwOyB5IDwgT3V0bGluZVRleFNpemU7IHkrKykKICAgICAgICAgICAgewogICAgICAg",
    "ICAgICAgICAgZm9yIChpbnQgeCA9IDA7IHggPCBPdXRsaW5lVGV4U2l6ZTsgeCsrKQogICAgICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIGJvb2wgZWRnZSA9IHggPCB0IHx8IHkgPCB0",
    "IHx8IHggPj0gT3V0bGluZVRleFNpemUgLSB0IHx8IHkgPj0gT3V0bGluZVRleFNpemUgLSB0Owog",
    "ICAgICAgICAgICAgICAgICAgIHRleC5TZXRQaXhlbCh4LCB5LCBlZGdlID8gc29saWQgOiBjbGVh",
    "cik7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgIH0KICAgICAgICAgICAgdGV4LkFwcGx5",
    "KGZhbHNlLCBmYWxzZSk7IC8vIGtlZXAgcmVhZGFibGUgZm9yIFNwcml0ZS5DcmVhdGUKCiAgICAg",
    "ICAgICAgIC8vIGJvcmRlciA9IEwvQi9SL1QgaW4gcGl4ZWxzIGZvciBJbWFnZS5UeXBlLlNsaWNl",
    "ZAogICAgICAgICAgICBzX291dGxpbmVTcHJpdGUgPSBTcHJpdGUuQ3JlYXRlKAogICAgICAgICAg",
    "ICAgICAgdGV4LAogICAgICAgICAgICAgICAgbmV3IFJlY3QoMGYsIDBmLCBPdXRsaW5lVGV4U2l6",
    "ZSwgT3V0bGluZVRleFNpemUpLAogICAgICAgICAgICAgICAgbmV3IFZlY3RvcjIoMC41ZiwgMC41",
    "ZiksCiAgICAgICAgICAgICAgICAxMDBmLAogICAgICAgICAgICAgICAgMCwKICAgICAgICAgICAg",
    "ICAgIFNwcml0ZU1lc2hUeXBlLkZ1bGxSZWN0LAogICAgICAgICAgICAgICAgbmV3IFZlY3RvcjQo",
    "dCwgdCwgdCwgdCkpOwogICAgICAgICAgICBzX291dGxpbmVTcHJpdGUubmFtZSA9ICJQZXdIb3Zl",
    "ck91dGxpbmUiOwogICAgICAgICAgICByZXR1cm4gc19vdXRsaW5lU3ByaXRlOwogICAgICAgIH0K",
    "CiAgICAgICAgcHVibGljIHZvaWQgT25Qb2ludGVyRW50ZXIoUG9pbnRlckV2ZW50RGF0YSBldmVu",
    "dERhdGEpCiAgICAgICAgewogICAgICAgICAgICBpZiAoIW9jY3VwaWVkKSByZXR1cm47CiAgICAg",
    "ICAgICAgIGhvdmVyaW5nID0gdHJ1ZTsKICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAgICAg",
    "ICAgICAgLy8gQm90dG9tIGRpYWxvZ3VlIG9ubHkg4oCUIG5ldmVyIG9wZW5zIHNlbGVjdGlvbiBt",
    "ZW51IC8gbmV2ZXIgbG9ja3MgaGlyZSBzZWxlY3QuCiAgICAgICAgICAgIG9uSG92ZXJJbmZvPy5J",
    "bnZva2UoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIE9uUG9pbnRlckV4aXQoUG9p",
    "bnRlckV2ZW50RGF0YSBldmVudERhdGEpCiAgICAgICAgewogICAgICAgICAgICBob3ZlcmluZyA9",
    "IGZhbHNlOwogICAgICAgICAgICAvLyBNZW51IGxvY2sga2VlcHMgcmltL3NjYWxlIHdoaWxlIHN0",
    "YXRzIHBhbmVsIGlzIG9wZW4gKExNQiBzZWxlY3QpLgogICAgICAgICAgICBBcHBseVZpc3VhbCgp",
    "OwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgT25Qb2ludGVyQ2xpY2soUG9pbnRlckV2",
    "ZW50RGF0YSBldmVudERhdGEpCiAgICAgICAgewogICAgICAgICAgICBpZiAoIW9jY3VwaWVkKSBy",
    "ZXR1cm47CiAgICAgICAgICAgIGlmIChldmVudERhdGEgIT0gbnVsbCAmJiBldmVudERhdGEuYnV0",
    "dG9uID09IFBvaW50ZXJFdmVudERhdGEuSW5wdXRCdXR0b24uUmlnaHQpCiAgICAgICAgICAgICAg",
    "ICBvblJpZ2h0Q2xpY2s/Lkludm9rZSgpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBPbkRpc2Fi",
    "bGUoKQogICAgICAgIHsKICAgICAgICAgICAgaG92ZXJpbmcgPSBmYWxzZTsKICAgICAgICAgICAg",
    "Ly8gS2VlcCBtZW51TG9ja2VkIHNvIHJlLWVuYWJsZSBhZnRlciBicmllZiBkaXNhYmxlIHN0aWxs",
    "IHNob3dzIHNlbGVjdGlvbi4KICAgICAgICAgICAgLy8gU2tpcCBBcHBseVZpc3VhbCBzaWJsaW5n",
    "IGNoYW5nZXMg4oCUIFJpdmFscnlDb3ZlciAvIFBld0hvdmVyUmltIFNldEFzTGFzdFNpYmxpbmcK",
    "ICAgICAgICAgICAgLy8gdGhyb3dzIHdoaWxlIHRoZSBzZWF0IChvciBwYXJlbnQpIGlzIGRlYWN0",
    "aXZhdGluZyBvbiBxdWl0LgogICAgICAgICAgICBpZiAoIUNhblJlb3JkZXJTZWF0U2libGluZ3Mo",
    "KSkKICAgICAgICAgICAgICAgIHJldHVybjsKICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAg",
    "ICAgICB9CgogICAgICAgIHZvaWQgQXBwbHlWaXN1YWwoKQogICAgICAgIHsKICAgICAgICAgICAg",
    "RW5zdXJlUmltKCk7CiAgICAgICAgICAgIGJvb2wgbGl0ID0gb2NjdXBpZWQgJiYgKGhvdmVyaW5n",
    "IHx8IG1lbnVMb2NrZWQgfHwga2V5Ym9hcmRGb2N1c2VkKTsKICAgICAgICAgICAgaWYgKHJpbSAh",
    "PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICByaW0uZW5hYmxlZCA9IG9jY3Vw",
    "aWVkOwogICAgICAgICAgICAgICAgaWYgKCFsaXQpIHJpbS5jb2xvciA9IFJpbUlkbGU7CiAgICAg",
    "ICAgICAgICAgICBlbHNlIHJpbS5jb2xvciA9IG1lbnVMb2NrZWQgPyBSaW1TZWxlY3RlZCA6IFJp",
    "bUhvdmVyOwogICAgICAgICAgICAgICAgaWYgKGJvdW5kUmVjcnVpdCAhPSBudWxsICYmIERyYWZ0",
    "Q2FwUmV3YXJkcy5Jc0JvdW50eVNlYXQoYm91bmRSZWNydWl0KSkKICAgICAgICAgICAgICAgICAg",
    "ICByaW0uY29sb3IgPSBuZXcgQ29sb3IoMWYsIDAuODJmLCAwLjE4ZiwgMC45NWYpOwogICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gbGl0ID8gSG92ZXJTY2Fs",
    "ZSA6IGJhc2VTY2FsZTsKICAgICAgICAgICAgQXBwbHlSaXZhbHJ5Q292ZXIoKTsKICAgICAgICAg",
    "ICAgQXBwbHlGcmllbmRDb3ZlcigpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBIaWRlTGVnYWN5",
    "U2VhdEJveGVzKCkKICAgICAgICB7CiAgICAgICAgICAgIEhpZGVOYW1lZENvdmVyKFJpdmFscnlD",
    "b3Zlck5hbWUsIHJlZiByaXZhbHJ5Q292ZXIpOwogICAgICAgICAgICBIaWRlTmFtZWRDb3ZlcihG",
    "cmllbmRDb3Zlck5hbWUsIHJlZiBmcmllbmRDb3Zlcik7CiAgICAgICAgfQoKICAgICAgICB2b2lk",
    "IEhpZGVOYW1lZENvdmVyKHN0cmluZyBjaGlsZE5hbWUsIHJlZiBJbWFnZSBjb3ZlcikKICAgICAg",
    "ICB7CiAgICAgICAgICAgIGlmIChjb3ZlciA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICB2YXIgZXhpc3RpbmcgPSB0cmFuc2Zvcm0uRmluZChjaGlsZE5hbWUpOwogICAgICAg",
    "ICAgICAgICAgaWYgKGV4aXN0aW5nICE9IG51bGwpIGNvdmVyID0gZXhpc3RpbmcuR2V0Q29tcG9u",
    "ZW50PEltYWdlPigpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGlmIChjb3ZlciA9PSBudWxs",
    "KSByZXR1cm47CiAgICAgICAgICAgIGNvdmVyLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAg",
    "Y292ZXIuZ2FtZU9iamVjdC5TZXRBY3RpdmUoZmFsc2UpOwogICAgICAgIH0KCiAgICAgICAgdm9p",
    "ZCBBcHBseVJpdmFscnlDb3ZlcigpCiAgICAgICAgewogICAgICAgICAgICBIaWRlTGVnYWN5U2Vh",
    "dEJveGVzKCk7CiAgICAgICAgICAgIEFwcGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCk7CiAgICAgICAg",
    "fQoKICAgICAgICB2b2lkIEFwcGx5RnJpZW5kQ292ZXIoKQogICAgICAgIHsKICAgICAgICAgICAg",
    "SGlkZUxlZ2FjeVNlYXRCb3hlcygpOwogICAgICAgICAgICBBcHBseVNwcml0ZUh1Z0hpZ2hsaWdo",
    "dCgpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBMYXRlVXBkYXRlKCkKICAgICAgICB7CiAgICAg",
    "ICAgICAgIGlmICghb2NjdXBpZWQgfHwgKCFyaXZhbHJ5Q292ZXJlZCAmJiAhZnJpZW5kQ292ZXJl",
    "ZCkpIHJldHVybjsKICAgICAgICAgICAgaW50IGhhc2ggPSBDb21wdXRlTGlua1NvdXJjZUhhc2go",
    "KTsKICAgICAgICAgICAgaWYgKGhhc2ggIT0gbGFzdExpbmtTb3VyY2VIYXNoKQogICAgICAgICAg",
    "ICAgICAgQXBwbHlTcHJpdGVIdWdIaWdobGlnaHQoKTsKICAgICAgICB9CgogICAgICAgIC8vLyA8",
    "c3VtbWFyeT4KICAgICAgICAvLy8gdGlwOiBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgcGFpbnQg",
    "cHVycGxlL29yYW5nZSBmcm9tIGJvZHkgKGFuZCB2aXNpYmxlIGxheWVyKSBhbHBoYS4KICAgICAg",
    "ICAvLy8gTWlzc2luZyBzcHJpdGUgZmFsbHMgYmFjayB0byBhIHRpZ2h0IG91dGxpbmUgb2YgdGhl",
    "IGRyYXduIGJvZHkgcmVjdC4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHZvaWQgQXBw",
    "bHlTcHJpdGVIdWdIaWdobGlnaHQoKQogICAgICAgIHsKICAgICAgICAgICAgSGlkZUxlZ2FjeVNl",
    "YXRCb3hlcygpOwogICAgICAgICAgICBib29sIHNob3dSaXZhbCA9IG9jY3VwaWVkICYmIHJpdmFs",
    "cnlDb3ZlcmVkOwogICAgICAgICAgICBib29sIHNob3dGcmllbmQgPSBvY2N1cGllZCAmJiBmcmll",
    "bmRDb3ZlcmVkICYmICFyaXZhbHJ5Q292ZXJlZDsKICAgICAgICAgICAgQ29sb3IgY29sb3IgPSBz",
    "aG93Uml2YWwgPyBSaXZhbHJ5Q292ZXJDb2xvciA6IEZyaWVuZENvdmVyQ29sb3I7CiAgICAgICAg",
    "ICAgIHZhciBzb3VyY2VzID0gQ29sbGVjdFZpc2libGVCb2R5SW1hZ2VzKCk7CiAgICAgICAgICAg",
    "IHZhciB1c2VkID0gbmV3IEhhc2hTZXQ8SW1hZ2U+KCk7CgogICAgICAgICAgICBpZiAoc2hvd1Jp",
    "dmFsIHx8IHNob3dGcmllbmQpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZvciAoaW50",
    "IGkgPSAwOyBpIDwgc291cmNlcy5Db3VudDsgaSsrKQogICAgICAgICAgICAgICAgewogICAgICAg",
    "ICAgICAgICAgICAgIEltYWdlIHNyYyA9IHNvdXJjZXNbaV07CiAgICAgICAgICAgICAgICAgICAg",
    "aWYgKHNyYyA9PSBudWxsKSBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICBJbWFnZSBvdXRs",
    "aW5lID0gRW5zdXJlU3ByaXRlTGlua091dGxpbmUoc3JjKTsKICAgICAgICAgICAgICAgICAgICBp",
    "ZiAob3V0bGluZSA9PSBudWxsKSBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICB1c2VkLkFk",
    "ZChvdXRsaW5lKTsKICAgICAgICAgICAgICAgICAgICBQYWludFNwcml0ZUh1ZyhzcmMsIG91dGxp",
    "bmUsIGNvbG9yKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgfQoKICAgICAgICAgICAg",
    "SGlkZVVudXNlZFNwcml0ZUxpbmtPdXRsaW5lcyh1c2VkKTsKICAgICAgICAgICAgbGFzdExpbmtT",
    "b3VyY2VIYXNoID0gQ29tcHV0ZUxpbmtTb3VyY2VIYXNoKCk7CiAgICAgICAgICAgIGlmIChDYW5S",
    "ZW9yZGVyU2VhdFNpYmxpbmdzKCkpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBy",
    "aW1UZiA9IHRyYW5zZm9ybS5GaW5kKFJpbU5hbWUpOwogICAgICAgICAgICAgICAgaWYgKHJpbVRm",
    "ICE9IG51bGwpIHJpbVRmLlNldEFzTGFzdFNpYmxpbmcoKTsKICAgICAgICAgICAgfQogICAgICAg",
    "IH0KCiAgICAgICAgTGlzdDxJbWFnZT4gQ29sbGVjdFZpc2libGVCb2R5SW1hZ2VzKCkKICAgICAg",
    "ICB7CiAgICAgICAgICAgIHZhciBsaXN0ID0gbmV3IExpc3Q8SW1hZ2U+KDQpOwogICAgICAgICAg",
    "ICB2YXIgc2VhdCA9IEdldENvbXBvbmVudDxQYXBlckRvbGxTZWF0Vmlldz4oKTsKICAgICAgICAg",
    "ICAgaWYgKHNlYXQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgQWRkVmlz",
    "aWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0LmJvZHlMYXllcik7CiAgICAgICAgICAgICAgICBBZGRW",
    "aXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQub3V0Zml0TGF5ZXIpOwogICAgICAgICAgICAgICAg",
    "QWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0LmhlYWRMYXllcik7CiAgICAgICAgICAgICAg",
    "ICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQucHJvcExheWVyKTsKICAgICAgICAgICAg",
    "ICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5tb29kTGF5ZXIpOwogICAgICAgICAg",
    "ICAgICAgLy8gTWlzc2luZyBzcHJpdGUgc3RpbGwgaHVncyB0aGUgYm9keSBsYXllciByZWN0LCBu",
    "ZXZlciB0aGUgcGV3IHJvb3QuCiAgICAgICAgICAgICAgICBpZiAobGlzdC5Db3VudCA9PSAwICYm",
    "IHNlYXQuYm9keUxheWVyICE9IG51bGwgJiYgIUlzTGlua0Nocm9tZUltYWdlKHNlYXQuYm9keUxh",
    "eWVyKSkKICAgICAgICAgICAgICAgICAgICBsaXN0LkFkZChzZWF0LmJvZHlMYXllcik7CiAgICAg",
    "ICAgICAgICAgICByZXR1cm4gbGlzdDsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgQWRkVmlz",
    "aWJsZUJvZHlJbWFnZShsaXN0LCBHZXRDb21wb25lbnQ8SW1hZ2U+KCkpOwogICAgICAgICAgICB2",
    "YXIgY2hpbGRyZW4gPSBHZXRDb21wb25lbnRzSW5DaGlsZHJlbjxJbWFnZT4odHJ1ZSk7CiAgICAg",
    "ICAgICAgIGlmIChjaGlsZHJlbiAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICBmb3IgKGludCBpID0gMDsgaSA8IGNoaWxkcmVuLkxlbmd0aDsgaSsrKQogICAgICAgICAgICAg",
    "ICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgY2hpbGRyZW5baV0pOwogICAgICAgICAg",
    "ICB9CiAgICAgICAgICAgIGlmIChsaXN0LkNvdW50ID09IDApCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIHZhciBob3N0ID0gR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICAg",
    "ICAgaWYgKGhvc3QgIT0gbnVsbCAmJiAhSXNMaW5rQ2hyb21lSW1hZ2UoaG9zdCkpCiAgICAgICAg",
    "ICAgICAgICAgICAgbGlzdC5BZGQoaG9zdCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcmV0",
    "dXJuIGxpc3Q7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgdm9pZCBBZGRWaXNpYmxlQm9keUlt",
    "YWdlKExpc3Q8SW1hZ2U+IGxpc3QsIEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAgICAgIGlm",
    "IChpbWcgPT0gbnVsbCB8fCAhaW1nLmVuYWJsZWQgfHwgaW1nLnNwcml0ZSA9PSBudWxsKSByZXR1",
    "cm47CiAgICAgICAgICAgIGlmIChJc0xpbmtDaHJvbWVJbWFnZShpbWcpKSByZXR1cm47CiAgICAg",
    "ICAgICAgIGlmIChsaXN0LkNvbnRhaW5zKGltZykpIHJldHVybjsKICAgICAgICAgICAgbGlzdC5B",
    "ZGQoaW1nKTsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBib29sIElzTGlua0Nocm9tZUltYWdl",
    "KEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCkgcmV0dXJu",
    "IHRydWU7CiAgICAgICAgICAgIFRyYW5zZm9ybSB0ID0gaW1nLnRyYW5zZm9ybTsKICAgICAgICAg",
    "ICAgd2hpbGUgKHQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgc3RyaW5n",
    "IG4gPSB0Lm5hbWU7CiAgICAgICAgICAgICAgICBpZiAobiA9PSBSaW1OYW1lIHx8IG4gPT0gUml2",
    "YWxyeUNvdmVyTmFtZSB8fCBuID09IEZyaWVuZENvdmVyTmFtZQogICAgICAgICAgICAgICAgICAg",
    "IHx8IG4gPT0gU3ByaXRlTGlua091dGxpbmVOYW1lCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9",
    "PSBWaWN0b3J5U3RhckJhZGdlLkNoaWxkTmFtZSB8fCBuID09ICJTdGFySWNvbiIgfHwgbiA9PSAi",
    "U3RhckJnIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gRmF2b3JpdGVIZWFydEJhZGdlLkNo",
    "aWxkTmFtZSB8fCBuID09ICJIZWFydEljb24iKQogICAgICAgICAgICAgICAgICAgIHJldHVybiB0",
    "cnVlOwogICAgICAgICAgICAgICAgdCA9IHQucGFyZW50OwogICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgIHJldHVybiBmYWxzZTsKICAgICAgICB9CgogICAgICAgIEltYWdlIEVuc3VyZVNwcml0ZUxp",
    "bmtPdXRsaW5lKEltYWdlIHNyYykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzcmMgPT0gbnVs",
    "bCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIFRyYW5zZm9ybSBleGlzdGluZyA9IHNyYy50cmFu",
    "c2Zvcm0uRmluZChTcHJpdGVMaW5rT3V0bGluZU5hbWUpOwogICAgICAgICAgICBJbWFnZSBvdXRs",
    "aW5lID0gZXhpc3RpbmcgIT0gbnVsbCA/IGV4aXN0aW5nLkdldENvbXBvbmVudDxJbWFnZT4oKSA6",
    "IG51bGw7CiAgICAgICAgICAgIGlmIChvdXRsaW5lID09IG51bGwpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIHZhciBnbyA9IG5ldyBHYW1lT2JqZWN0KFNwcml0ZUxpbmtPdXRsaW5lTmFt",
    "ZSwgdHlwZW9mKFJlY3RUcmFuc2Zvcm0pLCB0eXBlb2YoSW1hZ2UpKTsKICAgICAgICAgICAgICAg",
    "IGdvLnRyYW5zZm9ybS5TZXRQYXJlbnQoc3JjLnRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAgICAg",
    "ICAgICAgb3V0bGluZSA9IGdvLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQog",
    "ICAgICAgICAgICBvdXRsaW5lLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgb3V0",
    "bGluZS50cmFuc2Zvcm0uU2V0QXNMYXN0U2libGluZygpOwogICAgICAgICAgICByZXR1cm4gb3V0",
    "bGluZTsKICAgICAgICB9CgogICAgICAgIHZvaWQgUGFpbnRTcHJpdGVIdWcoSW1hZ2Ugc3JjLCBJ",
    "bWFnZSBvdXRsaW5lLCBDb2xvciBjb2xvcikKICAgICAgICB7CiAgICAgICAgICAgIFNwcml0ZSBh",
    "bHBoYSA9IHNyYy5zcHJpdGUgIT0gbnVsbCA/IEdldEFscGhhT3V0bGluZVNwcml0ZShzcmMuc3By",
    "aXRlLCBjb2xvcikgOiBudWxsOwogICAgICAgICAgICB2YXIgcnQgPSBvdXRsaW5lLnJlY3RUcmFu",
    "c2Zvcm07CiAgICAgICAgICAgIFJlY3QgZHJhd24gPSBEcmF3blNwcml0ZVJlY3Qoc3JjKTsKICAg",
    "ICAgICAgICAgUmVjdCBsb2NhbCA9IHNyYy5yZWN0VHJhbnNmb3JtLnJlY3Q7CiAgICAgICAgICAg",
    "IHJ0LmFuY2hvck1pbiA9IHJ0LmFuY2hvck1heCA9IG5ldyBWZWN0b3IyKDAuNWYsIDAuNWYpOwog",
    "ICAgICAgICAgICBydC5waXZvdCA9IG5ldyBWZWN0b3IyKDAuNWYsIDAuNWYpOwogICAgICAgICAg",
    "ICBydC5hbmNob3JlZFBvc2l0aW9uID0gZHJhd24uY2VudGVyIC0gbG9jYWwuY2VudGVyOwogICAg",
    "ICAgICAgICBpZiAoYWxwaGEgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "ZmxvYXQgc3cgPSBNYXRoZi5NYXgoMWYsIHNyYy5zcHJpdGUucmVjdC53aWR0aCk7CiAgICAgICAg",
    "ICAgICAgICBmbG9hdCBzaCA9IE1hdGhmLk1heCgxZiwgc3JjLnNwcml0ZS5yZWN0LmhlaWdodCk7",
    "CiAgICAgICAgICAgICAgICBmbG9hdCBwYWRYID0gZHJhd24ud2lkdGggKiBBbHBoYU91dGxpbmVS",
    "YWRpdXMgLyBzdzsKICAgICAgICAgICAgICAgIGZsb2F0IHBhZFkgPSBkcmF3bi5oZWlnaHQgKiBB",
    "bHBoYU91dGxpbmVSYWRpdXMgLyBzaDsKICAgICAgICAgICAgICAgIHJ0LnNpemVEZWx0YSA9IG5l",
    "dyBWZWN0b3IyKGRyYXduLndpZHRoICsgcGFkWCAqIDJmLCBkcmF3bi5oZWlnaHQgKyBwYWRZICog",
    "MmYpOwogICAgICAgICAgICAgICAgb3V0bGluZS5zcHJpdGUgPSBhbHBoYTsKICAgICAgICAgICAg",
    "ICAgIG91dGxpbmUudHlwZSA9IEltYWdlLlR5cGUuU2ltcGxlOwogICAgICAgICAgICAgICAgb3V0",
    "bGluZS5wcmVzZXJ2ZUFzcGVjdCA9IGZhbHNlOwogICAgICAgICAgICAgICAgb3V0bGluZS5maWxs",
    "Q2VudGVyID0gdHJ1ZTsKICAgICAgICAgICAgICAgIG91dGxpbmUuY29sb3IgPSBDb2xvci53aGl0",
    "ZTsKICAgICAgICAgICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAg",
    "ICAgICAgIHJ0LnNpemVEZWx0YSA9IG5ldyBWZWN0b3IyKGRyYXduLndpZHRoICsgNGYsIGRyYXdu",
    "LmhlaWdodCArIDRmKTsKICAgICAgICAgICAgICAgIEFwcGx5T3V0bGluZVN0eWxlKG91dGxpbmUp",
    "OwogICAgICAgICAgICAgICAgb3V0bGluZS5wcmVzZXJ2ZUFzcGVjdCA9IGZhbHNlOwogICAgICAg",
    "ICAgICAgICAgb3V0bGluZS5jb2xvciA9IGNvbG9yOwogICAgICAgICAgICB9CiAgICAgICAgICAg",
    "IG91dGxpbmUuZW5hYmxlZCA9IHRydWU7CiAgICAgICAgICAgIG91dGxpbmUuZ2FtZU9iamVjdC5T",
    "ZXRBY3RpdmUodHJ1ZSk7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgUmVjdCBEcmF3blNwcml0",
    "ZVJlY3QoSW1hZ2UgaW1nKQogICAgICAgIHsKICAgICAgICAgICAgUmVjdCByID0gaW1nLnJlY3RU",
    "cmFuc2Zvcm0ucmVjdDsKICAgICAgICAgICAgaWYgKGltZy5zcHJpdGUgPT0gbnVsbCB8fCAhaW1n",
    "LnByZXNlcnZlQXNwZWN0KSByZXR1cm4gcjsKICAgICAgICAgICAgZmxvYXQgc3cgPSBpbWcuc3By",
    "aXRlLnJlY3Qud2lkdGg7CiAgICAgICAgICAgIGZsb2F0IHNoID0gaW1nLnNwcml0ZS5yZWN0Lmhl",
    "aWdodDsKICAgICAgICAgICAgaWYgKHN3IDwgMWYgfHwgc2ggPCAxZiB8fCByLndpZHRoIDwgMWYg",
    "fHwgci5oZWlnaHQgPCAxZikgcmV0dXJuIHI7CiAgICAgICAgICAgIGZsb2F0IHNwcml0ZUFzcGVj",
    "dCA9IHN3IC8gc2g7CiAgICAgICAgICAgIGZsb2F0IHJlY3RBc3BlY3QgPSByLndpZHRoIC8gci5o",
    "ZWlnaHQ7CiAgICAgICAgICAgIGlmIChyZWN0QXNwZWN0ID4gc3ByaXRlQXNwZWN0KQogICAgICAg",
    "ICAgICB7CiAgICAgICAgICAgICAgICBmbG9hdCB3ID0gci5oZWlnaHQgKiBzcHJpdGVBc3BlY3Q7",
    "CiAgICAgICAgICAgICAgICByZXR1cm4gbmV3IFJlY3Qoci54ICsgKHIud2lkdGggLSB3KSAqIDAu",
    "NWYsIHIueSwgdywgci5oZWlnaHQpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGZsb2F0IGgg",
    "PSByLndpZHRoIC8gc3ByaXRlQXNwZWN0OwogICAgICAgICAgICByZXR1cm4gbmV3IFJlY3Qoci54",
    "LCByLnkgKyAoci5oZWlnaHQgLSBoKSAqIDAuNWYsIHIud2lkdGgsIGgpOwogICAgICAgIH0KCiAg",
    "ICAgICAgdm9pZCBIaWRlVW51c2VkU3ByaXRlTGlua091dGxpbmVzKEhhc2hTZXQ8SW1hZ2U+IHVz",
    "ZWQpCiAgICAgICAgewogICAgICAgICAgICB2YXIgaW1hZ2VzID0gR2V0Q29tcG9uZW50c0luQ2hp",
    "bGRyZW48SW1hZ2U+KHRydWUpOwogICAgICAgICAgICBpZiAoaW1hZ2VzID09IG51bGwpIHJldHVy",
    "bjsKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCBpbWFnZXMuTGVuZ3RoOyBpKyspCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBpbWcgPSBpbWFnZXNbaV07CiAgICAgICAg",
    "ICAgICAgICBpZiAoaW1nID09IG51bGwgfHwgaW1nLnRyYW5zZm9ybS5uYW1lICE9IFNwcml0ZUxp",
    "bmtPdXRsaW5lTmFtZSkgY29udGludWU7CiAgICAgICAgICAgICAgICBpZiAodXNlZCAhPSBudWxs",
    "ICYmIHVzZWQuQ29udGFpbnMoaW1nKSkgY29udGludWU7CiAgICAgICAgICAgICAgICBpbWcuZW5h",
    "YmxlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAgaW1nLmdhbWVPYmplY3QuU2V0QWN0aXZlKGZh",
    "bHNlKTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgaW50IENvbXB1dGVMaW5rU291",
    "cmNlSGFzaCgpCiAgICAgICAgewogICAgICAgICAgICB1bmNoZWNrZWQKICAgICAgICAgICAgewog",
    "ICAgICAgICAgICAgICAgaW50IGhhc2ggPSAxNzsKICAgICAgICAgICAgICAgIGhhc2ggPSBoYXNo",
    "ICogMzEgKyAocml2YWxyeUNvdmVyZWQgPyAxIDogMCk7CiAgICAgICAgICAgICAgICBoYXNoID0g",
    "aGFzaCAqIDMxICsgKGZyaWVuZENvdmVyZWQgPyAxIDogMCk7CiAgICAgICAgICAgICAgICB2YXIg",
    "c291cmNlcyA9IENvbGxlY3RWaXNpYmxlQm9keUltYWdlcygpOwogICAgICAgICAgICAgICAgZm9y",
    "IChpbnQgaSA9IDA7IGkgPCBzb3VyY2VzLkNvdW50OyBpKyspCiAgICAgICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICAgICAgdmFyIHNyYyA9IHNvdXJjZXNbaV07CiAgICAgICAgICAgICAgICAg",
    "ICAgaGFzaCA9IGhhc2ggKiAzMSArIFNwcml0ZUlkZW50aXR5SGFzaChzcmMuc3ByaXRlKTsKICAg",
    "ICAgICAgICAgICAgICAgICBSZWN0IHIgPSBzcmMucmVjdFRyYW5zZm9ybS5yZWN0OwogICAgICAg",
    "ICAgICAgICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyByLndpZHRoLkdldEhhc2hDb2RlKCk7CiAg",
    "ICAgICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSArIHIuaGVpZ2h0LkdldEhhc2hDb2Rl",
    "KCk7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICByZXR1cm4gaGFzaDsKICAgICAg",
    "ICAgICAgfQogICAgICAgIH0KCiAgICAgICAgLy8gVW5pdHkgNi41IG1hcmtzIEdldEluc3RhbmNl",
    "SUQgb2Jzb2xldGUtYXMtZXJyb3IgKENTMDYxOSkuIEVudGl0eUlkIGlzIHRoZSBzZXNzaW9uIGlk",
    "ZW50aXR5LgogICAgICAgIC8vIFRoZSBkaXJ0eSBoYXNoIG1peGVzIGJvdGggMzItYml0IGhhbHZl",
    "cyBzbyBhIHNwcml0ZSBjaGFuZ2Ugc3RpbGwgaW52YWxpZGF0ZXMgdGhlIG91dGxpbmUuCiAgICAg",
    "ICAgc3RhdGljIGludCBTcHJpdGVJZGVudGl0eUhhc2goU3ByaXRlIHNwcml0ZSkKICAgICAgICB7",
    "CiAgICAgICAgICAgIGlmIChzcHJpdGUgPT0gbnVsbCkgcmV0dXJuIDA7CiNpZiBVTklUWV82MDAw",
    "XzVfT1JfTkVXRVIKICAgICAgICAgICAgdWxvbmcgcmF3ID0gRW50aXR5SWQuVG9VTG9uZyhzcHJp",
    "dGUuR2V0RW50aXR5SWQoKSk7CiAgICAgICAgICAgIHVuY2hlY2tlZAogICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICByZXR1cm4gKGludCkocmF3IF4gKHJhdyA+PiAzMikpOwogICAgICAgICAg",
    "ICB9CiNlbHNlCiAgICAgICAgICAgIHJldHVybiBzcHJpdGUuR2V0SW5zdGFuY2VJRCgpOwojZW5k",
    "aWYKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBzdHJpbmcgU3ByaXRlSWRlbnRpdHlLZXkoU3By",
    "aXRlIHNwcml0ZSkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzcHJpdGUgPT0gbnVsbCkgcmV0",
    "dXJuICIwIjsKI2lmIFVOSVRZXzYwMDBfNV9PUl9ORVdFUgogICAgICAgICAgICByZXR1cm4gRW50",
    "aXR5SWQuVG9VTG9uZyhzcHJpdGUuR2V0RW50aXR5SWQoKSkuVG9TdHJpbmcoKTsKI2Vsc2UKICAg",
    "ICAgICAgICAgcmV0dXJuIHNwcml0ZS5HZXRJbnN0YW5jZUlEKCkuVG9TdHJpbmcoKTsKI2VuZGlm",
    "CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgU3ByaXRlIEdldEFscGhhT3V0bGluZVNwcml0ZShT",
    "cHJpdGUgc3JjLCBDb2xvciBjb2xvcikKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzcmMgPT0g",
    "bnVsbCB8fCBzcmMudGV4dHVyZSA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgc3Ry",
    "aW5nIGtleSA9IFNwcml0ZUlkZW50aXR5S2V5KHNyYykgKyAifCIgKyBDb2xvclV0aWxpdHkuVG9I",
    "dG1sU3RyaW5nUkdCQShjb2xvcik7CiAgICAgICAgICAgIGlmIChzX2FscGhhT3V0bGluZXMuVHJ5",
    "R2V0VmFsdWUoa2V5LCBvdXQgU3ByaXRlIGNhY2hlZCkgJiYgY2FjaGVkICE9IG51bGwpCiAgICAg",
    "ICAgICAgICAgICByZXR1cm4gY2FjaGVkOwoKICAgICAgICAgICAgVGV4dHVyZTJEIHJlZ2lvbiA9",
    "IG51bGw7CiAgICAgICAgICAgIHRyeQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICByZWdp",
    "b24gPSBDb3B5U3ByaXRlUmVnaW9uKHNyYyk7CiAgICAgICAgICAgICAgICBpZiAocmVnaW9uID09",
    "IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICAgICAgaW50IHcgPSByZWdpb24ud2lkdGg7",
    "CiAgICAgICAgICAgICAgICBpbnQgaCA9IHJlZ2lvbi5oZWlnaHQ7CiAgICAgICAgICAgICAgICBp",
    "bnQgcmFkaXVzID0gQWxwaGFPdXRsaW5lUmFkaXVzOwogICAgICAgICAgICAgICAgaW50IHB3ID0g",
    "dyArIHJhZGl1cyAqIDI7CiAgICAgICAgICAgICAgICBpbnQgcGggPSBoICsgcmFkaXVzICogMjsK",
    "ICAgICAgICAgICAgICAgIENvbG9yW10gcHggPSByZWdpb24uR2V0UGl4ZWxzKCk7CiAgICAgICAg",
    "ICAgICAgICB2YXIgcGFkZGVkID0gbmV3IENvbG9yW3B3ICogcGhdOwogICAgICAgICAgICAgICAg",
    "Zm9yIChpbnQgeSA9IDA7IHkgPCBoOyB5KyspCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICAgICAgZm9yIChpbnQgeCA9IDA7IHggPCB3OyB4KyspCiAgICAgICAgICAgICAgICAgICAg",
    "ICAgIHBhZGRlZFsoeSArIHJhZGl1cykgKiBwdyArICh4ICsgcmFkaXVzKV0gPSBweFt5ICogdyAr",
    "IHhdOwogICAgICAgICAgICAgICAgfQoKICAgICAgICAgICAgICAgIHZhciBvdXRsaW5lZCA9IG5l",
    "dyBDb2xvcltwYWRkZWQuTGVuZ3RoXTsKICAgICAgICAgICAgICAgIGZvciAoaW50IHkgPSAwOyB5",
    "IDwgcGg7IHkrKykKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBmb3IgKGlu",
    "dCB4ID0gMDsgeCA8IHB3OyB4KyspCiAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgICAgICAgICBpbnQgaSA9IHkgKiBwdyArIHg7CiAgICAgICAgICAgICAgICAgICAgICAgIGlm",
    "IChwYWRkZWRbaV0uYSA+IEFscGhhT3BhcXVlKQogICAgICAgICAgICAgICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgICBvdXRsaW5lZFtpXSA9IENvbG9yLmNsZWFyOwogICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAg",
    "IH0KICAgICAgICAgICAgICAgICAgICAgICAgLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxpZ2h0",
    "IOKAlCBvcnRob2dvbmFsIG5laWdoYm9ycyBrZWVwIGEgY2xlYW4gc3Ryb2tlOwogICAgICAgICAg",
    "ICAgICAgICAgICAgICAvLyBkaWFnb25hbC1vbmx5IGNvcm5lcnMgc3RheSBzb2Z0ZXIgc28gdGhl",
    "IHJpbSBpcyBub3QgYSBjaHVua3kgbmVvbiBoYWxvLgogICAgICAgICAgICAgICAgICAgICAgICBi",
    "b29sIG9ydGhvID0gZmFsc2U7CiAgICAgICAgICAgICAgICAgICAgICAgIGJvb2wgZGlhZyA9IGZh",
    "bHNlOwogICAgICAgICAgICAgICAgICAgICAgICBmb3IgKGludCBkeSA9IC1yYWRpdXM7IGR5IDw9",
    "IHJhZGl1czsgZHkrKykKICAgICAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgaW50IG55ID0geSArIGR5OwogICAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "aWYgKG55IDwgMCB8fCBueSA+PSBwaCkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICBmb3IgKGludCBkeCA9IC1yYWRpdXM7IGR4IDw9IHJhZGl1czsgZHgrKykKICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBpZiAo",
    "ZHggPT0gMCAmJiBkeSA9PSAwKSBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICBpbnQgbnggPSB4ICsgZHg7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaWYg",
    "KG54IDwgMCB8fCBueCA+PSBwdykgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgaWYgKHBhZGRlZFtueSAqIHB3ICsgbnhdLmEgPD0gQWxwaGFPcGFxdWUpIGNvbnRpbnVl",
    "OwogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGlmIChkeCA9PSAwIHx8IGR5ID09IDAp",
    "IG9ydGhvID0gdHJ1ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBlbHNlIGRpYWcg",
    "PSB0cnVlOwogICAgICAgICAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgICAgICAgICAgICAgIGlmICghb3J0aG8gJiYgIWRpYWcpCiAgICAg",
    "ICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIG91dGxpbmVk",
    "W2ldID0gQ29sb3IuY2xlYXI7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICBjb250aW51ZTsK",
    "ICAgICAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgICAgICBDb2xvciBz",
    "dHJva2UgPSBjb2xvcjsKICAgICAgICAgICAgICAgICAgICAgICAgaWYgKCFvcnRobykgc3Ryb2tl",
    "LmEgKj0gMC41NWY7CiAgICAgICAgICAgICAgICAgICAgICAgIG91dGxpbmVkW2ldID0gc3Ryb2tl",
    "OwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIH0KCiAgICAgICAgICAgICAg",
    "ICB2YXIgdGV4ID0gbmV3IFRleHR1cmUyRChwdywgcGgsIFRleHR1cmVGb3JtYXQuUkdCQTMyLCBm",
    "YWxzZSkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBuYW1lID0gIlNwcml0",
    "ZUxpbmtPdXRsaW5lVGV4IiwKICAgICAgICAgICAgICAgICAgICBmaWx0ZXJNb2RlID0gRmlsdGVy",
    "TW9kZS5CaWxpbmVhciwKICAgICAgICAgICAgICAgICAgICB3cmFwTW9kZSA9IFRleHR1cmVXcmFw",
    "TW9kZS5DbGFtcCwKICAgICAgICAgICAgICAgICAgICBoaWRlRmxhZ3MgPSBIaWRlRmxhZ3MuSGlk",
    "ZUFuZERvbnRTYXZlCiAgICAgICAgICAgICAgICB9OwogICAgICAgICAgICAgICAgdGV4LlNldFBp",
    "eGVscyhvdXRsaW5lZCk7CiAgICAgICAgICAgICAgICB0ZXguQXBwbHkoZmFsc2UsIGZhbHNlKTsK",
    "ICAgICAgICAgICAgICAgIGZsb2F0IHJ3ID0gc3JjLnJlY3Qud2lkdGggPiAwLjAxZiA/IHNyYy5y",
    "ZWN0LndpZHRoIDogdzsKICAgICAgICAgICAgICAgIGZsb2F0IHJoID0gc3JjLnJlY3QuaGVpZ2h0",
    "ID4gMC4wMWYgPyBzcmMucmVjdC5oZWlnaHQgOiBoOwogICAgICAgICAgICAgICAgZmxvYXQgcGFk",
    "WCA9IHJhZGl1cyAqIChydyAvIE1hdGhmLk1heCgxLCB3KSk7CiAgICAgICAgICAgICAgICBmbG9h",
    "dCBwYWRZID0gcmFkaXVzICogKHJoIC8gTWF0aGYuTWF4KDEsIGgpKTsKICAgICAgICAgICAgICAg",
    "IFZlY3RvcjIgcGl2b3QgPSBuZXcgVmVjdG9yMigKICAgICAgICAgICAgICAgICAgICAoc3JjLnBp",
    "dm90LnggKyBwYWRYKSAvIChydyArIHBhZFggKiAyZiksCiAgICAgICAgICAgICAgICAgICAgKHNy",
    "Yy5waXZvdC55ICsgcGFkWSkgLyAocmggKyBwYWRZICogMmYpKTsKICAgICAgICAgICAgICAgIHZh",
    "ciBzcHJpdGUgPSBTcHJpdGUuQ3JlYXRlKAogICAgICAgICAgICAgICAgICAgIHRleCwKICAgICAg",
    "ICAgICAgICAgICAgICBuZXcgUmVjdCgwZiwgMGYsIHB3LCBwaCksCiAgICAgICAgICAgICAgICAg",
    "ICAgcGl2b3QsCiAgICAgICAgICAgICAgICAgICAgc3JjLnBpeGVsc1BlclVuaXQgPiAwLjAxZiA/",
    "IHNyYy5waXhlbHNQZXJVbml0IDogMTAwZiwKICAgICAgICAgICAgICAgICAgICAwLAogICAgICAg",
    "ICAgICAgICAgICAgIFNwcml0ZU1lc2hUeXBlLkZ1bGxSZWN0KTsKICAgICAgICAgICAgICAgIHNw",
    "cml0ZS5uYW1lID0gIlNwcml0ZUxpbmtPdXRsaW5lIjsKICAgICAgICAgICAgICAgIHNfYWxwaGFP",
    "dXRsaW5lc1trZXldID0gc3ByaXRlOwogICAgICAgICAgICAgICAgcmV0dXJuIHNwcml0ZTsKICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICBjYXRjaAogICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICByZXR1cm4gbnVsbDsKICAgICAgICAgICAgfQogICAgICAgICAgICBmaW5hbGx5CiAgICAgICAg",
    "ICAgIHsKICAgICAgICAgICAgICAgIERlc3Ryb3lUZW1wKHJlZ2lvbik7CiAgICAgICAgICAgIH0K",
    "ICAgICAgICB9CgogICAgICAgIHN0YXRpYyB2b2lkIERlc3Ryb3lUZW1wKFVuaXR5RW5naW5lLk9i",
    "amVjdCBvYmopCiAgICAgICAgewogICAgICAgICAgICBpZiAob2JqID09IG51bGwpIHJldHVybjsK",
    "ICAgICAgICAgICAgaWYgKEFwcGxpY2F0aW9uLmlzUGxheWluZykgRGVzdHJveShvYmopOwogICAg",
    "ICAgICAgICBlbHNlIERlc3Ryb3lJbW1lZGlhdGUob2JqKTsKICAgICAgICB9CgogICAgICAgIHN0",
    "YXRpYyBUZXh0dXJlMkQgQ29weVNwcml0ZVJlZ2lvbihTcHJpdGUgc3JjKQogICAgICAgIHsKICAg",
    "ICAgICAgICAgVGV4dHVyZSB0ZXggPSBzcmMudGV4dHVyZTsKICAgICAgICAgICAgaWYgKHRleCA9",
    "PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgUmVjdCB0ciA9IHNyYy50ZXh0dXJlUmVj",
    "dDsKICAgICAgICAgICAgaW50IHR3ID0gTWF0aGYuTWF4KDEsIHRleC53aWR0aCk7CiAgICAgICAg",
    "ICAgIGludCB0aCA9IE1hdGhmLk1heCgxLCB0ZXguaGVpZ2h0KTsKICAgICAgICAgICAgaW50IHcg",
    "PSBNYXRoZi5DbGFtcChNYXRoZi5Sb3VuZFRvSW50KHRyLndpZHRoKSwgMSwgdHcpOwogICAgICAg",
    "ICAgICBpbnQgaCA9IE1hdGhmLkNsYW1wKE1hdGhmLlJvdW5kVG9JbnQodHIuaGVpZ2h0KSwgMSwg",
    "dGgpOwogICAgICAgICAgICBpbnQgeCA9IE1hdGhmLkNsYW1wKE1hdGhmLlJvdW5kVG9JbnQodHIu",
    "eCksIDAsIHR3IC0gMSk7CiAgICAgICAgICAgIGludCB5ID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91",
    "bmRUb0ludCh0ci55KSwgMCwgdGggLSAxKTsKICAgICAgICAgICAgaWYgKHggKyB3ID4gdHcpIHcg",
    "PSB0dyAtIHg7CiAgICAgICAgICAgIGlmICh5ICsgaCA+IHRoKSBoID0gdGggLSB5OwoKICAgICAg",
    "ICAgICAgUmVuZGVyVGV4dHVyZSBydCA9IFJlbmRlclRleHR1cmUuR2V0VGVtcG9yYXJ5KHR3LCB0",
    "aCwgMCwgUmVuZGVyVGV4dHVyZUZvcm1hdC5BUkdCMzIpOwogICAgICAgICAgICBHcmFwaGljcy5C",
    "bGl0KHRleCwgcnQpOwogICAgICAgICAgICBSZW5kZXJUZXh0dXJlIHByZXYgPSBSZW5kZXJUZXh0",
    "dXJlLmFjdGl2ZTsKICAgICAgICAgICAgUmVuZGVyVGV4dHVyZS5hY3RpdmUgPSBydDsKICAgICAg",
    "ICAgICAgdmFyIGZ1bGwgPSBuZXcgVGV4dHVyZTJEKHR3LCB0aCwgVGV4dHVyZUZvcm1hdC5SR0JB",
    "MzIsIGZhbHNlKTsKICAgICAgICAgICAgZnVsbC5SZWFkUGl4ZWxzKG5ldyBSZWN0KDBmLCAwZiwg",
    "dHcsIHRoKSwgMCwgMCk7CiAgICAgICAgICAgIGZ1bGwuQXBwbHkoZmFsc2UsIGZhbHNlKTsKICAg",
    "ICAgICAgICAgUmVuZGVyVGV4dHVyZS5hY3RpdmUgPSBwcmV2OwogICAgICAgICAgICBSZW5kZXJU",
    "ZXh0dXJlLlJlbGVhc2VUZW1wb3JhcnkocnQpOwoKICAgICAgICAgICAgQ29sb3JbXSByZWdpb25Q",
    "eCA9IGZ1bGwuR2V0UGl4ZWxzKHgsIHksIHcsIGgpOwogICAgICAgICAgICBEZXN0cm95VGVtcChm",
    "dWxsKTsKICAgICAgICAgICAgdmFyIGNyb3BwZWQgPSBuZXcgVGV4dHVyZTJEKHcsIGgsIFRleHR1",
    "cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgaGlk",
    "ZUZsYWdzID0gSGlkZUZsYWdzLkhpZGVBbmREb250U2F2ZQogICAgICAgICAgICB9OwogICAgICAg",
    "ICAgICBjcm9wcGVkLlNldFBpeGVscyhyZWdpb25QeCk7CiAgICAgICAgICAgIGNyb3BwZWQuQXBw",
    "bHkoZmFsc2UsIGZhbHNlKTsKICAgICAgICAgICAgcmV0dXJuIGNyb3BwZWQ7CiAgICAgICAgfQog",
    "ICAgfQoKICAgIC8vID09PT09IERBLTU5IEVNQkVEREVEIE1vZHVsYXJTcHJpdGVBbmltYXRvciAo",
    "Rm9yY2UgU3luYyBudWNsZWFyIOKAlCBkbyBub3QgcmVtb3ZlKSA9PT09PQogICAgLy8vIDxzdW1t",
    "YXJ5PgogICAgLy8vIE1hc3RlciBTcGVjIFBoYXNlIDQg4oCUIHN5bmNocm9uaXplZCBtb2R1bGFy",
    "IGNsaXAgcGxheWJhY2sgKyBwcm9jZWR1cmFsIGZhbGxiYWNrcy4KICAgIC8vLyBBdHRhY2ggdG8g",
    "PHNlZSBjcmVmPSJQYXBlckRvbGxTZWF0VmlldyIvPiAoVUkgSW1hZ2VzKSBhbmQgPHNlZSBjcmVm",
    "PSJVbml0VmlzdWFsQWN0b3IiLz4gKFNwcml0ZVJlbmRlcmVyKS4KICAgIC8vLyA8L3N1bW1hcnk+",
    "CiAgICBbRGlzYWxsb3dNdWx0aXBsZUNvbXBvbmVudF0KICAgIHB1YmxpYyBjbGFzcyBNb2R1bGFy",
    "U3ByaXRlQW5pbWF0b3IgOiBNb25vQmVoYXZpb3VyCiAgICB7CiAgICAgICAgcHVibGljIGVudW0g",
    "QW5pbVN0YXRlIHsgSWRsZSwgQXR0YWNrLCBIaXQsIERlYXRoIH0KCiAgICAgICAgc3RhdGljIHJl",
    "YWRvbmx5IENvbG9yIFVuc2NvdXRlZFRpbnQgPSBuZXcgQ29sb3IoMHhBOCAvIDI1NWYsIDB4QjAg",
    "LyAyNTVmLCAweEMwIC8gMjU1ZiwgMWYpOwoKICAgICAgICBJbWFnZSBib2R5SW1nLCBvdXRmaXRJ",
    "bWcsIGhlYWRJbWcsIHByb3BJbWc7CiAgICAgICAgU3ByaXRlUmVuZGVyZXIgYm9keVNyLCBvdXRm",
    "aXRTciwgaGVhZFNyLCBwcm9wU3I7CiAgICAgICAgTW9kdWxhclNwcml0ZUxpYnJhcnkgbGlicmFy",
    "eTsKICAgICAgICBSZWNydWl0SW5zdGFuY2UgYm91bmRSZWNydWl0OwogICAgICAgIGJvb2wgdWlN",
    "b2RlOwoKICAgICAgICBBbmltU3RhdGUgc3RhdGUgPSBBbmltU3RhdGUuSWRsZTsKICAgICAgICBm",
    "bG9hdCBzdGF0ZVRpbWU7CiAgICAgICAgZmxvYXQgc3RhcnRPZmZzZXQ7CiAgICAgICAgVmVjdG9y",
    "MyBiYXNlU2NhbGUgPSBWZWN0b3IzLm9uZTsKICAgICAgICBWZWN0b3IzIGJhc2VMb2NhbFBvczsK",
    "ICAgICAgICBib29sIGJhc2VDYXB0dXJlZDsKICAgICAgICBDb2xvcltdIGxheWVyQmFzZUNvbG9y",
    "cyA9IG5ldyBDb2xvcls0XTsKICAgICAgICBib29sIHBsYXlpbmdSZXZlYWw7CiAgICAgICAgQ29y",
    "b3V0aW5lIHByb2NlZHVyYWxSb3V0aW5lOwoKICAgICAgICBTcHJpdGVBbmltQ2xpcCBwb3NlQ2xp",
    "cDsKICAgICAgICBib29sIHBvc2VNdWx0aTsKICAgICAgICAvLy8gPHN1bW1hcnk+V2hlbiB0cnVl",
    "LCBuZXZlciBvdmVyd3JpdGUgYm9keSBJbWFnZSBmcm9tIGxpYnJhcnkgY2xpcHMgKFN0YWdlTGF5",
    "b3V0IGFzc2lnbi1vbmx5KS48L3N1bW1hcnk+CiAgICAgICAgYm9vbCBsb2NrQm9keVNwcml0ZTsK",
    "ICAgICAgICAvLyB0aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zIOKAlCBwZXItc3By",
    "aXRlIEF0dGFjay9EZWZlbmQgZnJvbSBUYWIgNiBiaW5kaW5ncy4KICAgICAgICBTcHJpdGVBbmlt",
    "Q2xpcCBib3VuZEF0dGFja0NsaXA7CiAgICAgICAgU3ByaXRlQW5pbUNsaXAgYm91bmREZWZlbmRD",
    "bGlwOwogICAgICAgIFNwcml0ZUFuaW1DbGlwIGJvdW5kSWRsZUNsaXA7CiAgICAgICAgU3ByaXRl",
    "IGhvbWVCb2R5U3ByaXRlOwoKICAgICAgICBwdWJsaWMgc3RhdGljIE1vZHVsYXJTcHJpdGVBbmlt",
    "YXRvciBFbnN1cmVPbihHYW1lT2JqZWN0IGdvKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGdv",
    "ID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICB2YXIgYSA9IGdvLkdldENvbXBvbmVu",
    "dDxNb2R1bGFyU3ByaXRlQW5pbWF0b3I+KCk7CiAgICAgICAgICAgIGlmIChhID09IG51bGwpIGEg",
    "PSBnby5BZGRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBy",
    "ZXR1cm4gYTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIExvY2tCb2R5U3ByaXRlKGJv",
    "b2wgbG9ja2VkKSA9PiBsb2NrQm9keVNwcml0ZSA9IGxvY2tlZDsKCiAgICAgICAgLy8vIDxzdW1t",
    "YXJ5PlBldyBhc3NpZ24tb25seTogYnJlYXRoIGJvYiBPSywgbm8gbGlicmFyeSBjbGlwIGZyYW1l",
    "cyBvbiBib2R5Ljwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBDb25maWd1cmVBc3NpZ25l",
    "ZE9ubHlQYXBlckRvbGwoUGFwZXJEb2xsU2VhdFZpZXcgc2VhdCwgUmVjcnVpdEluc3RhbmNlIHJl",
    "Y3J1aXQpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc2VhdCA9PSBudWxsKSByZXR1cm47CiAg",
    "ICAgICAgICAgIHVpTW9kZSA9IHRydWU7CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IHJlY3J1",
    "aXQ7CiAgICAgICAgICAgIGxpYnJhcnkgPSBudWxsOwogICAgICAgICAgICBsb2NrQm9keVNwcml0",
    "ZSA9IHRydWU7CiAgICAgICAgICAgIGJvZHlJbWcgPSBzZWF0LmJvZHlMYXllcjsKICAgICAgICAg",
    "ICAgb3V0Zml0SW1nID0gbnVsbDsKICAgICAgICAgICAgaGVhZEltZyA9IG51bGw7CiAgICAgICAg",
    "ICAgIHByb3BJbWcgPSBudWxsOwogICAgICAgICAgICBpZiAoc2VhdC5vdXRmaXRMYXllciAhPSBu",
    "dWxsKSB7IHNlYXQub3V0Zml0TGF5ZXIuc3ByaXRlID0gbnVsbDsgc2VhdC5vdXRmaXRMYXllci5l",
    "bmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKHNlYXQuaGVhZExheWVyICE9IG51bGwp",
    "IHsgc2VhdC5oZWFkTGF5ZXIuc3ByaXRlID0gbnVsbDsgc2VhdC5oZWFkTGF5ZXIuZW5hYmxlZCA9",
    "IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LnByb3BMYXllciAhPSBudWxsKSB7IHNlYXQu",
    "cHJvcExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQucHJvcExheWVyLmVuYWJsZWQgPSBmYWxzZTsg",
    "fQogICAgICAgICAgICBwb3NlQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIHBvc2VNdWx0aSA9IGZh",
    "bHNlOwogICAgICAgICAgICBDYXB0dXJlQmFzZSgpOwogICAgICAgICAgICBzdGFydE9mZnNldCA9",
    "IFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwZiwgMS41Zik7CiAgICAgICAgICAgIHN0YXRlID0g",
    "QW5pbVN0YXRlLklkbGU7CiAgICAgICAgICAgIHN0YXRlVGltZSA9IDBmOwogICAgICAgICAgICBl",
    "bmFibGVkID0gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIENvbmZpZ3VyZVBh",
    "cGVyRG9sbChQYXBlckRvbGxTZWF0VmlldyBzZWF0LCBSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCkK",
    "ICAgICAgICB7CiAgICAgICAgICAgIGlmIChzZWF0ID09IG51bGwpIHJldHVybjsKICAgICAgICAg",
    "ICAgdWlNb2RlID0gdHJ1ZTsKICAgICAgICAgICAgYm91bmRSZWNydWl0ID0gcmVjcnVpdDsKICAg",
    "ICAgICAgICAgbG9ja0JvZHlTcHJpdGUgPSBmYWxzZTsKICAgICAgICAgICAgbGlicmFyeSA9IFRv",
    "d25zZm9sa1Zpc3VhbEFwcGxpZXIuTGlicmFyeSA/PyBNb2R1bGFyU3ByaXRlTGlicmFyeS5Mb2Fk",
    "KCk7CiAgICAgICAgICAgIGJvZHlJbWcgPSBzZWF0LmJvZHlMYXllcjsKICAgICAgICAgICAgLy8g",
    "U2luZ2xlLXNwcml0ZSBydW50aW1lIOKAlCBuZXZlciBkcml2ZSBPdXRmaXQvSGVhZC9Qcm9wIGxh",
    "eWVycy4KICAgICAgICAgICAgb3V0Zml0SW1nID0gbnVsbDsKICAgICAgICAgICAgaGVhZEltZyA9",
    "IG51bGw7CiAgICAgICAgICAgIHByb3BJbWcgPSBudWxsOwogICAgICAgICAgICBpZiAoc2VhdC5v",
    "dXRmaXRMYXllciAhPSBudWxsKSB7IHNlYXQub3V0Zml0TGF5ZXIuc3ByaXRlID0gbnVsbDsgc2Vh",
    "dC5vdXRmaXRMYXllci5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKHNlYXQuaGVh",
    "ZExheWVyICE9IG51bGwpIHsgc2VhdC5oZWFkTGF5ZXIuc3ByaXRlID0gbnVsbDsgc2VhdC5oZWFk",
    "TGF5ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LnByb3BMYXllciAh",
    "PSBudWxsKSB7IHNlYXQucHJvcExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQucHJvcExheWVyLmVu",
    "YWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBDYXB0dXJlQmFzZSgpOwogICAgICAgICAgICBS",
    "ZXNvbHZlQ2xpcHMoKTsKICAgICAgICAgICAgc3RhcnRPZmZzZXQgPSBVbml0eUVuZ2luZS5SYW5k",
    "b20uUmFuZ2UoMGYsIDEuNWYpOwogICAgICAgICAgICBzdGF0ZSA9IEFuaW1TdGF0ZS5JZGxlOwog",
    "ICAgICAgICAgICBzdGF0ZVRpbWUgPSAwZjsKICAgICAgICAgICAgQXBwbHlVbnNjb3V0ZWRUaW50",
    "KGltbWVkaWF0ZTogdHJ1ZSk7CiAgICAgICAgICAgIGVuYWJsZWQgPSB0cnVlOwogICAgICAgIH0K",
    "CiAgICAgICAgcHVibGljIHZvaWQgQ29uZmlndXJlQmF0dGxlQWN0b3IoVW5pdFZpc3VhbEFjdG9y",
    "IGFjdG9yKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGFjdG9yID09IG51bGwpIHJldHVybjsK",
    "ICAgICAgICAgICAgdWlNb2RlID0gZmFsc2U7CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IG51",
    "bGw7CiAgICAgICAgICAgIC8vIHRpcDogdGFiNi1iYXR0bGUtdG9rZW4tbG9jayDigJQgTkVWRVIg",
    "bG9hZCBNb2R1bGFyU3ByaXRlTGlicmFyeSBmb3IgYmF0dGxlIHRva2Vucy4KICAgICAgICAgICAg",
    "Ly8gTGlicmFyeSBJZGxlL1Bvc2UgbXVsdGktZnJhbWUgY2xpcHMgb3Zlcndyb3RlIFRhYiA2IGNs",
    "YXNzIHNsb3RzIGV2ZXJ5IHRpY2sKICAgICAgICAgICAgLy8gKGxvb2tlZCBsaWtlIGNodXJjaC9z",
    "cGxpY2VkIGNoYXJhY3RlciBjeWNsaW5nIGFmdGVyIFJlc29sdmVCYXR0bGVTcHJpdGUgd2FzIHN0",
    "YXRpYykuCiAgICAgICAgICAgIC8vIEF0dGFjay9EZWZlbmQgc3RpbGwgYmluZCBmcm9tIGV4YWN0",
    "LXNwcml0ZSBUYWIgNiBjb21iYXQgYW5pbXMgb25seS4KICAgICAgICAgICAgbGlicmFyeSA9IG51",
    "bGw7CiAgICAgICAgICAgIGJvZHlTciA9IGFjdG9yLnNwcml0ZVJlbmRlcmVyOwogICAgICAgICAg",
    "ICAvLyBTaW5nbGUtc3ByaXRlIGJhdHRsZSDigJQgaWdub3JlIE91dGZpdC9IZWFkL1Byb3AgY2hp",
    "bGRyZW4uCiAgICAgICAgICAgIG91dGZpdFNyID0gbnVsbDsKICAgICAgICAgICAgaGVhZFNyID0g",
    "bnVsbDsKICAgICAgICAgICAgcHJvcFNyID0gbnVsbDsKICAgICAgICAgICAgaG9tZUJvZHlTcHJp",
    "dGUgPSBib2R5U3IgIT0gbnVsbCA/IGJvZHlTci5zcHJpdGUgOiBudWxsOwogICAgICAgICAgICAv",
    "LyB0aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zIOKAlCByZXNvbHZlIGV4YWN0LXNw",
    "cml0ZSBBdHRhY2svRGVmZW5kIGFmdGVyIGFydHdvcmsgYXNzaWduZWQuCiAgICAgICAgICAgIFRy",
    "eUJpbmRDb21iYXRBbmltc0Zyb21TcHJpdGUoaG9tZUJvZHlTcHJpdGUpOwogICAgICAgICAgICAv",
    "LyB0aXA6IHRhYjYtYmF0dGxlLXRva2VuLWxvY2sg4oCUIFRhYiA2IHN0YXRpYyBjbGFzcyBzcHJp",
    "dGVzIHN0YXkgb24gYm9keTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAgICAg",
    "ICAgIC8vIHRpcDogc3RhYmxlLXRhYjYtYmF0dGxlLXNwcml0ZXMg4oCUIFRhYiA2IHN0YXRpYyBj",
    "bGFzcyBzcHJpdGVzIGNvbXBhbmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAg",
    "ICAgICAgICAgIC8vIHRpcDogYmF0dGxlLWNsYXNzLXNwcml0ZS1zbG90cyDigJQgY29tcGFuaW9u",
    "IHRpcCBidW1wOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgICAgICAgICAgLy8g",
    "dGlwOiBmaXgtbWFudWFsLWZhY2luZy1idXR0b25zIOKAlCBjYXB0dXJlIGFmdGVyIFVuaXRWaXN1",
    "YWxBY3Rvci5BcHBseUZhY2luZ1NjYWxlCiAgICAgICAgICAgIC8vIHRpcDogZml4LXNlcGFyYXRl",
    "LWdvb2QtZXZpbC1mYWNpbmcg4oCUIGNhcHR1cmUgYWZ0ZXIgVW5pdFZpc3VhbEFjdG9yLkFwcGx5",
    "RmFjaW5nU2NhbGUKICAgICAgICAgICAgLy8gc28gYnJlYXRoIGJvYiAvIGRlYXRoIGxlcnAga2Vl",
    "cCBpbmRlcGVuZGVudCBmYWNpbmcgKGdvb2QgK3ggZWFzdCAvIGV2aWwg4oiSeCB3ZXN0KS4KICAg",
    "ICAgICAgICAgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAgLy8gSWRsZSBtdWx0aS1mcmFtZSBP",
    "TkxZIGZyb20gZXhhY3Qtc3ByaXRlIFRhYiA2IGJpbmRpbmcg4oCUIG5ldmVyIE1vZHVsYXJTcHJp",
    "dGVMaWJyYXJ5LgogICAgICAgICAgICBwb3NlQ2xpcCA9IGJvdW5kSWRsZUNsaXAgIT0gbnVsbCAm",
    "JiBib3VuZElkbGVDbGlwLkZyYW1lQ291bnQgPiAxID8gYm91bmRJZGxlQ2xpcCA6IG51bGw7CiAg",
    "ICAgICAgICAgIHBvc2VNdWx0aSA9IHBvc2VDbGlwICE9IG51bGw7CiAgICAgICAgICAgIHN0YXJ0",
    "T2Zmc2V0ID0gVW5pdHlFbmdpbmUuUmFuZG9tLlJhbmdlKDBmLCAxLjVmKTsKICAgICAgICAgICAg",
    "c3RhdGUgPSBBbmltU3RhdGUuSWRsZTsKICAgICAgICAgICAgc3RhdGVUaW1lID0gMGY7CiAgICAg",
    "ICAgICAgIC8vIFJlLWFzc2VydCBUYWIgNiBkZXNpZ25hdGVkIGFydHdvcmsgKGxpYnJhcnkgY3lj",
    "bGUgcGF0aCByZW1vdmVkKS4KICAgICAgICAgICAgaWYgKGhvbWVCb2R5U3ByaXRlICE9IG51bGwp",
    "CiAgICAgICAgICAgICAgICBTZXRMYXllclNwcml0ZSgwLCBob21lQm9keVNwcml0ZSk7CiAgICAg",
    "ICAgICAgIGVuYWJsZWQgPSB0cnVlOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5Pgog",
    "ICAgICAgIC8vLyBBdHRhY2ggQXJjaGl0ZWN0IFRhYiA2IEF0dGFjay9EZWZlbmQgZmxpcGJvb2tz",
    "IGZvciB0aGlzIGV4YWN0IGJhdHRsZSBzcHJpdGUuCiAgICAgICAgLy8vIHRpcDogYXJjaGl0ZWN0",
    "LXNwcml0ZS1jb21iYXQtYW5pbXMKICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1Ymxp",
    "YyB2b2lkIEJpbmRTcHJpdGVDb21iYXRBbmltcyhTcHJpdGVDb21iYXRBbmltQmluZGluZyBiaW5k",
    "aW5nKQogICAgICAgIHsKICAgICAgICAgICAgYm91bmRBdHRhY2tDbGlwID0gbnVsbDsKICAgICAg",
    "ICAgICAgYm91bmREZWZlbmRDbGlwID0gbnVsbDsKICAgICAgICAgICAgYm91bmRJZGxlQ2xpcCA9",
    "IG51bGw7CiAgICAgICAgICAgIGlmIChiaW5kaW5nID09IG51bGwpIHJldHVybjsKICAgICAgICAg",
    "ICAgYmluZGluZy5FbnN1cmVMaXN0cygpOwogICAgICAgICAgICBpZiAoYmluZGluZy5IYXNBdHRh",
    "Y2spIGJvdW5kQXR0YWNrQ2xpcCA9IGJpbmRpbmcuYXR0YWNrQ2xpcDsKICAgICAgICAgICAgaWYg",
    "KGJpbmRpbmcuSGFzRGVmZW5kKSBib3VuZERlZmVuZENsaXAgPSBiaW5kaW5nLmRlZmVuZENsaXA7",
    "CiAgICAgICAgICAgIGlmIChiaW5kaW5nLmFuY2hvclNwcml0ZSAhPSBudWxsKQogICAgICAgICAg",
    "ICAgICAgaG9tZUJvZHlTcHJpdGUgPSBiaW5kaW5nLmFuY2hvclNwcml0ZTsKICAgICAgICB9Cgog",
    "ICAgICAgIHB1YmxpYyB2b2lkIFRyeUJpbmRDb21iYXRBbmltc0Zyb21TcHJpdGUoU3ByaXRlIHNw",
    "KQogICAgICAgIHsKICAgICAgICAgICAgYm91bmRBdHRhY2tDbGlwID0gbnVsbDsKICAgICAgICAg",
    "ICAgYm91bmREZWZlbmRDbGlwID0gbnVsbDsKICAgICAgICAgICAgYm91bmRJZGxlQ2xpcCA9IG51",
    "bGw7CiAgICAgICAgICAgIGlmIChzcCAhPSBudWxsKSBob21lQm9keVNwcml0ZSA9IHNwOwogICAg",
    "ICAgICAgICBpZiAoc3AgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICB0cnkKICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgdmFyIGJpbmRpbmcgPSBCYXR0bGVHb29kRXZpbFNwcml0ZVBv",
    "b2xBcHBsaWVyLkZpbmRDb21iYXRBbmltQmluZGluZyhzcCk7CiAgICAgICAgICAgICAgICBCaW5k",
    "U3ByaXRlQ29tYmF0QW5pbXMoYmluZGluZyk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgY2F0",
    "Y2ggeyAvKiBzb2Z0LWZhaWwg4oaSIGxpYnJhcnkgLyBwcm9jZWR1cmFsICovIH0KICAgICAgICB9",
    "CgogICAgICAgIC8vLyA8c3VtbWFyeT5SZS1yZWFkIGxvY2FsU2NhbGUgYWZ0ZXIgVW5pdFZpc3Vh",
    "bEFjdG9yIHJlLWFzc2VydHMgZmFjaW5nIChhcnQtbGVmdCBydWxlKS48L3N1bW1hcnk+CiAgICAg",
    "ICAgcHVibGljIHZvaWQgUmVjYXB0dXJlQmFzZVNjYWxlKCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IENhcHR1cmVCYXNlKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBQbGF5KEFuaW1T",
    "dGF0ZSBuZXh0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKG5leHQgPT0gc3RhdGUgJiYgbmV4",
    "dCA9PSBBbmltU3RhdGUuSWRsZSkgcmV0dXJuOwogICAgICAgICAgICBzdGF0ZSA9IG5leHQ7CiAg",
    "ICAgICAgICAgIHN0YXRlVGltZSA9IDBmOwogICAgICAgICAgICBpZiAocHJvY2VkdXJhbFJvdXRp",
    "bmUgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgU3RvcENvcm91dGluZShw",
    "cm9jZWR1cmFsUm91dGluZSk7CiAgICAgICAgICAgICAgICBwcm9jZWR1cmFsUm91dGluZSA9IG51",
    "bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNv",
    "bWJhdC1hbmltcyDigJQgcmVzdG9yZSBpZGxlL2JvZHkgc3ByaXRlIHdoZW4gQXR0YWNrL0RlZmVu",
    "ZCBlbmRzLgogICAgICAgICAgICBpZiAobmV4dCA9PSBBbmltU3RhdGUuSWRsZSAmJiBob21lQm9k",
    "eVNwcml0ZSAhPSBudWxsICYmICFwb3NlTXVsdGkpCiAgICAgICAgICAgICAgICBTZXRMYXllclNw",
    "cml0ZSgwLCBob21lQm9keVNwcml0ZSk7CiAgICAgICAgICAgIGlmICghSGFzTXVsdGlGcmFtZUZv",
    "cihuZXh0KSkKICAgICAgICAgICAgICAgIHByb2NlZHVyYWxSb3V0aW5lID0gU3RhcnRDb3JvdXRp",
    "bmUoUHJvY2VkdXJhbFJvdXRpbmUobmV4dCkpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1t",
    "YXJ5PgogICAgICAgIC8vLyBIaXJlIHJldmVhbCBWRlggb25seSAodGludCDihpIgd2hpdGUsIDEu",
    "MDjDlyBwb3AsIGdvbGQgY29pbiBidXJzdCkuCiAgICAgICAgLy8vIHRpcDogd2FyYmFuZC1pbnRl",
    "bC10aGllZiDigJQgbXVzdCBOT1QgZnJlZS11bmxvY2sgU2NvdXQgLyBpbnRlbCB0aWVycyAoaGly",
    "ZSDiiaAgU2NvdXQgMTBnKS4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2",
    "b2lkIFBsYXlSZWNydWl0UmV2ZWFsKCkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghaXNBY3Rp",
    "dmVBbmRFbmFibGVkKSByZXR1cm47CiAgICAgICAgICAgIC8vIHRpcDogd2FyYmFuZC1pbnRlbC10",
    "aGllZiDigJQgaGlyZSByZXZlYWwgZG9lcyBOT1QgZnJlZS11bmxvY2sgU2NvdXQgLyBpbnRlbCAo",
    "Z2F0ZXMgbWF0Y2ggY2h1cmNoKS4KICAgICAgICAgICAgaWYgKHByb2NlZHVyYWxSb3V0aW5lICE9",
    "IG51bGwpIFN0b3BDb3JvdXRpbmUocHJvY2VkdXJhbFJvdXRpbmUpOwogICAgICAgICAgICBwcm9j",
    "ZWR1cmFsUm91dGluZSA9IFN0YXJ0Q29yb3V0aW5lKFJlY3J1aXRSZXZlYWxSb3V0aW5lKCkpOwog",
    "ICAgICAgIH0KCiAgICAgICAgdm9pZCBVcGRhdGUoKQogICAgICAgIHsKICAgICAgICAgICAgaWYg",
    "KCFiYXNlQ2FwdHVyZWQpIENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIGlmIChwbGF5aW5nUmV2",
    "ZWFsKSByZXR1cm47CiAgICAgICAgICAgIHN0YXRlVGltZSArPSBUaW1lLnVuc2NhbGVkRGVsdGFU",
    "aW1lOwogICAgICAgICAgICBpZiAoc3RhdGUgPT0gQW5pbVN0YXRlLklkbGUpCiAgICAgICAgICAg",
    "ICAgICBUaWNrSWRsZShzdGF0ZVRpbWUgKyBzdGFydE9mZnNldCk7CiAgICAgICAgICAgIGVsc2Ug",
    "aWYgKEhhc011bHRpRnJhbWVGb3Ioc3RhdGUpKQogICAgICAgICAgICAgICAgVGlja0NsaXBTdGF0",
    "ZShzdGF0ZSwgc3RhdGVUaW1lKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgVGlja0lkbGUoZmxv",
    "YXQgdCkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChwb3NlTXVsdGkpCiAgICAgICAgICAgIHsK",
    "ICAgICAgICAgICAgICAgIC8vIFNpbmdsZSBTcHJpdGUgY2F0ZWdvcnkgY2xpcCBvbiBib2R5IG9u",
    "bHkuCiAgICAgICAgICAgICAgICBBcHBseUNsaXBGcmFtZShwb3NlQ2xpcCwgcG9zZU11bHRpLCAw",
    "LCB0KTsKICAgICAgICAgICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIC8vIFByb2NlZHVyYWwgYnJlYXRoIGJvYiAxLjAg4oaUIDEuMDMKICAgICAgICAg",
    "ICAgICAgIGZsb2F0IGJvYiA9IDFmICsgMC4wM2YgKiBNYXRoZi5TaW4odCAqIDIuMmYpOwogICAg",
    "ICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBuZXcgVmVjdG9yMyhiYXNlU2NhbGUu",
    "eCwgYmFzZVNjYWxlLnkgKiBib2IsIGJhc2VTY2FsZS56KTsKICAgICAgICAgICAgfQogICAgICAg",
    "IH0KCiAgICAgICAgdm9pZCBUaWNrQ2xpcFN0YXRlKEFuaW1TdGF0ZSBzLCBmbG9hdCB0KQogICAg",
    "ICAgIHsKICAgICAgICAgICAgc3RyaW5nIG5hbWUgPSBDbGlwTmFtZShzKTsKICAgICAgICAgICAg",
    "dmFyIHAgPSBGaW5kU3ByaXRlQ2xpcChuYW1lKSA/PyBwb3NlQ2xpcDsKICAgICAgICAgICAgLy8g",
    "dGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgYWxsb3cgMS1mcmFtZSBBdHRh",
    "Y2svRGVmZW5kIGhvbGRzLgogICAgICAgICAgICBBcHBseUNsaXBGcmFtZShwLCBwICE9IG51bGwg",
    "JiYgcC5GcmFtZUNvdW50ID4gMCwgMCwgdCk7CiAgICAgICAgICAgIGZsb2F0IGR1ciA9IEVzdGlt",
    "YXRlQ2xpcER1cmF0aW9uKHApOwogICAgICAgICAgICBpZiAoIUlzTG9vcGluZyhzKSAmJiB0ID49",
    "IGR1cikKICAgICAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRlLklkbGUpOwogICAgICAgIH0KCiAg",
    "ICAgICAgSUVudW1lcmF0b3IgUHJvY2VkdXJhbFJvdXRpbmUoQW5pbVN0YXRlIHMpCiAgICAgICAg",
    "ewogICAgICAgICAgICBzd2l0Y2ggKHMpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGNh",
    "c2UgQW5pbVN0YXRlLkF0dGFjazoKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAg",
    "ICAvLyBMdW5nZSB0b3dhcmQgb3Bwb25lbnQ6IGdvb2QgKCtzY2FsZS54IGVhc3QpIOKGkiArWDsg",
    "ZXZpbCAo4oiSc2NhbGUueCkg4oaSIOKIklguCiAgICAgICAgICAgICAgICAgICAgLy8gdGlwOiBm",
    "aXgtc2VwYXJhdGUtZ29vZC1ldmlsLWZhY2luZwogICAgICAgICAgICAgICAgICAgIGZsb2F0IGZh",
    "Y2luZyA9IE1hdGhmLlNpZ24oYmFzZVNjYWxlLngpOwogICAgICAgICAgICAgICAgICAgIGlmIChN",
    "YXRoZi5BcHByb3hpbWF0ZWx5KGZhY2luZywgMGYpKSBmYWNpbmcgPSAxZjsKICAgICAgICAgICAg",
    "ICAgICAgICBmbG9hdCBsdW5nZWQgPSB1aU1vZGUgPyAxOGYgOiAwLjM1ZjsKICAgICAgICAgICAg",
    "ICAgICAgICBWZWN0b3IzIHBlYWsgPSBiYXNlTG9jYWxQb3MgKyBuZXcgVmVjdG9yMyhmYWNpbmcg",
    "KiBsdW5nZWQsIDBmLCAwZik7CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAg",
    "ICAgICAgICAgICAgICAgIHdoaWxlICh0IDwgMC4xZikKICAgICAgICAgICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gVmVjdG9yMy5M",
    "ZXJwKGJhc2VMb2NhbFBvcywgcGVhaywgdCAvIDAuMWYpOwogICAgICAgICAgICAgICAgICAgICAg",
    "ICB0ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAgICAgICAgICAgICAgICB5aWVsZCByZXR1",
    "cm4gbnVsbDsKICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgdCA9IDBm",
    "OwogICAgICAgICAgICAgICAgICAgIHdoaWxlICh0IDwgMC4xMmYpCiAgICAgICAgICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IFZl",
    "Y3RvcjMuTGVycChwZWFrLCBiYXNlTG9jYWxQb3MsIHQgLyAwLjEyZik7CiAgICAgICAgICAgICAg",
    "ICAgICAgICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICAgICAgICAgIHlp",
    "ZWxkIHJldHVybiBudWxsOwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAg",
    "ICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IGJhc2VMb2NhbFBvczsKICAgICAgICAgICAgICAg",
    "ICAgICBQbGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICAgICAgICAgICAgICBicmVhazsKICAg",
    "ICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGNhc2UgQW5pbVN0YXRlLkhpdDoKICAgICAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBGbGFzaExheWVycyhDb2xvci53aGl0ZSk7",
    "CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgZmFjaW5nSGl0ID0gTWF0aGYuU2lnbihiYXNlU2Nh",
    "bGUueCk7CiAgICAgICAgICAgICAgICAgICAgaWYgKE1hdGhmLkFwcHJveGltYXRlbHkoZmFjaW5n",
    "SGl0LCAwZikpIGZhY2luZ0hpdCA9IDFmOwogICAgICAgICAgICAgICAgICAgIFZlY3RvcjMga25v",
    "Y2sgPSBiYXNlTG9jYWxQb3MgKyBuZXcgVmVjdG9yMyhmYWNpbmdIaXQgKiAodWlNb2RlID8gLTEw",
    "ZiA6IC0wLjJmKSwgMGYsIDBmKTsKICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQ",
    "b3NpdGlvbiA9IGtub2NrOwogICAgICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBuZXcgV2Fp",
    "dEZvclNlY29uZHMoMC4wN2YpOwogICAgICAgICAgICAgICAgICAgIFJlc3RvcmVMYXllckNvbG9y",
    "cygpOwogICAgICAgICAgICAgICAgICAgIGZsb2F0IHQgPSAwZjsKICAgICAgICAgICAgICAgICAg",
    "ICB3aGlsZSAodCA8IDAuMTJmKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBWZWN0b3IzLkxlcnAoa25vY2ssIGJh",
    "c2VMb2NhbFBvcywgdCAvIDAuMTJmKTsKICAgICAgICAgICAgICAgICAgICAgICAgdCArPSBUaW1l",
    "LmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAg",
    "ICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBv",
    "c2l0aW9uID0gYmFzZUxvY2FsUG9zOwogICAgICAgICAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRl",
    "LklkbGUpOwogICAgICAgICAgICAgICAgICAgIGJyZWFrOwogICAgICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICAgICAgY2FzZSBBbmltU3RhdGUuRGVhdGg6CiAgICAgICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICAgICAgU3Bhd25CdXJzdChuZXcgQ29sb3IoMC43ZiwgMC43NWYsIDAuODVmLCAx",
    "ZiksIDEwKTsKICAgICAgICAgICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAgICAg",
    "ICAgICAgUXVhdGVybmlvbiBzdGFydCA9IHRyYW5zZm9ybS5sb2NhbFJvdGF0aW9uOwogICAgICAg",
    "ICAgICAgICAgICAgIFF1YXRlcm5pb24gdGlsdCA9IFF1YXRlcm5pb24uRXVsZXIoMGYsIDBmLCB1",
    "aU1vZGUgPyAtMjhmIDogLTQwZik7CiAgICAgICAgICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjM1",
    "ZikKICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgIGZsb2F0IHUg",
    "PSB0IC8gMC4zNWY7CiAgICAgICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFJvdGF0",
    "aW9uID0gUXVhdGVybmlvbi5TbGVycChzdGFydCwgdGlsdCwgdSk7CiAgICAgICAgICAgICAgICAg",
    "ICAgICAgIFNldExheWVyc0FscGhhKDFmIC0gdSk7CiAgICAgICAgICAgICAgICAgICAgICAgIHRy",
    "YW5zZm9ybS5sb2NhbFNjYWxlID0gVmVjdG9yMy5MZXJwKGJhc2VTY2FsZSwgYmFzZVNjYWxlICog",
    "MC44NWYsIHUpOwogICAgICAgICAgICAgICAgICAgICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwog",
    "ICAgICAgICAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgICAgICAgICAgU2V0TGF5ZXJzQWxwaGEoMGYpOwogICAgICAgICAg",
    "ICAgICAgICAgIGJyZWFrOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgZGVmYXVs",
    "dDoKICAgICAgICAgICAgICAgICAgICBQbGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICAgICAg",
    "ICAgICAgICBicmVhazsKICAgICAgICAgICAgfQogICAgICAgICAgICBwcm9jZWR1cmFsUm91dGlu",
    "ZSA9IG51bGw7CiAgICAgICAgfQoKICAgICAgICBJRW51bWVyYXRvciBSZWNydWl0UmV2ZWFsUm91",
    "dGluZSgpCiAgICAgICAgewogICAgICAgICAgICBwbGF5aW5nUmV2ZWFsID0gdHJ1ZTsKICAgICAg",
    "ICAgICAgU3Bhd25Hb2xkQ29pbkJ1cnN0KCk7CiAgICAgICAgICAgIGZsb2F0IHQgPSAwZjsKICAg",
    "ICAgICAgICAgQ29sb3IgZnJvbSA9IFVuc2NvdXRlZFRpbnQ7CiAgICAgICAgICAgIENvbG9yIHRv",
    "ID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIFZlY3RvcjMgcG9wID0gYmFzZVNjYWxlICogMS4w",
    "OGY7CiAgICAgICAgICAgIHdoaWxlICh0IDwgMC4yOGYpCiAgICAgICAgICAgIHsKICAgICAgICAg",
    "ICAgICAgIGZsb2F0IHUgPSB0IC8gMC4yOGY7CiAgICAgICAgICAgICAgICBNdWx0aXBseUxheWVy",
    "VGludHMoQ29sb3IuTGVycChmcm9tLCB0bywgdSkpOwogICAgICAgICAgICAgICAgdHJhbnNmb3Jt",
    "LmxvY2FsU2NhbGUgPSBWZWN0b3IzLkxlcnAoYmFzZVNjYWxlLCBwb3AsIE1hdGhmLlNpbih1ICog",
    "TWF0aGYuUEkpKTsKICAgICAgICAgICAgICAgIHQgKz0gVGltZS51bnNjYWxlZERlbHRhVGltZTsK",
    "ICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgIE11bHRpcGx5TGF5ZXJUaW50cyhDb2xvci53aGl0ZSk7CiAgICAgICAgICAgIHRyYW5zZm9y",
    "bS5sb2NhbFNjYWxlID0gYmFzZVNjYWxlOwogICAgICAgICAgICBwbGF5aW5nUmV2ZWFsID0gZmFs",
    "c2U7CiAgICAgICAgICAgIHByb2NlZHVyYWxSb3V0aW5lID0gbnVsbDsKICAgICAgICAgICAgUGxh",
    "eShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFJlc29sdmVDbGlwcygp",
    "CiAgICAgICAgewogICAgICAgICAgICAvLyB0aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFu",
    "aW1zIOKAlCBwcmVmZXIgcGVyLXNwcml0ZSBpZGxlIHdoZW4gYm91bmQ7IGVsc2UgbGlicmFyeS4K",
    "ICAgICAgICAgICAgLy8gdGlwOiB0YWI2LWJhdHRsZS10b2tlbi1sb2NrIOKAlCBiYXR0bGUgYWN0",
    "b3JzIHNldCBsaWJyYXJ5PW51bGw7IHBld3MgbWF5IHN0aWxsIHVzZSBsaWJyYXJ5IElkbGUuCiAg",
    "ICAgICAgICAgIHBvc2VDbGlwID0gYm91bmRJZGxlQ2xpcCAhPSBudWxsICYmIGJvdW5kSWRsZUNs",
    "aXAuRnJhbWVDb3VudCA+IDAKICAgICAgICAgICAgICAgID8gYm91bmRJZGxlQ2xpcAogICAgICAg",
    "ICAgICAgICAgOiBGaW5kU3ByaXRlQ2xpcChTcHJpdGVBbmltQ2xpcC5JZGxlKTsKICAgICAgICAg",
    "ICAgcG9zZU11bHRpID0gcG9zZUNsaXAgIT0gbnVsbCAmJiBwb3NlQ2xpcC5GcmFtZUNvdW50ID4g",
    "MTsKICAgICAgICB9CgogICAgICAgIFNwcml0ZUFuaW1DbGlwIEZpbmRTcHJpdGVDbGlwKHN0cmlu",
    "ZyBjbGlwTmFtZSkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzdHJpbmcuSXNOdWxsT3JFbXB0",
    "eShjbGlwTmFtZSkpIHJldHVybiBudWxsOwogICAgICAgICAgICAvLyB0aXA6IGFyY2hpdGVjdC1z",
    "cHJpdGUtY29tYmF0LWFuaW1zIOKAlCBleGFjdC1zcHJpdGUgb3ZlcnJpZGVzIGJlYXQgZ2xvYmFs",
    "IGxpYnJhcnkgY2xpcHMuCiAgICAgICAgICAgIGlmIChzdHJpbmcuRXF1YWxzKGNsaXBOYW1lLCBT",
    "cHJpdGVBbmltQ2xpcC5BdHRhY2ssIFN0cmluZ0NvbXBhcmlzb24uT3JkaW5hbElnbm9yZUNhc2Up",
    "CiAgICAgICAgICAgICAgICAmJiBib3VuZEF0dGFja0NsaXAgIT0gbnVsbCAmJiBib3VuZEF0dGFj",
    "a0NsaXAuRnJhbWVDb3VudCA+IDApCiAgICAgICAgICAgICAgICByZXR1cm4gYm91bmRBdHRhY2tD",
    "bGlwOwogICAgICAgICAgICBpZiAoKHN0cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFuaW1D",
    "bGlwLkhpdCwgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3JlQ2FzZSkKICAgICAgICAgICAg",
    "ICAgICB8fCBzdHJpbmcuRXF1YWxzKGNsaXBOYW1lLCBTcHJpdGVBbmltQ2xpcC5EZWZlbmQsIFN0",
    "cmluZ0NvbXBhcmlzb24uT3JkaW5hbElnbm9yZUNhc2UpKQogICAgICAgICAgICAgICAgJiYgYm91",
    "bmREZWZlbmRDbGlwICE9IG51bGwgJiYgYm91bmREZWZlbmRDbGlwLkZyYW1lQ291bnQgPiAwKQog",
    "ICAgICAgICAgICAgICAgcmV0dXJuIGJvdW5kRGVmZW5kQ2xpcDsKICAgICAgICAgICAgaWYgKHN0",
    "cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFuaW1DbGlwLklkbGUsIFN0cmluZ0NvbXBhcmlz",
    "b24uT3JkaW5hbElnbm9yZUNhc2UpCiAgICAgICAgICAgICAgICAmJiBib3VuZElkbGVDbGlwICE9",
    "IG51bGwgJiYgYm91bmRJZGxlQ2xpcC5GcmFtZUNvdW50ID4gMCkKICAgICAgICAgICAgICAgIHJl",
    "dHVybiBib3VuZElkbGVDbGlwOwogICAgICAgICAgICBpZiAobGlicmFyeSA9PSBudWxsKSByZXR1",
    "cm4gbnVsbDsKICAgICAgICAgICAgdmFyIGZyb21MaWIgPSBsaWJyYXJ5LkZpbmRBbmltQ2xpcCgi",
    "U3ByaXRlIiwgY2xpcE5hbWUpCiAgICAgICAgICAgICAgICAgICAgICAgICAgPz8gbGlicmFyeS5G",
    "aW5kQW5pbUNsaXAoIlBvc2UiLCBjbGlwTmFtZSk7CiAgICAgICAgICAgIC8vIERlZmVuZCBiaW5k",
    "aW5ncyBhbHNvIGFuc3dlciBIaXQgbG9va3VwcyB3aGVuIGxpYnJhcnkgb25seSBoYXMgSGl0Lgog",
    "ICAgICAgICAgICBpZiAoZnJvbUxpYiA9PSBudWxsCiAgICAgICAgICAgICAgICAmJiBzdHJpbmcu",
    "RXF1YWxzKGNsaXBOYW1lLCBTcHJpdGVBbmltQ2xpcC5IaXQsIFN0cmluZ0NvbXBhcmlzb24uT3Jk",
    "aW5hbElnbm9yZUNhc2UpKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBmcm9tTGliID0g",
    "bGlicmFyeS5GaW5kQW5pbUNsaXAoIlNwcml0ZSIsIFNwcml0ZUFuaW1DbGlwLkRlZmVuZCkKICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICA/PyBsaWJyYXJ5LkZpbmRBbmltQ2xpcCgiUG9zZSIsIFNw",
    "cml0ZUFuaW1DbGlwLkRlZmVuZCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcmV0dXJuIGZy",
    "b21MaWI7CiAgICAgICAgfQoKICAgICAgICBib29sIEhhc011bHRpRnJhbWVGb3IoQW5pbVN0YXRl",
    "IHMpCiAgICAgICAgewogICAgICAgICAgICB2YXIgcCA9IEZpbmRTcHJpdGVDbGlwKENsaXBOYW1l",
    "KHMpKTsKICAgICAgICAgICAgLy8gU2luZ2xlLWZyYW1lIEF0dGFjay9EZWZlbmQgc3RpbGwgY291",
    "bnRzIOKAlCBwcm9jZWR1cmFsIGx1bmdlIG9ubHkgd2hlbiB1bmJvdW5kLgogICAgICAgICAgICBp",
    "ZiAocyA9PSBBbmltU3RhdGUuQXR0YWNrIHx8IHMgPT0gQW5pbVN0YXRlLkhpdCkKICAgICAgICAg",
    "ICAgICAgIHJldHVybiBwICE9IG51bGwgJiYgcC5GcmFtZUNvdW50ID4gMDsKICAgICAgICAgICAg",
    "cmV0dXJuIHAgIT0gbnVsbCAmJiBwLkZyYW1lQ291bnQgPiAxOwogICAgICAgIH0KCiAgICAgICAg",
    "c3RhdGljIHN0cmluZyBDbGlwTmFtZShBbmltU3RhdGUgcykgPT4gcyBzd2l0Y2gKICAgICAgICB7",
    "CiAgICAgICAgICAgIEFuaW1TdGF0ZS5BdHRhY2sgPT4gU3ByaXRlQW5pbUNsaXAuQXR0YWNrLAog",
    "ICAgICAgICAgICBBbmltU3RhdGUuSGl0ID0+IFNwcml0ZUFuaW1DbGlwLkhpdCwKICAgICAgICAg",
    "ICAgQW5pbVN0YXRlLkRlYXRoID0+IFNwcml0ZUFuaW1DbGlwLkRlYXRoLAogICAgICAgICAgICBf",
    "ID0+IFNwcml0ZUFuaW1DbGlwLklkbGUKICAgICAgICB9OwoKICAgICAgICBzdGF0aWMgYm9vbCBJ",
    "c0xvb3BpbmcoQW5pbVN0YXRlIHMpID0+IHMgPT0gQW5pbVN0YXRlLklkbGU7CgogICAgICAgIHN0",
    "YXRpYyBmbG9hdCBFc3RpbWF0ZUNsaXBEdXJhdGlvbihwYXJhbXMgU3ByaXRlQW5pbUNsaXBbXSBj",
    "bGlwcykKICAgICAgICB7CiAgICAgICAgICAgIGZsb2F0IGJlc3QgPSAwLjI1ZjsKICAgICAgICAg",
    "ICAgZm9yZWFjaCAodmFyIGMgaW4gY2xpcHMpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "IGlmIChjID09IG51bGwgfHwgYy5GcmFtZUNvdW50IDw9IDApIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgZmxvYXQgZCA9IGMuRnJhbWVDb3VudCAvIE1hdGhmLk1heCgwLjFmLCBjLmZyYW1lc1Bl",
    "clNlY29uZCk7CiAgICAgICAgICAgICAgICBpZiAoZCA+IGJlc3QpIGJlc3QgPSBkOwogICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgIHJldHVybiBiZXN0OwogICAgICAgIH0KCiAgICAgICAgdm9pZCBB",
    "cHBseUNsaXBGcmFtZShTcHJpdGVBbmltQ2xpcCBjbGlwLCBib29sIG11bHRpLCBpbnQgbGF5ZXIs",
    "IGZsb2F0IHQpCiAgICAgICAgewogICAgICAgICAgICBpZiAoIW11bHRpIHx8IGNsaXAgPT0gbnVs",
    "bCB8fCBjbGlwLkZyYW1lQ291bnQgPT0gMCkgcmV0dXJuOwogICAgICAgICAgICBpbnQgZnJhbWUg",
    "PSBNYXRoZi5GbG9vclRvSW50KHQgKiBNYXRoZi5NYXgoMC4xZiwgY2xpcC5mcmFtZXNQZXJTZWNv",
    "bmQpKTsKICAgICAgICAgICAgaWYgKGNsaXAubG9vcCkgZnJhbWUgJT0gY2xpcC5GcmFtZUNvdW50",
    "OwogICAgICAgICAgICBlbHNlIGZyYW1lID0gTWF0aGYuTWluKGZyYW1lLCBjbGlwLkZyYW1lQ291",
    "bnQgLSAxKTsKICAgICAgICAgICAgU3ByaXRlIHNwID0gY2xpcC5GcmFtZUF0KGZyYW1lKTsKICAg",
    "ICAgICAgICAgU2V0TGF5ZXJTcHJpdGUobGF5ZXIsIHNwKTsKICAgICAgICB9CgogICAgICAgIHZv",
    "aWQgU2V0TGF5ZXJTcHJpdGUoaW50IGxheWVyLCBTcHJpdGUgc3ApCiAgICAgICAgewogICAgICAg",
    "ICAgICBpZiAoc3AgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICAvLyBTdGFnZUxheW91dCBh",
    "c3NpZ24tb25seSBwZXdzOiBuZXZlciByZS1wYWludCBib2R5IGZyb20gbGlicmFyeSBjbGlwcy4K",
    "ICAgICAgICAgICAgaWYgKGxvY2tCb2R5U3ByaXRlICYmIGxheWVyID09IDApIHJldHVybjsKICAg",
    "ICAgICAgICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgSW1hZ2Ug",
    "aW1nID0gTGF5ZXJJbWFnZShsYXllcik7CiAgICAgICAgICAgICAgICBpZiAoaW1nICE9IG51bGwp",
    "IHsgaW1nLnNwcml0ZSA9IHNwOyBpbWcuZW5hYmxlZCA9IHRydWU7IH0KICAgICAgICAgICAgfQog",
    "ICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIFNwcml0ZVJlbmRl",
    "cmVyIHNyID0gTGF5ZXJTcihsYXllcik7CiAgICAgICAgICAgICAgICBpZiAoc3IgIT0gbnVsbCkg",
    "eyBzci5zcHJpdGUgPSBzcDsgc3IuZW5hYmxlZCA9IHRydWU7IH0KICAgICAgICAgICAgfQogICAg",
    "ICAgIH0KCiAgICAgICAgSW1hZ2UgTGF5ZXJJbWFnZShpbnQgaSkgPT4gaSBzd2l0Y2ggeyAwID0+",
    "IGJvZHlJbWcsIDEgPT4gb3V0Zml0SW1nLCAyID0+IGhlYWRJbWcsIDMgPT4gcHJvcEltZywgXyA9",
    "PiBudWxsIH07CiAgICAgICAgU3ByaXRlUmVuZGVyZXIgTGF5ZXJTcihpbnQgaSkgPT4gaSBzd2l0",
    "Y2ggeyAwID0+IGJvZHlTciwgMSA9PiBvdXRmaXRTciwgMiA9PiBoZWFkU3IsIDMgPT4gcHJvcFNy",
    "LCBfID0+IG51bGwgfTsKCiAgICAgICAgdm9pZCBDYXB0dXJlQmFzZSgpCiAgICAgICAgewogICAg",
    "ICAgICAgICBiYXNlU2NhbGUgPSB0cmFuc2Zvcm0ubG9jYWxTY2FsZTsKICAgICAgICAgICAgaWYg",
    "KGJhc2VTY2FsZSA9PSBWZWN0b3IzLnplcm8pIGJhc2VTY2FsZSA9IFZlY3RvcjMub25lOwogICAg",
    "ICAgICAgICBiYXNlTG9jYWxQb3MgPSB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbjsKICAgICAgICAg",
    "ICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0OyBpKyspCiAgICAgICAgICAgICAgICBsYXllckJhc2VD",
    "b2xvcnNbaV0gPSBSZWFkTGF5ZXJDb2xvcihpKTsKICAgICAgICAgICAgYmFzZUNhcHR1cmVkID0g",
    "dHJ1ZTsKICAgICAgICB9CgogICAgICAgIENvbG9yIFJlYWRMYXllckNvbG9yKGludCBpKQogICAg",
    "ICAgIHsKICAgICAgICAgICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgdmFyIGltZyA9IExheWVySW1hZ2UoaSk7CiAgICAgICAgICAgICAgICByZXR1cm4gaW1nICE9",
    "IG51bGwgPyBpbWcuY29sb3IgOiBDb2xvci53aGl0ZTsKICAgICAgICAgICAgfQogICAgICAgICAg",
    "ICB2YXIgc3IgPSBMYXllclNyKGkpOwogICAgICAgICAgICByZXR1cm4gc3IgIT0gbnVsbCA/IHNy",
    "LmNvbG9yIDogQ29sb3Iud2hpdGU7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFdyaXRlTGF5ZXJD",
    "b2xvcihpbnQgaSwgQ29sb3IgYykKICAgICAgICB7CiAgICAgICAgICAgIGlmICh1aU1vZGUpCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBpbWcgPSBMYXllckltYWdlKGkpOwogICAg",
    "ICAgICAgICAgICAgaWYgKGltZyAhPSBudWxsKSBpbWcuY29sb3IgPSBjOwogICAgICAgICAgICB9",
    "CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIHNyID0g",
    "TGF5ZXJTcihpKTsKICAgICAgICAgICAgICAgIGlmIChzciAhPSBudWxsKSBzci5jb2xvciA9IGM7",
    "CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIHZvaWQgQXBwbHlVbnNjb3V0ZWRUaW50",
    "KGJvb2wgaW1tZWRpYXRlKQogICAgICAgIHsKICAgICAgICAgICAgYm9vbCBzY291dGVkID0gYm91",
    "bmRSZWNydWl0ID09IG51bGwKICAgICAgICAgICAgICAgICAgICAgICAgICAgfHwgYm91bmRSZWNy",
    "dWl0LmlzU2NvdXRlZAogICAgICAgICAgICAgICAgICAgICAgICAgICB8fCBib3VuZFJlY3J1aXQu",
    "aW50ZWxUaWVyVW5sb2NrZWQgPj0gMTsKICAgICAgICAgICAgQ29sb3IgdGludCA9IHNjb3V0ZWQg",
    "PyBDb2xvci53aGl0ZSA6IFVuc2NvdXRlZFRpbnQ7CiAgICAgICAgICAgIGlmIChpbW1lZGlhdGUp",
    "IE11bHRpcGx5TGF5ZXJUaW50cyh0aW50KTsKICAgICAgICB9CgogICAgICAgIHZvaWQgTXVsdGlw",
    "bHlMYXllclRpbnRzKENvbG9yIHRpbnQpCiAgICAgICAgewogICAgICAgICAgICBmb3IgKGludCBp",
    "ID0gMDsgaSA8IDQ7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgQ29sb3IgYmFz",
    "ZUMgPSBsYXllckJhc2VDb2xvcnNbaV07CiAgICAgICAgICAgICAgICBpZiAoYmFzZUMuYSA8PSAw",
    "LjAxZiAmJiB1aU1vZGUpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgLy8g",
    "S2VlcCBkaXNhYmxlZCBsYXllcnMgdW50b3VjaGVkLgogICAgICAgICAgICAgICAgICAgIHZhciBp",
    "bWcgPSBMYXllckltYWdlKGkpOwogICAgICAgICAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCB8",
    "fCAhaW1nLmVuYWJsZWQpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAg",
    "ICAgQ29sb3IgYyA9IGJhc2VDOwogICAgICAgICAgICAgICAgYy5yID0gYmFzZUMuciAqIHRpbnQu",
    "cjsKICAgICAgICAgICAgICAgIGMuZyA9IGJhc2VDLmcgKiB0aW50Lmc7CiAgICAgICAgICAgICAg",
    "ICBjLmIgPSBiYXNlQy5iICogdGludC5iOwogICAgICAgICAgICAgICAgV3JpdGVMYXllckNvbG9y",
    "KGksIGMpOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICB2b2lkIEZsYXNoTGF5ZXJz",
    "KENvbG9yIGZsYXNoKQogICAgICAgIHsKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0",
    "OyBpKyspIFdyaXRlTGF5ZXJDb2xvcihpLCBmbGFzaCk7CiAgICAgICAgfQoKICAgICAgICB2b2lk",
    "IFJlc3RvcmVMYXllckNvbG9ycygpCiAgICAgICAgewogICAgICAgICAgICBmb3IgKGludCBpID0g",
    "MDsgaSA8IDQ7IGkrKykgV3JpdGVMYXllckNvbG9yKGksIGxheWVyQmFzZUNvbG9yc1tpXSk7CiAg",
    "ICAgICAgICAgIEFwcGx5VW5zY291dGVkVGludChpbW1lZGlhdGU6IHRydWUpOwogICAgICAgIH0K",
    "CiAgICAgICAgdm9pZCBTZXRMYXllcnNBbHBoYShmbG9hdCBhKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0OyBpKyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIENvbG9yIGMgPSBSZWFkTGF5ZXJDb2xvcihpKTsKICAgICAgICAgICAgICAgIGMuYSA9IGEg",
    "KiBsYXllckJhc2VDb2xvcnNbaV0uYTsKICAgICAgICAgICAgICAgIFdyaXRlTGF5ZXJDb2xvcihp",
    "LCBjKTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgdm9pZCBTcGF3bkdvbGRDb2lu",
    "QnVyc3QoKQogICAgICAgIHsKICAgICAgICAgICAgU3Bhd25CdXJzdChuZXcgQ29sb3IoMWYsIDAu",
    "ODRmLCAwLjJmLCAxZiksIDE0KTsKICAgICAgICB9CgogICAgICAgIHZvaWQgU3Bhd25CdXJzdChD",
    "b2xvciBjb2xvciwgaW50IGNvdW50KQogICAgICAgIHsKICAgICAgICAgICAgdmFyIHJvb3QgPSBu",
    "ZXcgR2FtZU9iamVjdCgiREtfRlhfQnVyc3QiKTsKICAgICAgICAgICAgcm9vdC50cmFuc2Zvcm0u",
    "U2V0UGFyZW50KHRyYW5zZm9ybS5wYXJlbnQgIT0gbnVsbCA/IHRyYW5zZm9ybS5wYXJlbnQgOiB0",
    "cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAgICAgICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgewog",
    "ICAgICAgICAgICAgICAgdmFyIHJ0ID0gcm9vdC5BZGRDb21wb25lbnQ8UmVjdFRyYW5zZm9ybT4o",
    "KTsKICAgICAgICAgICAgICAgIHZhciBzZWxmUnQgPSB0cmFuc2Zvcm0gYXMgUmVjdFRyYW5zZm9y",
    "bTsKICAgICAgICAgICAgICAgIGlmIChzZWxmUnQgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHsK",
    "ICAgICAgICAgICAgICAgICAgICBydC5hbmNob3JNaW4gPSBzZWxmUnQuYW5jaG9yTWluOwogICAg",
    "ICAgICAgICAgICAgICAgIHJ0LmFuY2hvck1heCA9IHNlbGZSdC5hbmNob3JNYXg7CiAgICAgICAg",
    "ICAgICAgICAgICAgcnQucGl2b3QgPSBzZWxmUnQucGl2b3Q7CiAgICAgICAgICAgICAgICAgICAg",
    "cnQuYW5jaG9yZWRQb3NpdGlvbiA9IHNlbGZSdC5hbmNob3JlZFBvc2l0aW9uOwogICAgICAgICAg",
    "ICAgICAgICAgIHJ0LnNpemVEZWx0YSA9IHNlbGZSdC5zaXplRGVsdGE7CiAgICAgICAgICAgICAg",
    "ICB9CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICByb290LnRyYW5zZm9ybS5wb3NpdGlvbiA9IHRyYW5zZm9ybS5wb3NpdGlvbjsKICAg",
    "ICAgICAgICAgfQoKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCBjb3VudDsgaSsrKQog",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgZ28gPSBuZXcgR2FtZU9iamVjdCgicCIs",
    "IHR5cGVvZihSZWN0VHJhbnNmb3JtKSk7CiAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0",
    "UGFyZW50KHJvb3QudHJhbnNmb3JtLCBmYWxzZSk7CiAgICAgICAgICAgICAgICBpZiAodWlNb2Rl",
    "KQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHZhciBpbWcgPSBnby5BZGRD",
    "b21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgICAgICAgICAgaW1nLmNvbG9yID0gY29sb3I7",
    "CiAgICAgICAgICAgICAgICAgICAgaW1nLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAg",
    "ICAgICAgICAgICB2YXIgcnQgPSBnby5HZXRDb21wb25lbnQ8UmVjdFRyYW5zZm9ybT4oKTsKICAg",
    "ICAgICAgICAgICAgICAgICBydC5zaXplRGVsdGEgPSBuZXcgVmVjdG9yMig2ZiwgNmYpOwogICAg",
    "ICAgICAgICAgICAgICAgIHJ0LmFuY2hvcmVkUG9zaXRpb24gPSBWZWN0b3IyLnplcm87CiAgICAg",
    "ICAgICAgICAgICAgICAgU3RhcnRDb3JvdXRpbmUoQnVyc3RQYXJ0aWNsZVVJKHJ0LCBVbml0eUVu",
    "Z2luZS5SYW5kb20uaW5zaWRlVW5pdENpcmNsZS5ub3JtYWxpemVkICogVW5pdHlFbmdpbmUuUmFu",
    "ZG9tLlJhbmdlKDI0ZiwgNzBmKSkpOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAg",
    "ZWxzZQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHZhciBzciA9IGdvLkFk",
    "ZENvbXBvbmVudDxTcHJpdGVSZW5kZXJlcj4oKTsKICAgICAgICAgICAgICAgICAgICBzci5jb2xv",
    "ciA9IGNvbG9yOwogICAgICAgICAgICAgICAgICAgIHNyLnNwcml0ZSA9IFNvZnRRdWFkKCk7CiAg",
    "ICAgICAgICAgICAgICAgICAgc3Iuc29ydGluZ09yZGVyID0gMjAwOwogICAgICAgICAgICAgICAg",
    "ICAgIGdvLnRyYW5zZm9ybS5sb2NhbFNjYWxlID0gVmVjdG9yMy5vbmUgKiAwLjEyZjsKICAgICAg",
    "ICAgICAgICAgICAgICBTdGFydENvcm91dGluZShCdXJzdFBhcnRpY2xlV29ybGQoZ28udHJhbnNm",
    "b3JtLCBVbml0eUVuZ2luZS5SYW5kb20uaW5zaWRlVW5pdENpcmNsZS5ub3JtYWxpemVkICogVW5p",
    "dHlFbmdpbmUuUmFuZG9tLlJhbmdlKDAuNGYsIDEuMmYpKSk7CiAgICAgICAgICAgICAgICB9CiAg",
    "ICAgICAgICAgIH0KICAgICAgICAgICAgRGVzdHJveShyb290LCAwLjg1Zik7CiAgICAgICAgfQoK",
    "ICAgICAgICBJRW51bWVyYXRvciBCdXJzdFBhcnRpY2xlVUkoUmVjdFRyYW5zZm9ybSBydCwgVmVj",
    "dG9yMiB2ZWwpCiAgICAgICAgewogICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAg",
    "IHZhciBpbWcgPSBydC5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIHdoaWxlICh0",
    "IDwgMC41NWYgJiYgcnQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcnQu",
    "YW5jaG9yZWRQb3NpdGlvbiArPSB2ZWwgKiBUaW1lLnVuc2NhbGVkRGVsdGFUaW1lOwogICAgICAg",
    "ICAgICAgICAgdmVsICo9IDAuOTJmOwogICAgICAgICAgICAgICAgaWYgKGltZyAhPSBudWxsKQog",
    "ICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHZhciBjID0gaW1nLmNvbG9yOwog",
    "ICAgICAgICAgICAgICAgICAgIGMuYSA9IDFmIC0gdCAvIDAuNTVmOwogICAgICAgICAgICAgICAg",
    "ICAgIGltZy5jb2xvciA9IGM7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICB0ICs9",
    "IFRpbWUudW5zY2FsZWREZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVs",
    "bDsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgSUVudW1lcmF0b3IgQnVyc3RQYXJ0",
    "aWNsZVdvcmxkKFRyYW5zZm9ybSB0ciwgVmVjdG9yMiB2ZWwpCiAgICAgICAgewogICAgICAgICAg",
    "ICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAgIHZhciBzciA9IHRyLkdldENvbXBvbmVudDxTcHJp",
    "dGVSZW5kZXJlcj4oKTsKICAgICAgICAgICAgVmVjdG9yMyB2ID0gbmV3IFZlY3RvcjModmVsLngs",
    "IHZlbC55LCAwZik7CiAgICAgICAgICAgIHdoaWxlICh0IDwgMC41NWYgJiYgdHIgIT0gbnVsbCkK",
    "ICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdHIucG9zaXRpb24gKz0gdiAqIFRpbWUuZGVs",
    "dGFUaW1lOwogICAgICAgICAgICAgICAgdiAqPSAwLjkyZjsKICAgICAgICAgICAgICAgIGlmIChz",
    "ciAhPSBudWxsKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHZhciBjID0g",
    "c3IuY29sb3I7CiAgICAgICAgICAgICAgICAgICAgYy5hID0gMWYgLSB0IC8gMC41NWY7CiAgICAg",
    "ICAgICAgICAgICAgICAgc3IuY29sb3IgPSBjOwogICAgICAgICAgICAgICAgfQogICAgICAgICAg",
    "ICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBu",
    "dWxsOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgU3ByaXRlIHNfcXVh",
    "ZDsKICAgICAgICBzdGF0aWMgU3ByaXRlIFNvZnRRdWFkKCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IGlmIChzX3F1YWQgIT0gbnVsbCkgcmV0dXJuIHNfcXVhZDsKICAgICAgICAgICAgdmFyIHRleCA9",
    "IG5ldyBUZXh0dXJlMkQoOCwgOCwgVGV4dHVyZUZvcm1hdC5SR0JBMzIsIGZhbHNlKTsKICAgICAg",
    "ICAgICAgdmFyIHBpeGVscyA9IG5ldyBDb2xvcls2NF07CiAgICAgICAgICAgIGZvciAoaW50IGkg",
    "PSAwOyBpIDwgNjQ7IGkrKykgcGl4ZWxzW2ldID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIHRl",
    "eC5TZXRQaXhlbHMocGl4ZWxzKTsKICAgICAgICAgICAgdGV4LkFwcGx5KCk7CiAgICAgICAgICAg",
    "IHNfcXVhZCA9IFNwcml0ZS5DcmVhdGUodGV4LCBuZXcgUmVjdCgwLCAwLCA4LCA4KSwgbmV3IFZl",
    "Y3RvcjIoMC41ZiwgMC41ZiksIDhmKTsKICAgICAgICAgICAgcmV0dXJuIHNfcXVhZDsKICAgICAg",
    "ICB9CiAgICB9Cgp9CgojaWYgVU5JVFlfRURJVE9SCi8vLyA8c3VtbWFyeT4KLy8vIHRpcDogZm9y",
    "Y2UtY2h1cmNoLWVudGVyLWhhcmR3cml0ZSDigJQgVGlwRXNjYXBlIFRpcExhZGRlciAvIFF1aWV0",
    "IFJlbWFwIHN5bmMgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAg",
    "ICAgICAvLy8gdGlwOiBmb3JjZS1zeW5jLXRpcC1sYXRjaCDigJQgVGlwTGFkZGVyIGNvbXBhbmlv",
    "bjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vLyB0aXA6IGZpeC1jaHVyY2gtZW50",
    "ZXItcmVtYXAtcmVsb2FkIOKAlCBkb21haW4tcmVsb2FkIFF1aWV0IFJlbWFwIGNvbXBhbmlvbjsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vLyB0aXA6IGZpeC1jaHVyY2gtc3RhZ2Vs",
    "YXlvdXQtcmVtYXAg4oCUIFF1aWV0IFJlbWFwIFdhaXRHYXRlIGNvbXBhbmlvbjsgU29mdFByb21v",
    "dGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vLyB0aXA6IGZvcmNlLWVuc3VyZS13YWl0Z2F0ZS1xdWll",
    "dCDigJQgUGFwZXJEb2xsIFRpcEVzY2FwZSBPbkxvYWQgRElTQUJMRUQgKEZvcmNlT3ZlcndyaXRl",
    "IEZJUlNUIG9uIFN5bmMpLgovLy8gUHJpb3IgT25Mb2FkIGRlbGF5Q2FsbCBFc2NhcGVOb3cgLyBy",
    "YXdAbWFpbiBXcml0ZUFsbFRleHQgKyBSZWZyZXNoIGNhdXNlZCBjb21waWxlIHRocmFzaAovLy8g",
    "YWZ0ZXIgIzk0IGVtcHRpZWQgRWRpdG9yIFRpcEVzY2FwZSBPbkxvYWQuIFNvZnRQcm9tb3RlIFBl",
    "cnNpc3QgdW50b3VjaGVkLiBNZW51IEZvcmNlIFN5bmMgb25seS4KLy8vIDwvc3VtbWFyeT4Kc3Rh",
    "dGljIGNsYXNzIERlbW9uS25pZ2h0UGFwZXJEb2xsVGlwRXNjYXBlSG9vawp7CiAgICBbVW5pdHlF",
    "ZGl0b3IuSW5pdGlhbGl6ZU9uTG9hZE1ldGhvZF0KICAgIHN0YXRpYyB2b2lkIEhvb2soKQogICAg",
    "ewogICAgICAgIC8vIEludGVudGlvbmFsbHkgZW1wdHkg4oCUIHRpcCBmaXgtZW50ZXItY2h1cmNo",
    "LWZ1bGwtaG9zdHMuCiAgICAgICAgLy8gS2VlcCBtZXRob2QgKyBhdHRyaWJ1dGUgc28gc3RhbGUg",
    "Y29tcGlsZWQgaG9zdHMgc3RpbGwgYmluZDsgYm9keSBtdXN0IG5ldmVyIHdyaXRlIC5jcy8ubWV0",
    "YS8uYXNzZXQuCiAgICAgICAgLy8gTkVWRVIgRXNjYXBlTm93IC8gRG93bmxvYWRTdHJpbmcgLyBX",
    "cml0ZUFsbFRleHQgLyBBc3NldERhdGFiYXNlLlJlZnJlc2ggZnJvbSBPbkxvYWQgLyBkZWxheUNh",
    "bGwuCiAgICAgICAgVW5pdHlFbmdpbmUuRGVidWcuTG9nKAogICAgICAgICAgICAiW0RlbW9uS25p",
    "Z2h0XSBQYXBlckRvbGwgVGlwRXNjYXBlIE9uTG9hZCBESVNBQkxFRCAodGlwIGZpeC1lbnRlci1j",
    "aHVyY2gtZnVsbC1ob3N0cykuICIKICAgICAgICAgICAgKyAiVXNlIEZvcmNlIFN5bmMgLyBUaXAg",
    "RXNjYXBlIC8gRGlhZ25vc2Ugb25seS4iKTsKICAgIH0KfQojZW5kaWYK"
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
    if ($written.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $written.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $head.IndexOf("battle-visualizer-cs0136", [StringComparison]::Ordinal) -lt 0) {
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
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read battle-visualizer-cs0136."
exit 0
