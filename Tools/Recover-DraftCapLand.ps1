# Recover DemonKnight tip safe-mode-ignore with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip files directly.
param(
    [string]$ProjectRoot = "",
    [string]$Ref = "b4625a2de92a5970ce613114b1b4e17bbf19e550"
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 28"
$TipId = "safe-mode-ignore"
$FallbackRef = "cursor/safe-mode-ignore-113d"
$MainSha = "b4625a2de92a5970ce613114b1b4e17bbf19e550"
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
        if ($Body.IndexOf("church-hud-dock") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("PaidBribeFee") -lt 0 -or $Body.IndexOf("BribeSurchargeGold") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("FindGetHitSlot") -lt 0 -or $Body.IndexOf("SettleExperiencedWaveRivalries") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("KNIGHT'S VALOR") -lt 0 -or $Body.IndexOf("class UnitInfoDock") -lt 0 -or $Body.IndexOf("class ChurchStarGlyphs") -lt 0 -or $Body.IndexOf("FaceIsInstalled") -lt 0) {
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
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "safe-mode-ignore"') -lt 0) {
        throw "PackageVersion is not safe-mode-ignore"
    }
    if ($Rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs") -and ($Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("HasAssignedPackageId") -lt 0 -or $Body.IndexOf("SafeModeArthurianRestore OnLoad skip") -lt 0)) {
        throw "DemonKnightSafeModeCs0260Escape.cs missing unity-slow-open OnLoad skip"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs")) {
        $missing = @()
        if ($Body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0) { $missing += "SpriteIdentityKey" }
        if ($Body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) { $missing += "GetEntityId" }
        if ($Body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0) { $missing += "safe-mode-ignore" }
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
        if ($Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("VALOR") -lt 0) { throw "PaperDollSeatView.cs missing get-hit-slot pew label" }
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs")) {
        if ($Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
            throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
        }
        if ($Body.IndexOf("IsWarbandFull") -lt 0 -or $Body.IndexOf("IsRecruitLocked") -ge 0) {
            throw "SomersetChurchUI.cs still locks seats or lost the hire cap"
        }
        if ($Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("Knight's Valor") -lt 0 -or $Body.IndexOf("EnsureHudGoldLabel") -lt 0 -or $Body.IndexOf("EnsureLegendsHudButton") -lt 0 -or $Body.IndexOf("EnsureRuntimeLegendCodexPanel") -lt 0 -or $Body.IndexOf("ApplyReadableHudText") -lt 0 -or $Body.IndexOf("SelectChurchUnit") -lt 0 -or $Body.IndexOf("DeselectChurchUnit") -lt 0 -or $Body.IndexOf("RelayoutChurchSeatsAfterDock") -lt 0 -or $Body.IndexOf("EnsureRuntimeTavernDicePanel") -lt 0 -or $Body.IndexOf("ApplyUnitInfoDockLayout") -lt 0 -or $Body.IndexOf("Horde Arrives") -lt 0 -or $Body.IndexOf("AllianceColorKey") -lt 0 -or $Body.IndexOf("#C78547") -lt 0 -or $Body.IndexOf('"Legends"') -lt 0) {
            throw "SomersetChurchUI.cs missing get-hit-slot HUD / select / dock markers"
        }
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("EnsureUnitInfoDockBuilt") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("Unit Info: Left  [on]") -lt 0 -or $Body.IndexOf("UnitInfoDock.Bottom") -ge 0)) {
        throw "MainMenuUI.cs missing Left/Right unit info dock"
    }
    if ($Rel.EndsWith("AutoBattlerEngine.cs") -and ($Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("ComputeLossGoldTotal") -lt 0 -or $Body.IndexOf("ReclaimEarlyStartBonusIfWaveLost") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("TriggerHitVisual") -lt 0 -or $Body.IndexOf("TriggerWaveVictoryScreen") -lt 0)) {
        throw "AutoBattlerEngine.cs missing EnsureExists / victory-two-cards"
    }
    if ($Rel.EndsWith("TownSplitUIController.cs") -and ($Body.IndexOf("BindRuntimeDicePanel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0)) {
        throw "TownSplitUIController.cs missing BindRuntimeDicePanel / dice ante / no-gold-bribe-plus-2g markers"
    }
    if ($Rel.EndsWith("TavernDiceMinigame.cs") -and ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0 -or $Body.IndexOf("CurrentAnteGold") -lt 0)) {
        throw "TavernDiceMinigame.cs missing church-alliances-dice ante markers"
    }
    if ($Rel.EndsWith("LegendCodexUI.cs") -and ($Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("RewireLegendsToggleButton") -lt 0 -or $Body.IndexOf("class LegendCodexUI") -lt 0)) {
        throw "LegendCodexUI.cs missing legends-panel toggle markers"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and ($Body.IndexOf("victoryRewardPicked") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("No gold this wave") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0 -or $Body.IndexOf("KeepVictoryCanvasAlive") -lt 0 -or $Body.IndexOf("EnsureExists") -lt 0)) {
        throw "MerlinResurrectionManager.cs missing victoryRewardPicked / victory-two-cards"
    }
    if ($Rel.EndsWith("DemonKnightCompatApi.cs") -and ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("WaveLossGold = 0") -lt 0)) {
        throw "DemonKnightCompatApi.cs missing no-gold-bribe-plus-2g WaveLossGold 0"
    }
    if ($Rel.EndsWith("WarbandAutosave.cs") -and ($Body.IndexOf("unlockedDraftCap") -lt 0 -or $Body.IndexOf("resolvedRivalUnitIds") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0)) {
        throw "WarbandAutosave.cs missing unlockedDraftCap / resolvedRivalUnitIds / earnedPartyRespect"
    }
    if ($Rel.EndsWith("BattlefieldVisualizer.cs") -and ($Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("PlayHitFlash") -lt 0 -or $Body.IndexOf("ResolveActor") -lt 0)) {
        throw "BattlefieldVisualizer.cs missing peasant Get Hit actor resolve"
    }
    if ($Rel.EndsWith("UnitVisualActor.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("CombatPresentationSlots.GetHit") -lt 0)) {
        throw "UnitVisualActor.cs missing Get Hit playback"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("battle Block") -lt 0 -or $Body.IndexOf("Combat Timeline") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Get Hit Tab 7 slot"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("DeferredPromoteId") -lt 0 -or $Body.IndexOf("GetEntityId") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing GetEntityId CS0619 fix"
    }
}


