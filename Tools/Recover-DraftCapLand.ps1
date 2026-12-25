# Recover DemonKnight tip fight-video-start-order with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip files directly.
param(
    [string]$ProjectRoot = "",
    [string]$Ref = "317ad258a9de4a473f644134b9ae8becb3d24da2"
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 35"
$TipId = "fight-video-start-order"
$FallbackRef = "cursor/fight-video-start-order-6952"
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
            "TryBlockPausedTownAction","draft-cap-land","draft-cap-seat","draft-cap-hire","church-hud-dock","church-select-dock","march-sprite-highlight","sprite-hug-highlight","hud-horizontal","hud-purse-legends","legends-panel","church-alliances-dice","bribe-plus-2g","CurrentBribeBaseFee","no-gold-on-wipe","ComputeLossGoldTotal","ReclaimEarlyStartBonusIfWaveLost","no-gold-bribe-plus-2g","no-gold-bribe-plus-2g-clean-orange","knights-valor","get-hit-slot","peasant-hit-victory","victory-two-cards","victory-battle-layout","panel-cutoff-slowdown","unity-slow-open","safe-mode-ignore","fight-video-start-order","StartBattleAfterVideoReady","battle-visualizer-cs0136","fight-background-video","pew-bookmark","victory-card-text","battle-video-display","fast-force-delete","SettleExperiencedWaveRivalries","EnsureBattleEngineReady")) {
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
        if ($Body.IndexOf("church-hud-dock") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("PaidBribeFee") -lt 0 -or $Body.IndexOf("BribeSurchargeGold") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("FindGetHitSlot") -lt 0 -or $Body.IndexOf("SettleExperiencedWaveRivalries") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("KNIGHT'S VALOR") -lt 0 -or $Body.IndexOf("class BookmarkPewBadge") -lt 0 -or $Body.IndexOf("isBookmarked") -lt 0 -or $Body.IndexOf("class UnitInfoDock") -lt 0 -or $Body.IndexOf("class ChurchStarGlyphs") -lt 0 -or $Body.IndexOf("FaceIsInstalled") -lt 0) {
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
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "fight-video-start-order"') -lt 0) {
        throw "PackageVersion is not fight-video-start-order"
    }
    if ($Rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs") -and ($Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("HasAssignedPackageId") -lt 0 -or $Body.IndexOf("SafeModeArthurianRestore OnLoad skip") -lt 0)) {
        throw "DemonKnightSafeModeCs0260Escape.cs missing unity-slow-open OnLoad skip"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs")) {
        $missing = @()
        if ($Body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0) { $missing += "SpriteIdentityKey" }
        if ($Body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) { $missing += "GetEntityId" }
        if ($Body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("fight-video-start-order", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("fight-background-video", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("pew-bookmark", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-video-display", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("victory-card-text", [StringComparison]::Ordinal) -lt 0) { $missing += "safe-mode-ignore" }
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
        if ($Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VALOR") -lt 0) { throw "PaperDollSeatView.cs missing get-hit-slot pew label" }
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs")) {
        if ($Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
            throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
        }
        if ($Body.IndexOf("IsWarbandFull") -lt 0 -or $Body.IndexOf("IsRecruitLocked") -ge 0) {
            throw "SomersetChurchUI.cs still locks seats or lost the hire cap"
        }
        if ($Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("Knight's Valor") -lt 0 -or $Body.IndexOf("ToggleSelectedBookmark") -lt 0 -or $Body.IndexOf("ShowNegotiateOverlay") -lt 0 -or $Body.IndexOf("EnsureHudGoldLabel") -lt 0 -or $Body.IndexOf("EnsureLegendsHudButton") -lt 0 -or $Body.IndexOf("EnsureRuntimeLegendCodexPanel") -lt 0 -or $Body.IndexOf("ApplyReadableHudText") -lt 0 -or $Body.IndexOf("SelectChurchUnit") -lt 0 -or $Body.IndexOf("DeselectChurchUnit") -lt 0 -or $Body.IndexOf("RelayoutChurchSeatsAfterDock") -lt 0 -or $Body.IndexOf("EnsureRuntimeTavernDicePanel") -lt 0 -or $Body.IndexOf("ApplyUnitInfoDockLayout") -lt 0 -or $Body.IndexOf("Horde Arrives") -lt 0 -or $Body.IndexOf("AllianceColorKey") -lt 0 -or $Body.IndexOf("#C78547") -lt 0 -or $Body.IndexOf('"Legends"') -lt 0) {
            throw "SomersetChurchUI.cs missing get-hit-slot HUD / select / dock markers"
        }
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("EnsureUnitInfoDockBuilt") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("Unit Info: Left  [on]") -lt 0 -or $Body.IndexOf("UnitInfoDock.Bottom") -ge 0)) {
        throw "MainMenuUI.cs missing Left/Right unit info dock"
    }
    if ($Rel.EndsWith("AutoBattlerEngine.cs") -and ($Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("ComputeLossGoldTotal") -lt 0 -or $Body.IndexOf("ReclaimEarlyStartBonusIfWaveLost") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("TriggerHitVisual") -lt 0 -or $Body.IndexOf("TriggerWaveVictoryScreen") -lt 0)) {
        throw "AutoBattlerEngine.cs missing EnsureExists / victory-two-cards"
    }
    if ($Rel.EndsWith("TownSplitUIController.cs") -and ($Body.IndexOf("BindRuntimeDicePanel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0)) {
        throw "TownSplitUIController.cs missing BindRuntimeDicePanel / dice ante / no-gold-bribe-plus-2g markers"
    }
    if ($Rel.EndsWith("TavernDiceMinigame.cs") -and ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0 -or $Body.IndexOf("CurrentAnteGold") -lt 0)) {
        throw "TavernDiceMinigame.cs missing church-alliances-dice ante markers"
    }
    if ($Rel.EndsWith("LegendCodexUI.cs") -and ($Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("RewireLegendsToggleButton") -lt 0 -or $Body.IndexOf("class LegendCodexUI") -lt 0)) {
        throw "LegendCodexUI.cs missing legends-panel toggle markers"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and ($Body.IndexOf("victoryRewardPicked") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("No gold this wave") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0 -or $Body.IndexOf("KeepVictoryCanvasAlive") -lt 0 -or $Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("FitCardHelpScroll") -lt 0)) {
        throw "MerlinResurrectionManager.cs missing victoryRewardPicked / victory-two-cards"
    }
    if ($Rel.EndsWith("DemonKnightCompatApi.cs") -and ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("WaveLossGold = 0") -lt 0)) {
        throw "DemonKnightCompatApi.cs missing no-gold-bribe-plus-2g WaveLossGold 0"
    }
    if ($Rel.EndsWith("WarbandAutosave.cs") -and ($Body.IndexOf("unlockedDraftCap") -lt 0 -or $Body.IndexOf("resolvedRivalUnitIds") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0)) {
        throw "WarbandAutosave.cs missing unlockedDraftCap / resolvedRivalUnitIds / earnedPartyRespect"
    }
    if ($Rel.EndsWith("BattlefieldVisualizer.cs") -and ($Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("PlayHitFlash") -lt 0 -or $Body.IndexOf("ResolveActor") -lt 0 -or $Body.IndexOf("videoNativeW") -lt 0 -or $Body.IndexOf("Battle video first frame") -lt 0 -or $Body.IndexOf("FindBattlefieldArenaIncludingInactive") -lt 0)) {
        throw "BattlefieldVisualizer.cs missing peasant Get Hit actor resolve"
    }
    if ($Rel.EndsWith("UnitVisualActor.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("CombatPresentationSlots.GetHit") -lt 0)) {
        throw "UnitVisualActor.cs missing Get Hit playback"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("battle Block") -lt 0 -or $Body.IndexOf("Combat Timeline") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Get Hit Tab 7 slot"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("DeferredPromoteId") -lt 0 -or $Body.IndexOf("GetEntityId") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing GetEntityId CS0619 fix"
    }
}


function Get-EmbeddedPaperDoll {
    $b64 = @(
    "Ly8gdGlwOiBmaWdodC12aWRlby1zdGFydC1vcmRlciDigJQgTWFyY2ggd2FpdHMgZm9yIHRo",
    "ZSBmaXJzdCBjb3BpZWQgYmF0dGxlIHZpZGVvIGZyYW1lIGJlZm9yZSBjb21iYXQ7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJhdHRsZS12aXN1YWxpemVyLWNz",
    "MDEzNiDigJQgQmF0dGxlZmllbGRWaXN1YWxpemVyIEZpdFN0aWxsQmFja2dyb3VuZFRvVmlk",
    "ZW9QbGFuZSB1c2VzIGRpc3RpbmN0IHZpZGVvTmF0aXZlVy9IIGxvY2FscyBzbyBDUzAxMzYg",
    "ZG9lcyBub3QgYmxvY2sgY29tcGlsZTsgZmlnaHQgdmlkZW8gc3RpbGwgY29waWVzIG9udG8g",
    "YSBTcHJpdGVSZW5kZXJlcjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRp",
    "cDogZmlnaHQtYmFja2dyb3VuZC12aWRlbyDigJQgYmF0dGxlIHZpZGVvIGRyYXdzIG9uIGEg",
    "U3ByaXRlUmVuZGVyZXIgYWJvdmUgdGhlIHN0aWxsIGFuZCBiZWhpbmQgdW5pdHM7IFBsYXkg",
    "c3RhcnRzIGltbWVkaWF0ZWx5OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8g",
    "dGlwOiBwZXctYm9va21hcmsg4oCUIHVuaXQgcGFuZWwgTmVnb3RpYXRlIGJlY29tZXMgQm9v",
    "a21hcms7IGdyZWVuIHBldyBjaXJjbGUgbWFya3MgaW1wb3J0YW50IHJlY3J1aXRzOyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBiYXR0bGUtdmlkZW8tZGlzcGxh",
    "eSDigJQgYmF0dGxlIFJlbmRlclRleHR1cmUgZHJhd3Mgb24gYSB3b3JsZCBSYXdJbWFnZSBh",
    "Ym92ZSB0aGUgc3RpbGwgYW5kIGJlaGluZCB1bml0czsgUHJlcGFyZSB0aGVuIFBsYXk7IFNv",
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGZhc3QtZm9yY2UtZGVsZXRl",
    "IOKAlCBGb3JjZSBEZWxldGUgYW5kIERpYWdub3NlIGRvd25sb2FkIGVhY2ggc2NyaXB0IG9u",
    "Y2UgZnJvbSB0aGUgY3VycmVudCBtYWluIFNIQSwgd2l0aCBhIHNob3J0IHRpbWVvdXQ7IERp",
    "YWdub3NlIHJlcG9ydHMgZmlyc3QgYW5kIGRvd25sb2FkcyBvbmx5IHdoZW4gZGlzayBpcyBz",
    "dGFsZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogdmljdG9yeS1j",
    "YXJkLXRleHQg4oCUIHZpY3RvcnkgcmV3YXJkIGNhcmRzIHVzZSByZWFkYWJsZSB3cmFwcGVk",
    "IGNvcHk7IGxvbmcgdGV4dCBzY3JvbGxzIGluc2lkZSB0aGUgY2FyZDsgRW5kIFJ1biBhbmQg",
    "TmV4dCBOaWdodCBzdGF5IGNsZWFyOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4K",
    "Ly8gdGlwOiBzYWZlLW1vZGUtaWdub3JlIOKAlCBVbml0eSA2LjUgR2V0SW5zdGFuY2VJRCBD",
    "UzA2MTkgdXNlcyBHZXRFbnRpdHlJZDsgcGV3IG91dGxpbmUgY2FjaGUgYW5kIEFyY2hpdGVj",
    "dCBTb2Z0UHJvbW90ZSBrZWVwIHRoZSBzYW1lIGlkZW50aXR5OyBTb2Z0UHJvbW90ZSBQZXJz",
    "aXN0IHVudG91Y2hlZC4KLy8gdGlwOiB1bml0eS1zbG93LW9wZW4g4oCUIFNhZmVNb2RlIE9u",
    "TG9hZCBubyBsb25nZXIgcmUtZG93bmxvYWRzIEVkaXRvciBob3N0cyBvbiBhIGhlYWx0aHkg",
    "bGF0ZXIgcGFja2FnZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDog",
    "cGFuZWwtY3V0b2ZmLXNsb3dkb3duIOKAlCB1bml0IHBhbmVscyBhbmQgbmV3cyBzY3JvbGwg",
    "ZnVsbHk7IGNodXJjaCBleHRyYXMgbGlzdCBpcyBub3QgcmVidWlsdCBldmVyeSBmcmFtZTsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogdmljdG9yeS1iYXR0bGUt",
    "bGF5b3V0IOKAlCBzbWFsbGVyIHZpY3RvcnkgYnV0dG9ucyBhbmQgY2FyZHMsIHNjcm9sbGlu",
    "ZyBpbmZvIHBhbmVscywgZXh0cmEgd2FyYmFuZCBwZXcgbGlzdCwgc21hbGxlciBiYXR0bGUg",
    "c2NlbmUgYW5kIHVuaXRzLCBIUCBiYXJzIGFib3ZlIGhlYWRzLCBuYW1lcyBvbiBob3Zlcjsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogdmljdG9yeS10d28tY2Fy",
    "ZHMg4oCUIGVhY2ggd2F2ZSB2aWN0b3J5IHNob3dzIHR3byBkaXN0aW5jdCBjYXJkcywgUk5H",
    "LXNodWZmbGVkIGZyb20gdGhlIGZ1bGwgMTItdHlwZSByZXdhcmQgcG9vbDsgU29mdFByb21v",
    "dGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogcGVhc2FudC1oaXQtdmljdG9yeSDigJQg",
    "ZW5lbXkgaGl0cyBvbiBwZWFzYW50cyBwbGF5IFRhYiA3IEdldCBIaXQ7IHdvbiB3YXZlcyBz",
    "aG93IHRoZSB2aWN0b3J5IHNjcmVlbjsgZXhwZXJpZW5jZWQgc3Vydml2b3JzIGNsZWFyIHNl",
    "dHRsZWQgcml2YWxyaWVzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiBnZXQtaGl0LXNsb3Qg4oCUIGluY29taW5nIGhpdHMgcGxheSBUYWIgNyBHZXQgSGl0OyBk",
    "aWNlIEJsb2NrIHBsYXlzIERlZmVuZDsgZW1wdHkgR2V0IEhpdCBmYWxscyBiYWNrIHRvIERl",
    "ZmVuZDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDoga25pZ2h0cy12",
    "YWxvciDigJQgcGxheWVyLWZhY2luZyBGdWxsIFJlcG9ydCBoaXJlIGJvbnVzIGlzIEtuaWdo",
    "dCdzIFZhbG9yOyBlZmZlY3QgdW5jaGFuZ2VkOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91",
    "Y2hlZC4KLy8gdGlwOiBuby1nb2xkLWJyaWJlLXBsdXMtMmctY2xlYW4tb3JhbmdlIOKAlCBu",
    "byBnb2xkIG9uIHdpcGUsIFBheSBCcmliZSArMmcsIGFuZCBhIGNsZWFuZXIgZGVhci1mcmll",
    "bmQgb3JhbmdlIHJpbTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDog",
    "bm8tZ29sZC1icmliZS1wbHVzLTJnIOKAlCBsb3N0IG9yIHdpcGVkIHdhdmVzIHBheSBubyBn",
    "b2xkOyBQYXkgQnJpYmUgc3RpbGwgY2hhcmdlcyBkaXNjb3VudGVkIEJyaWJlRmVlIHBsdXMg",
    "Mmc7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJyaWJlLXBsdXMt",
    "Mmcg4oCUIFBheSBCcmliZSBjaGFyZ2VzIGRpc2NvdW50ZWQgQnJpYmVGZWUgcGx1cyAyZyBl",
    "eHRyYTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogbm8tZ29sZC1v",
    "bi13aXBlIOKAlCBwZXdzIHN0YXkgcHV0OyBsb3N0IHdhdmVzIHBheSBubyBnb2xkOyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxp",
    "Z2h0IOKAlCBkZWFyLWZyaWVuZCBvcmFuZ2UgaXMgYSBjbGVhbmVyIHNwcml0ZSByaW0sIG5v",
    "dCBhIGZpbGxlZCBib3g7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6",
    "IGNodXJjaC1hbGxpYW5jZXMtZGljZSDigJQgc3VidGxlciBwdXJwbGUvb3JhbmdlIHNwcml0",
    "ZSByaW1zOyBxdWlja2VyIG9uZS10aGllZiByZWQgZmxhc2g7IFNvZnRQcm9tb3RlIFBlcnNp",
    "c3QgdW50b3VjaGVkLgovLyB0aXA6IGxlZ2VuZHMtcGFuZWwg4oCUIHBld3Mgc3RheSBwdXQg",
    "d2hpbGUgSFVEIExlZ2VuZHMgb3BlbnMgdGhlIHBhbmVsOyBTb2Z0UHJvbW90ZSBQZXJzaXN0",
    "IHVudG91Y2hlZC4KLy8gdGlwOiBodWQtcHVyc2UtbGVnZW5kcyDigJQgcGV3cyBzdGF5IHB1",
    "dCB3aGlsZSBSb3lhbCBHb2xkIGFuZCBMZWdlbmRzIHJldHVybiB0byB0aGUgSFVEOyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBodWQtaG9yaXpvbnRhbCDigJQg",
    "cGV3cyBzdGF5IHB1dCB3aGlsZSB0aGUgY2h1cmNoIEhVRCBzdHJldGNoZXM7IFNvZnRQcm9t",
    "b3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNwcml0ZS1odWctaGlnaGxpZ2h0IOKA",
    "lCBwdXJwbGUvb3JhbmdlIG1hcmtzIGZvbGxvdyBib2R5IHNwcml0ZSBhbHBoYSwgbm90IHRo",
    "ZSBwZXcgcmVjdGFuZ2xlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiBtYXJjaC1zcHJpdGUtaGlnaGxpZ2h0IOKAlCBwdXJwbGUgcml2YWxyeSBhbmQgb3Jhbmdl",
    "IGZyaWVuZCBtYXJrcyBhcmUgc3ByaXRlIG91dGxpbmVzLCBub3QgZmlsbGVkIGJveGVzOyBT",
    "b2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBjaHVyY2gtc2VsZWN0LWRv",
    "Y2sg4oCUIExNQiBzZWxlY3RzLCBSTUIgZGVzZWxlY3RzOyBzZWF0IGluZGV4IHN1cnZpdmVz",
    "IGRvY2sgcmVmbG93OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBj",
    "aHVyY2gtaHVkLWRvY2sg4oCUIHNraXAgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IHNpYmxpbmcg",
    "Y2hhbmdlcyB3aGlsZSB0aGUgc2VhdCBpcyBkaXNhYmxpbmc7IFNvZnRQcm9tb3RlIFBlcnNp",
    "c3QgdW50b3VjaGVkLgovLyB0aXA6IGRyYWZ0LWNhcC1oaXJlIOKAlCBwZXdzIHN0YXkgYWNj",
    "ZXNzaWJsZTsgd2FyYmFuZCBoaXJlIGNhcCBzdGFydHMgYXQgMTA7IFNvZnRQcm9tb3RlIFBl",
    "cnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGRyYWZ0LWNhcC1zZWF0IOKAlCBQYXBlckRvbGxT",
    "ZWF0VmlldyBkZWNsYXJlcyBib3VuZFJlY3J1aXQgZm9yIGxvY2sgY2hyb21lOyBCb3VuZCBz",
    "dGF5czsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2Fw",
    "LWxhbmQg4oCUIEZvcmNlIFN5bmMgSGFyZFJlc3RvcmVzIEdhbWVMb29wIGRyYWZ0LWNhcCBm",
    "aWVsZHMgd2l0aCBjYWxsZXJzOyBQYXBlckRvbGwgbG9jayB1c2VzIGJvdW5kUmVjcnVpdDsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2FwLXJld2Fy",
    "ZHMg4oCUIGRyYWZ0IGNhcCAxMC80OCwgVW5pdHMgbi9jYXAgSFVELCBwb3N0LXdhdmUgdmlj",
    "dG9yeSByZXdhcmRzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2",
    "aWN0b3J5LWZvdXItcGFuZWxzIOKAlCBnb2xkIGxlZGdlciBpcyBhIGZvdXJ0aCBzY3JvbGwg",
    "cGFuZWwgYmVzaWRlIFRPUCBVTklUUyAvIERlYXRocyAvIFN1cnZpdm9yczsgU29mdFByb21v",
    "dGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogaGVhcnRzLWlubGluZS1saXN0cyDigJQg",
    "dmljdG9yeSDimaUgaW4gZWFjaCBuYW1lIHJvdyAob25lIFVuaXRSb3N0ZXJMaXN0KTsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogdmV0ZXJhbi1zdGFycyDigJQg",
    "ZWFjaCBzdXJ2aXZlZCB3YXZlIGFkZHMgb25lIOKYhSwgdW5jYXBwZWQ7IFNvZnRQcm9tb3Rl",
    "IFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHJpdmFscnktaGlnaGxpZ2h0IOKAlCBTZXRS",
    "aXZhbHJ5Q292ZXIgcGFpbnRzIGEgcHVycGxlIHBhcnRseSB0cmFuc3BhcmVudCB3YXNoIG9u",
    "IGxpdmUgcml2YWxzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBz",
    "ZWF0dmlldy1zeW5jLWxhbmQg4oCUIEZvcmNlIFN5bmMgbXVzdCBrZWVwIEZsYXNoVGhpZWZH",
    "bGludCBpbnNpZGUgUGFwZXJEb2xsU2VhdFZpZXc7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50",
    "b3VjaGVkLgovLyB0aXA6IHNlYXR2aWV3LWNvbXBpbGUtc2NvcGUg4oCUIEZsYXNoVGhpZWZH",
    "bGludCBsaXZlcyBpbnNpZGUgUGFwZXJEb2xsU2VhdFZpZXcsIGJlZm9yZSBNb2R1bGFyU3By",
    "aXRlQW5pbWF0b3I7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNl",
    "YXR2aWV3LWZsYXNodGhpZWYtY3MwMTAzIOKAlCBFbnN1cmVNb2R1bGFyTGF5ZXJzICsgRmxh",
    "c2hUaGllZkdsaW50IHN0YXkgb24gdGhlIHNlYXQgdmlldzsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCi8vIHRpcDoga2V5Ym9hcmQtc2VsZWN0b3Ig4oCUIFNldEtleWJvYXJk",
    "Rm9jdXNlZCBmb3IgV0FTRC9hcnJvdyBwZXcgZm9jdXM7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLyB0aXA6IHdhcmJhbmQtaW50ZWwtdGhpZWYg4oCUIGhpcmUgcmV2ZWFs",
    "IFZGWCBvbmx5IChubyBmcmVlIFNjb3V0IHVubG9jayk7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLyB0aXA6IGZhdm9yaXRlLWhlYXJ0LWxhbmQg4oCUIEZhdm9yaXRlSGVh",
    "cnRCYWRnZSBjb21waWxlcyBmcm9tIEdhbWVEYXRhVHlwZXMgKyBIYXJkUmVzdG9yZTsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZml4LWJhdHRsZS1mYWNpbmct",
    "YXBwbHkg4oCUIENodXJjaCBib2R5IE1VU1Qga2VlcCAoKSA9PiBDbG9zZUZsb2F0aW5nTW9k",
    "YWxzKCkgd3JhcHMgKENTMTUwMyk7IFRpcExhZGRlciBIYXJkVGlwLXBpbiBDaHVyY2ggRklS",
    "U1Q7IFNvZnRQcm9tb3RlIFBlcnNpc3QgbmV2ZXIgZWRpdC4gVHJ5QmxvY2sgcmV0YWluZWQu",
    "Ci8vIHRpcDogZml4LWJhdHRsZS1mYWNpbmctYXBwbHkg4oCUIEFyY2hpdGVjdCBGbGlwIEdv",
    "b2QvRXZpbCBmYWNpbmcgYXBwbGllcyBpbiBiYXR0bGU7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQuCi8vIHRpcDog",
    "dGlwbGFkZGVyLWNodXJjaC1sYW1iZGEtcGluIOKAlCBDaHVyY2ggVW5pdHlBY3Rpb24gd3Jh",
    "cCBDbG9zZUZsb2F0aW5nTW9kYWxzIChDUzE1MDMpOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVu",
    "dG91Y2hlZC4KLy8gdGlwOiB0aXBlc2NhcGUtaGFyZHRpcC1maXJzdCDigJQgSGFyZFRpcC1w",
    "aW4gRklSU1QgdmlhIFRpcEVzY2FwZSBUaXBMYWRkZXI7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLyB0aXA6IHN5bmMtcGluLWhhcmR0aXAtYWN0b3JzIOKAlCBUaXBMYWRk",
    "ZXIgTXVzdFJlc3RvcmUgSGFyZFRpcC1waW4gVVZBL1ZTQi9DaHVyY2g7IFNvZnRQcm9tb3Rl",
    "IFBlcnNpc3QgdW50b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQu",
    "Ci8vIHRpcDogc3luYy1hY2NlcHQtdGlwLWFjdG9ycyDigJQgY29tcGFuaW9uIHRpcCBidW1w",
    "OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBiYXR0bGUtYmctZnVs",
    "bHNjcmVlbiDigJQgYmF0dGxlIEJHIGNvdmVyIGZ1bGxzY3JlZW47IFNvZnRQcm9tb3RlIFBl",
    "cnNpc3QgdW50b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQuCi8v",
    "IHRpcDogZml4LXN0YXJzLWJsZWVkLXBhbmVscyDigJQgcGV3IOKYhSBuZXZlciBibGVlZCB0",
    "aHJvdWdoIHRvd24gbW9kYWxzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4gVHJ5",
    "QmxvY2tQYXVzZWRUb3duQWN0aW9uIHJldGFpbmVkLgovLyB0aXA6IGZvcmNlLXdyaXRlLXRp",
    "cC1hY3RvcnMtbWVudSDigJQgZW1iZWQgQXJ0aHVyaWFuLyEhISBGb3JjZSBXcml0ZSBUaXAg",
    "QWN0b3JzIE9ubHkgKEhhcmRUaXAtcGluIEdhbWVMb29wK1VWQStWU0IrQ2h1cmNoOyBubyBU",
    "aXBMYWRkZXIgRm9yY2UgU3luYyk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgbmV2ZXIgZWRpdC4K",
    "dXNpbmcgU3lzdGVtOwp1c2luZyBVbml0eUVuZ2luZTsKdXNpbmcgVW5pdHlFbmdpbmUuRXZl",
    "bnRTeXN0ZW1zOwp1c2luZyBVbml0eUVuZ2luZS5VSTsKdXNpbmcgVE1Qcm87CnVzaW5nIFN5",
    "c3RlbS5Db2xsZWN0aW9uczsKdXNpbmcgU3lzdGVtLkNvbGxlY3Rpb25zLkdlbmVyaWM7Cgpu",
    "YW1lc3BhY2UgQXJ0aHVyaWFuQXV0b2JhdHRsZXIKewogICAgLy8vIDxzdW1tYXJ5PgogICAg",
    "Ly8vIFBldyBzZWF0OiBzaW5nbGUgU3ByaXRlIG9uIEJvZHkgKG5vIHBhcGVyZG9sbCBPdXRm",
    "aXQvSGVhZC9Qcm9wIHN0YWNrKS4KICAgIC8vLyBEcml2ZW4gYnkgPHNlZSBjcmVmPSJUb3du",
    "c2ZvbGtBcHBlYXJhbmNlIi8+LnBvc2VJbmRleCDihpIgTW9kdWxhclNwcml0ZUxpYnJhcnku",
    "YmFzZVBvc2VzLgogICAgLy8vIDwvc3VtbWFyeT4KICAgIHB1YmxpYyBjbGFzcyBQYXBlckRv",
    "bGxTZWF0VmlldyA6IE1vbm9CZWhhdmlvdXIKICAgIHsKICAgICAgICBwdWJsaWMgSW1hZ2Ug",
    "Ym9keUxheWVyOwogICAgICAgIHB1YmxpYyBJbWFnZSBvdXRmaXRMYXllcjsKICAgICAgICBw",
    "dWJsaWMgSW1hZ2UgaGVhZExheWVyOwogICAgICAgIHB1YmxpYyBJbWFnZSBwcm9wTGF5ZXI7",
    "CiAgICAgICAgcHVibGljIEltYWdlIG1vb2RMYXllcjsKICAgICAgICBwdWJsaWMgQnV0dG9u",
    "IHNlYXRCdXR0b247CiAgICAgICAgcHVibGljIFRleHRNZXNoUHJvVUdVSSBzZWF0TGFiZWw7",
    "CiAgICAgICAgcHVibGljIFJlY3J1aXRJbnN0YW5jZSBCb3VuZCB7IGdldDsgcHJpdmF0ZSBz",
    "ZXQ7IH0KICAgICAgICAvLyB0aXA6IGRyYWZ0LWNhcC1oaXJlIOKAlCBib3VuZFJlY3J1aXQg",
    "c3RheXMgZGVjbGFyZWQgb24gUGFwZXJEb2xsU2VhdFZpZXcuIFBld1NlYXRIb3ZlckhpZ2hs",
    "aWdodC5ib3VuZFJlY3J1aXQgaXMgYSBkaWZmZXJlbnQgY2xhc3MuIFNlYXRzIGFyZSBuZXZl",
    "ciBsb2NrZWQgYnkgZHJhZnQgY2FwLgogICAgICAgIFJlY3J1aXRJbnN0YW5jZSBib3VuZFJl",
    "Y3J1aXQ7CiAgICAgICAgLy8vIDxzdW1tYXJ5PnRpcDogY2h1cmNoLXNlbGVjdC1kb2NrIOKA",
    "lCBwZXcgaW5kZXgga2VwdCBzbyBkb2NrIHJlZmxvdyBuZXZlciByZWJ1aWxkcyBzZWF0cy48",
    "L3N1bW1hcnk+CiAgICAgICAgcHVibGljIGludCBTZWF0SW5kZXggeyBnZXQ7IHByaXZhdGUg",
    "c2V0OyB9ID0gLTE7CgogICAgICAgIHN0YXRpYyBib29sIF9sb2dnZWRGaXJzdEJpbmQ7Cgog",
    "ICAgICAgIHB1YmxpYyB2b2lkIFJlbWVtYmVyU2VhdEluZGV4KGludCBzZWF0SW5kZXgpCiAg",
    "ICAgICAgewogICAgICAgICAgICBTZWF0SW5kZXggPSBzZWF0SW5kZXg7CiAgICAgICAgfQoK",
    "ICAgICAgICAvLy8gPHN1bW1hcnk+TGVnYWN5OiBsZWZ0LWNsaWNrID0gc2VsZWN0LiBQcmVm",
    "ZXIgdGhlIGhvdmVyL1JNQiBvdmVybG9hZC48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZv",
    "aWQgQmluZChSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCwgU3lzdGVtLkFjdGlvbjxSZWNydWl0",
    "SW5zdGFuY2U+IG9uQ2xpY2spID0+CiAgICAgICAgICAgIEJpbmQoCiAgICAgICAgICAgICAg",
    "ICByZWNydWl0LAogICAgICAgICAgICAgICAgb25MZWZ0Q2xpY2s6ICgpID0+IG9uQ2xpY2s/",
    "Lkludm9rZShyZWNydWl0KSwKICAgICAgICAgICAgICAgIG9uSG92ZXI6IG51bGwsCiAgICAg",
    "ICAgICAgICAgICBvblJpZ2h0Q2xpY2s6ICgpID0+IG9uQ2xpY2s/Lkludm9rZShyZWNydWl0",
    "KSk7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gSG92ZXIg4oaSIHVuaXQg",
    "aW5mbyAobm8gbG9jaykuIExNQiDihpIgc2VsZWN0LiBSTUIg4oaSIGRlc2VsZWN0LgogICAg",
    "ICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQmluZCgKICAgICAgICAg",
    "ICAgUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQsCiAgICAgICAgICAgIEFjdGlvbiBvbkxlZnRD",
    "bGljaywKICAgICAgICAgICAgQWN0aW9uIG9uSG92ZXIsCiAgICAgICAgICAgIEFjdGlvbiBv",
    "blJpZ2h0Q2xpY2spCiAgICAgICAgICAgID0+IEJpbmQocmVjcnVpdCwgb25MZWZ0Q2xpY2ss",
    "IG9uSG92ZXIsIG9uUmlnaHRDbGljaywgdXNlTGlicmFyeUFydDogdHJ1ZSk7CgogICAgICAg",
    "IC8vLyA8cGFyYW0gbmFtZT0idXNlTGlicmFyeUFydCI+CiAgICAgICAgLy8vIEZhbHNlID0g",
    "Y2h1cmNoIHBld3M6IGNhbGxlciBwYWludHMgQk9EWSB2aWEgQ2xhc3NTcHJpdGVQb29sIC8g",
    "U3RhZ2VMYXlvdXQgYXNzaWduLWd1aWRlCiAgICAgICAgLy8vIHRoZW4gb3B0aW9uYWwgRkFD",
    "RSBvdmVybGF5IHZpYSBBcHBseUZhY2VPdmVybGF5IChUYWIgNSkuIE5ldmVyIGZhY2UtYXMt",
    "Ym9keS4KICAgICAgICAvLy8gPC9wYXJhbT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kKAog",
    "ICAgICAgICAgICBSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCwKICAgICAgICAgICAgQWN0aW9u",
    "IG9uTGVmdENsaWNrLAogICAgICAgICAgICBBY3Rpb24gb25Ib3ZlciwKICAgICAgICAgICAg",
    "QWN0aW9uIG9uUmlnaHRDbGljaywKICAgICAgICAgICAgYm9vbCB1c2VMaWJyYXJ5QXJ0KQog",
    "ICAgICAgIHsKICAgICAgICAgICAgQm91bmQgPSByZWNydWl0OwogICAgICAgICAgICBib3Vu",
    "ZFJlY3J1aXQgPSByZWNydWl0OwogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9k",
    "dWxhckxheWVycygpOwogICAgICAgICAgICBIaWRlTm9uTW9kdWxhckltYWdlcyhsYXllcnMp",
    "OwoKICAgICAgICAgICAgaWYgKHJlY3J1aXQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAg",
    "ICAgICAgICAgICAgaWYgKHJlY3J1aXQuYXBwZWFyYW5jZSA9PSBudWxsICYmIHVzZUxpYnJh",
    "cnlBcnQpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFyIGxpYiA9",
    "IFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuTGlicmFyeTsKICAgICAgICAgICAgICAgICAgICBy",
    "ZWNydWl0LmFwcGVhcmFuY2UgPSBUb3duc2ZvbGtBcHBlYXJhbmNlLkdlbmVyYXRlKAogICAg",
    "ICAgICAgICAgICAgICAgICAgICByZWNydWl0LnVuaXRUeXBlLCByZWNydWl0LnVuaXRJRCwg",
    "cmVjcnVpdC5wZXdTZWF0SW5kZXgsIGxpYik7CiAgICAgICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgICAgICByZWNydWl0LmFwcGVhcmFuY2U/LkJpbmRTZWF0U2FsdChyZWNydWl0LnBld1Nl",
    "YXRJbmRleCk7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmICh1c2VMaWJyYXJ5QXJ0",
    "KQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBUb3duc2ZvbGtWaXN1YWxBcHBsaWVy",
    "LkFwcGx5KHJlY3J1aXQ/LmFwcGVhcmFuY2UsIGxheWVycywgcmVjcnVpdCk7CiAgICAgICAg",
    "ICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBp",
    "ZiAobGF5ZXJzLmJvZHkgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgICAgICBsYXllcnMuYm9keS5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICAgICAgICAg",
    "IGxheWVycy5ib2R5LmNvbG9yID0gbmV3IENvbG9yKDAuMTJmLCAwLjEwZiwgMC4wOWYsIDAu",
    "NDBmKTsKICAgICAgICAgICAgICAgICAgICBsYXllcnMuYm9keS5lbmFibGVkID0gdHJ1ZTsK",
    "ICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGlmIChsYXllcnMub3V0Zml0ICE9",
    "IG51bGwpIHsgbGF5ZXJzLm91dGZpdC5zcHJpdGUgPSBudWxsOyBsYXllcnMub3V0Zml0LmVu",
    "YWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICAgICAgaWYgKGxheWVycy5oZWFkICE9IG51",
    "bGwpIHsgbGF5ZXJzLmhlYWQuc3ByaXRlID0gbnVsbDsgbGF5ZXJzLmhlYWQuZW5hYmxlZCA9",
    "IGZhbHNlOyB9CiAgICAgICAgICAgICAgICBpZiAobGF5ZXJzLnByb3AgIT0gbnVsbCkgeyBs",
    "YXllcnMucHJvcC5zcHJpdGUgPSBudWxsOyBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7",
    "IH0KICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKCFfbG9nZ2VkRmlyc3RCaW5kICYm",
    "IHJlY3J1aXQgIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgX2xvZ2dl",
    "ZEZpcnN0QmluZCA9IHRydWU7CiAgICAgICAgICAgICAgICBzdHJpbmcgYm9keU5hbWUgPSBs",
    "YXllcnMuYm9keSAhPSBudWxsICYmIGxheWVycy5ib2R5LnNwcml0ZSAhPSBudWxsCiAgICAg",
    "ICAgICAgICAgICAgICAgPyBsYXllcnMuYm9keS5zcHJpdGUubmFtZSA6ICJOVUxMIjsKICAg",
    "ICAgICAgICAgICAgIERlYnVnLkxvZygKICAgICAgICAgICAgICAgICAgICAkIltEZW1vbktu",
    "aWdodF0gRmlyc3QgcGV3IEJpbmQgJ3tyZWNydWl0LmNoYXJhY3Rlck5hbWV9JyB1c2VMaWJy",
    "YXJ5QXJ0PXt1c2VMaWJyYXJ5QXJ0fSBib2R5PXtib2R5TmFtZX0iKTsKICAgICAgICAgICAg",
    "fQoKICAgICAgICAgICAgaWYgKG1vb2RMYXllciAhPSBudWxsKQogICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICBtb29kTGF5ZXIuc3ByaXRlID0gcmVjcnVpdCAhPSBudWxsID8gcmVj",
    "cnVpdC5tb29kT3ZlcmxheVNwcml0ZSA6IG51bGw7CiAgICAgICAgICAgICAgICBtb29kTGF5",
    "ZXIuZW5hYmxlZCA9IHJlY3J1aXQgIT0gbnVsbCAmJiByZWNydWl0Lm1vb2RPdmVybGF5U3By",
    "aXRlICE9IG51bGw7CiAgICAgICAgICAgICAgICBtb29kTGF5ZXIudHJhbnNmb3JtLlNldEFz",
    "TGFzdFNpYmxpbmcoKTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKHNlYXRMYWJl",
    "bCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBib29sIGhhc0FydCA9",
    "IGxheWVycy5ib2R5ICE9IG51bGwgJiYgbGF5ZXJzLmJvZHkuc3ByaXRlICE9IG51bGw7CiAg",
    "ICAgICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxsICYmIHJlY3J1aXQuaXNTaXJlbkVu",
    "Y2hhbnRyZXNzKSBzZWF0TGFiZWwudGV4dCA9ICLimaoiOwogICAgICAgICAgICAgICAgZWxz",
    "ZSBpZiAoIWhhc0FydCAmJiByZWNydWl0ICE9IG51bGwpIHNlYXRMYWJlbC50ZXh0ID0gcmVj",
    "cnVpdC51bml0VHlwZS5Ub1N0cmluZygpWy4uMV07CiAgICAgICAgICAgICAgICBlbHNlIHNl",
    "YXRMYWJlbC50ZXh0ID0gIiI7CiAgICAgICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxs",
    "ICYmIHJlY3J1aXQuaGFzU3BvbnNvcnNFZGdlKQogICAgICAgICAgICAgICAgICAgIHNlYXRM",
    "YWJlbC50ZXh0ID0gc3RyaW5nLklzTnVsbE9yRW1wdHkoc2VhdExhYmVsLnRleHQpID8gIuKY",
    "hSBWQUxPUiIgOiBzZWF0TGFiZWwudGV4dCArICIg4piFIjsKICAgICAgICAgICAgICAgIGlm",
    "IChyZWNydWl0ICE9IG51bGwgJiYgRHJhZnRDYXBSZXdhcmRzLklzQm91bnR5U2VhdChyZWNy",
    "dWl0KSkKICAgICAgICAgICAgICAgICAgICBzZWF0TGFiZWwudGV4dCA9IHN0cmluZy5Jc051",
    "bGxPckVtcHR5KHNlYXRMYWJlbC50ZXh0KSA/ICIrMTAwZyIgOiBzZWF0TGFiZWwudGV4dCAr",
    "ICIgKzEwMGciOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBu",
    "dWxsICYmIHJlY3J1aXQuSXNNZWxlZVN0dWNrSW5CYWNrUm93ICYmIHNlYXRMYWJlbCAhPSBu",
    "dWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBzZWF0TGFiZWwuY29sb3IgPSBu",
    "ZXcgQ29sb3IoMWYsIDAuNzJmLCAwLjJmKTsKICAgICAgICAgICAgICAgIGlmIChzdHJpbmcu",
    "SXNOdWxsT3JFbXB0eShzZWF0TGFiZWwudGV4dCkpIHNlYXRMYWJlbC50ZXh0ID0gIiEiOwog",
    "ICAgICAgICAgICB9CiAgICAgICAgICAgIGVsc2UgaWYgKHNlYXRMYWJlbCAhPSBudWxsKQog",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAoYm91bmRSZWNydWl0ICE9IG51bGwg",
    "JiYgRHJhZnRDYXBSZXdhcmRzLklzQm91bnR5U2VhdChib3VuZFJlY3J1aXQpKQogICAgICAg",
    "ICAgICAgICAgICAgIHNlYXRMYWJlbC5jb2xvciA9IG5ldyBDb2xvcigxZiwgMC44NGYsIDAu",
    "MjJmKTsKICAgICAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgICAgICAgICBzZWF0TGFi",
    "ZWwuY29sb3IgPSBuZXcgQ29sb3IoMC45NWYsIDAuOWYsIDAuOGYpOwogICAgICAgICAgICB9",
    "CgogICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbiA9PSBudWxsKSBzZWF0QnV0dG9uID0gR2V0",
    "Q29tcG9uZW50PEJ1dHRvbj4oKSA/PyBnYW1lT2JqZWN0LkFkZENvbXBvbmVudDxCdXR0b24+",
    "KCk7CiAgICAgICAgICAgIHNlYXRCdXR0b24uaW50ZXJhY3RhYmxlID0gdHJ1ZTsKICAgICAg",
    "ICAgICAgaWYgKHNlYXRCdXR0b24udGFyZ2V0R3JhcGhpYyA9PSBudWxsICYmIGxheWVycy5i",
    "b2R5ICE9IG51bGwpCiAgICAgICAgICAgICAgICBzZWF0QnV0dG9uLnRhcmdldEdyYXBoaWMg",
    "PSBsYXllcnMuYm9keTsKICAgICAgICAgICAgLy8gTm8gQ29sb3JUaW50IHdhc2gg4oCUIFBl",
    "d1NlYXRIb3ZlckhpZ2hsaWdodCBkcmF3cyBhbiBvdXRsaW5lIHNvIGFydCBzdGF5cyByZWFk",
    "YWJsZS4KICAgICAgICAgICAgc2VhdEJ1dHRvbi50cmFuc2l0aW9uID0gU2VsZWN0YWJsZS5U",
    "cmFuc2l0aW9uLk5vbmU7CiAgICAgICAgICAgIHNlYXRCdXR0b24ub25DbGljay5SZW1vdmVB",
    "bGxMaXN0ZW5lcnMoKTsKICAgICAgICAgICAgaWYgKG9uTGVmdENsaWNrICE9IG51bGwpCiAg",
    "ICAgICAgICAgICAgICBzZWF0QnV0dG9uLm9uQ2xpY2suQWRkTGlzdGVuZXIoKCkgPT4gb25M",
    "ZWZ0Q2xpY2soKSk7CgogICAgICAgICAgICBQZXdTZWF0SG92ZXJIaWdobGlnaHQuRW5zdXJl",
    "KAogICAgICAgICAgICAgICAgZ2FtZU9iamVjdCwKICAgICAgICAgICAgICAgIHJlY3J1aXQg",
    "IT0gbnVsbCwKICAgICAgICAgICAgICAgIG9uSG92ZXJJbmZvOiBvbkhvdmVyLAogICAgICAg",
    "ICAgICAgICAgb25SaWdodENsaWNrOiBvblJpZ2h0Q2xpY2spOwogICAgICAgICAgICBHZXRD",
    "b21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpPy5CaW5kUmVjcnVpdChyZWNydWl0",
    "KTsKICAgICAgICAgICAgVmljdG9yeVN0YXJCYWRnZS5BcHBseSh0cmFuc2Zvcm0sIHJlY3J1",
    "aXQpOwogICAgICAgICAgICBGYXZvcml0ZUhlYXJ0QmFkZ2UuQXBwbHkodHJhbnNmb3JtLCBy",
    "ZWNydWl0KTsKICAgICAgICAgICAgQm9va21hcmtQZXdCYWRnZS5BcHBseSh0cmFuc2Zvcm0s",
    "IHJlY3J1aXQpOwoKICAgICAgICAgICAgdmFyIGFuaW0gPSBNb2R1bGFyU3ByaXRlQW5pbWF0",
    "b3IuRW5zdXJlT24oZ2FtZU9iamVjdCk7CiAgICAgICAgICAgIGlmICh1c2VMaWJyYXJ5QXJ0",
    "KQogICAgICAgICAgICAgICAgYW5pbT8uQ29uZmlndXJlUGFwZXJEb2xsKHRoaXMsIHJlY3J1",
    "aXQpOwogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgICAgICBhbmltPy5Db25maWd1cmVB",
    "c3NpZ25lZE9ubHlQYXBlckRvbGwodGhpcywgcmVjcnVpdCk7CiAgICAgICAgfQoKICAgICAg",
    "ICAvLy8gPHN1bW1hcnk+Rm9yY2UgYm9keSB0byBTdGFnZSBQbGFjZXIgLyBUYWIgNCBjbGFz",
    "cy1wb29sIHNwcml0ZSAobmV2ZXIgYSBUYWIgNSBmYWNlKS48L3N1bW1hcnk+CiAgICAgICAg",
    "cHVibGljIHZvaWQgQXBwbHlBc3NpZ25lZEJvZHlTcHJpdGUoU3ByaXRlIHNwKQogICAgICAg",
    "IHsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJMYXllcnMoKTsKICAg",
    "ICAgICAgICAgSGlkZU5vbk1vZHVsYXJJbWFnZXMobGF5ZXJzKTsKICAgICAgICAgICAgaWYg",
    "KGxheWVycy5ib2R5ID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgLy8gU29mdC1mYWls",
    "OiByZWZ1c2UgZmFjZS1wb29sIHNwcml0ZXMgYXMgYm9keS4KICAgICAgICAgICAgaWYgKHNw",
    "ICE9IG51bGwgJiYgTGVnZW5kUGV3UG9ydHJhaXRBcHBsaWVyLklzRmFjZVBvb2xTcHJpdGUo",
    "c3ApKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBEZWJ1Zy5Mb2dXYXJuaW5nKCJb",
    "RGVtb25LbmlnaHRdIFNvZnQtZmFpbCBBcHBseUFzc2lnbmVkQm9keVNwcml0ZTogcmVmdXNp",
    "bmcgZmFjZS1wb29sIHNwcml0ZSAiICsgc3AubmFtZSk7CiAgICAgICAgICAgICAgICBzcCA9",
    "IG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgbGF5ZXJzLmJvZHkuc3ByaXRlID0g",
    "c3A7CiAgICAgICAgICAgIGxheWVycy5ib2R5LmNvbG9yID0gQ29sb3Iud2hpdGU7CiAgICAg",
    "ICAgICAgIGxheWVycy5ib2R5LmVuYWJsZWQgPSBzcCAhPSBudWxsOwogICAgICAgICAgICBs",
    "YXllcnMuYm9keS5wcmVzZXJ2ZUFzcGVjdCA9IHRydWU7CiAgICAgICAgICAgIGlmIChsYXll",
    "cnMub3V0Zml0ICE9IG51bGwpIHsgbGF5ZXJzLm91dGZpdC5zcHJpdGUgPSBudWxsOyBsYXll",
    "cnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAobGF5ZXJzLnBy",
    "b3AgIT0gbnVsbCkgeyBsYXllcnMucHJvcC5zcHJpdGUgPSBudWxsOyBsYXllcnMucHJvcC5l",
    "bmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgLy8gS2VlcCBleGlzdGluZyBmYWNlIG92",
    "ZXJsYXkgaWYgYW55IOKAlCBBcHBseUZhY2VPdmVybGF5IHNldHMgSGVhZCBzZXBhcmF0ZWx5",
    "LgogICAgICAgICAgICB2YXIgYW5pbSA9IEdldENvbXBvbmVudDxNb2R1bGFyU3ByaXRlQW5p",
    "bWF0b3I+KCk7CiAgICAgICAgICAgIGlmIChhbmltICE9IG51bGwpIGFuaW0uTG9ja0JvZHlT",
    "cHJpdGUodHJ1ZSk7CiAgICAgICAgICAgIEdldENvbXBvbmVudDxQZXdTZWF0SG92ZXJIaWdo",
    "bGlnaHQ+KCk/LlJlZnJlc2hMaW5rSGlnaGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICAv",
    "Ly8gPHN1bW1hcnk+CiAgICAgICAgLy8vIE9wdGlvbmFsIFRhYiA1IGZhY2Utb25seSBvdmVy",
    "bGF5IG9uIEhlYWQuIE5ldmVyIHdyaXRlcyBib2R5U3ByaXRlLgogICAgICAgIC8vLyBTb2Z0",
    "LWZhaWxzIGJvZHktcG9vbCBzcHJpdGVzIGFzc2lnbmVkIGFzIGZhY2VzLgogICAgICAgIC8v",
    "LyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQXBwbHlGYWNlT3ZlcmxheShTcHJp",
    "dGUgZmFjZSkKICAgICAgICB7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1",
    "bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIGlmIChsYXllcnMuaGVhZCA9PSBudWxsKSByZXR1",
    "cm47CiAgICAgICAgICAgIGlmIChmYWNlICE9IG51bGwgJiYgTGVnZW5kUGV3UG9ydHJhaXRB",
    "cHBsaWVyLklzQm9keVBvb2xTcHJpdGUoZmFjZSkpCiAgICAgICAgICAgIHsKICAgICAgICAg",
    "ICAgICAgIERlYnVnLkxvZ1dhcm5pbmcoIltEZW1vbktuaWdodF0gU29mdC1mYWlsIEFwcGx5",
    "RmFjZU92ZXJsYXk6IHJlZnVzaW5nIGJvZHktcG9vbCBzcHJpdGUgIiArIGZhY2UubmFtZSk7",
    "CiAgICAgICAgICAgICAgICBmYWNlID0gbnVsbDsKICAgICAgICAgICAgfQogICAgICAgICAg",
    "ICBsYXllcnMuaGVhZC5zcHJpdGUgPSBmYWNlOwogICAgICAgICAgICBsYXllcnMuaGVhZC5j",
    "b2xvciA9IENvbG9yLndoaXRlOwogICAgICAgICAgICBsYXllcnMuaGVhZC5wcmVzZXJ2ZUFz",
    "cGVjdCA9IHRydWU7CiAgICAgICAgICAgIGxheWVycy5oZWFkLmVuYWJsZWQgPSBmYWNlICE9",
    "IG51bGw7CiAgICAgICAgICAgIGlmIChCb3VuZCAhPSBudWxsKQogICAgICAgICAgICAgICAg",
    "Qm91bmQuaGVhZFNwcml0ZSA9IGZhY2U7CiAgICAgICAgICAgIEdldENvbXBvbmVudDxQZXdT",
    "ZWF0SG92ZXJIaWdobGlnaHQ+KCk/LlJlZnJlc2hMaW5rSGlnaGxpZ2h0KCk7CiAgICAgICAg",
    "fQoKICAgICAgICAvLy8gPHN1bW1hcnk+U29saWQgLyBlbXB0eSBzZWF0IOKAlCBubyBsaWJy",
    "YXJ5IGNvcHkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIENsZWFyQm9keVRvU29s",
    "aWQoKQogICAgICAgIHsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVsYXJM",
    "YXllcnMoKTsKICAgICAgICAgICAgSGlkZU5vbk1vZHVsYXJJbWFnZXMobGF5ZXJzKTsKICAg",
    "ICAgICAgICAgaWYgKGxheWVycy5ib2R5ID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAg",
    "bGF5ZXJzLmJvZHkuc3ByaXRlID0gbnVsbDsKICAgICAgICAgICAgbGF5ZXJzLmJvZHkuY29s",
    "b3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5ZiwgMC40MGYpOwogICAgICAgICAg",
    "ICBsYXllcnMuYm9keS5lbmFibGVkID0gdHJ1ZTsKICAgICAgICAgICAgaWYgKGxheWVycy5v",
    "dXRmaXQgIT0gbnVsbCkgeyBsYXllcnMub3V0Zml0LnNwcml0ZSA9IG51bGw7IGxheWVycy5v",
    "dXRmaXQuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChsYXllcnMuaGVhZCAh",
    "PSBudWxsKSB7IGxheWVycy5oZWFkLnNwcml0ZSA9IG51bGw7IGxheWVycy5oZWFkLmVuYWJs",
    "ZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAobGF5ZXJzLnByb3AgIT0gbnVsbCkgeyBs",
    "YXllcnMucHJvcC5zcHJpdGUgPSBudWxsOyBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7",
    "IH0KICAgICAgICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFu",
    "aW1hdG9yPigpOwogICAgICAgICAgICBpZiAoYW5pbSAhPSBudWxsKSBhbmltLkxvY2tCb2R5",
    "U3ByaXRlKHRydWUpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgQmluZEVtcHR5",
    "KCkKICAgICAgICB7CiAgICAgICAgICAgIEJvdW5kID0gbnVsbDsKICAgICAgICAgICAgYm91",
    "bmRSZWNydWl0ID0gbnVsbDsKICAgICAgICAgICAgdmFyIGxheWVycyA9IEVuc3VyZU1vZHVs",
    "YXJMYXllcnMoKTsKICAgICAgICAgICAgaWYgKGxheWVycy5ib2R5ICE9IG51bGwpCiAgICAg",
    "ICAgICAgIHsKICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IG51bGw7CiAg",
    "ICAgICAgICAgICAgICBsYXllcnMuYm9keS5jb2xvciA9IG5ldyBDb2xvcigwLjEyZiwgMC4x",
    "MGYsIDAuMDlmLCAwLjQwZik7CiAgICAgICAgICAgICAgICBsYXllcnMuYm9keS5lbmFibGVk",
    "ID0gdHJ1ZTsKICAgICAgICAgICAgfQogICAgICAgICAgICBpZiAobGF5ZXJzLm91dGZpdCAh",
    "PSBudWxsKSBsYXllcnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYg",
    "KGxheWVycy5oZWFkICE9IG51bGwpIGxheWVycy5oZWFkLmVuYWJsZWQgPSBmYWxzZTsKICAg",
    "ICAgICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwpIGxheWVycy5wcm9wLmVuYWJsZWQg",
    "PSBmYWxzZTsKICAgICAgICAgICAgaWYgKG1vb2RMYXllciAhPSBudWxsKSBtb29kTGF5ZXIu",
    "ZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICBpZiAoc2VhdExhYmVsICE9IG51bGwpIHNl",
    "YXRMYWJlbC50ZXh0ID0gIiI7CiAgICAgICAgICAgIFZpY3RvcnlTdGFyQmFkZ2UuQ2xlYXIo",
    "dHJhbnNmb3JtKTsKICAgICAgICAgICAgRmF2b3JpdGVIZWFydEJhZGdlLkNsZWFyKHRyYW5z",
    "Zm9ybSk7CiAgICAgICAgICAgIEJvb2ttYXJrUGV3QmFkZ2UuQ2xlYXIodHJhbnNmb3JtKTsK",
    "ICAgICAgICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1h",
    "dG9yPigpOwogICAgICAgICAgICBpZiAoYW5pbSAhPSBudWxsKSBhbmltLmVuYWJsZWQgPSBm",
    "YWxzZTsKICAgICAgICAgICAgaWYgKHNlYXRCdXR0b24gIT0gbnVsbCkKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgc2VhdEJ1dHRvbi5vbkNsaWNrLlJlbW92ZUFsbExpc3RlbmVy",
    "cygpOwogICAgICAgICAgICAgICAgc2VhdEJ1dHRvbi5pbnRlcmFjdGFibGUgPSBmYWxzZTsK",
    "ICAgICAgICAgICAgfQogICAgICAgICAgICBQZXdTZWF0SG92ZXJIaWdobGlnaHQuRW5zdXJl",
    "KGdhbWVPYmplY3QsIGZhbHNlLCBudWxsLCBudWxsKTsKICAgICAgICB9CgogICAgICAgIHB1",
    "YmxpYyBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxheWVyU2V0IEVuc3VyZU1vZHVsYXJMYXll",
    "cnMoKQogICAgICAgIHsKICAgICAgICAgICAgLy8gTWlncmF0ZSBsZWdhY3kgc2luZ2xlIElt",
    "YWdlIG9uIHJvb3Qg4oaSIEJvZHkgY2hpbGQgd2hlbiBuZWVkZWQuCiAgICAgICAgICAgIGlm",
    "IChib2R5TGF5ZXIgIT0gbnVsbCAmJiBib2R5TGF5ZXIudHJhbnNmb3JtID09IHRyYW5zZm9y",
    "bSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gS2VlcCByZWZlcmVuY2U7IEVu",
    "c3VyZUNoaWxkTGF5ZXJzIHdpbGwgY3JlYXRlIG5hbWVkIGNoaWxkcmVuLgogICAgICAgICAg",
    "ICAgICAgYm9keUxheWVyID0gbnVsbDsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgdmFy",
    "IHNldCA9IFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuRW5zdXJlQ2hpbGRMYXllcnModHJhbnNm",
    "b3JtLCBjcmVhdGVJZk1pc3Npbmc6IHRydWUpOwogICAgICAgICAgICBib2R5TGF5ZXIgPSBz",
    "ZXQuYm9keTsKICAgICAgICAgICAgb3V0Zml0TGF5ZXIgPSBzZXQub3V0Zml0OwogICAgICAg",
    "ICAgICBoZWFkTGF5ZXIgPSBzZXQuaGVhZDsKICAgICAgICAgICAgcHJvcExheWVyID0gc2V0",
    "LnByb3A7CgogICAgICAgICAgICAvLyBSb290IEltYWdlIChpZiBhbnkpIHNob3VsZCBub3Qg",
    "ZmlnaHQgd2l0aCBsYXllcmVkIGNoaWxkcmVuLgogICAgICAgICAgICB2YXIgcm9vdEltZyA9",
    "IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgaWYgKHJvb3RJbWcgIT0gbnVs",
    "bCAmJiByb290SW1nICE9IGJvZHlMYXllcikKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgcm9vdEltZy5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICAgICAgcm9vdEltZy5jb2xv",
    "ciA9IG5ldyBDb2xvcigxZiwgMWYsIDFmLCAwZik7CiAgICAgICAgICAgICAgICByb290SW1n",
    "LnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIHJvb3RJbWcuZW5hYmxl",
    "ZCA9IGZhbHNlOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbiA9",
    "PSBudWxsKSBzZWF0QnV0dG9uID0gR2V0Q29tcG9uZW50PEJ1dHRvbj4oKTsKICAgICAgICAg",
    "ICAgcmV0dXJuIHNldDsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAg",
    "ICAvLy8gUHJlZmFiIGF2YXRhciBidXR0b25zIG9mdGVuIGtlZXAgYSBzb2xpZC1jb2xvciBJ",
    "bWFnZSB0aGF0IHJlYWRzIGFzIHRoZSBvbGQKICAgICAgICAvLy8gImJveCIgZXZlbiBhZnRl",
    "ciBtb2R1bGFyIEJvZHkvT3V0Zml0L0hlYWQgYXJlIGFwcGxpZWQg4oCUIGhpZGUgdGhvc2Uu",
    "CiAgICAgICAgLy8vIE5ldmVyIHN0cmlwIHZpY3Rvcnktc3RhciAvIGhvdmVyLXJpbSBjaHJv",
    "bWUgKEJpbmQgY2FuIHJlZnJlc2ggdHdpY2UpLgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAg",
    "ICAgICAgdm9pZCBIaWRlTm9uTW9kdWxhckltYWdlcyhUb3duc2ZvbGtWaXN1YWxBcHBsaWVy",
    "LkxheWVyU2V0IGxheWVycykKICAgICAgICB7CiAgICAgICAgICAgIGZvcmVhY2ggKHZhciBp",
    "bWcgaW4gR2V0Q29tcG9uZW50c0luQ2hpbGRyZW48SW1hZ2U+KHRydWUpKQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIGNvbnRpbnVlOwogICAgICAg",
    "ICAgICAgICAgaWYgKGltZyA9PSBsYXllcnMuYm9keSB8fCBpbWcgPT0gbGF5ZXJzLm91dGZp",
    "dCB8fCBpbWcgPT0gbGF5ZXJzLmhlYWQKICAgICAgICAgICAgICAgICAgICB8fCBpbWcgPT0g",
    "bGF5ZXJzLnByb3AgfHwgaW1nID09IG1vb2RMYXllcikKICAgICAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgICAgICBpbWcudHlwZSA9IEltYWdlLlR5cGUuU2ltcGxlOwogICAgICAg",
    "ICAgICAgICAgICAgIGltZy5wcmVzZXJ2ZUFzcGVjdCA9IHRydWU7CiAgICAgICAgICAgICAg",
    "ICAgICAgY29udGludWU7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAvLyBW",
    "aWN0b3J5IOKYhSBiYWRnZSArIHBldyBob3ZlciByaW0gbXVzdCBzdGF5IHZpc2libGUgYWNy",
    "b3NzIEJpbmQgcmVmcmVzaGVzLgogICAgICAgICAgICAgICAgaWYgKElzUHJvdGVjdGVkU2Vh",
    "dENocm9tZShpbWcpKQogICAgICAgICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgaW1nLnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgICAgICBpbWcuZW5hYmxlZCA9",
    "IGZhbHNlOwogICAgICAgICAgICAgICAgaW1nLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAg",
    "ICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGljIGJvb2wgSXNQcm90ZWN0ZWRT",
    "ZWF0Q2hyb21lKEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChpbWcgPT0g",
    "bnVsbCkgcmV0dXJuIGZhbHNlOwogICAgICAgICAgICBUcmFuc2Zvcm0gdCA9IGltZy50cmFu",
    "c2Zvcm07CiAgICAgICAgICAgIHdoaWxlICh0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIHN0cmluZyBuID0gdC5uYW1lOwogICAgICAgICAgICAgICAgaWYgKG4g",
    "PT0gVmljdG9yeVN0YXJCYWRnZS5DaGlsZE5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBu",
    "ID09ICJTdGFySWNvbiIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJTdGFyQmciCiAg",
    "ICAgICAgICAgICAgICAgICAgfHwgbiA9PSBGYXZvcml0ZUhlYXJ0QmFkZ2UuQ2hpbGROYW1l",
    "CiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiSGVhcnRJY29uIgogICAgICAgICAgICAg",
    "ICAgICAgIHx8IG4gPT0gQm9va21hcmtQZXdCYWRnZS5DaGlsZE5hbWUKICAgICAgICAgICAg",
    "ICAgICAgICB8fCBuID09ICJCb29rbWFya0ljb24iCiAgICAgICAgICAgICAgICAgICAgfHwg",
    "biA9PSAiUGV3SG92ZXJSaW0iCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiUml2YWxy",
    "eUNvdmVyIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gIkZyaWVuZENvdmVyIgogICAg",
    "ICAgICAgICAgICAgICAgIHx8IG4gPT0gIlNwcml0ZUxpbmtPdXRsaW5lIikKICAgICAgICAg",
    "ICAgICAgICAgICByZXR1cm4gdHJ1ZTsKICAgICAgICAgICAgICAgIHQgPSB0LnBhcmVudDsK",
    "ICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1cm4gZmFsc2U7CiAgICAgICAgfQoKICAg",
    "ICAgICAvLy8gPHN1bW1hcnk+dGlwOiBzb21lcnNldC1nYW1lcGxheS1vdmVyaGF1bCDigJQg",
    "YnJpZWYgcmVkIHBldyBnbGludCB3aGVuIGEgdGhpZWYgc3RlYWxzLjwvc3VtbWFyeT4KICAg",
    "ICAgICAvLy8gPHN1bW1hcnk+dGlwOiBzZWF0dmlldy1jb21waWxlLXNjb3BlIOKAlCBGbGFz",
    "aFRoaWVmR2xpbnQgbXVzdCBzdGF5IGluc2lkZSBQYXBlckRvbGxTZWF0Vmlldywgbm90IE1v",
    "ZHVsYXJTcHJpdGVBbmltYXRvci48L3N1bW1hcnk+CiAgICAgICAgLy8vIDxzdW1tYXJ5PnRp",
    "cDogY2h1cmNoLWFsbGlhbmNlcy1kaWNlIOKAlCBxdWlja2VyIHJlZCB0aGllZiBmbGFzaDsg",
    "Y2h1cmNoIHBsYXlzIG9uZSByYW5kb20gdGhpZWYgYXQgYSB0aW1lLjwvc3VtbWFyeT4KICAg",
    "ICAgICBwdWJsaWMgY29uc3QgZmxvYXQgVGhpZWZHbGludFNlY29uZHMgPSAwLjEwZjsKCiAg",
    "ICAgICAgcHVibGljIHZvaWQgRmxhc2hUaGllZkdsaW50KCkKICAgICAgICB7CiAgICAgICAg",
    "ICAgIFN0b3BDb3JvdXRpbmUobmFtZW9mKFRoaWVmR2xpbnRSb3V0aW5lKSk7CiAgICAgICAg",
    "ICAgIFN0YXJ0Q29yb3V0aW5lKFRoaWVmR2xpbnRSb3V0aW5lKCkpOwogICAgICAgIH0KCiAg",
    "ICAgICAgU3lzdGVtLkNvbGxlY3Rpb25zLklFbnVtZXJhdG9yIFRoaWVmR2xpbnRSb3V0aW5l",
    "KCkKICAgICAgICB7CiAgICAgICAgICAgIC8vIExheWVyU2V0IGlzIGEgc3RydWN0OyBkbyBu",
    "b3QgY29tcGFyZSBpdCB0byBudWxsLgogICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJl",
    "TW9kdWxhckxheWVycygpOwogICAgICAgICAgICBJbWFnZSB0YXJnZXQgPSBsYXllcnMuYm9k",
    "eSAhPSBudWxsID8gbGF5ZXJzLmJvZHkgOiBHZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAg",
    "ICAgICAgIGlmICh0YXJnZXQgPT0gbnVsbCkgeWllbGQgYnJlYWs7CiAgICAgICAgICAgIENv",
    "bG9yIG9yaWcgPSB0YXJnZXQuY29sb3I7CiAgICAgICAgICAgIHRhcmdldC5jb2xvciA9IG5l",
    "dyBDb2xvcigxZiwgMC4xNWYsIDAuMTJmLCAxZik7CiAgICAgICAgICAgIHlpZWxkIHJldHVy",
    "biBuZXcgV2FpdEZvclNlY29uZHNSZWFsdGltZShUaGllZkdsaW50U2Vjb25kcyk7CiAgICAg",
    "ICAgICAgIGlmICh0YXJnZXQgIT0gbnVsbCkgdGFyZ2V0LmNvbG9yID0gb3JpZzsKICAgICAg",
    "ICB9CiAgICB9CgogICAgLy8vIDxzdW1tYXJ5PgogICAgLy8vIEVtYmVkZGVkIGluIFBhcGVy",
    "RG9sbFNlYXRWaWV3LmNzIHNvIEZvcmNlIFN5bmMgYWx3YXlzIGxhbmRzIHRoZSB0eXBlIHdp",
    "dGggYW4KICAgIC8vLyBBdG9taWNDcml0aWNhbCBVSSBmaWxlLiBOYW1lZCB0aGluIE1vbm9T",
    "Y3JpcHQgYXQgUGV3U2VhdEhvdmVySGlnaGxpZ2h0LmNzIGJpbmRzIHNjZW5lL3ByZWZhYiBt",
    "X1NjcmlwdC4KICAgIC8vLyB0aXA6IGZpeC1jaHVyY2gtcmVjcnVpdC1pbnNwZWN0IOKAlCBT",
    "b2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgIC8vIHRpcDogZml4LWdhbWVsb29w",
    "LWV4Y2VwdGlvbi1jczAyNDYg4oCUIFRpcExhZGRlciBjb21wYW5pb24gKEdhbWVMb29wIENT",
    "MDI0Nik7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4",
    "LWNodXJjaC1iYWNrZHJvcC1zZWF0cyDigJQgVGlwTGFkZGVyIFBhcGVyRG9sbFNlYXRWaWV3",
    "IGhvc3QgRm9yY2VPdmVyd3JpdGU7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgog",
    "ICAgLy8vIHRpcDogZml4LXRpcGVzY2FwZS1zeW5jLXBhaXIg4oCUIFN5bmMrVGlwRXNjYXBl",
    "IHBhaXIgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgIC8v",
    "LyB0aXA6IGZpeC10aXBlc2NhcGUtY2hhcmRicGF0aC1jczAxMjgg4oCUIFRpcEVzY2FwZSBD",
    "UzAxMjggY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgIC8v",
    "LyB0aXA6IGZpeC1tZW51bGVzcy1jczE1MjUg4oCUIE1lbnVMZXNzIENTMTUyNSBjb21wYW5p",
    "b247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LWNo",
    "dXJjaC1taXNzaW5nLXNjcmlwdHMg4oCUIGVtcHR5IHN0dWIgcHJldmlvdXNseSDihpIgInJl",
    "ZmVyZW5jZWQgc2NyaXB0IChVbmtub3duKSBvbiB0aGlzIEJlaGF2aW91ciBpcyBtaXNzaW5n",
    "ISIuCiAgICAvLy8gSG92ZXIvc2VsZWN0ID0gdGhpbiBnb2xkIG91dGxpbmUgZnJhbWUgKG5v",
    "dCBhbiBvcGFxdWUgZmlsbCkgc28gdGhlIGF2YXRhciBzdGF5cyB2aXNpYmxlLgogICAgLy8v",
    "IDwvc3VtbWFyeT4KICAgIFtEaXNhbGxvd011bHRpcGxlQ29tcG9uZW50XQogICAgcHVibGlj",
    "IHBhcnRpYWwgY2xhc3MgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IDogTW9ub0JlaGF2aW91ciwg",
    "SVBvaW50ZXJFbnRlckhhbmRsZXIsIElQb2ludGVyRXhpdEhhbmRsZXIsIElQb2ludGVyQ2xp",
    "Y2tIYW5kbGVyCiAgICB7CiAgICAgICAgY29uc3Qgc3RyaW5nIFJpbU5hbWUgPSAiUGV3SG92",
    "ZXJSaW0iOwogICAgICAgIGNvbnN0IHN0cmluZyBSaXZhbHJ5Q292ZXJOYW1lID0gIlJpdmFs",
    "cnlDb3ZlciI7CiAgICAgICAgY29uc3QgaW50IE91dGxpbmVUZXhTaXplID0gMzI7CiAgICAg",
    "ICAgY29uc3QgaW50IE91dGxpbmVUaGlja25lc3MgPSAzOwogICAgICAgIHN0YXRpYyByZWFk",
    "b25seSBWZWN0b3IzIEhvdmVyU2NhbGUgPSBuZXcgVmVjdG9yMygxLjA2ZiwgMS4wNmYsIDFm",
    "KTsKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgUmltSWRsZSA9IG5ldyBDb2xvcigx",
    "ZiwgMC45MmYsIDAuNDBmLCAwZik7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IENvbG9yIFJp",
    "bUhvdmVyID0gbmV3IENvbG9yKDFmLCAwLjkyZiwgMC4zNWYsIDFmKTsKICAgICAgICBzdGF0",
    "aWMgcmVhZG9ubHkgQ29sb3IgUmltU2VsZWN0ZWQgPSBuZXcgQ29sb3IoMWYsIDAuODJmLCAw",
    "LjIwZiwgMWYpOwogICAgICAgIC8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIHB1",
    "cnBsZSBhbHBoYSBvdXRsaW5lIHRoYXQgZm9sbG93cyB0aGUgYm9keSBzcHJpdGUuCiAgICAg",
    "ICAgLy8gdGlwOiBjaHVyY2gtYWxsaWFuY2VzLWRpY2Ug4oCUIHNhbWUgcHVycGxlIHJpdmFs",
    "cnkgLyBvcmFuZ2UgZnJpZW5kIHJpbXMsIHF1aWV0ZXIgYWxwaGEuCiAgICAgICAgc3RhdGlj",
    "IHJlYWRvbmx5IENvbG9yIFJpdmFscnlDb3ZlckNvbG9yID0gbmV3IENvbG9yKDAuNTVmLCAw",
    "LjE2ZiwgMC43OGYsIDAuNDhmKTsKICAgICAgICAvLyB0aXA6IHNwcml0ZS1odWctaGlnaGxp",
    "Z2h0IOKAlCBvcmFuZ2UgYWxwaGEgb3V0bGluZSB0aGF0IGZvbGxvd3MgdGhlIGJvZHkgc3By",
    "aXRlLgogICAgICAgIC8vIHRpcDogY2xlYW4tb3JhbmdlLWhpZ2hsaWdodCDigJQgY2xlYW5l",
    "ciBhbWJlci1vcmFuZ2UgZnJpZW5kIHJpbTsgbGVzcyBuZW9uIHRoYW4gdGhlIHByaW9yIG1h",
    "cmsuCiAgICAgICAgc3RhdGljIHJlYWRvbmx5IENvbG9yIEZyaWVuZENvdmVyQ29sb3IgPSBu",
    "ZXcgQ29sb3IoMC43OGYsIDAuNTJmLCAwLjI4ZiwgMC40MGYpOwogICAgICAgIGNvbnN0IHN0",
    "cmluZyBGcmllbmRDb3Zlck5hbWUgPSAiRnJpZW5kQ292ZXIiOwogICAgICAgIGNvbnN0IHN0",
    "cmluZyBTcHJpdGVMaW5rT3V0bGluZU5hbWUgPSAiU3ByaXRlTGlua091dGxpbmUiOwogICAg",
    "ICAgIGNvbnN0IGludCBBbHBoYU91dGxpbmVSYWRpdXMgPSAxOwogICAgICAgIGNvbnN0IGZs",
    "b2F0IEFscGhhT3BhcXVlID0gMC4xMmY7CgogICAgICAgIHN0YXRpYyBTcHJpdGUgc19vdXRs",
    "aW5lU3ByaXRlOwogICAgICAgIHN0YXRpYyByZWFkb25seSBEaWN0aW9uYXJ5PHN0cmluZywg",
    "U3ByaXRlPiBzX2FscGhhT3V0bGluZXMgPSBuZXcgRGljdGlvbmFyeTxzdHJpbmcsIFNwcml0",
    "ZT4oKTsKCiAgICAgICAgSW1hZ2UgcmltOwogICAgICAgIEltYWdlIHJpdmFscnlDb3ZlcjsK",
    "ICAgICAgICBJbWFnZSBmcmllbmRDb3ZlcjsKICAgICAgICBpbnQgbGFzdExpbmtTb3VyY2VI",
    "YXNoOwogICAgICAgIFZlY3RvcjMgYmFzZVNjYWxlID0gVmVjdG9yMy5vbmU7CiAgICAgICAg",
    "Ym9vbCBob3ZlcmluZzsKICAgICAgICBib29sIG1lbnVMb2NrZWQ7CiAgICAgICAgYm9vbCBr",
    "ZXlib2FyZEZvY3VzZWQ7CiAgICAgICAgYm9vbCBvY2N1cGllZCA9IHRydWU7CiAgICAgICAg",
    "Ym9vbCByaXZhbHJ5Q292ZXJlZDsKICAgICAgICBib29sIGZyaWVuZENvdmVyZWQ7CiAgICAg",
    "ICAgUmVjcnVpdEluc3RhbmNlIGJvdW5kUmVjcnVpdDsKICAgICAgICBBY3Rpb24gb25Ib3Zl",
    "ckluZm87CiAgICAgICAgQWN0aW9uIG9uUmlnaHRDbGljazsKCiAgICAgICAgcHVibGljIHN0",
    "YXRpYyBQZXdTZWF0SG92ZXJIaWdobGlnaHQgRW5zdXJlKAogICAgICAgICAgICBHYW1lT2Jq",
    "ZWN0IGdvLAogICAgICAgICAgICBib29sIGlzT2NjdXBpZWQsCiAgICAgICAgICAgIEFjdGlv",
    "biBvbkhvdmVySW5mbyA9IG51bGwsCiAgICAgICAgICAgIEFjdGlvbiBvblJpZ2h0Q2xpY2sg",
    "PSBudWxsKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGdvID09IG51bGwpIHJldHVybiBu",
    "dWxsOwogICAgICAgICAgICB2YXIgaCA9IGdvLkdldENvbXBvbmVudDxQZXdTZWF0SG92ZXJI",
    "aWdobGlnaHQ+KCk7CiAgICAgICAgICAgIGlmIChoID09IG51bGwpIGggPSBnby5BZGRDb21w",
    "b25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpOwogICAgICAgICAgICBoLkNvbmZpZ3Vy",
    "ZShpc09jY3VwaWVkLCBvbkhvdmVySW5mbywgb25SaWdodENsaWNrKTsKICAgICAgICAgICAg",
    "cmV0dXJuIGg7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBDb25maWd1cmUoYm9v",
    "bCBpc09jY3VwaWVkLCBBY3Rpb24gb25Ib3ZlckluZm8gPSBudWxsLCBBY3Rpb24gb25SaWdo",
    "dENsaWNrID0gbnVsbCkKICAgICAgICB7CiAgICAgICAgICAgIG9jY3VwaWVkID0gaXNPY2N1",
    "cGllZDsKICAgICAgICAgICAgdGhpcy5vbkhvdmVySW5mbyA9IG9uSG92ZXJJbmZvOwogICAg",
    "ICAgICAgICB0aGlzLm9uUmlnaHRDbGljayA9IG9uUmlnaHRDbGljazsKICAgICAgICAgICAg",
    "aWYgKCFob3ZlcmluZyAmJiAhbWVudUxvY2tlZCAmJiAha2V5Ym9hcmRGb2N1c2VkKSBiYXNl",
    "U2NhbGUgPSB0cmFuc2Zvcm0ubG9jYWxTY2FsZTsKICAgICAgICAgICAgRW5zdXJlUmltKCk7",
    "CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgICAgIGlmICghb2NjdXBpZWQp",
    "CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGhvdmVyaW5nID0gZmFsc2U7CiAgICAg",
    "ICAgICAgICAgICBtZW51TG9ja2VkID0gZmFsc2U7CiAgICAgICAgICAgICAgICBrZXlib2Fy",
    "ZEZvY3VzZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIHJpdmFscnlDb3ZlcmVkID0gZmFs",
    "c2U7CiAgICAgICAgICAgICAgICBmcmllbmRDb3ZlcmVkID0gZmFsc2U7CiAgICAgICAgICAg",
    "ICAgICBib3VuZFJlY3J1aXQgPSBudWxsOwogICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxv",
    "Y2FsU2NhbGUgPSBiYXNlU2NhbGU7CiAgICAgICAgICAgICAgICBBcHBseVJpdmFscnlDb3Zl",
    "cigpOwogICAgICAgICAgICAgICAgQXBwbHlGcmllbmRDb3ZlcigpOwogICAgICAgICAgICB9",
    "CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiByaXZhbHJ5LWhpZ2hsaWdo",
    "dCDigJQgY2h1cmNoL3dhcmJhbmQgdmlld3MgcmVtZW1iZXIgd2hvIHRoaXMgY2hyb21lIGJl",
    "bG9uZ3MgdG8uPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEJpbmRSZWNydWl0KFJl",
    "Y3J1aXRJbnN0YW5jZSByZWNydWl0KQogICAgICAgIHsKICAgICAgICAgICAgYm91bmRSZWNy",
    "dWl0ID0gcmVjcnVpdDsKICAgICAgICAgICAgUmVmcmVzaExpbmtIaWdobGlnaHQoKTsKICAg",
    "ICAgICB9CgogICAgICAgIHB1YmxpYyBSZWNydWl0SW5zdGFuY2UgQm91bmRSZWNydWl0ID0+",
    "IGJvdW5kUmVjcnVpdDsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyB0aXA6",
    "IHNwcml0ZS1odWctaGlnaGxpZ2h0IOKAlCBwdXJwbGUgYWxwaGEgb3V0bGluZSB0aGF0IGh1",
    "Z3MgdGhlIGJvZHkgc3ByaXRlIHdoaWxlCiAgICAgICAgLy8vIHRoaXMgdW5pdCBpcyBhIGxp",
    "dmUgcml2YWwgb2YgdGhlIHNlbGVjdGVkIGNodXJjaCBvciB3YXJiYW5kIHVuaXQuIE5vIHBl",
    "dy1yZWN0YW5nbGUgYm94LgogICAgICAgIC8vLyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91",
    "Y2hlZC4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFNldFJp",
    "dmFscnlDb3Zlcihib29sIGNvdmVyZWQpCiAgICAgICAgewogICAgICAgICAgICByaXZhbHJ5",
    "Q292ZXJlZCA9IGNvdmVyZWQgJiYgb2NjdXBpZWQ7CiAgICAgICAgICAgIGlmIChyaXZhbHJ5",
    "Q292ZXJlZCkgZnJpZW5kQ292ZXJlZCA9IGZhbHNlOwogICAgICAgICAgICBBcHBseVJpdmFs",
    "cnlDb3ZlcigpOwogICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgfQoK",
    "ICAgICAgICBwdWJsaWMgYm9vbCBJc1JpdmFscnlDb3ZlcmVkID0+IHJpdmFscnlDb3ZlcmVk",
    "OwoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIHRpcDogbmVnb3RpYXRlLWJy",
    "aWJlIC8gc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIG9yYW5nZSBhbHBoYSBvdXRsaW5lIHRo",
    "YXQgaHVncyB0aGUgYm9keSBzcHJpdGUuCiAgICAgICAgLy8vIHRpcDogY2xlYW4tb3Jhbmdl",
    "LWhpZ2hsaWdodCDigJQgcXVpZXRlciBjbGVhbmVyIG9yYW5nZSByaW0gYXJvdW5kIHRoZSBz",
    "cHJpdGUsIG5vdCBhIGZpbGxlZCBib3guCiAgICAgICAgLy8vIFJpdmFsIHB1cnBsZSB3aW5z",
    "IGlmIGJvdGggd291bGQgYXBwbHkuIE5vIHBldy1yZWN0YW5nbGUgYm94LgogICAgICAgIC8v",
    "LyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0RnJpZW5kQ292ZXIoYm9vbCBj",
    "b3ZlcmVkKQogICAgICAgIHsKICAgICAgICAgICAgZnJpZW5kQ292ZXJlZCA9IGNvdmVyZWQg",
    "JiYgb2NjdXBpZWQgJiYgIXJpdmFscnlDb3ZlcmVkOwogICAgICAgICAgICBBcHBseUZyaWVu",
    "ZENvdmVyKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgYm9vbCBJc0ZyaWVuZENvdmVy",
    "ZWQgPT4gZnJpZW5kQ292ZXJlZDsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PlJlYnVpbGQgcml2",
    "YWxyeS9mcmllbmQgYXJ0IGFmdGVyIHRoZSBib2R5IG9yIGZhY2Ugc3ByaXRlIGNoYW5nZXMu",
    "PC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFJlZnJlc2hMaW5rSGlnaGxpZ2h0KCkK",
    "ICAgICAgICB7CiAgICAgICAgICAgIGxhc3RMaW5rU291cmNlSGFzaCA9IDA7CiAgICAgICAg",
    "ICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIo",
    "KTsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT5LZWVwIHBldy9hdmF0YXIgaGln",
    "aGxpZ2h0IHdoaWxlIHRoZSBMTUIgdW5pdCBzdGF0cyBtZW51IGlzIG9wZW4uPC9zdW1tYXJ5",
    "PgogICAgICAgIHB1YmxpYyB2b2lkIFNldE1lbnVMb2NrZWQoYm9vbCBsb2NrZWQpCiAgICAg",
    "ICAgewogICAgICAgICAgICBtZW51TG9ja2VkID0gbG9ja2VkICYmIG9jY3VwaWVkOwogICAg",
    "ICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIGJvb2wg",
    "SXNNZW51TG9ja2VkID0+IG1lbnVMb2NrZWQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAg",
    "ICAgICAvLy8gdGlwOiBrZXlib2FyZC1zZWxlY3RvciDigJQgV0FTRC9hcnJvd3MgbW92ZSBw",
    "ZXcgZm9jdXMgKG1vdXNlIGhvdmVyIHN0aWxsIHdvcmtzKS4KICAgICAgICAvLy8gU29mdFBy",
    "b21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAg",
    "ICBwdWJsaWMgdm9pZCBTZXRLZXlib2FyZEZvY3VzZWQoYm9vbCBmb2N1c2VkKQogICAgICAg",
    "IHsKICAgICAgICAgICAga2V5Ym9hcmRGb2N1c2VkID0gZm9jdXNlZCAmJiBvY2N1cGllZDsK",
    "ICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBi",
    "b29sIElzS2V5Ym9hcmRGb2N1c2VkID0+IGtleWJvYXJkRm9jdXNlZDsKCiAgICAgICAgcHVi",
    "bGljIGJvb2wgSXNIb3ZlcmluZyA9PiBob3ZlcmluZzsKCiAgICAgICAgYm9vbCBDYW5SZW9y",
    "ZGVyU2VhdFNpYmxpbmdzKCkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghaXNBY3RpdmVB",
    "bmRFbmFibGVkKSByZXR1cm4gZmFsc2U7CiAgICAgICAgICAgIGlmICghZ2FtZU9iamVjdC5h",
    "Y3RpdmVJbkhpZXJhcmNoeSkgcmV0dXJuIGZhbHNlOwogICAgICAgICAgICBUcmFuc2Zvcm0g",
    "cCA9IHRyYW5zZm9ybS5wYXJlbnQ7CiAgICAgICAgICAgIGlmIChwICE9IG51bGwgJiYgIXAu",
    "Z2FtZU9iamVjdC5hY3RpdmVJbkhpZXJhcmNoeSkgcmV0dXJuIGZhbHNlOwogICAgICAgICAg",
    "ICByZXR1cm4gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIHZvaWQgRW5zdXJlUmltKCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIGlmIChyaW0gPT0gbnVsbCkKICAgICAgICAgICAgewogICAg",
    "ICAgICAgICAgICAgdmFyIGV4aXN0aW5nID0gdHJhbnNmb3JtLkZpbmQoUmltTmFtZSk7CiAg",
    "ICAgICAgICAgICAgICBpZiAoZXhpc3RpbmcgIT0gbnVsbCkKICAgICAgICAgICAgICAgICAg",
    "ICByaW0gPSBleGlzdGluZy5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIH0K",
    "ICAgICAgICAgICAgaWYgKHJpbSA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICB2YXIgZ28gPSBuZXcgR2FtZU9iamVjdChSaW1OYW1lLCB0eXBlb2YoUmVjdFRyYW5z",
    "Zm9ybSksIHR5cGVvZihJbWFnZSkpOwogICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLlNl",
    "dFBhcmVudCh0cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAgICAgICAgICAgIC8vIEJlaGluZCBi",
    "b2R5IGFydDogYm9yZGVyIHNpdHMgaW4gdGhlIDZweCBoYWxvIG91dHNpZGUgdGhlIHNwcml0",
    "ZSByZWN0LgogICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLlNldEFzRmlyc3RTaWJsaW5n",
    "KCk7CiAgICAgICAgICAgICAgICB2YXIgcnQgPSBnby5HZXRDb21wb25lbnQ8UmVjdFRyYW5z",
    "Zm9ybT4oKTsKICAgICAgICAgICAgICAgIHJ0LmFuY2hvck1pbiA9IFZlY3RvcjIuemVybzsK",
    "ICAgICAgICAgICAgICAgIHJ0LmFuY2hvck1heCA9IFZlY3RvcjIub25lOwogICAgICAgICAg",
    "ICAgICAgcnQub2Zmc2V0TWluID0gbmV3IFZlY3RvcjIoLTZmLCAtNmYpOwogICAgICAgICAg",
    "ICAgICAgcnQub2Zmc2V0TWF4ID0gbmV3IFZlY3RvcjIoNmYsIDZmKTsKICAgICAgICAgICAg",
    "ICAgIHJpbSA9IGdvLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQoKICAg",
    "ICAgICAgICAgLy8gVXBncmFkZSBsZWdhY3kgc29saWQtZmlsbCByaW1zIOKGkiBzbGljZWQg",
    "b3V0bGluZSAodHJhbnNwYXJlbnQgY2VudGVyKS4KICAgICAgICAgICAgQXBwbHlPdXRsaW5l",
    "U3R5bGUocmltKTsKICAgICAgICAgICAgcmltLmVuYWJsZWQgPSBvY2N1cGllZDsKICAgICAg",
    "ICAgICAgcmltLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKHJpbS5j",
    "b2xvci5hID4gMC4wMWYgJiYgIWhvdmVyaW5nICYmICFtZW51TG9ja2VkICYmICFrZXlib2Fy",
    "ZEZvY3VzZWQpCiAgICAgICAgICAgICAgICByaW0uY29sb3IgPSBSaW1JZGxlOwogICAgICAg",
    "IH0KCiAgICAgICAgc3RhdGljIHZvaWQgQXBwbHlPdXRsaW5lU3R5bGUoSW1hZ2UgaW1nKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKGltZyA9PSBudWxsKSByZXR1cm47CiAgICAgICAg",
    "ICAgIGltZy5zcHJpdGUgPSBHZXRPdXRsaW5lU3ByaXRlKCk7CiAgICAgICAgICAgIGltZy50",
    "eXBlID0gSW1hZ2UuVHlwZS5TbGljZWQ7CiAgICAgICAgICAgIGltZy5wcmVzZXJ2ZUFzcGVj",
    "dCA9IGZhbHNlOwogICAgICAgICAgICBpbWcuZmlsbENlbnRlciA9IGZhbHNlOyAvLyBiZWx0",
    "LWFuZC1zdXNwZW5kZXJzOiBuZXZlciBwYWludCBvcGFxdWUgY2VudGVyCiAgICAgICAgICAg",
    "IGltZy5waXhlbHNQZXJVbml0TXVsdGlwbGllciA9IDFmOwogICAgICAgIH0KCiAgICAgICAg",
    "Ly8vIDxzdW1tYXJ5PlJ1bnRpbWUgOS1zbGljZSB3aGl0ZSBib3JkZXI7IHRpbnRlZCB2aWEg",
    "SW1hZ2UuY29sb3IuIENlbnRlciBzdGF5cyBjbGVhci48L3N1bW1hcnk+CiAgICAgICAgc3Rh",
    "dGljIFNwcml0ZSBHZXRPdXRsaW5lU3ByaXRlKCkKICAgICAgICB7CiAgICAgICAgICAgIGlm",
    "IChzX291dGxpbmVTcHJpdGUgIT0gbnVsbCkgcmV0dXJuIHNfb3V0bGluZVNwcml0ZTsKCiAg",
    "ICAgICAgICAgIHZhciB0ZXggPSBuZXcgVGV4dHVyZTJEKE91dGxpbmVUZXhTaXplLCBPdXRs",
    "aW5lVGV4U2l6ZSwgVGV4dHVyZUZvcm1hdC5SR0JBMzIsIGZhbHNlKQogICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICBuYW1lID0gIlBld0hvdmVyT3V0bGluZVRleCIsCiAgICAgICAg",
    "ICAgICAgICBmaWx0ZXJNb2RlID0gRmlsdGVyTW9kZS5CaWxpbmVhciwKICAgICAgICAgICAg",
    "ICAgIHdyYXBNb2RlID0gVGV4dHVyZVdyYXBNb2RlLkNsYW1wLAogICAgICAgICAgICAgICAg",
    "aGlkZUZsYWdzID0gSGlkZUZsYWdzLkhpZGVBbmREb250U2F2ZQogICAgICAgICAgICB9OwoK",
    "ICAgICAgICAgICAgdmFyIGNsZWFyID0gbmV3IENvbG9yKDFmLCAxZiwgMWYsIDBmKTsKICAg",
    "ICAgICAgICAgdmFyIHNvbGlkID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIGludCB0ID0g",
    "T3V0bGluZVRoaWNrbmVzczsKICAgICAgICAgICAgZm9yIChpbnQgeSA9IDA7IHkgPCBPdXRs",
    "aW5lVGV4U2l6ZTsgeSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBmb3IgKGlu",
    "dCB4ID0gMDsgeCA8IE91dGxpbmVUZXhTaXplOyB4KyspCiAgICAgICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICAgICAgYm9vbCBlZGdlID0geCA8IHQgfHwgeSA8IHQgfHwgeCA+PSBP",
    "dXRsaW5lVGV4U2l6ZSAtIHQgfHwgeSA+PSBPdXRsaW5lVGV4U2l6ZSAtIHQ7CiAgICAgICAg",
    "ICAgICAgICAgICAgdGV4LlNldFBpeGVsKHgsIHksIGVkZ2UgPyBzb2xpZCA6IGNsZWFyKTsK",
    "ICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgfQogICAgICAgICAgICB0ZXguQXBwbHko",
    "ZmFsc2UsIGZhbHNlKTsgLy8ga2VlcCByZWFkYWJsZSBmb3IgU3ByaXRlLkNyZWF0ZQoKICAg",
    "ICAgICAgICAgLy8gYm9yZGVyID0gTC9CL1IvVCBpbiBwaXhlbHMgZm9yIEltYWdlLlR5cGUu",
    "U2xpY2VkCiAgICAgICAgICAgIHNfb3V0bGluZVNwcml0ZSA9IFNwcml0ZS5DcmVhdGUoCiAg",
    "ICAgICAgICAgICAgICB0ZXgsCiAgICAgICAgICAgICAgICBuZXcgUmVjdCgwZiwgMGYsIE91",
    "dGxpbmVUZXhTaXplLCBPdXRsaW5lVGV4U2l6ZSksCiAgICAgICAgICAgICAgICBuZXcgVmVj",
    "dG9yMigwLjVmLCAwLjVmKSwKICAgICAgICAgICAgICAgIDEwMGYsCiAgICAgICAgICAgICAg",
    "ICAwLAogICAgICAgICAgICAgICAgU3ByaXRlTWVzaFR5cGUuRnVsbFJlY3QsCiAgICAgICAg",
    "ICAgICAgICBuZXcgVmVjdG9yNCh0LCB0LCB0LCB0KSk7CiAgICAgICAgICAgIHNfb3V0bGlu",
    "ZVNwcml0ZS5uYW1lID0gIlBld0hvdmVyT3V0bGluZSI7CiAgICAgICAgICAgIHJldHVybiBz",
    "X291dGxpbmVTcHJpdGU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBPblBvaW50",
    "ZXJFbnRlcihQb2ludGVyRXZlbnREYXRhIGV2ZW50RGF0YSkKICAgICAgICB7CiAgICAgICAg",
    "ICAgIGlmICghb2NjdXBpZWQpIHJldHVybjsKICAgICAgICAgICAgaG92ZXJpbmcgPSB0cnVl",
    "OwogICAgICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgICAgICAvLyBCb3R0b20gZGlh",
    "bG9ndWUgb25seSDigJQgbmV2ZXIgb3BlbnMgc2VsZWN0aW9uIG1lbnUgLyBuZXZlciBsb2Nr",
    "cyBoaXJlIHNlbGVjdC4KICAgICAgICAgICAgb25Ib3ZlckluZm8/Lkludm9rZSgpOwogICAg",
    "ICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgT25Qb2ludGVyRXhpdChQb2ludGVyRXZlbnRE",
    "YXRhIGV2ZW50RGF0YSkKICAgICAgICB7CiAgICAgICAgICAgIGhvdmVyaW5nID0gZmFsc2U7",
    "CiAgICAgICAgICAgIC8vIE1lbnUgbG9jayBrZWVwcyByaW0vc2NhbGUgd2hpbGUgc3RhdHMg",
    "cGFuZWwgaXMgb3BlbiAoTE1CIHNlbGVjdCkuCiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7",
    "CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBPblBvaW50ZXJDbGljayhQb2ludGVy",
    "RXZlbnREYXRhIGV2ZW50RGF0YSkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghb2NjdXBp",
    "ZWQpIHJldHVybjsKICAgICAgICAgICAgaWYgKGV2ZW50RGF0YSAhPSBudWxsICYmIGV2ZW50",
    "RGF0YS5idXR0b24gPT0gUG9pbnRlckV2ZW50RGF0YS5JbnB1dEJ1dHRvbi5SaWdodCkKICAg",
    "ICAgICAgICAgICAgIG9uUmlnaHRDbGljaz8uSW52b2tlKCk7CiAgICAgICAgfQoKICAgICAg",
    "ICB2b2lkIE9uRGlzYWJsZSgpCiAgICAgICAgewogICAgICAgICAgICBob3ZlcmluZyA9IGZh",
    "bHNlOwogICAgICAgICAgICAvLyBLZWVwIG1lbnVMb2NrZWQgc28gcmUtZW5hYmxlIGFmdGVy",
    "IGJyaWVmIGRpc2FibGUgc3RpbGwgc2hvd3Mgc2VsZWN0aW9uLgogICAgICAgICAgICAvLyBT",
    "a2lwIEFwcGx5VmlzdWFsIHNpYmxpbmcgY2hhbmdlcyDigJQgUml2YWxyeUNvdmVyIC8gUGV3",
    "SG92ZXJSaW0gU2V0QXNMYXN0U2libGluZwogICAgICAgICAgICAvLyB0aHJvd3Mgd2hpbGUg",
    "dGhlIHNlYXQgKG9yIHBhcmVudCkgaXMgZGVhY3RpdmF0aW5nIG9uIHF1aXQuCiAgICAgICAg",
    "ICAgIGlmICghQ2FuUmVvcmRlclNlYXRTaWJsaW5ncygpKQogICAgICAgICAgICAgICAgcmV0",
    "dXJuOwogICAgICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAgICAgICAgdm9p",
    "ZCBBcHBseVZpc3VhbCgpCiAgICAgICAgewogICAgICAgICAgICBFbnN1cmVSaW0oKTsKICAg",
    "ICAgICAgICAgYm9vbCBsaXQgPSBvY2N1cGllZCAmJiAoaG92ZXJpbmcgfHwgbWVudUxvY2tl",
    "ZCB8fCBrZXlib2FyZEZvY3VzZWQpOwogICAgICAgICAgICBpZiAocmltICE9IG51bGwpCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJpbS5lbmFibGVkID0gb2NjdXBpZWQ7CiAg",
    "ICAgICAgICAgICAgICBpZiAoIWxpdCkgcmltLmNvbG9yID0gUmltSWRsZTsKICAgICAgICAg",
    "ICAgICAgIGVsc2UgcmltLmNvbG9yID0gbWVudUxvY2tlZCA/IFJpbVNlbGVjdGVkIDogUmlt",
    "SG92ZXI7CiAgICAgICAgICAgICAgICBpZiAoYm91bmRSZWNydWl0ICE9IG51bGwgJiYgRHJh",
    "ZnRDYXBSZXdhcmRzLklzQm91bnR5U2VhdChib3VuZFJlY3J1aXQpKQogICAgICAgICAgICAg",
    "ICAgICAgIHJpbS5jb2xvciA9IG5ldyBDb2xvcigxZiwgMC44MmYsIDAuMThmLCAwLjk1Zik7",
    "CiAgICAgICAgICAgIH0KICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBsaXQg",
    "PyBIb3ZlclNjYWxlIDogYmFzZVNjYWxlOwogICAgICAgICAgICBBcHBseVJpdmFscnlDb3Zl",
    "cigpOwogICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgfQoKICAgICAg",
    "ICB2b2lkIEhpZGVMZWdhY3lTZWF0Qm94ZXMoKQogICAgICAgIHsKICAgICAgICAgICAgSGlk",
    "ZU5hbWVkQ292ZXIoUml2YWxyeUNvdmVyTmFtZSwgcmVmIHJpdmFscnlDb3Zlcik7CiAgICAg",
    "ICAgICAgIEhpZGVOYW1lZENvdmVyKEZyaWVuZENvdmVyTmFtZSwgcmVmIGZyaWVuZENvdmVy",
    "KTsKICAgICAgICB9CgogICAgICAgIHZvaWQgSGlkZU5hbWVkQ292ZXIoc3RyaW5nIGNoaWxk",
    "TmFtZSwgcmVmIEltYWdlIGNvdmVyKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKGNvdmVy",
    "ID09IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBleGlzdGluZyA9",
    "IHRyYW5zZm9ybS5GaW5kKGNoaWxkTmFtZSk7CiAgICAgICAgICAgICAgICBpZiAoZXhpc3Rp",
    "bmcgIT0gbnVsbCkgY292ZXIgPSBleGlzdGluZy5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAg",
    "ICAgICAgICAgIH0KICAgICAgICAgICAgaWYgKGNvdmVyID09IG51bGwpIHJldHVybjsKICAg",
    "ICAgICAgICAgY292ZXIuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICBjb3Zlci5nYW1l",
    "T2JqZWN0LlNldEFjdGl2ZShmYWxzZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIEFwcGx5",
    "Uml2YWxyeUNvdmVyKCkKICAgICAgICB7CiAgICAgICAgICAgIEhpZGVMZWdhY3lTZWF0Qm94",
    "ZXMoKTsKICAgICAgICAgICAgQXBwbHlTcHJpdGVIdWdIaWdobGlnaHQoKTsKICAgICAgICB9",
    "CgogICAgICAgIHZvaWQgQXBwbHlGcmllbmRDb3ZlcigpCiAgICAgICAgewogICAgICAgICAg",
    "ICBIaWRlTGVnYWN5U2VhdEJveGVzKCk7CiAgICAgICAgICAgIEFwcGx5U3ByaXRlSHVnSGln",
    "aGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIExhdGVVcGRhdGUoKQogICAgICAg",
    "IHsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCB8fCAoIXJpdmFscnlDb3ZlcmVkICYmICFm",
    "cmllbmRDb3ZlcmVkKSkgcmV0dXJuOwogICAgICAgICAgICBpbnQgaGFzaCA9IENvbXB1dGVM",
    "aW5rU291cmNlSGFzaCgpOwogICAgICAgICAgICBpZiAoaGFzaCAhPSBsYXN0TGlua1NvdXJj",
    "ZUhhc2gpCiAgICAgICAgICAgICAgICBBcHBseVNwcml0ZUh1Z0hpZ2hsaWdodCgpOwogICAg",
    "ICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyB0aXA6IHNwcml0ZS1o",
    "dWctaGlnaGxpZ2h0IOKAlCBwYWludCBwdXJwbGUvb3JhbmdlIGZyb20gYm9keSAoYW5kIHZp",
    "c2libGUgbGF5ZXIpIGFscGhhLgogICAgICAgIC8vLyBNaXNzaW5nIHNwcml0ZSBmYWxscyBi",
    "YWNrIHRvIGEgdGlnaHQgb3V0bGluZSBvZiB0aGUgZHJhd24gYm9keSByZWN0LgogICAgICAg",
    "IC8vLyA8L3N1bW1hcnk+CiAgICAgICAgdm9pZCBBcHBseVNwcml0ZUh1Z0hpZ2hsaWdodCgp",
    "CiAgICAgICAgewogICAgICAgICAgICBIaWRlTGVnYWN5U2VhdEJveGVzKCk7CiAgICAgICAg",
    "ICAgIGJvb2wgc2hvd1JpdmFsID0gb2NjdXBpZWQgJiYgcml2YWxyeUNvdmVyZWQ7CiAgICAg",
    "ICAgICAgIGJvb2wgc2hvd0ZyaWVuZCA9IG9jY3VwaWVkICYmIGZyaWVuZENvdmVyZWQgJiYg",
    "IXJpdmFscnlDb3ZlcmVkOwogICAgICAgICAgICBDb2xvciBjb2xvciA9IHNob3dSaXZhbCA/",
    "IFJpdmFscnlDb3ZlckNvbG9yIDogRnJpZW5kQ292ZXJDb2xvcjsKICAgICAgICAgICAgdmFy",
    "IHNvdXJjZXMgPSBDb2xsZWN0VmlzaWJsZUJvZHlJbWFnZXMoKTsKICAgICAgICAgICAgdmFy",
    "IHVzZWQgPSBuZXcgSGFzaFNldDxJbWFnZT4oKTsKCiAgICAgICAgICAgIGlmIChzaG93Uml2",
    "YWwgfHwgc2hvd0ZyaWVuZCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZm9yIChp",
    "bnQgaSA9IDA7IGkgPCBzb3VyY2VzLkNvdW50OyBpKyspCiAgICAgICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICAgICAgSW1hZ2Ugc3JjID0gc291cmNlc1tpXTsKICAgICAgICAgICAg",
    "ICAgICAgICBpZiAoc3JjID09IG51bGwpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAg",
    "IEltYWdlIG91dGxpbmUgPSBFbnN1cmVTcHJpdGVMaW5rT3V0bGluZShzcmMpOwogICAgICAg",
    "ICAgICAgICAgICAgIGlmIChvdXRsaW5lID09IG51bGwpIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgICAgIHVzZWQuQWRkKG91dGxpbmUpOwogICAgICAgICAgICAgICAgICAgIFBhaW50",
    "U3ByaXRlSHVnKHNyYywgb3V0bGluZSwgY29sb3IpOwogICAgICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICB9CgogICAgICAgICAgICBIaWRlVW51c2VkU3ByaXRlTGlua091dGxpbmVzKHVz",
    "ZWQpOwogICAgICAgICAgICBsYXN0TGlua1NvdXJjZUhhc2ggPSBDb21wdXRlTGlua1NvdXJj",
    "ZUhhc2goKTsKICAgICAgICAgICAgaWYgKENhblJlb3JkZXJTZWF0U2libGluZ3MoKSkKICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIHJpbVRmID0gdHJhbnNmb3JtLkZpbmQo",
    "UmltTmFtZSk7CiAgICAgICAgICAgICAgICBpZiAocmltVGYgIT0gbnVsbCkgcmltVGYuU2V0",
    "QXNMYXN0U2libGluZygpOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBMaXN0",
    "PEltYWdlPiBDb2xsZWN0VmlzaWJsZUJvZHlJbWFnZXMoKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgdmFyIGxpc3QgPSBuZXcgTGlzdDxJbWFnZT4oNCk7CiAgICAgICAgICAgIHZhciBzZWF0",
    "ID0gR2V0Q29tcG9uZW50PFBhcGVyRG9sbFNlYXRWaWV3PigpOwogICAgICAgICAgICBpZiAo",
    "c2VhdCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBBZGRWaXNpYmxl",
    "Qm9keUltYWdlKGxpc3QsIHNlYXQuYm9keUxheWVyKTsKICAgICAgICAgICAgICAgIEFkZFZp",
    "c2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5vdXRmaXRMYXllcik7CiAgICAgICAgICAgICAg",
    "ICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQuaGVhZExheWVyKTsKICAgICAgICAg",
    "ICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5wcm9wTGF5ZXIpOwogICAg",
    "ICAgICAgICAgICAgQWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0Lm1vb2RMYXllcik7",
    "CiAgICAgICAgICAgICAgICAvLyBNaXNzaW5nIHNwcml0ZSBzdGlsbCBodWdzIHRoZSBib2R5",
    "IGxheWVyIHJlY3QsIG5ldmVyIHRoZSBwZXcgcm9vdC4KICAgICAgICAgICAgICAgIGlmIChs",
    "aXN0LkNvdW50ID09IDAgJiYgc2VhdC5ib2R5TGF5ZXIgIT0gbnVsbCAmJiAhSXNMaW5rQ2hy",
    "b21lSW1hZ2Uoc2VhdC5ib2R5TGF5ZXIpKQogICAgICAgICAgICAgICAgICAgIGxpc3QuQWRk",
    "KHNlYXQuYm9keUxheWVyKTsKICAgICAgICAgICAgICAgIHJldHVybiBsaXN0OwogICAgICAg",
    "ICAgICB9CgogICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIEdldENvbXBv",
    "bmVudDxJbWFnZT4oKSk7CiAgICAgICAgICAgIHZhciBjaGlsZHJlbiA9IEdldENvbXBvbmVu",
    "dHNJbkNoaWxkcmVuPEltYWdlPih0cnVlKTsKICAgICAgICAgICAgaWYgKGNoaWxkcmVuICE9",
    "IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBp",
    "IDwgY2hpbGRyZW4uTGVuZ3RoOyBpKyspCiAgICAgICAgICAgICAgICAgICAgQWRkVmlzaWJs",
    "ZUJvZHlJbWFnZShsaXN0LCBjaGlsZHJlbltpXSk7CiAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgaWYgKGxpc3QuQ291bnQgPT0gMCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "dmFyIGhvc3QgPSBHZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgICAgICBpZiAo",
    "aG9zdCAhPSBudWxsICYmICFJc0xpbmtDaHJvbWVJbWFnZShob3N0KSkKICAgICAgICAgICAg",
    "ICAgICAgICBsaXN0LkFkZChob3N0KTsKICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1",
    "cm4gbGlzdDsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyB2b2lkIEFkZFZpc2libGVCb2R5",
    "SW1hZ2UoTGlzdDxJbWFnZT4gbGlzdCwgSW1hZ2UgaW1nKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgaWYgKGltZyA9PSBudWxsIHx8ICFpbWcuZW5hYmxlZCB8fCBpbWcuc3ByaXRlID09IG51",
    "bGwpIHJldHVybjsKICAgICAgICAgICAgaWYgKElzTGlua0Nocm9tZUltYWdlKGltZykpIHJl",
    "dHVybjsKICAgICAgICAgICAgaWYgKGxpc3QuQ29udGFpbnMoaW1nKSkgcmV0dXJuOwogICAg",
    "ICAgICAgICBsaXN0LkFkZChpbWcpOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIGJvb2wg",
    "SXNMaW5rQ2hyb21lSW1hZ2UoSW1hZ2UgaW1nKQogICAgICAgIHsKICAgICAgICAgICAgaWYg",
    "KGltZyA9PSBudWxsKSByZXR1cm4gdHJ1ZTsKICAgICAgICAgICAgVHJhbnNmb3JtIHQgPSBp",
    "bWcudHJhbnNmb3JtOwogICAgICAgICAgICB3aGlsZSAodCAhPSBudWxsKQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBzdHJpbmcgbiA9IHQubmFtZTsKICAgICAgICAgICAgICAg",
    "IGlmIChuID09IFJpbU5hbWUgfHwgbiA9PSBSaXZhbHJ5Q292ZXJOYW1lIHx8IG4gPT0gRnJp",
    "ZW5kQ292ZXJOYW1lCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSBTcHJpdGVMaW5rT3V0",
    "bGluZU5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09IFZpY3RvcnlTdGFyQmFkZ2Uu",
    "Q2hpbGROYW1lIHx8IG4gPT0gIlN0YXJJY29uIiB8fCBuID09ICJTdGFyQmciCiAgICAgICAg",
    "ICAgICAgICAgICAgfHwgbiA9PSBGYXZvcml0ZUhlYXJ0QmFkZ2UuQ2hpbGROYW1lIHx8IG4g",
    "PT0gIkhlYXJ0SWNvbiIKICAgICAgICAgICAgICAgICAgICB8fCBuID09IEJvb2ttYXJrUGV3",
    "QmFkZ2UuQ2hpbGROYW1lIHx8IG4gPT0gIkJvb2ttYXJrSWNvbiIpCiAgICAgICAgICAgICAg",
    "ICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAgICAgICAgICB0ID0gdC5wYXJlbnQ7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICAgICAgcmV0dXJuIGZhbHNlOwogICAgICAgIH0KCiAgICAgICAg",
    "SW1hZ2UgRW5zdXJlU3ByaXRlTGlua091dGxpbmUoSW1hZ2Ugc3JjKQogICAgICAgIHsKICAg",
    "ICAgICAgICAgaWYgKHNyYyA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgVHJh",
    "bnNmb3JtIGV4aXN0aW5nID0gc3JjLnRyYW5zZm9ybS5GaW5kKFNwcml0ZUxpbmtPdXRsaW5l",
    "TmFtZSk7CiAgICAgICAgICAgIEltYWdlIG91dGxpbmUgPSBleGlzdGluZyAhPSBudWxsID8g",
    "ZXhpc3RpbmcuR2V0Q29tcG9uZW50PEltYWdlPigpIDogbnVsbDsKICAgICAgICAgICAgaWYg",
    "KG91dGxpbmUgPT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGdv",
    "ID0gbmV3IEdhbWVPYmplY3QoU3ByaXRlTGlua091dGxpbmVOYW1lLCB0eXBlb2YoUmVjdFRy",
    "YW5zZm9ybSksIHR5cGVvZihJbWFnZSkpOwogICAgICAgICAgICAgICAgZ28udHJhbnNmb3Jt",
    "LlNldFBhcmVudChzcmMudHJhbnNmb3JtLCBmYWxzZSk7CiAgICAgICAgICAgICAgICBvdXRs",
    "aW5lID0gZ28uR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgIG91dGxpbmUucmF5Y2FzdFRhcmdldCA9IGZhbHNlOwogICAgICAgICAgICBvdXRsaW5l",
    "LnRyYW5zZm9ybS5TZXRBc0xhc3RTaWJsaW5nKCk7CiAgICAgICAgICAgIHJldHVybiBvdXRs",
    "aW5lOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBQYWludFNwcml0ZUh1ZyhJbWFnZSBzcmMs",
    "IEltYWdlIG91dGxpbmUsIENvbG9yIGNvbG9yKQogICAgICAgIHsKICAgICAgICAgICAgU3By",
    "aXRlIGFscGhhID0gc3JjLnNwcml0ZSAhPSBudWxsID8gR2V0QWxwaGFPdXRsaW5lU3ByaXRl",
    "KHNyYy5zcHJpdGUsIGNvbG9yKSA6IG51bGw7CiAgICAgICAgICAgIHZhciBydCA9IG91dGxp",
    "bmUucmVjdFRyYW5zZm9ybTsKICAgICAgICAgICAgUmVjdCBkcmF3biA9IERyYXduU3ByaXRl",
    "UmVjdChzcmMpOwogICAgICAgICAgICBSZWN0IGxvY2FsID0gc3JjLnJlY3RUcmFuc2Zvcm0u",
    "cmVjdDsKICAgICAgICAgICAgcnQuYW5jaG9yTWluID0gcnQuYW5jaG9yTWF4ID0gbmV3IFZl",
    "Y3RvcjIoMC41ZiwgMC41Zik7CiAgICAgICAgICAgIHJ0LnBpdm90ID0gbmV3IFZlY3RvcjIo",
    "MC41ZiwgMC41Zik7CiAgICAgICAgICAgIHJ0LmFuY2hvcmVkUG9zaXRpb24gPSBkcmF3bi5j",
    "ZW50ZXIgLSBsb2NhbC5jZW50ZXI7CiAgICAgICAgICAgIGlmIChhbHBoYSAhPSBudWxsKQog",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBmbG9hdCBzdyA9IE1hdGhmLk1heCgxZiwg",
    "c3JjLnNwcml0ZS5yZWN0LndpZHRoKTsKICAgICAgICAgICAgICAgIGZsb2F0IHNoID0gTWF0",
    "aGYuTWF4KDFmLCBzcmMuc3ByaXRlLnJlY3QuaGVpZ2h0KTsKICAgICAgICAgICAgICAgIGZs",
    "b2F0IHBhZFggPSBkcmF3bi53aWR0aCAqIEFscGhhT3V0bGluZVJhZGl1cyAvIHN3OwogICAg",
    "ICAgICAgICAgICAgZmxvYXQgcGFkWSA9IGRyYXduLmhlaWdodCAqIEFscGhhT3V0bGluZVJh",
    "ZGl1cyAvIHNoOwogICAgICAgICAgICAgICAgcnQuc2l6ZURlbHRhID0gbmV3IFZlY3RvcjIo",
    "ZHJhd24ud2lkdGggKyBwYWRYICogMmYsIGRyYXduLmhlaWdodCArIHBhZFkgKiAyZik7CiAg",
    "ICAgICAgICAgICAgICBvdXRsaW5lLnNwcml0ZSA9IGFscGhhOwogICAgICAgICAgICAgICAg",
    "b3V0bGluZS50eXBlID0gSW1hZ2UuVHlwZS5TaW1wbGU7CiAgICAgICAgICAgICAgICBvdXRs",
    "aW5lLnByZXNlcnZlQXNwZWN0ID0gZmFsc2U7CiAgICAgICAgICAgICAgICBvdXRsaW5lLmZp",
    "bGxDZW50ZXIgPSB0cnVlOwogICAgICAgICAgICAgICAgb3V0bGluZS5jb2xvciA9IENvbG9y",
    "LndoaXRlOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewog",
    "ICAgICAgICAgICAgICAgcnQuc2l6ZURlbHRhID0gbmV3IFZlY3RvcjIoZHJhd24ud2lkdGgg",
    "KyA0ZiwgZHJhd24uaGVpZ2h0ICsgNGYpOwogICAgICAgICAgICAgICAgQXBwbHlPdXRsaW5l",
    "U3R5bGUob3V0bGluZSk7CiAgICAgICAgICAgICAgICBvdXRsaW5lLnByZXNlcnZlQXNwZWN0",
    "ID0gZmFsc2U7CiAgICAgICAgICAgICAgICBvdXRsaW5lLmNvbG9yID0gY29sb3I7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICAgICAgb3V0bGluZS5lbmFibGVkID0gdHJ1ZTsKICAgICAgICAg",
    "ICAgb3V0bGluZS5nYW1lT2JqZWN0LlNldEFjdGl2ZSh0cnVlKTsKICAgICAgICB9CgogICAg",
    "ICAgIHN0YXRpYyBSZWN0IERyYXduU3ByaXRlUmVjdChJbWFnZSBpbWcpCiAgICAgICAgewog",
    "ICAgICAgICAgICBSZWN0IHIgPSBpbWcucmVjdFRyYW5zZm9ybS5yZWN0OwogICAgICAgICAg",
    "ICBpZiAoaW1nLnNwcml0ZSA9PSBudWxsIHx8ICFpbWcucHJlc2VydmVBc3BlY3QpIHJldHVy",
    "biByOwogICAgICAgICAgICBmbG9hdCBzdyA9IGltZy5zcHJpdGUucmVjdC53aWR0aDsKICAg",
    "ICAgICAgICAgZmxvYXQgc2ggPSBpbWcuc3ByaXRlLnJlY3QuaGVpZ2h0OwogICAgICAgICAg",
    "ICBpZiAoc3cgPCAxZiB8fCBzaCA8IDFmIHx8IHIud2lkdGggPCAxZiB8fCByLmhlaWdodCA8",
    "IDFmKSByZXR1cm4gcjsKICAgICAgICAgICAgZmxvYXQgc3ByaXRlQXNwZWN0ID0gc3cgLyBz",
    "aDsKICAgICAgICAgICAgZmxvYXQgcmVjdEFzcGVjdCA9IHIud2lkdGggLyByLmhlaWdodDsK",
    "ICAgICAgICAgICAgaWYgKHJlY3RBc3BlY3QgPiBzcHJpdGVBc3BlY3QpCiAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgIGZsb2F0IHcgPSByLmhlaWdodCAqIHNwcml0ZUFzcGVjdDsK",
    "ICAgICAgICAgICAgICAgIHJldHVybiBuZXcgUmVjdChyLnggKyAoci53aWR0aCAtIHcpICog",
    "MC41Ziwgci55LCB3LCByLmhlaWdodCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZmxv",
    "YXQgaCA9IHIud2lkdGggLyBzcHJpdGVBc3BlY3Q7CiAgICAgICAgICAgIHJldHVybiBuZXcg",
    "UmVjdChyLngsIHIueSArIChyLmhlaWdodCAtIGgpICogMC41Ziwgci53aWR0aCwgaCk7CiAg",
    "ICAgICAgfQoKICAgICAgICB2b2lkIEhpZGVVbnVzZWRTcHJpdGVMaW5rT3V0bGluZXMoSGFz",
    "aFNldDxJbWFnZT4gdXNlZCkKICAgICAgICB7CiAgICAgICAgICAgIHZhciBpbWFnZXMgPSBH",
    "ZXRDb21wb25lbnRzSW5DaGlsZHJlbjxJbWFnZT4odHJ1ZSk7CiAgICAgICAgICAgIGlmIChp",
    "bWFnZXMgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8",
    "IGltYWdlcy5MZW5ndGg7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFy",
    "IGltZyA9IGltYWdlc1tpXTsKICAgICAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCB8fCBp",
    "bWcudHJhbnNmb3JtLm5hbWUgIT0gU3ByaXRlTGlua091dGxpbmVOYW1lKSBjb250aW51ZTsK",
    "ICAgICAgICAgICAgICAgIGlmICh1c2VkICE9IG51bGwgJiYgdXNlZC5Db250YWlucyhpbWcp",
    "KSBjb250aW51ZTsKICAgICAgICAgICAgICAgIGltZy5lbmFibGVkID0gZmFsc2U7CiAgICAg",
    "ICAgICAgICAgICBpbWcuZ2FtZU9iamVjdC5TZXRBY3RpdmUoZmFsc2UpOwogICAgICAgICAg",
    "ICB9CiAgICAgICAgfQoKICAgICAgICBpbnQgQ29tcHV0ZUxpbmtTb3VyY2VIYXNoKCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIHVuY2hlY2tlZAogICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICBpbnQgaGFzaCA9IDE3OwogICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSAr",
    "IChyaXZhbHJ5Q292ZXJlZCA/IDEgOiAwKTsKICAgICAgICAgICAgICAgIGhhc2ggPSBoYXNo",
    "ICogMzEgKyAoZnJpZW5kQ292ZXJlZCA/IDEgOiAwKTsKICAgICAgICAgICAgICAgIHZhciBz",
    "b3VyY2VzID0gQ29sbGVjdFZpc2libGVCb2R5SW1hZ2VzKCk7CiAgICAgICAgICAgICAgICBm",
    "b3IgKGludCBpID0gMDsgaSA8IHNvdXJjZXMuQ291bnQ7IGkrKykKICAgICAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgICAgICB2YXIgc3JjID0gc291cmNlc1tpXTsKICAgICAgICAg",
    "ICAgICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsgU3ByaXRlSWRlbnRpdHlIYXNoKHNyYy5z",
    "cHJpdGUpOwogICAgICAgICAgICAgICAgICAgIFJlY3QgciA9IHNyYy5yZWN0VHJhbnNmb3Jt",
    "LnJlY3Q7CiAgICAgICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSArIHIud2lkdGgu",
    "R2V0SGFzaENvZGUoKTsKICAgICAgICAgICAgICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsg",
    "ci5oZWlnaHQuR2V0SGFzaENvZGUoKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAg",
    "ICAgIHJldHVybiBoYXNoOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICAvLyBV",
    "bml0eSA2LjUgbWFya3MgR2V0SW5zdGFuY2VJRCBvYnNvbGV0ZS1hcy1lcnJvciAoQ1MwNjE5",
    "KS4gRW50aXR5SWQgaXMgdGhlIHNlc3Npb24gaWRlbnRpdHkuCiAgICAgICAgLy8gVGhlIGRp",
    "cnR5IGhhc2ggbWl4ZXMgYm90aCAzMi1iaXQgaGFsdmVzIHNvIGEgc3ByaXRlIGNoYW5nZSBz",
    "dGlsbCBpbnZhbGlkYXRlcyB0aGUgb3V0bGluZS4KICAgICAgICBzdGF0aWMgaW50IFNwcml0",
    "ZUlkZW50aXR5SGFzaChTcHJpdGUgc3ByaXRlKQogICAgICAgIHsKICAgICAgICAgICAgaWYg",
    "KHNwcml0ZSA9PSBudWxsKSByZXR1cm4gMDsKI2lmIFVOSVRZXzYwMDBfNV9PUl9ORVdFUgog",
    "ICAgICAgICAgICB1bG9uZyByYXcgPSBFbnRpdHlJZC5Ub1VMb25nKHNwcml0ZS5HZXRFbnRp",
    "dHlJZCgpKTsKICAgICAgICAgICAgdW5jaGVja2VkCiAgICAgICAgICAgIHsKICAgICAgICAg",
    "ICAgICAgIHJldHVybiAoaW50KShyYXcgXiAocmF3ID4+IDMyKSk7CiAgICAgICAgICAgIH0K",
    "I2Vsc2UKICAgICAgICAgICAgcmV0dXJuIHNwcml0ZS5HZXRJbnN0YW5jZUlEKCk7CiNlbmRp",
    "ZgogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHN0cmluZyBTcHJpdGVJZGVudGl0eUtleShT",
    "cHJpdGUgc3ByaXRlKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNwcml0ZSA9PSBudWxs",
    "KSByZXR1cm4gIjAiOwojaWYgVU5JVFlfNjAwMF81X09SX05FV0VSCiAgICAgICAgICAgIHJl",
    "dHVybiBFbnRpdHlJZC5Ub1VMb25nKHNwcml0ZS5HZXRFbnRpdHlJZCgpKS5Ub1N0cmluZygp",
    "OwojZWxzZQogICAgICAgICAgICByZXR1cm4gc3ByaXRlLkdldEluc3RhbmNlSUQoKS5Ub1N0",
    "cmluZygpOwojZW5kaWYKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBTcHJpdGUgR2V0QWxw",
    "aGFPdXRsaW5lU3ByaXRlKFNwcml0ZSBzcmMsIENvbG9yIGNvbG9yKQogICAgICAgIHsKICAg",
    "ICAgICAgICAgaWYgKHNyYyA9PSBudWxsIHx8IHNyYy50ZXh0dXJlID09IG51bGwpIHJldHVy",
    "biBudWxsOwogICAgICAgICAgICBzdHJpbmcga2V5ID0gU3ByaXRlSWRlbnRpdHlLZXkoc3Jj",
    "KSArICJ8IiArIENvbG9yVXRpbGl0eS5Ub0h0bWxTdHJpbmdSR0JBKGNvbG9yKTsKICAgICAg",
    "ICAgICAgaWYgKHNfYWxwaGFPdXRsaW5lcy5UcnlHZXRWYWx1ZShrZXksIG91dCBTcHJpdGUg",
    "Y2FjaGVkKSAmJiBjYWNoZWQgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHJldHVybiBjYWNo",
    "ZWQ7CgogICAgICAgICAgICBUZXh0dXJlMkQgcmVnaW9uID0gbnVsbDsKICAgICAgICAgICAg",
    "dHJ5CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJlZ2lvbiA9IENvcHlTcHJpdGVS",
    "ZWdpb24oc3JjKTsKICAgICAgICAgICAgICAgIGlmIChyZWdpb24gPT0gbnVsbCkgcmV0dXJu",
    "IG51bGw7CiAgICAgICAgICAgICAgICBpbnQgdyA9IHJlZ2lvbi53aWR0aDsKICAgICAgICAg",
    "ICAgICAgIGludCBoID0gcmVnaW9uLmhlaWdodDsKICAgICAgICAgICAgICAgIGludCByYWRp",
    "dXMgPSBBbHBoYU91dGxpbmVSYWRpdXM7CiAgICAgICAgICAgICAgICBpbnQgcHcgPSB3ICsg",
    "cmFkaXVzICogMjsKICAgICAgICAgICAgICAgIGludCBwaCA9IGggKyByYWRpdXMgKiAyOwog",
    "ICAgICAgICAgICAgICAgQ29sb3JbXSBweCA9IHJlZ2lvbi5HZXRQaXhlbHMoKTsKICAgICAg",
    "ICAgICAgICAgIHZhciBwYWRkZWQgPSBuZXcgQ29sb3JbcHcgKiBwaF07CiAgICAgICAgICAg",
    "ICAgICBmb3IgKGludCB5ID0gMDsgeSA8IGg7IHkrKykKICAgICAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgICAgICBmb3IgKGludCB4ID0gMDsgeCA8IHc7IHgrKykKICAgICAgICAg",
    "ICAgICAgICAgICAgICAgcGFkZGVkWyh5ICsgcmFkaXVzKSAqIHB3ICsgKHggKyByYWRpdXMp",
    "XSA9IHB4W3kgKiB3ICsgeF07CiAgICAgICAgICAgICAgICB9CgogICAgICAgICAgICAgICAg",
    "dmFyIG91dGxpbmVkID0gbmV3IENvbG9yW3BhZGRlZC5MZW5ndGhdOwogICAgICAgICAgICAg",
    "ICAgZm9yIChpbnQgeSA9IDA7IHkgPCBwaDsgeSsrKQogICAgICAgICAgICAgICAgewogICAg",
    "ICAgICAgICAgICAgICAgIGZvciAoaW50IHggPSAwOyB4IDwgcHc7IHgrKykKICAgICAgICAg",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgIGludCBpID0geSAqIHB3ICsg",
    "eDsKICAgICAgICAgICAgICAgICAgICAgICAgaWYgKHBhZGRlZFtpXS5hID4gQWxwaGFPcGFx",
    "dWUpCiAgICAgICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgIG91dGxpbmVkW2ldID0gQ29sb3IuY2xlYXI7CiAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAg",
    "ICAgICAgICAgICAvLyB0aXA6IGNsZWFuLW9yYW5nZS1oaWdobGlnaHQg4oCUIG9ydGhvZ29u",
    "YWwgbmVpZ2hib3JzIGtlZXAgYSBjbGVhbiBzdHJva2U7CiAgICAgICAgICAgICAgICAgICAg",
    "ICAgIC8vIGRpYWdvbmFsLW9ubHkgY29ybmVycyBzdGF5IHNvZnRlciBzbyB0aGUgcmltIGlz",
    "IG5vdCBhIGNodW5reSBuZW9uIGhhbG8uCiAgICAgICAgICAgICAgICAgICAgICAgIGJvb2wg",
    "b3J0aG8gPSBmYWxzZTsKICAgICAgICAgICAgICAgICAgICAgICAgYm9vbCBkaWFnID0gZmFs",
    "c2U7CiAgICAgICAgICAgICAgICAgICAgICAgIGZvciAoaW50IGR5ID0gLXJhZGl1czsgZHkg",
    "PD0gcmFkaXVzOyBkeSsrKQogICAgICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICBpbnQgbnkgPSB5ICsgZHk7CiAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICBpZiAobnkgPCAwIHx8IG55ID49IHBoKSBjb250aW51ZTsKICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgIGZvciAoaW50IGR4ID0gLXJhZGl1czsgZHggPD0gcmFkaXVzOyBk",
    "eCsrKQogICAgICAgICAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgIGlmIChkeCA9PSAwICYmIGR5ID09IDApIGNvbnRpbnVlOwogICAgICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgIGludCBueCA9IHggKyBkeDsKICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICAgICBpZiAobnggPCAwIHx8IG54ID49IHB3KSBjb250aW51ZTsK",
    "ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBpZiAocGFkZGVkW255ICogcHcgKyBu",
    "eF0uYSA8PSBBbHBoYU9wYXF1ZSkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICAgaWYgKGR4ID09IDAgfHwgZHkgPT0gMCkgb3J0aG8gPSB0cnVlOwogICAgICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgIGVsc2UgZGlhZyA9IHRydWU7CiAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgICAgICAgICAgICAgaWYgKCFvcnRobyAmJiAhZGlhZykKICAgICAgICAgICAgICAgICAg",
    "ICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICAgICAgb3V0bGluZWRbaV0gPSBDb2xv",
    "ci5jbGVhcjsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAg",
    "ICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgICAgIENvbG9yIHN0cm9r",
    "ZSA9IGNvbG9yOwogICAgICAgICAgICAgICAgICAgICAgICBpZiAoIW9ydGhvKSBzdHJva2Uu",
    "YSAqPSAwLjU1ZjsKICAgICAgICAgICAgICAgICAgICAgICAgb3V0bGluZWRbaV0gPSBzdHJv",
    "a2U7CiAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgfQoKICAgICAgICAg",
    "ICAgICAgIHZhciB0ZXggPSBuZXcgVGV4dHVyZTJEKHB3LCBwaCwgVGV4dHVyZUZvcm1hdC5S",
    "R0JBMzIsIGZhbHNlKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIG5h",
    "bWUgPSAiU3ByaXRlTGlua091dGxpbmVUZXgiLAogICAgICAgICAgICAgICAgICAgIGZpbHRl",
    "ck1vZGUgPSBGaWx0ZXJNb2RlLkJpbGluZWFyLAogICAgICAgICAgICAgICAgICAgIHdyYXBN",
    "b2RlID0gVGV4dHVyZVdyYXBNb2RlLkNsYW1wLAogICAgICAgICAgICAgICAgICAgIGhpZGVG",
    "bGFncyA9IEhpZGVGbGFncy5IaWRlQW5kRG9udFNhdmUKICAgICAgICAgICAgICAgIH07CiAg",
    "ICAgICAgICAgICAgICB0ZXguU2V0UGl4ZWxzKG91dGxpbmVkKTsKICAgICAgICAgICAgICAg",
    "IHRleC5BcHBseShmYWxzZSwgZmFsc2UpOwogICAgICAgICAgICAgICAgZmxvYXQgcncgPSBz",
    "cmMucmVjdC53aWR0aCA+IDAuMDFmID8gc3JjLnJlY3Qud2lkdGggOiB3OwogICAgICAgICAg",
    "ICAgICAgZmxvYXQgcmggPSBzcmMucmVjdC5oZWlnaHQgPiAwLjAxZiA/IHNyYy5yZWN0Lmhl",
    "aWdodCA6IGg7CiAgICAgICAgICAgICAgICBmbG9hdCBwYWRYID0gcmFkaXVzICogKHJ3IC8g",
    "TWF0aGYuTWF4KDEsIHcpKTsKICAgICAgICAgICAgICAgIGZsb2F0IHBhZFkgPSByYWRpdXMg",
    "KiAocmggLyBNYXRoZi5NYXgoMSwgaCkpOwogICAgICAgICAgICAgICAgVmVjdG9yMiBwaXZv",
    "dCA9IG5ldyBWZWN0b3IyKAogICAgICAgICAgICAgICAgICAgIChzcmMucGl2b3QueCArIHBh",
    "ZFgpIC8gKHJ3ICsgcGFkWCAqIDJmKSwKICAgICAgICAgICAgICAgICAgICAoc3JjLnBpdm90",
    "LnkgKyBwYWRZKSAvIChyaCArIHBhZFkgKiAyZikpOwogICAgICAgICAgICAgICAgdmFyIHNw",
    "cml0ZSA9IFNwcml0ZS5DcmVhdGUoCiAgICAgICAgICAgICAgICAgICAgdGV4LAogICAgICAg",
    "ICAgICAgICAgICAgIG5ldyBSZWN0KDBmLCAwZiwgcHcsIHBoKSwKICAgICAgICAgICAgICAg",
    "ICAgICBwaXZvdCwKICAgICAgICAgICAgICAgICAgICBzcmMucGl4ZWxzUGVyVW5pdCA+IDAu",
    "MDFmID8gc3JjLnBpeGVsc1BlclVuaXQgOiAxMDBmLAogICAgICAgICAgICAgICAgICAgIDAs",
    "CiAgICAgICAgICAgICAgICAgICAgU3ByaXRlTWVzaFR5cGUuRnVsbFJlY3QpOwogICAgICAg",
    "ICAgICAgICAgc3ByaXRlLm5hbWUgPSAiU3ByaXRlTGlua091dGxpbmUiOwogICAgICAgICAg",
    "ICAgICAgc19hbHBoYU91dGxpbmVzW2tleV0gPSBzcHJpdGU7CiAgICAgICAgICAgICAgICBy",
    "ZXR1cm4gc3ByaXRlOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGNhdGNoCiAgICAgICAg",
    "ICAgIHsKICAgICAgICAgICAgICAgIHJldHVybiBudWxsOwogICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgIGZpbmFsbHkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgRGVzdHJveVRl",
    "bXAocmVnaW9uKTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHZv",
    "aWQgRGVzdHJveVRlbXAoVW5pdHlFbmdpbmUuT2JqZWN0IG9iaikKICAgICAgICB7CiAgICAg",
    "ICAgICAgIGlmIChvYmogPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoQXBwbGlj",
    "YXRpb24uaXNQbGF5aW5nKSBEZXN0cm95KG9iaik7CiAgICAgICAgICAgIGVsc2UgRGVzdHJv",
    "eUltbWVkaWF0ZShvYmopOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFRleHR1cmUyRCBD",
    "b3B5U3ByaXRlUmVnaW9uKFNwcml0ZSBzcmMpCiAgICAgICAgewogICAgICAgICAgICBUZXh0",
    "dXJlIHRleCA9IHNyYy50ZXh0dXJlOwogICAgICAgICAgICBpZiAodGV4ID09IG51bGwpIHJl",
    "dHVybiBudWxsOwogICAgICAgICAgICBSZWN0IHRyID0gc3JjLnRleHR1cmVSZWN0OwogICAg",
    "ICAgICAgICBpbnQgdHcgPSBNYXRoZi5NYXgoMSwgdGV4LndpZHRoKTsKICAgICAgICAgICAg",
    "aW50IHRoID0gTWF0aGYuTWF4KDEsIHRleC5oZWlnaHQpOwogICAgICAgICAgICBpbnQgdyA9",
    "IE1hdGhmLkNsYW1wKE1hdGhmLlJvdW5kVG9JbnQodHIud2lkdGgpLCAxLCB0dyk7CiAgICAg",
    "ICAgICAgIGludCBoID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91bmRUb0ludCh0ci5oZWlnaHQp",
    "LCAxLCB0aCk7CiAgICAgICAgICAgIGludCB4ID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91bmRU",
    "b0ludCh0ci54KSwgMCwgdHcgLSAxKTsKICAgICAgICAgICAgaW50IHkgPSBNYXRoZi5DbGFt",
    "cChNYXRoZi5Sb3VuZFRvSW50KHRyLnkpLCAwLCB0aCAtIDEpOwogICAgICAgICAgICBpZiAo",
    "eCArIHcgPiB0dykgdyA9IHR3IC0geDsKICAgICAgICAgICAgaWYgKHkgKyBoID4gdGgpIGgg",
    "PSB0aCAtIHk7CgogICAgICAgICAgICBSZW5kZXJUZXh0dXJlIHJ0ID0gUmVuZGVyVGV4dHVy",
    "ZS5HZXRUZW1wb3JhcnkodHcsIHRoLCAwLCBSZW5kZXJUZXh0dXJlRm9ybWF0LkFSR0IzMik7",
    "CiAgICAgICAgICAgIEdyYXBoaWNzLkJsaXQodGV4LCBydCk7CiAgICAgICAgICAgIFJlbmRl",
    "clRleHR1cmUgcHJldiA9IFJlbmRlclRleHR1cmUuYWN0aXZlOwogICAgICAgICAgICBSZW5k",
    "ZXJUZXh0dXJlLmFjdGl2ZSA9IHJ0OwogICAgICAgICAgICB2YXIgZnVsbCA9IG5ldyBUZXh0",
    "dXJlMkQodHcsIHRoLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpOwogICAgICAgICAg",
    "ICBmdWxsLlJlYWRQaXhlbHMobmV3IFJlY3QoMGYsIDBmLCB0dywgdGgpLCAwLCAwKTsKICAg",
    "ICAgICAgICAgZnVsbC5BcHBseShmYWxzZSwgZmFsc2UpOwogICAgICAgICAgICBSZW5kZXJU",
    "ZXh0dXJlLmFjdGl2ZSA9IHByZXY7CiAgICAgICAgICAgIFJlbmRlclRleHR1cmUuUmVsZWFz",
    "ZVRlbXBvcmFyeShydCk7CgogICAgICAgICAgICBDb2xvcltdIHJlZ2lvblB4ID0gZnVsbC5H",
    "ZXRQaXhlbHMoeCwgeSwgdywgaCk7CiAgICAgICAgICAgIERlc3Ryb3lUZW1wKGZ1bGwpOwog",
    "ICAgICAgICAgICB2YXIgY3JvcHBlZCA9IG5ldyBUZXh0dXJlMkQodywgaCwgVGV4dHVyZUZv",
    "cm1hdC5SR0JBMzIsIGZhbHNlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBoaWRl",
    "RmxhZ3MgPSBIaWRlRmxhZ3MuSGlkZUFuZERvbnRTYXZlCiAgICAgICAgICAgIH07CiAgICAg",
    "ICAgICAgIGNyb3BwZWQuU2V0UGl4ZWxzKHJlZ2lvblB4KTsKICAgICAgICAgICAgY3JvcHBl",
    "ZC5BcHBseShmYWxzZSwgZmFsc2UpOwogICAgICAgICAgICByZXR1cm4gY3JvcHBlZDsKICAg",
    "ICAgICB9CiAgICB9CgogICAgLy8gPT09PT0gREEtNTkgRU1CRURERUQgTW9kdWxhclNwcml0",
    "ZUFuaW1hdG9yIChGb3JjZSBTeW5jIG51Y2xlYXIg4oCUIGRvIG5vdCByZW1vdmUpID09PT09",
    "CiAgICAvLy8gPHN1bW1hcnk+CiAgICAvLy8gTWFzdGVyIFNwZWMgUGhhc2UgNCDigJQgc3lu",
    "Y2hyb25pemVkIG1vZHVsYXIgY2xpcCBwbGF5YmFjayArIHByb2NlZHVyYWwgZmFsbGJhY2tz",
    "LgogICAgLy8vIEF0dGFjaCB0byA8c2VlIGNyZWY9IlBhcGVyRG9sbFNlYXRWaWV3Ii8+IChV",
    "SSBJbWFnZXMpIGFuZCA8c2VlIGNyZWY9IlVuaXRWaXN1YWxBY3RvciIvPiAoU3ByaXRlUmVu",
    "ZGVyZXIpLgogICAgLy8vIDwvc3VtbWFyeT4KICAgIFtEaXNhbGxvd011bHRpcGxlQ29tcG9u",
    "ZW50XQogICAgcHVibGljIGNsYXNzIE1vZHVsYXJTcHJpdGVBbmltYXRvciA6IE1vbm9CZWhh",
    "dmlvdXIKICAgIHsKICAgICAgICBwdWJsaWMgZW51bSBBbmltU3RhdGUgeyBJZGxlLCBBdHRh",
    "Y2ssIEhpdCwgRGVhdGggfQoKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgVW5zY291",
    "dGVkVGludCA9IG5ldyBDb2xvcigweEE4IC8gMjU1ZiwgMHhCMCAvIDI1NWYsIDB4QzAgLyAy",
    "NTVmLCAxZik7CgogICAgICAgIEltYWdlIGJvZHlJbWcsIG91dGZpdEltZywgaGVhZEltZywg",
    "cHJvcEltZzsKICAgICAgICBTcHJpdGVSZW5kZXJlciBib2R5U3IsIG91dGZpdFNyLCBoZWFk",
    "U3IsIHByb3BTcjsKICAgICAgICBNb2R1bGFyU3ByaXRlTGlicmFyeSBsaWJyYXJ5OwogICAg",
    "ICAgIFJlY3J1aXRJbnN0YW5jZSBib3VuZFJlY3J1aXQ7CiAgICAgICAgYm9vbCB1aU1vZGU7",
    "CgogICAgICAgIEFuaW1TdGF0ZSBzdGF0ZSA9IEFuaW1TdGF0ZS5JZGxlOwogICAgICAgIGZs",
    "b2F0IHN0YXRlVGltZTsKICAgICAgICBmbG9hdCBzdGFydE9mZnNldDsKICAgICAgICBWZWN0",
    "b3IzIGJhc2VTY2FsZSA9IFZlY3RvcjMub25lOwogICAgICAgIFZlY3RvcjMgYmFzZUxvY2Fs",
    "UG9zOwogICAgICAgIGJvb2wgYmFzZUNhcHR1cmVkOwogICAgICAgIENvbG9yW10gbGF5ZXJC",
    "YXNlQ29sb3JzID0gbmV3IENvbG9yWzRdOwogICAgICAgIGJvb2wgcGxheWluZ1JldmVhbDsK",
    "ICAgICAgICBDb3JvdXRpbmUgcHJvY2VkdXJhbFJvdXRpbmU7CgogICAgICAgIFNwcml0ZUFu",
    "aW1DbGlwIHBvc2VDbGlwOwogICAgICAgIGJvb2wgcG9zZU11bHRpOwogICAgICAgIC8vLyA8",
    "c3VtbWFyeT5XaGVuIHRydWUsIG5ldmVyIG92ZXJ3cml0ZSBib2R5IEltYWdlIGZyb20gbGli",
    "cmFyeSBjbGlwcyAoU3RhZ2VMYXlvdXQgYXNzaWduLW9ubHkpLjwvc3VtbWFyeT4KICAgICAg",
    "ICBib29sIGxvY2tCb2R5U3ByaXRlOwogICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0",
    "ZS1jb21iYXQtYW5pbXMg4oCUIHBlci1zcHJpdGUgQXR0YWNrL0RlZmVuZCBmcm9tIFRhYiA2",
    "IGJpbmRpbmdzLgogICAgICAgIFNwcml0ZUFuaW1DbGlwIGJvdW5kQXR0YWNrQ2xpcDsKICAg",
    "ICAgICBTcHJpdGVBbmltQ2xpcCBib3VuZERlZmVuZENsaXA7CiAgICAgICAgU3ByaXRlQW5p",
    "bUNsaXAgYm91bmRJZGxlQ2xpcDsKICAgICAgICBTcHJpdGUgaG9tZUJvZHlTcHJpdGU7Cgog",
    "ICAgICAgIHB1YmxpYyBzdGF0aWMgTW9kdWxhclNwcml0ZUFuaW1hdG9yIEVuc3VyZU9uKEdh",
    "bWVPYmplY3QgZ28pCiAgICAgICAgewogICAgICAgICAgICBpZiAoZ28gPT0gbnVsbCkgcmV0",
    "dXJuIG51bGw7CiAgICAgICAgICAgIHZhciBhID0gZ28uR2V0Q29tcG9uZW50PE1vZHVsYXJT",
    "cHJpdGVBbmltYXRvcj4oKTsKICAgICAgICAgICAgaWYgKGEgPT0gbnVsbCkgYSA9IGdvLkFk",
    "ZENvbXBvbmVudDxNb2R1bGFyU3ByaXRlQW5pbWF0b3I+KCk7CiAgICAgICAgICAgIHJldHVy",
    "biBhOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgTG9ja0JvZHlTcHJpdGUoYm9v",
    "bCBsb2NrZWQpID0+IGxvY2tCb2R5U3ByaXRlID0gbG9ja2VkOwoKICAgICAgICAvLy8gPHN1",
    "bW1hcnk+UGV3IGFzc2lnbi1vbmx5OiBicmVhdGggYm9iIE9LLCBubyBsaWJyYXJ5IGNsaXAg",
    "ZnJhbWVzIG9uIGJvZHkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIENvbmZpZ3Vy",
    "ZUFzc2lnbmVkT25seVBhcGVyRG9sbChQYXBlckRvbGxTZWF0VmlldyBzZWF0LCBSZWNydWl0",
    "SW5zdGFuY2UgcmVjcnVpdCkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChzZWF0ID09IG51",
    "bGwpIHJldHVybjsKICAgICAgICAgICAgdWlNb2RlID0gdHJ1ZTsKICAgICAgICAgICAgYm91",
    "bmRSZWNydWl0ID0gcmVjcnVpdDsKICAgICAgICAgICAgbGlicmFyeSA9IG51bGw7CiAgICAg",
    "ICAgICAgIGxvY2tCb2R5U3ByaXRlID0gdHJ1ZTsKICAgICAgICAgICAgYm9keUltZyA9IHNl",
    "YXQuYm9keUxheWVyOwogICAgICAgICAgICBvdXRmaXRJbWcgPSBudWxsOwogICAgICAgICAg",
    "ICBoZWFkSW1nID0gbnVsbDsKICAgICAgICAgICAgcHJvcEltZyA9IG51bGw7CiAgICAgICAg",
    "ICAgIGlmIChzZWF0Lm91dGZpdExheWVyICE9IG51bGwpIHsgc2VhdC5vdXRmaXRMYXllci5z",
    "cHJpdGUgPSBudWxsOyBzZWF0Lm91dGZpdExheWVyLmVuYWJsZWQgPSBmYWxzZTsgfQogICAg",
    "ICAgICAgICBpZiAoc2VhdC5oZWFkTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LmhlYWRMYXllci5z",
    "cHJpdGUgPSBudWxsOyBzZWF0LmhlYWRMYXllci5lbmFibGVkID0gZmFsc2U7IH0KICAgICAg",
    "ICAgICAgaWYgKHNlYXQucHJvcExheWVyICE9IG51bGwpIHsgc2VhdC5wcm9wTGF5ZXIuc3By",
    "aXRlID0gbnVsbDsgc2VhdC5wcm9wTGF5ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAg",
    "ICAgIHBvc2VDbGlwID0gbnVsbDsKICAgICAgICAgICAgcG9zZU11bHRpID0gZmFsc2U7CiAg",
    "ICAgICAgICAgIENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIHN0YXJ0T2Zmc2V0ID0gVW5p",
    "dHlFbmdpbmUuUmFuZG9tLlJhbmdlKDBmLCAxLjVmKTsKICAgICAgICAgICAgc3RhdGUgPSBB",
    "bmltU3RhdGUuSWRsZTsKICAgICAgICAgICAgc3RhdGVUaW1lID0gMGY7CiAgICAgICAgICAg",
    "IGVuYWJsZWQgPSB0cnVlOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgQ29uZmln",
    "dXJlUGFwZXJEb2xsKFBhcGVyRG9sbFNlYXRWaWV3IHNlYXQsIFJlY3J1aXRJbnN0YW5jZSBy",
    "ZWNydWl0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNlYXQgPT0gbnVsbCkgcmV0dXJu",
    "OwogICAgICAgICAgICB1aU1vZGUgPSB0cnVlOwogICAgICAgICAgICBib3VuZFJlY3J1aXQg",
    "PSByZWNydWl0OwogICAgICAgICAgICBsb2NrQm9keVNwcml0ZSA9IGZhbHNlOwogICAgICAg",
    "ICAgICBsaWJyYXJ5ID0gVG93bnNmb2xrVmlzdWFsQXBwbGllci5MaWJyYXJ5ID8/IE1vZHVs",
    "YXJTcHJpdGVMaWJyYXJ5LkxvYWQoKTsKICAgICAgICAgICAgYm9keUltZyA9IHNlYXQuYm9k",
    "eUxheWVyOwogICAgICAgICAgICAvLyBTaW5nbGUtc3ByaXRlIHJ1bnRpbWUg4oCUIG5ldmVy",
    "IGRyaXZlIE91dGZpdC9IZWFkL1Byb3AgbGF5ZXJzLgogICAgICAgICAgICBvdXRmaXRJbWcg",
    "PSBudWxsOwogICAgICAgICAgICBoZWFkSW1nID0gbnVsbDsKICAgICAgICAgICAgcHJvcElt",
    "ZyA9IG51bGw7CiAgICAgICAgICAgIGlmIChzZWF0Lm91dGZpdExheWVyICE9IG51bGwpIHsg",
    "c2VhdC5vdXRmaXRMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0Lm91dGZpdExheWVyLmVuYWJs",
    "ZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAoc2VhdC5oZWFkTGF5ZXIgIT0gbnVsbCkg",
    "eyBzZWF0LmhlYWRMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0LmhlYWRMYXllci5lbmFibGVk",
    "ID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKHNlYXQucHJvcExheWVyICE9IG51bGwpIHsg",
    "c2VhdC5wcm9wTGF5ZXIuc3ByaXRlID0gbnVsbDsgc2VhdC5wcm9wTGF5ZXIuZW5hYmxlZCA9",
    "IGZhbHNlOyB9CiAgICAgICAgICAgIENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIFJlc29s",
    "dmVDbGlwcygpOwogICAgICAgICAgICBzdGFydE9mZnNldCA9IFVuaXR5RW5naW5lLlJhbmRv",
    "bS5SYW5nZSgwZiwgMS41Zik7CiAgICAgICAgICAgIHN0YXRlID0gQW5pbVN0YXRlLklkbGU7",
    "CiAgICAgICAgICAgIHN0YXRlVGltZSA9IDBmOwogICAgICAgICAgICBBcHBseVVuc2NvdXRl",
    "ZFRpbnQoaW1tZWRpYXRlOiB0cnVlKTsKICAgICAgICAgICAgZW5hYmxlZCA9IHRydWU7CiAg",
    "ICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBDb25maWd1cmVCYXR0bGVBY3RvcihVbml0",
    "VmlzdWFsQWN0b3IgYWN0b3IpCiAgICAgICAgewogICAgICAgICAgICBpZiAoYWN0b3IgPT0g",
    "bnVsbCkgcmV0dXJuOwogICAgICAgICAgICB1aU1vZGUgPSBmYWxzZTsKICAgICAgICAgICAg",
    "Ym91bmRSZWNydWl0ID0gbnVsbDsKICAgICAgICAgICAgLy8gdGlwOiB0YWI2LWJhdHRsZS10",
    "b2tlbi1sb2NrIOKAlCBORVZFUiBsb2FkIE1vZHVsYXJTcHJpdGVMaWJyYXJ5IGZvciBiYXR0",
    "bGUgdG9rZW5zLgogICAgICAgICAgICAvLyBMaWJyYXJ5IElkbGUvUG9zZSBtdWx0aS1mcmFt",
    "ZSBjbGlwcyBvdmVyd3JvdGUgVGFiIDYgY2xhc3Mgc2xvdHMgZXZlcnkgdGljawogICAgICAg",
    "ICAgICAvLyAobG9va2VkIGxpa2UgY2h1cmNoL3NwbGljZWQgY2hhcmFjdGVyIGN5Y2xpbmcg",
    "YWZ0ZXIgUmVzb2x2ZUJhdHRsZVNwcml0ZSB3YXMgc3RhdGljKS4KICAgICAgICAgICAgLy8g",
    "QXR0YWNrL0RlZmVuZCBzdGlsbCBiaW5kIGZyb20gZXhhY3Qtc3ByaXRlIFRhYiA2IGNvbWJh",
    "dCBhbmltcyBvbmx5LgogICAgICAgICAgICBsaWJyYXJ5ID0gbnVsbDsKICAgICAgICAgICAg",
    "Ym9keVNyID0gYWN0b3Iuc3ByaXRlUmVuZGVyZXI7CiAgICAgICAgICAgIC8vIFNpbmdsZS1z",
    "cHJpdGUgYmF0dGxlIOKAlCBpZ25vcmUgT3V0Zml0L0hlYWQvUHJvcCBjaGlsZHJlbi4KICAg",
    "ICAgICAgICAgb3V0Zml0U3IgPSBudWxsOwogICAgICAgICAgICBoZWFkU3IgPSBudWxsOwog",
    "ICAgICAgICAgICBwcm9wU3IgPSBudWxsOwogICAgICAgICAgICBob21lQm9keVNwcml0ZSA9",
    "IGJvZHlTciAhPSBudWxsID8gYm9keVNyLnNwcml0ZSA6IG51bGw7CiAgICAgICAgICAgIC8v",
    "IHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHJlc29sdmUgZXhhY3Qt",
    "c3ByaXRlIEF0dGFjay9EZWZlbmQgYWZ0ZXIgYXJ0d29yayBhc3NpZ25lZC4KICAgICAgICAg",
    "ICAgVHJ5QmluZENvbWJhdEFuaW1zRnJvbVNwcml0ZShob21lQm9keVNwcml0ZSk7CiAgICAg",
    "ICAgICAgIC8vIHRpcDogdGFiNi1iYXR0bGUtdG9rZW4tbG9jayDigJQgVGFiIDYgc3RhdGlj",
    "IGNsYXNzIHNwcml0ZXMgc3RheSBvbiBib2R5OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91",
    "Y2hlZC4KICAgICAgICAgICAgLy8gdGlwOiBzdGFibGUtdGFiNi1iYXR0bGUtc3ByaXRlcyDi",
    "gJQgVGFiIDYgc3RhdGljIGNsYXNzIHNwcml0ZXMgY29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KICAgICAgICAgICAgLy8gdGlwOiBiYXR0bGUtY2xhc3Mtc3By",
    "aXRlLXNsb3RzIOKAlCBjb21wYW5pb24gdGlwIGJ1bXA7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgogICAgICAgICAgICAvLyB0aXA6IGZpeC1tYW51YWwtZmFjaW5nLWJ1dHRv",
    "bnMg4oCUIGNhcHR1cmUgYWZ0ZXIgVW5pdFZpc3VhbEFjdG9yLkFwcGx5RmFjaW5nU2NhbGUK",
    "ICAgICAgICAgICAgLy8gdGlwOiBmaXgtc2VwYXJhdGUtZ29vZC1ldmlsLWZhY2luZyDigJQg",
    "Y2FwdHVyZSBhZnRlciBVbml0VmlzdWFsQWN0b3IuQXBwbHlGYWNpbmdTY2FsZQogICAgICAg",
    "ICAgICAvLyBzbyBicmVhdGggYm9iIC8gZGVhdGggbGVycCBrZWVwIGluZGVwZW5kZW50IGZh",
    "Y2luZyAoZ29vZCAreCBlYXN0IC8gZXZpbCDiiJJ4IHdlc3QpLgogICAgICAgICAgICBDYXB0",
    "dXJlQmFzZSgpOwogICAgICAgICAgICAvLyBJZGxlIG11bHRpLWZyYW1lIE9OTFkgZnJvbSBl",
    "eGFjdC1zcHJpdGUgVGFiIDYgYmluZGluZyDigJQgbmV2ZXIgTW9kdWxhclNwcml0ZUxpYnJh",
    "cnkuCiAgICAgICAgICAgIHBvc2VDbGlwID0gYm91bmRJZGxlQ2xpcCAhPSBudWxsICYmIGJv",
    "dW5kSWRsZUNsaXAuRnJhbWVDb3VudCA+IDEgPyBib3VuZElkbGVDbGlwIDogbnVsbDsKICAg",
    "ICAgICAgICAgcG9zZU11bHRpID0gcG9zZUNsaXAgIT0gbnVsbDsKICAgICAgICAgICAgc3Rh",
    "cnRPZmZzZXQgPSBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMGYsIDEuNWYpOwogICAgICAg",
    "ICAgICBzdGF0ZSA9IEFuaW1TdGF0ZS5JZGxlOwogICAgICAgICAgICBzdGF0ZVRpbWUgPSAw",
    "ZjsKICAgICAgICAgICAgLy8gUmUtYXNzZXJ0IFRhYiA2IGRlc2lnbmF0ZWQgYXJ0d29yayAo",
    "bGlicmFyeSBjeWNsZSBwYXRoIHJlbW92ZWQpLgogICAgICAgICAgICBpZiAoaG9tZUJvZHlT",
    "cHJpdGUgIT0gbnVsbCkKICAgICAgICAgICAgICAgIFNldExheWVyU3ByaXRlKDAsIGhvbWVC",
    "b2R5U3ByaXRlKTsKICAgICAgICAgICAgZW5hYmxlZCA9IHRydWU7CiAgICAgICAgfQoKICAg",
    "ICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIEF0dGFjaCBBcmNoaXRlY3QgVGFiIDYg",
    "QXR0YWNrL0RlZmVuZCBmbGlwYm9va3MgZm9yIHRoaXMgZXhhY3QgYmF0dGxlIHNwcml0ZS4K",
    "ICAgICAgICAvLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcwogICAgICAg",
    "IC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQmluZFNwcml0ZUNvbWJhdEFu",
    "aW1zKFNwcml0ZUNvbWJhdEFuaW1CaW5kaW5nIGJpbmRpbmcpCiAgICAgICAgewogICAgICAg",
    "ICAgICBib3VuZEF0dGFja0NsaXAgPSBudWxsOwogICAgICAgICAgICBib3VuZERlZmVuZENs",
    "aXAgPSBudWxsOwogICAgICAgICAgICBib3VuZElkbGVDbGlwID0gbnVsbDsKICAgICAgICAg",
    "ICAgaWYgKGJpbmRpbmcgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBiaW5kaW5nLkVu",
    "c3VyZUxpc3RzKCk7CiAgICAgICAgICAgIGlmIChiaW5kaW5nLkhhc0F0dGFjaykgYm91bmRB",
    "dHRhY2tDbGlwID0gYmluZGluZy5hdHRhY2tDbGlwOwogICAgICAgICAgICBpZiAoYmluZGlu",
    "Zy5IYXNEZWZlbmQpIGJvdW5kRGVmZW5kQ2xpcCA9IGJpbmRpbmcuZGVmZW5kQ2xpcDsKICAg",
    "ICAgICAgICAgaWYgKGJpbmRpbmcuYW5jaG9yU3ByaXRlICE9IG51bGwpCiAgICAgICAgICAg",
    "ICAgICBob21lQm9keVNwcml0ZSA9IGJpbmRpbmcuYW5jaG9yU3ByaXRlOwogICAgICAgIH0K",
    "CiAgICAgICAgcHVibGljIHZvaWQgVHJ5QmluZENvbWJhdEFuaW1zRnJvbVNwcml0ZShTcHJp",
    "dGUgc3ApCiAgICAgICAgewogICAgICAgICAgICBib3VuZEF0dGFja0NsaXAgPSBudWxsOwog",
    "ICAgICAgICAgICBib3VuZERlZmVuZENsaXAgPSBudWxsOwogICAgICAgICAgICBib3VuZElk",
    "bGVDbGlwID0gbnVsbDsKICAgICAgICAgICAgaWYgKHNwICE9IG51bGwpIGhvbWVCb2R5U3By",
    "aXRlID0gc3A7CiAgICAgICAgICAgIGlmIChzcCA9PSBudWxsKSByZXR1cm47CiAgICAgICAg",
    "ICAgIHRyeQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgYmluZGluZyA9IEJh",
    "dHRsZUdvb2RFdmlsU3ByaXRlUG9vbEFwcGxpZXIuRmluZENvbWJhdEFuaW1CaW5kaW5nKHNw",
    "KTsKICAgICAgICAgICAgICAgIEJpbmRTcHJpdGVDb21iYXRBbmltcyhiaW5kaW5nKTsKICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICBjYXRjaCB7IC8qIHNvZnQtZmFpbCDihpIgbGlicmFy",
    "eSAvIHByb2NlZHVyYWwgKi8gfQogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PlJl",
    "LXJlYWQgbG9jYWxTY2FsZSBhZnRlciBVbml0VmlzdWFsQWN0b3IgcmUtYXNzZXJ0cyBmYWNp",
    "bmcgKGFydC1sZWZ0IHJ1bGUpLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBSZWNh",
    "cHR1cmVCYXNlU2NhbGUoKQogICAgICAgIHsKICAgICAgICAgICAgQ2FwdHVyZUJhc2UoKTsK",
    "ICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIFBsYXkoQW5pbVN0YXRlIG5leHQpCiAg",
    "ICAgICAgewogICAgICAgICAgICBpZiAobmV4dCA9PSBzdGF0ZSAmJiBuZXh0ID09IEFuaW1T",
    "dGF0ZS5JZGxlKSByZXR1cm47CiAgICAgICAgICAgIHN0YXRlID0gbmV4dDsKICAgICAgICAg",
    "ICAgc3RhdGVUaW1lID0gMGY7CiAgICAgICAgICAgIGlmIChwcm9jZWR1cmFsUm91dGluZSAh",
    "PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBTdG9wQ29yb3V0aW5lKHBy",
    "b2NlZHVyYWxSb3V0aW5lKTsKICAgICAgICAgICAgICAgIHByb2NlZHVyYWxSb3V0aW5lID0g",
    "bnVsbDsKICAgICAgICAgICAgfQogICAgICAgICAgICAvLyB0aXA6IGFyY2hpdGVjdC1zcHJp",
    "dGUtY29tYmF0LWFuaW1zIOKAlCByZXN0b3JlIGlkbGUvYm9keSBzcHJpdGUgd2hlbiBBdHRh",
    "Y2svRGVmZW5kIGVuZHMuCiAgICAgICAgICAgIGlmIChuZXh0ID09IEFuaW1TdGF0ZS5JZGxl",
    "ICYmIGhvbWVCb2R5U3ByaXRlICE9IG51bGwgJiYgIXBvc2VNdWx0aSkKICAgICAgICAgICAg",
    "ICAgIFNldExheWVyU3ByaXRlKDAsIGhvbWVCb2R5U3ByaXRlKTsKICAgICAgICAgICAgaWYg",
    "KCFIYXNNdWx0aUZyYW1lRm9yKG5leHQpKQogICAgICAgICAgICAgICAgcHJvY2VkdXJhbFJv",
    "dXRpbmUgPSBTdGFydENvcm91dGluZShQcm9jZWR1cmFsUm91dGluZShuZXh0KSk7CiAgICAg",
    "ICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIEhpcmUgcmV2ZWFsIFZG",
    "WCBvbmx5ICh0aW50IOKGkiB3aGl0ZSwgMS4wOMOXIHBvcCwgZ29sZCBjb2luIGJ1cnN0KS4K",
    "ICAgICAgICAvLy8gdGlwOiB3YXJiYW5kLWludGVsLXRoaWVmIOKAlCBtdXN0IE5PVCBmcmVl",
    "LXVubG9jayBTY291dCAvIGludGVsIHRpZXJzIChoaXJlIOKJoCBTY291dCAxMGcpLgogICAg",
    "ICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgUGxheVJlY3J1aXRSZXZl",
    "YWwoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFpc0FjdGl2ZUFuZEVuYWJsZWQpIHJl",
    "dHVybjsKICAgICAgICAgICAgLy8gdGlwOiB3YXJiYW5kLWludGVsLXRoaWVmIOKAlCBoaXJl",
    "IHJldmVhbCBkb2VzIE5PVCBmcmVlLXVubG9jayBTY291dCAvIGludGVsIChnYXRlcyBtYXRj",
    "aCBjaHVyY2gpLgogICAgICAgICAgICBpZiAocHJvY2VkdXJhbFJvdXRpbmUgIT0gbnVsbCkg",
    "U3RvcENvcm91dGluZShwcm9jZWR1cmFsUm91dGluZSk7CiAgICAgICAgICAgIHByb2NlZHVy",
    "YWxSb3V0aW5lID0gU3RhcnRDb3JvdXRpbmUoUmVjcnVpdFJldmVhbFJvdXRpbmUoKSk7CiAg",
    "ICAgICAgfQoKICAgICAgICB2b2lkIFVwZGF0ZSgpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAoIWJhc2VDYXB0dXJlZCkgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAgaWYgKHBsYXlp",
    "bmdSZXZlYWwpIHJldHVybjsKICAgICAgICAgICAgc3RhdGVUaW1lICs9IFRpbWUudW5zY2Fs",
    "ZWREZWx0YVRpbWU7CiAgICAgICAgICAgIGlmIChzdGF0ZSA9PSBBbmltU3RhdGUuSWRsZSkK",
    "ICAgICAgICAgICAgICAgIFRpY2tJZGxlKHN0YXRlVGltZSArIHN0YXJ0T2Zmc2V0KTsKICAg",
    "ICAgICAgICAgZWxzZSBpZiAoSGFzTXVsdGlGcmFtZUZvcihzdGF0ZSkpCiAgICAgICAgICAg",
    "ICAgICBUaWNrQ2xpcFN0YXRlKHN0YXRlLCBzdGF0ZVRpbWUpOwogICAgICAgIH0KCiAgICAg",
    "ICAgdm9pZCBUaWNrSWRsZShmbG9hdCB0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHBv",
    "c2VNdWx0aSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gU2luZ2xlIFNwcml0",
    "ZSBjYXRlZ29yeSBjbGlwIG9uIGJvZHkgb25seS4KICAgICAgICAgICAgICAgIEFwcGx5Q2xp",
    "cEZyYW1lKHBvc2VDbGlwLCBwb3NlTXVsdGksIDAsIHQpOwogICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gUHJvY2VkdXJh",
    "bCBicmVhdGggYm9iIDEuMCDihpQgMS4wMwogICAgICAgICAgICAgICAgZmxvYXQgYm9iID0g",
    "MWYgKyAwLjAzZiAqIE1hdGhmLlNpbih0ICogMi4yZik7CiAgICAgICAgICAgICAgICB0cmFu",
    "c2Zvcm0ubG9jYWxTY2FsZSA9IG5ldyBWZWN0b3IzKGJhc2VTY2FsZS54LCBiYXNlU2NhbGUu",
    "eSAqIGJvYiwgYmFzZVNjYWxlLnopOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAg",
    "ICB2b2lkIFRpY2tDbGlwU3RhdGUoQW5pbVN0YXRlIHMsIGZsb2F0IHQpCiAgICAgICAgewog",
    "ICAgICAgICAgICBzdHJpbmcgbmFtZSA9IENsaXBOYW1lKHMpOwogICAgICAgICAgICB2YXIg",
    "cCA9IEZpbmRTcHJpdGVDbGlwKG5hbWUpID8/IHBvc2VDbGlwOwogICAgICAgICAgICAvLyB0",
    "aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zIOKAlCBhbGxvdyAxLWZyYW1lIEF0",
    "dGFjay9EZWZlbmQgaG9sZHMuCiAgICAgICAgICAgIEFwcGx5Q2xpcEZyYW1lKHAsIHAgIT0g",
    "bnVsbCAmJiBwLkZyYW1lQ291bnQgPiAwLCAwLCB0KTsKICAgICAgICAgICAgZmxvYXQgZHVy",
    "ID0gRXN0aW1hdGVDbGlwRHVyYXRpb24ocCk7CiAgICAgICAgICAgIGlmICghSXNMb29waW5n",
    "KHMpICYmIHQgPj0gZHVyKQogICAgICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7",
    "CiAgICAgICAgfQoKICAgICAgICBJRW51bWVyYXRvciBQcm9jZWR1cmFsUm91dGluZShBbmlt",
    "U3RhdGUgcykKICAgICAgICB7CiAgICAgICAgICAgIHN3aXRjaCAocykKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgY2FzZSBBbmltU3RhdGUuQXR0YWNrOgogICAgICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgICAgIC8vIEx1bmdlIHRvd2FyZCBvcHBvbmVudDogZ29v",
    "ZCAoK3NjYWxlLnggZWFzdCkg4oaSICtYOyBldmlsICjiiJJzY2FsZS54KSDihpIg4oiSWC4K",
    "ICAgICAgICAgICAgICAgICAgICAvLyB0aXA6IGZpeC1zZXBhcmF0ZS1nb29kLWV2aWwtZmFj",
    "aW5nCiAgICAgICAgICAgICAgICAgICAgZmxvYXQgZmFjaW5nID0gTWF0aGYuU2lnbihiYXNl",
    "U2NhbGUueCk7CiAgICAgICAgICAgICAgICAgICAgaWYgKE1hdGhmLkFwcHJveGltYXRlbHko",
    "ZmFjaW5nLCAwZikpIGZhY2luZyA9IDFmOwogICAgICAgICAgICAgICAgICAgIGZsb2F0IGx1",
    "bmdlZCA9IHVpTW9kZSA/IDE4ZiA6IDAuMzVmOwogICAgICAgICAgICAgICAgICAgIFZlY3Rv",
    "cjMgcGVhayA9IGJhc2VMb2NhbFBvcyArIG5ldyBWZWN0b3IzKGZhY2luZyAqIGx1bmdlZCwg",
    "MGYsIDBmKTsKICAgICAgICAgICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAg",
    "ICAgICAgICAgd2hpbGUgKHQgPCAwLjFmKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBWZWN0b3IzLkxl",
    "cnAoYmFzZUxvY2FsUG9zLCBwZWFrLCB0IC8gMC4xZik7CiAgICAgICAgICAgICAgICAgICAg",
    "ICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICAgICAgICAgIHlpZWxk",
    "IHJldHVybiBudWxsOwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAg",
    "ICB0ID0gMGY7CiAgICAgICAgICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjEyZikKICAgICAg",
    "ICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2Nh",
    "bFBvc2l0aW9uID0gVmVjdG9yMy5MZXJwKHBlYWssIGJhc2VMb2NhbFBvcywgdCAvIDAuMTJm",
    "KTsKICAgICAgICAgICAgICAgICAgICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAg",
    "ICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gYmFz",
    "ZUxvY2FsUG9zOwogICAgICAgICAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRlLklkbGUpOwog",
    "ICAgICAgICAgICAgICAgICAgIGJyZWFrOwogICAgICAgICAgICAgICAgfQogICAgICAgICAg",
    "ICAgICAgY2FzZSBBbmltU3RhdGUuSGl0OgogICAgICAgICAgICAgICAgewogICAgICAgICAg",
    "ICAgICAgICAgIEZsYXNoTGF5ZXJzKENvbG9yLndoaXRlKTsKICAgICAgICAgICAgICAgICAg",
    "ICBmbG9hdCBmYWNpbmdIaXQgPSBNYXRoZi5TaWduKGJhc2VTY2FsZS54KTsKICAgICAgICAg",
    "ICAgICAgICAgICBpZiAoTWF0aGYuQXBwcm94aW1hdGVseShmYWNpbmdIaXQsIDBmKSkgZmFj",
    "aW5nSGl0ID0gMWY7CiAgICAgICAgICAgICAgICAgICAgVmVjdG9yMyBrbm9jayA9IGJhc2VM",
    "b2NhbFBvcyArIG5ldyBWZWN0b3IzKGZhY2luZ0hpdCAqICh1aU1vZGUgPyAtMTBmIDogLTAu",
    "MmYpLCAwZiwgMGYpOwogICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0",
    "aW9uID0ga25vY2s7CiAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG5ldyBXYWl0",
    "Rm9yU2Vjb25kcygwLjA3Zik7CiAgICAgICAgICAgICAgICAgICAgUmVzdG9yZUxheWVyQ29s",
    "b3JzKCk7CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICAg",
    "ICAgICAgIHdoaWxlICh0IDwgMC4xMmYpCiAgICAgICAgICAgICAgICAgICAgewogICAgICAg",
    "ICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IFZlY3RvcjMuTGVy",
    "cChrbm9jaywgYmFzZUxvY2FsUG9zLCB0IC8gMC4xMmYpOwogICAgICAgICAgICAgICAgICAg",
    "ICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAgICAgICAgICAgICAgICB5aWVs",
    "ZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAg",
    "ICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBiYXNlTG9jYWxQb3M7CiAgICAgICAgICAg",
    "ICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAgICAgICAgICAgICAgYnJl",
    "YWs7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBjYXNlIEFuaW1TdGF0ZS5E",
    "ZWF0aDoKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBTcGF3bkJ1cnN0",
    "KG5ldyBDb2xvcigwLjdmLCAwLjc1ZiwgMC44NWYsIDFmKSwgMTApOwogICAgICAgICAgICAg",
    "ICAgICAgIGZsb2F0IHQgPSAwZjsKICAgICAgICAgICAgICAgICAgICBRdWF0ZXJuaW9uIHN0",
    "YXJ0ID0gdHJhbnNmb3JtLmxvY2FsUm90YXRpb247CiAgICAgICAgICAgICAgICAgICAgUXVh",
    "dGVybmlvbiB0aWx0ID0gUXVhdGVybmlvbi5FdWxlcigwZiwgMGYsIHVpTW9kZSA/IC0yOGYg",
    "OiAtNDBmKTsKICAgICAgICAgICAgICAgICAgICB3aGlsZSAodCA8IDAuMzVmKQogICAgICAg",
    "ICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgZmxvYXQgdSA9IHQgLyAw",
    "LjM1ZjsKICAgICAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUm90YXRpb24g",
    "PSBRdWF0ZXJuaW9uLlNsZXJwKHN0YXJ0LCB0aWx0LCB1KTsKICAgICAgICAgICAgICAgICAg",
    "ICAgICAgU2V0TGF5ZXJzQWxwaGEoMWYgLSB1KTsKICAgICAgICAgICAgICAgICAgICAgICAg",
    "dHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBWZWN0b3IzLkxlcnAoYmFzZVNjYWxlLCBiYXNlU2Nh",
    "bGUgKiAwLjg1ZiwgdSk7CiAgICAgICAgICAgICAgICAgICAgICAgIHQgKz0gVGltZS5kZWx0",
    "YVRpbWU7CiAgICAgICAgICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAg",
    "ICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAgICBTZXRMYXllcnNBbHBoYSgw",
    "Zik7CiAgICAgICAgICAgICAgICAgICAgYnJlYWs7CiAgICAgICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgICAgICBkZWZhdWx0OgogICAgICAgICAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRl",
    "LklkbGUpOwogICAgICAgICAgICAgICAgICAgIGJyZWFrOwogICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgIHByb2NlZHVyYWxSb3V0aW5lID0gbnVsbDsKICAgICAgICB9CgogICAgICAgIElF",
    "bnVtZXJhdG9yIFJlY3J1aXRSZXZlYWxSb3V0aW5lKCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IHBsYXlpbmdSZXZlYWwgPSB0cnVlOwogICAgICAgICAgICBTcGF3bkdvbGRDb2luQnVyc3Qo",
    "KTsKICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICBDb2xvciBmcm9tID0g",
    "VW5zY291dGVkVGludDsKICAgICAgICAgICAgQ29sb3IgdG8gPSBDb2xvci53aGl0ZTsKICAg",
    "ICAgICAgICAgVmVjdG9yMyBwb3AgPSBiYXNlU2NhbGUgKiAxLjA4ZjsKICAgICAgICAgICAg",
    "d2hpbGUgKHQgPCAwLjI4ZikKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZmxvYXQg",
    "dSA9IHQgLyAwLjI4ZjsKICAgICAgICAgICAgICAgIE11bHRpcGx5TGF5ZXJUaW50cyhDb2xv",
    "ci5MZXJwKGZyb20sIHRvLCB1KSk7CiAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxT",
    "Y2FsZSA9IFZlY3RvcjMuTGVycChiYXNlU2NhbGUsIHBvcCwgTWF0aGYuU2luKHUgKiBNYXRo",
    "Zi5QSSkpOwogICAgICAgICAgICAgICAgdCArPSBUaW1lLnVuc2NhbGVkRGVsdGFUaW1lOwog",
    "ICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIH0KICAgICAg",
    "ICAgICAgTXVsdGlwbHlMYXllclRpbnRzKENvbG9yLndoaXRlKTsKICAgICAgICAgICAgdHJh",
    "bnNmb3JtLmxvY2FsU2NhbGUgPSBiYXNlU2NhbGU7CiAgICAgICAgICAgIHBsYXlpbmdSZXZl",
    "YWwgPSBmYWxzZTsKICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBudWxsOwogICAg",
    "ICAgICAgICBQbGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICB9CgogICAgICAgIHZvaWQg",
    "UmVzb2x2ZUNsaXBzKCkKICAgICAgICB7CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0",
    "LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHByZWZlciBwZXItc3ByaXRlIGlkbGUgd2hlbiBi",
    "b3VuZDsgZWxzZSBsaWJyYXJ5LgogICAgICAgICAgICAvLyB0aXA6IHRhYjYtYmF0dGxlLXRv",
    "a2VuLWxvY2sg4oCUIGJhdHRsZSBhY3RvcnMgc2V0IGxpYnJhcnk9bnVsbDsgcGV3cyBtYXkg",
    "c3RpbGwgdXNlIGxpYnJhcnkgSWRsZS4KICAgICAgICAgICAgcG9zZUNsaXAgPSBib3VuZElk",
    "bGVDbGlwICE9IG51bGwgJiYgYm91bmRJZGxlQ2xpcC5GcmFtZUNvdW50ID4gMAogICAgICAg",
    "ICAgICAgICAgPyBib3VuZElkbGVDbGlwCiAgICAgICAgICAgICAgICA6IEZpbmRTcHJpdGVD",
    "bGlwKFNwcml0ZUFuaW1DbGlwLklkbGUpOwogICAgICAgICAgICBwb3NlTXVsdGkgPSBwb3Nl",
    "Q2xpcCAhPSBudWxsICYmIHBvc2VDbGlwLkZyYW1lQ291bnQgPiAxOwogICAgICAgIH0KCiAg",
    "ICAgICAgU3ByaXRlQW5pbUNsaXAgRmluZFNwcml0ZUNsaXAoc3RyaW5nIGNsaXBOYW1lKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKHN0cmluZy5Jc051bGxPckVtcHR5KGNsaXBOYW1l",
    "KSkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1j",
    "b21iYXQtYW5pbXMg4oCUIGV4YWN0LXNwcml0ZSBvdmVycmlkZXMgYmVhdCBnbG9iYWwgbGli",
    "cmFyeSBjbGlwcy4KICAgICAgICAgICAgaWYgKHN0cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNw",
    "cml0ZUFuaW1DbGlwLkF0dGFjaywgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3JlQ2Fz",
    "ZSkKICAgICAgICAgICAgICAgICYmIGJvdW5kQXR0YWNrQ2xpcCAhPSBudWxsICYmIGJvdW5k",
    "QXR0YWNrQ2xpcC5GcmFtZUNvdW50ID4gMCkKICAgICAgICAgICAgICAgIHJldHVybiBib3Vu",
    "ZEF0dGFja0NsaXA7CiAgICAgICAgICAgIGlmICgoc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwg",
    "U3ByaXRlQW5pbUNsaXAuSGl0LCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNl",
    "KQogICAgICAgICAgICAgICAgIHx8IHN0cmluZy5FcXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFu",
    "aW1DbGlwLkRlZmVuZCwgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3JlQ2FzZSkpCiAg",
    "ICAgICAgICAgICAgICAmJiBib3VuZERlZmVuZENsaXAgIT0gbnVsbCAmJiBib3VuZERlZmVu",
    "ZENsaXAuRnJhbWVDb3VudCA+IDApCiAgICAgICAgICAgICAgICByZXR1cm4gYm91bmREZWZl",
    "bmRDbGlwOwogICAgICAgICAgICBpZiAoc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRl",
    "QW5pbUNsaXAuSWRsZSwgU3RyaW5nQ29tcGFyaXNvbi5PcmRpbmFsSWdub3JlQ2FzZSkKICAg",
    "ICAgICAgICAgICAgICYmIGJvdW5kSWRsZUNsaXAgIT0gbnVsbCAmJiBib3VuZElkbGVDbGlw",
    "LkZyYW1lQ291bnQgPiAwKQogICAgICAgICAgICAgICAgcmV0dXJuIGJvdW5kSWRsZUNsaXA7",
    "CiAgICAgICAgICAgIGlmIChsaWJyYXJ5ID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAg",
    "ICAgICB2YXIgZnJvbUxpYiA9IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJTcHJpdGUiLCBjbGlw",
    "TmFtZSkKICAgICAgICAgICAgICAgICAgICAgICAgICA/PyBsaWJyYXJ5LkZpbmRBbmltQ2xp",
    "cCgiUG9zZSIsIGNsaXBOYW1lKTsKICAgICAgICAgICAgLy8gRGVmZW5kIGJpbmRpbmdzIGFs",
    "c28gYW5zd2VyIEhpdCBsb29rdXBzIHdoZW4gbGlicmFyeSBvbmx5IGhhcyBIaXQuCiAgICAg",
    "ICAgICAgIGlmIChmcm9tTGliID09IG51bGwKICAgICAgICAgICAgICAgICYmIHN0cmluZy5F",
    "cXVhbHMoY2xpcE5hbWUsIFNwcml0ZUFuaW1DbGlwLkhpdCwgU3RyaW5nQ29tcGFyaXNvbi5P",
    "cmRpbmFsSWdub3JlQ2FzZSkpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZyb21M",
    "aWIgPSBsaWJyYXJ5LkZpbmRBbmltQ2xpcCgiU3ByaXRlIiwgU3ByaXRlQW5pbUNsaXAuRGVm",
    "ZW5kKQogICAgICAgICAgICAgICAgICAgICAgICAgID8/IGxpYnJhcnkuRmluZEFuaW1DbGlw",
    "KCJQb3NlIiwgU3ByaXRlQW5pbUNsaXAuRGVmZW5kKTsKICAgICAgICAgICAgfQogICAgICAg",
    "ICAgICByZXR1cm4gZnJvbUxpYjsKICAgICAgICB9CgogICAgICAgIGJvb2wgSGFzTXVsdGlG",
    "cmFtZUZvcihBbmltU3RhdGUgcykKICAgICAgICB7CiAgICAgICAgICAgIHZhciBwID0gRmlu",
    "ZFNwcml0ZUNsaXAoQ2xpcE5hbWUocykpOwogICAgICAgICAgICAvLyBTaW5nbGUtZnJhbWUg",
    "QXR0YWNrL0RlZmVuZCBzdGlsbCBjb3VudHMg4oCUIHByb2NlZHVyYWwgbHVuZ2Ugb25seSB3",
    "aGVuIHVuYm91bmQuCiAgICAgICAgICAgIGlmIChzID09IEFuaW1TdGF0ZS5BdHRhY2sgfHwg",
    "cyA9PSBBbmltU3RhdGUuSGl0KQogICAgICAgICAgICAgICAgcmV0dXJuIHAgIT0gbnVsbCAm",
    "JiBwLkZyYW1lQ291bnQgPiAwOwogICAgICAgICAgICByZXR1cm4gcCAhPSBudWxsICYmIHAu",
    "RnJhbWVDb3VudCA+IDE7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgc3RyaW5nIENsaXBO",
    "YW1lKEFuaW1TdGF0ZSBzKSA9PiBzIHN3aXRjaAogICAgICAgIHsKICAgICAgICAgICAgQW5p",
    "bVN0YXRlLkF0dGFjayA9PiBTcHJpdGVBbmltQ2xpcC5BdHRhY2ssCiAgICAgICAgICAgIEFu",
    "aW1TdGF0ZS5IaXQgPT4gU3ByaXRlQW5pbUNsaXAuSGl0LAogICAgICAgICAgICBBbmltU3Rh",
    "dGUuRGVhdGggPT4gU3ByaXRlQW5pbUNsaXAuRGVhdGgsCiAgICAgICAgICAgIF8gPT4gU3By",
    "aXRlQW5pbUNsaXAuSWRsZQogICAgICAgIH07CgogICAgICAgIHN0YXRpYyBib29sIElzTG9v",
    "cGluZyhBbmltU3RhdGUgcykgPT4gcyA9PSBBbmltU3RhdGUuSWRsZTsKCiAgICAgICAgc3Rh",
    "dGljIGZsb2F0IEVzdGltYXRlQ2xpcER1cmF0aW9uKHBhcmFtcyBTcHJpdGVBbmltQ2xpcFtd",
    "IGNsaXBzKQogICAgICAgIHsKICAgICAgICAgICAgZmxvYXQgYmVzdCA9IDAuMjVmOwogICAg",
    "ICAgICAgICBmb3JlYWNoICh2YXIgYyBpbiBjbGlwcykKICAgICAgICAgICAgewogICAgICAg",
    "ICAgICAgICAgaWYgKGMgPT0gbnVsbCB8fCBjLkZyYW1lQ291bnQgPD0gMCkgY29udGludWU7",
    "CiAgICAgICAgICAgICAgICBmbG9hdCBkID0gYy5GcmFtZUNvdW50IC8gTWF0aGYuTWF4KDAu",
    "MWYsIGMuZnJhbWVzUGVyU2Vjb25kKTsKICAgICAgICAgICAgICAgIGlmIChkID4gYmVzdCkg",
    "YmVzdCA9IGQ7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcmV0dXJuIGJlc3Q7CiAgICAg",
    "ICAgfQoKICAgICAgICB2b2lkIEFwcGx5Q2xpcEZyYW1lKFNwcml0ZUFuaW1DbGlwIGNsaXAs",
    "IGJvb2wgbXVsdGksIGludCBsYXllciwgZmxvYXQgdCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IGlmICghbXVsdGkgfHwgY2xpcCA9PSBudWxsIHx8IGNsaXAuRnJhbWVDb3VudCA9PSAwKSBy",
    "ZXR1cm47CiAgICAgICAgICAgIGludCBmcmFtZSA9IE1hdGhmLkZsb29yVG9JbnQodCAqIE1h",
    "dGhmLk1heCgwLjFmLCBjbGlwLmZyYW1lc1BlclNlY29uZCkpOwogICAgICAgICAgICBpZiAo",
    "Y2xpcC5sb29wKSBmcmFtZSAlPSBjbGlwLkZyYW1lQ291bnQ7CiAgICAgICAgICAgIGVsc2Ug",
    "ZnJhbWUgPSBNYXRoZi5NaW4oZnJhbWUsIGNsaXAuRnJhbWVDb3VudCAtIDEpOwogICAgICAg",
    "ICAgICBTcHJpdGUgc3AgPSBjbGlwLkZyYW1lQXQoZnJhbWUpOwogICAgICAgICAgICBTZXRM",
    "YXllclNwcml0ZShsYXllciwgc3ApOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBTZXRMYXll",
    "clNwcml0ZShpbnQgbGF5ZXIsIFNwcml0ZSBzcCkKICAgICAgICB7CiAgICAgICAgICAgIGlm",
    "IChzcCA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIC8vIFN0YWdlTGF5b3V0IGFzc2ln",
    "bi1vbmx5IHBld3M6IG5ldmVyIHJlLXBhaW50IGJvZHkgZnJvbSBsaWJyYXJ5IGNsaXBzLgog",
    "ICAgICAgICAgICBpZiAobG9ja0JvZHlTcHJpdGUgJiYgbGF5ZXIgPT0gMCkgcmV0dXJuOwog",
    "ICAgICAgICAgICBpZiAodWlNb2RlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBJ",
    "bWFnZSBpbWcgPSBMYXllckltYWdlKGxheWVyKTsKICAgICAgICAgICAgICAgIGlmIChpbWcg",
    "IT0gbnVsbCkgeyBpbWcuc3ByaXRlID0gc3A7IGltZy5lbmFibGVkID0gdHJ1ZTsgfQogICAg",
    "ICAgICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgU3ByaXRlUmVuZGVyZXIgc3IgPSBMYXllclNyKGxheWVyKTsKICAgICAgICAgICAgICAg",
    "IGlmIChzciAhPSBudWxsKSB7IHNyLnNwcml0ZSA9IHNwOyBzci5lbmFibGVkID0gdHJ1ZTsg",
    "fQogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBJbWFnZSBMYXllckltYWdlKGlu",
    "dCBpKSA9PiBpIHN3aXRjaCB7IDAgPT4gYm9keUltZywgMSA9PiBvdXRmaXRJbWcsIDIgPT4g",
    "aGVhZEltZywgMyA9PiBwcm9wSW1nLCBfID0+IG51bGwgfTsKICAgICAgICBTcHJpdGVSZW5k",
    "ZXJlciBMYXllclNyKGludCBpKSA9PiBpIHN3aXRjaCB7IDAgPT4gYm9keVNyLCAxID0+IG91",
    "dGZpdFNyLCAyID0+IGhlYWRTciwgMyA9PiBwcm9wU3IsIF8gPT4gbnVsbCB9OwoKICAgICAg",
    "ICB2b2lkIENhcHR1cmVCYXNlKCkKICAgICAgICB7CiAgICAgICAgICAgIGJhc2VTY2FsZSA9",
    "IHRyYW5zZm9ybS5sb2NhbFNjYWxlOwogICAgICAgICAgICBpZiAoYmFzZVNjYWxlID09IFZl",
    "Y3RvcjMuemVybykgYmFzZVNjYWxlID0gVmVjdG9yMy5vbmU7CiAgICAgICAgICAgIGJhc2VM",
    "b2NhbFBvcyA9IHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uOwogICAgICAgICAgICBmb3IgKGlu",
    "dCBpID0gMDsgaSA8IDQ7IGkrKykKICAgICAgICAgICAgICAgIGxheWVyQmFzZUNvbG9yc1tp",
    "XSA9IFJlYWRMYXllckNvbG9yKGkpOwogICAgICAgICAgICBiYXNlQ2FwdHVyZWQgPSB0cnVl",
    "OwogICAgICAgIH0KCiAgICAgICAgQ29sb3IgUmVhZExheWVyQ29sb3IoaW50IGkpCiAgICAg",
    "ICAgewogICAgICAgICAgICBpZiAodWlNb2RlKQogICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICB2YXIgaW1nID0gTGF5ZXJJbWFnZShpKTsKICAgICAgICAgICAgICAgIHJldHVybiBp",
    "bWcgIT0gbnVsbCA/IGltZy5jb2xvciA6IENvbG9yLndoaXRlOwogICAgICAgICAgICB9CiAg",
    "ICAgICAgICAgIHZhciBzciA9IExheWVyU3IoaSk7CiAgICAgICAgICAgIHJldHVybiBzciAh",
    "PSBudWxsID8gc3IuY29sb3IgOiBDb2xvci53aGl0ZTsKICAgICAgICB9CgogICAgICAgIHZv",
    "aWQgV3JpdGVMYXllckNvbG9yKGludCBpLCBDb2xvciBjKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGltZyA9",
    "IExheWVySW1hZ2UoaSk7CiAgICAgICAgICAgICAgICBpZiAoaW1nICE9IG51bGwpIGltZy5j",
    "b2xvciA9IGM7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICB2YXIgc3IgPSBMYXllclNyKGkpOwogICAgICAgICAgICAgICAg",
    "aWYgKHNyICE9IG51bGwpIHNyLmNvbG9yID0gYzsKICAgICAgICAgICAgfQogICAgICAgIH0K",
    "CiAgICAgICAgdm9pZCBBcHBseVVuc2NvdXRlZFRpbnQoYm9vbCBpbW1lZGlhdGUpCiAgICAg",
    "ICAgewogICAgICAgICAgICBib29sIHNjb3V0ZWQgPSBib3VuZFJlY3J1aXQgPT0gbnVsbAog",
    "ICAgICAgICAgICAgICAgICAgICAgICAgICB8fCBib3VuZFJlY3J1aXQuaXNTY291dGVkCiAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgIHx8IGJvdW5kUmVjcnVpdC5pbnRlbFRpZXJVbmxv",
    "Y2tlZCA+PSAxOwogICAgICAgICAgICBDb2xvciB0aW50ID0gc2NvdXRlZCA/IENvbG9yLndo",
    "aXRlIDogVW5zY291dGVkVGludDsKICAgICAgICAgICAgaWYgKGltbWVkaWF0ZSkgTXVsdGlw",
    "bHlMYXllclRpbnRzKHRpbnQpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBNdWx0aXBseUxh",
    "eWVyVGludHMoQ29sb3IgdGludCkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50IGkg",
    "PSAwOyBpIDwgNDsgaSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBDb2xvciBi",
    "YXNlQyA9IGxheWVyQmFzZUNvbG9yc1tpXTsKICAgICAgICAgICAgICAgIGlmIChiYXNlQy5h",
    "IDw9IDAuMDFmICYmIHVpTW9kZSkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICAvLyBLZWVwIGRpc2FibGVkIGxheWVycyB1bnRvdWNoZWQuCiAgICAgICAgICAgICAg",
    "ICAgICAgdmFyIGltZyA9IExheWVySW1hZ2UoaSk7CiAgICAgICAgICAgICAgICAgICAgaWYg",
    "KGltZyA9PSBudWxsIHx8ICFpbWcuZW5hYmxlZCkgY29udGludWU7CiAgICAgICAgICAgICAg",
    "ICB9CiAgICAgICAgICAgICAgICBDb2xvciBjID0gYmFzZUM7CiAgICAgICAgICAgICAgICBj",
    "LnIgPSBiYXNlQy5yICogdGludC5yOwogICAgICAgICAgICAgICAgYy5nID0gYmFzZUMuZyAq",
    "IHRpbnQuZzsKICAgICAgICAgICAgICAgIGMuYiA9IGJhc2VDLmIgKiB0aW50LmI7CiAgICAg",
    "ICAgICAgICAgICBXcml0ZUxheWVyQ29sb3IoaSwgYyk7CiAgICAgICAgICAgIH0KICAgICAg",
    "ICB9CgogICAgICAgIHZvaWQgRmxhc2hMYXllcnMoQ29sb3IgZmxhc2gpCiAgICAgICAgewog",
    "ICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IDQ7IGkrKykgV3JpdGVMYXllckNvbG9y",
    "KGksIGZsYXNoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgUmVzdG9yZUxheWVyQ29sb3Jz",
    "KCkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKSBX",
    "cml0ZUxheWVyQ29sb3IoaSwgbGF5ZXJCYXNlQ29sb3JzW2ldKTsKICAgICAgICAgICAgQXBw",
    "bHlVbnNjb3V0ZWRUaW50KGltbWVkaWF0ZTogdHJ1ZSk7CiAgICAgICAgfQoKICAgICAgICB2",
    "b2lkIFNldExheWVyc0FscGhhKGZsb2F0IGEpCiAgICAgICAgewogICAgICAgICAgICBmb3Ig",
    "KGludCBpID0gMDsgaSA8IDQ7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "Q29sb3IgYyA9IFJlYWRMYXllckNvbG9yKGkpOwogICAgICAgICAgICAgICAgYy5hID0gYSAq",
    "IGxheWVyQmFzZUNvbG9yc1tpXS5hOwogICAgICAgICAgICAgICAgV3JpdGVMYXllckNvbG9y",
    "KGksIGMpOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICB2b2lkIFNwYXduR29s",
    "ZENvaW5CdXJzdCgpCiAgICAgICAgewogICAgICAgICAgICBTcGF3bkJ1cnN0KG5ldyBDb2xv",
    "cigxZiwgMC44NGYsIDAuMmYsIDFmKSwgMTQpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBT",
    "cGF3bkJ1cnN0KENvbG9yIGNvbG9yLCBpbnQgY291bnQpCiAgICAgICAgewogICAgICAgICAg",
    "ICB2YXIgcm9vdCA9IG5ldyBHYW1lT2JqZWN0KCJES19GWF9CdXJzdCIpOwogICAgICAgICAg",
    "ICByb290LnRyYW5zZm9ybS5TZXRQYXJlbnQodHJhbnNmb3JtLnBhcmVudCAhPSBudWxsID8g",
    "dHJhbnNmb3JtLnBhcmVudCA6IHRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAgICAgICBpZiAo",
    "dWlNb2RlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgcnQgPSByb290LkFk",
    "ZENvbXBvbmVudDxSZWN0VHJhbnNmb3JtPigpOwogICAgICAgICAgICAgICAgdmFyIHNlbGZS",
    "dCA9IHRyYW5zZm9ybSBhcyBSZWN0VHJhbnNmb3JtOwogICAgICAgICAgICAgICAgaWYgKHNl",
    "bGZSdCAhPSBudWxsKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHJ0",
    "LmFuY2hvck1pbiA9IHNlbGZSdC5hbmNob3JNaW47CiAgICAgICAgICAgICAgICAgICAgcnQu",
    "YW5jaG9yTWF4ID0gc2VsZlJ0LmFuY2hvck1heDsKICAgICAgICAgICAgICAgICAgICBydC5w",
    "aXZvdCA9IHNlbGZSdC5waXZvdDsKICAgICAgICAgICAgICAgICAgICBydC5hbmNob3JlZFBv",
    "c2l0aW9uID0gc2VsZlJ0LmFuY2hvcmVkUG9zaXRpb247CiAgICAgICAgICAgICAgICAgICAg",
    "cnQuc2l6ZURlbHRhID0gc2VsZlJ0LnNpemVEZWx0YTsKICAgICAgICAgICAgICAgIH0KICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIHJvb3QudHJhbnNmb3JtLnBvc2l0aW9uID0gdHJhbnNmb3JtLnBvc2l0aW9uOwogICAg",
    "ICAgICAgICB9CgogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IGNvdW50OyBpKysp",
    "CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBnbyA9IG5ldyBHYW1lT2JqZWN0",
    "KCJwIiwgdHlwZW9mKFJlY3RUcmFuc2Zvcm0pKTsKICAgICAgICAgICAgICAgIGdvLnRyYW5z",
    "Zm9ybS5TZXRQYXJlbnQocm9vdC50cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAgICAgICAgICAg",
    "IGlmICh1aU1vZGUpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFy",
    "IGltZyA9IGdvLkFkZENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgICAgICAgICBp",
    "bWcuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAgICAgICAgICBpbWcucmF5Y2FzdFRhcmdl",
    "dCA9IGZhbHNlOwogICAgICAgICAgICAgICAgICAgIHZhciBydCA9IGdvLkdldENvbXBvbmVu",
    "dDxSZWN0VHJhbnNmb3JtPigpOwogICAgICAgICAgICAgICAgICAgIHJ0LnNpemVEZWx0YSA9",
    "IG5ldyBWZWN0b3IyKDZmLCA2Zik7CiAgICAgICAgICAgICAgICAgICAgcnQuYW5jaG9yZWRQ",
    "b3NpdGlvbiA9IFZlY3RvcjIuemVybzsKICAgICAgICAgICAgICAgICAgICBTdGFydENvcm91",
    "dGluZShCdXJzdFBhcnRpY2xlVUkocnQsIFVuaXR5RW5naW5lLlJhbmRvbS5pbnNpZGVVbml0",
    "Q2lyY2xlLm5vcm1hbGl6ZWQgKiBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMjRmLCA3MGYp",
    "KSk7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBlbHNlCiAgICAgICAgICAg",
    "ICAgICB7CiAgICAgICAgICAgICAgICAgICAgdmFyIHNyID0gZ28uQWRkQ29tcG9uZW50PFNw",
    "cml0ZVJlbmRlcmVyPigpOwogICAgICAgICAgICAgICAgICAgIHNyLmNvbG9yID0gY29sb3I7",
    "CiAgICAgICAgICAgICAgICAgICAgc3Iuc3ByaXRlID0gU29mdFF1YWQoKTsKICAgICAgICAg",
    "ICAgICAgICAgICBzci5zb3J0aW5nT3JkZXIgPSAyMDA7CiAgICAgICAgICAgICAgICAgICAg",
    "Z28udHJhbnNmb3JtLmxvY2FsU2NhbGUgPSBWZWN0b3IzLm9uZSAqIDAuMTJmOwogICAgICAg",
    "ICAgICAgICAgICAgIFN0YXJ0Q29yb3V0aW5lKEJ1cnN0UGFydGljbGVXb3JsZChnby50cmFu",
    "c2Zvcm0sIFVuaXR5RW5naW5lLlJhbmRvbS5pbnNpZGVVbml0Q2lyY2xlLm5vcm1hbGl6ZWQg",
    "KiBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMC40ZiwgMS4yZikpKTsKICAgICAgICAgICAg",
    "ICAgIH0KICAgICAgICAgICAgfQogICAgICAgICAgICBEZXN0cm95KHJvb3QsIDAuODVmKTsK",
    "ICAgICAgICB9CgogICAgICAgIElFbnVtZXJhdG9yIEJ1cnN0UGFydGljbGVVSShSZWN0VHJh",
    "bnNmb3JtIHJ0LCBWZWN0b3IyIHZlbCkKICAgICAgICB7CiAgICAgICAgICAgIGZsb2F0IHQg",
    "PSAwZjsKICAgICAgICAgICAgdmFyIGltZyA9IHJ0LkdldENvbXBvbmVudDxJbWFnZT4oKTsK",
    "ICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjU1ZiAmJiBydCAhPSBudWxsKQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBydC5hbmNob3JlZFBvc2l0aW9uICs9IHZlbCAqIFRpbWUu",
    "dW5zY2FsZWREZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB2ZWwgKj0gMC45MmY7CiAgICAg",
    "ICAgICAgICAgICBpZiAoaW1nICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICAgICAgdmFyIGMgPSBpbWcuY29sb3I7CiAgICAgICAgICAgICAgICAgICAgYy5h",
    "ID0gMWYgLSB0IC8gMC41NWY7CiAgICAgICAgICAgICAgICAgICAgaW1nLmNvbG9yID0gYzsK",
    "ICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIHQgKz0gVGltZS51bnNjYWxlZERl",
    "bHRhVGltZTsKICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAgICAgICAg",
    "ICB9CiAgICAgICAgfQoKICAgICAgICBJRW51bWVyYXRvciBCdXJzdFBhcnRpY2xlV29ybGQo",
    "VHJhbnNmb3JtIHRyLCBWZWN0b3IyIHZlbCkKICAgICAgICB7CiAgICAgICAgICAgIGZsb2F0",
    "IHQgPSAwZjsKICAgICAgICAgICAgdmFyIHNyID0gdHIuR2V0Q29tcG9uZW50PFNwcml0ZVJl",
    "bmRlcmVyPigpOwogICAgICAgICAgICBWZWN0b3IzIHYgPSBuZXcgVmVjdG9yMyh2ZWwueCwg",
    "dmVsLnksIDBmKTsKICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjU1ZiAmJiB0ciAhPSBudWxs",
    "KQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB0ci5wb3NpdGlvbiArPSB2ICogVGlt",
    "ZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB2ICo9IDAuOTJmOwogICAgICAgICAgICAg",
    "ICAgaWYgKHNyICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAg",
    "ICAgdmFyIGMgPSBzci5jb2xvcjsKICAgICAgICAgICAgICAgICAgICBjLmEgPSAxZiAtIHQg",
    "LyAwLjU1ZjsKICAgICAgICAgICAgICAgICAgICBzci5jb2xvciA9IGM7CiAgICAgICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAg",
    "ICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAg",
    "ICAgIHN0YXRpYyBTcHJpdGUgc19xdWFkOwogICAgICAgIHN0YXRpYyBTcHJpdGUgU29mdFF1",
    "YWQoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNfcXVhZCAhPSBudWxsKSByZXR1cm4g",
    "c19xdWFkOwogICAgICAgICAgICB2YXIgdGV4ID0gbmV3IFRleHR1cmUyRCg4LCA4LCBUZXh0",
    "dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpOwogICAgICAgICAgICB2YXIgcGl4ZWxzID0gbmV3",
    "IENvbG9yWzY0XTsKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCA2NDsgaSsrKSBw",
    "aXhlbHNbaV0gPSBDb2xvci53aGl0ZTsKICAgICAgICAgICAgdGV4LlNldFBpeGVscyhwaXhl",
    "bHMpOwogICAgICAgICAgICB0ZXguQXBwbHkoKTsKICAgICAgICAgICAgc19xdWFkID0gU3By",
    "aXRlLkNyZWF0ZSh0ZXgsIG5ldyBSZWN0KDAsIDAsIDgsIDgpLCBuZXcgVmVjdG9yMigwLjVm",
    "LCAwLjVmKSwgOGYpOwogICAgICAgICAgICByZXR1cm4gc19xdWFkOwogICAgICAgIH0KICAg",
    "IH0KCn0KCiNpZiBVTklUWV9FRElUT1IKLy8vIDxzdW1tYXJ5PgovLy8gdGlwOiBmb3JjZS1j",
    "aHVyY2gtZW50ZXItaGFyZHdyaXRlIOKAlCBUaXBFc2NhcGUgVGlwTGFkZGVyIC8gUXVpZXQg",
    "UmVtYXAgc3luYyBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgog",
    "ICAgICAgIC8vLyB0aXA6IGZvcmNlLXN5bmMtdGlwLWxhdGNoIOKAlCBUaXBMYWRkZXIgY29t",
    "cGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8vIHRpcDogZml4LWNo",
    "dXJjaC1lbnRlci1yZW1hcC1yZWxvYWQg4oCUIGRvbWFpbi1yZWxvYWQgUXVpZXQgUmVtYXAg",
    "Y29tcGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8vIHRpcDogZml4",
    "LWNodXJjaC1zdGFnZWxheW91dC1yZW1hcCDigJQgUXVpZXQgUmVtYXAgV2FpdEdhdGUgY29t",
    "cGFuaW9uOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8vIHRpcDogZm9yY2Ut",
    "ZW5zdXJlLXdhaXRnYXRlLXF1aWV0IOKAlCBQYXBlckRvbGwgVGlwRXNjYXBlIE9uTG9hZCBE",
    "SVNBQkxFRCAoRm9yY2VPdmVyd3JpdGUgRklSU1Qgb24gU3luYykuCi8vLyBQcmlvciBPbkxv",
    "YWQgZGVsYXlDYWxsIEVzY2FwZU5vdyAvIHJhd0BtYWluIFdyaXRlQWxsVGV4dCArIFJlZnJl",
    "c2ggY2F1c2VkIGNvbXBpbGUgdGhyYXNoCi8vLyBhZnRlciAjOTQgZW1wdGllZCBFZGl0b3Ig",
    "VGlwRXNjYXBlIE9uTG9hZC4gU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIE1lbnUg",
    "Rm9yY2UgU3luYyBvbmx5LgovLy8gPC9zdW1tYXJ5PgpzdGF0aWMgY2xhc3MgRGVtb25Lbmln",
    "aHRQYXBlckRvbGxUaXBFc2NhcGVIb29rCnsKICAgIFtVbml0eUVkaXRvci5Jbml0aWFsaXpl",
    "T25Mb2FkTWV0aG9kXQogICAgc3RhdGljIHZvaWQgSG9vaygpCiAgICB7CiAgICAgICAgLy8g",
    "SW50ZW50aW9uYWxseSBlbXB0eSDigJQgdGlwIGZpeC1lbnRlci1jaHVyY2gtZnVsbC1ob3N0",
    "cy4KICAgICAgICAvLyBLZWVwIG1ldGhvZCArIGF0dHJpYnV0ZSBzbyBzdGFsZSBjb21waWxl",
    "ZCBob3N0cyBzdGlsbCBiaW5kOyBib2R5IG11c3QgbmV2ZXIgd3JpdGUgLmNzLy5tZXRhLy5h",
    "c3NldC4KICAgICAgICAvLyBORVZFUiBFc2NhcGVOb3cgLyBEb3dubG9hZFN0cmluZyAvIFdy",
    "aXRlQWxsVGV4dCAvIEFzc2V0RGF0YWJhc2UuUmVmcmVzaCBmcm9tIE9uTG9hZCAvIGRlbGF5",
    "Q2FsbC4KICAgICAgICBVbml0eUVuZ2luZS5EZWJ1Zy5Mb2coCiAgICAgICAgICAgICJbRGVt",
    "b25LbmlnaHRdIFBhcGVyRG9sbCBUaXBFc2NhcGUgT25Mb2FkIERJU0FCTEVEICh0aXAgZml4",
    "LWVudGVyLWNodXJjaC1mdWxsLWhvc3RzKS4gIgogICAgICAgICAgICArICJVc2UgRm9yY2Ug",
    "U3luYyAvIFRpcCBFc2NhcGUgLyBEaWFnbm9zZSBvbmx5LiIpOwogICAgfQp9CiNlbmRpZgo="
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
    if ($written.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $written.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $head.IndexOf("fight-video-start-order", [StringComparison]::Ordinal) -lt 0) {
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
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read fight-video-start-order."
exit 0