function Get-EmbeddedPaperDoll {
    $b64 = @(
    "Ly8gdGlwOiBzYWZlLW1vZGUtaWdub3JlIOKAlCBVbml0eSA2LjUgR2V0SW5zdGFuY2VJRCBDUzA2MTkgdXNlcyBHZXRFbnRpdHlJZDsgcGV3IG91dGxpbmUg"
    "Y2FjaGUgYW5kIEFyY2hpdGVjdCBTb2Z0UHJvbW90ZSBrZWVwIHRoZSBzYW1lIGlkZW50aXR5OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8g"
    "dGlwOiB1bml0eS1zbG93LW9wZW4g4oCUIFNhZmVNb2RlIE9uTG9hZCBubyBsb25nZXIgcmUtZG93bmxvYWRzIEVkaXRvciBob3N0cyBvbiBhIGhlYWx0aHkg"
    "bGF0ZXIgcGFja2FnZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogcGFuZWwtY3V0b2ZmLXNsb3dkb3duIOKAlCB1bml0IHBhbmVs"
    "cyBhbmQgbmV3cyBzY3JvbGwgZnVsbHk7IGNodXJjaCBleHRyYXMgbGlzdCBpcyBub3QgcmVidWlsdCBldmVyeSBmcmFtZTsgU29mdFByb21vdGUgUGVyc2lz"
    "dCB1bnRvdWNoZWQuCi8vIHRpcDogdmljdG9yeS1iYXR0bGUtbGF5b3V0IOKAlCBzbWFsbGVyIHZpY3RvcnkgYnV0dG9ucyBhbmQgY2FyZHMsIHNjcm9sbGlu"
    "ZyBpbmZvIHBhbmVscywgZXh0cmEgd2FyYmFuZCBwZXcgbGlzdCwgc21hbGxlciBiYXR0bGUgc2NlbmUgYW5kIHVuaXRzLCBIUCBiYXJzIGFib3ZlIGhlYWRz"
    "LCBuYW1lcyBvbiBob3ZlcjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogdmljdG9yeS10d28tY2FyZHMg4oCUIGVhY2ggd2F2ZSB2"
    "aWN0b3J5IHNob3dzIHR3byBkaXN0aW5jdCBjYXJkcywgUk5HLXNodWZmbGVkIGZyb20gdGhlIGZ1bGwgMTItdHlwZSByZXdhcmQgcG9vbDsgU29mdFByb21v"
    "dGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogcGVhc2FudC1oaXQtdmljdG9yeSDigJQgZW5lbXkgaGl0cyBvbiBwZWFzYW50cyBwbGF5IFRhYiA3IEdl"
    "dCBIaXQ7IHdvbiB3YXZlcyBzaG93IHRoZSB2aWN0b3J5IHNjcmVlbjsgZXhwZXJpZW5jZWQgc3Vydml2b3JzIGNsZWFyIHNldHRsZWQgcml2YWxyaWVzOyBT"
    "b2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBnZXQtaGl0LXNsb3Qg4oCUIGluY29taW5nIGhpdHMgcGxheSBUYWIgNyBHZXQgSGl0OyBk"
    "aWNlIEJsb2NrIHBsYXlzIERlZmVuZDsgZW1wdHkgR2V0IEhpdCBmYWxscyBiYWNrIHRvIERlZmVuZDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu"
    "Ci8vIHRpcDoga25pZ2h0cy12YWxvciDigJQgcGxheWVyLWZhY2luZyBGdWxsIFJlcG9ydCBoaXJlIGJvbnVzIGlzIEtuaWdodCdzIFZhbG9yOyBlZmZlY3Qg"
    "dW5jaGFuZ2VkOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBuby1nb2xkLWJyaWJlLXBsdXMtMmctY2xlYW4tb3JhbmdlIOKAlCBu"
    "byBnb2xkIG9uIHdpcGUsIFBheSBCcmliZSArMmcsIGFuZCBhIGNsZWFuZXIgZGVhci1mcmllbmQgb3JhbmdlIHJpbTsgU29mdFByb21vdGUgUGVyc2lzdCB1"
    "bnRvdWNoZWQuCi8vIHRpcDogbm8tZ29sZC1icmliZS1wbHVzLTJnIOKAlCBsb3N0IG9yIHdpcGVkIHdhdmVzIHBheSBubyBnb2xkOyBQYXkgQnJpYmUgc3Rp"
    "bGwgY2hhcmdlcyBkaXNjb3VudGVkIEJyaWJlRmVlIHBsdXMgMmc7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJyaWJlLXBsdXMt"
    "Mmcg4oCUIFBheSBCcmliZSBjaGFyZ2VzIGRpc2NvdW50ZWQgQnJpYmVGZWUgcGx1cyAyZyBleHRyYTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu"
    "Ci8vIHRpcDogbm8tZ29sZC1vbi13aXBlIOKAlCBwZXdzIHN0YXkgcHV0OyBsb3N0IHdhdmVzIHBheSBubyBnb2xkOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu"
    "dG91Y2hlZC4KLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxpZ2h0IOKAlCBkZWFyLWZyaWVuZCBvcmFuZ2UgaXMgYSBjbGVhbmVyIHNwcml0ZSByaW0sIG5v"
    "dCBhIGZpbGxlZCBib3g7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNodXJjaC1hbGxpYW5jZXMtZGljZSDigJQgc3VidGxlciBw"
    "dXJwbGUvb3JhbmdlIHNwcml0ZSByaW1zOyBxdWlja2VyIG9uZS10aGllZiByZWQgZmxhc2g7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0"
    "aXA6IGxlZ2VuZHMtcGFuZWwg4oCUIHBld3Mgc3RheSBwdXQgd2hpbGUgSFVEIExlZ2VuZHMgb3BlbnMgdGhlIHBhbmVsOyBTb2Z0UHJvbW90ZSBQZXJzaXN0"
    "IHVudG91Y2hlZC4KLy8gdGlwOiBodWQtcHVyc2UtbGVnZW5kcyDigJQgcGV3cyBzdGF5IHB1dCB3aGlsZSBSb3lhbCBHb2xkIGFuZCBMZWdlbmRzIHJldHVy"
    "biB0byB0aGUgSFVEOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBodWQtaG9yaXpvbnRhbCDigJQgcGV3cyBzdGF5IHB1dCB3aGls"
    "ZSB0aGUgY2h1cmNoIEhVRCBzdHJldGNoZXM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNwcml0ZS1odWctaGlnaGxpZ2h0IOKA"
    "lCBwdXJwbGUvb3JhbmdlIG1hcmtzIGZvbGxvdyBib2R5IHNwcml0ZSBhbHBoYSwgbm90IHRoZSBwZXcgcmVjdGFuZ2xlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0"
    "IHVudG91Y2hlZC4KLy8gdGlwOiBtYXJjaC1zcHJpdGUtaGlnaGxpZ2h0IOKAlCBwdXJwbGUgcml2YWxyeSBhbmQgb3JhbmdlIGZyaWVuZCBtYXJrcyBhcmUg"
    "c3ByaXRlIG91dGxpbmVzLCBub3QgZmlsbGVkIGJveGVzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBjaHVyY2gtc2VsZWN0LWRv"
    "Y2sg4oCUIExNQiBzZWxlY3RzLCBSTUIgZGVzZWxlY3RzOyBzZWF0IGluZGV4IHN1cnZpdmVzIGRvY2sgcmVmbG93OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu"
    "dG91Y2hlZC4KLy8gdGlwOiBjaHVyY2gtaHVkLWRvY2sg4oCUIHNraXAgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IHNpYmxpbmcgY2hhbmdlcyB3aGlsZSB0aGUg"
    "c2VhdCBpcyBkaXNhYmxpbmc7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGRyYWZ0LWNhcC1oaXJlIOKAlCBwZXdzIHN0YXkgYWNj"
    "ZXNzaWJsZTsgd2FyYmFuZCBoaXJlIGNhcCBzdGFydHMgYXQgMTA7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGRyYWZ0LWNhcC1z"
    "ZWF0IOKAlCBQYXBlckRvbGxTZWF0VmlldyBkZWNsYXJlcyBib3VuZFJlY3J1aXQgZm9yIGxvY2sgY2hyb21lOyBCb3VuZCBzdGF5czsgU29mdFByb21vdGUg"
    "UGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2FwLWxhbmQg4oCUIEZvcmNlIFN5bmMgSGFyZFJlc3RvcmVzIEdhbWVMb29wIGRyYWZ0LWNhcCBm"
    "aWVsZHMgd2l0aCBjYWxsZXJzOyBQYXBlckRvbGwgbG9jayB1c2VzIGJvdW5kUmVjcnVpdDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRp"
    "cDogZHJhZnQtY2FwLXJld2FyZHMg4oCUIGRyYWZ0IGNhcCAxMC80OCwgVW5pdHMgbi9jYXAgSFVELCBwb3N0LXdhdmUgdmljdG9yeSByZXdhcmRzOyBTb2Z0"
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2aWN0b3J5LWZvdXItcGFuZWxzIOKAlCBnb2xkIGxlZGdlciBpcyBhIGZvdXJ0aCBzY3JvbGwg"
    "cGFuZWwgYmVzaWRlIFRPUCBVTklUUyAvIERlYXRocyAvIFN1cnZpdm9yczsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogaGVhcnRz"
    "LWlubGluZS1saXN0cyDigJQgdmljdG9yeSDimaUgaW4gZWFjaCBuYW1lIHJvdyAob25lIFVuaXRSb3N0ZXJMaXN0KTsgU29mdFByb21vdGUgUGVyc2lzdCB1"
    "bnRvdWNoZWQuCi8vIHRpcDogdmV0ZXJhbi1zdGFycyDigJQgZWFjaCBzdXJ2aXZlZCB3YXZlIGFkZHMgb25lIOKYhSwgdW5jYXBwZWQ7IFNvZnRQcm9tb3Rl"
    "IFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHJpdmFscnktaGlnaGxpZ2h0IOKAlCBTZXRSaXZhbHJ5Q292ZXIgcGFpbnRzIGEgcHVycGxlIHBhcnRseSB0"
    "cmFuc3BhcmVudCB3YXNoIG9uIGxpdmUgcml2YWxzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBzZWF0dmlldy1zeW5jLWxhbmQg"
    "4oCUIEZvcmNlIFN5bmMgbXVzdCBrZWVwIEZsYXNoVGhpZWZHbGludCBpbnNpZGUgUGFwZXJEb2xsU2VhdFZpZXc7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50"
    "b3VjaGVkLgovLyB0aXA6IHNlYXR2aWV3LWNvbXBpbGUtc2NvcGUg4oCUIEZsYXNoVGhpZWZHbGludCBsaXZlcyBpbnNpZGUgUGFwZXJEb2xsU2VhdFZpZXcs"
    "IGJlZm9yZSBNb2R1bGFyU3ByaXRlQW5pbWF0b3I7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNlYXR2aWV3LWZsYXNodGhpZWYt"
    "Y3MwMTAzIOKAlCBFbnN1cmVNb2R1bGFyTGF5ZXJzICsgRmxhc2hUaGllZkdsaW50IHN0YXkgb24gdGhlIHNlYXQgdmlldzsgU29mdFByb21vdGUgUGVyc2lz"
    "dCB1bnRvdWNoZWQuCi8vIHRpcDoga2V5Ym9hcmQtc2VsZWN0b3Ig4oCUIFNldEtleWJvYXJkRm9jdXNlZCBmb3IgV0FTRC9hcnJvdyBwZXcgZm9jdXM7IFNv"
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHdhcmJhbmQtaW50ZWwtdGhpZWYg4oCUIGhpcmUgcmV2ZWFsIFZGWCBvbmx5IChubyBmcmVl"
    "IFNjb3V0IHVubG9jayk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGZhdm9yaXRlLWhlYXJ0LWxhbmQg4oCUIEZhdm9yaXRlSGVh"
    "cnRCYWRnZSBjb21waWxlcyBmcm9tIEdhbWVEYXRhVHlwZXMgKyBIYXJkUmVzdG9yZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDog"
    "Zml4LWJhdHRsZS1mYWNpbmctYXBwbHkg4oCUIENodXJjaCBib2R5IE1VU1Qga2VlcCAoKSA9PiBDbG9zZUZsb2F0aW5nTW9kYWxzKCkgd3JhcHMgKENTMTUw"
    "Myk7IFRpcExhZGRlciBIYXJkVGlwLXBpbiBDaHVyY2ggRklSU1Q7IFNvZnRQcm9tb3RlIFBlcnNpc3QgbmV2ZXIgZWRpdC4gVHJ5QmxvY2sgcmV0YWluZWQu"
    "Ci8vIHRpcDogZml4LWJhdHRsZS1mYWNpbmctYXBwbHkg4oCUIEFyY2hpdGVjdCBGbGlwIEdvb2QvRXZpbCBmYWNpbmcgYXBwbGllcyBpbiBiYXR0bGU7IFNv"
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQuCi8vIHRpcDogdGlwbGFkZGVyLWNodXJjaC1s"
    "YW1iZGEtcGluIOKAlCBDaHVyY2ggVW5pdHlBY3Rpb24gd3JhcCBDbG9zZUZsb2F0aW5nTW9kYWxzIChDUzE1MDMpOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu"
    "dG91Y2hlZC4KLy8gdGlwOiB0aXBlc2NhcGUtaGFyZHRpcC1maXJzdCDigJQgSGFyZFRpcC1waW4gRklSU1QgdmlhIFRpcEVzY2FwZSBUaXBMYWRkZXI7IFNv"
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHN5bmMtcGluLWhhcmR0aXAtYWN0b3JzIOKAlCBUaXBMYWRkZXIgTXVzdFJlc3RvcmUgSGFy"
    "ZFRpcC1waW4gVVZBL1ZTQi9DaHVyY2g7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQu"
    "Ci8vIHRpcDogc3luYy1hY2NlcHQtdGlwLWFjdG9ycyDigJQgY29tcGFuaW9uIHRpcCBidW1wOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8g"
    "dGlwOiBiYXR0bGUtYmctZnVsbHNjcmVlbiDigJQgYmF0dGxlIEJHIGNvdmVyIGZ1bGxzY3JlZW47IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLiBU"
    "cnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQuCi8vIHRpcDogZml4LXN0YXJzLWJsZWVkLXBhbmVscyDigJQgcGV3IOKYhSBuZXZlciBibGVlZCB0"
    "aHJvdWdoIHRvd24gbW9kYWxzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4gVHJ5QmxvY2tQYXVzZWRUb3duQWN0aW9uIHJldGFpbmVkLgovLyB0"
    "aXA6IGZvcmNlLXdyaXRlLXRpcC1hY3RvcnMtbWVudSDigJQgZW1iZWQgQXJ0aHVyaWFuLyEhISBGb3JjZSBXcml0ZSBUaXAgQWN0b3JzIE9ubHkgKEhhcmRU"
    "aXAtcGluIEdhbWVMb29wK1VWQStWU0IrQ2h1cmNoOyBubyBUaXBMYWRkZXIgRm9yY2UgU3luYyk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgbmV2ZXIgZWRpdC4K"
    "dXNpbmcgU3lzdGVtOwp1c2luZyBVbml0eUVuZ2luZTsKdXNpbmcgVW5pdHlFbmdpbmUuRXZlbnRTeXN0ZW1zOwp1c2luZyBVbml0eUVuZ2luZS5VSTsKdXNp"
    "bmcgVE1Qcm87CnVzaW5nIFN5c3RlbS5Db2xsZWN0aW9uczsKdXNpbmcgU3lzdGVtLkNvbGxlY3Rpb25zLkdlbmVyaWM7CgpuYW1lc3BhY2UgQXJ0aHVyaWFu"
    "QXV0b2JhdHRsZXIKewogICAgLy8vIDxzdW1tYXJ5PgogICAgLy8vIFBldyBzZWF0OiBzaW5nbGUgU3ByaXRlIG9uIEJvZHkgKG5vIHBhcGVyZG9sbCBPdXRm"
    "aXQvSGVhZC9Qcm9wIHN0YWNrKS4KICAgIC8vLyBEcml2ZW4gYnkgPHNlZSBjcmVmPSJUb3duc2ZvbGtBcHBlYXJhbmNlIi8+LnBvc2VJbmRleCDihpIgTW9k"
    "dWxhclNwcml0ZUxpYnJhcnkuYmFzZVBvc2VzLgogICAgLy8vIDwvc3VtbWFyeT4KICAgIHB1YmxpYyBjbGFzcyBQYXBlckRvbGxTZWF0VmlldyA6IE1vbm9C"
    "ZWhhdmlvdXIKICAgIHsKICAgICAgICBwdWJsaWMgSW1hZ2UgYm9keUxheWVyOwogICAgICAgIHB1YmxpYyBJbWFnZSBvdXRmaXRMYXllcjsKICAgICAgICBw"
    "dWJsaWMgSW1hZ2UgaGVhZExheWVyOwogICAgICAgIHB1YmxpYyBJbWFnZSBwcm9wTGF5ZXI7CiAgICAgICAgcHVibGljIEltYWdlIG1vb2RMYXllcjsKICAg"
    "ICAgICBwdWJsaWMgQnV0dG9uIHNlYXRCdXR0b247CiAgICAgICAgcHVibGljIFRleHRNZXNoUHJvVUdVSSBzZWF0TGFiZWw7CiAgICAgICAgcHVibGljIFJl"
    "Y3J1aXRJbnN0YW5jZSBCb3VuZCB7IGdldDsgcHJpdmF0ZSBzZXQ7IH0KICAgICAgICAvLyB0aXA6IGRyYWZ0LWNhcC1oaXJlIOKAlCBib3VuZFJlY3J1aXQg"
    "c3RheXMgZGVjbGFyZWQgb24gUGFwZXJEb2xsU2VhdFZpZXcuIFBld1NlYXRIb3ZlckhpZ2hsaWdodC5ib3VuZFJlY3J1aXQgaXMgYSBkaWZmZXJlbnQgY2xh"
    "c3MuIFNlYXRzIGFyZSBuZXZlciBsb2NrZWQgYnkgZHJhZnQgY2FwLgogICAgICAgIFJlY3J1aXRJbnN0YW5jZSBib3VuZFJlY3J1aXQ7CiAgICAgICAgLy8v"
    "IDxzdW1tYXJ5PnRpcDogY2h1cmNoLXNlbGVjdC1kb2NrIOKAlCBwZXcgaW5kZXgga2VwdCBzbyBkb2NrIHJlZmxvdyBuZXZlciByZWJ1aWxkcyBzZWF0cy48"
    "L3N1bW1hcnk+CiAgICAgICAgcHVibGljIGludCBTZWF0SW5kZXggeyBnZXQ7IHByaXZhdGUgc2V0OyB9ID0gLTE7CgogICAgICAgIHN0YXRpYyBib29sIF9s"
    "b2dnZWRGaXJzdEJpbmQ7CgogICAgICAgIHB1YmxpYyB2b2lkIFJlbWVtYmVyU2VhdEluZGV4KGludCBzZWF0SW5kZXgpCiAgICAgICAgewogICAgICAgICAg"
    "ICBTZWF0SW5kZXggPSBzZWF0SW5kZXg7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+TGVnYWN5OiBsZWZ0LWNsaWNrID0gc2VsZWN0LiBQcmVm"
    "ZXIgdGhlIGhvdmVyL1JNQiBvdmVybG9hZC48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQmluZChSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCwgU3lz"
    "dGVtLkFjdGlvbjxSZWNydWl0SW5zdGFuY2U+IG9uQ2xpY2spID0+CiAgICAgICAgICAgIEJpbmQoCiAgICAgICAgICAgICAgICByZWNydWl0LAogICAgICAg"
    "ICAgICAgICAgb25MZWZ0Q2xpY2s6ICgpID0+IG9uQ2xpY2s/Lkludm9rZShyZWNydWl0KSwKICAgICAgICAgICAgICAgIG9uSG92ZXI6IG51bGwsCiAgICAg"
    "ICAgICAgICAgICBvblJpZ2h0Q2xpY2s6ICgpID0+IG9uQ2xpY2s/Lkludm9rZShyZWNydWl0KSk7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAv"
    "Ly8gSG92ZXIg4oaSIHVuaXQgaW5mbyAobm8gbG9jaykuIExNQiDihpIgc2VsZWN0LiBSTUIg4oaSIGRlc2VsZWN0LgogICAgICAgIC8vLyA8L3N1bW1hcnk+"
    "CiAgICAgICAgcHVibGljIHZvaWQgQmluZCgKICAgICAgICAgICAgUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQsCiAgICAgICAgICAgIEFjdGlvbiBvbkxlZnRD"
    "bGljaywKICAgICAgICAgICAgQWN0aW9uIG9uSG92ZXIsCiAgICAgICAgICAgIEFjdGlvbiBvblJpZ2h0Q2xpY2spCiAgICAgICAgICAgID0+IEJpbmQocmVj"
    "cnVpdCwgb25MZWZ0Q2xpY2ssIG9uSG92ZXIsIG9uUmlnaHRDbGljaywgdXNlTGlicmFyeUFydDogdHJ1ZSk7CgogICAgICAgIC8vLyA8cGFyYW0gbmFtZT0i"
    "dXNlTGlicmFyeUFydCI+CiAgICAgICAgLy8vIEZhbHNlID0gY2h1cmNoIHBld3M6IGNhbGxlciBwYWludHMgQk9EWSB2aWEgQ2xhc3NTcHJpdGVQb29sIC8g"
    "U3RhZ2VMYXlvdXQgYXNzaWduLWd1aWRlCiAgICAgICAgLy8vIHRoZW4gb3B0aW9uYWwgRkFDRSBvdmVybGF5IHZpYSBBcHBseUZhY2VPdmVybGF5IChUYWIg"
    "NSkuIE5ldmVyIGZhY2UtYXMtYm9keS4KICAgICAgICAvLy8gPC9wYXJhbT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kKAogICAgICAgICAgICBSZWNydWl0"
    "SW5zdGFuY2UgcmVjcnVpdCwKICAgICAgICAgICAgQWN0aW9uIG9uTGVmdENsaWNrLAogICAgICAgICAgICBBY3Rpb24gb25Ib3ZlciwKICAgICAgICAgICAg"
    "QWN0aW9uIG9uUmlnaHRDbGljaywKICAgICAgICAgICAgYm9vbCB1c2VMaWJyYXJ5QXJ0KQogICAgICAgIHsKICAgICAgICAgICAgQm91bmQgPSByZWNydWl0"
    "OwogICAgICAgICAgICBib3VuZFJlY3J1aXQgPSByZWNydWl0OwogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9kdWxhckxheWVycygpOwogICAg"
    "ICAgICAgICBIaWRlTm9uTW9kdWxhckltYWdlcyhsYXllcnMpOwoKICAgICAgICAgICAgaWYgKHJlY3J1aXQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAg"
    "ICAgICAgICAgICAgaWYgKHJlY3J1aXQuYXBwZWFyYW5jZSA9PSBudWxsICYmIHVzZUxpYnJhcnlBcnQpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAg"
    "ICAgICAgICAgdmFyIGxpYiA9IFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuTGlicmFyeTsKICAgICAgICAgICAgICAgICAgICByZWNydWl0LmFwcGVhcmFuY2Ug"
    "PSBUb3duc2ZvbGtBcHBlYXJhbmNlLkdlbmVyYXRlKAogICAgICAgICAgICAgICAgICAgICAgICByZWNydWl0LnVuaXRUeXBlLCByZWNydWl0LnVuaXRJRCwg"
    "cmVjcnVpdC5wZXdTZWF0SW5kZXgsIGxpYik7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICByZWNydWl0LmFwcGVhcmFuY2U/LkJpbmRTZWF0"
    "U2FsdChyZWNydWl0LnBld1NlYXRJbmRleCk7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmICh1c2VMaWJyYXJ5QXJ0KQogICAgICAgICAgICB7CiAg"
    "ICAgICAgICAgICAgICBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkFwcGx5KHJlY3J1aXQ/LmFwcGVhcmFuY2UsIGxheWVycywgcmVjcnVpdCk7CiAgICAgICAg"
    "ICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAobGF5ZXJzLmJvZHkgIT0gbnVsbCkKICAgICAgICAgICAg"
    "ICAgIHsKICAgICAgICAgICAgICAgICAgICBsYXllcnMuYm9keS5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LmNvbG9y"
    "ID0gbmV3IENvbG9yKDAuMTJmLCAwLjEwZiwgMC4wOWYsIDAuNDBmKTsKICAgICAgICAgICAgICAgICAgICBsYXllcnMuYm9keS5lbmFibGVkID0gdHJ1ZTsK"
    "ICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGlmIChsYXllcnMub3V0Zml0ICE9IG51bGwpIHsgbGF5ZXJzLm91dGZpdC5zcHJpdGUgPSBudWxs"
    "OyBsYXllcnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICAgICAgaWYgKGxheWVycy5oZWFkICE9IG51bGwpIHsgbGF5ZXJzLmhlYWQu"
    "c3ByaXRlID0gbnVsbDsgbGF5ZXJzLmhlYWQuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgICAgICBpZiAobGF5ZXJzLnByb3AgIT0gbnVsbCkgeyBs"
    "YXllcnMucHJvcC5zcHJpdGUgPSBudWxsOyBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKCFf"
    "bG9nZ2VkRmlyc3RCaW5kICYmIHJlY3J1aXQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgX2xvZ2dlZEZpcnN0QmluZCA9IHRydWU7"
    "CiAgICAgICAgICAgICAgICBzdHJpbmcgYm9keU5hbWUgPSBsYXllcnMuYm9keSAhPSBudWxsICYmIGxheWVycy5ib2R5LnNwcml0ZSAhPSBudWxsCiAgICAg"
    "ICAgICAgICAgICAgICAgPyBsYXllcnMuYm9keS5zcHJpdGUubmFtZSA6ICJOVUxMIjsKICAgICAgICAgICAgICAgIERlYnVnLkxvZygKICAgICAgICAgICAg"
    "ICAgICAgICAkIltEZW1vbktuaWdodF0gRmlyc3QgcGV3IEJpbmQgJ3tyZWNydWl0LmNoYXJhY3Rlck5hbWV9JyB1c2VMaWJyYXJ5QXJ0PXt1c2VMaWJyYXJ5"
    "QXJ0fSBib2R5PXtib2R5TmFtZX0iKTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKG1vb2RMYXllciAhPSBudWxsKQogICAgICAgICAgICB7CiAg"
    "ICAgICAgICAgICAgICBtb29kTGF5ZXIuc3ByaXRlID0gcmVjcnVpdCAhPSBudWxsID8gcmVjcnVpdC5tb29kT3ZlcmxheVNwcml0ZSA6IG51bGw7CiAgICAg"
    "ICAgICAgICAgICBtb29kTGF5ZXIuZW5hYmxlZCA9IHJlY3J1aXQgIT0gbnVsbCAmJiByZWNydWl0Lm1vb2RPdmVybGF5U3ByaXRlICE9IG51bGw7CiAgICAg"
    "ICAgICAgICAgICBtb29kTGF5ZXIudHJhbnNmb3JtLlNldEFzTGFzdFNpYmxpbmcoKTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKHNlYXRMYWJl"
    "bCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBib29sIGhhc0FydCA9IGxheWVycy5ib2R5ICE9IG51bGwgJiYgbGF5ZXJzLmJvZHku"
    "c3ByaXRlICE9IG51bGw7CiAgICAgICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxsICYmIHJlY3J1aXQuaXNTaXJlbkVuY2hhbnRyZXNzKSBzZWF0TGFi"
    "ZWwudGV4dCA9ICLimaoiOwogICAgICAgICAgICAgICAgZWxzZSBpZiAoIWhhc0FydCAmJiByZWNydWl0ICE9IG51bGwpIHNlYXRMYWJlbC50ZXh0ID0gcmVj"
    "cnVpdC51bml0VHlwZS5Ub1N0cmluZygpWy4uMV07CiAgICAgICAgICAgICAgICBlbHNlIHNlYXRMYWJlbC50ZXh0ID0gIiI7CiAgICAgICAgICAgICAgICBp"
    "ZiAocmVjcnVpdCAhPSBudWxsICYmIHJlY3J1aXQuaGFzU3BvbnNvcnNFZGdlKQogICAgICAgICAgICAgICAgICAgIHNlYXRMYWJlbC50ZXh0ID0gc3RyaW5n"
    "LklzTnVsbE9yRW1wdHkoc2VhdExhYmVsLnRleHQpID8gIuKYhSBWQUxPUiIgOiBzZWF0TGFiZWwudGV4dCArICIg4piFIjsKICAgICAgICAgICAgICAgIGlm"
    "IChyZWNydWl0ICE9IG51bGwgJiYgRHJhZnRDYXBSZXdhcmRzLklzQm91bnR5U2VhdChyZWNydWl0KSkKICAgICAgICAgICAgICAgICAgICBzZWF0TGFiZWwu"
    "dGV4dCA9IHN0cmluZy5Jc051bGxPckVtcHR5KHNlYXRMYWJlbC50ZXh0KSA/ICIrMTAwZyIgOiBzZWF0TGFiZWwudGV4dCArICIgKzEwMGciOwogICAgICAg"
    "ICAgICB9CgogICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxsICYmIHJlY3J1aXQuSXNNZWxlZVN0dWNrSW5CYWNrUm93ICYmIHNlYXRMYWJlbCAhPSBu"
    "dWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBzZWF0TGFiZWwuY29sb3IgPSBuZXcgQ29sb3IoMWYsIDAuNzJmLCAwLjJmKTsKICAgICAgICAg"
    "ICAgICAgIGlmIChzdHJpbmcuSXNOdWxsT3JFbXB0eShzZWF0TGFiZWwudGV4dCkpIHNlYXRMYWJlbC50ZXh0ID0gIiEiOwogICAgICAgICAgICB9CiAgICAg"
    "ICAgICAgIGVsc2UgaWYgKHNlYXRMYWJlbCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAoYm91bmRSZWNydWl0ICE9IG51bGwg"
    "JiYgRHJhZnRDYXBSZXdhcmRzLklzQm91bnR5U2VhdChib3VuZFJlY3J1aXQpKQogICAgICAgICAgICAgICAgICAgIHNlYXRMYWJlbC5jb2xvciA9IG5ldyBD"
    "b2xvcigxZiwgMC44NGYsIDAuMjJmKTsKICAgICAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgICAgICAgICBzZWF0TGFiZWwuY29sb3IgPSBuZXcgQ29s"
    "b3IoMC45NWYsIDAuOWYsIDAuOGYpOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbiA9PSBudWxsKSBzZWF0QnV0dG9uID0gR2V0"
    "Q29tcG9uZW50PEJ1dHRvbj4oKSA/PyBnYW1lT2JqZWN0LkFkZENvbXBvbmVudDxCdXR0b24+KCk7CiAgICAgICAgICAgIHNlYXRCdXR0b24uaW50ZXJhY3Rh"
    "YmxlID0gdHJ1ZTsKICAgICAgICAgICAgaWYgKHNlYXRCdXR0b24udGFyZ2V0R3JhcGhpYyA9PSBudWxsICYmIGxheWVycy5ib2R5ICE9IG51bGwpCiAgICAg"
    "ICAgICAgICAgICBzZWF0QnV0dG9uLnRhcmdldEdyYXBoaWMgPSBsYXllcnMuYm9keTsKICAgICAgICAgICAgLy8gTm8gQ29sb3JUaW50IHdhc2gg4oCUIFBl"
    "d1NlYXRIb3ZlckhpZ2hsaWdodCBkcmF3cyBhbiBvdXRsaW5lIHNvIGFydCBzdGF5cyByZWFkYWJsZS4KICAgICAgICAgICAgc2VhdEJ1dHRvbi50cmFuc2l0"
    "aW9uID0gU2VsZWN0YWJsZS5UcmFuc2l0aW9uLk5vbmU7CiAgICAgICAgICAgIHNlYXRCdXR0b24ub25DbGljay5SZW1vdmVBbGxMaXN0ZW5lcnMoKTsKICAg"
    "ICAgICAgICAgaWYgKG9uTGVmdENsaWNrICE9IG51bGwpCiAgICAgICAgICAgICAgICBzZWF0QnV0dG9uLm9uQ2xpY2suQWRkTGlzdGVuZXIoKCkgPT4gb25M"
    "ZWZ0Q2xpY2soKSk7CgogICAgICAgICAgICBQZXdTZWF0SG92ZXJIaWdobGlnaHQuRW5zdXJlKAogICAgICAgICAgICAgICAgZ2FtZU9iamVjdCwKICAgICAg"
    "ICAgICAgICAgIHJlY3J1aXQgIT0gbnVsbCwKICAgICAgICAgICAgICAgIG9uSG92ZXJJbmZvOiBvbkhvdmVyLAogICAgICAgICAgICAgICAgb25SaWdodENs"
    "aWNrOiBvblJpZ2h0Q2xpY2spOwogICAgICAgICAgICBHZXRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpPy5CaW5kUmVjcnVpdChyZWNydWl0"
    "KTsKICAgICAgICAgICAgVmljdG9yeVN0YXJCYWRnZS5BcHBseSh0cmFuc2Zvcm0sIHJlY3J1aXQpOwogICAgICAgICAgICBGYXZvcml0ZUhlYXJ0QmFkZ2Uu"
    "QXBwbHkodHJhbnNmb3JtLCByZWNydWl0KTsKCiAgICAgICAgICAgIHZhciBhbmltID0gTW9kdWxhclNwcml0ZUFuaW1hdG9yLkVuc3VyZU9uKGdhbWVPYmpl"
    "Y3QpOwogICAgICAgICAgICBpZiAodXNlTGlicmFyeUFydCkKICAgICAgICAgICAgICAgIGFuaW0/LkNvbmZpZ3VyZVBhcGVyRG9sbCh0aGlzLCByZWNydWl0"
    "KTsKICAgICAgICAgICAgZWxzZQogICAgICAgICAgICAgICAgYW5pbT8uQ29uZmlndXJlQXNzaWduZWRPbmx5UGFwZXJEb2xsKHRoaXMsIHJlY3J1aXQpOwog"
    "ICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PkZvcmNlIGJvZHkgdG8gU3RhZ2UgUGxhY2VyIC8gVGFiIDQgY2xhc3MtcG9vbCBzcHJpdGUgKG5ldmVy"
    "IGEgVGFiIDUgZmFjZSkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEFwcGx5QXNzaWduZWRCb2R5U3ByaXRlKFNwcml0ZSBzcCkKICAgICAgICB7"
    "CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVOb25Nb2R1bGFySW1hZ2VzKGxheWVycyk7"
    "CiAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIC8vIFNvZnQtZmFpbDogcmVmdXNlIGZhY2UtcG9vbCBz"
    "cHJpdGVzIGFzIGJvZHkuCiAgICAgICAgICAgIGlmIChzcCAhPSBudWxsICYmIExlZ2VuZFBld1BvcnRyYWl0QXBwbGllci5Jc0ZhY2VQb29sU3ByaXRlKHNw"
    "KSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgRGVidWcuTG9nV2FybmluZygiW0RlbW9uS25pZ2h0XSBTb2Z0LWZhaWwgQXBwbHlBc3NpZ25lZEJv"
    "ZHlTcHJpdGU6IHJlZnVzaW5nIGZhY2UtcG9vbCBzcHJpdGUgIiArIHNwLm5hbWUpOwogICAgICAgICAgICAgICAgc3AgPSBudWxsOwogICAgICAgICAgICB9"
    "CiAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IHNwOwogICAgICAgICAgICBsYXllcnMuYm9keS5jb2xvciA9IENvbG9yLndoaXRlOwogICAgICAg"
    "ICAgICBsYXllcnMuYm9keS5lbmFibGVkID0gc3AgIT0gbnVsbDsKICAgICAgICAgICAgbGF5ZXJzLmJvZHkucHJlc2VydmVBc3BlY3QgPSB0cnVlOwogICAg"
    "ICAgICAgICBpZiAobGF5ZXJzLm91dGZpdCAhPSBudWxsKSB7IGxheWVycy5vdXRmaXQuc3ByaXRlID0gbnVsbDsgbGF5ZXJzLm91dGZpdC5lbmFibGVkID0g"
    "ZmFsc2U7IH0KICAgICAgICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwpIHsgbGF5ZXJzLnByb3Auc3ByaXRlID0gbnVsbDsgbGF5ZXJzLnByb3AuZW5h"
    "YmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIC8vIEtlZXAgZXhpc3RpbmcgZmFjZSBvdmVybGF5IGlmIGFueSDigJQgQXBwbHlGYWNlT3ZlcmxheSBzZXRz"
    "IEhlYWQgc2VwYXJhdGVseS4KICAgICAgICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAg"
    "ICBpZiAoYW5pbSAhPSBudWxsKSBhbmltLkxvY2tCb2R5U3ByaXRlKHRydWUpOwogICAgICAgICAgICBHZXRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxp"
    "Z2h0PigpPy5SZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyBPcHRpb25hbCBUYWIg"
    "NSBmYWNlLW9ubHkgb3ZlcmxheSBvbiBIZWFkLiBOZXZlciB3cml0ZXMgYm9keVNwcml0ZS4KICAgICAgICAvLy8gU29mdC1mYWlscyBib2R5LXBvb2wgc3By"
    "aXRlcyBhc3NpZ25lZCBhcyBmYWNlcy4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEFwcGx5RmFjZU92ZXJsYXkoU3ByaXRl"
    "IGZhY2UpCiAgICAgICAgewogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9kdWxhckxheWVycygpOwogICAgICAgICAgICBpZiAobGF5ZXJzLmhl"
    "YWQgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoZmFjZSAhPSBudWxsICYmIExlZ2VuZFBld1BvcnRyYWl0QXBwbGllci5Jc0JvZHlQb29sU3By"
    "aXRlKGZhY2UpKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBEZWJ1Zy5Mb2dXYXJuaW5nKCJbRGVtb25LbmlnaHRdIFNvZnQtZmFpbCBBcHBseUZh"
    "Y2VPdmVybGF5OiByZWZ1c2luZyBib2R5LXBvb2wgc3ByaXRlICIgKyBmYWNlLm5hbWUpOwogICAgICAgICAgICAgICAgZmFjZSA9IG51bGw7CiAgICAgICAg"
    "ICAgIH0KICAgICAgICAgICAgbGF5ZXJzLmhlYWQuc3ByaXRlID0gZmFjZTsKICAgICAgICAgICAgbGF5ZXJzLmhlYWQuY29sb3IgPSBDb2xvci53aGl0ZTsK"
    "ICAgICAgICAgICAgbGF5ZXJzLmhlYWQucHJlc2VydmVBc3BlY3QgPSB0cnVlOwogICAgICAgICAgICBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFjZSAhPSBu"
    "dWxsOwogICAgICAgICAgICBpZiAoQm91bmQgIT0gbnVsbCkKICAgICAgICAgICAgICAgIEJvdW5kLmhlYWRTcHJpdGUgPSBmYWNlOwogICAgICAgICAgICBH"
    "ZXRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpPy5SZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1t"
    "YXJ5PlNvbGlkIC8gZW1wdHkgc2VhdCDigJQgbm8gbGlicmFyeSBjb3B5Ljwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBDbGVhckJvZHlUb1NvbGlk"
    "KCkKICAgICAgICB7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVOb25Nb2R1bGFySW1h"
    "Z2VzKGxheWVycyk7CiAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9"
    "IG51bGw7CiAgICAgICAgICAgIGxheWVycy5ib2R5LmNvbG9yID0gbmV3IENvbG9yKDAuMTJmLCAwLjEwZiwgMC4wOWYsIDAuNDBmKTsKICAgICAgICAgICAg"
    "bGF5ZXJzLmJvZHkuZW5hYmxlZCA9IHRydWU7CiAgICAgICAgICAgIGlmIChsYXllcnMub3V0Zml0ICE9IG51bGwpIHsgbGF5ZXJzLm91dGZpdC5zcHJpdGUg"
    "PSBudWxsOyBsYXllcnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAobGF5ZXJzLmhlYWQgIT0gbnVsbCkgeyBsYXllcnMuaGVh"
    "ZC5zcHJpdGUgPSBudWxsOyBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwpIHsgbGF5"
    "ZXJzLnByb3Auc3ByaXRlID0gbnVsbDsgbGF5ZXJzLnByb3AuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIHZhciBhbmltID0gR2V0Q29tcG9uZW50"
    "PE1vZHVsYXJTcHJpdGVBbmltYXRvcj4oKTsKICAgICAgICAgICAgaWYgKGFuaW0gIT0gbnVsbCkgYW5pbS5Mb2NrQm9keVNwcml0ZSh0cnVlKTsKICAgICAg"
    "ICB9CgogICAgICAgIHB1YmxpYyB2b2lkIEJpbmRFbXB0eSgpCiAgICAgICAgewogICAgICAgICAgICBCb3VuZCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5k"
    "UmVjcnVpdCA9IG51bGw7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIGlmIChsYXllcnMuYm9k"
    "eSAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBsYXllcnMuYm9keS5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICAgICAgbGF5ZXJz"
    "LmJvZHkuY29sb3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5ZiwgMC40MGYpOwogICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuZW5hYmxlZCA9"
    "IHRydWU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgaWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgbGF5ZXJzLm91dGZpdC5lbmFibGVkID0gZmFsc2U7"
    "CiAgICAgICAgICAgIGlmIChsYXllcnMuaGVhZCAhPSBudWxsKSBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGlmIChsYXllcnMu"
    "cHJvcCAhPSBudWxsKSBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGlmIChtb29kTGF5ZXIgIT0gbnVsbCkgbW9vZExheWVyLmVu"
    "YWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKHNlYXRMYWJlbCAhPSBudWxsKSBzZWF0TGFiZWwudGV4dCA9ICIiOwogICAgICAgICAgICBWaWN0b3J5"
    "U3RhckJhZGdlLkNsZWFyKHRyYW5zZm9ybSk7CiAgICAgICAgICAgIEZhdm9yaXRlSGVhcnRCYWRnZS5DbGVhcih0cmFuc2Zvcm0pOwogICAgICAgICAgICB2"
    "YXIgYW5pbSA9IEdldENvbXBvbmVudDxNb2R1bGFyU3ByaXRlQW5pbWF0b3I+KCk7CiAgICAgICAgICAgIGlmIChhbmltICE9IG51bGwpIGFuaW0uZW5hYmxl"
    "ZCA9IGZhbHNlOwogICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbiAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBzZWF0QnV0dG9uLm9u"
    "Q2xpY2suUmVtb3ZlQWxsTGlzdGVuZXJzKCk7CiAgICAgICAgICAgICAgICBzZWF0QnV0dG9uLmludGVyYWN0YWJsZSA9IGZhbHNlOwogICAgICAgICAgICB9"
    "CiAgICAgICAgICAgIFBld1NlYXRIb3ZlckhpZ2hsaWdodC5FbnN1cmUoZ2FtZU9iamVjdCwgZmFsc2UsIG51bGwsIG51bGwpOwogICAgICAgIH0KCiAgICAg"
    "ICAgcHVibGljIFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuTGF5ZXJTZXQgRW5zdXJlTW9kdWxhckxheWVycygpCiAgICAgICAgewogICAgICAgICAgICAvLyBN"
    "aWdyYXRlIGxlZ2FjeSBzaW5nbGUgSW1hZ2Ugb24gcm9vdCDihpIgQm9keSBjaGlsZCB3aGVuIG5lZWRlZC4KICAgICAgICAgICAgaWYgKGJvZHlMYXllciAh"
    "PSBudWxsICYmIGJvZHlMYXllci50cmFuc2Zvcm0gPT0gdHJhbnNmb3JtKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAvLyBLZWVwIHJlZmVyZW5j"
    "ZTsgRW5zdXJlQ2hpbGRMYXllcnMgd2lsbCBjcmVhdGUgbmFtZWQgY2hpbGRyZW4uCiAgICAgICAgICAgICAgICBib2R5TGF5ZXIgPSBudWxsOwogICAgICAg"
    "ICAgICB9CgogICAgICAgICAgICB2YXIgc2V0ID0gVG93bnNmb2xrVmlzdWFsQXBwbGllci5FbnN1cmVDaGlsZExheWVycyh0cmFuc2Zvcm0sIGNyZWF0ZUlm"
    "TWlzc2luZzogdHJ1ZSk7CiAgICAgICAgICAgIGJvZHlMYXllciA9IHNldC5ib2R5OwogICAgICAgICAgICBvdXRmaXRMYXllciA9IHNldC5vdXRmaXQ7CiAg"
    "ICAgICAgICAgIGhlYWRMYXllciA9IHNldC5oZWFkOwogICAgICAgICAgICBwcm9wTGF5ZXIgPSBzZXQucHJvcDsKCiAgICAgICAgICAgIC8vIFJvb3QgSW1h"
    "Z2UgKGlmIGFueSkgc2hvdWxkIG5vdCBmaWdodCB3aXRoIGxheWVyZWQgY2hpbGRyZW4uCiAgICAgICAgICAgIHZhciByb290SW1nID0gR2V0Q29tcG9uZW50"
    "PEltYWdlPigpOwogICAgICAgICAgICBpZiAocm9vdEltZyAhPSBudWxsICYmIHJvb3RJbWcgIT0gYm9keUxheWVyKQogICAgICAgICAgICB7CiAgICAgICAg"
    "ICAgICAgICByb290SW1nLnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgICAgICByb290SW1nLmNvbG9yID0gbmV3IENvbG9yKDFmLCAxZiwgMWYsIDBmKTsK"
    "ICAgICAgICAgICAgICAgIHJvb3RJbWcucmF5Y2FzdFRhcmdldCA9IGZhbHNlOwogICAgICAgICAgICAgICAgcm9vdEltZy5lbmFibGVkID0gZmFsc2U7CiAg"
    "ICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmIChzZWF0QnV0dG9uID09IG51bGwpIHNlYXRCdXR0b24gPSBHZXRDb21wb25lbnQ8QnV0dG9uPigpOwogICAg"
    "ICAgICAgICByZXR1cm4gc2V0OwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyBQcmVmYWIgYXZhdGFyIGJ1dHRvbnMgb2Z0"
    "ZW4ga2VlcCBhIHNvbGlkLWNvbG9yIEltYWdlIHRoYXQgcmVhZHMgYXMgdGhlIG9sZAogICAgICAgIC8vLyAiYm94IiBldmVuIGFmdGVyIG1vZHVsYXIgQm9k"
    "eS9PdXRmaXQvSGVhZCBhcmUgYXBwbGllZCDigJQgaGlkZSB0aG9zZS4KICAgICAgICAvLy8gTmV2ZXIgc3RyaXAgdmljdG9yeS1zdGFyIC8gaG92ZXItcmlt"
    "IGNocm9tZSAoQmluZCBjYW4gcmVmcmVzaCB0d2ljZSkuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICB2b2lkIEhpZGVOb25Nb2R1bGFySW1hZ2Vz"
    "KFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuTGF5ZXJTZXQgbGF5ZXJzKQogICAgICAgIHsKICAgICAgICAgICAgZm9yZWFjaCAodmFyIGltZyBpbiBHZXRDb21w"
    "b25lbnRzSW5DaGlsZHJlbjxJbWFnZT4odHJ1ZSkpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCkgY29udGludWU7CiAg"
    "ICAgICAgICAgICAgICBpZiAoaW1nID09IGxheWVycy5ib2R5IHx8IGltZyA9PSBsYXllcnMub3V0Zml0IHx8IGltZyA9PSBsYXllcnMuaGVhZAogICAgICAg"
    "ICAgICAgICAgICAgIHx8IGltZyA9PSBsYXllcnMucHJvcCB8fCBpbWcgPT0gbW9vZExheWVyKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAg"
    "ICAgIGltZy50eXBlID0gSW1hZ2UuVHlwZS5TaW1wbGU7CiAgICAgICAgICAgICAgICAgICAgaW1nLnByZXNlcnZlQXNwZWN0ID0gdHJ1ZTsKICAgICAgICAg"
    "ICAgICAgICAgICBjb250aW51ZTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIC8vIFZpY3Rvcnkg4piFIGJhZGdlICsgcGV3IGhvdmVyIHJp"
    "bSBtdXN0IHN0YXkgdmlzaWJsZSBhY3Jvc3MgQmluZCByZWZyZXNoZXMuCiAgICAgICAgICAgICAgICBpZiAoSXNQcm90ZWN0ZWRTZWF0Q2hyb21lKGltZykp"
    "CiAgICAgICAgICAgICAgICAgICAgY29udGludWU7CiAgICAgICAgICAgICAgICBpbWcuc3ByaXRlID0gbnVsbDsKICAgICAgICAgICAgICAgIGltZy5lbmFi"
    "bGVkID0gZmFsc2U7CiAgICAgICAgICAgICAgICBpbWcucmF5Y2FzdFRhcmdldCA9IGZhbHNlOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBz"
    "dGF0aWMgYm9vbCBJc1Byb3RlY3RlZFNlYXRDaHJvbWUoSW1hZ2UgaW1nKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGltZyA9PSBudWxsKSByZXR1cm4g"
    "ZmFsc2U7CiAgICAgICAgICAgIFRyYW5zZm9ybSB0ID0gaW1nLnRyYW5zZm9ybTsKICAgICAgICAgICAgd2hpbGUgKHQgIT0gbnVsbCkKICAgICAgICAgICAg"
    "ewogICAgICAgICAgICAgICAgc3RyaW5nIG4gPSB0Lm5hbWU7CiAgICAgICAgICAgICAgICBpZiAobiA9PSBWaWN0b3J5U3RhckJhZGdlLkNoaWxkTmFtZQog"
    "ICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIlN0YXJJY29uIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIlN0YXJCZyIKICAgICAgICAgICAgICAg"
    "ICAgICB8fCBuID09IEZhdm9yaXRlSGVhcnRCYWRnZS5DaGlsZE5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJIZWFydEljb24iCiAgICAgICAg"
    "ICAgICAgICAgICAgfHwgbiA9PSAiUGV3SG92ZXJSaW0iCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiUml2YWxyeUNvdmVyIgogICAgICAgICAgICAg"
    "ICAgICAgIHx8IG4gPT0gIkZyaWVuZENvdmVyIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIlNwcml0ZUxpbmtPdXRsaW5lIikKICAgICAgICAgICAg"
    "ICAgICAgICByZXR1cm4gdHJ1ZTsKICAgICAgICAgICAgICAgIHQgPSB0LnBhcmVudDsKICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1cm4gZmFsc2U7"
    "CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiBzb21lcnNldC1nYW1lcGxheS1vdmVyaGF1bCDigJQgYnJpZWYgcmVkIHBldyBnbGludCB3"
    "aGVuIGEgdGhpZWYgc3RlYWxzLjwvc3VtbWFyeT4KICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiBzZWF0dmlldy1jb21waWxlLXNjb3BlIOKAlCBGbGFzaFRo"
    "aWVmR2xpbnQgbXVzdCBzdGF5IGluc2lkZSBQYXBlckRvbGxTZWF0Vmlldywgbm90IE1vZHVsYXJTcHJpdGVBbmltYXRvci48L3N1bW1hcnk+CiAgICAgICAg"
    "Ly8vIDxzdW1tYXJ5PnRpcDogY2h1cmNoLWFsbGlhbmNlcy1kaWNlIOKAlCBxdWlja2VyIHJlZCB0aGllZiBmbGFzaDsgY2h1cmNoIHBsYXlzIG9uZSByYW5k"
    "b20gdGhpZWYgYXQgYSB0aW1lLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgY29uc3QgZmxvYXQgVGhpZWZHbGludFNlY29uZHMgPSAwLjEwZjsKCiAgICAg"
    "ICAgcHVibGljIHZvaWQgRmxhc2hUaGllZkdsaW50KCkKICAgICAgICB7CiAgICAgICAgICAgIFN0b3BDb3JvdXRpbmUobmFtZW9mKFRoaWVmR2xpbnRSb3V0"
    "aW5lKSk7CiAgICAgICAgICAgIFN0YXJ0Q29yb3V0aW5lKFRoaWVmR2xpbnRSb3V0aW5lKCkpOwogICAgICAgIH0KCiAgICAgICAgU3lzdGVtLkNvbGxlY3Rp"
    "b25zLklFbnVtZXJhdG9yIFRoaWVmR2xpbnRSb3V0aW5lKCkKICAgICAgICB7CiAgICAgICAgICAgIC8vIExheWVyU2V0IGlzIGEgc3RydWN0OyBkbyBub3Qg"
    "Y29tcGFyZSBpdCB0byBudWxsLgogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9kdWxhckxheWVycygpOwogICAgICAgICAgICBJbWFnZSB0YXJn"
    "ZXQgPSBsYXllcnMuYm9keSAhPSBudWxsID8gbGF5ZXJzLmJvZHkgOiBHZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIGlmICh0YXJnZXQgPT0g"
    "bnVsbCkgeWllbGQgYnJlYWs7CiAgICAgICAgICAgIENvbG9yIG9yaWcgPSB0YXJnZXQuY29sb3I7CiAgICAgICAgICAgIHRhcmdldC5jb2xvciA9IG5ldyBD"
    "b2xvcigxZiwgMC4xNWYsIDAuMTJmLCAxZik7CiAgICAgICAgICAgIHlpZWxkIHJldHVybiBuZXcgV2FpdEZvclNlY29uZHNSZWFsdGltZShUaGllZkdsaW50"
    "U2Vjb25kcyk7CiAgICAgICAgICAgIGlmICh0YXJnZXQgIT0gbnVsbCkgdGFyZ2V0LmNvbG9yID0gb3JpZzsKICAgICAgICB9CiAgICB9CgogICAgLy8vIDxz"
    "dW1tYXJ5PgogICAgLy8vIEVtYmVkZGVkIGluIFBhcGVyRG9sbFNlYXRWaWV3LmNzIHNvIEZvcmNlIFN5bmMgYWx3YXlzIGxhbmRzIHRoZSB0eXBlIHdpdGgg"
    "YW4KICAgIC8vLyBBdG9taWNDcml0aWNhbCBVSSBmaWxlLiBOYW1lZCB0aGluIE1vbm9TY3JpcHQgYXQgUGV3U2VhdEhvdmVySGlnaGxpZ2h0LmNzIGJpbmRz"
    "IHNjZW5lL3ByZWZhYiBtX1NjcmlwdC4KICAgIC8vLyB0aXA6IGZpeC1jaHVyY2gtcmVjcnVpdC1pbnNwZWN0IOKAlCBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu"
    "dG91Y2hlZC4KICAgIC8vIHRpcDogZml4LWdhbWVsb29wLWV4Y2VwdGlvbi1jczAyNDYg4oCUIFRpcExhZGRlciBjb21wYW5pb24gKEdhbWVMb29wIENTMDI0"
    "Nik7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LWNodXJjaC1iYWNrZHJvcC1zZWF0cyDigJQgVGlwTGFkZGVyIFBh"
    "cGVyRG9sbFNlYXRWaWV3IGhvc3QgRm9yY2VPdmVyd3JpdGU7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LXRpcGVz"
    "Y2FwZS1zeW5jLXBhaXIg4oCUIFN5bmMrVGlwRXNjYXBlIHBhaXIgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgIC8vLyB0"
    "aXA6IGZpeC10aXBlc2NhcGUtY2hhcmRicGF0aC1jczAxMjgg4oCUIFRpcEVzY2FwZSBDUzAxMjggY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu"
    "dG91Y2hlZC4KICAgIC8vLyB0aXA6IGZpeC1tZW51bGVzcy1jczE1MjUg4oCUIE1lbnVMZXNzIENTMTUyNSBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNp"
    "c3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LWNodXJjaC1taXNzaW5nLXNjcmlwdHMg4oCUIGVtcHR5IHN0dWIgcHJldmlvdXNseSDihpIgInJlZmVy"
    "ZW5jZWQgc2NyaXB0IChVbmtub3duKSBvbiB0aGlzIEJlaGF2aW91ciBpcyBtaXNzaW5nISIuCiAgICAvLy8gSG92ZXIvc2VsZWN0ID0gdGhpbiBnb2xkIG91"
    "dGxpbmUgZnJhbWUgKG5vdCBhbiBvcGFxdWUgZmlsbCkgc28gdGhlIGF2YXRhciBzdGF5cyB2aXNpYmxlLgogICAgLy8vIDwvc3VtbWFyeT4KICAgIFtEaXNh"
    "bGxvd011bHRpcGxlQ29tcG9uZW50XQogICAgcHVibGljIHBhcnRpYWwgY2xhc3MgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IDogTW9ub0JlaGF2aW91ciwgSVBv"
    "aW50ZXJFbnRlckhhbmRsZXIsIElQb2ludGVyRXhpdEhhbmRsZXIsIElQb2ludGVyQ2xpY2tIYW5kbGVyCiAgICB7CiAgICAgICAgY29uc3Qgc3RyaW5nIFJp"
    "bU5hbWUgPSAiUGV3SG92ZXJSaW0iOwogICAgICAgIGNvbnN0IHN0cmluZyBSaXZhbHJ5Q292ZXJOYW1lID0gIlJpdmFscnlDb3ZlciI7CiAgICAgICAgY29u"
    "c3QgaW50IE91dGxpbmVUZXhTaXplID0gMzI7CiAgICAgICAgY29uc3QgaW50IE91dGxpbmVUaGlja25lc3MgPSAzOwogICAgICAgIHN0YXRpYyByZWFkb25s"
    "eSBWZWN0b3IzIEhvdmVyU2NhbGUgPSBuZXcgVmVjdG9yMygxLjA2ZiwgMS4wNmYsIDFmKTsKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgUmltSWRs"
    "ZSA9IG5ldyBDb2xvcigxZiwgMC45MmYsIDAuNDBmLCAwZik7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IENvbG9yIFJpbUhvdmVyID0gbmV3IENvbG9yKDFm"
    "LCAwLjkyZiwgMC4zNWYsIDFmKTsKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgUmltU2VsZWN0ZWQgPSBuZXcgQ29sb3IoMWYsIDAuODJmLCAwLjIw"
    "ZiwgMWYpOwogICAgICAgIC8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIHB1cnBsZSBhbHBoYSBvdXRsaW5lIHRoYXQgZm9sbG93cyB0aGUgYm9k"
    "eSBzcHJpdGUuCiAgICAgICAgLy8gdGlwOiBjaHVyY2gtYWxsaWFuY2VzLWRpY2Ug4oCUIHNhbWUgcHVycGxlIHJpdmFscnkgLyBvcmFuZ2UgZnJpZW5kIHJp"
    "bXMsIHF1aWV0ZXIgYWxwaGEuCiAgICAgICAgc3RhdGljIHJlYWRvbmx5IENvbG9yIFJpdmFscnlDb3ZlckNvbG9yID0gbmV3IENvbG9yKDAuNTVmLCAwLjE2"
    "ZiwgMC43OGYsIDAuNDhmKTsKICAgICAgICAvLyB0aXA6IHNwcml0ZS1odWctaGlnaGxpZ2h0IOKAlCBvcmFuZ2UgYWxwaGEgb3V0bGluZSB0aGF0IGZvbGxv"
    "d3MgdGhlIGJvZHkgc3ByaXRlLgogICAgICAgIC8vIHRpcDogY2xlYW4tb3JhbmdlLWhpZ2hsaWdodCDigJQgY2xlYW5lciBhbWJlci1vcmFuZ2UgZnJpZW5k"
    "IHJpbTsgbGVzcyBuZW9uIHRoYW4gdGhlIHByaW9yIG1hcmsuCiAgICAgICAgc3RhdGljIHJlYWRvbmx5IENvbG9yIEZyaWVuZENvdmVyQ29sb3IgPSBuZXcg"
    "Q29sb3IoMC43OGYsIDAuNTJmLCAwLjI4ZiwgMC40MGYpOwogICAgICAgIGNvbnN0IHN0cmluZyBGcmllbmRDb3Zlck5hbWUgPSAiRnJpZW5kQ292ZXIiOwog"
    "ICAgICAgIGNvbnN0IHN0cmluZyBTcHJpdGVMaW5rT3V0bGluZU5hbWUgPSAiU3ByaXRlTGlua091dGxpbmUiOwogICAgICAgIGNvbnN0IGludCBBbHBoYU91"
    "dGxpbmVSYWRpdXMgPSAxOwogICAgICAgIGNvbnN0IGZsb2F0IEFscGhhT3BhcXVlID0gMC4xMmY7CgogICAgICAgIHN0YXRpYyBTcHJpdGUgc19vdXRsaW5l"
    "U3ByaXRlOwogICAgICAgIHN0YXRpYyByZWFkb25seSBEaWN0aW9uYXJ5PHN0cmluZywgU3ByaXRlPiBzX2FscGhhT3V0bGluZXMgPSBuZXcgRGljdGlvbmFy"
    "eTxzdHJpbmcsIFNwcml0ZT4oKTsKCiAgICAgICAgSW1hZ2UgcmltOwogICAgICAgIEltYWdlIHJpdmFscnlDb3ZlcjsKICAgICAgICBJbWFnZSBmcmllbmRD"
    "b3ZlcjsKICAgICAgICBpbnQgbGFzdExpbmtTb3VyY2VIYXNoOwogICAgICAgIFZlY3RvcjMgYmFzZVNjYWxlID0gVmVjdG9yMy5vbmU7CiAgICAgICAgYm9v"
    "bCBob3ZlcmluZzsKICAgICAgICBib29sIG1lbnVMb2NrZWQ7CiAgICAgICAgYm9vbCBrZXlib2FyZEZvY3VzZWQ7CiAgICAgICAgYm9vbCBvY2N1cGllZCA9"
    "IHRydWU7CiAgICAgICAgYm9vbCByaXZhbHJ5Q292ZXJlZDsKICAgICAgICBib29sIGZyaWVuZENvdmVyZWQ7CiAgICAgICAgUmVjcnVpdEluc3RhbmNlIGJv"
    "dW5kUmVjcnVpdDsKICAgICAgICBBY3Rpb24gb25Ib3ZlckluZm87CiAgICAgICAgQWN0aW9uIG9uUmlnaHRDbGljazsKCiAgICAgICAgcHVibGljIHN0YXRp"
    "YyBQZXdTZWF0SG92ZXJIaWdobGlnaHQgRW5zdXJlKAogICAgICAgICAgICBHYW1lT2JqZWN0IGdvLAogICAgICAgICAgICBib29sIGlzT2NjdXBpZWQsCiAg"
    "ICAgICAgICAgIEFjdGlvbiBvbkhvdmVySW5mbyA9IG51bGwsCiAgICAgICAgICAgIEFjdGlvbiBvblJpZ2h0Q2xpY2sgPSBudWxsKQogICAgICAgIHsKICAg"
    "ICAgICAgICAgaWYgKGdvID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICB2YXIgaCA9IGdvLkdldENvbXBvbmVudDxQZXdTZWF0SG92ZXJIaWdo"
    "bGlnaHQ+KCk7CiAgICAgICAgICAgIGlmIChoID09IG51bGwpIGggPSBnby5BZGRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpOwogICAgICAg"
    "ICAgICBoLkNvbmZpZ3VyZShpc09jY3VwaWVkLCBvbkhvdmVySW5mbywgb25SaWdodENsaWNrKTsKICAgICAgICAgICAgcmV0dXJuIGg7CiAgICAgICAgfQoK"
    "ICAgICAgICBwdWJsaWMgdm9pZCBDb25maWd1cmUoYm9vbCBpc09jY3VwaWVkLCBBY3Rpb24gb25Ib3ZlckluZm8gPSBudWxsLCBBY3Rpb24gb25SaWdodENs"
    "aWNrID0gbnVsbCkKICAgICAgICB7CiAgICAgICAgICAgIG9jY3VwaWVkID0gaXNPY2N1cGllZDsKICAgICAgICAgICAgdGhpcy5vbkhvdmVySW5mbyA9IG9u"
    "SG92ZXJJbmZvOwogICAgICAgICAgICB0aGlzLm9uUmlnaHRDbGljayA9IG9uUmlnaHRDbGljazsKICAgICAgICAgICAgaWYgKCFob3ZlcmluZyAmJiAhbWVu"
    "dUxvY2tlZCAmJiAha2V5Ym9hcmRGb2N1c2VkKSBiYXNlU2NhbGUgPSB0cmFuc2Zvcm0ubG9jYWxTY2FsZTsKICAgICAgICAgICAgRW5zdXJlUmltKCk7CiAg"
    "ICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgICAgIGlmICghb2NjdXBpZWQpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGhvdmVyaW5n"
    "ID0gZmFsc2U7CiAgICAgICAgICAgICAgICBtZW51TG9ja2VkID0gZmFsc2U7CiAgICAgICAgICAgICAgICBrZXlib2FyZEZvY3VzZWQgPSBmYWxzZTsKICAg"
    "ICAgICAgICAgICAgIHJpdmFscnlDb3ZlcmVkID0gZmFsc2U7CiAgICAgICAgICAgICAgICBmcmllbmRDb3ZlcmVkID0gZmFsc2U7CiAgICAgICAgICAgICAg"
    "ICBib3VuZFJlY3J1aXQgPSBudWxsOwogICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBiYXNlU2NhbGU7CiAgICAgICAgICAgICAgICBB"
    "cHBseVJpdmFscnlDb3ZlcigpOwogICAgICAgICAgICAgICAgQXBwbHlGcmllbmRDb3ZlcigpOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICAv"
    "Ly8gPHN1bW1hcnk+dGlwOiByaXZhbHJ5LWhpZ2hsaWdodCDigJQgY2h1cmNoL3dhcmJhbmQgdmlld3MgcmVtZW1iZXIgd2hvIHRoaXMgY2hyb21lIGJlbG9u"
    "Z3MgdG8uPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEJpbmRSZWNydWl0KFJlY3J1aXRJbnN0YW5jZSByZWNydWl0KQogICAgICAgIHsKICAgICAg"
    "ICAgICAgYm91bmRSZWNydWl0ID0gcmVjcnVpdDsKICAgICAgICAgICAgUmVmcmVzaExpbmtIaWdobGlnaHQoKTsKICAgICAgICB9CgogICAgICAgIHB1Ymxp"
    "YyBSZWNydWl0SW5zdGFuY2UgQm91bmRSZWNydWl0ID0+IGJvdW5kUmVjcnVpdDsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyB0aXA6IHNw"
    "cml0ZS1odWctaGlnaGxpZ2h0IOKAlCBwdXJwbGUgYWxwaGEgb3V0bGluZSB0aGF0IGh1Z3MgdGhlIGJvZHkgc3ByaXRlIHdoaWxlCiAgICAgICAgLy8vIHRo"
    "aXMgdW5pdCBpcyBhIGxpdmUgcml2YWwgb2YgdGhlIHNlbGVjdGVkIGNodXJjaCBvciB3YXJiYW5kIHVuaXQuIE5vIHBldy1yZWN0YW5nbGUgYm94LgogICAg"
    "ICAgIC8vLyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFNldFJpdmFs"
    "cnlDb3Zlcihib29sIGNvdmVyZWQpCiAgICAgICAgewogICAgICAgICAgICByaXZhbHJ5Q292ZXJlZCA9IGNvdmVyZWQgJiYgb2NjdXBpZWQ7CiAgICAgICAg"
    "ICAgIGlmIChyaXZhbHJ5Q292ZXJlZCkgZnJpZW5kQ292ZXJlZCA9IGZhbHNlOwogICAgICAgICAgICBBcHBseVJpdmFscnlDb3ZlcigpOwogICAgICAgICAg"
    "ICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgYm9vbCBJc1JpdmFscnlDb3ZlcmVkID0+IHJpdmFscnlDb3ZlcmVkOwoK"
    "ICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIHRpcDogbmVnb3RpYXRlLWJyaWJlIC8gc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIG9yYW5nZSBh"
    "bHBoYSBvdXRsaW5lIHRoYXQgaHVncyB0aGUgYm9keSBzcHJpdGUuCiAgICAgICAgLy8vIHRpcDogY2xlYW4tb3JhbmdlLWhpZ2hsaWdodCDigJQgcXVpZXRl"
    "ciBjbGVhbmVyIG9yYW5nZSByaW0gYXJvdW5kIHRoZSBzcHJpdGUsIG5vdCBhIGZpbGxlZCBib3guCiAgICAgICAgLy8vIFJpdmFsIHB1cnBsZSB3aW5zIGlm"
    "IGJvdGggd291bGQgYXBwbHkuIE5vIHBldy1yZWN0YW5nbGUgYm94LgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0RnJp"
    "ZW5kQ292ZXIoYm9vbCBjb3ZlcmVkKQogICAgICAgIHsKICAgICAgICAgICAgZnJpZW5kQ292ZXJlZCA9IGNvdmVyZWQgJiYgb2NjdXBpZWQgJiYgIXJpdmFs"
    "cnlDb3ZlcmVkOwogICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgYm9vbCBJc0ZyaWVuZENvdmVyZWQg"
    "PT4gZnJpZW5kQ292ZXJlZDsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PlJlYnVpbGQgcml2YWxyeS9mcmllbmQgYXJ0IGFmdGVyIHRoZSBib2R5IG9yIGZhY2Ug"
    "c3ByaXRlIGNoYW5nZXMuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFJlZnJlc2hMaW5rSGlnaGxpZ2h0KCkKICAgICAgICB7CiAgICAgICAgICAg"
    "IGxhc3RMaW5rU291cmNlSGFzaCA9IDA7CiAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsK"
    "ICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT5LZWVwIHBldy9hdmF0YXIgaGlnaGxpZ2h0IHdoaWxlIHRoZSBMTUIgdW5pdCBzdGF0cyBtZW51IGlz"
    "IG9wZW4uPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFNldE1lbnVMb2NrZWQoYm9vbCBsb2NrZWQpCiAgICAgICAgewogICAgICAgICAgICBtZW51"
    "TG9ja2VkID0gbG9ja2VkICYmIG9jY3VwaWVkOwogICAgICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIGJvb2wgSXNN"
    "ZW51TG9ja2VkID0+IG1lbnVMb2NrZWQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gdGlwOiBrZXlib2FyZC1zZWxlY3RvciDigJQgV0FT"
    "RC9hcnJvd3MgbW92ZSBwZXcgZm9jdXMgKG1vdXNlIGhvdmVyIHN0aWxsIHdvcmtzKS4KICAgICAgICAvLy8gU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNo"
    "ZWQuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBTZXRLZXlib2FyZEZvY3VzZWQoYm9vbCBmb2N1c2VkKQogICAgICAgIHsK"
    "ICAgICAgICAgICAga2V5Ym9hcmRGb2N1c2VkID0gZm9jdXNlZCAmJiBvY2N1cGllZDsKICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAgICAgICB9Cgog"
    "ICAgICAgIHB1YmxpYyBib29sIElzS2V5Ym9hcmRGb2N1c2VkID0+IGtleWJvYXJkRm9jdXNlZDsKCiAgICAgICAgcHVibGljIGJvb2wgSXNIb3ZlcmluZyA9"
    "PiBob3ZlcmluZzsKCiAgICAgICAgYm9vbCBDYW5SZW9yZGVyU2VhdFNpYmxpbmdzKCkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghaXNBY3RpdmVBbmRF"
    "bmFibGVkKSByZXR1cm4gZmFsc2U7CiAgICAgICAgICAgIGlmICghZ2FtZU9iamVjdC5hY3RpdmVJbkhpZXJhcmNoeSkgcmV0dXJuIGZhbHNlOwogICAgICAg"
    "ICAgICBUcmFuc2Zvcm0gcCA9IHRyYW5zZm9ybS5wYXJlbnQ7CiAgICAgICAgICAgIGlmIChwICE9IG51bGwgJiYgIXAuZ2FtZU9iamVjdC5hY3RpdmVJbkhp"
    "ZXJhcmNoeSkgcmV0dXJuIGZhbHNlOwogICAgICAgICAgICByZXR1cm4gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIHZvaWQgRW5zdXJlUmltKCkKICAgICAg"
    "ICB7CiAgICAgICAgICAgIGlmIChyaW0gPT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGV4aXN0aW5nID0gdHJhbnNmb3JtLkZp"
    "bmQoUmltTmFtZSk7CiAgICAgICAgICAgICAgICBpZiAoZXhpc3RpbmcgIT0gbnVsbCkKICAgICAgICAgICAgICAgICAgICByaW0gPSBleGlzdGluZy5HZXRD"
    "b21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgaWYgKHJpbSA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAg"
    "ICB2YXIgZ28gPSBuZXcgR2FtZU9iamVjdChSaW1OYW1lLCB0eXBlb2YoUmVjdFRyYW5zZm9ybSksIHR5cGVvZihJbWFnZSkpOwogICAgICAgICAgICAgICAg"
    "Z28udHJhbnNmb3JtLlNldFBhcmVudCh0cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAgICAgICAgICAgIC8vIEJlaGluZCBib2R5IGFydDogYm9yZGVyIHNpdHMg"
    "aW4gdGhlIDZweCBoYWxvIG91dHNpZGUgdGhlIHNwcml0ZSByZWN0LgogICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLlNldEFzRmlyc3RTaWJsaW5nKCk7"
    "CiAgICAgICAgICAgICAgICB2YXIgcnQgPSBnby5HZXRDb21wb25lbnQ8UmVjdFRyYW5zZm9ybT4oKTsKICAgICAgICAgICAgICAgIHJ0LmFuY2hvck1pbiA9"
    "IFZlY3RvcjIuemVybzsKICAgICAgICAgICAgICAgIHJ0LmFuY2hvck1heCA9IFZlY3RvcjIub25lOwogICAgICAgICAgICAgICAgcnQub2Zmc2V0TWluID0g"
    "bmV3IFZlY3RvcjIoLTZmLCAtNmYpOwogICAgICAgICAgICAgICAgcnQub2Zmc2V0TWF4ID0gbmV3IFZlY3RvcjIoNmYsIDZmKTsKICAgICAgICAgICAgICAg"
    "IHJpbSA9IGdvLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgLy8gVXBncmFkZSBsZWdhY3kgc29saWQtZmlsbCBy"
    "aW1zIOKGkiBzbGljZWQgb3V0bGluZSAodHJhbnNwYXJlbnQgY2VudGVyKS4KICAgICAgICAgICAgQXBwbHlPdXRsaW5lU3R5bGUocmltKTsKICAgICAgICAg"
    "ICAgcmltLmVuYWJsZWQgPSBvY2N1cGllZDsKICAgICAgICAgICAgcmltLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKHJpbS5jb2xv"
    "ci5hID4gMC4wMWYgJiYgIWhvdmVyaW5nICYmICFtZW51TG9ja2VkICYmICFrZXlib2FyZEZvY3VzZWQpCiAgICAgICAgICAgICAgICByaW0uY29sb3IgPSBS"
    "aW1JZGxlOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHZvaWQgQXBwbHlPdXRsaW5lU3R5bGUoSW1hZ2UgaW1nKQogICAgICAgIHsKICAgICAgICAgICAg"
    "aWYgKGltZyA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGltZy5zcHJpdGUgPSBHZXRPdXRsaW5lU3ByaXRlKCk7CiAgICAgICAgICAgIGltZy50eXBl"
    "ID0gSW1hZ2UuVHlwZS5TbGljZWQ7CiAgICAgICAgICAgIGltZy5wcmVzZXJ2ZUFzcGVjdCA9IGZhbHNlOwogICAgICAgICAgICBpbWcuZmlsbENlbnRlciA9"
    "IGZhbHNlOyAvLyBiZWx0LWFuZC1zdXNwZW5kZXJzOiBuZXZlciBwYWludCBvcGFxdWUgY2VudGVyCiAgICAgICAgICAgIGltZy5waXhlbHNQZXJVbml0TXVs"
    "dGlwbGllciA9IDFmOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PlJ1bnRpbWUgOS1zbGljZSB3aGl0ZSBib3JkZXI7IHRpbnRlZCB2aWEgSW1h"
    "Z2UuY29sb3IuIENlbnRlciBzdGF5cyBjbGVhci48L3N1bW1hcnk+CiAgICAgICAgc3RhdGljIFNwcml0ZSBHZXRPdXRsaW5lU3ByaXRlKCkKICAgICAgICB7"
    "CiAgICAgICAgICAgIGlmIChzX291dGxpbmVTcHJpdGUgIT0gbnVsbCkgcmV0dXJuIHNfb3V0bGluZVNwcml0ZTsKCiAgICAgICAgICAgIHZhciB0ZXggPSBu"
    "ZXcgVGV4dHVyZTJEKE91dGxpbmVUZXhTaXplLCBPdXRsaW5lVGV4U2l6ZSwgVGV4dHVyZUZvcm1hdC5SR0JBMzIsIGZhbHNlKQogICAgICAgICAgICB7CiAg"
    "ICAgICAgICAgICAgICBuYW1lID0gIlBld0hvdmVyT3V0bGluZVRleCIsCiAgICAgICAgICAgICAgICBmaWx0ZXJNb2RlID0gRmlsdGVyTW9kZS5CaWxpbmVh"
    "ciwKICAgICAgICAgICAgICAgIHdyYXBNb2RlID0gVGV4dHVyZVdyYXBNb2RlLkNsYW1wLAogICAgICAgICAgICAgICAgaGlkZUZsYWdzID0gSGlkZUZsYWdz"
    "LkhpZGVBbmREb250U2F2ZQogICAgICAgICAgICB9OwoKICAgICAgICAgICAgdmFyIGNsZWFyID0gbmV3IENvbG9yKDFmLCAxZiwgMWYsIDBmKTsKICAgICAg"
    "ICAgICAgdmFyIHNvbGlkID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIGludCB0ID0gT3V0bGluZVRoaWNrbmVzczsKICAgICAgICAgICAgZm9yIChpbnQg"
    "eSA9IDA7IHkgPCBPdXRsaW5lVGV4U2l6ZTsgeSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBmb3IgKGludCB4ID0gMDsgeCA8IE91dGxpbmVU"
    "ZXhTaXplOyB4KyspCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgYm9vbCBlZGdlID0geCA8IHQgfHwgeSA8IHQgfHwgeCA+PSBPdXRs"
    "aW5lVGV4U2l6ZSAtIHQgfHwgeSA+PSBPdXRsaW5lVGV4U2l6ZSAtIHQ7CiAgICAgICAgICAgICAgICAgICAgdGV4LlNldFBpeGVsKHgsIHksIGVkZ2UgPyBz"
    "b2xpZCA6IGNsZWFyKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgfQogICAgICAgICAgICB0ZXguQXBwbHkoZmFsc2UsIGZhbHNlKTsgLy8ga2Vl"
    "cCByZWFkYWJsZSBmb3IgU3ByaXRlLkNyZWF0ZQoKICAgICAgICAgICAgLy8gYm9yZGVyID0gTC9CL1IvVCBpbiBwaXhlbHMgZm9yIEltYWdlLlR5cGUuU2xp"
    "Y2VkCiAgICAgICAgICAgIHNfb3V0bGluZVNwcml0ZSA9IFNwcml0ZS5DcmVhdGUoCiAgICAgICAgICAgICAgICB0ZXgsCiAgICAgICAgICAgICAgICBuZXcg"
    "UmVjdCgwZiwgMGYsIE91dGxpbmVUZXhTaXplLCBPdXRsaW5lVGV4U2l6ZSksCiAgICAgICAgICAgICAgICBuZXcgVmVjdG9yMigwLjVmLCAwLjVmKSwKICAg"
    "ICAgICAgICAgICAgIDEwMGYsCiAgICAgICAgICAgICAgICAwLAogICAgICAgICAgICAgICAgU3ByaXRlTWVzaFR5cGUuRnVsbFJlY3QsCiAgICAgICAgICAg"
    "ICAgICBuZXcgVmVjdG9yNCh0LCB0LCB0LCB0KSk7CiAgICAgICAgICAgIHNfb3V0bGluZVNwcml0ZS5uYW1lID0gIlBld0hvdmVyT3V0bGluZSI7CiAgICAg"
    "ICAgICAgIHJldHVybiBzX291dGxpbmVTcHJpdGU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBPblBvaW50ZXJFbnRlcihQb2ludGVyRXZlbnRE"
    "YXRhIGV2ZW50RGF0YSkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghb2NjdXBpZWQpIHJldHVybjsKICAgICAgICAgICAgaG92ZXJpbmcgPSB0cnVlOwog"
    "ICAgICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgICAgICAvLyBCb3R0b20gZGlhbG9ndWUgb25seSDigJQgbmV2ZXIgb3BlbnMgc2VsZWN0aW9uIG1l"
    "bnUgLyBuZXZlciBsb2NrcyBoaXJlIHNlbGVjdC4KICAgICAgICAgICAgb25Ib3ZlckluZm8/Lkludm9rZSgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGlj"
    "IHZvaWQgT25Qb2ludGVyRXhpdChQb2ludGVyRXZlbnREYXRhIGV2ZW50RGF0YSkKICAgICAgICB7CiAgICAgICAgICAgIGhvdmVyaW5nID0gZmFsc2U7CiAg"
    "ICAgICAgICAgIC8vIE1lbnUgbG9jayBrZWVwcyByaW0vc2NhbGUgd2hpbGUgc3RhdHMgcGFuZWwgaXMgb3BlbiAoTE1CIHNlbGVjdCkuCiAgICAgICAgICAg"
    "IEFwcGx5VmlzdWFsKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBPblBvaW50ZXJDbGljayhQb2ludGVyRXZlbnREYXRhIGV2ZW50RGF0YSkK"
    "ICAgICAgICB7CiAgICAgICAgICAgIGlmICghb2NjdXBpZWQpIHJldHVybjsKICAgICAgICAgICAgaWYgKGV2ZW50RGF0YSAhPSBudWxsICYmIGV2ZW50RGF0"
    "YS5idXR0b24gPT0gUG9pbnRlckV2ZW50RGF0YS5JbnB1dEJ1dHRvbi5SaWdodCkKICAgICAgICAgICAgICAgIG9uUmlnaHRDbGljaz8uSW52b2tlKCk7CiAg"
    "ICAgICAgfQoKICAgICAgICB2b2lkIE9uRGlzYWJsZSgpCiAgICAgICAgewogICAgICAgICAgICBob3ZlcmluZyA9IGZhbHNlOwogICAgICAgICAgICAvLyBL"
    "ZWVwIG1lbnVMb2NrZWQgc28gcmUtZW5hYmxlIGFmdGVyIGJyaWVmIGRpc2FibGUgc3RpbGwgc2hvd3Mgc2VsZWN0aW9uLgogICAgICAgICAgICAvLyBTa2lw"
    "IEFwcGx5VmlzdWFsIHNpYmxpbmcgY2hhbmdlcyDigJQgUml2YWxyeUNvdmVyIC8gUGV3SG92ZXJSaW0gU2V0QXNMYXN0U2libGluZwogICAgICAgICAgICAv"
    "LyB0aHJvd3Mgd2hpbGUgdGhlIHNlYXQgKG9yIHBhcmVudCkgaXMgZGVhY3RpdmF0aW5nIG9uIHF1aXQuCiAgICAgICAgICAgIGlmICghQ2FuUmVvcmRlclNl"
    "YXRTaWJsaW5ncygpKQogICAgICAgICAgICAgICAgcmV0dXJuOwogICAgICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBB"
    "cHBseVZpc3VhbCgpCiAgICAgICAgewogICAgICAgICAgICBFbnN1cmVSaW0oKTsKICAgICAgICAgICAgYm9vbCBsaXQgPSBvY2N1cGllZCAmJiAoaG92ZXJp"
    "bmcgfHwgbWVudUxvY2tlZCB8fCBrZXlib2FyZEZvY3VzZWQpOwogICAgICAgICAgICBpZiAocmltICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAg"
    "ICAgICAgIHJpbS5lbmFibGVkID0gb2NjdXBpZWQ7CiAgICAgICAgICAgICAgICBpZiAoIWxpdCkgcmltLmNvbG9yID0gUmltSWRsZTsKICAgICAgICAgICAg"
    "ICAgIGVsc2UgcmltLmNvbG9yID0gbWVudUxvY2tlZCA/IFJpbVNlbGVjdGVkIDogUmltSG92ZXI7CiAgICAgICAgICAgICAgICBpZiAoYm91bmRSZWNydWl0"
    "ICE9IG51bGwgJiYgRHJhZnRDYXBSZXdhcmRzLklzQm91bnR5U2VhdChib3VuZFJlY3J1aXQpKQogICAgICAgICAgICAgICAgICAgIHJpbS5jb2xvciA9IG5l"
    "dyBDb2xvcigxZiwgMC44MmYsIDAuMThmLCAwLjk1Zik7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBsaXQgPyBI"
    "b3ZlclNjYWxlIDogYmFzZVNjYWxlOwogICAgICAgICAgICBBcHBseVJpdmFscnlDb3ZlcigpOwogICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAg"
    "ICAgICAgfQoKICAgICAgICB2b2lkIEhpZGVMZWdhY3lTZWF0Qm94ZXMoKQogICAgICAgIHsKICAgICAgICAgICAgSGlkZU5hbWVkQ292ZXIoUml2YWxyeUNv"
    "dmVyTmFtZSwgcmVmIHJpdmFscnlDb3Zlcik7CiAgICAgICAgICAgIEhpZGVOYW1lZENvdmVyKEZyaWVuZENvdmVyTmFtZSwgcmVmIGZyaWVuZENvdmVyKTsK"
    "ICAgICAgICB9CgogICAgICAgIHZvaWQgSGlkZU5hbWVkQ292ZXIoc3RyaW5nIGNoaWxkTmFtZSwgcmVmIEltYWdlIGNvdmVyKQogICAgICAgIHsKICAgICAg"
    "ICAgICAgaWYgKGNvdmVyID09IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBleGlzdGluZyA9IHRyYW5zZm9ybS5GaW5kKGNoaWxk"
    "TmFtZSk7CiAgICAgICAgICAgICAgICBpZiAoZXhpc3RpbmcgIT0gbnVsbCkgY292ZXIgPSBleGlzdGluZy5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAg"
    "ICAgICAgIH0KICAgICAgICAgICAgaWYgKGNvdmVyID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgY292ZXIuZW5hYmxlZCA9IGZhbHNlOwogICAgICAg"
    "ICAgICBjb3Zlci5nYW1lT2JqZWN0LlNldEFjdGl2ZShmYWxzZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIEFwcGx5Uml2YWxyeUNvdmVyKCkKICAgICAg"
    "ICB7CiAgICAgICAgICAgIEhpZGVMZWdhY3lTZWF0Qm94ZXMoKTsKICAgICAgICAgICAgQXBwbHlTcHJpdGVIdWdIaWdobGlnaHQoKTsKICAgICAgICB9Cgog"
    "ICAgICAgIHZvaWQgQXBwbHlGcmllbmRDb3ZlcigpCiAgICAgICAgewogICAgICAgICAgICBIaWRlTGVnYWN5U2VhdEJveGVzKCk7CiAgICAgICAgICAgIEFw"
    "cGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIExhdGVVcGRhdGUoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFv"
    "Y2N1cGllZCB8fCAoIXJpdmFscnlDb3ZlcmVkICYmICFmcmllbmRDb3ZlcmVkKSkgcmV0dXJuOwogICAgICAgICAgICBpbnQgaGFzaCA9IENvbXB1dGVMaW5r"
    "U291cmNlSGFzaCgpOwogICAgICAgICAgICBpZiAoaGFzaCAhPSBsYXN0TGlua1NvdXJjZUhhc2gpCiAgICAgICAgICAgICAgICBBcHBseVNwcml0ZUh1Z0hp"
    "Z2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyB0aXA6IHNwcml0ZS1odWctaGlnaGxpZ2h0IOKAlCBwYWlu"
    "dCBwdXJwbGUvb3JhbmdlIGZyb20gYm9keSAoYW5kIHZpc2libGUgbGF5ZXIpIGFscGhhLgogICAgICAgIC8vLyBNaXNzaW5nIHNwcml0ZSBmYWxscyBiYWNr"
    "IHRvIGEgdGlnaHQgb3V0bGluZSBvZiB0aGUgZHJhd24gYm9keSByZWN0LgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgdm9pZCBBcHBseVNwcml0"
    "ZUh1Z0hpZ2hsaWdodCgpCiAgICAgICAgewogICAgICAgICAgICBIaWRlTGVnYWN5U2VhdEJveGVzKCk7CiAgICAgICAgICAgIGJvb2wgc2hvd1JpdmFsID0g"
    "b2NjdXBpZWQgJiYgcml2YWxyeUNvdmVyZWQ7CiAgICAgICAgICAgIGJvb2wgc2hvd0ZyaWVuZCA9IG9jY3VwaWVkICYmIGZyaWVuZENvdmVyZWQgJiYgIXJp"
    "dmFscnlDb3ZlcmVkOwogICAgICAgICAgICBDb2xvciBjb2xvciA9IHNob3dSaXZhbCA/IFJpdmFscnlDb3ZlckNvbG9yIDogRnJpZW5kQ292ZXJDb2xvcjsK"
    "ICAgICAgICAgICAgdmFyIHNvdXJjZXMgPSBDb2xsZWN0VmlzaWJsZUJvZHlJbWFnZXMoKTsKICAgICAgICAgICAgdmFyIHVzZWQgPSBuZXcgSGFzaFNldDxJ"
    "bWFnZT4oKTsKCiAgICAgICAgICAgIGlmIChzaG93Uml2YWwgfHwgc2hvd0ZyaWVuZCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZm9yIChpbnQg"
    "aSA9IDA7IGkgPCBzb3VyY2VzLkNvdW50OyBpKyspCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgSW1hZ2Ugc3JjID0gc291cmNlc1tp"
    "XTsKICAgICAgICAgICAgICAgICAgICBpZiAoc3JjID09IG51bGwpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgIEltYWdlIG91dGxpbmUgPSBFbnN1"
    "cmVTcHJpdGVMaW5rT3V0bGluZShzcmMpOwogICAgICAgICAgICAgICAgICAgIGlmIChvdXRsaW5lID09IG51bGwpIGNvbnRpbnVlOwogICAgICAgICAgICAg"
    "ICAgICAgIHVzZWQuQWRkKG91dGxpbmUpOwogICAgICAgICAgICAgICAgICAgIFBhaW50U3ByaXRlSHVnKHNyYywgb3V0bGluZSwgY29sb3IpOwogICAgICAg"
    "ICAgICAgICAgfQogICAgICAgICAgICB9CgogICAgICAgICAgICBIaWRlVW51c2VkU3ByaXRlTGlua091dGxpbmVzKHVzZWQpOwogICAgICAgICAgICBsYXN0"
    "TGlua1NvdXJjZUhhc2ggPSBDb21wdXRlTGlua1NvdXJjZUhhc2goKTsKICAgICAgICAgICAgaWYgKENhblJlb3JkZXJTZWF0U2libGluZ3MoKSkKICAgICAg"
    "ICAgICAgewogICAgICAgICAgICAgICAgdmFyIHJpbVRmID0gdHJhbnNmb3JtLkZpbmQoUmltTmFtZSk7CiAgICAgICAgICAgICAgICBpZiAocmltVGYgIT0g"
    "bnVsbCkgcmltVGYuU2V0QXNMYXN0U2libGluZygpOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBMaXN0PEltYWdlPiBDb2xsZWN0VmlzaWJs"
    "ZUJvZHlJbWFnZXMoKQogICAgICAgIHsKICAgICAgICAgICAgdmFyIGxpc3QgPSBuZXcgTGlzdDxJbWFnZT4oNCk7CiAgICAgICAgICAgIHZhciBzZWF0ID0g"
    "R2V0Q29tcG9uZW50PFBhcGVyRG9sbFNlYXRWaWV3PigpOwogICAgICAgICAgICBpZiAoc2VhdCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAg"
    "ICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQuYm9keUxheWVyKTsKICAgICAgICAgICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwg"
    "c2VhdC5vdXRmaXRMYXllcik7CiAgICAgICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQuaGVhZExheWVyKTsKICAgICAgICAgICAg"
    "ICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5wcm9wTGF5ZXIpOwogICAgICAgICAgICAgICAgQWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBz"
    "ZWF0Lm1vb2RMYXllcik7CiAgICAgICAgICAgICAgICAvLyBNaXNzaW5nIHNwcml0ZSBzdGlsbCBodWdzIHRoZSBib2R5IGxheWVyIHJlY3QsIG5ldmVyIHRo"
    "ZSBwZXcgcm9vdC4KICAgICAgICAgICAgICAgIGlmIChsaXN0LkNvdW50ID09IDAgJiYgc2VhdC5ib2R5TGF5ZXIgIT0gbnVsbCAmJiAhSXNMaW5rQ2hyb21l"
    "SW1hZ2Uoc2VhdC5ib2R5TGF5ZXIpKQogICAgICAgICAgICAgICAgICAgIGxpc3QuQWRkKHNlYXQuYm9keUxheWVyKTsKICAgICAgICAgICAgICAgIHJldHVy"
    "biBsaXN0OwogICAgICAgICAgICB9CgogICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIEdldENvbXBvbmVudDxJbWFnZT4oKSk7CiAgICAg"
    "ICAgICAgIHZhciBjaGlsZHJlbiA9IEdldENvbXBvbmVudHNJbkNoaWxkcmVuPEltYWdlPih0cnVlKTsKICAgICAgICAgICAgaWYgKGNoaWxkcmVuICE9IG51"
    "bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgY2hpbGRyZW4uTGVuZ3RoOyBpKyspCiAgICAgICAgICAgICAg"
    "ICAgICAgQWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBjaGlsZHJlbltpXSk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgaWYgKGxpc3QuQ291bnQgPT0g"
    "MCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGhvc3QgPSBHZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgICAgICBpZiAoaG9z"
    "dCAhPSBudWxsICYmICFJc0xpbmtDaHJvbWVJbWFnZShob3N0KSkKICAgICAgICAgICAgICAgICAgICBsaXN0LkFkZChob3N0KTsKICAgICAgICAgICAgfQog"
    "ICAgICAgICAgICByZXR1cm4gbGlzdDsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyB2b2lkIEFkZFZpc2libGVCb2R5SW1hZ2UoTGlzdDxJbWFnZT4gbGlz"
    "dCwgSW1hZ2UgaW1nKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGltZyA9PSBudWxsIHx8ICFpbWcuZW5hYmxlZCB8fCBpbWcuc3ByaXRlID09IG51bGwp"
    "IHJldHVybjsKICAgICAgICAgICAgaWYgKElzTGlua0Nocm9tZUltYWdlKGltZykpIHJldHVybjsKICAgICAgICAgICAgaWYgKGxpc3QuQ29udGFpbnMoaW1n"
    "KSkgcmV0dXJuOwogICAgICAgICAgICBsaXN0LkFkZChpbWcpOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIGJvb2wgSXNMaW5rQ2hyb21lSW1hZ2UoSW1h"
    "Z2UgaW1nKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGltZyA9PSBudWxsKSByZXR1cm4gdHJ1ZTsKICAgICAgICAgICAgVHJhbnNmb3JtIHQgPSBpbWcu"
    "dHJhbnNmb3JtOwogICAgICAgICAgICB3aGlsZSAodCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBzdHJpbmcgbiA9IHQubmFtZTsK"
    "ICAgICAgICAgICAgICAgIGlmIChuID09IFJpbU5hbWUgfHwgbiA9PSBSaXZhbHJ5Q292ZXJOYW1lIHx8IG4gPT0gRnJpZW5kQ292ZXJOYW1lCiAgICAgICAg"
    "ICAgICAgICAgICAgfHwgbiA9PSBTcHJpdGVMaW5rT3V0bGluZU5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09IFZpY3RvcnlTdGFyQmFkZ2UuQ2hp"
    "bGROYW1lIHx8IG4gPT0gIlN0YXJJY29uIiB8fCBuID09ICJTdGFyQmciCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSBGYXZvcml0ZUhlYXJ0QmFkZ2Uu"
    "Q2hpbGROYW1lIHx8IG4gPT0gIkhlYXJ0SWNvbiIpCiAgICAgICAgICAgICAgICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAgICAgICAgICB0ID0gdC5wYXJl"
    "bnQ7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcmV0dXJuIGZhbHNlOwogICAgICAgIH0KCiAgICAgICAgSW1hZ2UgRW5zdXJlU3ByaXRlTGlua091dGxp"
    "bmUoSW1hZ2Ugc3JjKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNyYyA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgVHJhbnNmb3JtIGV4"
    "aXN0aW5nID0gc3JjLnRyYW5zZm9ybS5GaW5kKFNwcml0ZUxpbmtPdXRsaW5lTmFtZSk7CiAgICAgICAgICAgIEltYWdlIG91dGxpbmUgPSBleGlzdGluZyAh"
    "PSBudWxsID8gZXhpc3RpbmcuR2V0Q29tcG9uZW50PEltYWdlPigpIDogbnVsbDsKICAgICAgICAgICAgaWYgKG91dGxpbmUgPT0gbnVsbCkKICAgICAgICAg"
    "ICAgewogICAgICAgICAgICAgICAgdmFyIGdvID0gbmV3IEdhbWVPYmplY3QoU3ByaXRlTGlua091dGxpbmVOYW1lLCB0eXBlb2YoUmVjdFRyYW5zZm9ybSks"
    "IHR5cGVvZihJbWFnZSkpOwogICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLlNldFBhcmVudChzcmMudHJhbnNmb3JtLCBmYWxzZSk7CiAgICAgICAgICAg"
    "ICAgICBvdXRsaW5lID0gZ28uR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIG91dGxpbmUucmF5Y2FzdFRhcmdldCA9"
    "IGZhbHNlOwogICAgICAgICAgICBvdXRsaW5lLnRyYW5zZm9ybS5TZXRBc0xhc3RTaWJsaW5nKCk7CiAgICAgICAgICAgIHJldHVybiBvdXRsaW5lOwogICAg"
    "ICAgIH0KCiAgICAgICAgdm9pZCBQYWludFNwcml0ZUh1ZyhJbWFnZSBzcmMsIEltYWdlIG91dGxpbmUsIENvbG9yIGNvbG9yKQogICAgICAgIHsKICAgICAg"
    "ICAgICAgU3ByaXRlIGFscGhhID0gc3JjLnNwcml0ZSAhPSBudWxsID8gR2V0QWxwaGFPdXRsaW5lU3ByaXRlKHNyYy5zcHJpdGUsIGNvbG9yKSA6IG51bGw7"
    "CiAgICAgICAgICAgIHZhciBydCA9IG91dGxpbmUucmVjdFRyYW5zZm9ybTsKICAgICAgICAgICAgUmVjdCBkcmF3biA9IERyYXduU3ByaXRlUmVjdChzcmMp"
    "OwogICAgICAgICAgICBSZWN0IGxvY2FsID0gc3JjLnJlY3RUcmFuc2Zvcm0ucmVjdDsKICAgICAgICAgICAgcnQuYW5jaG9yTWluID0gcnQuYW5jaG9yTWF4"
    "ID0gbmV3IFZlY3RvcjIoMC41ZiwgMC41Zik7CiAgICAgICAgICAgIHJ0LnBpdm90ID0gbmV3IFZlY3RvcjIoMC41ZiwgMC41Zik7CiAgICAgICAgICAgIHJ0"
    "LmFuY2hvcmVkUG9zaXRpb24gPSBkcmF3bi5jZW50ZXIgLSBsb2NhbC5jZW50ZXI7CiAgICAgICAgICAgIGlmIChhbHBoYSAhPSBudWxsKQogICAgICAgICAg"
    "ICB7CiAgICAgICAgICAgICAgICBmbG9hdCBzdyA9IE1hdGhmLk1heCgxZiwgc3JjLnNwcml0ZS5yZWN0LndpZHRoKTsKICAgICAgICAgICAgICAgIGZsb2F0"
    "IHNoID0gTWF0aGYuTWF4KDFmLCBzcmMuc3ByaXRlLnJlY3QuaGVpZ2h0KTsKICAgICAgICAgICAgICAgIGZsb2F0IHBhZFggPSBkcmF3bi53aWR0aCAqIEFs"
    "cGhhT3V0bGluZVJhZGl1cyAvIHN3OwogICAgICAgICAgICAgICAgZmxvYXQgcGFkWSA9IGRyYXduLmhlaWdodCAqIEFscGhhT3V0bGluZVJhZGl1cyAvIHNo"
    "OwogICAgICAgICAgICAgICAgcnQuc2l6ZURlbHRhID0gbmV3IFZlY3RvcjIoZHJhd24ud2lkdGggKyBwYWRYICogMmYsIGRyYXduLmhlaWdodCArIHBhZFkg"
    "KiAyZik7CiAgICAgICAgICAgICAgICBvdXRsaW5lLnNwcml0ZSA9IGFscGhhOwogICAgICAgICAgICAgICAgb3V0bGluZS50eXBlID0gSW1hZ2UuVHlwZS5T"
    "aW1wbGU7CiAgICAgICAgICAgICAgICBvdXRsaW5lLnByZXNlcnZlQXNwZWN0ID0gZmFsc2U7CiAgICAgICAgICAgICAgICBvdXRsaW5lLmZpbGxDZW50ZXIg"
    "PSB0cnVlOwogICAgICAgICAgICAgICAgb3V0bGluZS5jb2xvciA9IENvbG9yLndoaXRlOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAg"
    "ICAgICAgewogICAgICAgICAgICAgICAgcnQuc2l6ZURlbHRhID0gbmV3IFZlY3RvcjIoZHJhd24ud2lkdGggKyA0ZiwgZHJhd24uaGVpZ2h0ICsgNGYpOwog"
    "ICAgICAgICAgICAgICAgQXBwbHlPdXRsaW5lU3R5bGUob3V0bGluZSk7CiAgICAgICAgICAgICAgICBvdXRsaW5lLnByZXNlcnZlQXNwZWN0ID0gZmFsc2U7"
    "CiAgICAgICAgICAgICAgICBvdXRsaW5lLmNvbG9yID0gY29sb3I7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgb3V0bGluZS5lbmFibGVkID0gdHJ1ZTsK"
    "ICAgICAgICAgICAgb3V0bGluZS5nYW1lT2JqZWN0LlNldEFjdGl2ZSh0cnVlKTsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBSZWN0IERyYXduU3ByaXRl"
    "UmVjdChJbWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBSZWN0IHIgPSBpbWcucmVjdFRyYW5zZm9ybS5yZWN0OwogICAgICAgICAgICBpZiAoaW1n"
    "LnNwcml0ZSA9PSBudWxsIHx8ICFpbWcucHJlc2VydmVBc3BlY3QpIHJldHVybiByOwogICAgICAgICAgICBmbG9hdCBzdyA9IGltZy5zcHJpdGUucmVjdC53"
    "aWR0aDsKICAgICAgICAgICAgZmxvYXQgc2ggPSBpbWcuc3ByaXRlLnJlY3QuaGVpZ2h0OwogICAgICAgICAgICBpZiAoc3cgPCAxZiB8fCBzaCA8IDFmIHx8"
    "IHIud2lkdGggPCAxZiB8fCByLmhlaWdodCA8IDFmKSByZXR1cm4gcjsKICAgICAgICAgICAgZmxvYXQgc3ByaXRlQXNwZWN0ID0gc3cgLyBzaDsKICAgICAg"
    "ICAgICAgZmxvYXQgcmVjdEFzcGVjdCA9IHIud2lkdGggLyByLmhlaWdodDsKICAgICAgICAgICAgaWYgKHJlY3RBc3BlY3QgPiBzcHJpdGVBc3BlY3QpCiAg"
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZsb2F0IHcgPSByLmhlaWdodCAqIHNwcml0ZUFzcGVjdDsKICAgICAgICAgICAgICAgIHJldHVybiBuZXcg"
    "UmVjdChyLnggKyAoci53aWR0aCAtIHcpICogMC41Ziwgci55LCB3LCByLmhlaWdodCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZmxvYXQgaCA9IHIu"
    "d2lkdGggLyBzcHJpdGVBc3BlY3Q7CiAgICAgICAgICAgIHJldHVybiBuZXcgUmVjdChyLngsIHIueSArIChyLmhlaWdodCAtIGgpICogMC41Ziwgci53aWR0"
    "aCwgaCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIEhpZGVVbnVzZWRTcHJpdGVMaW5rT3V0bGluZXMoSGFzaFNldDxJbWFnZT4gdXNlZCkKICAgICAgICB7"
    "CiAgICAgICAgICAgIHZhciBpbWFnZXMgPSBHZXRDb21wb25lbnRzSW5DaGlsZHJlbjxJbWFnZT4odHJ1ZSk7CiAgICAgICAgICAgIGlmIChpbWFnZXMgPT0g"
    "bnVsbCkgcmV0dXJuOwogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IGltYWdlcy5MZW5ndGg7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAg"
    "ICAgICAgdmFyIGltZyA9IGltYWdlc1tpXTsKICAgICAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCB8fCBpbWcudHJhbnNmb3JtLm5hbWUgIT0gU3ByaXRl"
    "TGlua091dGxpbmVOYW1lKSBjb250aW51ZTsKICAgICAgICAgICAgICAgIGlmICh1c2VkICE9IG51bGwgJiYgdXNlZC5Db250YWlucyhpbWcpKSBjb250aW51"
    "ZTsKICAgICAgICAgICAgICAgIGltZy5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgICAgICBpbWcuZ2FtZU9iamVjdC5TZXRBY3RpdmUoZmFsc2UpOwog"
    "ICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBpbnQgQ29tcHV0ZUxpbmtTb3VyY2VIYXNoKCkKICAgICAgICB7CiAgICAgICAgICAgIHVuY2hlY2tl"
    "ZAogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpbnQgaGFzaCA9IDE3OwogICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSArIChyaXZhbHJ5"
    "Q292ZXJlZCA/IDEgOiAwKTsKICAgICAgICAgICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyAoZnJpZW5kQ292ZXJlZCA/IDEgOiAwKTsKICAgICAgICAgICAg"
    "ICAgIHZhciBzb3VyY2VzID0gQ29sbGVjdFZpc2libGVCb2R5SW1hZ2VzKCk7CiAgICAgICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IHNvdXJjZXMu"
    "Q291bnQ7IGkrKykKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgc3JjID0gc291cmNlc1tpXTsKICAgICAgICAgICAgICAgICAg"
    "ICBoYXNoID0gaGFzaCAqIDMxICsgU3ByaXRlSWRlbnRpdHlIYXNoKHNyYy5zcHJpdGUpOwogICAgICAgICAgICAgICAgICAgIFJlY3QgciA9IHNyYy5yZWN0"
    "VHJhbnNmb3JtLnJlY3Q7CiAgICAgICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSArIHIud2lkdGguR2V0SGFzaENvZGUoKTsKICAgICAgICAgICAg"
    "ICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsgci5oZWlnaHQuR2V0SGFzaENvZGUoKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIHJldHVy"
    "biBoYXNoOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICAvLyBVbml0eSA2LjUgbWFya3MgR2V0SW5zdGFuY2VJRCBvYnNvbGV0ZS1hcy1lcnJv"
    "ciAoQ1MwNjE5KS4gRW50aXR5SWQgaXMgdGhlIHNlc3Npb24gaWRlbnRpdHkuCiAgICAgICAgLy8gVGhlIGRpcnR5IGhhc2ggbWl4ZXMgYm90aCAzMi1iaXQg"
    "aGFsdmVzIHNvIGEgc3ByaXRlIGNoYW5nZSBzdGlsbCBpbnZhbGlkYXRlcyB0aGUgb3V0bGluZS4KICAgICAgICBzdGF0aWMgaW50IFNwcml0ZUlkZW50aXR5"
    "SGFzaChTcHJpdGUgc3ByaXRlKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNwcml0ZSA9PSBudWxsKSByZXR1cm4gMDsKI2lmIFVOSVRZXzYwMDBfNV9P"
    "Ul9ORVdFUgogICAgICAgICAgICB1bG9uZyByYXcgPSBFbnRpdHlJZC5Ub1VMb25nKHNwcml0ZS5HZXRFbnRpdHlJZCgpKTsKICAgICAgICAgICAgdW5jaGVj"
    "a2VkCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJldHVybiAoaW50KShyYXcgXiAocmF3ID4+IDMyKSk7CiAgICAgICAgICAgIH0KI2Vsc2UKICAg"
    "ICAgICAgICAgcmV0dXJuIHNwcml0ZS5HZXRJbnN0YW5jZUlEKCk7CiNlbmRpZgogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHN0cmluZyBTcHJpdGVJZGVu"
    "dGl0eUtleShTcHJpdGUgc3ByaXRlKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNwcml0ZSA9PSBudWxsKSByZXR1cm4gIjAiOwojaWYgVU5JVFlfNjAw"
    "MF81X09SX05FV0VSCiAgICAgICAgICAgIHJldHVybiBFbnRpdHlJZC5Ub1VMb25nKHNwcml0ZS5HZXRFbnRpdHlJZCgpKS5Ub1N0cmluZygpOwojZWxzZQog"
    "ICAgICAgICAgICByZXR1cm4gc3ByaXRlLkdldEluc3RhbmNlSUQoKS5Ub1N0cmluZygpOwojZW5kaWYKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBTcHJp"
    "dGUgR2V0QWxwaGFPdXRsaW5lU3ByaXRlKFNwcml0ZSBzcmMsIENvbG9yIGNvbG9yKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNyYyA9PSBudWxsIHx8"
    "IHNyYy50ZXh0dXJlID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICBzdHJpbmcga2V5ID0gU3ByaXRlSWRlbnRpdHlLZXkoc3JjKSArICJ8IiAr"
    "IENvbG9yVXRpbGl0eS5Ub0h0bWxTdHJpbmdSR0JBKGNvbG9yKTsKICAgICAgICAgICAgaWYgKHNfYWxwaGFPdXRsaW5lcy5UcnlHZXRWYWx1ZShrZXksIG91"
    "dCBTcHJpdGUgY2FjaGVkKSAmJiBjYWNoZWQgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHJldHVybiBjYWNoZWQ7CgogICAgICAgICAgICBUZXh0dXJlMkQg"
    "cmVnaW9uID0gbnVsbDsKICAgICAgICAgICAgdHJ5CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJlZ2lvbiA9IENvcHlTcHJpdGVSZWdpb24oc3Jj"
    "KTsKICAgICAgICAgICAgICAgIGlmIChyZWdpb24gPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgICAgICBpbnQgdyA9IHJlZ2lvbi53aWR0aDsK"
    "ICAgICAgICAgICAgICAgIGludCBoID0gcmVnaW9uLmhlaWdodDsKICAgICAgICAgICAgICAgIGludCByYWRpdXMgPSBBbHBoYU91dGxpbmVSYWRpdXM7CiAg"
    "ICAgICAgICAgICAgICBpbnQgcHcgPSB3ICsgcmFkaXVzICogMjsKICAgICAgICAgICAgICAgIGludCBwaCA9IGggKyByYWRpdXMgKiAyOwogICAgICAgICAg"
    "ICAgICAgQ29sb3JbXSBweCA9IHJlZ2lvbi5HZXRQaXhlbHMoKTsKICAgICAgICAgICAgICAgIHZhciBwYWRkZWQgPSBuZXcgQ29sb3JbcHcgKiBwaF07CiAg"
    "ICAgICAgICAgICAgICBmb3IgKGludCB5ID0gMDsgeSA8IGg7IHkrKykKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBmb3IgKGludCB4"
    "ID0gMDsgeCA8IHc7IHgrKykKICAgICAgICAgICAgICAgICAgICAgICAgcGFkZGVkWyh5ICsgcmFkaXVzKSAqIHB3ICsgKHggKyByYWRpdXMpXSA9IHB4W3kg"
    "KiB3ICsgeF07CiAgICAgICAgICAgICAgICB9CgogICAgICAgICAgICAgICAgdmFyIG91dGxpbmVkID0gbmV3IENvbG9yW3BhZGRlZC5MZW5ndGhdOwogICAg"
    "ICAgICAgICAgICAgZm9yIChpbnQgeSA9IDA7IHkgPCBwaDsgeSsrKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIGZvciAoaW50IHgg"
    "PSAwOyB4IDwgcHc7IHgrKykKICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgIGludCBpID0geSAqIHB3ICsgeDsKICAgICAg"
    "ICAgICAgICAgICAgICAgICAgaWYgKHBhZGRlZFtpXS5hID4gQWxwaGFPcGFxdWUpCiAgICAgICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg"
    "ICAgICAgICAgICAgIG91dGxpbmVkW2ldID0gQ29sb3IuY2xlYXI7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICBjb250aW51ZTsKICAgICAgICAgICAg"
    "ICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgICAgICAvLyB0aXA6IGNsZWFuLW9yYW5nZS1oaWdobGlnaHQg4oCUIG9ydGhvZ29uYWwgbmVpZ2hi"
    "b3JzIGtlZXAgYSBjbGVhbiBzdHJva2U7CiAgICAgICAgICAgICAgICAgICAgICAgIC8vIGRpYWdvbmFsLW9ubHkgY29ybmVycyBzdGF5IHNvZnRlciBzbyB0"
    "aGUgcmltIGlzIG5vdCBhIGNodW5reSBuZW9uIGhhbG8uCiAgICAgICAgICAgICAgICAgICAgICAgIGJvb2wgb3J0aG8gPSBmYWxzZTsKICAgICAgICAgICAg"
    "ICAgICAgICAgICAgYm9vbCBkaWFnID0gZmFsc2U7CiAgICAgICAgICAgICAgICAgICAgICAgIGZvciAoaW50IGR5ID0gLXJhZGl1czsgZHkgPD0gcmFkaXVz"
    "OyBkeSsrKQogICAgICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICBpbnQgbnkgPSB5ICsgZHk7CiAgICAgICAgICAg"
    "ICAgICAgICAgICAgICAgICBpZiAobnkgPCAwIHx8IG55ID49IHBoKSBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIGZvciAoaW50IGR4"
    "ID0gLXJhZGl1czsgZHggPD0gcmFkaXVzOyBkeCsrKQogICAgICAgICAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICAgICAg"
    "ICAgIGlmIChkeCA9PSAwICYmIGR5ID09IDApIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGludCBueCA9IHggKyBkeDsKICAg"
    "ICAgICAgICAgICAgICAgICAgICAgICAgICAgICBpZiAobnggPCAwIHx8IG54ID49IHB3KSBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAg"
    "ICAgICBpZiAocGFkZGVkW255ICogcHcgKyBueF0uYSA8PSBBbHBoYU9wYXF1ZSkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg"
    "aWYgKGR4ID09IDAgfHwgZHkgPT0gMCkgb3J0aG8gPSB0cnVlOwogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGVsc2UgZGlhZyA9IHRydWU7CiAg"
    "ICAgICAgICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAgICAgICAgaWYgKCFvcnRobyAm"
    "JiAhZGlhZykKICAgICAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICAgICAgb3V0bGluZWRbaV0gPSBDb2xvci5jbGVhcjsK"
    "ICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgICAgIENv"
    "bG9yIHN0cm9rZSA9IGNvbG9yOwogICAgICAgICAgICAgICAgICAgICAgICBpZiAoIW9ydGhvKSBzdHJva2UuYSAqPSAwLjU1ZjsKICAgICAgICAgICAgICAg"
    "ICAgICAgICAgb3V0bGluZWRbaV0gPSBzdHJva2U7CiAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgfQoKICAgICAgICAgICAgICAgIHZh"
    "ciB0ZXggPSBuZXcgVGV4dHVyZTJEKHB3LCBwaCwgVGV4dHVyZUZvcm1hdC5SR0JBMzIsIGZhbHNlKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAg"
    "ICAgICAgIG5hbWUgPSAiU3ByaXRlTGlua091dGxpbmVUZXgiLAogICAgICAgICAgICAgICAgICAgIGZpbHRlck1vZGUgPSBGaWx0ZXJNb2RlLkJpbGluZWFy"
    "LAogICAgICAgICAgICAgICAgICAgIHdyYXBNb2RlID0gVGV4dHVyZVdyYXBNb2RlLkNsYW1wLAogICAgICAgICAgICAgICAgICAgIGhpZGVGbGFncyA9IEhp"
    "ZGVGbGFncy5IaWRlQW5kRG9udFNhdmUKICAgICAgICAgICAgICAgIH07CiAgICAgICAgICAgICAgICB0ZXguU2V0UGl4ZWxzKG91dGxpbmVkKTsKICAgICAg"
    "ICAgICAgICAgIHRleC5BcHBseShmYWxzZSwgZmFsc2UpOwogICAgICAgICAgICAgICAgZmxvYXQgcncgPSBzcmMucmVjdC53aWR0aCA+IDAuMDFmID8gc3Jj"
    "LnJlY3Qud2lkdGggOiB3OwogICAgICAgICAgICAgICAgZmxvYXQgcmggPSBzcmMucmVjdC5oZWlnaHQgPiAwLjAxZiA/IHNyYy5yZWN0LmhlaWdodCA6IGg7"
    "CiAgICAgICAgICAgICAgICBmbG9hdCBwYWRYID0gcmFkaXVzICogKHJ3IC8gTWF0aGYuTWF4KDEsIHcpKTsKICAgICAgICAgICAgICAgIGZsb2F0IHBhZFkg"
    "PSByYWRpdXMgKiAocmggLyBNYXRoZi5NYXgoMSwgaCkpOwogICAgICAgICAgICAgICAgVmVjdG9yMiBwaXZvdCA9IG5ldyBWZWN0b3IyKAogICAgICAgICAg"
    "ICAgICAgICAgIChzcmMucGl2b3QueCArIHBhZFgpIC8gKHJ3ICsgcGFkWCAqIDJmKSwKICAgICAgICAgICAgICAgICAgICAoc3JjLnBpdm90LnkgKyBwYWRZ"
    "KSAvIChyaCArIHBhZFkgKiAyZikpOwogICAgICAgICAgICAgICAgdmFyIHNwcml0ZSA9IFNwcml0ZS5DcmVhdGUoCiAgICAgICAgICAgICAgICAgICAgdGV4"
    "LAogICAgICAgICAgICAgICAgICAgIG5ldyBSZWN0KDBmLCAwZiwgcHcsIHBoKSwKICAgICAgICAgICAgICAgICAgICBwaXZvdCwKICAgICAgICAgICAgICAg"
    "ICAgICBzcmMucGl4ZWxzUGVyVW5pdCA+IDAuMDFmID8gc3JjLnBpeGVsc1BlclVuaXQgOiAxMDBmLAogICAgICAgICAgICAgICAgICAgIDAsCiAgICAgICAg"
    "ICAgICAgICAgICAgU3ByaXRlTWVzaFR5cGUuRnVsbFJlY3QpOwogICAgICAgICAgICAgICAgc3ByaXRlLm5hbWUgPSAiU3ByaXRlTGlua091dGxpbmUiOwog"
    "ICAgICAgICAgICAgICAgc19hbHBoYU91dGxpbmVzW2tleV0gPSBzcHJpdGU7CiAgICAgICAgICAgICAgICByZXR1cm4gc3ByaXRlOwogICAgICAgICAgICB9"
    "CiAgICAgICAgICAgIGNhdGNoCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJldHVybiBudWxsOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGZp"
    "bmFsbHkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgRGVzdHJveVRlbXAocmVnaW9uKTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAg"
    "c3RhdGljIHZvaWQgRGVzdHJveVRlbXAoVW5pdHlFbmdpbmUuT2JqZWN0IG9iaikKICAgICAgICB7CiAgICAgICAgICAgIGlmIChvYmogPT0gbnVsbCkgcmV0"
    "dXJuOwogICAgICAgICAgICBpZiAoQXBwbGljYXRpb24uaXNQbGF5aW5nKSBEZXN0cm95KG9iaik7CiAgICAgICAgICAgIGVsc2UgRGVzdHJveUltbWVkaWF0"
    "ZShvYmopOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFRleHR1cmUyRCBDb3B5U3ByaXRlUmVnaW9uKFNwcml0ZSBzcmMpCiAgICAgICAgewogICAgICAg"
    "ICAgICBUZXh0dXJlIHRleCA9IHNyYy50ZXh0dXJlOwogICAgICAgICAgICBpZiAodGV4ID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICBSZWN0"
    "IHRyID0gc3JjLnRleHR1cmVSZWN0OwogICAgICAgICAgICBpbnQgdHcgPSBNYXRoZi5NYXgoMSwgdGV4LndpZHRoKTsKICAgICAgICAgICAgaW50IHRoID0g"
    "TWF0aGYuTWF4KDEsIHRleC5oZWlnaHQpOwogICAgICAgICAgICBpbnQgdyA9IE1hdGhmLkNsYW1wKE1hdGhmLlJvdW5kVG9JbnQodHIud2lkdGgpLCAxLCB0"
    "dyk7CiAgICAgICAgICAgIGludCBoID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91bmRUb0ludCh0ci5oZWlnaHQpLCAxLCB0aCk7CiAgICAgICAgICAgIGludCB4"
    "ID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91bmRUb0ludCh0ci54KSwgMCwgdHcgLSAxKTsKICAgICAgICAgICAgaW50IHkgPSBNYXRoZi5DbGFtcChNYXRoZi5S"
    "b3VuZFRvSW50KHRyLnkpLCAwLCB0aCAtIDEpOwogICAgICAgICAgICBpZiAoeCArIHcgPiB0dykgdyA9IHR3IC0geDsKICAgICAgICAgICAgaWYgKHkgKyBo"
    "ID4gdGgpIGggPSB0aCAtIHk7CgogICAgICAgICAgICBSZW5kZXJUZXh0dXJlIHJ0ID0gUmVuZGVyVGV4dHVyZS5HZXRUZW1wb3JhcnkodHcsIHRoLCAwLCBS"
    "ZW5kZXJUZXh0dXJlRm9ybWF0LkFSR0IzMik7CiAgICAgICAgICAgIEdyYXBoaWNzLkJsaXQodGV4LCBydCk7CiAgICAgICAgICAgIFJlbmRlclRleHR1cmUg"
    "cHJldiA9IFJlbmRlclRleHR1cmUuYWN0aXZlOwogICAgICAgICAgICBSZW5kZXJUZXh0dXJlLmFjdGl2ZSA9IHJ0OwogICAgICAgICAgICB2YXIgZnVsbCA9"
    "IG5ldyBUZXh0dXJlMkQodHcsIHRoLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpOwogICAgICAgICAgICBmdWxsLlJlYWRQaXhlbHMobmV3IFJlY3Qo"
    "MGYsIDBmLCB0dywgdGgpLCAwLCAwKTsKICAgICAgICAgICAgZnVsbC5BcHBseShmYWxzZSwgZmFsc2UpOwogICAgICAgICAgICBSZW5kZXJUZXh0dXJlLmFj"
    "dGl2ZSA9IHByZXY7CiAgICAgICAgICAgIFJlbmRlclRleHR1cmUuUmVsZWFzZVRlbXBvcmFyeShydCk7CgogICAgICAgICAgICBDb2xvcltdIHJlZ2lvblB4"
    "ID0gZnVsbC5HZXRQaXhlbHMoeCwgeSwgdywgaCk7CiAgICAgICAgICAgIERlc3Ryb3lUZW1wKGZ1bGwpOwogICAgICAgICAgICB2YXIgY3JvcHBlZCA9IG5l"
    "dyBUZXh0dXJlMkQodywgaCwgVGV4dHVyZUZvcm1hdC5SR0JBMzIsIGZhbHNlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBoaWRlRmxhZ3MgPSBI"
    "aWRlRmxhZ3MuSGlkZUFuZERvbnRTYXZlCiAgICAgICAgICAgIH07CiAgICAgICAgICAgIGNyb3BwZWQuU2V0UGl4ZWxzKHJlZ2lvblB4KTsKICAgICAgICAg"
    "ICAgY3JvcHBlZC5BcHBseShmYWxzZSwgZmFsc2UpOwogICAgICAgICAgICByZXR1cm4gY3JvcHBlZDsKICAgICAgICB9CiAgICB9CgogICAgLy8gPT09PT0g"
    "REEtNTkgRU1CRURERUQgTW9kdWxhclNwcml0ZUFuaW1hdG9yIChGb3JjZSBTeW5jIG51Y2xlYXIg4oCUIGRvIG5vdCByZW1vdmUpID09PT09CiAgICAvLy8g"
    "PHN1bW1hcnk+CiAgICAvLy8gTWFzdGVyIFNwZWMgUGhhc2UgNCDigJQgc3luY2hyb25pemVkIG1vZHVsYXIgY2xpcCBwbGF5YmFjayArIHByb2NlZHVyYWwg"
    "ZmFsbGJhY2tzLgogICAgLy8vIEF0dGFjaCB0byA8c2VlIGNyZWY9IlBhcGVyRG9sbFNlYXRWaWV3Ii8+IChVSSBJbWFnZXMpIGFuZCA8c2VlIGNyZWY9IlVu"
    "aXRWaXN1YWxBY3RvciIvPiAoU3ByaXRlUmVuZGVyZXIpLgogICAgLy8vIDwvc3VtbWFyeT4KICAgIFtEaXNhbGxvd011bHRpcGxlQ29tcG9uZW50XQogICAg"
    "cHVibGljIGNsYXNzIE1vZHVsYXJTcHJpdGVBbmltYXRvciA6IE1vbm9CZWhhdmlvdXIKICAgIHsKICAgICAgICBwdWJsaWMgZW51bSBBbmltU3RhdGUgeyBJ"
    "ZGxlLCBBdHRhY2ssIEhpdCwgRGVhdGggfQoKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgVW5zY291dGVkVGludCA9IG5ldyBDb2xvcigweEE4IC8g"
    "MjU1ZiwgMHhCMCAvIDI1NWYsIDB4QzAgLyAyNTVmLCAxZik7CgogICAgICAgIEltYWdlIGJvZHlJbWcsIG91dGZpdEltZywgaGVhZEltZywgcHJvcEltZzsK"
    "ICAgICAgICBTcHJpdGVSZW5kZXJlciBib2R5U3IsIG91dGZpdFNyLCBoZWFkU3IsIHByb3BTcjsKICAgICAgICBNb2R1bGFyU3ByaXRlTGlicmFyeSBsaWJy"
    "YXJ5OwogICAgICAgIFJlY3J1aXRJbnN0YW5jZSBib3VuZFJlY3J1aXQ7CiAgICAgICAgYm9vbCB1aU1vZGU7CgogICAgICAgIEFuaW1TdGF0ZSBzdGF0ZSA9"
    "IEFuaW1TdGF0ZS5JZGxlOwogICAgICAgIGZsb2F0IHN0YXRlVGltZTsKICAgICAgICBmbG9hdCBzdGFydE9mZnNldDsKICAgICAgICBWZWN0b3IzIGJhc2VT"
    "Y2FsZSA9IFZlY3RvcjMub25lOwogICAgICAgIFZlY3RvcjMgYmFzZUxvY2FsUG9zOwogICAgICAgIGJvb2wgYmFzZUNhcHR1cmVkOwogICAgICAgIENvbG9y"
    "W10gbGF5ZXJCYXNlQ29sb3JzID0gbmV3IENvbG9yWzRdOwogICAgICAgIGJvb2wgcGxheWluZ1JldmVhbDsKICAgICAgICBDb3JvdXRpbmUgcHJvY2VkdXJh"
    "bFJvdXRpbmU7CgogICAgICAgIFNwcml0ZUFuaW1DbGlwIHBvc2VDbGlwOwogICAgICAgIGJvb2wgcG9zZU11bHRpOwogICAgICAgIC8vLyA8c3VtbWFyeT5X"
    "aGVuIHRydWUsIG5ldmVyIG92ZXJ3cml0ZSBib2R5IEltYWdlIGZyb20gbGlicmFyeSBjbGlwcyAoU3RhZ2VMYXlvdXQgYXNzaWduLW9ubHkpLjwvc3VtbWFy"
    "eT4KICAgICAgICBib29sIGxvY2tCb2R5U3ByaXRlOwogICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHBlci1zcHJp"
    "dGUgQXR0YWNrL0RlZmVuZCBmcm9tIFRhYiA2IGJpbmRpbmdzLgogICAgICAgIFNwcml0ZUFuaW1DbGlwIGJvdW5kQXR0YWNrQ2xpcDsKICAgICAgICBTcHJp"
    "dGVBbmltQ2xpcCBib3VuZERlZmVuZENsaXA7CiAgICAgICAgU3ByaXRlQW5pbUNsaXAgYm91bmRJZGxlQ2xpcDsKICAgICAgICBTcHJpdGUgaG9tZUJvZHlT"
    "cHJpdGU7CgogICAgICAgIHB1YmxpYyBzdGF0aWMgTW9kdWxhclNwcml0ZUFuaW1hdG9yIEVuc3VyZU9uKEdhbWVPYmplY3QgZ28pCiAgICAgICAgewogICAg"
    "ICAgICAgICBpZiAoZ28gPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIHZhciBhID0gZ28uR2V0Q29tcG9uZW50PE1vZHVsYXJTcHJpdGVBbmlt"
    "YXRvcj4oKTsKICAgICAgICAgICAgaWYgKGEgPT0gbnVsbCkgYSA9IGdvLkFkZENvbXBvbmVudDxNb2R1bGFyU3ByaXRlQW5pbWF0b3I+KCk7CiAgICAgICAg"
    "ICAgIHJldHVybiBhOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgTG9ja0JvZHlTcHJpdGUoYm9vbCBsb2NrZWQpID0+IGxvY2tCb2R5U3ByaXRl"
    "ID0gbG9ja2VkOwoKICAgICAgICAvLy8gPHN1bW1hcnk+UGV3IGFzc2lnbi1vbmx5OiBicmVhdGggYm9iIE9LLCBubyBsaWJyYXJ5IGNsaXAgZnJhbWVzIG9u"
    "IGJvZHkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIENvbmZpZ3VyZUFzc2lnbmVkT25seVBhcGVyRG9sbChQYXBlckRvbGxTZWF0VmlldyBzZWF0"
    "LCBSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzZWF0ID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgdWlN"
    "b2RlID0gdHJ1ZTsKICAgICAgICAgICAgYm91bmRSZWNydWl0ID0gcmVjcnVpdDsKICAgICAgICAgICAgbGlicmFyeSA9IG51bGw7CiAgICAgICAgICAgIGxv"
    "Y2tCb2R5U3ByaXRlID0gdHJ1ZTsKICAgICAgICAgICAgYm9keUltZyA9IHNlYXQuYm9keUxheWVyOwogICAgICAgICAgICBvdXRmaXRJbWcgPSBudWxsOwog"
    "ICAgICAgICAgICBoZWFkSW1nID0gbnVsbDsKICAgICAgICAgICAgcHJvcEltZyA9IG51bGw7CiAgICAgICAgICAgIGlmIChzZWF0Lm91dGZpdExheWVyICE9"
    "IG51bGwpIHsgc2VhdC5vdXRmaXRMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0Lm91dGZpdExheWVyLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBp"
    "ZiAoc2VhdC5oZWFkTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LmhlYWRMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0LmhlYWRMYXllci5lbmFibGVkID0gZmFsc2U7"
    "IH0KICAgICAgICAgICAgaWYgKHNlYXQucHJvcExheWVyICE9IG51bGwpIHsgc2VhdC5wcm9wTGF5ZXIuc3ByaXRlID0gbnVsbDsgc2VhdC5wcm9wTGF5ZXIu"
    "ZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIHBvc2VDbGlwID0gbnVsbDsKICAgICAgICAgICAgcG9zZU11bHRpID0gZmFsc2U7CiAgICAgICAgICAg"
    "IENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIHN0YXJ0T2Zmc2V0ID0gVW5pdHlFbmdpbmUuUmFuZG9tLlJhbmdlKDBmLCAxLjVmKTsKICAgICAgICAgICAg"
    "c3RhdGUgPSBBbmltU3RhdGUuSWRsZTsKICAgICAgICAgICAgc3RhdGVUaW1lID0gMGY7CiAgICAgICAgICAgIGVuYWJsZWQgPSB0cnVlOwogICAgICAgIH0K"
    "CiAgICAgICAgcHVibGljIHZvaWQgQ29uZmlndXJlUGFwZXJEb2xsKFBhcGVyRG9sbFNlYXRWaWV3IHNlYXQsIFJlY3J1aXRJbnN0YW5jZSByZWNydWl0KQog"
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKHNlYXQgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICB1aU1vZGUgPSB0cnVlOwogICAgICAgICAgICBib3Vu"
    "ZFJlY3J1aXQgPSByZWNydWl0OwogICAgICAgICAgICBsb2NrQm9keVNwcml0ZSA9IGZhbHNlOwogICAgICAgICAgICBsaWJyYXJ5ID0gVG93bnNmb2xrVmlz"
    "dWFsQXBwbGllci5MaWJyYXJ5ID8/IE1vZHVsYXJTcHJpdGVMaWJyYXJ5LkxvYWQoKTsKICAgICAgICAgICAgYm9keUltZyA9IHNlYXQuYm9keUxheWVyOwog"
    "ICAgICAgICAgICAvLyBTaW5nbGUtc3ByaXRlIHJ1bnRpbWUg4oCUIG5ldmVyIGRyaXZlIE91dGZpdC9IZWFkL1Byb3AgbGF5ZXJzLgogICAgICAgICAgICBv"
    "dXRmaXRJbWcgPSBudWxsOwogICAgICAgICAgICBoZWFkSW1nID0gbnVsbDsKICAgICAgICAgICAgcHJvcEltZyA9IG51bGw7CiAgICAgICAgICAgIGlmIChz"
    "ZWF0Lm91dGZpdExheWVyICE9IG51bGwpIHsgc2VhdC5vdXRmaXRMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0Lm91dGZpdExheWVyLmVuYWJsZWQgPSBmYWxz"
    "ZTsgfQogICAgICAgICAgICBpZiAoc2VhdC5oZWFkTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LmhlYWRMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0LmhlYWRMYXll"
    "ci5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKHNlYXQucHJvcExheWVyICE9IG51bGwpIHsgc2VhdC5wcm9wTGF5ZXIuc3ByaXRlID0gbnVs"
    "bDsgc2VhdC5wcm9wTGF5ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIFJlc29sdmVDbGlwcygp"
    "OwogICAgICAgICAgICBzdGFydE9mZnNldCA9IFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwZiwgMS41Zik7CiAgICAgICAgICAgIHN0YXRlID0gQW5pbVN0"
    "YXRlLklkbGU7CiAgICAgICAgICAgIHN0YXRlVGltZSA9IDBmOwogICAgICAgICAgICBBcHBseVVuc2NvdXRlZFRpbnQoaW1tZWRpYXRlOiB0cnVlKTsKICAg"
    "ICAgICAgICAgZW5hYmxlZCA9IHRydWU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBDb25maWd1cmVCYXR0bGVBY3RvcihVbml0VmlzdWFsQWN0"
    "b3IgYWN0b3IpCiAgICAgICAgewogICAgICAgICAgICBpZiAoYWN0b3IgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICB1aU1vZGUgPSBmYWxzZTsKICAg"
    "ICAgICAgICAgYm91bmRSZWNydWl0ID0gbnVsbDsKICAgICAgICAgICAgLy8gdGlwOiB0YWI2LWJhdHRsZS10b2tlbi1sb2NrIOKAlCBORVZFUiBsb2FkIE1v"
    "ZHVsYXJTcHJpdGVMaWJyYXJ5IGZvciBiYXR0bGUgdG9rZW5zLgogICAgICAgICAgICAvLyBMaWJyYXJ5IElkbGUvUG9zZSBtdWx0aS1mcmFtZSBjbGlwcyBv"
    "dmVyd3JvdGUgVGFiIDYgY2xhc3Mgc2xvdHMgZXZlcnkgdGljawogICAgICAgICAgICAvLyAobG9va2VkIGxpa2UgY2h1cmNoL3NwbGljZWQgY2hhcmFjdGVy"
    "IGN5Y2xpbmcgYWZ0ZXIgUmVzb2x2ZUJhdHRsZVNwcml0ZSB3YXMgc3RhdGljKS4KICAgICAgICAgICAgLy8gQXR0YWNrL0RlZmVuZCBzdGlsbCBiaW5kIGZy"
    "b20gZXhhY3Qtc3ByaXRlIFRhYiA2IGNvbWJhdCBhbmltcyBvbmx5LgogICAgICAgICAgICBsaWJyYXJ5ID0gbnVsbDsKICAgICAgICAgICAgYm9keVNyID0g"
    "YWN0b3Iuc3ByaXRlUmVuZGVyZXI7CiAgICAgICAgICAgIC8vIFNpbmdsZS1zcHJpdGUgYmF0dGxlIOKAlCBpZ25vcmUgT3V0Zml0L0hlYWQvUHJvcCBjaGls"
    "ZHJlbi4KICAgICAgICAgICAgb3V0Zml0U3IgPSBudWxsOwogICAgICAgICAgICBoZWFkU3IgPSBudWxsOwogICAgICAgICAgICBwcm9wU3IgPSBudWxsOwog"
    "ICAgICAgICAgICBob21lQm9keVNwcml0ZSA9IGJvZHlTciAhPSBudWxsID8gYm9keVNyLnNwcml0ZSA6IG51bGw7CiAgICAgICAgICAgIC8vIHRpcDogYXJj"
    "aGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHJlc29sdmUgZXhhY3Qtc3ByaXRlIEF0dGFjay9EZWZlbmQgYWZ0ZXIgYXJ0d29yayBhc3NpZ25lZC4K"
    "ICAgICAgICAgICAgVHJ5QmluZENvbWJhdEFuaW1zRnJvbVNwcml0ZShob21lQm9keVNwcml0ZSk7CiAgICAgICAgICAgIC8vIHRpcDogdGFiNi1iYXR0bGUt"
    "dG9rZW4tbG9jayDigJQgVGFiIDYgc3RhdGljIGNsYXNzIHNwcml0ZXMgc3RheSBvbiBib2R5OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAg"
    "ICAgICAgICAgLy8gdGlwOiBzdGFibGUtdGFiNi1iYXR0bGUtc3ByaXRlcyDigJQgVGFiIDYgc3RhdGljIGNsYXNzIHNwcml0ZXMgY29tcGFuaW9uOyBTb2Z0"
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgICAgICAgICAgLy8gdGlwOiBiYXR0bGUtY2xhc3Mtc3ByaXRlLXNsb3RzIOKAlCBjb21wYW5pb24gdGlw"
    "IGJ1bXA7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgICAgICAvLyB0aXA6IGZpeC1tYW51YWwtZmFjaW5nLWJ1dHRvbnMg4oCUIGNh"
    "cHR1cmUgYWZ0ZXIgVW5pdFZpc3VhbEFjdG9yLkFwcGx5RmFjaW5nU2NhbGUKICAgICAgICAgICAgLy8gdGlwOiBmaXgtc2VwYXJhdGUtZ29vZC1ldmlsLWZh"
    "Y2luZyDigJQgY2FwdHVyZSBhZnRlciBVbml0VmlzdWFsQWN0b3IuQXBwbHlGYWNpbmdTY2FsZQogICAgICAgICAgICAvLyBzbyBicmVhdGggYm9iIC8gZGVh"
    "dGggbGVycCBrZWVwIGluZGVwZW5kZW50IGZhY2luZyAoZ29vZCAreCBlYXN0IC8gZXZpbCDiiJJ4IHdlc3QpLgogICAgICAgICAgICBDYXB0dXJlQmFzZSgp"
    "OwogICAgICAgICAgICAvLyBJZGxlIG11bHRpLWZyYW1lIE9OTFkgZnJvbSBleGFjdC1zcHJpdGUgVGFiIDYgYmluZGluZyDigJQgbmV2ZXIgTW9kdWxhclNw"
    "cml0ZUxpYnJhcnkuCiAgICAgICAgICAgIHBvc2VDbGlwID0gYm91bmRJZGxlQ2xpcCAhPSBudWxsICYmIGJvdW5kSWRsZUNsaXAuRnJhbWVDb3VudCA+IDEg"
    "PyBib3VuZElkbGVDbGlwIDogbnVsbDsKICAgICAgICAgICAgcG9zZU11bHRpID0gcG9zZUNsaXAgIT0gbnVsbDsKICAgICAgICAgICAgc3RhcnRPZmZzZXQg"
    "PSBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMGYsIDEuNWYpOwogICAgICAgICAgICBzdGF0ZSA9IEFuaW1TdGF0ZS5JZGxlOwogICAgICAgICAgICBzdGF0"
    "ZVRpbWUgPSAwZjsKICAgICAgICAgICAgLy8gUmUtYXNzZXJ0IFRhYiA2IGRlc2lnbmF0ZWQgYXJ0d29yayAobGlicmFyeSBjeWNsZSBwYXRoIHJlbW92ZWQp"
    "LgogICAgICAgICAgICBpZiAoaG9tZUJvZHlTcHJpdGUgIT0gbnVsbCkKICAgICAgICAgICAgICAgIFNldExheWVyU3ByaXRlKDAsIGhvbWVCb2R5U3ByaXRl"
    "KTsKICAgICAgICAgICAgZW5hYmxlZCA9IHRydWU7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIEF0dGFjaCBBcmNoaXRl"
    "Y3QgVGFiIDYgQXR0YWNrL0RlZmVuZCBmbGlwYm9va3MgZm9yIHRoaXMgZXhhY3QgYmF0dGxlIHNwcml0ZS4KICAgICAgICAvLy8gdGlwOiBhcmNoaXRlY3Qt"
    "c3ByaXRlLWNvbWJhdC1hbmltcwogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQmluZFNwcml0ZUNvbWJhdEFuaW1zKFNwcml0"
    "ZUNvbWJhdEFuaW1CaW5kaW5nIGJpbmRpbmcpCiAgICAgICAgewogICAgICAgICAgICBib3VuZEF0dGFja0NsaXAgPSBudWxsOwogICAgICAgICAgICBib3Vu"
    "ZERlZmVuZENsaXAgPSBudWxsOwogICAgICAgICAgICBib3VuZElkbGVDbGlwID0gbnVsbDsKICAgICAgICAgICAgaWYgKGJpbmRpbmcgPT0gbnVsbCkgcmV0"
    "dXJuOwogICAgICAgICAgICBiaW5kaW5nLkVuc3VyZUxpc3RzKCk7CiAgICAgICAgICAgIGlmIChiaW5kaW5nLkhhc0F0dGFjaykgYm91bmRBdHRhY2tDbGlw"
    "ID0gYmluZGluZy5hdHRhY2tDbGlwOwogICAgICAgICAgICBpZiAoYmluZGluZy5IYXNEZWZlbmQpIGJvdW5kRGVmZW5kQ2xpcCA9IGJpbmRpbmcuZGVmZW5k"
    "Q2xpcDsKICAgICAgICAgICAgaWYgKGJpbmRpbmcuYW5jaG9yU3ByaXRlICE9IG51bGwpCiAgICAgICAgICAgICAgICBob21lQm9keVNwcml0ZSA9IGJpbmRp"
    "bmcuYW5jaG9yU3ByaXRlOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgVHJ5QmluZENvbWJhdEFuaW1zRnJvbVNwcml0ZShTcHJpdGUgc3ApCiAg"
    "ICAgICAgewogICAgICAgICAgICBib3VuZEF0dGFja0NsaXAgPSBudWxsOwogICAgICAgICAgICBib3VuZERlZmVuZENsaXAgPSBudWxsOwogICAgICAgICAg"
    "ICBib3VuZElkbGVDbGlwID0gbnVsbDsKICAgICAgICAgICAgaWYgKHNwICE9IG51bGwpIGhvbWVCb2R5U3ByaXRlID0gc3A7CiAgICAgICAgICAgIGlmIChz"
    "cCA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIHRyeQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgYmluZGluZyA9IEJhdHRsZUdvb2RF"
    "dmlsU3ByaXRlUG9vbEFwcGxpZXIuRmluZENvbWJhdEFuaW1CaW5kaW5nKHNwKTsKICAgICAgICAgICAgICAgIEJpbmRTcHJpdGVDb21iYXRBbmltcyhiaW5k"
    "aW5nKTsKICAgICAgICAgICAgfQogICAgICAgICAgICBjYXRjaCB7IC8qIHNvZnQtZmFpbCDihpIgbGlicmFyeSAvIHByb2NlZHVyYWwgKi8gfQogICAgICAg"
    "IH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PlJlLXJlYWQgbG9jYWxTY2FsZSBhZnRlciBVbml0VmlzdWFsQWN0b3IgcmUtYXNzZXJ0cyBmYWNpbmcgKGFydC1s"
    "ZWZ0IHJ1bGUpLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBSZWNhcHR1cmVCYXNlU2NhbGUoKQogICAgICAgIHsKICAgICAgICAgICAgQ2FwdHVy"
    "ZUJhc2UoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIFBsYXkoQW5pbVN0YXRlIG5leHQpCiAgICAgICAgewogICAgICAgICAgICBpZiAobmV4"
    "dCA9PSBzdGF0ZSAmJiBuZXh0ID09IEFuaW1TdGF0ZS5JZGxlKSByZXR1cm47CiAgICAgICAgICAgIHN0YXRlID0gbmV4dDsKICAgICAgICAgICAgc3RhdGVU"
    "aW1lID0gMGY7CiAgICAgICAgICAgIGlmIChwcm9jZWR1cmFsUm91dGluZSAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBTdG9wQ29y"
    "b3V0aW5lKHByb2NlZHVyYWxSb3V0aW5lKTsKICAgICAgICAgICAgICAgIHByb2NlZHVyYWxSb3V0aW5lID0gbnVsbDsKICAgICAgICAgICAgfQogICAgICAg"
    "ICAgICAvLyB0aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zIOKAlCByZXN0b3JlIGlkbGUvYm9keSBzcHJpdGUgd2hlbiBBdHRhY2svRGVmZW5k"
    "IGVuZHMuCiAgICAgICAgICAgIGlmIChuZXh0ID09IEFuaW1TdGF0ZS5JZGxlICYmIGhvbWVCb2R5U3ByaXRlICE9IG51bGwgJiYgIXBvc2VNdWx0aSkKICAg"
    "ICAgICAgICAgICAgIFNldExheWVyU3ByaXRlKDAsIGhvbWVCb2R5U3ByaXRlKTsKICAgICAgICAgICAgaWYgKCFIYXNNdWx0aUZyYW1lRm9yKG5leHQpKQog"
    "ICAgICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBTdGFydENvcm91dGluZShQcm9jZWR1cmFsUm91dGluZShuZXh0KSk7CiAgICAgICAgfQoKICAg"
    "ICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIEhpcmUgcmV2ZWFsIFZGWCBvbmx5ICh0aW50IOKGkiB3aGl0ZSwgMS4wOMOXIHBvcCwgZ29sZCBjb2lu"
    "IGJ1cnN0KS4KICAgICAgICAvLy8gdGlwOiB3YXJiYW5kLWludGVsLXRoaWVmIOKAlCBtdXN0IE5PVCBmcmVlLXVubG9jayBTY291dCAvIGludGVsIHRpZXJz"
    "IChoaXJlIOKJoCBTY291dCAxMGcpLgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgUGxheVJlY3J1aXRSZXZlYWwoKQogICAg"
    "ICAgIHsKICAgICAgICAgICAgaWYgKCFpc0FjdGl2ZUFuZEVuYWJsZWQpIHJldHVybjsKICAgICAgICAgICAgLy8gdGlwOiB3YXJiYW5kLWludGVsLXRoaWVm"
    "IOKAlCBoaXJlIHJldmVhbCBkb2VzIE5PVCBmcmVlLXVubG9jayBTY291dCAvIGludGVsIChnYXRlcyBtYXRjaCBjaHVyY2gpLgogICAgICAgICAgICBpZiAo"
    "cHJvY2VkdXJhbFJvdXRpbmUgIT0gbnVsbCkgU3RvcENvcm91dGluZShwcm9jZWR1cmFsUm91dGluZSk7CiAgICAgICAgICAgIHByb2NlZHVyYWxSb3V0aW5l"
    "ID0gU3RhcnRDb3JvdXRpbmUoUmVjcnVpdFJldmVhbFJvdXRpbmUoKSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFVwZGF0ZSgpCiAgICAgICAgewogICAg"
    "ICAgICAgICBpZiAoIWJhc2VDYXB0dXJlZCkgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAgaWYgKHBsYXlpbmdSZXZlYWwpIHJldHVybjsKICAgICAgICAg"
    "ICAgc3RhdGVUaW1lICs9IFRpbWUudW5zY2FsZWREZWx0YVRpbWU7CiAgICAgICAgICAgIGlmIChzdGF0ZSA9PSBBbmltU3RhdGUuSWRsZSkKICAgICAgICAg"
    "ICAgICAgIFRpY2tJZGxlKHN0YXRlVGltZSArIHN0YXJ0T2Zmc2V0KTsKICAgICAgICAgICAgZWxzZSBpZiAoSGFzTXVsdGlGcmFtZUZvcihzdGF0ZSkpCiAg"
    "ICAgICAgICAgICAgICBUaWNrQ2xpcFN0YXRlKHN0YXRlLCBzdGF0ZVRpbWUpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBUaWNrSWRsZShmbG9hdCB0KQog"
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKHBvc2VNdWx0aSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gU2luZ2xlIFNwcml0ZSBjYXRlZ29y"
    "eSBjbGlwIG9uIGJvZHkgb25seS4KICAgICAgICAgICAgICAgIEFwcGx5Q2xpcEZyYW1lKHBvc2VDbGlwLCBwb3NlTXVsdGksIDAsIHQpOwogICAgICAgICAg"
    "ICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gUHJvY2VkdXJhbCBicmVhdGggYm9iIDEuMCDihpQgMS4wMwog"
    "ICAgICAgICAgICAgICAgZmxvYXQgYm9iID0gMWYgKyAwLjAzZiAqIE1hdGhmLlNpbih0ICogMi4yZik7CiAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9j"
    "YWxTY2FsZSA9IG5ldyBWZWN0b3IzKGJhc2VTY2FsZS54LCBiYXNlU2NhbGUueSAqIGJvYiwgYmFzZVNjYWxlLnopOwogICAgICAgICAgICB9CiAgICAgICAg"
    "fQoKICAgICAgICB2b2lkIFRpY2tDbGlwU3RhdGUoQW5pbVN0YXRlIHMsIGZsb2F0IHQpCiAgICAgICAgewogICAgICAgICAgICBzdHJpbmcgbmFtZSA9IENs"
    "aXBOYW1lKHMpOwogICAgICAgICAgICB2YXIgcCA9IEZpbmRTcHJpdGVDbGlwKG5hbWUpID8/IHBvc2VDbGlwOwogICAgICAgICAgICAvLyB0aXA6IGFyY2hp"
    "dGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zIOKAlCBhbGxvdyAxLWZyYW1lIEF0dGFjay9EZWZlbmQgaG9sZHMuCiAgICAgICAgICAgIEFwcGx5Q2xpcEZyYW1l"
    "KHAsIHAgIT0gbnVsbCAmJiBwLkZyYW1lQ291bnQgPiAwLCAwLCB0KTsKICAgICAgICAgICAgZmxvYXQgZHVyID0gRXN0aW1hdGVDbGlwRHVyYXRpb24ocCk7"
    "CiAgICAgICAgICAgIGlmICghSXNMb29waW5nKHMpICYmIHQgPj0gZHVyKQogICAgICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAg"
    "fQoKICAgICAgICBJRW51bWVyYXRvciBQcm9jZWR1cmFsUm91dGluZShBbmltU3RhdGUgcykKICAgICAgICB7CiAgICAgICAgICAgIHN3aXRjaCAocykKICAg"
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgY2FzZSBBbmltU3RhdGUuQXR0YWNrOgogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIC8v"
    "IEx1bmdlIHRvd2FyZCBvcHBvbmVudDogZ29vZCAoK3NjYWxlLnggZWFzdCkg4oaSICtYOyBldmlsICjiiJJzY2FsZS54KSDihpIg4oiSWC4KICAgICAgICAg"
    "ICAgICAgICAgICAvLyB0aXA6IGZpeC1zZXBhcmF0ZS1nb29kLWV2aWwtZmFjaW5nCiAgICAgICAgICAgICAgICAgICAgZmxvYXQgZmFjaW5nID0gTWF0aGYu"
    "U2lnbihiYXNlU2NhbGUueCk7CiAgICAgICAgICAgICAgICAgICAgaWYgKE1hdGhmLkFwcHJveGltYXRlbHkoZmFjaW5nLCAwZikpIGZhY2luZyA9IDFmOwog"
    "ICAgICAgICAgICAgICAgICAgIGZsb2F0IGx1bmdlZCA9IHVpTW9kZSA/IDE4ZiA6IDAuMzVmOwogICAgICAgICAgICAgICAgICAgIFZlY3RvcjMgcGVhayA9"
    "IGJhc2VMb2NhbFBvcyArIG5ldyBWZWN0b3IzKGZhY2luZyAqIGx1bmdlZCwgMGYsIDBmKTsKICAgICAgICAgICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAg"
    "ICAgICAgICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjFmKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3Jt"
    "LmxvY2FsUG9zaXRpb24gPSBWZWN0b3IzLkxlcnAoYmFzZUxvY2FsUG9zLCBwZWFrLCB0IC8gMC4xZik7CiAgICAgICAgICAgICAgICAgICAgICAgIHQgKz0g"
    "VGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAg"
    "ICAgICAgICAgICB0ID0gMGY7CiAgICAgICAgICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjEyZikKICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAg"
    "ICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gVmVjdG9yMy5MZXJwKHBlYWssIGJhc2VMb2NhbFBvcywgdCAvIDAuMTJmKTsKICAgICAg"
    "ICAgICAgICAgICAgICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAg"
    "ICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gYmFzZUxvY2FsUG9zOwogICAgICAgICAgICAgICAg"
    "ICAgIFBsYXkoQW5pbVN0YXRlLklkbGUpOwogICAgICAgICAgICAgICAgICAgIGJyZWFrOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgY2Fz"
    "ZSBBbmltU3RhdGUuSGl0OgogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIEZsYXNoTGF5ZXJzKENvbG9yLndoaXRlKTsKICAgICAgICAg"
    "ICAgICAgICAgICBmbG9hdCBmYWNpbmdIaXQgPSBNYXRoZi5TaWduKGJhc2VTY2FsZS54KTsKICAgICAgICAgICAgICAgICAgICBpZiAoTWF0aGYuQXBwcm94"
    "aW1hdGVseShmYWNpbmdIaXQsIDBmKSkgZmFjaW5nSGl0ID0gMWY7CiAgICAgICAgICAgICAgICAgICAgVmVjdG9yMyBrbm9jayA9IGJhc2VMb2NhbFBvcyAr"
    "IG5ldyBWZWN0b3IzKGZhY2luZ0hpdCAqICh1aU1vZGUgPyAtMTBmIDogLTAuMmYpLCAwZiwgMGYpOwogICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5s"
    "b2NhbFBvc2l0aW9uID0ga25vY2s7CiAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG5ldyBXYWl0Rm9yU2Vjb25kcygwLjA3Zik7CiAgICAgICAg"
    "ICAgICAgICAgICAgUmVzdG9yZUxheWVyQ29sb3JzKCk7CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICAgICAgICAgIHdo"
    "aWxlICh0IDwgMC4xMmYpCiAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IFZl"
    "Y3RvcjMuTGVycChrbm9jaywgYmFzZUxvY2FsUG9zLCB0IC8gMC4xMmYpOwogICAgICAgICAgICAgICAgICAgICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwog"
    "ICAgICAgICAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgdHJhbnNm"
    "b3JtLmxvY2FsUG9zaXRpb24gPSBiYXNlTG9jYWxQb3M7CiAgICAgICAgICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAgICAgICAg"
    "ICAgICAgYnJlYWs7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBjYXNlIEFuaW1TdGF0ZS5EZWF0aDoKICAgICAgICAgICAgICAgIHsKICAg"
    "ICAgICAgICAgICAgICAgICBTcGF3bkJ1cnN0KG5ldyBDb2xvcigwLjdmLCAwLjc1ZiwgMC44NWYsIDFmKSwgMTApOwogICAgICAgICAgICAgICAgICAgIGZs"
    "b2F0IHQgPSAwZjsKICAgICAgICAgICAgICAgICAgICBRdWF0ZXJuaW9uIHN0YXJ0ID0gdHJhbnNmb3JtLmxvY2FsUm90YXRpb247CiAgICAgICAgICAgICAg"
    "ICAgICAgUXVhdGVybmlvbiB0aWx0ID0gUXVhdGVybmlvbi5FdWxlcigwZiwgMGYsIHVpTW9kZSA/IC0yOGYgOiAtNDBmKTsKICAgICAgICAgICAgICAgICAg"
    "ICB3aGlsZSAodCA8IDAuMzVmKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgZmxvYXQgdSA9IHQgLyAwLjM1ZjsKICAg"
    "ICAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUm90YXRpb24gPSBRdWF0ZXJuaW9uLlNsZXJwKHN0YXJ0LCB0aWx0LCB1KTsKICAgICAgICAg"
    "ICAgICAgICAgICAgICAgU2V0TGF5ZXJzQWxwaGEoMWYgLSB1KTsKICAgICAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBWZWN0"
    "b3IzLkxlcnAoYmFzZVNjYWxlLCBiYXNlU2NhbGUgKiAwLjg1ZiwgdSk7CiAgICAgICAgICAgICAgICAgICAgICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAg"
    "ICAgICAgICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAgICBTZXRMYXll"
    "cnNBbHBoYSgwZik7CiAgICAgICAgICAgICAgICAgICAgYnJlYWs7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBkZWZhdWx0OgogICAgICAg"
    "ICAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRlLklkbGUpOwogICAgICAgICAgICAgICAgICAgIGJyZWFrOwogICAgICAgICAgICB9CiAgICAgICAgICAgIHBy"
    "b2NlZHVyYWxSb3V0aW5lID0gbnVsbDsKICAgICAgICB9CgogICAgICAgIElFbnVtZXJhdG9yIFJlY3J1aXRSZXZlYWxSb3V0aW5lKCkKICAgICAgICB7CiAg"
    "ICAgICAgICAgIHBsYXlpbmdSZXZlYWwgPSB0cnVlOwogICAgICAgICAgICBTcGF3bkdvbGRDb2luQnVyc3QoKTsKICAgICAgICAgICAgZmxvYXQgdCA9IDBm"
    "OwogICAgICAgICAgICBDb2xvciBmcm9tID0gVW5zY291dGVkVGludDsKICAgICAgICAgICAgQ29sb3IgdG8gPSBDb2xvci53aGl0ZTsKICAgICAgICAgICAg"
    "VmVjdG9yMyBwb3AgPSBiYXNlU2NhbGUgKiAxLjA4ZjsKICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjI4ZikKICAgICAgICAgICAgewogICAgICAgICAgICAg"
    "ICAgZmxvYXQgdSA9IHQgLyAwLjI4ZjsKICAgICAgICAgICAgICAgIE11bHRpcGx5TGF5ZXJUaW50cyhDb2xvci5MZXJwKGZyb20sIHRvLCB1KSk7CiAgICAg"
    "ICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IFZlY3RvcjMuTGVycChiYXNlU2NhbGUsIHBvcCwgTWF0aGYuU2luKHUgKiBNYXRoZi5QSSkpOwog"
    "ICAgICAgICAgICAgICAgdCArPSBUaW1lLnVuc2NhbGVkRGVsdGFUaW1lOwogICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAg"
    "IH0KICAgICAgICAgICAgTXVsdGlwbHlMYXllclRpbnRzKENvbG9yLndoaXRlKTsKICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBiYXNlU2Nh"
    "bGU7CiAgICAgICAgICAgIHBsYXlpbmdSZXZlYWwgPSBmYWxzZTsKICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBudWxsOwogICAgICAgICAgICBQ"
    "bGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgUmVzb2x2ZUNsaXBzKCkKICAgICAgICB7CiAgICAgICAgICAgIC8vIHRpcDog"
    "YXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHByZWZlciBwZXItc3ByaXRlIGlkbGUgd2hlbiBib3VuZDsgZWxzZSBsaWJyYXJ5LgogICAgICAg"
    "ICAgICAvLyB0aXA6IHRhYjYtYmF0dGxlLXRva2VuLWxvY2sg4oCUIGJhdHRsZSBhY3RvcnMgc2V0IGxpYnJhcnk9bnVsbDsgcGV3cyBtYXkgc3RpbGwgdXNl"
    "IGxpYnJhcnkgSWRsZS4KICAgICAgICAgICAgcG9zZUNsaXAgPSBib3VuZElkbGVDbGlwICE9IG51bGwgJiYgYm91bmRJZGxlQ2xpcC5GcmFtZUNvdW50ID4g"
    "MAogICAgICAgICAgICAgICAgPyBib3VuZElkbGVDbGlwCiAgICAgICAgICAgICAgICA6IEZpbmRTcHJpdGVDbGlwKFNwcml0ZUFuaW1DbGlwLklkbGUpOwog"
    "ICAgICAgICAgICBwb3NlTXVsdGkgPSBwb3NlQ2xpcCAhPSBudWxsICYmIHBvc2VDbGlwLkZyYW1lQ291bnQgPiAxOwogICAgICAgIH0KCiAgICAgICAgU3By"
    "aXRlQW5pbUNsaXAgRmluZFNwcml0ZUNsaXAoc3RyaW5nIGNsaXBOYW1lKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHN0cmluZy5Jc051bGxPckVtcHR5"
    "KGNsaXBOYW1lKSkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIGV4YWN0LXNwcml0"
    "ZSBvdmVycmlkZXMgYmVhdCBnbG9iYWwgbGlicmFyeSBjbGlwcy4KICAgICAgICAgICAgaWYgKHN0cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFuaW1D"
    "bGlwLkF0dGFjaywgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3JlQ2FzZSkKICAgICAgICAgICAgICAgICYmIGJvdW5kQXR0YWNrQ2xpcCAhPSBudWxs"
    "ICYmIGJvdW5kQXR0YWNrQ2xpcC5GcmFtZUNvdW50ID4gMCkKICAgICAgICAgICAgICAgIHJldHVybiBib3VuZEF0dGFja0NsaXA7CiAgICAgICAgICAgIGlm"
    "ICgoc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNsaXAuSGl0LCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKQogICAgICAg"
    "ICAgICAgICAgIHx8IHN0cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFuaW1DbGlwLkRlZmVuZCwgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3Jl"
    "Q2FzZSkpCiAgICAgICAgICAgICAgICAmJiBib3VuZERlZmVuZENsaXAgIT0gbnVsbCAmJiBib3VuZERlZmVuZENsaXAuRnJhbWVDb3VudCA+IDApCiAgICAg"
    "ICAgICAgICAgICByZXR1cm4gYm91bmREZWZlbmRDbGlwOwogICAgICAgICAgICBpZiAoc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNsaXAu"
    "SWRsZSwgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3JlQ2FzZSkKICAgICAgICAgICAgICAgICYmIGJvdW5kSWRsZUNsaXAgIT0gbnVsbCAmJiBib3Vu"
    "ZElkbGVDbGlwLkZyYW1lQ291bnQgPiAwKQogICAgICAgICAgICAgICAgcmV0dXJuIGJvdW5kSWRsZUNsaXA7CiAgICAgICAgICAgIGlmIChsaWJyYXJ5ID09"
    "IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICB2YXIgZnJvbUxpYiA9IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJTcHJpdGUiLCBjbGlwTmFtZSkKICAg"
    "ICAgICAgICAgICAgICAgICAgICAgICA/PyBsaWJyYXJ5LkZpbmRBbmltQ2xpcCgiUG9zZSIsIGNsaXBOYW1lKTsKICAgICAgICAgICAgLy8gRGVmZW5kIGJp"
    "bmRpbmdzIGFsc28gYW5zd2VyIEhpdCBsb29rdXBzIHdoZW4gbGlicmFyeSBvbmx5IGhhcyBIaXQuCiAgICAgICAgICAgIGlmIChmcm9tTGliID09IG51bGwK"
    "ICAgICAgICAgICAgICAgICYmIHN0cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFuaW1DbGlwLkhpdCwgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdu"
    "b3JlQ2FzZSkpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZyb21MaWIgPSBsaWJyYXJ5LkZpbmRBbmltQ2xpcCgiU3ByaXRlIiwgU3ByaXRlQW5p"
    "bUNsaXAuRGVmZW5kKQogICAgICAgICAgICAgICAgICAgICAgICAgID8/IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJQb3NlIiwgU3ByaXRlQW5pbUNsaXAuRGVm"
    "ZW5kKTsKICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1cm4gZnJvbUxpYjsKICAgICAgICB9CgogICAgICAgIGJvb2wgSGFzTXVsdGlGcmFtZUZvcihB"
    "bmltU3RhdGUgcykKICAgICAgICB7CiAgICAgICAgICAgIHZhciBwID0gRmluZFNwcml0ZUNsaXAoQ2xpcE5hbWUocykpOwogICAgICAgICAgICAvLyBTaW5n"
    "bGUtZnJhbWUgQXR0YWNrL0RlZmVuZCBzdGlsbCBjb3VudHMg4oCUIHByb2NlZHVyYWwgbHVuZ2Ugb25seSB3aGVuIHVuYm91bmQuCiAgICAgICAgICAgIGlm"
    "IChzID09IEFuaW1TdGF0ZS5BdHRhY2sgfHwgcyA9PSBBbmltU3RhdGUuSGl0KQogICAgICAgICAgICAgICAgcmV0dXJuIHAgIT0gbnVsbCAmJiBwLkZyYW1l"
    "Q291bnQgPiAwOwogICAgICAgICAgICByZXR1cm4gcCAhPSBudWxsICYmIHAuRnJhbWVDb3VudCA+IDE7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgc3Ry"
    "aW5nIENsaXBOYW1lKEFuaW1TdGF0ZSBzKSA9PiBzIHN3aXRjaAogICAgICAgIHsKICAgICAgICAgICAgQW5pbVN0YXRlLkF0dGFjayA9PiBTcHJpdGVBbmlt"
    "Q2xpcC5BdHRhY2ssCiAgICAgICAgICAgIEFuaW1TdGF0ZS5IaXQgPT4gU3ByaXRlQW5pbUNsaXAuSGl0LAogICAgICAgICAgICBBbmltU3RhdGUuRGVhdGgg"
    "PT4gU3ByaXRlQW5pbUNsaXAuRGVhdGgsCiAgICAgICAgICAgIF8gPT4gU3ByaXRlQW5pbUNsaXAuSWRsZQogICAgICAgIH07CgogICAgICAgIHN0YXRpYyBi"
    "b29sIElzTG9vcGluZyhBbmltU3RhdGUgcykgPT4gcyA9PSBBbmltU3RhdGUuSWRsZTsKCiAgICAgICAgc3RhdGljIGZsb2F0IEVzdGltYXRlQ2xpcER1cmF0"
    "aW9uKHBhcmFtcyBTcHJpdGVBbmltQ2xpcFtdIGNsaXBzKQogICAgICAgIHsKICAgICAgICAgICAgZmxvYXQgYmVzdCA9IDAuMjVmOwogICAgICAgICAgICBm"
    "b3JlYWNoICh2YXIgYyBpbiBjbGlwcykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgaWYgKGMgPT0gbnVsbCB8fCBjLkZyYW1lQ291bnQgPD0gMCkg"
    "Y29udGludWU7CiAgICAgICAgICAgICAgICBmbG9hdCBkID0gYy5GcmFtZUNvdW50IC8gTWF0aGYuTWF4KDAuMWYsIGMuZnJhbWVzUGVyU2Vjb25kKTsKICAg"
    "ICAgICAgICAgICAgIGlmIChkID4gYmVzdCkgYmVzdCA9IGQ7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcmV0dXJuIGJlc3Q7CiAgICAgICAgfQoKICAg"
    "ICAgICB2b2lkIEFwcGx5Q2xpcEZyYW1lKFNwcml0ZUFuaW1DbGlwIGNsaXAsIGJvb2wgbXVsdGksIGludCBsYXllciwgZmxvYXQgdCkKICAgICAgICB7CiAg"
    "ICAgICAgICAgIGlmICghbXVsdGkgfHwgY2xpcCA9PSBudWxsIHx8IGNsaXAuRnJhbWVDb3VudCA9PSAwKSByZXR1cm47CiAgICAgICAgICAgIGludCBmcmFt"
    "ZSA9IE1hdGhmLkZsb29yVG9JbnQodCAqIE1hdGhmLk1heCgwLjFmLCBjbGlwLmZyYW1lc1BlclNlY29uZCkpOwogICAgICAgICAgICBpZiAoY2xpcC5sb29w"
    "KSBmcmFtZSAlPSBjbGlwLkZyYW1lQ291bnQ7CiAgICAgICAgICAgIGVsc2UgZnJhbWUgPSBNYXRoZi5NaW4oZnJhbWUsIGNsaXAuRnJhbWVDb3VudCAtIDEp"
    "OwogICAgICAgICAgICBTcHJpdGUgc3AgPSBjbGlwLkZyYW1lQXQoZnJhbWUpOwogICAgICAgICAgICBTZXRMYXllclNwcml0ZShsYXllciwgc3ApOwogICAg"
    "ICAgIH0KCiAgICAgICAgdm9pZCBTZXRMYXllclNwcml0ZShpbnQgbGF5ZXIsIFNwcml0ZSBzcCkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzcCA9PSBu"
    "dWxsKSByZXR1cm47CiAgICAgICAgICAgIC8vIFN0YWdlTGF5b3V0IGFzc2lnbi1vbmx5IHBld3M6IG5ldmVyIHJlLXBhaW50IGJvZHkgZnJvbSBsaWJyYXJ5"
    "IGNsaXBzLgogICAgICAgICAgICBpZiAobG9ja0JvZHlTcHJpdGUgJiYgbGF5ZXIgPT0gMCkgcmV0dXJuOwogICAgICAgICAgICBpZiAodWlNb2RlKQogICAg"
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICBJbWFnZSBpbWcgPSBMYXllckltYWdlKGxheWVyKTsKICAgICAgICAgICAgICAgIGlmIChpbWcgIT0gbnVsbCkg"
    "eyBpbWcuc3ByaXRlID0gc3A7IGltZy5lbmFibGVkID0gdHJ1ZTsgfQogICAgICAgICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAg"
    "ICAgICAgICAgICAgU3ByaXRlUmVuZGVyZXIgc3IgPSBMYXllclNyKGxheWVyKTsKICAgICAgICAgICAgICAgIGlmIChzciAhPSBudWxsKSB7IHNyLnNwcml0"
    "ZSA9IHNwOyBzci5lbmFibGVkID0gdHJ1ZTsgfQogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBJbWFnZSBMYXllckltYWdlKGludCBpKSA9PiBp"
    "IHN3aXRjaCB7IDAgPT4gYm9keUltZywgMSA9PiBvdXRmaXRJbWcsIDIgPT4gaGVhZEltZywgMyA9PiBwcm9wSW1nLCBfID0+IG51bGwgfTsKICAgICAgICBT"
    "cHJpdGVSZW5kZXJlciBMYXllclNyKGludCBpKSA9PiBpIHN3aXRjaCB7IDAgPT4gYm9keVNyLCAxID0+IG91dGZpdFNyLCAyID0+IGhlYWRTciwgMyA9PiBw"
    "cm9wU3IsIF8gPT4gbnVsbCB9OwoKICAgICAgICB2b2lkIENhcHR1cmVCYXNlKCkKICAgICAgICB7CiAgICAgICAgICAgIGJhc2VTY2FsZSA9IHRyYW5zZm9y"
    "bS5sb2NhbFNjYWxlOwogICAgICAgICAgICBpZiAoYmFzZVNjYWxlID09IFZlY3RvcjMuemVybykgYmFzZVNjYWxlID0gVmVjdG9yMy5vbmU7CiAgICAgICAg"
    "ICAgIGJhc2VMb2NhbFBvcyA9IHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uOwogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IDQ7IGkrKykKICAgICAg"
    "ICAgICAgICAgIGxheWVyQmFzZUNvbG9yc1tpXSA9IFJlYWRMYXllckNvbG9yKGkpOwogICAgICAgICAgICBiYXNlQ2FwdHVyZWQgPSB0cnVlOwogICAgICAg"
    "IH0KCiAgICAgICAgQ29sb3IgUmVhZExheWVyQ29sb3IoaW50IGkpCiAgICAgICAgewogICAgICAgICAgICBpZiAodWlNb2RlKQogICAgICAgICAgICB7CiAg"
    "ICAgICAgICAgICAgICB2YXIgaW1nID0gTGF5ZXJJbWFnZShpKTsKICAgICAgICAgICAgICAgIHJldHVybiBpbWcgIT0gbnVsbCA/IGltZy5jb2xvciA6IENv"
    "bG9yLndoaXRlOwogICAgICAgICAgICB9CiAgICAgICAgICAgIHZhciBzciA9IExheWVyU3IoaSk7CiAgICAgICAgICAgIHJldHVybiBzciAhPSBudWxsID8g"
    "c3IuY29sb3IgOiBDb2xvci53aGl0ZTsKICAgICAgICB9CgogICAgICAgIHZvaWQgV3JpdGVMYXllckNvbG9yKGludCBpLCBDb2xvciBjKQogICAgICAgIHsK"
    "ICAgICAgICAgICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGltZyA9IExheWVySW1hZ2UoaSk7CiAgICAgICAgICAg"
    "ICAgICBpZiAoaW1nICE9IG51bGwpIGltZy5jb2xvciA9IGM7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAg"
    "ICAgICAgICB2YXIgc3IgPSBMYXllclNyKGkpOwogICAgICAgICAgICAgICAgaWYgKHNyICE9IG51bGwpIHNyLmNvbG9yID0gYzsKICAgICAgICAgICAgfQog"
    "ICAgICAgIH0KCiAgICAgICAgdm9pZCBBcHBseVVuc2NvdXRlZFRpbnQoYm9vbCBpbW1lZGlhdGUpCiAgICAgICAgewogICAgICAgICAgICBib29sIHNjb3V0"
    "ZWQgPSBib3VuZFJlY3J1aXQgPT0gbnVsbAogICAgICAgICAgICAgICAgICAgICAgICAgICB8fCBib3VuZFJlY3J1aXQuaXNTY291dGVkCiAgICAgICAgICAg"
    "ICAgICAgICAgICAgICAgIHx8IGJvdW5kUmVjcnVpdC5pbnRlbFRpZXJVbmxvY2tlZCA+PSAxOwogICAgICAgICAgICBDb2xvciB0aW50ID0gc2NvdXRlZCA/"
    "IENvbG9yLndoaXRlIDogVW5zY291dGVkVGludDsKICAgICAgICAgICAgaWYgKGltbWVkaWF0ZSkgTXVsdGlwbHlMYXllclRpbnRzKHRpbnQpOwogICAgICAg"
    "IH0KCiAgICAgICAgdm9pZCBNdWx0aXBseUxheWVyVGludHMoQ29sb3IgdGludCkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwg"
    "NDsgaSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBDb2xvciBiYXNlQyA9IGxheWVyQmFzZUNvbG9yc1tpXTsKICAgICAgICAgICAgICAgIGlm"
    "IChiYXNlQy5hIDw9IDAuMDFmICYmIHVpTW9kZSkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAvLyBLZWVwIGRpc2FibGVkIGxheWVy"
    "cyB1bnRvdWNoZWQuCiAgICAgICAgICAgICAgICAgICAgdmFyIGltZyA9IExheWVySW1hZ2UoaSk7CiAgICAgICAgICAgICAgICAgICAgaWYgKGltZyA9PSBu"
    "dWxsIHx8ICFpbWcuZW5hYmxlZCkgY29udGludWU7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBDb2xvciBjID0gYmFzZUM7CiAgICAgICAg"
    "ICAgICAgICBjLnIgPSBiYXNlQy5yICogdGludC5yOwogICAgICAgICAgICAgICAgYy5nID0gYmFzZUMuZyAqIHRpbnQuZzsKICAgICAgICAgICAgICAgIGMu"
    "YiA9IGJhc2VDLmIgKiB0aW50LmI7CiAgICAgICAgICAgICAgICBXcml0ZUxheWVyQ29sb3IoaSwgYyk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAg"
    "ICAgIHZvaWQgRmxhc2hMYXllcnMoQ29sb3IgZmxhc2gpCiAgICAgICAgewogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IDQ7IGkrKykgV3JpdGVM"
    "YXllckNvbG9yKGksIGZsYXNoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgUmVzdG9yZUxheWVyQ29sb3JzKCkKICAgICAgICB7CiAgICAgICAgICAgIGZv"
    "ciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKSBXcml0ZUxheWVyQ29sb3IoaSwgbGF5ZXJCYXNlQ29sb3JzW2ldKTsKICAgICAgICAgICAgQXBwbHlVbnNjb3V0"
    "ZWRUaW50KGltbWVkaWF0ZTogdHJ1ZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFNldExheWVyc0FscGhhKGZsb2F0IGEpCiAgICAgICAgewogICAgICAg"
    "ICAgICBmb3IgKGludCBpID0gMDsgaSA8IDQ7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgQ29sb3IgYyA9IFJlYWRMYXllckNvbG9yKGkp"
    "OwogICAgICAgICAgICAgICAgYy5hID0gYSAqIGxheWVyQmFzZUNvbG9yc1tpXS5hOwogICAgICAgICAgICAgICAgV3JpdGVMYXllckNvbG9yKGksIGMpOwog"
    "ICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICB2b2lkIFNwYXduR29sZENvaW5CdXJzdCgpCiAgICAgICAgewogICAgICAgICAgICBTcGF3bkJ1cnN0"
    "KG5ldyBDb2xvcigxZiwgMC44NGYsIDAuMmYsIDFmKSwgMTQpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBTcGF3bkJ1cnN0KENvbG9yIGNvbG9yLCBpbnQg"
    "Y291bnQpCiAgICAgICAgewogICAgICAgICAgICB2YXIgcm9vdCA9IG5ldyBHYW1lT2JqZWN0KCJES19GWF9CdXJzdCIpOwogICAgICAgICAgICByb290LnRy"
    "YW5zZm9ybS5TZXRQYXJlbnQodHJhbnNmb3JtLnBhcmVudCAhPSBudWxsID8gdHJhbnNmb3JtLnBhcmVudCA6IHRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAg"
    "ICAgICBpZiAodWlNb2RlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgcnQgPSByb290LkFkZENvbXBvbmVudDxSZWN0VHJhbnNmb3JtPigp"
    "OwogICAgICAgICAgICAgICAgdmFyIHNlbGZSdCA9IHRyYW5zZm9ybSBhcyBSZWN0VHJhbnNmb3JtOwogICAgICAgICAgICAgICAgaWYgKHNlbGZSdCAhPSBu"
    "dWxsKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHJ0LmFuY2hvck1pbiA9IHNlbGZSdC5hbmNob3JNaW47CiAgICAgICAgICAgICAg"
    "ICAgICAgcnQuYW5jaG9yTWF4ID0gc2VsZlJ0LmFuY2hvck1heDsKICAgICAgICAgICAgICAgICAgICBydC5waXZvdCA9IHNlbGZSdC5waXZvdDsKICAgICAg"
    "ICAgICAgICAgICAgICBydC5hbmNob3JlZFBvc2l0aW9uID0gc2VsZlJ0LmFuY2hvcmVkUG9zaXRpb247CiAgICAgICAgICAgICAgICAgICAgcnQuc2l6ZURl"
    "bHRhID0gc2VsZlJ0LnNpemVEZWx0YTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAg"
    "ICAgICAgICAgICAgIHJvb3QudHJhbnNmb3JtLnBvc2l0aW9uID0gdHJhbnNmb3JtLnBvc2l0aW9uOwogICAgICAgICAgICB9CgogICAgICAgICAgICBmb3Ig"
    "KGludCBpID0gMDsgaSA8IGNvdW50OyBpKyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBnbyA9IG5ldyBHYW1lT2JqZWN0KCJwIiwgdHlw"
    "ZW9mKFJlY3RUcmFuc2Zvcm0pKTsKICAgICAgICAgICAgICAgIGdvLnRyYW5zZm9ybS5TZXRQYXJlbnQocm9vdC50cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAg"
    "ICAgICAgICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFyIGltZyA9IGdvLkFkZENvbXBvbmVudDxJbWFn"
    "ZT4oKTsKICAgICAgICAgICAgICAgICAgICBpbWcuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAgICAgICAgICBpbWcucmF5Y2FzdFRhcmdldCA9IGZhbHNl"
    "OwogICAgICAgICAgICAgICAgICAgIHZhciBydCA9IGdvLkdldENvbXBvbmVudDxSZWN0VHJhbnNmb3JtPigpOwogICAgICAgICAgICAgICAgICAgIHJ0LnNp"
    "emVEZWx0YSA9IG5ldyBWZWN0b3IyKDZmLCA2Zik7CiAgICAgICAgICAgICAgICAgICAgcnQuYW5jaG9yZWRQb3NpdGlvbiA9IFZlY3RvcjIuemVybzsKICAg"
    "ICAgICAgICAgICAgICAgICBTdGFydENvcm91dGluZShCdXJzdFBhcnRpY2xlVUkocnQsIFVuaXR5RW5naW5lLlJhbmRvbS5pbnNpZGVVbml0Q2lyY2xlLm5v"
    "cm1hbGl6ZWQgKiBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMjRmLCA3MGYpKSk7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBlbHNlCiAg"
    "ICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFyIHNyID0gZ28uQWRkQ29tcG9uZW50PFNwcml0ZVJlbmRlcmVyPigpOwogICAgICAgICAg"
    "ICAgICAgICAgIHNyLmNvbG9yID0gY29sb3I7CiAgICAgICAgICAgICAgICAgICAgc3Iuc3ByaXRlID0gU29mdFF1YWQoKTsKICAgICAgICAgICAgICAgICAg"
    "ICBzci5zb3J0aW5nT3JkZXIgPSAyMDA7CiAgICAgICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBWZWN0b3IzLm9uZSAqIDAuMTJm"
    "OwogICAgICAgICAgICAgICAgICAgIFN0YXJ0Q29yb3V0aW5lKEJ1cnN0UGFydGljbGVXb3JsZChnby50cmFuc2Zvcm0sIFVuaXR5RW5naW5lLlJhbmRvbS5p"
    "bnNpZGVVbml0Q2lyY2xlLm5vcm1hbGl6ZWQgKiBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMC40ZiwgMS4yZikpKTsKICAgICAgICAgICAgICAgIH0KICAg"
    "ICAgICAgICAgfQogICAgICAgICAgICBEZXN0cm95KHJvb3QsIDAuODVmKTsKICAgICAgICB9CgogICAgICAgIElFbnVtZXJhdG9yIEJ1cnN0UGFydGljbGVV"
    "SShSZWN0VHJhbnNmb3JtIHJ0LCBWZWN0b3IyIHZlbCkKICAgICAgICB7CiAgICAgICAgICAgIGZsb2F0IHQgPSAwZjsKICAgICAgICAgICAgdmFyIGltZyA9"
    "IHJ0LkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjU1ZiAmJiBydCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAg"
    "ICAgICAgICAgICBydC5hbmNob3JlZFBvc2l0aW9uICs9IHZlbCAqIFRpbWUudW5zY2FsZWREZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB2ZWwgKj0gMC45"
    "MmY7CiAgICAgICAgICAgICAgICBpZiAoaW1nICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFyIGMgPSBpbWcuY29s"
    "b3I7CiAgICAgICAgICAgICAgICAgICAgYy5hID0gMWYgLSB0IC8gMC41NWY7CiAgICAgICAgICAgICAgICAgICAgaW1nLmNvbG9yID0gYzsKICAgICAgICAg"
    "ICAgICAgIH0KICAgICAgICAgICAgICAgIHQgKz0gVGltZS51bnNjYWxlZERlbHRhVGltZTsKICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwog"
    "ICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBJRW51bWVyYXRvciBCdXJzdFBhcnRpY2xlV29ybGQoVHJhbnNmb3JtIHRyLCBWZWN0b3IyIHZlbCkK"
    "ICAgICAgICB7CiAgICAgICAgICAgIGZsb2F0IHQgPSAwZjsKICAgICAgICAgICAgdmFyIHNyID0gdHIuR2V0Q29tcG9uZW50PFNwcml0ZVJlbmRlcmVyPigp"
    "OwogICAgICAgICAgICBWZWN0b3IzIHYgPSBuZXcgVmVjdG9yMyh2ZWwueCwgdmVsLnksIDBmKTsKICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjU1ZiAmJiB0"
    "ciAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB0ci5wb3NpdGlvbiArPSB2ICogVGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAg"
    "ICB2ICo9IDAuOTJmOwogICAgICAgICAgICAgICAgaWYgKHNyICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFyIGMg"
    "PSBzci5jb2xvcjsKICAgICAgICAgICAgICAgICAgICBjLmEgPSAxZiAtIHQgLyAwLjU1ZjsKICAgICAgICAgICAgICAgICAgICBzci5jb2xvciA9IGM7CiAg"
    "ICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAg"
    "ICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIHN0YXRpYyBTcHJpdGUgc19xdWFkOwogICAgICAgIHN0YXRpYyBTcHJpdGUgU29mdFF1YWQoKQogICAg"
    "ICAgIHsKICAgICAgICAgICAgaWYgKHNfcXVhZCAhPSBudWxsKSByZXR1cm4gc19xdWFkOwogICAgICAgICAgICB2YXIgdGV4ID0gbmV3IFRleHR1cmUyRCg4"
    "LCA4LCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpOwogICAgICAgICAgICB2YXIgcGl4ZWxzID0gbmV3IENvbG9yWzY0XTsKICAgICAgICAgICAgZm9y"
    "IChpbnQgaSA9IDA7IGkgPCA2NDsgaSsrKSBwaXhlbHNbaV0gPSBDb2xvci53aGl0ZTsKICAgICAgICAgICAgdGV4LlNldFBpeGVscyhwaXhlbHMpOwogICAg"
    "ICAgICAgICB0ZXguQXBwbHkoKTsKICAgICAgICAgICAgc19xdWFkID0gU3ByaXRlLkNyZWF0ZSh0ZXgsIG5ldyBSZWN0KDAsIDAsIDgsIDgpLCBuZXcgVmVj"
    "dG9yMigwLjVmLCAwLjVmKSwgOGYpOwogICAgICAgICAgICByZXR1cm4gc19xdWFkOwogICAgICAgIH0KICAgIH0KCn0KCiNpZiBVTklUWV9FRElUT1IKLy8v"
    "IDxzdW1tYXJ5PgovLy8gdGlwOiBmb3JjZS1jaHVyY2gtZW50ZXItaGFyZHdyaXRlIOKAlCBUaXBFc2NhcGUgVGlwTGFkZGVyIC8gUXVpZXQgUmVtYXAgc3lu"
    "YyBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgIC8vLyB0aXA6IGZvcmNlLXN5bmMtdGlwLWxhdGNoIOKAlCBUaXBM"
    "YWRkZXIgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8vIHRpcDogZml4LWNodXJjaC1lbnRlci1yZW1hcC1yZWxvYWQg4oCU"
    "IGRvbWFpbi1yZWxvYWQgUXVpZXQgUmVtYXAgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8vIHRpcDogZml4LWNodXJjaC1z"
    "dGFnZWxheW91dC1yZW1hcCDigJQgUXVpZXQgUmVtYXAgV2FpdEdhdGUgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8vIHRp"
    "cDogZm9yY2UtZW5zdXJlLXdhaXRnYXRlLXF1aWV0IOKAlCBQYXBlckRvbGwgVGlwRXNjYXBlIE9uTG9hZCBESVNBQkxFRCAoRm9yY2VPdmVyd3JpdGUgRklS"
    "U1Qgb24gU3luYykuCi8vLyBQcmlvciBPbkxvYWQgZGVsYXlDYWxsIEVzY2FwZU5vdyAvIHJhd0BtYWluIFdyaXRlQWxsVGV4dCArIFJlZnJlc2ggY2F1c2Vk"
    "IGNvbXBpbGUgdGhyYXNoCi8vLyBhZnRlciAjOTQgZW1wdGllZCBFZGl0b3IgVGlwRXNjYXBlIE9uTG9hZC4gU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNo"
    "ZWQuIE1lbnUgRm9yY2UgU3luYyBvbmx5LgovLy8gPC9zdW1tYXJ5PgpzdGF0aWMgY2xhc3MgRGVtb25LbmlnaHRQYXBlckRvbGxUaXBFc2NhcGVIb29rCnsK"
    "ICAgIFtVbml0eUVkaXRvci5Jbml0aWFsaXplT25Mb2FkTWV0aG9kXQogICAgc3RhdGljIHZvaWQgSG9vaygpCiAgICB7CiAgICAgICAgLy8gSW50ZW50aW9u"
    "YWxseSBlbXB0eSDigJQgdGlwIGZpeC1lbnRlci1jaHVyY2gtZnVsbC1ob3N0cy4KICAgICAgICAvLyBLZWVwIG1ldGhvZCArIGF0dHJpYnV0ZSBzbyBzdGFs"
    "ZSBjb21waWxlZCBob3N0cyBzdGlsbCBiaW5kOyBib2R5IG11c3QgbmV2ZXIgd3JpdGUgLmNzLy5tZXRhLy5hc3NldC4KICAgICAgICAvLyBORVZFUiBFc2Nh"
    "cGVOb3cgLyBEb3dubG9hZFN0cmluZyAvIFdyaXRlQWxsVGV4dCAvIEFzc2V0RGF0YWJhc2UuUmVmcmVzaCBmcm9tIE9uTG9hZCAvIGRlbGF5Q2FsbC4KICAg"
    "ICAgICBVbml0eUVuZ2luZS5EZWJ1Zy5Mb2coCiAgICAgICAgICAgICJbRGVtb25LbmlnaHRdIFBhcGVyRG9sbCBUaXBFc2NhcGUgT25Mb2FkIERJU0FCTEVE"
    "ICh0aXAgZml4LWVudGVyLWNodXJjaC1mdWxsLWhvc3RzKS4gIgogICAgICAgICAgICArICJVc2UgRm9yY2UgU3luYyAvIFRpcCBFc2NhcGUgLyBEaWFnbm9z"
    "ZSBvbmx5LiIpOwogICAgfQp9CiNlbmRpZgo="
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
    if ($written.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $written.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $head.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0) {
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
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read safe-mode-ignore."
exit 0
