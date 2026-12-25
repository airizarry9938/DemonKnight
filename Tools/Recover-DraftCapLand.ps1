# Recover DemonKnight tip pew-change-exclamation with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip files directly.
param(
    [string]$ProjectRoot = "",
    [string]$Ref = "9e98b6cc0a8c2132bd8778b195765667c2975b94"
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 36"
$TipId = "pew-change-exclamation"
$FallbackRef = "cursor/pew-change-exclamation-6b1a"
$MainSha = "9e98b6cc0a8c2132bd8778b195765667c2975b94"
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
            "TryBlockPausedTownAction","draft-cap-land","draft-cap-seat","draft-cap-hire","church-hud-dock","church-select-dock","march-sprite-highlight","sprite-hug-highlight","hud-horizontal","hud-purse-legends","legends-panel","church-alliances-dice","bribe-plus-2g","CurrentBribeBaseFee","no-gold-on-wipe","ComputeLossGoldTotal","ReclaimEarlyStartBonusIfWaveLost","no-gold-bribe-plus-2g","no-gold-bribe-plus-2g-clean-orange","knights-valor","get-hit-slot","peasant-hit-victory","victory-two-cards","victory-battle-layout","panel-cutoff-slowdown","unity-slow-open","safe-mode-ignore","pew-change-exclamation","fight-video-start-order","StartBattleAfterVideoReady","battle-visualizer-cs0136","fight-background-video","pew-bookmark","victory-card-text","battle-video-display","fast-force-delete","SettleExperiencedWaveRivalries","EnsureBattleEngineReady")) {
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
        if ($Body.IndexOf("church-hud-dock") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("PaidBribeFee") -lt 0 -or $Body.IndexOf("BribeSurchargeGold") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("FindGetHitSlot") -lt 0 -or $Body.IndexOf("SettleExperiencedWaveRivalries") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("KNIGHT'S VALOR") -lt 0 -or $Body.IndexOf("class BookmarkPewBadge") -lt 0 -or $Body.IndexOf("isBookmarked") -lt 0 -or $Body.IndexOf("class PewChangeExclamationBadge") -lt 0 -or $Body.IndexOf("pewChangeUnacked") -lt 0 -or $Body.IndexOf("FlagUnitChanged") -lt 0 -or $Body.IndexOf("class UnitInfoDock") -lt 0 -or $Body.IndexOf("class ChurchStarGlyphs") -lt 0 -or $Body.IndexOf("FaceIsInstalled") -lt 0) {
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
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "pew-change-exclamation"') -lt 0) {
        throw "PackageVersion is not pew-change-exclamation"
    }
    if ($Rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs") -and ($Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("HasAssignedPackageId") -lt 0 -or $Body.IndexOf("SafeModeArthurianRestore OnLoad skip") -lt 0)) {
        throw "DemonKnightSafeModeCs0260Escape.cs missing unity-slow-open OnLoad skip"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs")) {
        $missing = @()
        if ($Body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0) { $missing += "SpriteIdentityKey" }
        if ($Body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) { $missing += "GetEntityId" }
        if ($Body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("fight-background-video", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("pew-bookmark", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-video-display", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("victory-card-text", [StringComparison]::Ordinal) -lt 0) { $missing += "safe-mode-ignore" }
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
        if ($Body.IndexOf("PewChangeExclamationBadge") -lt 0) { throw "PaperDollSeatView.cs missing pew change exclamation" }
        if ($Body.IndexOf("CanReorderSeatSiblings") -lt 0) { throw "PaperDollSeatView.cs missing CanReorderSeatSiblings" }
        if ($Body.IndexOf("RememberSeatIndex") -lt 0) { throw "PaperDollSeatView.cs missing RememberSeatIndex" }
        if ($Body.IndexOf("GetAlphaOutlineSprite") -lt 0 -or $Body.IndexOf("ApplySpriteHugHighlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0) { throw "PaperDollSeatView.cs missing sprite-hug outline" }
        if ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("ThiefGlintSeconds") -lt 0) { throw "PaperDollSeatView.cs missing church-alliances-dice thief flash" }
        if ($Body.IndexOf("bribe-plus-2g") -lt 0) { throw "PaperDollSeatView.cs missing bribe-plus-2g" }
        if ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0) { throw "PaperDollSeatView.cs missing no-gold-bribe-plus-2g" }
        if ($Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("FriendCoverColor") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0) { throw "PaperDollSeatView.cs missing no-gold-bribe-plus-2g-clean-orange friend rim" }
        if ($Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VALOR") -lt 0) { throw "PaperDollSeatView.cs missing get-hit-slot pew label" }
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs")) {
        if ($Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
            throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
        }
        if ($Body.IndexOf("IsWarbandFull") -lt 0 -or $Body.IndexOf("IsRecruitLocked") -ge 0) {
            throw "SomersetChurchUI.cs still locks seats or lost the hire cap"
        }
        if ($Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("Knight's Valor") -lt 0 -or $Body.IndexOf("ToggleSelectedBookmark") -lt 0 -or $Body.IndexOf("PewChangeExclamationBadge.Acknowledge") -lt 0 -or $Body.IndexOf("ShowNegotiateOverlay") -lt 0 -or $Body.IndexOf("EnsureHudGoldLabel") -lt 0 -or $Body.IndexOf("EnsureLegendsHudButton") -lt 0 -or $Body.IndexOf("EnsureRuntimeLegendCodexPanel") -lt 0 -or $Body.IndexOf("ApplyReadableHudText") -lt 0 -or $Body.IndexOf("SelectChurchUnit") -lt 0 -or $Body.IndexOf("DeselectChurchUnit") -lt 0 -or $Body.IndexOf("RelayoutChurchSeatsAfterDock") -lt 0 -or $Body.IndexOf("EnsureRuntimeTavernDicePanel") -lt 0 -or $Body.IndexOf("ApplyUnitInfoDockLayout") -lt 0 -or $Body.IndexOf("Horde Arrives") -lt 0 -or $Body.IndexOf("AllianceColorKey") -lt 0 -or $Body.IndexOf("#C78547") -lt 0 -or $Body.IndexOf('"Legends"') -lt 0) {
            throw "SomersetChurchUI.cs missing get-hit-slot HUD / select / dock markers"
        }
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("EnsureUnitInfoDockBuilt") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("Unit Info: Left  [on]") -lt 0 -or $Body.IndexOf("UnitInfoDock.Bottom") -ge 0)) {
        throw "MainMenuUI.cs missing Left/Right unit info dock"
    }
    if ($Rel.EndsWith("AutoBattlerEngine.cs") -and ($Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("ComputeLossGoldTotal") -lt 0 -or $Body.IndexOf("ReclaimEarlyStartBonusIfWaveLost") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("TriggerHitVisual") -lt 0 -or $Body.IndexOf("TriggerWaveVictoryScreen") -lt 0)) {
        throw "AutoBattlerEngine.cs missing EnsureExists / victory-two-cards"
    }
    if ($Rel.EndsWith("TownSplitUIController.cs") -and ($Body.IndexOf("BindRuntimeDicePanel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0)) {
        throw "TownSplitUIController.cs missing BindRuntimeDicePanel / dice ante / no-gold-bribe-plus-2g markers"
    }
    if ($Rel.EndsWith("TavernDiceMinigame.cs") -and ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0 -or $Body.IndexOf("CurrentAnteGold") -lt 0 -or $Body.IndexOf("FlagUnitChanged") -lt 0)) {
        throw "TavernDiceMinigame.cs missing church-alliances-dice ante markers"
    }
    if ($Rel.EndsWith("LegendCodexUI.cs") -and ($Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("RewireLegendsToggleButton") -lt 0 -or $Body.IndexOf("class LegendCodexUI") -lt 0)) {
        throw "LegendCodexUI.cs missing legends-panel toggle markers"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and ($Body.IndexOf("victoryRewardPicked") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("No gold this wave") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0 -or $Body.IndexOf("KeepVictoryCanvasAlive") -lt 0 -or $Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("FitCardHelpScroll") -lt 0)) {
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
    if ($Rel.EndsWith("UnitVisualActor.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("CombatPresentationSlots.GetHit") -lt 0)) {
        throw "UnitVisualActor.cs missing Get Hit playback"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("battle Block") -lt 0 -or $Body.IndexOf("Combat Timeline") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Get Hit Tab 7 slot"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("DeferredPromoteId") -lt 0 -or $Body.IndexOf("GetEntityId") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing GetEntityId CS0619 fix"
    }
}


function Get-EmbeddedPaperDoll {
    $b64 = @(
    "Ly8gdGlwOiBwZXctY2hhbmdlLWV4Y2xhbWF0aW9uIOKAlCAhIGFib3ZlIGEgY2hhbmdlZCBwZXcg",
    "c3ByaXRlIHVudGlsIExNQiBzZWxlY3Q7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgov",
    "LyB0aXA6IGZpZ2h0LXZpZGVvLXN0YXJ0LW9yZGVyIOKAlCBNYXJjaCB3YWl0cyBmb3IgdGhlIGZp",
    "cnN0IGNvcGllZCBiYXR0bGUgdmlkZW8gZnJhbWUgYmVmb3JlIGNvbWJhdDsgU29mdFByb21vdGUg",
    "UGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogYmF0dGxlLXZpc3VhbGl6ZXItY3MwMTM2IOKAlCBC",
    "YXR0bGVmaWVsZFZpc3VhbGl6ZXIgRml0U3RpbGxCYWNrZ3JvdW5kVG9WaWRlb1BsYW5lIHVzZXMg",
    "ZGlzdGluY3QgdmlkZW9OYXRpdmVXL0ggbG9jYWxzIHNvIENTMDEzNiBkb2VzIG5vdCBibG9jayBj",
    "b21waWxlOyBmaWdodCB2aWRlbyBzdGlsbCBjb3BpZXMgb250byBhIFNwcml0ZVJlbmRlcmVyOyBT",
    "b2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBmaWdodC1iYWNrZ3JvdW5kLXZp",
    "ZGVvIOKAlCBiYXR0bGUgdmlkZW8gZHJhd3Mgb24gYSBTcHJpdGVSZW5kZXJlciBhYm92ZSB0aGUg",
    "c3RpbGwgYW5kIGJlaGluZCB1bml0czsgUGxheSBzdGFydHMgaW1tZWRpYXRlbHk7IFNvZnRQcm9t",
    "b3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHBldy1ib29rbWFyayDigJQgdW5pdCBwYW5l",
    "bCBOZWdvdGlhdGUgYmVjb21lcyBCb29rbWFyazsgZ3JlZW4gcGV3IGNpcmNsZSBtYXJrcyBpbXBv",
    "cnRhbnQgcmVjcnVpdHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJh",
    "dHRsZS12aWRlby1kaXNwbGF5IOKAlCBiYXR0bGUgUmVuZGVyVGV4dHVyZSBkcmF3cyBvbiBhIHdv",
    "cmxkIFJhd0ltYWdlIGFib3ZlIHRoZSBzdGlsbCBhbmQgYmVoaW5kIHVuaXRzOyBQcmVwYXJlIHRo",
    "ZW4gUGxheTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZmFzdC1mb3Jj",
    "ZS1kZWxldGUg4oCUIEZvcmNlIERlbGV0ZSBhbmQgRGlhZ25vc2UgZG93bmxvYWQgZWFjaCBzY3Jp",
    "cHQgb25jZSBmcm9tIHRoZSBjdXJyZW50IG1haW4gU0hBLCB3aXRoIGEgc2hvcnQgdGltZW91dDsg",
    "RGlhZ25vc2UgcmVwb3J0cyBmaXJzdCBhbmQgZG93bmxvYWRzIG9ubHkgd2hlbiBkaXNrIGlzIHN0",
    "YWxlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2aWN0b3J5LWNhcmQt",
    "dGV4dCDigJQgdmljdG9yeSByZXdhcmQgY2FyZHMgdXNlIHJlYWRhYmxlIHdyYXBwZWQgY29weTsg",
    "bG9uZyB0ZXh0IHNjcm9sbHMgaW5zaWRlIHRoZSBjYXJkOyBFbmQgUnVuIGFuZCBOZXh0IE5pZ2h0",
    "IHN0YXkgY2xlYXI7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNhZmUt",
    "bW9kZS1pZ25vcmUg4oCUIFVuaXR5IDYuNSBHZXRJbnN0YW5jZUlEIENTMDYxOSB1c2VzIEdldEVu",
    "dGl0eUlkOyBwZXcgb3V0bGluZSBjYWNoZSBhbmQgQXJjaGl0ZWN0IFNvZnRQcm9tb3RlIGtlZXAg",
    "dGhlIHNhbWUgaWRlbnRpdHk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6",
    "IHVuaXR5LXNsb3ctb3BlbiDigJQgU2FmZU1vZGUgT25Mb2FkIG5vIGxvbmdlciByZS1kb3dubG9h",
    "ZHMgRWRpdG9yIGhvc3RzIG9uIGEgaGVhbHRoeSBsYXRlciBwYWNrYWdlOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBwYW5lbC1jdXRvZmYtc2xvd2Rvd24g4oCUIHVuaXQg",
    "cGFuZWxzIGFuZCBuZXdzIHNjcm9sbCBmdWxseTsgY2h1cmNoIGV4dHJhcyBsaXN0IGlzIG5vdCBy",
    "ZWJ1aWx0IGV2ZXJ5IGZyYW1lOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiB2aWN0b3J5LWJhdHRsZS1sYXlvdXQg4oCUIHNtYWxsZXIgdmljdG9yeSBidXR0b25zIGFuZCBj",
    "YXJkcywgc2Nyb2xsaW5nIGluZm8gcGFuZWxzLCBleHRyYSB3YXJiYW5kIHBldyBsaXN0LCBzbWFs",
    "bGVyIGJhdHRsZSBzY2VuZSBhbmQgdW5pdHMsIEhQIGJhcnMgYWJvdmUgaGVhZHMsIG5hbWVzIG9u",
    "IGhvdmVyOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2aWN0b3J5LXR3",
    "by1jYXJkcyDigJQgZWFjaCB3YXZlIHZpY3Rvcnkgc2hvd3MgdHdvIGRpc3RpbmN0IGNhcmRzLCBS",
    "Tkctc2h1ZmZsZWQgZnJvbSB0aGUgZnVsbCAxMi10eXBlIHJld2FyZCBwb29sOyBTb2Z0UHJvbW90",
    "ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBwZWFzYW50LWhpdC12aWN0b3J5IOKAlCBlbmVt",
    "eSBoaXRzIG9uIHBlYXNhbnRzIHBsYXkgVGFiIDcgR2V0IEhpdDsgd29uIHdhdmVzIHNob3cgdGhl",
    "IHZpY3Rvcnkgc2NyZWVuOyBleHBlcmllbmNlZCBzdXJ2aXZvcnMgY2xlYXIgc2V0dGxlZCByaXZh",
    "bHJpZXM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGdldC1oaXQtc2xv",
    "dCDigJQgaW5jb21pbmcgaGl0cyBwbGF5IFRhYiA3IEdldCBIaXQ7IGRpY2UgQmxvY2sgcGxheXMg",
    "RGVmZW5kOyBlbXB0eSBHZXQgSGl0IGZhbGxzIGJhY2sgdG8gRGVmZW5kOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBrbmlnaHRzLXZhbG9yIOKAlCBwbGF5ZXItZmFjaW5n",
    "IEZ1bGwgUmVwb3J0IGhpcmUgYm9udXMgaXMgS25pZ2h0J3MgVmFsb3I7IGVmZmVjdCB1bmNoYW5n",
    "ZWQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IG5vLWdvbGQtYnJpYmUt",
    "cGx1cy0yZy1jbGVhbi1vcmFuZ2Ug4oCUIG5vIGdvbGQgb24gd2lwZSwgUGF5IEJyaWJlICsyZywg",
    "YW5kIGEgY2xlYW5lciBkZWFyLWZyaWVuZCBvcmFuZ2UgcmltOyBTb2Z0UHJvbW90ZSBQZXJzaXN0",
    "IHVudG91Y2hlZC4KLy8gdGlwOiBuby1nb2xkLWJyaWJlLXBsdXMtMmcg4oCUIGxvc3Qgb3Igd2lw",
    "ZWQgd2F2ZXMgcGF5IG5vIGdvbGQ7IFBheSBCcmliZSBzdGlsbCBjaGFyZ2VzIGRpc2NvdW50ZWQg",
    "QnJpYmVGZWUgcGx1cyAyZzsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDog",
    "YnJpYmUtcGx1cy0yZyDigJQgUGF5IEJyaWJlIGNoYXJnZXMgZGlzY291bnRlZCBCcmliZUZlZSBw",
    "bHVzIDJnIGV4dHJhOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBuby1n",
    "b2xkLW9uLXdpcGUg4oCUIHBld3Mgc3RheSBwdXQ7IGxvc3Qgd2F2ZXMgcGF5IG5vIGdvbGQ7IFNv",
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNsZWFuLW9yYW5nZS1oaWdobGln",
    "aHQg4oCUIGRlYXItZnJpZW5kIG9yYW5nZSBpcyBhIGNsZWFuZXIgc3ByaXRlIHJpbSwgbm90IGEg",
    "ZmlsbGVkIGJveDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogY2h1cmNo",
    "LWFsbGlhbmNlcy1kaWNlIOKAlCBzdWJ0bGVyIHB1cnBsZS9vcmFuZ2Ugc3ByaXRlIHJpbXM7IHF1",
    "aWNrZXIgb25lLXRoaWVmIHJlZCBmbGFzaDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu",
    "Ci8vIHRpcDogbGVnZW5kcy1wYW5lbCDigJQgcGV3cyBzdGF5IHB1dCB3aGlsZSBIVUQgTGVnZW5k",
    "cyBvcGVucyB0aGUgcGFuZWw7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6",
    "IGh1ZC1wdXJzZS1sZWdlbmRzIOKAlCBwZXdzIHN0YXkgcHV0IHdoaWxlIFJveWFsIEdvbGQgYW5k",
    "IExlZ2VuZHMgcmV0dXJuIHRvIHRoZSBIVUQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVk",
    "LgovLyB0aXA6IGh1ZC1ob3Jpem9udGFsIOKAlCBwZXdzIHN0YXkgcHV0IHdoaWxlIHRoZSBjaHVy",
    "Y2ggSFVEIHN0cmV0Y2hlczsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDog",
    "c3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIHB1cnBsZS9vcmFuZ2UgbWFya3MgZm9sbG93IGJvZHkg",
    "c3ByaXRlIGFscGhhLCBub3QgdGhlIHBldyByZWN0YW5nbGU7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLyB0aXA6IG1hcmNoLXNwcml0ZS1oaWdobGlnaHQg4oCUIHB1cnBsZSByaXZh",
    "bHJ5IGFuZCBvcmFuZ2UgZnJpZW5kIG1hcmtzIGFyZSBzcHJpdGUgb3V0bGluZXMsIG5vdCBmaWxs",
    "ZWQgYm94ZXM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNodXJjaC1z",
    "ZWxlY3QtZG9jayDigJQgTE1CIHNlbGVjdHMsIFJNQiBkZXNlbGVjdHM7IHNlYXQgaW5kZXggc3Vy",
    "dml2ZXMgZG9jayByZWZsb3c7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6",
    "IGNodXJjaC1odWQtZG9jayDigJQgc2tpcCBQZXdTZWF0SG92ZXJIaWdobGlnaHQgc2libGluZyBj",
    "aGFuZ2VzIHdoaWxlIHRoZSBzZWF0IGlzIGRpc2FibGluZzsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2FwLWhpcmUg4oCUIHBld3Mgc3RheSBhY2Nlc3NpYmxl",
    "OyB3YXJiYW5kIGhpcmUgY2FwIHN0YXJ0cyBhdCAxMDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRv",
    "dWNoZWQuCi8vIHRpcDogZHJhZnQtY2FwLXNlYXQg4oCUIFBhcGVyRG9sbFNlYXRWaWV3IGRlY2xh",
    "cmVzIGJvdW5kUmVjcnVpdCBmb3IgbG9jayBjaHJvbWU7IEJvdW5kIHN0YXlzOyBTb2Z0UHJvbW90",
    "ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAtbGFuZCDigJQgRm9yY2UgU3lu",
    "YyBIYXJkUmVzdG9yZXMgR2FtZUxvb3AgZHJhZnQtY2FwIGZpZWxkcyB3aXRoIGNhbGxlcnM7IFBh",
    "cGVyRG9sbCBsb2NrIHVzZXMgYm91bmRSZWNydWl0OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91",
    "Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAtcmV3YXJkcyDigJQgZHJhZnQgY2FwIDEwLzQ4LCBVbml0",
    "cyBuL2NhcCBIVUQsIHBvc3Qtd2F2ZSB2aWN0b3J5IHJld2FyZHM7IFNvZnRQcm9tb3RlIFBlcnNp",
    "c3QgdW50b3VjaGVkLgovLyB0aXA6IHZpY3RvcnktZm91ci1wYW5lbHMg4oCUIGdvbGQgbGVkZ2Vy",
    "IGlzIGEgZm91cnRoIHNjcm9sbCBwYW5lbCBiZXNpZGUgVE9QIFVOSVRTIC8gRGVhdGhzIC8gU3Vy",
    "dml2b3JzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBoZWFydHMtaW5s",
    "aW5lLWxpc3RzIOKAlCB2aWN0b3J5IOKZpSBpbiBlYWNoIG5hbWUgcm93IChvbmUgVW5pdFJvc3Rl",
    "ckxpc3QpOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2ZXRlcmFuLXN0",
    "YXJzIOKAlCBlYWNoIHN1cnZpdmVkIHdhdmUgYWRkcyBvbmUg4piFLCB1bmNhcHBlZDsgU29mdFBy",
    "b21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogcml2YWxyeS1oaWdobGlnaHQg4oCUIFNl",
    "dFJpdmFscnlDb3ZlciBwYWludHMgYSBwdXJwbGUgcGFydGx5IHRyYW5zcGFyZW50IHdhc2ggb24g",
    "bGl2ZSByaXZhbHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNlYXR2",
    "aWV3LXN5bmMtbGFuZCDigJQgRm9yY2UgU3luYyBtdXN0IGtlZXAgRmxhc2hUaGllZkdsaW50IGlu",
    "c2lkZSBQYXBlckRvbGxTZWF0VmlldzsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8v",
    "IHRpcDogc2VhdHZpZXctY29tcGlsZS1zY29wZSDigJQgRmxhc2hUaGllZkdsaW50IGxpdmVzIGlu",
    "c2lkZSBQYXBlckRvbGxTZWF0VmlldywgYmVmb3JlIE1vZHVsYXJTcHJpdGVBbmltYXRvcjsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc2VhdHZpZXctZmxhc2h0aGllZi1j",
    "czAxMDMg4oCUIEVuc3VyZU1vZHVsYXJMYXllcnMgKyBGbGFzaFRoaWVmR2xpbnQgc3RheSBvbiB0",
    "aGUgc2VhdCB2aWV3OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBrZXli",
    "b2FyZC1zZWxlY3RvciDigJQgU2V0S2V5Ym9hcmRGb2N1c2VkIGZvciBXQVNEL2Fycm93IHBldyBm",
    "b2N1czsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogd2FyYmFuZC1pbnRl",
    "bC10aGllZiDigJQgaGlyZSByZXZlYWwgVkZYIG9ubHkgKG5vIGZyZWUgU2NvdXQgdW5sb2NrKTsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZmF2b3JpdGUtaGVhcnQtbGFu",
    "ZCDigJQgRmF2b3JpdGVIZWFydEJhZGdlIGNvbXBpbGVzIGZyb20gR2FtZURhdGFUeXBlcyArIEhh",
    "cmRSZXN0b3JlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBmaXgtYmF0",
    "dGxlLWZhY2luZy1hcHBseSDigJQgQ2h1cmNoIGJvZHkgTVVTVCBrZWVwICgpID0+IENsb3NlRmxv",
    "YXRpbmdNb2RhbHMoKSB3cmFwcyAoQ1MxNTAzKTsgVGlwTGFkZGVyIEhhcmRUaXAtcGluIENodXJj",
    "aCBGSVJTVDsgU29mdFByb21vdGUgUGVyc2lzdCBuZXZlciBlZGl0LiBUcnlCbG9jayByZXRhaW5l",
    "ZC4KLy8gdGlwOiBmaXgtYmF0dGxlLWZhY2luZy1hcHBseSDigJQgQXJjaGl0ZWN0IEZsaXAgR29v",
    "ZC9FdmlsIGZhY2luZyBhcHBsaWVzIGluIGJhdHRsZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRv",
    "dWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93bkFjdGlvbiByZXRhaW5lZC4KLy8gdGlwOiB0aXBsYWRk",
    "ZXItY2h1cmNoLWxhbWJkYS1waW4g4oCUIENodXJjaCBVbml0eUFjdGlvbiB3cmFwIENsb3NlRmxv",
    "YXRpbmdNb2RhbHMgKENTMTUwMyk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0",
    "aXA6IHRpcGVzY2FwZS1oYXJkdGlwLWZpcnN0IOKAlCBIYXJkVGlwLXBpbiBGSVJTVCB2aWEgVGlw",
    "RXNjYXBlIFRpcExhZGRlcjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDog",
    "c3luYy1waW4taGFyZHRpcC1hY3RvcnMg4oCUIFRpcExhZGRlciBNdXN0UmVzdG9yZSBIYXJkVGlw",
    "LXBpbiBVVkEvVlNCL0NodXJjaDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRyeUJs",
    "b2NrUGF1c2VkVG93bkFjdGlvbiByZXRhaW5lZC4KLy8gdGlwOiBzeW5jLWFjY2VwdC10aXAtYWN0",
    "b3JzIOKAlCBjb21wYW5pb24gdGlwIGJ1bXA7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVk",
    "LgovLyB0aXA6IGJhdHRsZS1iZy1mdWxsc2NyZWVuIOKAlCBiYXR0bGUgQkcgY292ZXIgZnVsbHNj",
    "cmVlbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93bkFj",
    "dGlvbiByZXRhaW5lZC4KLy8gdGlwOiBmaXgtc3RhcnMtYmxlZWQtcGFuZWxzIOKAlCBwZXcg4piF",
    "IG5ldmVyIGJsZWVkIHRocm91Z2ggdG93biBtb2RhbHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50",
    "b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRvd25BY3Rpb24gcmV0YWluZWQuCi8vIHRpcDogZm9yY2Ut",
    "d3JpdGUtdGlwLWFjdG9ycy1tZW51IOKAlCBlbWJlZCBBcnRodXJpYW4vISEhIEZvcmNlIFdyaXRl",
    "IFRpcCBBY3RvcnMgT25seSAoSGFyZFRpcC1waW4gR2FtZUxvb3ArVVZBK1ZTQitDaHVyY2g7IG5v",
    "IFRpcExhZGRlciBGb3JjZSBTeW5jKTsgU29mdFByb21vdGUgUGVyc2lzdCBuZXZlciBlZGl0Lgp1",
    "c2luZyBTeXN0ZW07CnVzaW5nIFVuaXR5RW5naW5lOwp1c2luZyBVbml0eUVuZ2luZS5FdmVudFN5",
    "c3RlbXM7CnVzaW5nIFVuaXR5RW5naW5lLlVJOwp1c2luZyBUTVBybzsKdXNpbmcgU3lzdGVtLkNv",
    "bGxlY3Rpb25zOwp1c2luZyBTeXN0ZW0uQ29sbGVjdGlvbnMuR2VuZXJpYzsKCm5hbWVzcGFjZSBB",
    "cnRodXJpYW5BdXRvYmF0dGxlcgp7CiAgICAvLy8gPHN1bW1hcnk+CiAgICAvLy8gUGV3IHNlYXQ6",
    "IHNpbmdsZSBTcHJpdGUgb24gQm9keSAobm8gcGFwZXJkb2xsIE91dGZpdC9IZWFkL1Byb3Agc3Rh",
    "Y2spLgogICAgLy8vIERyaXZlbiBieSA8c2VlIGNyZWY9IlRvd25zZm9sa0FwcGVhcmFuY2UiLz4u",
    "cG9zZUluZGV4IOKGkiBNb2R1bGFyU3ByaXRlTGlicmFyeS5iYXNlUG9zZXMuCiAgICAvLy8gPC9z",
    "dW1tYXJ5PgogICAgcHVibGljIGNsYXNzIFBhcGVyRG9sbFNlYXRWaWV3IDogTW9ub0JlaGF2aW91",
    "cgogICAgewogICAgICAgIHB1YmxpYyBJbWFnZSBib2R5TGF5ZXI7CiAgICAgICAgcHVibGljIElt",
    "YWdlIG91dGZpdExheWVyOwogICAgICAgIHB1YmxpYyBJbWFnZSBoZWFkTGF5ZXI7CiAgICAgICAg",
    "cHVibGljIEltYWdlIHByb3BMYXllcjsKICAgICAgICBwdWJsaWMgSW1hZ2UgbW9vZExheWVyOwog",
    "ICAgICAgIHB1YmxpYyBCdXR0b24gc2VhdEJ1dHRvbjsKICAgICAgICBwdWJsaWMgVGV4dE1lc2hQ",
    "cm9VR1VJIHNlYXRMYWJlbDsKICAgICAgICBwdWJsaWMgUmVjcnVpdEluc3RhbmNlIEJvdW5kIHsg",
    "Z2V0OyBwcml2YXRlIHNldDsgfQogICAgICAgIC8vIHRpcDogZHJhZnQtY2FwLWhpcmUg4oCUIGJv",
    "dW5kUmVjcnVpdCBzdGF5cyBkZWNsYXJlZCBvbiBQYXBlckRvbGxTZWF0Vmlldy4gUGV3U2VhdEhv",
    "dmVySGlnaGxpZ2h0LmJvdW5kUmVjcnVpdCBpcyBhIGRpZmZlcmVudCBjbGFzcy4gU2VhdHMgYXJl",
    "IG5ldmVyIGxvY2tlZCBieSBkcmFmdCBjYXAuCiAgICAgICAgUmVjcnVpdEluc3RhbmNlIGJvdW5k",
    "UmVjcnVpdDsKICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiBjaHVyY2gtc2VsZWN0LWRvY2sg4oCU",
    "IHBldyBpbmRleCBrZXB0IHNvIGRvY2sgcmVmbG93IG5ldmVyIHJlYnVpbGRzIHNlYXRzLjwvc3Vt",
    "bWFyeT4KICAgICAgICBwdWJsaWMgaW50IFNlYXRJbmRleCB7IGdldDsgcHJpdmF0ZSBzZXQ7IH0g",
    "PSAtMTsKCiAgICAgICAgc3RhdGljIGJvb2wgX2xvZ2dlZEZpcnN0QmluZDsKCiAgICAgICAgcHVi",
    "bGljIHZvaWQgUmVtZW1iZXJTZWF0SW5kZXgoaW50IHNlYXRJbmRleCkKICAgICAgICB7CiAgICAg",
    "ICAgICAgIFNlYXRJbmRleCA9IHNlYXRJbmRleDsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3Vt",
    "bWFyeT5MZWdhY3k6IGxlZnQtY2xpY2sgPSBzZWxlY3QuIFByZWZlciB0aGUgaG92ZXIvUk1CIG92",
    "ZXJsb2FkLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kKFJlY3J1aXRJbnN0YW5j",
    "ZSByZWNydWl0LCBTeXN0ZW0uQWN0aW9uPFJlY3J1aXRJbnN0YW5jZT4gb25DbGljaykgPT4KICAg",
    "ICAgICAgICAgQmluZCgKICAgICAgICAgICAgICAgIHJlY3J1aXQsCiAgICAgICAgICAgICAgICBv",
    "bkxlZnRDbGljazogKCkgPT4gb25DbGljaz8uSW52b2tlKHJlY3J1aXQpLAogICAgICAgICAgICAg",
    "ICAgb25Ib3ZlcjogbnVsbCwKICAgICAgICAgICAgICAgIG9uUmlnaHRDbGljazogKCkgPT4gb25D",
    "bGljaz8uSW52b2tlKHJlY3J1aXQpKTsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8v",
    "LyBIb3ZlciDihpIgdW5pdCBpbmZvIChubyBsb2NrKS4gTE1CIOKGkiBzZWxlY3QuIFJNQiDihpIg",
    "ZGVzZWxlY3QuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5k",
    "KAogICAgICAgICAgICBSZWNydWl0SW5zdGFuY2UgcmVjcnVpdCwKICAgICAgICAgICAgQWN0aW9u",
    "IG9uTGVmdENsaWNrLAogICAgICAgICAgICBBY3Rpb24gb25Ib3ZlciwKICAgICAgICAgICAgQWN0",
    "aW9uIG9uUmlnaHRDbGljaykKICAgICAgICAgICAgPT4gQmluZChyZWNydWl0LCBvbkxlZnRDbGlj",
    "aywgb25Ib3Zlciwgb25SaWdodENsaWNrLCB1c2VMaWJyYXJ5QXJ0OiB0cnVlKTsKCiAgICAgICAg",
    "Ly8vIDxwYXJhbSBuYW1lPSJ1c2VMaWJyYXJ5QXJ0Ij4KICAgICAgICAvLy8gRmFsc2UgPSBjaHVy",
    "Y2ggcGV3czogY2FsbGVyIHBhaW50cyBCT0RZIHZpYSBDbGFzc1Nwcml0ZVBvb2wgLyBTdGFnZUxh",
    "eW91dCBhc3NpZ24tZ3VpZGUKICAgICAgICAvLy8gdGhlbiBvcHRpb25hbCBGQUNFIG92ZXJsYXkg",
    "dmlhIEFwcGx5RmFjZU92ZXJsYXkgKFRhYiA1KS4gTmV2ZXIgZmFjZS1hcy1ib2R5LgogICAgICAg",
    "IC8vLyA8L3BhcmFtPgogICAgICAgIHB1YmxpYyB2b2lkIEJpbmQoCiAgICAgICAgICAgIFJlY3J1",
    "aXRJbnN0YW5jZSByZWNydWl0LAogICAgICAgICAgICBBY3Rpb24gb25MZWZ0Q2xpY2ssCiAgICAg",
    "ICAgICAgIEFjdGlvbiBvbkhvdmVyLAogICAgICAgICAgICBBY3Rpb24gb25SaWdodENsaWNrLAog",
    "ICAgICAgICAgICBib29sIHVzZUxpYnJhcnlBcnQpCiAgICAgICAgewogICAgICAgICAgICBCb3Vu",
    "ZCA9IHJlY3J1aXQ7CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IHJlY3J1aXQ7CiAgICAgICAg",
    "ICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVO",
    "b25Nb2R1bGFySW1hZ2VzKGxheWVycyk7CgogICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxs",
    "KQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAocmVjcnVpdC5hcHBlYXJhbmNlID09",
    "IG51bGwgJiYgdXNlTGlicmFyeUFydCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICB2YXIgbGliID0gVG93bnNmb2xrVmlzdWFsQXBwbGllci5MaWJyYXJ5OwogICAgICAgICAg",
    "ICAgICAgICAgIHJlY3J1aXQuYXBwZWFyYW5jZSA9IFRvd25zZm9sa0FwcGVhcmFuY2UuR2VuZXJh",
    "dGUoCiAgICAgICAgICAgICAgICAgICAgICAgIHJlY3J1aXQudW5pdFR5cGUsIHJlY3J1aXQudW5p",
    "dElELCByZWNydWl0LnBld1NlYXRJbmRleCwgbGliKTsKICAgICAgICAgICAgICAgIH0KICAgICAg",
    "ICAgICAgICAgIHJlY3J1aXQuYXBwZWFyYW5jZT8uQmluZFNlYXRTYWx0KHJlY3J1aXQucGV3U2Vh",
    "dEluZGV4KTsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgaWYgKHVzZUxpYnJhcnlBcnQpCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuQXBwbHko",
    "cmVjcnVpdD8uYXBwZWFyYW5jZSwgbGF5ZXJzLCByZWNydWl0KTsKICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGlmIChsYXllcnMuYm9k",
    "eSAhPSBudWxsKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIGxheWVycy5i",
    "b2R5LnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuY29sb3Ig",
    "PSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5ZiwgMC40MGYpOwogICAgICAgICAgICAgICAg",
    "ICAgIGxheWVycy5ib2R5LmVuYWJsZWQgPSB0cnVlOwogICAgICAgICAgICAgICAgfQogICAgICAg",
    "ICAgICAgICAgaWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgeyBsYXllcnMub3V0Zml0LnNwcml0",
    "ZSA9IG51bGw7IGxheWVycy5vdXRmaXQuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgICAg",
    "ICBpZiAobGF5ZXJzLmhlYWQgIT0gbnVsbCkgeyBsYXllcnMuaGVhZC5zcHJpdGUgPSBudWxsOyBs",
    "YXllcnMuaGVhZC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgICAgIGlmIChsYXllcnMu",
    "cHJvcCAhPSBudWxsKSB7IGxheWVycy5wcm9wLnNwcml0ZSA9IG51bGw7IGxheWVycy5wcm9wLmVu",
    "YWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoIV9sb2dnZWRG",
    "aXJzdEJpbmQgJiYgcmVjcnVpdCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICBfbG9nZ2VkRmlyc3RCaW5kID0gdHJ1ZTsKICAgICAgICAgICAgICAgIHN0cmluZyBib2R5TmFt",
    "ZSA9IGxheWVycy5ib2R5ICE9IG51bGwgJiYgbGF5ZXJzLmJvZHkuc3ByaXRlICE9IG51bGwKICAg",
    "ICAgICAgICAgICAgICAgICA/IGxheWVycy5ib2R5LnNwcml0ZS5uYW1lIDogIk5VTEwiOwogICAg",
    "ICAgICAgICAgICAgRGVidWcuTG9nKAogICAgICAgICAgICAgICAgICAgICQiW0RlbW9uS25pZ2h0",
    "XSBGaXJzdCBwZXcgQmluZCAne3JlY3J1aXQuY2hhcmFjdGVyTmFtZX0nIHVzZUxpYnJhcnlBcnQ9",
    "e3VzZUxpYnJhcnlBcnR9IGJvZHk9e2JvZHlOYW1lfSIpOwogICAgICAgICAgICB9CgogICAgICAg",
    "ICAgICBpZiAobW9vZExheWVyICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "IG1vb2RMYXllci5zcHJpdGUgPSByZWNydWl0ICE9IG51bGwgPyByZWNydWl0Lm1vb2RPdmVybGF5",
    "U3ByaXRlIDogbnVsbDsKICAgICAgICAgICAgICAgIG1vb2RMYXllci5lbmFibGVkID0gcmVjcnVp",
    "dCAhPSBudWxsICYmIHJlY3J1aXQubW9vZE92ZXJsYXlTcHJpdGUgIT0gbnVsbDsKICAgICAgICAg",
    "ICAgICAgIG1vb2RMYXllci50cmFuc2Zvcm0uU2V0QXNMYXN0U2libGluZygpOwogICAgICAgICAg",
    "ICB9CgogICAgICAgICAgICBpZiAoc2VhdExhYmVsICE9IG51bGwpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIGJvb2wgaGFzQXJ0ID0gbGF5ZXJzLmJvZHkgIT0gbnVsbCAmJiBsYXllcnMu",
    "Ym9keS5zcHJpdGUgIT0gbnVsbDsKICAgICAgICAgICAgICAgIGlmIChyZWNydWl0ICE9IG51bGwg",
    "JiYgcmVjcnVpdC5pc1NpcmVuRW5jaGFudHJlc3MpIHNlYXRMYWJlbC50ZXh0ID0gIuKZqiI7CiAg",
    "ICAgICAgICAgICAgICBlbHNlIGlmICghaGFzQXJ0ICYmIHJlY3J1aXQgIT0gbnVsbCkgc2VhdExh",
    "YmVsLnRleHQgPSByZWNydWl0LnVuaXRUeXBlLlRvU3RyaW5nKClbLi4xXTsKICAgICAgICAgICAg",
    "ICAgIGVsc2Ugc2VhdExhYmVsLnRleHQgPSAiIjsKICAgICAgICAgICAgICAgIGlmIChyZWNydWl0",
    "ICE9IG51bGwgJiYgcmVjcnVpdC5oYXNTcG9uc29yc0VkZ2UpCiAgICAgICAgICAgICAgICAgICAg",
    "c2VhdExhYmVsLnRleHQgPSBzdHJpbmcuSXNOdWxsT3JFbXB0eShzZWF0TGFiZWwudGV4dCkgPyAi",
    "4piFIFZBTE9SIiA6IHNlYXRMYWJlbC50ZXh0ICsgIiDimIUiOwogICAgICAgICAgICAgICAgaWYg",
    "KHJlY3J1aXQgIT0gbnVsbCAmJiBEcmFmdENhcFJld2FyZHMuSXNCb3VudHlTZWF0KHJlY3J1aXQp",
    "KQogICAgICAgICAgICAgICAgICAgIHNlYXRMYWJlbC50ZXh0ID0gc3RyaW5nLklzTnVsbE9yRW1w",
    "dHkoc2VhdExhYmVsLnRleHQpID8gIisxMDBnIiA6IHNlYXRMYWJlbC50ZXh0ICsgIiArMTAwZyI7",
    "CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmIChyZWNydWl0ICE9IG51bGwgJiYgcmVjcnVp",
    "dC5Jc01lbGVlU3R1Y2tJbkJhY2tSb3cgJiYgc2VhdExhYmVsICE9IG51bGwpCiAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgIHNlYXRMYWJlbC5jb2xvciA9IG5ldyBDb2xvcigxZiwgMC43MmYs",
    "IDAuMmYpOwogICAgICAgICAgICAgICAgaWYgKHN0cmluZy5Jc051bGxPckVtcHR5KHNlYXRMYWJl",
    "bC50ZXh0KSkgc2VhdExhYmVsLnRleHQgPSAiISI7CiAgICAgICAgICAgIH0KICAgICAgICAgICAg",
    "ZWxzZSBpZiAoc2VhdExhYmVsICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "IGlmIChib3VuZFJlY3J1aXQgIT0gbnVsbCAmJiBEcmFmdENhcFJld2FyZHMuSXNCb3VudHlTZWF0",
    "KGJvdW5kUmVjcnVpdCkpCiAgICAgICAgICAgICAgICAgICAgc2VhdExhYmVsLmNvbG9yID0gbmV3",
    "IENvbG9yKDFmLCAwLjg0ZiwgMC4yMmYpOwogICAgICAgICAgICAgICAgZWxzZQogICAgICAgICAg",
    "ICAgICAgICAgIHNlYXRMYWJlbC5jb2xvciA9IG5ldyBDb2xvcigwLjk1ZiwgMC45ZiwgMC44Zik7",
    "CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGlmIChzZWF0QnV0dG9uID09IG51bGwpIHNlYXRC",
    "dXR0b24gPSBHZXRDb21wb25lbnQ8QnV0dG9uPigpID8/IGdhbWVPYmplY3QuQWRkQ29tcG9uZW50",
    "PEJ1dHRvbj4oKTsKICAgICAgICAgICAgc2VhdEJ1dHRvbi5pbnRlcmFjdGFibGUgPSB0cnVlOwog",
    "ICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbi50YXJnZXRHcmFwaGljID09IG51bGwgJiYgbGF5ZXJz",
    "LmJvZHkgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHNlYXRCdXR0b24udGFyZ2V0R3JhcGhpYyA9",
    "IGxheWVycy5ib2R5OwogICAgICAgICAgICAvLyBObyBDb2xvclRpbnQgd2FzaCDigJQgUGV3U2Vh",
    "dEhvdmVySGlnaGxpZ2h0IGRyYXdzIGFuIG91dGxpbmUgc28gYXJ0IHN0YXlzIHJlYWRhYmxlLgog",
    "ICAgICAgICAgICBzZWF0QnV0dG9uLnRyYW5zaXRpb24gPSBTZWxlY3RhYmxlLlRyYW5zaXRpb24u",
    "Tm9uZTsKICAgICAgICAgICAgc2VhdEJ1dHRvbi5vbkNsaWNrLlJlbW92ZUFsbExpc3RlbmVycygp",
    "OwogICAgICAgICAgICBpZiAob25MZWZ0Q2xpY2sgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHNl",
    "YXRCdXR0b24ub25DbGljay5BZGRMaXN0ZW5lcigoKSA9PiBvbkxlZnRDbGljaygpKTsKCiAgICAg",
    "ICAgICAgIFBld1NlYXRIb3ZlckhpZ2hsaWdodC5FbnN1cmUoCiAgICAgICAgICAgICAgICBnYW1l",
    "T2JqZWN0LAogICAgICAgICAgICAgICAgcmVjcnVpdCAhPSBudWxsLAogICAgICAgICAgICAgICAg",
    "b25Ib3ZlckluZm86IG9uSG92ZXIsCiAgICAgICAgICAgICAgICBvblJpZ2h0Q2xpY2s6IG9uUmln",
    "aHRDbGljayk7CiAgICAgICAgICAgIEdldENvbXBvbmVudDxQZXdTZWF0SG92ZXJIaWdobGlnaHQ+",
    "KCk/LkJpbmRSZWNydWl0KHJlY3J1aXQpOwogICAgICAgICAgICBWaWN0b3J5U3RhckJhZGdlLkFw",
    "cGx5KHRyYW5zZm9ybSwgcmVjcnVpdCk7CiAgICAgICAgICAgIEZhdm9yaXRlSGVhcnRCYWRnZS5B",
    "cHBseSh0cmFuc2Zvcm0sIHJlY3J1aXQpOwogICAgICAgICAgICBCb29rbWFya1Bld0JhZGdlLkFw",
    "cGx5KHRyYW5zZm9ybSwgcmVjcnVpdCk7CiAgICAgICAgICAgIFBld0NoYW5nZUV4Y2xhbWF0aW9u",
    "QmFkZ2UuQXBwbHkodHJhbnNmb3JtLCByZWNydWl0KTsKCiAgICAgICAgICAgIHZhciBhbmltID0g",
    "TW9kdWxhclNwcml0ZUFuaW1hdG9yLkVuc3VyZU9uKGdhbWVPYmplY3QpOwogICAgICAgICAgICBp",
    "ZiAodXNlTGlicmFyeUFydCkKICAgICAgICAgICAgICAgIGFuaW0/LkNvbmZpZ3VyZVBhcGVyRG9s",
    "bCh0aGlzLCByZWNydWl0KTsKICAgICAgICAgICAgZWxzZQogICAgICAgICAgICAgICAgYW5pbT8u",
    "Q29uZmlndXJlQXNzaWduZWRPbmx5UGFwZXJEb2xsKHRoaXMsIHJlY3J1aXQpOwogICAgICAgIH0K",
    "CiAgICAgICAgLy8vIDxzdW1tYXJ5PkZvcmNlIGJvZHkgdG8gU3RhZ2UgUGxhY2VyIC8gVGFiIDQg",
    "Y2xhc3MtcG9vbCBzcHJpdGUgKG5ldmVyIGEgVGFiIDUgZmFjZSkuPC9zdW1tYXJ5PgogICAgICAg",
    "IHB1YmxpYyB2b2lkIEFwcGx5QXNzaWduZWRCb2R5U3ByaXRlKFNwcml0ZSBzcCkKICAgICAgICB7",
    "CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAg",
    "ICAgIEhpZGVOb25Nb2R1bGFySW1hZ2VzKGxheWVycyk7CiAgICAgICAgICAgIGlmIChsYXllcnMu",
    "Ym9keSA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIC8vIFNvZnQtZmFpbDogcmVmdXNlIGZh",
    "Y2UtcG9vbCBzcHJpdGVzIGFzIGJvZHkuCiAgICAgICAgICAgIGlmIChzcCAhPSBudWxsICYmIExl",
    "Z2VuZFBld1BvcnRyYWl0QXBwbGllci5Jc0ZhY2VQb29sU3ByaXRlKHNwKSkKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgRGVidWcuTG9nV2FybmluZygiW0RlbW9uS25pZ2h0XSBTb2Z0LWZh",
    "aWwgQXBwbHlBc3NpZ25lZEJvZHlTcHJpdGU6IHJlZnVzaW5nIGZhY2UtcG9vbCBzcHJpdGUgIiAr",
    "IHNwLm5hbWUpOwogICAgICAgICAgICAgICAgc3AgPSBudWxsOwogICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IHNwOwogICAgICAgICAgICBsYXllcnMuYm9keS5j",
    "b2xvciA9IENvbG9yLndoaXRlOwogICAgICAgICAgICBsYXllcnMuYm9keS5lbmFibGVkID0gc3Ag",
    "IT0gbnVsbDsKICAgICAgICAgICAgbGF5ZXJzLmJvZHkucHJlc2VydmVBc3BlY3QgPSB0cnVlOwog",
    "ICAgICAgICAgICBpZiAobGF5ZXJzLm91dGZpdCAhPSBudWxsKSB7IGxheWVycy5vdXRmaXQuc3By",
    "aXRlID0gbnVsbDsgbGF5ZXJzLm91dGZpdC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAg",
    "aWYgKGxheWVycy5wcm9wICE9IG51bGwpIHsgbGF5ZXJzLnByb3Auc3ByaXRlID0gbnVsbDsgbGF5",
    "ZXJzLnByb3AuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIC8vIEtlZXAgZXhpc3Rpbmcg",
    "ZmFjZSBvdmVybGF5IGlmIGFueSDigJQgQXBwbHlGYWNlT3ZlcmxheSBzZXRzIEhlYWQgc2VwYXJh",
    "dGVseS4KICAgICAgICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFu",
    "aW1hdG9yPigpOwogICAgICAgICAgICBpZiAoYW5pbSAhPSBudWxsKSBhbmltLkxvY2tCb2R5U3By",
    "aXRlKHRydWUpOwogICAgICAgICAgICBHZXRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0",
    "PigpPy5SZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1t",
    "YXJ5PgogICAgICAgIC8vLyBPcHRpb25hbCBUYWIgNSBmYWNlLW9ubHkgb3ZlcmxheSBvbiBIZWFk",
    "LiBOZXZlciB3cml0ZXMgYm9keVNwcml0ZS4KICAgICAgICAvLy8gU29mdC1mYWlscyBib2R5LXBv",
    "b2wgc3ByaXRlcyBhc3NpZ25lZCBhcyBmYWNlcy4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAg",
    "ICAgIHB1YmxpYyB2b2lkIEFwcGx5RmFjZU92ZXJsYXkoU3ByaXRlIGZhY2UpCiAgICAgICAgewog",
    "ICAgICAgICAgICB2YXIgbGF5ZXJzID0gRW5zdXJlTW9kdWxhckxheWVycygpOwogICAgICAgICAg",
    "ICBpZiAobGF5ZXJzLmhlYWQgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoZmFjZSAh",
    "PSBudWxsICYmIExlZ2VuZFBld1BvcnRyYWl0QXBwbGllci5Jc0JvZHlQb29sU3ByaXRlKGZhY2Up",
    "KQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBEZWJ1Zy5Mb2dXYXJuaW5nKCJbRGVtb25L",
    "bmlnaHRdIFNvZnQtZmFpbCBBcHBseUZhY2VPdmVybGF5OiByZWZ1c2luZyBib2R5LXBvb2wgc3By",
    "aXRlICIgKyBmYWNlLm5hbWUpOwogICAgICAgICAgICAgICAgZmFjZSA9IG51bGw7CiAgICAgICAg",
    "ICAgIH0KICAgICAgICAgICAgbGF5ZXJzLmhlYWQuc3ByaXRlID0gZmFjZTsKICAgICAgICAgICAg",
    "bGF5ZXJzLmhlYWQuY29sb3IgPSBDb2xvci53aGl0ZTsKICAgICAgICAgICAgbGF5ZXJzLmhlYWQu",
    "cHJlc2VydmVBc3BlY3QgPSB0cnVlOwogICAgICAgICAgICBsYXllcnMuaGVhZC5lbmFibGVkID0g",
    "ZmFjZSAhPSBudWxsOwogICAgICAgICAgICBpZiAoQm91bmQgIT0gbnVsbCkKICAgICAgICAgICAg",
    "ICAgIEJvdW5kLmhlYWRTcHJpdGUgPSBmYWNlOwogICAgICAgICAgICBHZXRDb21wb25lbnQ8UGV3",
    "U2VhdEhvdmVySGlnaGxpZ2h0PigpPy5SZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0K",
    "CiAgICAgICAgLy8vIDxzdW1tYXJ5PlNvbGlkIC8gZW1wdHkgc2VhdCDigJQgbm8gbGlicmFyeSBj",
    "b3B5Ljwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBDbGVhckJvZHlUb1NvbGlkKCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAg",
    "ICAgICAgICAgIEhpZGVOb25Nb2R1bGFySW1hZ2VzKGxheWVycyk7CiAgICAgICAgICAgIGlmIChs",
    "YXllcnMuYm9keSA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0",
    "ZSA9IG51bGw7CiAgICAgICAgICAgIGxheWVycy5ib2R5LmNvbG9yID0gbmV3IENvbG9yKDAuMTJm",
    "LCAwLjEwZiwgMC4wOWYsIDAuNDBmKTsKICAgICAgICAgICAgbGF5ZXJzLmJvZHkuZW5hYmxlZCA9",
    "IHRydWU7CiAgICAgICAgICAgIGlmIChsYXllcnMub3V0Zml0ICE9IG51bGwpIHsgbGF5ZXJzLm91",
    "dGZpdC5zcHJpdGUgPSBudWxsOyBsYXllcnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsgfQogICAg",
    "ICAgICAgICBpZiAobGF5ZXJzLmhlYWQgIT0gbnVsbCkgeyBsYXllcnMuaGVhZC5zcHJpdGUgPSBu",
    "dWxsOyBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKGxheWVy",
    "cy5wcm9wICE9IG51bGwpIHsgbGF5ZXJzLnByb3Auc3ByaXRlID0gbnVsbDsgbGF5ZXJzLnByb3Au",
    "ZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIHZhciBhbmltID0gR2V0Q29tcG9uZW50PE1v",
    "ZHVsYXJTcHJpdGVBbmltYXRvcj4oKTsKICAgICAgICAgICAgaWYgKGFuaW0gIT0gbnVsbCkgYW5p",
    "bS5Mb2NrQm9keVNwcml0ZSh0cnVlKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIEJp",
    "bmRFbXB0eSgpCiAgICAgICAgewogICAgICAgICAgICBCb3VuZCA9IG51bGw7CiAgICAgICAgICAg",
    "IGJvdW5kUmVjcnVpdCA9IG51bGw7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1",
    "bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSAhPSBudWxsKQogICAgICAg",
    "ICAgICB7CiAgICAgICAgICAgICAgICBsYXllcnMuYm9keS5zcHJpdGUgPSBudWxsOwogICAgICAg",
    "ICAgICAgICAgbGF5ZXJzLmJvZHkuY29sb3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5",
    "ZiwgMC40MGYpOwogICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuZW5hYmxlZCA9IHRydWU7CiAg",
    "ICAgICAgICAgIH0KICAgICAgICAgICAgaWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgbGF5ZXJz",
    "Lm91dGZpdC5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGlmIChsYXllcnMuaGVhZCAhPSBu",
    "dWxsKSBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGlmIChsYXllcnMu",
    "cHJvcCAhPSBudWxsKSBsYXllcnMucHJvcC5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGlm",
    "IChtb29kTGF5ZXIgIT0gbnVsbCkgbW9vZExheWVyLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAg",
    "ICAgaWYgKHNlYXRMYWJlbCAhPSBudWxsKSBzZWF0TGFiZWwudGV4dCA9ICIiOwogICAgICAgICAg",
    "ICBWaWN0b3J5U3RhckJhZGdlLkNsZWFyKHRyYW5zZm9ybSk7CiAgICAgICAgICAgIEZhdm9yaXRl",
    "SGVhcnRCYWRnZS5DbGVhcih0cmFuc2Zvcm0pOwogICAgICAgICAgICBCb29rbWFya1Bld0JhZGdl",
    "LkNsZWFyKHRyYW5zZm9ybSk7CiAgICAgICAgICAgIFBld0NoYW5nZUV4Y2xhbWF0aW9uQmFkZ2Uu",
    "Q2xlYXIodHJhbnNmb3JtKTsKICAgICAgICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8TW9k",
    "dWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBpZiAoYW5pbSAhPSBudWxsKSBhbmlt",
    "LmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKHNlYXRCdXR0b24gIT0gbnVsbCkKICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgc2VhdEJ1dHRvbi5vbkNsaWNrLlJlbW92ZUFsbExp",
    "c3RlbmVycygpOwogICAgICAgICAgICAgICAgc2VhdEJ1dHRvbi5pbnRlcmFjdGFibGUgPSBmYWxz",
    "ZTsKICAgICAgICAgICAgfQogICAgICAgICAgICBQZXdTZWF0SG92ZXJIaWdobGlnaHQuRW5zdXJl",
    "KGdhbWVPYmplY3QsIGZhbHNlLCBudWxsLCBudWxsKTsKICAgICAgICB9CgogICAgICAgIHB1Ymxp",
    "YyBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxheWVyU2V0IEVuc3VyZU1vZHVsYXJMYXllcnMoKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgLy8gTWlncmF0ZSBsZWdhY3kgc2luZ2xlIEltYWdlIG9uIHJv",
    "b3Qg4oaSIEJvZHkgY2hpbGQgd2hlbiBuZWVkZWQuCiAgICAgICAgICAgIGlmIChib2R5TGF5ZXIg",
    "IT0gbnVsbCAmJiBib2R5TGF5ZXIudHJhbnNmb3JtID09IHRyYW5zZm9ybSkKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgLy8gS2VlcCByZWZlcmVuY2U7IEVuc3VyZUNoaWxkTGF5ZXJzIHdp",
    "bGwgY3JlYXRlIG5hbWVkIGNoaWxkcmVuLgogICAgICAgICAgICAgICAgYm9keUxheWVyID0gbnVs",
    "bDsKICAgICAgICAgICAgfQoKICAgICAgICAgICAgdmFyIHNldCA9IFRvd25zZm9sa1Zpc3VhbEFw",
    "cGxpZXIuRW5zdXJlQ2hpbGRMYXllcnModHJhbnNmb3JtLCBjcmVhdGVJZk1pc3Npbmc6IHRydWUp",
    "OwogICAgICAgICAgICBib2R5TGF5ZXIgPSBzZXQuYm9keTsKICAgICAgICAgICAgb3V0Zml0TGF5",
    "ZXIgPSBzZXQub3V0Zml0OwogICAgICAgICAgICBoZWFkTGF5ZXIgPSBzZXQuaGVhZDsKICAgICAg",
    "ICAgICAgcHJvcExheWVyID0gc2V0LnByb3A7CgogICAgICAgICAgICAvLyBSb290IEltYWdlIChp",
    "ZiBhbnkpIHNob3VsZCBub3QgZmlnaHQgd2l0aCBsYXllcmVkIGNoaWxkcmVuLgogICAgICAgICAg",
    "ICB2YXIgcm9vdEltZyA9IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgaWYgKHJv",
    "b3RJbWcgIT0gbnVsbCAmJiByb290SW1nICE9IGJvZHlMYXllcikKICAgICAgICAgICAgewogICAg",
    "ICAgICAgICAgICAgcm9vdEltZy5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICAgICAgcm9vdElt",
    "Zy5jb2xvciA9IG5ldyBDb2xvcigxZiwgMWYsIDFmLCAwZik7CiAgICAgICAgICAgICAgICByb290",
    "SW1nLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIHJvb3RJbWcuZW5hYmxl",
    "ZCA9IGZhbHNlOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbiA9PSBu",
    "dWxsKSBzZWF0QnV0dG9uID0gR2V0Q29tcG9uZW50PEJ1dHRvbj4oKTsKICAgICAgICAgICAgcmV0",
    "dXJuIHNldDsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gUHJl",
    "ZmFiIGF2YXRhciBidXR0b25zIG9mdGVuIGtlZXAgYSBzb2xpZC1jb2xvciBJbWFnZSB0aGF0IHJl",
    "YWRzIGFzIHRoZSBvbGQKICAgICAgICAvLy8gImJveCIgZXZlbiBhZnRlciBtb2R1bGFyIEJvZHkv",
    "T3V0Zml0L0hlYWQgYXJlIGFwcGxpZWQg4oCUIGhpZGUgdGhvc2UuCiAgICAgICAgLy8vIE5ldmVy",
    "IHN0cmlwIHZpY3Rvcnktc3RhciAvIGhvdmVyLXJpbSBjaHJvbWUgKEJpbmQgY2FuIHJlZnJlc2gg",
    "dHdpY2UpLgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgdm9pZCBIaWRlTm9uTW9kdWxh",
    "ckltYWdlcyhUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxheWVyU2V0IGxheWVycykKICAgICAgICB7",
    "CiAgICAgICAgICAgIGZvcmVhY2ggKHZhciBpbWcgaW4gR2V0Q29tcG9uZW50c0luQ2hpbGRyZW48",
    "SW1hZ2U+KHRydWUpKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAoaW1nID09IG51",
    "bGwpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgaWYgKGltZyA9PSBsYXllcnMuYm9keSB8fCBp",
    "bWcgPT0gbGF5ZXJzLm91dGZpdCB8fCBpbWcgPT0gbGF5ZXJzLmhlYWQKICAgICAgICAgICAgICAg",
    "ICAgICB8fCBpbWcgPT0gbGF5ZXJzLnByb3AgfHwgaW1nID09IG1vb2RMYXllcikKICAgICAgICAg",
    "ICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBpbWcudHlwZSA9IEltYWdlLlR5cGUuU2ltcGxl",
    "OwogICAgICAgICAgICAgICAgICAgIGltZy5wcmVzZXJ2ZUFzcGVjdCA9IHRydWU7CiAgICAgICAg",
    "ICAgICAgICAgICAgY29udGludWU7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAv",
    "LyBWaWN0b3J5IOKYhSBiYWRnZSArIHBldyBob3ZlciByaW0gbXVzdCBzdGF5IHZpc2libGUgYWNy",
    "b3NzIEJpbmQgcmVmcmVzaGVzLgogICAgICAgICAgICAgICAgaWYgKElzUHJvdGVjdGVkU2VhdENo",
    "cm9tZShpbWcpKQogICAgICAgICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAgICAgICAgICAg",
    "aW1nLnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgICAgICBpbWcuZW5hYmxlZCA9IGZhbHNlOwog",
    "ICAgICAgICAgICAgICAgaW1nLnJheWNhc3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgfQog",
    "ICAgICAgIH0KCiAgICAgICAgc3RhdGljIGJvb2wgSXNQcm90ZWN0ZWRTZWF0Q2hyb21lKEltYWdl",
    "IGltZykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChpbWcgPT0gbnVsbCkgcmV0dXJuIGZhbHNl",
    "OwogICAgICAgICAgICBUcmFuc2Zvcm0gdCA9IGltZy50cmFuc2Zvcm07CiAgICAgICAgICAgIHdo",
    "aWxlICh0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHN0cmluZyBuID0g",
    "dC5uYW1lOwogICAgICAgICAgICAgICAgaWYgKG4gPT0gVmljdG9yeVN0YXJCYWRnZS5DaGlsZE5h",
    "bWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJTdGFySWNvbiIKICAgICAgICAgICAgICAg",
    "ICAgICB8fCBuID09ICJTdGFyQmciCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSBGYXZvcml0",
    "ZUhlYXJ0QmFkZ2UuQ2hpbGROYW1lCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiSGVhcnRJ",
    "Y29uIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gQm9va21hcmtQZXdCYWRnZS5DaGlsZE5h",
    "bWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJCb29rbWFya0ljb24iCiAgICAgICAgICAg",
    "ICAgICAgICAgfHwgbiA9PSBQZXdDaGFuZ2VFeGNsYW1hdGlvbkJhZGdlLkNoaWxkTmFtZQogICAg",
    "ICAgICAgICAgICAgICAgIHx8IG4gPT0gIkV4Y2xhbWF0aW9uSWNvbiIKICAgICAgICAgICAgICAg",
    "ICAgICB8fCBuID09ICJQZXdIb3ZlclJpbSIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJS",
    "aXZhbHJ5Q292ZXIiCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiRnJpZW5kQ292ZXIiCiAg",
    "ICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiU3ByaXRlTGlua091dGxpbmUiKQogICAgICAgICAg",
    "ICAgICAgICAgIHJldHVybiB0cnVlOwogICAgICAgICAgICAgICAgdCA9IHQucGFyZW50OwogICAg",
    "ICAgICAgICB9CiAgICAgICAgICAgIHJldHVybiBmYWxzZTsKICAgICAgICB9CgogICAgICAgIC8v",
    "LyA8c3VtbWFyeT50aXA6IHNvbWVyc2V0LWdhbWVwbGF5LW92ZXJoYXVsIOKAlCBicmllZiByZWQg",
    "cGV3IGdsaW50IHdoZW4gYSB0aGllZiBzdGVhbHMuPC9zdW1tYXJ5PgogICAgICAgIC8vLyA8c3Vt",
    "bWFyeT50aXA6IHNlYXR2aWV3LWNvbXBpbGUtc2NvcGUg4oCUIEZsYXNoVGhpZWZHbGludCBtdXN0",
    "IHN0YXkgaW5zaWRlIFBhcGVyRG9sbFNlYXRWaWV3LCBub3QgTW9kdWxhclNwcml0ZUFuaW1hdG9y",
    "Ljwvc3VtbWFyeT4KICAgICAgICAvLy8gPHN1bW1hcnk+dGlwOiBjaHVyY2gtYWxsaWFuY2VzLWRp",
    "Y2Ug4oCUIHF1aWNrZXIgcmVkIHRoaWVmIGZsYXNoOyBjaHVyY2ggcGxheXMgb25lIHJhbmRvbSB0",
    "aGllZiBhdCBhIHRpbWUuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyBjb25zdCBmbG9hdCBUaGll",
    "ZkdsaW50U2Vjb25kcyA9IDAuMTBmOwoKICAgICAgICBwdWJsaWMgdm9pZCBGbGFzaFRoaWVmR2xp",
    "bnQoKQogICAgICAgIHsKICAgICAgICAgICAgU3RvcENvcm91dGluZShuYW1lb2YoVGhpZWZHbGlu",
    "dFJvdXRpbmUpKTsKICAgICAgICAgICAgU3RhcnRDb3JvdXRpbmUoVGhpZWZHbGludFJvdXRpbmUo",
    "KSk7CiAgICAgICAgfQoKICAgICAgICBTeXN0ZW0uQ29sbGVjdGlvbnMuSUVudW1lcmF0b3IgVGhp",
    "ZWZHbGludFJvdXRpbmUoKQogICAgICAgIHsKICAgICAgICAgICAgLy8gTGF5ZXJTZXQgaXMgYSBz",
    "dHJ1Y3Q7IGRvIG5vdCBjb21wYXJlIGl0IHRvIG51bGwuCiAgICAgICAgICAgIHZhciBsYXllcnMg",
    "PSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEltYWdlIHRhcmdldCA9IGxheWVy",
    "cy5ib2R5ICE9IG51bGwgPyBsYXllcnMuYm9keSA6IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAg",
    "ICAgICAgICAgaWYgKHRhcmdldCA9PSBudWxsKSB5aWVsZCBicmVhazsKICAgICAgICAgICAgQ29s",
    "b3Igb3JpZyA9IHRhcmdldC5jb2xvcjsKICAgICAgICAgICAgdGFyZ2V0LmNvbG9yID0gbmV3IENv",
    "bG9yKDFmLCAwLjE1ZiwgMC4xMmYsIDFmKTsKICAgICAgICAgICAgeWllbGQgcmV0dXJuIG5ldyBX",
    "YWl0Rm9yU2Vjb25kc1JlYWx0aW1lKFRoaWVmR2xpbnRTZWNvbmRzKTsKICAgICAgICAgICAgaWYg",
    "KHRhcmdldCAhPSBudWxsKSB0YXJnZXQuY29sb3IgPSBvcmlnOwogICAgICAgIH0KICAgIH0KCiAg",
    "ICAvLy8gPHN1bW1hcnk+CiAgICAvLy8gRW1iZWRkZWQgaW4gUGFwZXJEb2xsU2VhdFZpZXcuY3Mg",
    "c28gRm9yY2UgU3luYyBhbHdheXMgbGFuZHMgdGhlIHR5cGUgd2l0aCBhbgogICAgLy8vIEF0b21p",
    "Y0NyaXRpY2FsIFVJIGZpbGUuIE5hbWVkIHRoaW4gTW9ub1NjcmlwdCBhdCBQZXdTZWF0SG92ZXJI",
    "aWdobGlnaHQuY3MgYmluZHMgc2NlbmUvcHJlZmFiIG1fU2NyaXB0LgogICAgLy8vIHRpcDogZml4",
    "LWNodXJjaC1yZWNydWl0LWluc3BlY3Qg4oCUIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVk",
    "LgogICAgLy8gdGlwOiBmaXgtZ2FtZWxvb3AtZXhjZXB0aW9uLWNzMDI0NiDigJQgVGlwTGFkZGVy",
    "IGNvbXBhbmlvbiAoR2FtZUxvb3AgQ1MwMjQ2KTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNo",
    "ZWQuCiAgICAvLy8gdGlwOiBmaXgtY2h1cmNoLWJhY2tkcm9wLXNlYXRzIOKAlCBUaXBMYWRkZXIg",
    "UGFwZXJEb2xsU2VhdFZpZXcgaG9zdCBGb3JjZU92ZXJ3cml0ZTsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtdGlwZXNjYXBlLXN5bmMtcGFpciDigJQgU3lu",
    "YytUaXBFc2NhcGUgcGFpciBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVk",
    "LgogICAgLy8vIHRpcDogZml4LXRpcGVzY2FwZS1jaGFyZGJwYXRoLWNzMDEyOCDigJQgVGlwRXNj",
    "YXBlIENTMDEyOCBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAg",
    "Ly8vIHRpcDogZml4LW1lbnVsZXNzLWNzMTUyNSDigJQgTWVudUxlc3MgQ1MxNTI1IGNvbXBhbmlv",
    "bjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtY2h1cmNo",
    "LW1pc3Npbmctc2NyaXB0cyDigJQgZW1wdHkgc3R1YiBwcmV2aW91c2x5IOKGkiAicmVmZXJlbmNl",
    "ZCBzY3JpcHQgKFVua25vd24pIG9uIHRoaXMgQmVoYXZpb3VyIGlzIG1pc3NpbmchIi4KICAgIC8v",
    "LyBIb3Zlci9zZWxlY3QgPSB0aGluIGdvbGQgb3V0bGluZSBmcmFtZSAobm90IGFuIG9wYXF1ZSBm",
    "aWxsKSBzbyB0aGUgYXZhdGFyIHN0YXlzIHZpc2libGUuCiAgICAvLy8gPC9zdW1tYXJ5PgogICAg",
    "W0Rpc2FsbG93TXVsdGlwbGVDb21wb25lbnRdCiAgICBwdWJsaWMgcGFydGlhbCBjbGFzcyBQZXdT",
    "ZWF0SG92ZXJIaWdobGlnaHQgOiBNb25vQmVoYXZpb3VyLCBJUG9pbnRlckVudGVySGFuZGxlciwg",
    "SVBvaW50ZXJFeGl0SGFuZGxlciwgSVBvaW50ZXJDbGlja0hhbmRsZXIKICAgIHsKICAgICAgICBj",
    "b25zdCBzdHJpbmcgUmltTmFtZSA9ICJQZXdIb3ZlclJpbSI7CiAgICAgICAgY29uc3Qgc3RyaW5n",
    "IFJpdmFscnlDb3Zlck5hbWUgPSAiUml2YWxyeUNvdmVyIjsKICAgICAgICBjb25zdCBpbnQgT3V0",
    "bGluZVRleFNpemUgPSAzMjsKICAgICAgICBjb25zdCBpbnQgT3V0bGluZVRoaWNrbmVzcyA9IDM7",
    "CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IFZlY3RvcjMgSG92ZXJTY2FsZSA9IG5ldyBWZWN0b3Iz",
    "KDEuMDZmLCAxLjA2ZiwgMWYpOwogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBSaW1JZGxl",
    "ID0gbmV3IENvbG9yKDFmLCAwLjkyZiwgMC40MGYsIDBmKTsKICAgICAgICBzdGF0aWMgcmVhZG9u",
    "bHkgQ29sb3IgUmltSG92ZXIgPSBuZXcgQ29sb3IoMWYsIDAuOTJmLCAwLjM1ZiwgMWYpOwogICAg",
    "ICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBSaW1TZWxlY3RlZCA9IG5ldyBDb2xvcigxZiwgMC44",
    "MmYsIDAuMjBmLCAxZik7CiAgICAgICAgLy8gdGlwOiBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQg",
    "cHVycGxlIGFscGhhIG91dGxpbmUgdGhhdCBmb2xsb3dzIHRoZSBib2R5IHNwcml0ZS4KICAgICAg",
    "ICAvLyB0aXA6IGNodXJjaC1hbGxpYW5jZXMtZGljZSDigJQgc2FtZSBwdXJwbGUgcml2YWxyeSAv",
    "IG9yYW5nZSBmcmllbmQgcmltcywgcXVpZXRlciBhbHBoYS4KICAgICAgICBzdGF0aWMgcmVhZG9u",
    "bHkgQ29sb3IgUml2YWxyeUNvdmVyQ29sb3IgPSBuZXcgQ29sb3IoMC41NWYsIDAuMTZmLCAwLjc4",
    "ZiwgMC40OGYpOwogICAgICAgIC8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIG9yYW5n",
    "ZSBhbHBoYSBvdXRsaW5lIHRoYXQgZm9sbG93cyB0aGUgYm9keSBzcHJpdGUuCiAgICAgICAgLy8g",
    "dGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxpZ2h0IOKAlCBjbGVhbmVyIGFtYmVyLW9yYW5nZSBmcmll",
    "bmQgcmltOyBsZXNzIG5lb24gdGhhbiB0aGUgcHJpb3IgbWFyay4KICAgICAgICBzdGF0aWMgcmVh",
    "ZG9ubHkgQ29sb3IgRnJpZW5kQ292ZXJDb2xvciA9IG5ldyBDb2xvcigwLjc4ZiwgMC41MmYsIDAu",
    "MjhmLCAwLjQwZik7CiAgICAgICAgY29uc3Qgc3RyaW5nIEZyaWVuZENvdmVyTmFtZSA9ICJGcmll",
    "bmRDb3ZlciI7CiAgICAgICAgY29uc3Qgc3RyaW5nIFNwcml0ZUxpbmtPdXRsaW5lTmFtZSA9ICJT",
    "cHJpdGVMaW5rT3V0bGluZSI7CiAgICAgICAgY29uc3QgaW50IEFscGhhT3V0bGluZVJhZGl1cyA9",
    "IDE7CiAgICAgICAgY29uc3QgZmxvYXQgQWxwaGFPcGFxdWUgPSAwLjEyZjsKCiAgICAgICAgc3Rh",
    "dGljIFNwcml0ZSBzX291dGxpbmVTcHJpdGU7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IERpY3Rp",
    "b25hcnk8c3RyaW5nLCBTcHJpdGU+IHNfYWxwaGFPdXRsaW5lcyA9IG5ldyBEaWN0aW9uYXJ5PHN0",
    "cmluZywgU3ByaXRlPigpOwoKICAgICAgICBJbWFnZSByaW07CiAgICAgICAgSW1hZ2Ugcml2YWxy",
    "eUNvdmVyOwogICAgICAgIEltYWdlIGZyaWVuZENvdmVyOwogICAgICAgIGludCBsYXN0TGlua1Nv",
    "dXJjZUhhc2g7CiAgICAgICAgVmVjdG9yMyBiYXNlU2NhbGUgPSBWZWN0b3IzLm9uZTsKICAgICAg",
    "ICBib29sIGhvdmVyaW5nOwogICAgICAgIGJvb2wgbWVudUxvY2tlZDsKICAgICAgICBib29sIGtl",
    "eWJvYXJkRm9jdXNlZDsKICAgICAgICBib29sIG9jY3VwaWVkID0gdHJ1ZTsKICAgICAgICBib29s",
    "IHJpdmFscnlDb3ZlcmVkOwogICAgICAgIGJvb2wgZnJpZW5kQ292ZXJlZDsKICAgICAgICBSZWNy",
    "dWl0SW5zdGFuY2UgYm91bmRSZWNydWl0OwogICAgICAgIEFjdGlvbiBvbkhvdmVySW5mbzsKICAg",
    "ICAgICBBY3Rpb24gb25SaWdodENsaWNrOwoKICAgICAgICBwdWJsaWMgc3RhdGljIFBld1NlYXRI",
    "b3ZlckhpZ2hsaWdodCBFbnN1cmUoCiAgICAgICAgICAgIEdhbWVPYmplY3QgZ28sCiAgICAgICAg",
    "ICAgIGJvb2wgaXNPY2N1cGllZCwKICAgICAgICAgICAgQWN0aW9uIG9uSG92ZXJJbmZvID0gbnVs",
    "bCwKICAgICAgICAgICAgQWN0aW9uIG9uUmlnaHRDbGljayA9IG51bGwpCiAgICAgICAgewogICAg",
    "ICAgICAgICBpZiAoZ28gPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIHZhciBoID0g",
    "Z28uR2V0Q29tcG9uZW50PFBld1NlYXRIb3ZlckhpZ2hsaWdodD4oKTsKICAgICAgICAgICAgaWYg",
    "KGggPT0gbnVsbCkgaCA9IGdvLkFkZENvbXBvbmVudDxQZXdTZWF0SG92ZXJIaWdobGlnaHQ+KCk7",
    "CiAgICAgICAgICAgIGguQ29uZmlndXJlKGlzT2NjdXBpZWQsIG9uSG92ZXJJbmZvLCBvblJpZ2h0",
    "Q2xpY2spOwogICAgICAgICAgICByZXR1cm4gaDsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2",
    "b2lkIENvbmZpZ3VyZShib29sIGlzT2NjdXBpZWQsIEFjdGlvbiBvbkhvdmVySW5mbyA9IG51bGws",
    "IEFjdGlvbiBvblJpZ2h0Q2xpY2sgPSBudWxsKQogICAgICAgIHsKICAgICAgICAgICAgb2NjdXBp",
    "ZWQgPSBpc09jY3VwaWVkOwogICAgICAgICAgICB0aGlzLm9uSG92ZXJJbmZvID0gb25Ib3Zlcklu",
    "Zm87CiAgICAgICAgICAgIHRoaXMub25SaWdodENsaWNrID0gb25SaWdodENsaWNrOwogICAgICAg",
    "ICAgICBpZiAoIWhvdmVyaW5nICYmICFtZW51TG9ja2VkICYmICFrZXlib2FyZEZvY3VzZWQpIGJh",
    "c2VTY2FsZSA9IHRyYW5zZm9ybS5sb2NhbFNjYWxlOwogICAgICAgICAgICBFbnN1cmVSaW0oKTsK",
    "ICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCkKICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgaG92ZXJpbmcgPSBmYWxzZTsKICAgICAgICAgICAg",
    "ICAgIG1lbnVMb2NrZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGtleWJvYXJkRm9jdXNlZCA9",
    "IGZhbHNlOwogICAgICAgICAgICAgICAgcml2YWxyeUNvdmVyZWQgPSBmYWxzZTsKICAgICAgICAg",
    "ICAgICAgIGZyaWVuZENvdmVyZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGJvdW5kUmVjcnVp",
    "dCA9IG51bGw7CiAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IGJhc2VTY2Fs",
    "ZTsKICAgICAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7CiAgICAgICAgICAgICAgICBB",
    "cHBseUZyaWVuZENvdmVyKCk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIC8vLyA8",
    "c3VtbWFyeT50aXA6IHJpdmFscnktaGlnaGxpZ2h0IOKAlCBjaHVyY2gvd2FyYmFuZCB2aWV3cyBy",
    "ZW1lbWJlciB3aG8gdGhpcyBjaHJvbWUgYmVsb25ncyB0by48L3N1bW1hcnk+CiAgICAgICAgcHVi",
    "bGljIHZvaWQgQmluZFJlY3J1aXQoUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQpCiAgICAgICAgewog",
    "ICAgICAgICAgICBib3VuZFJlY3J1aXQgPSByZWNydWl0OwogICAgICAgICAgICBSZWZyZXNoTGlu",
    "a0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIFJlY3J1aXRJbnN0YW5jZSBC",
    "b3VuZFJlY3J1aXQgPT4gYm91bmRSZWNydWl0OwoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAg",
    "ICAgLy8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIHB1cnBsZSBhbHBoYSBvdXRsaW5l",
    "IHRoYXQgaHVncyB0aGUgYm9keSBzcHJpdGUgd2hpbGUKICAgICAgICAvLy8gdGhpcyB1bml0IGlz",
    "IGEgbGl2ZSByaXZhbCBvZiB0aGUgc2VsZWN0ZWQgY2h1cmNoIG9yIHdhcmJhbmQgdW5pdC4gTm8g",
    "cGV3LXJlY3RhbmdsZSBib3guCiAgICAgICAgLy8vIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3Vj",
    "aGVkLgogICAgICAgIC8vLyA8L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0Uml2YWxy",
    "eUNvdmVyKGJvb2wgY292ZXJlZCkKICAgICAgICB7CiAgICAgICAgICAgIHJpdmFscnlDb3ZlcmVk",
    "ID0gY292ZXJlZCAmJiBvY2N1cGllZDsKICAgICAgICAgICAgaWYgKHJpdmFscnlDb3ZlcmVkKSBm",
    "cmllbmRDb3ZlcmVkID0gZmFsc2U7CiAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7CiAg",
    "ICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBi",
    "b29sIElzUml2YWxyeUNvdmVyZWQgPT4gcml2YWxyeUNvdmVyZWQ7CgogICAgICAgIC8vLyA8c3Vt",
    "bWFyeT4KICAgICAgICAvLy8gdGlwOiBuZWdvdGlhdGUtYnJpYmUgLyBzcHJpdGUtaHVnLWhpZ2hs",
    "aWdodCDigJQgb3JhbmdlIGFscGhhIG91dGxpbmUgdGhhdCBodWdzIHRoZSBib2R5IHNwcml0ZS4K",
    "ICAgICAgICAvLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxpZ2h0IOKAlCBxdWlldGVyIGNsZWFu",
    "ZXIgb3JhbmdlIHJpbSBhcm91bmQgdGhlIHNwcml0ZSwgbm90IGEgZmlsbGVkIGJveC4KICAgICAg",
    "ICAvLy8gUml2YWwgcHVycGxlIHdpbnMgaWYgYm90aCB3b3VsZCBhcHBseS4gTm8gcGV3LXJlY3Rh",
    "bmdsZSBib3guCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBTZXRG",
    "cmllbmRDb3Zlcihib29sIGNvdmVyZWQpCiAgICAgICAgewogICAgICAgICAgICBmcmllbmRDb3Zl",
    "cmVkID0gY292ZXJlZCAmJiBvY2N1cGllZCAmJiAhcml2YWxyeUNvdmVyZWQ7CiAgICAgICAgICAg",
    "IEFwcGx5RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBib29sIElzRnJp",
    "ZW5kQ292ZXJlZCA9PiBmcmllbmRDb3ZlcmVkOwoKICAgICAgICAvLy8gPHN1bW1hcnk+UmVidWls",
    "ZCByaXZhbHJ5L2ZyaWVuZCBhcnQgYWZ0ZXIgdGhlIGJvZHkgb3IgZmFjZSBzcHJpdGUgY2hhbmdl",
    "cy48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgUmVmcmVzaExpbmtIaWdobGlnaHQoKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgbGFzdExpbmtTb3VyY2VIYXNoID0gMDsKICAgICAgICAgICAg",
    "QXBwbHlSaXZhbHJ5Q292ZXIoKTsKICAgICAgICAgICAgQXBwbHlGcmllbmRDb3ZlcigpOwogICAg",
    "ICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PktlZXAgcGV3L2F2YXRhciBoaWdobGlnaHQgd2hp",
    "bGUgdGhlIExNQiB1bml0IHN0YXRzIG1lbnUgaXMgb3Blbi48L3N1bW1hcnk+CiAgICAgICAgcHVi",
    "bGljIHZvaWQgU2V0TWVudUxvY2tlZChib29sIGxvY2tlZCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IG1lbnVMb2NrZWQgPSBsb2NrZWQgJiYgb2NjdXBpZWQ7CiAgICAgICAgICAgIEFwcGx5VmlzdWFs",
    "KCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgYm9vbCBJc01lbnVMb2NrZWQgPT4gbWVudUxv",
    "Y2tlZDsKCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyB0aXA6IGtleWJvYXJkLXNl",
    "bGVjdG9yIOKAlCBXQVNEL2Fycm93cyBtb3ZlIHBldyBmb2N1cyAobW91c2UgaG92ZXIgc3RpbGwg",
    "d29ya3MpLgogICAgICAgIC8vLyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgICAg",
    "ICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFNldEtleWJvYXJkRm9jdXNlZChi",
    "b29sIGZvY3VzZWQpCiAgICAgICAgewogICAgICAgICAgICBrZXlib2FyZEZvY3VzZWQgPSBmb2N1",
    "c2VkICYmIG9jY3VwaWVkOwogICAgICAgICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAg",
    "ICAgICAgcHVibGljIGJvb2wgSXNLZXlib2FyZEZvY3VzZWQgPT4ga2V5Ym9hcmRGb2N1c2VkOwoK",
    "ICAgICAgICBwdWJsaWMgYm9vbCBJc0hvdmVyaW5nID0+IGhvdmVyaW5nOwoKICAgICAgICBib29s",
    "IENhblJlb3JkZXJTZWF0U2libGluZ3MoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFpc0Fj",
    "dGl2ZUFuZEVuYWJsZWQpIHJldHVybiBmYWxzZTsKICAgICAgICAgICAgaWYgKCFnYW1lT2JqZWN0",
    "LmFjdGl2ZUluSGllcmFyY2h5KSByZXR1cm4gZmFsc2U7CiAgICAgICAgICAgIFRyYW5zZm9ybSBw",
    "ID0gdHJhbnNmb3JtLnBhcmVudDsKICAgICAgICAgICAgaWYgKHAgIT0gbnVsbCAmJiAhcC5nYW1l",
    "T2JqZWN0LmFjdGl2ZUluSGllcmFyY2h5KSByZXR1cm4gZmFsc2U7CiAgICAgICAgICAgIHJldHVy",
    "biB0cnVlOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBFbnN1cmVSaW0oKQogICAgICAgIHsKICAg",
    "ICAgICAgICAgaWYgKHJpbSA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2",
    "YXIgZXhpc3RpbmcgPSB0cmFuc2Zvcm0uRmluZChSaW1OYW1lKTsKICAgICAgICAgICAgICAgIGlm",
    "IChleGlzdGluZyAhPSBudWxsKQogICAgICAgICAgICAgICAgICAgIHJpbSA9IGV4aXN0aW5nLkdl",
    "dENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQogICAgICAgICAgICBpZiAocmltID09",
    "IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBnbyA9IG5ldyBHYW1lT2Jq",
    "ZWN0KFJpbU5hbWUsIHR5cGVvZihSZWN0VHJhbnNmb3JtKSwgdHlwZW9mKEltYWdlKSk7CiAgICAg",
    "ICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0UGFyZW50KHRyYW5zZm9ybSwgZmFsc2UpOwogICAg",
    "ICAgICAgICAgICAgLy8gQmVoaW5kIGJvZHkgYXJ0OiBib3JkZXIgc2l0cyBpbiB0aGUgNnB4IGhh",
    "bG8gb3V0c2lkZSB0aGUgc3ByaXRlIHJlY3QuCiAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0u",
    "U2V0QXNGaXJzdFNpYmxpbmcoKTsKICAgICAgICAgICAgICAgIHZhciBydCA9IGdvLkdldENvbXBv",
    "bmVudDxSZWN0VHJhbnNmb3JtPigpOwogICAgICAgICAgICAgICAgcnQuYW5jaG9yTWluID0gVmVj",
    "dG9yMi56ZXJvOwogICAgICAgICAgICAgICAgcnQuYW5jaG9yTWF4ID0gVmVjdG9yMi5vbmU7CiAg",
    "ICAgICAgICAgICAgICBydC5vZmZzZXRNaW4gPSBuZXcgVmVjdG9yMigtNmYsIC02Zik7CiAgICAg",
    "ICAgICAgICAgICBydC5vZmZzZXRNYXggPSBuZXcgVmVjdG9yMig2ZiwgNmYpOwogICAgICAgICAg",
    "ICAgICAgcmltID0gZ28uR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICB9CgogICAg",
    "ICAgICAgICAvLyBVcGdyYWRlIGxlZ2FjeSBzb2xpZC1maWxsIHJpbXMg4oaSIHNsaWNlZCBvdXRs",
    "aW5lICh0cmFuc3BhcmVudCBjZW50ZXIpLgogICAgICAgICAgICBBcHBseU91dGxpbmVTdHlsZShy",
    "aW0pOwogICAgICAgICAgICByaW0uZW5hYmxlZCA9IG9jY3VwaWVkOwogICAgICAgICAgICByaW0u",
    "cmF5Y2FzdFRhcmdldCA9IGZhbHNlOwogICAgICAgICAgICBpZiAocmltLmNvbG9yLmEgPiAwLjAx",
    "ZiAmJiAhaG92ZXJpbmcgJiYgIW1lbnVMb2NrZWQgJiYgIWtleWJvYXJkRm9jdXNlZCkKICAgICAg",
    "ICAgICAgICAgIHJpbS5jb2xvciA9IFJpbUlkbGU7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMg",
    "dm9pZCBBcHBseU91dGxpbmVTdHlsZShJbWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAoaW1nID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgaW1nLnNwcml0ZSA9IEdldE91dGxp",
    "bmVTcHJpdGUoKTsKICAgICAgICAgICAgaW1nLnR5cGUgPSBJbWFnZS5UeXBlLlNsaWNlZDsKICAg",
    "ICAgICAgICAgaW1nLnByZXNlcnZlQXNwZWN0ID0gZmFsc2U7CiAgICAgICAgICAgIGltZy5maWxs",
    "Q2VudGVyID0gZmFsc2U7IC8vIGJlbHQtYW5kLXN1c3BlbmRlcnM6IG5ldmVyIHBhaW50IG9wYXF1",
    "ZSBjZW50ZXIKICAgICAgICAgICAgaW1nLnBpeGVsc1BlclVuaXRNdWx0aXBsaWVyID0gMWY7CiAg",
    "ICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+UnVudGltZSA5LXNsaWNlIHdoaXRlIGJvcmRl",
    "cjsgdGludGVkIHZpYSBJbWFnZS5jb2xvci4gQ2VudGVyIHN0YXlzIGNsZWFyLjwvc3VtbWFyeT4K",
    "ICAgICAgICBzdGF0aWMgU3ByaXRlIEdldE91dGxpbmVTcHJpdGUoKQogICAgICAgIHsKICAgICAg",
    "ICAgICAgaWYgKHNfb3V0bGluZVNwcml0ZSAhPSBudWxsKSByZXR1cm4gc19vdXRsaW5lU3ByaXRl",
    "OwoKICAgICAgICAgICAgdmFyIHRleCA9IG5ldyBUZXh0dXJlMkQoT3V0bGluZVRleFNpemUsIE91",
    "dGxpbmVUZXhTaXplLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgIHsK",
    "ICAgICAgICAgICAgICAgIG5hbWUgPSAiUGV3SG92ZXJPdXRsaW5lVGV4IiwKICAgICAgICAgICAg",
    "ICAgIGZpbHRlck1vZGUgPSBGaWx0ZXJNb2RlLkJpbGluZWFyLAogICAgICAgICAgICAgICAgd3Jh",
    "cE1vZGUgPSBUZXh0dXJlV3JhcE1vZGUuQ2xhbXAsCiAgICAgICAgICAgICAgICBoaWRlRmxhZ3Mg",
    "PSBIaWRlRmxhZ3MuSGlkZUFuZERvbnRTYXZlCiAgICAgICAgICAgIH07CgogICAgICAgICAgICB2",
    "YXIgY2xlYXIgPSBuZXcgQ29sb3IoMWYsIDFmLCAxZiwgMGYpOwogICAgICAgICAgICB2YXIgc29s",
    "aWQgPSBDb2xvci53aGl0ZTsKICAgICAgICAgICAgaW50IHQgPSBPdXRsaW5lVGhpY2tuZXNzOwog",
    "ICAgICAgICAgICBmb3IgKGludCB5ID0gMDsgeSA8IE91dGxpbmVUZXhTaXplOyB5KyspCiAgICAg",
    "ICAgICAgIHsKICAgICAgICAgICAgICAgIGZvciAoaW50IHggPSAwOyB4IDwgT3V0bGluZVRleFNp",
    "emU7IHgrKykKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBib29sIGVkZ2Ug",
    "PSB4IDwgdCB8fCB5IDwgdCB8fCB4ID49IE91dGxpbmVUZXhTaXplIC0gdCB8fCB5ID49IE91dGxp",
    "bmVUZXhTaXplIC0gdDsKICAgICAgICAgICAgICAgICAgICB0ZXguU2V0UGl4ZWwoeCwgeSwgZWRn",
    "ZSA/IHNvbGlkIDogY2xlYXIpOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgIHRleC5BcHBseShmYWxzZSwgZmFsc2UpOyAvLyBrZWVwIHJlYWRhYmxlIGZvciBTcHJp",
    "dGUuQ3JlYXRlCgogICAgICAgICAgICAvLyBib3JkZXIgPSBML0IvUi9UIGluIHBpeGVscyBmb3Ig",
    "SW1hZ2UuVHlwZS5TbGljZWQKICAgICAgICAgICAgc19vdXRsaW5lU3ByaXRlID0gU3ByaXRlLkNy",
    "ZWF0ZSgKICAgICAgICAgICAgICAgIHRleCwKICAgICAgICAgICAgICAgIG5ldyBSZWN0KDBmLCAw",
    "ZiwgT3V0bGluZVRleFNpemUsIE91dGxpbmVUZXhTaXplKSwKICAgICAgICAgICAgICAgIG5ldyBW",
    "ZWN0b3IyKDAuNWYsIDAuNWYpLAogICAgICAgICAgICAgICAgMTAwZiwKICAgICAgICAgICAgICAg",
    "IDAsCiAgICAgICAgICAgICAgICBTcHJpdGVNZXNoVHlwZS5GdWxsUmVjdCwKICAgICAgICAgICAg",
    "ICAgIG5ldyBWZWN0b3I0KHQsIHQsIHQsIHQpKTsKICAgICAgICAgICAgc19vdXRsaW5lU3ByaXRl",
    "Lm5hbWUgPSAiUGV3SG92ZXJPdXRsaW5lIjsKICAgICAgICAgICAgcmV0dXJuIHNfb3V0bGluZVNw",
    "cml0ZTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIE9uUG9pbnRlckVudGVyKFBvaW50",
    "ZXJFdmVudERhdGEgZXZlbnREYXRhKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFvY2N1cGll",
    "ZCkgcmV0dXJuOwogICAgICAgICAgICBob3ZlcmluZyA9IHRydWU7CiAgICAgICAgICAgIEFwcGx5",
    "VmlzdWFsKCk7CiAgICAgICAgICAgIC8vIEJvdHRvbSBkaWFsb2d1ZSBvbmx5IOKAlCBuZXZlciBv",
    "cGVucyBzZWxlY3Rpb24gbWVudSAvIG5ldmVyIGxvY2tzIGhpcmUgc2VsZWN0LgogICAgICAgICAg",
    "ICBvbkhvdmVySW5mbz8uSW52b2tlKCk7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBP",
    "blBvaW50ZXJFeGl0KFBvaW50ZXJFdmVudERhdGEgZXZlbnREYXRhKQogICAgICAgIHsKICAgICAg",
    "ICAgICAgaG92ZXJpbmcgPSBmYWxzZTsKICAgICAgICAgICAgLy8gTWVudSBsb2NrIGtlZXBzIHJp",
    "bS9zY2FsZSB3aGlsZSBzdGF0cyBwYW5lbCBpcyBvcGVuIChMTUIgc2VsZWN0KS4KICAgICAgICAg",
    "ICAgQXBwbHlWaXN1YWwoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIE9uUG9pbnRl",
    "ckNsaWNrKFBvaW50ZXJFdmVudERhdGEgZXZlbnREYXRhKQogICAgICAgIHsKICAgICAgICAgICAg",
    "aWYgKCFvY2N1cGllZCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoZXZlbnREYXRhICE9IG51bGwg",
    "JiYgZXZlbnREYXRhLmJ1dHRvbiA9PSBQb2ludGVyRXZlbnREYXRhLklucHV0QnV0dG9uLlJpZ2h0",
    "KQogICAgICAgICAgICAgICAgb25SaWdodENsaWNrPy5JbnZva2UoKTsKICAgICAgICB9CgogICAg",
    "ICAgIHZvaWQgT25EaXNhYmxlKCkKICAgICAgICB7CiAgICAgICAgICAgIGhvdmVyaW5nID0gZmFs",
    "c2U7CiAgICAgICAgICAgIC8vIEtlZXAgbWVudUxvY2tlZCBzbyByZS1lbmFibGUgYWZ0ZXIgYnJp",
    "ZWYgZGlzYWJsZSBzdGlsbCBzaG93cyBzZWxlY3Rpb24uCiAgICAgICAgICAgIC8vIFNraXAgQXBw",
    "bHlWaXN1YWwgc2libGluZyBjaGFuZ2VzIOKAlCBSaXZhbHJ5Q292ZXIgLyBQZXdIb3ZlclJpbSBT",
    "ZXRBc0xhc3RTaWJsaW5nCiAgICAgICAgICAgIC8vIHRocm93cyB3aGlsZSB0aGUgc2VhdCAob3Ig",
    "cGFyZW50KSBpcyBkZWFjdGl2YXRpbmcgb24gcXVpdC4KICAgICAgICAgICAgaWYgKCFDYW5SZW9y",
    "ZGVyU2VhdFNpYmxpbmdzKCkpCiAgICAgICAgICAgICAgICByZXR1cm47CiAgICAgICAgICAgIEFw",
    "cGx5VmlzdWFsKCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIEFwcGx5VmlzdWFsKCkKICAgICAg",
    "ICB7CiAgICAgICAgICAgIEVuc3VyZVJpbSgpOwogICAgICAgICAgICBib29sIGxpdCA9IG9jY3Vw",
    "aWVkICYmIChob3ZlcmluZyB8fCBtZW51TG9ja2VkIHx8IGtleWJvYXJkRm9jdXNlZCk7CiAgICAg",
    "ICAgICAgIGlmIChyaW0gIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmlt",
    "LmVuYWJsZWQgPSBvY2N1cGllZDsKICAgICAgICAgICAgICAgIGlmICghbGl0KSByaW0uY29sb3Ig",
    "PSBSaW1JZGxlOwogICAgICAgICAgICAgICAgZWxzZSByaW0uY29sb3IgPSBtZW51TG9ja2VkID8g",
    "UmltU2VsZWN0ZWQgOiBSaW1Ib3ZlcjsKICAgICAgICAgICAgICAgIGlmIChib3VuZFJlY3J1aXQg",
    "IT0gbnVsbCAmJiBEcmFmdENhcFJld2FyZHMuSXNCb3VudHlTZWF0KGJvdW5kUmVjcnVpdCkpCiAg",
    "ICAgICAgICAgICAgICAgICAgcmltLmNvbG9yID0gbmV3IENvbG9yKDFmLCAwLjgyZiwgMC4xOGYs",
    "IDAuOTVmKTsKICAgICAgICAgICAgfQogICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9",
    "IGxpdCA/IEhvdmVyU2NhbGUgOiBiYXNlU2NhbGU7CiAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNv",
    "dmVyKCk7CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAg",
    "IHZvaWQgSGlkZUxlZ2FjeVNlYXRCb3hlcygpCiAgICAgICAgewogICAgICAgICAgICBIaWRlTmFt",
    "ZWRDb3ZlcihSaXZhbHJ5Q292ZXJOYW1lLCByZWYgcml2YWxyeUNvdmVyKTsKICAgICAgICAgICAg",
    "SGlkZU5hbWVkQ292ZXIoRnJpZW5kQ292ZXJOYW1lLCByZWYgZnJpZW5kQ292ZXIpOwogICAgICAg",
    "IH0KCiAgICAgICAgdm9pZCBIaWRlTmFtZWRDb3ZlcihzdHJpbmcgY2hpbGROYW1lLCByZWYgSW1h",
    "Z2UgY292ZXIpCiAgICAgICAgewogICAgICAgICAgICBpZiAoY292ZXIgPT0gbnVsbCkKICAgICAg",
    "ICAgICAgewogICAgICAgICAgICAgICAgdmFyIGV4aXN0aW5nID0gdHJhbnNmb3JtLkZpbmQoY2hp",
    "bGROYW1lKTsKICAgICAgICAgICAgICAgIGlmIChleGlzdGluZyAhPSBudWxsKSBjb3ZlciA9IGV4",
    "aXN0aW5nLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgfQogICAgICAgICAgICBp",
    "ZiAoY292ZXIgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBjb3Zlci5lbmFibGVkID0gZmFs",
    "c2U7CiAgICAgICAgICAgIGNvdmVyLmdhbWVPYmplY3QuU2V0QWN0aXZlKGZhbHNlKTsKICAgICAg",
    "ICB9CgogICAgICAgIHZvaWQgQXBwbHlSaXZhbHJ5Q292ZXIoKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgSGlkZUxlZ2FjeVNlYXRCb3hlcygpOwogICAgICAgICAgICBBcHBseVNwcml0ZUh1Z0hpZ2hs",
    "aWdodCgpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBBcHBseUZyaWVuZENvdmVyKCkKICAgICAg",
    "ICB7CiAgICAgICAgICAgIEhpZGVMZWdhY3lTZWF0Qm94ZXMoKTsKICAgICAgICAgICAgQXBwbHlT",
    "cHJpdGVIdWdIaWdobGlnaHQoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgTGF0ZVVwZGF0ZSgp",
    "CiAgICAgICAgewogICAgICAgICAgICBpZiAoIW9jY3VwaWVkIHx8ICghcml2YWxyeUNvdmVyZWQg",
    "JiYgIWZyaWVuZENvdmVyZWQpKSByZXR1cm47CiAgICAgICAgICAgIGludCBoYXNoID0gQ29tcHV0",
    "ZUxpbmtTb3VyY2VIYXNoKCk7CiAgICAgICAgICAgIGlmIChoYXNoICE9IGxhc3RMaW5rU291cmNl",
    "SGFzaCkKICAgICAgICAgICAgICAgIEFwcGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCk7CiAgICAgICAg",
    "fQoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIHRpcDogc3ByaXRlLWh1Zy1oaWdo",
    "bGlnaHQg4oCUIHBhaW50IHB1cnBsZS9vcmFuZ2UgZnJvbSBib2R5IChhbmQgdmlzaWJsZSBsYXll",
    "cikgYWxwaGEuCiAgICAgICAgLy8vIE1pc3Npbmcgc3ByaXRlIGZhbGxzIGJhY2sgdG8gYSB0aWdo",
    "dCBvdXRsaW5lIG9mIHRoZSBkcmF3biBib2R5IHJlY3QuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4K",
    "ICAgICAgICB2b2lkIEFwcGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCkKICAgICAgICB7CiAgICAgICAg",
    "ICAgIEhpZGVMZWdhY3lTZWF0Qm94ZXMoKTsKICAgICAgICAgICAgYm9vbCBzaG93Uml2YWwgPSBv",
    "Y2N1cGllZCAmJiByaXZhbHJ5Q292ZXJlZDsKICAgICAgICAgICAgYm9vbCBzaG93RnJpZW5kID0g",
    "b2NjdXBpZWQgJiYgZnJpZW5kQ292ZXJlZCAmJiAhcml2YWxyeUNvdmVyZWQ7CiAgICAgICAgICAg",
    "IENvbG9yIGNvbG9yID0gc2hvd1JpdmFsID8gUml2YWxyeUNvdmVyQ29sb3IgOiBGcmllbmRDb3Zl",
    "ckNvbG9yOwogICAgICAgICAgICB2YXIgc291cmNlcyA9IENvbGxlY3RWaXNpYmxlQm9keUltYWdl",
    "cygpOwogICAgICAgICAgICB2YXIgdXNlZCA9IG5ldyBIYXNoU2V0PEltYWdlPigpOwoKICAgICAg",
    "ICAgICAgaWYgKHNob3dSaXZhbCB8fCBzaG93RnJpZW5kKQogICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IHNvdXJjZXMuQ291bnQ7IGkrKykKICAgICAgICAg",
    "ICAgICAgIHsKICAgICAgICAgICAgICAgICAgICBJbWFnZSBzcmMgPSBzb3VyY2VzW2ldOwogICAg",
    "ICAgICAgICAgICAgICAgIGlmIChzcmMgPT0gbnVsbCkgY29udGludWU7CiAgICAgICAgICAgICAg",
    "ICAgICAgSW1hZ2Ugb3V0bGluZSA9IEVuc3VyZVNwcml0ZUxpbmtPdXRsaW5lKHNyYyk7CiAgICAg",
    "ICAgICAgICAgICAgICAgaWYgKG91dGxpbmUgPT0gbnVsbCkgY29udGludWU7CiAgICAgICAgICAg",
    "ICAgICAgICAgdXNlZC5BZGQob3V0bGluZSk7CiAgICAgICAgICAgICAgICAgICAgUGFpbnRTcHJp",
    "dGVIdWcoc3JjLCBvdXRsaW5lLCBjb2xvcik7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAg",
    "IH0KCiAgICAgICAgICAgIEhpZGVVbnVzZWRTcHJpdGVMaW5rT3V0bGluZXModXNlZCk7CiAgICAg",
    "ICAgICAgIGxhc3RMaW5rU291cmNlSGFzaCA9IENvbXB1dGVMaW5rU291cmNlSGFzaCgpOwogICAg",
    "ICAgICAgICBpZiAoQ2FuUmVvcmRlclNlYXRTaWJsaW5ncygpKQogICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICB2YXIgcmltVGYgPSB0cmFuc2Zvcm0uRmluZChSaW1OYW1lKTsKICAgICAgICAg",
    "ICAgICAgIGlmIChyaW1UZiAhPSBudWxsKSByaW1UZi5TZXRBc0xhc3RTaWJsaW5nKCk7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICB9CgogICAgICAgIExpc3Q8SW1hZ2U+IENvbGxlY3RWaXNpYmxlQm9k",
    "eUltYWdlcygpCiAgICAgICAgewogICAgICAgICAgICB2YXIgbGlzdCA9IG5ldyBMaXN0PEltYWdl",
    "Pig0KTsKICAgICAgICAgICAgdmFyIHNlYXQgPSBHZXRDb21wb25lbnQ8UGFwZXJEb2xsU2VhdFZp",
    "ZXc+KCk7CiAgICAgICAgICAgIGlmIChzZWF0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5ib2R5TGF5ZXIpOwogICAg",
    "ICAgICAgICAgICAgQWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0Lm91dGZpdExheWVyKTsK",
    "ICAgICAgICAgICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5oZWFkTGF5ZXIp",
    "OwogICAgICAgICAgICAgICAgQWRkVmlzaWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0LnByb3BMYXll",
    "cik7CiAgICAgICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQubW9vZExh",
    "eWVyKTsKICAgICAgICAgICAgICAgIC8vIE1pc3Npbmcgc3ByaXRlIHN0aWxsIGh1Z3MgdGhlIGJv",
    "ZHkgbGF5ZXIgcmVjdCwgbmV2ZXIgdGhlIHBldyByb290LgogICAgICAgICAgICAgICAgaWYgKGxp",
    "c3QuQ291bnQgPT0gMCAmJiBzZWF0LmJvZHlMYXllciAhPSBudWxsICYmICFJc0xpbmtDaHJvbWVJ",
    "bWFnZShzZWF0LmJvZHlMYXllcikpCiAgICAgICAgICAgICAgICAgICAgbGlzdC5BZGQoc2VhdC5i",
    "b2R5TGF5ZXIpOwogICAgICAgICAgICAgICAgcmV0dXJuIGxpc3Q7CiAgICAgICAgICAgIH0KCiAg",
    "ICAgICAgICAgIEFkZFZpc2libGVCb2R5SW1hZ2UobGlzdCwgR2V0Q29tcG9uZW50PEltYWdlPigp",
    "KTsKICAgICAgICAgICAgdmFyIGNoaWxkcmVuID0gR2V0Q29tcG9uZW50c0luQ2hpbGRyZW48SW1h",
    "Z2U+KHRydWUpOwogICAgICAgICAgICBpZiAoY2hpbGRyZW4gIT0gbnVsbCkKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCBjaGlsZHJlbi5MZW5ndGg7IGkr",
    "KykKICAgICAgICAgICAgICAgICAgICBBZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIGNoaWxkcmVu",
    "W2ldKTsKICAgICAgICAgICAgfQogICAgICAgICAgICBpZiAobGlzdC5Db3VudCA9PSAwKQogICAg",
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgaG9zdCA9IEdldENvbXBvbmVudDxJbWFnZT4o",
    "KTsKICAgICAgICAgICAgICAgIGlmIChob3N0ICE9IG51bGwgJiYgIUlzTGlua0Nocm9tZUltYWdl",
    "KGhvc3QpKQogICAgICAgICAgICAgICAgICAgIGxpc3QuQWRkKGhvc3QpOwogICAgICAgICAgICB9",
    "CiAgICAgICAgICAgIHJldHVybiBsaXN0OwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHZvaWQg",
    "QWRkVmlzaWJsZUJvZHlJbWFnZShMaXN0PEltYWdlPiBsaXN0LCBJbWFnZSBpbWcpCiAgICAgICAg",
    "ewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwgfHwgIWltZy5lbmFibGVkIHx8IGltZy5zcHJp",
    "dGUgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoSXNMaW5rQ2hyb21lSW1hZ2UoaW1n",
    "KSkgcmV0dXJuOwogICAgICAgICAgICBpZiAobGlzdC5Db250YWlucyhpbWcpKSByZXR1cm47CiAg",
    "ICAgICAgICAgIGxpc3QuQWRkKGltZyk7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgYm9vbCBJ",
    "c0xpbmtDaHJvbWVJbWFnZShJbWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1n",
    "ID09IG51bGwpIHJldHVybiB0cnVlOwogICAgICAgICAgICBUcmFuc2Zvcm0gdCA9IGltZy50cmFu",
    "c2Zvcm07CiAgICAgICAgICAgIHdoaWxlICh0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIHN0cmluZyBuID0gdC5uYW1lOwogICAgICAgICAgICAgICAgaWYgKG4gPT0gUmlt",
    "TmFtZSB8fCBuID09IFJpdmFscnlDb3Zlck5hbWUgfHwgbiA9PSBGcmllbmRDb3Zlck5hbWUKICAg",
    "ICAgICAgICAgICAgICAgICB8fCBuID09IFNwcml0ZUxpbmtPdXRsaW5lTmFtZQogICAgICAgICAg",
    "ICAgICAgICAgIHx8IG4gPT0gVmljdG9yeVN0YXJCYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiU3Rh",
    "ckljb24iIHx8IG4gPT0gIlN0YXJCZyIKICAgICAgICAgICAgICAgICAgICB8fCBuID09IEZhdm9y",
    "aXRlSGVhcnRCYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiSGVhcnRJY29uIgogICAgICAgICAgICAg",
    "ICAgICAgIHx8IG4gPT0gQm9va21hcmtQZXdCYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiQm9va21h",
    "cmtJY29uIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gUGV3Q2hhbmdlRXhjbGFtYXRpb25C",
    "YWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiRXhjbGFtYXRpb25JY29uIikKICAgICAgICAgICAgICAg",
    "ICAgICByZXR1cm4gdHJ1ZTsKICAgICAgICAgICAgICAgIHQgPSB0LnBhcmVudDsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICByZXR1cm4gZmFsc2U7CiAgICAgICAgfQoKICAgICAgICBJbWFnZSBF",
    "bnN1cmVTcHJpdGVMaW5rT3V0bGluZShJbWFnZSBzcmMpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAoc3JjID09IG51bGwpIHJldHVybiBudWxsOwogICAgICAgICAgICBUcmFuc2Zvcm0gZXhpc3Rp",
    "bmcgPSBzcmMudHJhbnNmb3JtLkZpbmQoU3ByaXRlTGlua091dGxpbmVOYW1lKTsKICAgICAgICAg",
    "ICAgSW1hZ2Ugb3V0bGluZSA9IGV4aXN0aW5nICE9IG51bGwgPyBleGlzdGluZy5HZXRDb21wb25l",
    "bnQ8SW1hZ2U+KCkgOiBudWxsOwogICAgICAgICAgICBpZiAob3V0bGluZSA9PSBudWxsKQogICAg",
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgZ28gPSBuZXcgR2FtZU9iamVjdChTcHJpdGVM",
    "aW5rT3V0bGluZU5hbWUsIHR5cGVvZihSZWN0VHJhbnNmb3JtKSwgdHlwZW9mKEltYWdlKSk7CiAg",
    "ICAgICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0UGFyZW50KHNyYy50cmFuc2Zvcm0sIGZhbHNl",
    "KTsKICAgICAgICAgICAgICAgIG91dGxpbmUgPSBnby5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAg",
    "ICAgICAgICAgIH0KICAgICAgICAgICAgb3V0bGluZS5yYXljYXN0VGFyZ2V0ID0gZmFsc2U7CiAg",
    "ICAgICAgICAgIG91dGxpbmUudHJhbnNmb3JtLlNldEFzTGFzdFNpYmxpbmcoKTsKICAgICAgICAg",
    "ICAgcmV0dXJuIG91dGxpbmU7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFBhaW50U3ByaXRlSHVn",
    "KEltYWdlIHNyYywgSW1hZ2Ugb3V0bGluZSwgQ29sb3IgY29sb3IpCiAgICAgICAgewogICAgICAg",
    "ICAgICBTcHJpdGUgYWxwaGEgPSBzcmMuc3ByaXRlICE9IG51bGwgPyBHZXRBbHBoYU91dGxpbmVT",
    "cHJpdGUoc3JjLnNwcml0ZSwgY29sb3IpIDogbnVsbDsKICAgICAgICAgICAgdmFyIHJ0ID0gb3V0",
    "bGluZS5yZWN0VHJhbnNmb3JtOwogICAgICAgICAgICBSZWN0IGRyYXduID0gRHJhd25TcHJpdGVS",
    "ZWN0KHNyYyk7CiAgICAgICAgICAgIFJlY3QgbG9jYWwgPSBzcmMucmVjdFRyYW5zZm9ybS5yZWN0",
    "OwogICAgICAgICAgICBydC5hbmNob3JNaW4gPSBydC5hbmNob3JNYXggPSBuZXcgVmVjdG9yMigw",
    "LjVmLCAwLjVmKTsKICAgICAgICAgICAgcnQucGl2b3QgPSBuZXcgVmVjdG9yMigwLjVmLCAwLjVm",
    "KTsKICAgICAgICAgICAgcnQuYW5jaG9yZWRQb3NpdGlvbiA9IGRyYXduLmNlbnRlciAtIGxvY2Fs",
    "LmNlbnRlcjsKICAgICAgICAgICAgaWYgKGFscGhhICE9IG51bGwpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIGZsb2F0IHN3ID0gTWF0aGYuTWF4KDFmLCBzcmMuc3ByaXRlLnJlY3Qud2lk",
    "dGgpOwogICAgICAgICAgICAgICAgZmxvYXQgc2ggPSBNYXRoZi5NYXgoMWYsIHNyYy5zcHJpdGUu",
    "cmVjdC5oZWlnaHQpOwogICAgICAgICAgICAgICAgZmxvYXQgcGFkWCA9IGRyYXduLndpZHRoICog",
    "QWxwaGFPdXRsaW5lUmFkaXVzIC8gc3c7CiAgICAgICAgICAgICAgICBmbG9hdCBwYWRZID0gZHJh",
    "d24uaGVpZ2h0ICogQWxwaGFPdXRsaW5lUmFkaXVzIC8gc2g7CiAgICAgICAgICAgICAgICBydC5z",
    "aXplRGVsdGEgPSBuZXcgVmVjdG9yMihkcmF3bi53aWR0aCArIHBhZFggKiAyZiwgZHJhd24uaGVp",
    "Z2h0ICsgcGFkWSAqIDJmKTsKICAgICAgICAgICAgICAgIG91dGxpbmUuc3ByaXRlID0gYWxwaGE7",
    "CiAgICAgICAgICAgICAgICBvdXRsaW5lLnR5cGUgPSBJbWFnZS5UeXBlLlNpbXBsZTsKICAgICAg",
    "ICAgICAgICAgIG91dGxpbmUucHJlc2VydmVBc3BlY3QgPSBmYWxzZTsKICAgICAgICAgICAgICAg",
    "IG91dGxpbmUuZmlsbENlbnRlciA9IHRydWU7CiAgICAgICAgICAgICAgICBvdXRsaW5lLmNvbG9y",
    "ID0gQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBydC5zaXplRGVsdGEgPSBuZXcgVmVjdG9yMihkcmF3bi53aWR0",
    "aCArIDRmLCBkcmF3bi5oZWlnaHQgKyA0Zik7CiAgICAgICAgICAgICAgICBBcHBseU91dGxpbmVT",
    "dHlsZShvdXRsaW5lKTsKICAgICAgICAgICAgICAgIG91dGxpbmUucHJlc2VydmVBc3BlY3QgPSBm",
    "YWxzZTsKICAgICAgICAgICAgICAgIG91dGxpbmUuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAg",
    "fQogICAgICAgICAgICBvdXRsaW5lLmVuYWJsZWQgPSB0cnVlOwogICAgICAgICAgICBvdXRsaW5l",
    "LmdhbWVPYmplY3QuU2V0QWN0aXZlKHRydWUpOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFJl",
    "Y3QgRHJhd25TcHJpdGVSZWN0KEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAgICAgIFJlY3Qg",
    "ciA9IGltZy5yZWN0VHJhbnNmb3JtLnJlY3Q7CiAgICAgICAgICAgIGlmIChpbWcuc3ByaXRlID09",
    "IG51bGwgfHwgIWltZy5wcmVzZXJ2ZUFzcGVjdCkgcmV0dXJuIHI7CiAgICAgICAgICAgIGZsb2F0",
    "IHN3ID0gaW1nLnNwcml0ZS5yZWN0LndpZHRoOwogICAgICAgICAgICBmbG9hdCBzaCA9IGltZy5z",
    "cHJpdGUucmVjdC5oZWlnaHQ7CiAgICAgICAgICAgIGlmIChzdyA8IDFmIHx8IHNoIDwgMWYgfHwg",
    "ci53aWR0aCA8IDFmIHx8IHIuaGVpZ2h0IDwgMWYpIHJldHVybiByOwogICAgICAgICAgICBmbG9h",
    "dCBzcHJpdGVBc3BlY3QgPSBzdyAvIHNoOwogICAgICAgICAgICBmbG9hdCByZWN0QXNwZWN0ID0g",
    "ci53aWR0aCAvIHIuaGVpZ2h0OwogICAgICAgICAgICBpZiAocmVjdEFzcGVjdCA+IHNwcml0ZUFz",
    "cGVjdCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZmxvYXQgdyA9IHIuaGVpZ2h0ICog",
    "c3ByaXRlQXNwZWN0OwogICAgICAgICAgICAgICAgcmV0dXJuIG5ldyBSZWN0KHIueCArIChyLndp",
    "ZHRoIC0gdykgKiAwLjVmLCByLnksIHcsIHIuaGVpZ2h0KTsKICAgICAgICAgICAgfQogICAgICAg",
    "ICAgICBmbG9hdCBoID0gci53aWR0aCAvIHNwcml0ZUFzcGVjdDsKICAgICAgICAgICAgcmV0dXJu",
    "IG5ldyBSZWN0KHIueCwgci55ICsgKHIuaGVpZ2h0IC0gaCkgKiAwLjVmLCByLndpZHRoLCBoKTsK",
    "ICAgICAgICB9CgogICAgICAgIHZvaWQgSGlkZVVudXNlZFNwcml0ZUxpbmtPdXRsaW5lcyhIYXNo",
    "U2V0PEltYWdlPiB1c2VkKQogICAgICAgIHsKICAgICAgICAgICAgdmFyIGltYWdlcyA9IEdldENv",
    "bXBvbmVudHNJbkNoaWxkcmVuPEltYWdlPih0cnVlKTsKICAgICAgICAgICAgaWYgKGltYWdlcyA9",
    "PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgaW1hZ2VzLkxl",
    "bmd0aDsgaSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgaW1nID0gaW1hZ2Vz",
    "W2ldOwogICAgICAgICAgICAgICAgaWYgKGltZyA9PSBudWxsIHx8IGltZy50cmFuc2Zvcm0ubmFt",
    "ZSAhPSBTcHJpdGVMaW5rT3V0bGluZU5hbWUpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgaWYg",
    "KHVzZWQgIT0gbnVsbCAmJiB1c2VkLkNvbnRhaW5zKGltZykpIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgaW1nLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGltZy5nYW1lT2JqZWN0",
    "LlNldEFjdGl2ZShmYWxzZSk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIGludCBD",
    "b21wdXRlTGlua1NvdXJjZUhhc2goKQogICAgICAgIHsKICAgICAgICAgICAgdW5jaGVja2VkCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGludCBoYXNoID0gMTc7CiAgICAgICAgICAgICAg",
    "ICBoYXNoID0gaGFzaCAqIDMxICsgKHJpdmFscnlDb3ZlcmVkID8gMSA6IDApOwogICAgICAgICAg",
    "ICAgICAgaGFzaCA9IGhhc2ggKiAzMSArIChmcmllbmRDb3ZlcmVkID8gMSA6IDApOwogICAgICAg",
    "ICAgICAgICAgdmFyIHNvdXJjZXMgPSBDb2xsZWN0VmlzaWJsZUJvZHlJbWFnZXMoKTsKICAgICAg",
    "ICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgc291cmNlcy5Db3VudDsgaSsrKQogICAgICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIHZhciBzcmMgPSBzb3VyY2VzW2ldOwogICAg",
    "ICAgICAgICAgICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyBTcHJpdGVJZGVudGl0eUhhc2goc3Jj",
    "LnNwcml0ZSk7CiAgICAgICAgICAgICAgICAgICAgUmVjdCByID0gc3JjLnJlY3RUcmFuc2Zvcm0u",
    "cmVjdDsKICAgICAgICAgICAgICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsgci53aWR0aC5HZXRI",
    "YXNoQ29kZSgpOwogICAgICAgICAgICAgICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyByLmhlaWdo",
    "dC5HZXRIYXNoQ29kZSgpOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgcmV0dXJu",
    "IGhhc2g7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIC8vIFVuaXR5IDYuNSBtYXJr",
    "cyBHZXRJbnN0YW5jZUlEIG9ic29sZXRlLWFzLWVycm9yIChDUzA2MTkpLiBFbnRpdHlJZCBpcyB0",
    "aGUgc2Vzc2lvbiBpZGVudGl0eS4KICAgICAgICAvLyBUaGUgZGlydHkgaGFzaCBtaXhlcyBib3Ro",
    "IDMyLWJpdCBoYWx2ZXMgc28gYSBzcHJpdGUgY2hhbmdlIHN0aWxsIGludmFsaWRhdGVzIHRoZSBv",
    "dXRsaW5lLgogICAgICAgIHN0YXRpYyBpbnQgU3ByaXRlSWRlbnRpdHlIYXNoKFNwcml0ZSBzcHJp",
    "dGUpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3ByaXRlID09IG51bGwpIHJldHVybiAwOwoj",
    "aWYgVU5JVFlfNjAwMF81X09SX05FV0VSCiAgICAgICAgICAgIHVsb25nIHJhdyA9IEVudGl0eUlk",
    "LlRvVUxvbmcoc3ByaXRlLkdldEVudGl0eUlkKCkpOwogICAgICAgICAgICB1bmNoZWNrZWQKICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgcmV0dXJuIChpbnQpKHJhdyBeIChyYXcgPj4gMzIp",
    "KTsKICAgICAgICAgICAgfQojZWxzZQogICAgICAgICAgICByZXR1cm4gc3ByaXRlLkdldEluc3Rh",
    "bmNlSUQoKTsKI2VuZGlmCiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgc3RyaW5nIFNwcml0ZUlk",
    "ZW50aXR5S2V5KFNwcml0ZSBzcHJpdGUpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3ByaXRl",
    "ID09IG51bGwpIHJldHVybiAiMCI7CiNpZiBVTklUWV82MDAwXzVfT1JfTkVXRVIKICAgICAgICAg",
    "ICAgcmV0dXJuIEVudGl0eUlkLlRvVUxvbmcoc3ByaXRlLkdldEVudGl0eUlkKCkpLlRvU3RyaW5n",
    "KCk7CiNlbHNlCiAgICAgICAgICAgIHJldHVybiBzcHJpdGUuR2V0SW5zdGFuY2VJRCgpLlRvU3Ry",
    "aW5nKCk7CiNlbmRpZgogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFNwcml0ZSBHZXRBbHBoYU91",
    "dGxpbmVTcHJpdGUoU3ByaXRlIHNyYywgQ29sb3IgY29sb3IpCiAgICAgICAgewogICAgICAgICAg",
    "ICBpZiAoc3JjID09IG51bGwgfHwgc3JjLnRleHR1cmUgPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAg",
    "ICAgICAgICAgIHN0cmluZyBrZXkgPSBTcHJpdGVJZGVudGl0eUtleShzcmMpICsgInwiICsgQ29s",
    "b3JVdGlsaXR5LlRvSHRtbFN0cmluZ1JHQkEoY29sb3IpOwogICAgICAgICAgICBpZiAoc19hbHBo",
    "YU91dGxpbmVzLlRyeUdldFZhbHVlKGtleSwgb3V0IFNwcml0ZSBjYWNoZWQpICYmIGNhY2hlZCAh",
    "PSBudWxsKQogICAgICAgICAgICAgICAgcmV0dXJuIGNhY2hlZDsKCiAgICAgICAgICAgIFRleHR1",
    "cmUyRCByZWdpb24gPSBudWxsOwogICAgICAgICAgICB0cnkKICAgICAgICAgICAgewogICAgICAg",
    "ICAgICAgICAgcmVnaW9uID0gQ29weVNwcml0ZVJlZ2lvbihzcmMpOwogICAgICAgICAgICAgICAg",
    "aWYgKHJlZ2lvbiA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAgIGludCB3ID0g",
    "cmVnaW9uLndpZHRoOwogICAgICAgICAgICAgICAgaW50IGggPSByZWdpb24uaGVpZ2h0OwogICAg",
    "ICAgICAgICAgICAgaW50IHJhZGl1cyA9IEFscGhhT3V0bGluZVJhZGl1czsKICAgICAgICAgICAg",
    "ICAgIGludCBwdyA9IHcgKyByYWRpdXMgKiAyOwogICAgICAgICAgICAgICAgaW50IHBoID0gaCAr",
    "IHJhZGl1cyAqIDI7CiAgICAgICAgICAgICAgICBDb2xvcltdIHB4ID0gcmVnaW9uLkdldFBpeGVs",
    "cygpOwogICAgICAgICAgICAgICAgdmFyIHBhZGRlZCA9IG5ldyBDb2xvcltwdyAqIHBoXTsKICAg",
    "ICAgICAgICAgICAgIGZvciAoaW50IHkgPSAwOyB5IDwgaDsgeSsrKQogICAgICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgICAgIGZvciAoaW50IHggPSAwOyB4IDwgdzsgeCsrKQogICAgICAg",
    "ICAgICAgICAgICAgICAgICBwYWRkZWRbKHkgKyByYWRpdXMpICogcHcgKyAoeCArIHJhZGl1cyld",
    "ID0gcHhbeSAqIHcgKyB4XTsKICAgICAgICAgICAgICAgIH0KCiAgICAgICAgICAgICAgICB2YXIg",
    "b3V0bGluZWQgPSBuZXcgQ29sb3JbcGFkZGVkLkxlbmd0aF07CiAgICAgICAgICAgICAgICBmb3Ig",
    "KGludCB5ID0gMDsgeSA8IHBoOyB5KyspCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICAgICAgZm9yIChpbnQgeCA9IDA7IHggPCBwdzsgeCsrKQogICAgICAgICAgICAgICAgICAgIHsK",
    "ICAgICAgICAgICAgICAgICAgICAgICAgaW50IGkgPSB5ICogcHcgKyB4OwogICAgICAgICAgICAg",
    "ICAgICAgICAgICBpZiAocGFkZGVkW2ldLmEgPiBBbHBoYU9wYXF1ZSkKICAgICAgICAgICAgICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICAgICAgb3V0bGluZWRbaV0gPSBDb2xv",
    "ci5jbGVhcjsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgICAgIC8vIHRpcDogY2xlYW4tb3Jh",
    "bmdlLWhpZ2hsaWdodCDigJQgb3J0aG9nb25hbCBuZWlnaGJvcnMga2VlcCBhIGNsZWFuIHN0cm9r",
    "ZTsKICAgICAgICAgICAgICAgICAgICAgICAgLy8gZGlhZ29uYWwtb25seSBjb3JuZXJzIHN0YXkg",
    "c29mdGVyIHNvIHRoZSByaW0gaXMgbm90IGEgY2h1bmt5IG5lb24gaGFsby4KICAgICAgICAgICAg",
    "ICAgICAgICAgICAgYm9vbCBvcnRobyA9IGZhbHNlOwogICAgICAgICAgICAgICAgICAgICAgICBi",
    "b29sIGRpYWcgPSBmYWxzZTsKICAgICAgICAgICAgICAgICAgICAgICAgZm9yIChpbnQgZHkgPSAt",
    "cmFkaXVzOyBkeSA8PSByYWRpdXM7IGR5KyspCiAgICAgICAgICAgICAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgIGludCBueSA9IHkgKyBkeTsKICAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgIGlmIChueSA8IDAgfHwgbnkgPj0gcGgpIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICAgZm9yIChpbnQgZHggPSAtcmFkaXVzOyBkeCA8PSByYWRpdXM7IGR4",
    "KyspCiAgICAgICAgICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICAgaWYgKGR4ID09IDAgJiYgZHkgPT0gMCkgY29udGludWU7CiAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICAgaW50IG54ID0geCArIGR4OwogICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICAgIGlmIChueCA8IDAgfHwgbnggPj0gcHcpIGNvbnRpbnVlOwogICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICAgIGlmIChwYWRkZWRbbnkgKiBwdyArIG54XS5hIDw9IEFscGhhT3Bh",
    "cXVlKSBjb250aW51ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICBpZiAoZHggPT0g",
    "MCB8fCBkeSA9PSAwKSBvcnRobyA9IHRydWU7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgZWxzZSBkaWFnID0gdHJ1ZTsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAg",
    "ICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgICAgICBpZiAoIW9ydGhvICYm",
    "ICFkaWFnKQogICAgICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgICBvdXRsaW5lZFtpXSA9IENvbG9yLmNsZWFyOwogICAgICAgICAgICAgICAgICAgICAgICAg",
    "ICAgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAg",
    "ICAgICAgQ29sb3Igc3Ryb2tlID0gY29sb3I7CiAgICAgICAgICAgICAgICAgICAgICAgIGlmICgh",
    "b3J0aG8pIHN0cm9rZS5hICo9IDAuNTVmOwogICAgICAgICAgICAgICAgICAgICAgICBvdXRsaW5l",
    "ZFtpXSA9IHN0cm9rZTsKICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICB9Cgog",
    "ICAgICAgICAgICAgICAgdmFyIHRleCA9IG5ldyBUZXh0dXJlMkQocHcsIHBoLCBUZXh0dXJlRm9y",
    "bWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAg",
    "bmFtZSA9ICJTcHJpdGVMaW5rT3V0bGluZVRleCIsCiAgICAgICAgICAgICAgICAgICAgZmlsdGVy",
    "TW9kZSA9IEZpbHRlck1vZGUuQmlsaW5lYXIsCiAgICAgICAgICAgICAgICAgICAgd3JhcE1vZGUg",
    "PSBUZXh0dXJlV3JhcE1vZGUuQ2xhbXAsCiAgICAgICAgICAgICAgICAgICAgaGlkZUZsYWdzID0g",
    "SGlkZUZsYWdzLkhpZGVBbmREb250U2F2ZQogICAgICAgICAgICAgICAgfTsKICAgICAgICAgICAg",
    "ICAgIHRleC5TZXRQaXhlbHMob3V0bGluZWQpOwogICAgICAgICAgICAgICAgdGV4LkFwcGx5KGZh",
    "bHNlLCBmYWxzZSk7CiAgICAgICAgICAgICAgICBmbG9hdCBydyA9IHNyYy5yZWN0LndpZHRoID4g",
    "MC4wMWYgPyBzcmMucmVjdC53aWR0aCA6IHc7CiAgICAgICAgICAgICAgICBmbG9hdCByaCA9IHNy",
    "Yy5yZWN0LmhlaWdodCA+IDAuMDFmID8gc3JjLnJlY3QuaGVpZ2h0IDogaDsKICAgICAgICAgICAg",
    "ICAgIGZsb2F0IHBhZFggPSByYWRpdXMgKiAocncgLyBNYXRoZi5NYXgoMSwgdykpOwogICAgICAg",
    "ICAgICAgICAgZmxvYXQgcGFkWSA9IHJhZGl1cyAqIChyaCAvIE1hdGhmLk1heCgxLCBoKSk7CiAg",
    "ICAgICAgICAgICAgICBWZWN0b3IyIHBpdm90ID0gbmV3IFZlY3RvcjIoCiAgICAgICAgICAgICAg",
    "ICAgICAgKHNyYy5waXZvdC54ICsgcGFkWCkgLyAocncgKyBwYWRYICogMmYpLAogICAgICAgICAg",
    "ICAgICAgICAgIChzcmMucGl2b3QueSArIHBhZFkpIC8gKHJoICsgcGFkWSAqIDJmKSk7CiAgICAg",
    "ICAgICAgICAgICB2YXIgc3ByaXRlID0gU3ByaXRlLkNyZWF0ZSgKICAgICAgICAgICAgICAgICAg",
    "ICB0ZXgsCiAgICAgICAgICAgICAgICAgICAgbmV3IFJlY3QoMGYsIDBmLCBwdywgcGgpLAogICAg",
    "ICAgICAgICAgICAgICAgIHBpdm90LAogICAgICAgICAgICAgICAgICAgIHNyYy5waXhlbHNQZXJV",
    "bml0ID4gMC4wMWYgPyBzcmMucGl4ZWxzUGVyVW5pdCA6IDEwMGYsCiAgICAgICAgICAgICAgICAg",
    "ICAgMCwKICAgICAgICAgICAgICAgICAgICBTcHJpdGVNZXNoVHlwZS5GdWxsUmVjdCk7CiAgICAg",
    "ICAgICAgICAgICBzcHJpdGUubmFtZSA9ICJTcHJpdGVMaW5rT3V0bGluZSI7CiAgICAgICAgICAg",
    "ICAgICBzX2FscGhhT3V0bGluZXNba2V5XSA9IHNwcml0ZTsKICAgICAgICAgICAgICAgIHJldHVy",
    "biBzcHJpdGU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgY2F0Y2gKICAgICAgICAgICAgewog",
    "ICAgICAgICAgICAgICAgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZmlu",
    "YWxseQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBEZXN0cm95VGVtcChyZWdpb24pOwog",
    "ICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgdm9pZCBEZXN0cm95VGVtcChV",
    "bml0eUVuZ2luZS5PYmplY3Qgb2JqKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKG9iaiA9PSBu",
    "dWxsKSByZXR1cm47CiAgICAgICAgICAgIGlmIChBcHBsaWNhdGlvbi5pc1BsYXlpbmcpIERlc3Ry",
    "b3kob2JqKTsKICAgICAgICAgICAgZWxzZSBEZXN0cm95SW1tZWRpYXRlKG9iaik7CiAgICAgICAg",
    "fQoKICAgICAgICBzdGF0aWMgVGV4dHVyZTJEIENvcHlTcHJpdGVSZWdpb24oU3ByaXRlIHNyYykK",
    "ICAgICAgICB7CiAgICAgICAgICAgIFRleHR1cmUgdGV4ID0gc3JjLnRleHR1cmU7CiAgICAgICAg",
    "ICAgIGlmICh0ZXggPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIFJlY3QgdHIgPSBz",
    "cmMudGV4dHVyZVJlY3Q7CiAgICAgICAgICAgIGludCB0dyA9IE1hdGhmLk1heCgxLCB0ZXgud2lk",
    "dGgpOwogICAgICAgICAgICBpbnQgdGggPSBNYXRoZi5NYXgoMSwgdGV4LmhlaWdodCk7CiAgICAg",
    "ICAgICAgIGludCB3ID0gTWF0aGYuQ2xhbXAoTWF0aGYuUm91bmRUb0ludCh0ci53aWR0aCksIDEs",
    "IHR3KTsKICAgICAgICAgICAgaW50IGggPSBNYXRoZi5DbGFtcChNYXRoZi5Sb3VuZFRvSW50KHRy",
    "LmhlaWdodCksIDEsIHRoKTsKICAgICAgICAgICAgaW50IHggPSBNYXRoZi5DbGFtcChNYXRoZi5S",
    "b3VuZFRvSW50KHRyLngpLCAwLCB0dyAtIDEpOwogICAgICAgICAgICBpbnQgeSA9IE1hdGhmLkNs",
    "YW1wKE1hdGhmLlJvdW5kVG9JbnQodHIueSksIDAsIHRoIC0gMSk7CiAgICAgICAgICAgIGlmICh4",
    "ICsgdyA+IHR3KSB3ID0gdHcgLSB4OwogICAgICAgICAgICBpZiAoeSArIGggPiB0aCkgaCA9IHRo",
    "IC0geTsKCiAgICAgICAgICAgIFJlbmRlclRleHR1cmUgcnQgPSBSZW5kZXJUZXh0dXJlLkdldFRl",
    "bXBvcmFyeSh0dywgdGgsIDAsIFJlbmRlclRleHR1cmVGb3JtYXQuQVJHQjMyKTsKICAgICAgICAg",
    "ICAgR3JhcGhpY3MuQmxpdCh0ZXgsIHJ0KTsKICAgICAgICAgICAgUmVuZGVyVGV4dHVyZSBwcmV2",
    "ID0gUmVuZGVyVGV4dHVyZS5hY3RpdmU7CiAgICAgICAgICAgIFJlbmRlclRleHR1cmUuYWN0aXZl",
    "ID0gcnQ7CiAgICAgICAgICAgIHZhciBmdWxsID0gbmV3IFRleHR1cmUyRCh0dywgdGgsIFRleHR1",
    "cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSk7CiAgICAgICAgICAgIGZ1bGwuUmVhZFBpeGVscyhuZXcg",
    "UmVjdCgwZiwgMGYsIHR3LCB0aCksIDAsIDApOwogICAgICAgICAgICBmdWxsLkFwcGx5KGZhbHNl",
    "LCBmYWxzZSk7CiAgICAgICAgICAgIFJlbmRlclRleHR1cmUuYWN0aXZlID0gcHJldjsKICAgICAg",
    "ICAgICAgUmVuZGVyVGV4dHVyZS5SZWxlYXNlVGVtcG9yYXJ5KHJ0KTsKCiAgICAgICAgICAgIENv",
    "bG9yW10gcmVnaW9uUHggPSBmdWxsLkdldFBpeGVscyh4LCB5LCB3LCBoKTsKICAgICAgICAgICAg",
    "RGVzdHJveVRlbXAoZnVsbCk7CiAgICAgICAgICAgIHZhciBjcm9wcGVkID0gbmV3IFRleHR1cmUy",
    "RCh3LCBoLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIGhpZGVGbGFncyA9IEhpZGVGbGFncy5IaWRlQW5kRG9udFNhdmUKICAgICAgICAg",
    "ICAgfTsKICAgICAgICAgICAgY3JvcHBlZC5TZXRQaXhlbHMocmVnaW9uUHgpOwogICAgICAgICAg",
    "ICBjcm9wcGVkLkFwcGx5KGZhbHNlLCBmYWxzZSk7CiAgICAgICAgICAgIHJldHVybiBjcm9wcGVk",
    "OwogICAgICAgIH0KICAgIH0KCiAgICAvLyA9PT09PSBEQS01OSBFTUJFRERFRCBNb2R1bGFyU3By",
    "aXRlQW5pbWF0b3IgKEZvcmNlIFN5bmMgbnVjbGVhciDigJQgZG8gbm90IHJlbW92ZSkgPT09PT0K",
    "ICAgIC8vLyA8c3VtbWFyeT4KICAgIC8vLyBNYXN0ZXIgU3BlYyBQaGFzZSA0IOKAlCBzeW5jaHJv",
    "bml6ZWQgbW9kdWxhciBjbGlwIHBsYXliYWNrICsgcHJvY2VkdXJhbCBmYWxsYmFja3MuCiAgICAv",
    "Ly8gQXR0YWNoIHRvIDxzZWUgY3JlZj0iUGFwZXJEb2xsU2VhdFZpZXciLz4gKFVJIEltYWdlcykg",
    "YW5kIDxzZWUgY3JlZj0iVW5pdFZpc3VhbEFjdG9yIi8+IChTcHJpdGVSZW5kZXJlcikuCiAgICAv",
    "Ly8gPC9zdW1tYXJ5PgogICAgW0Rpc2FsbG93TXVsdGlwbGVDb21wb25lbnRdCiAgICBwdWJsaWMg",
    "Y2xhc3MgTW9kdWxhclNwcml0ZUFuaW1hdG9yIDogTW9ub0JlaGF2aW91cgogICAgewogICAgICAg",
    "IHB1YmxpYyBlbnVtIEFuaW1TdGF0ZSB7IElkbGUsIEF0dGFjaywgSGl0LCBEZWF0aCB9CgogICAg",
    "ICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBVbnNjb3V0ZWRUaW50ID0gbmV3IENvbG9yKDB4QTgg",
    "LyAyNTVmLCAweEIwIC8gMjU1ZiwgMHhDMCAvIDI1NWYsIDFmKTsKCiAgICAgICAgSW1hZ2UgYm9k",
    "eUltZywgb3V0Zml0SW1nLCBoZWFkSW1nLCBwcm9wSW1nOwogICAgICAgIFNwcml0ZVJlbmRlcmVy",
    "IGJvZHlTciwgb3V0Zml0U3IsIGhlYWRTciwgcHJvcFNyOwogICAgICAgIE1vZHVsYXJTcHJpdGVM",
    "aWJyYXJ5IGxpYnJhcnk7CiAgICAgICAgUmVjcnVpdEluc3RhbmNlIGJvdW5kUmVjcnVpdDsKICAg",
    "ICAgICBib29sIHVpTW9kZTsKCiAgICAgICAgQW5pbVN0YXRlIHN0YXRlID0gQW5pbVN0YXRlLklk",
    "bGU7CiAgICAgICAgZmxvYXQgc3RhdGVUaW1lOwogICAgICAgIGZsb2F0IHN0YXJ0T2Zmc2V0Owog",
    "ICAgICAgIFZlY3RvcjMgYmFzZVNjYWxlID0gVmVjdG9yMy5vbmU7CiAgICAgICAgVmVjdG9yMyBi",
    "YXNlTG9jYWxQb3M7CiAgICAgICAgYm9vbCBiYXNlQ2FwdHVyZWQ7CiAgICAgICAgQ29sb3JbXSBs",
    "YXllckJhc2VDb2xvcnMgPSBuZXcgQ29sb3JbNF07CiAgICAgICAgYm9vbCBwbGF5aW5nUmV2ZWFs",
    "OwogICAgICAgIENvcm91dGluZSBwcm9jZWR1cmFsUm91dGluZTsKCiAgICAgICAgU3ByaXRlQW5p",
    "bUNsaXAgcG9zZUNsaXA7CiAgICAgICAgYm9vbCBwb3NlTXVsdGk7CiAgICAgICAgLy8vIDxzdW1t",
    "YXJ5PldoZW4gdHJ1ZSwgbmV2ZXIgb3ZlcndyaXRlIGJvZHkgSW1hZ2UgZnJvbSBsaWJyYXJ5IGNs",
    "aXBzIChTdGFnZUxheW91dCBhc3NpZ24tb25seSkuPC9zdW1tYXJ5PgogICAgICAgIGJvb2wgbG9j",
    "a0JvZHlTcHJpdGU7CiAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmlt",
    "cyDigJQgcGVyLXNwcml0ZSBBdHRhY2svRGVmZW5kIGZyb20gVGFiIDYgYmluZGluZ3MuCiAgICAg",
    "ICAgU3ByaXRlQW5pbUNsaXAgYm91bmRBdHRhY2tDbGlwOwogICAgICAgIFNwcml0ZUFuaW1DbGlw",
    "IGJvdW5kRGVmZW5kQ2xpcDsKICAgICAgICBTcHJpdGVBbmltQ2xpcCBib3VuZElkbGVDbGlwOwog",
    "ICAgICAgIFNwcml0ZSBob21lQm9keVNwcml0ZTsKCiAgICAgICAgcHVibGljIHN0YXRpYyBNb2R1",
    "bGFyU3ByaXRlQW5pbWF0b3IgRW5zdXJlT24oR2FtZU9iamVjdCBnbykKICAgICAgICB7CiAgICAg",
    "ICAgICAgIGlmIChnbyA9PSBudWxsKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgdmFyIGEgPSBn",
    "by5HZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBpZiAo",
    "YSA9PSBudWxsKSBhID0gZ28uQWRkQ29tcG9uZW50PE1vZHVsYXJTcHJpdGVBbmltYXRvcj4oKTsK",
    "ICAgICAgICAgICAgcmV0dXJuIGE7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBMb2Nr",
    "Qm9keVNwcml0ZShib29sIGxvY2tlZCkgPT4gbG9ja0JvZHlTcHJpdGUgPSBsb2NrZWQ7CgogICAg",
    "ICAgIC8vLyA8c3VtbWFyeT5QZXcgYXNzaWduLW9ubHk6IGJyZWF0aCBib2IgT0ssIG5vIGxpYnJh",
    "cnkgY2xpcCBmcmFtZXMgb24gYm9keS48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQ29u",
    "ZmlndXJlQXNzaWduZWRPbmx5UGFwZXJEb2xsKFBhcGVyRG9sbFNlYXRWaWV3IHNlYXQsIFJlY3J1",
    "aXRJbnN0YW5jZSByZWNydWl0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNlYXQgPT0gbnVs",
    "bCkgcmV0dXJuOwogICAgICAgICAgICB1aU1vZGUgPSB0cnVlOwogICAgICAgICAgICBib3VuZFJl",
    "Y3J1aXQgPSByZWNydWl0OwogICAgICAgICAgICBsaWJyYXJ5ID0gbnVsbDsKICAgICAgICAgICAg",
    "bG9ja0JvZHlTcHJpdGUgPSB0cnVlOwogICAgICAgICAgICBib2R5SW1nID0gc2VhdC5ib2R5TGF5",
    "ZXI7CiAgICAgICAgICAgIG91dGZpdEltZyA9IG51bGw7CiAgICAgICAgICAgIGhlYWRJbWcgPSBu",
    "dWxsOwogICAgICAgICAgICBwcm9wSW1nID0gbnVsbDsKICAgICAgICAgICAgaWYgKHNlYXQub3V0",
    "Zml0TGF5ZXIgIT0gbnVsbCkgeyBzZWF0Lm91dGZpdExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQu",
    "b3V0Zml0TGF5ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LmhlYWRM",
    "YXllciAhPSBudWxsKSB7IHNlYXQuaGVhZExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQuaGVhZExh",
    "eWVyLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAoc2VhdC5wcm9wTGF5ZXIgIT0g",
    "bnVsbCkgeyBzZWF0LnByb3BMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0LnByb3BMYXllci5lbmFi",
    "bGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgcG9zZUNsaXAgPSBudWxsOwogICAgICAgICAgICBw",
    "b3NlTXVsdGkgPSBmYWxzZTsKICAgICAgICAgICAgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAg",
    "c3RhcnRPZmZzZXQgPSBVbml0eUVuZ2luZS5SYW5kb20uUmFuZ2UoMGYsIDEuNWYpOwogICAgICAg",
    "ICAgICBzdGF0ZSA9IEFuaW1TdGF0ZS5JZGxlOwogICAgICAgICAgICBzdGF0ZVRpbWUgPSAwZjsK",
    "ICAgICAgICAgICAgZW5hYmxlZCA9IHRydWU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9p",
    "ZCBDb25maWd1cmVQYXBlckRvbGwoUGFwZXJEb2xsU2VhdFZpZXcgc2VhdCwgUmVjcnVpdEluc3Rh",
    "bmNlIHJlY3J1aXQpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc2VhdCA9PSBudWxsKSByZXR1",
    "cm47CiAgICAgICAgICAgIHVpTW9kZSA9IHRydWU7CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9",
    "IHJlY3J1aXQ7CiAgICAgICAgICAgIGxvY2tCb2R5U3ByaXRlID0gZmFsc2U7CiAgICAgICAgICAg",
    "IGxpYnJhcnkgPSBUb3duc2ZvbGtWaXN1YWxBcHBsaWVyLkxpYnJhcnkgPz8gTW9kdWxhclNwcml0",
    "ZUxpYnJhcnkuTG9hZCgpOwogICAgICAgICAgICBib2R5SW1nID0gc2VhdC5ib2R5TGF5ZXI7CiAg",
    "ICAgICAgICAgIC8vIFNpbmdsZS1zcHJpdGUgcnVudGltZSDigJQgbmV2ZXIgZHJpdmUgT3V0Zml0",
    "L0hlYWQvUHJvcCBsYXllcnMuCiAgICAgICAgICAgIG91dGZpdEltZyA9IG51bGw7CiAgICAgICAg",
    "ICAgIGhlYWRJbWcgPSBudWxsOwogICAgICAgICAgICBwcm9wSW1nID0gbnVsbDsKICAgICAgICAg",
    "ICAgaWYgKHNlYXQub3V0Zml0TGF5ZXIgIT0gbnVsbCkgeyBzZWF0Lm91dGZpdExheWVyLnNwcml0",
    "ZSA9IG51bGw7IHNlYXQub3V0Zml0TGF5ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAg",
    "IGlmIChzZWF0LmhlYWRMYXllciAhPSBudWxsKSB7IHNlYXQuaGVhZExheWVyLnNwcml0ZSA9IG51",
    "bGw7IHNlYXQuaGVhZExheWVyLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAoc2Vh",
    "dC5wcm9wTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LnByb3BMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0",
    "LnByb3BMYXllci5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgQ2FwdHVyZUJhc2UoKTsK",
    "ICAgICAgICAgICAgUmVzb2x2ZUNsaXBzKCk7CiAgICAgICAgICAgIHN0YXJ0T2Zmc2V0ID0gVW5p",
    "dHlFbmdpbmUuUmFuZG9tLlJhbmdlKDBmLCAxLjVmKTsKICAgICAgICAgICAgc3RhdGUgPSBBbmlt",
    "U3RhdGUuSWRsZTsKICAgICAgICAgICAgc3RhdGVUaW1lID0gMGY7CiAgICAgICAgICAgIEFwcGx5",
    "VW5zY291dGVkVGludChpbW1lZGlhdGU6IHRydWUpOwogICAgICAgICAgICBlbmFibGVkID0gdHJ1",
    "ZTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIENvbmZpZ3VyZUJhdHRsZUFjdG9yKFVu",
    "aXRWaXN1YWxBY3RvciBhY3RvcikKICAgICAgICB7CiAgICAgICAgICAgIGlmIChhY3RvciA9PSBu",
    "dWxsKSByZXR1cm47CiAgICAgICAgICAgIHVpTW9kZSA9IGZhbHNlOwogICAgICAgICAgICBib3Vu",
    "ZFJlY3J1aXQgPSBudWxsOwogICAgICAgICAgICAvLyB0aXA6IHRhYjYtYmF0dGxlLXRva2VuLWxv",
    "Y2sg4oCUIE5FVkVSIGxvYWQgTW9kdWxhclNwcml0ZUxpYnJhcnkgZm9yIGJhdHRsZSB0b2tlbnMu",
    "CiAgICAgICAgICAgIC8vIExpYnJhcnkgSWRsZS9Qb3NlIG11bHRpLWZyYW1lIGNsaXBzIG92ZXJ3",
    "cm90ZSBUYWIgNiBjbGFzcyBzbG90cyBldmVyeSB0aWNrCiAgICAgICAgICAgIC8vIChsb29rZWQg",
    "bGlrZSBjaHVyY2gvc3BsaWNlZCBjaGFyYWN0ZXIgY3ljbGluZyBhZnRlciBSZXNvbHZlQmF0dGxl",
    "U3ByaXRlIHdhcyBzdGF0aWMpLgogICAgICAgICAgICAvLyBBdHRhY2svRGVmZW5kIHN0aWxsIGJp",
    "bmQgZnJvbSBleGFjdC1zcHJpdGUgVGFiIDYgY29tYmF0IGFuaW1zIG9ubHkuCiAgICAgICAgICAg",
    "IGxpYnJhcnkgPSBudWxsOwogICAgICAgICAgICBib2R5U3IgPSBhY3Rvci5zcHJpdGVSZW5kZXJl",
    "cjsKICAgICAgICAgICAgLy8gU2luZ2xlLXNwcml0ZSBiYXR0bGUg4oCUIGlnbm9yZSBPdXRmaXQv",
    "SGVhZC9Qcm9wIGNoaWxkcmVuLgogICAgICAgICAgICBvdXRmaXRTciA9IG51bGw7CiAgICAgICAg",
    "ICAgIGhlYWRTciA9IG51bGw7CiAgICAgICAgICAgIHByb3BTciA9IG51bGw7CiAgICAgICAgICAg",
    "IGhvbWVCb2R5U3ByaXRlID0gYm9keVNyICE9IG51bGwgPyBib2R5U3Iuc3ByaXRlIDogbnVsbDsK",
    "ICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgcmVz",
    "b2x2ZSBleGFjdC1zcHJpdGUgQXR0YWNrL0RlZmVuZCBhZnRlciBhcnR3b3JrIGFzc2lnbmVkLgog",
    "ICAgICAgICAgICBUcnlCaW5kQ29tYmF0QW5pbXNGcm9tU3ByaXRlKGhvbWVCb2R5U3ByaXRlKTsK",
    "ICAgICAgICAgICAgLy8gdGlwOiB0YWI2LWJhdHRsZS10b2tlbi1sb2NrIOKAlCBUYWIgNiBzdGF0",
    "aWMgY2xhc3Mgc3ByaXRlcyBzdGF5IG9uIGJvZHk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3Vj",
    "aGVkLgogICAgICAgICAgICAvLyB0aXA6IHN0YWJsZS10YWI2LWJhdHRsZS1zcHJpdGVzIOKAlCBU",
    "YWIgNiBzdGF0aWMgY2xhc3Mgc3ByaXRlcyBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgogICAgICAgICAgICAvLyB0aXA6IGJhdHRsZS1jbGFzcy1zcHJpdGUtc2xvdHMg",
    "4oCUIGNvbXBhbmlvbiB0aXAgYnVtcDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAg",
    "ICAgICAgICAgIC8vIHRpcDogZml4LW1hbnVhbC1mYWNpbmctYnV0dG9ucyDigJQgY2FwdHVyZSBh",
    "ZnRlciBVbml0VmlzdWFsQWN0b3IuQXBwbHlGYWNpbmdTY2FsZQogICAgICAgICAgICAvLyB0aXA6",
    "IGZpeC1zZXBhcmF0ZS1nb29kLWV2aWwtZmFjaW5nIOKAlCBjYXB0dXJlIGFmdGVyIFVuaXRWaXN1",
    "YWxBY3Rvci5BcHBseUZhY2luZ1NjYWxlCiAgICAgICAgICAgIC8vIHNvIGJyZWF0aCBib2IgLyBk",
    "ZWF0aCBsZXJwIGtlZXAgaW5kZXBlbmRlbnQgZmFjaW5nIChnb29kICt4IGVhc3QgLyBldmlsIOKI",
    "knggd2VzdCkuCiAgICAgICAgICAgIENhcHR1cmVCYXNlKCk7CiAgICAgICAgICAgIC8vIElkbGUg",
    "bXVsdGktZnJhbWUgT05MWSBmcm9tIGV4YWN0LXNwcml0ZSBUYWIgNiBiaW5kaW5nIOKAlCBuZXZl",
    "ciBNb2R1bGFyU3ByaXRlTGlicmFyeS4KICAgICAgICAgICAgcG9zZUNsaXAgPSBib3VuZElkbGVD",
    "bGlwICE9IG51bGwgJiYgYm91bmRJZGxlQ2xpcC5GcmFtZUNvdW50ID4gMSA/IGJvdW5kSWRsZUNs",
    "aXAgOiBudWxsOwogICAgICAgICAgICBwb3NlTXVsdGkgPSBwb3NlQ2xpcCAhPSBudWxsOwogICAg",
    "ICAgICAgICBzdGFydE9mZnNldCA9IFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwZiwgMS41Zik7",
    "CiAgICAgICAgICAgIHN0YXRlID0gQW5pbVN0YXRlLklkbGU7CiAgICAgICAgICAgIHN0YXRlVGlt",
    "ZSA9IDBmOwogICAgICAgICAgICAvLyBSZS1hc3NlcnQgVGFiIDYgZGVzaWduYXRlZCBhcnR3b3Jr",
    "IChsaWJyYXJ5IGN5Y2xlIHBhdGggcmVtb3ZlZCkuCiAgICAgICAgICAgIGlmIChob21lQm9keVNw",
    "cml0ZSAhPSBudWxsKQogICAgICAgICAgICAgICAgU2V0TGF5ZXJTcHJpdGUoMCwgaG9tZUJvZHlT",
    "cHJpdGUpOwogICAgICAgICAgICBlbmFibGVkID0gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIC8v",
    "LyA8c3VtbWFyeT4KICAgICAgICAvLy8gQXR0YWNoIEFyY2hpdGVjdCBUYWIgNiBBdHRhY2svRGVm",
    "ZW5kIGZsaXBib29rcyBmb3IgdGhpcyBleGFjdCBiYXR0bGUgc3ByaXRlLgogICAgICAgIC8vLyB0",
    "aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29tYmF0LWFuaW1zCiAgICAgICAgLy8vIDwvc3VtbWFyeT4K",
    "ICAgICAgICBwdWJsaWMgdm9pZCBCaW5kU3ByaXRlQ29tYmF0QW5pbXMoU3ByaXRlQ29tYmF0QW5p",
    "bUJpbmRpbmcgYmluZGluZykKICAgICAgICB7CiAgICAgICAgICAgIGJvdW5kQXR0YWNrQ2xpcCA9",
    "IG51bGw7CiAgICAgICAgICAgIGJvdW5kRGVmZW5kQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJv",
    "dW5kSWRsZUNsaXAgPSBudWxsOwogICAgICAgICAgICBpZiAoYmluZGluZyA9PSBudWxsKSByZXR1",
    "cm47CiAgICAgICAgICAgIGJpbmRpbmcuRW5zdXJlTGlzdHMoKTsKICAgICAgICAgICAgaWYgKGJp",
    "bmRpbmcuSGFzQXR0YWNrKSBib3VuZEF0dGFja0NsaXAgPSBiaW5kaW5nLmF0dGFja0NsaXA7CiAg",
    "ICAgICAgICAgIGlmIChiaW5kaW5nLkhhc0RlZmVuZCkgYm91bmREZWZlbmRDbGlwID0gYmluZGlu",
    "Zy5kZWZlbmRDbGlwOwogICAgICAgICAgICBpZiAoYmluZGluZy5hbmNob3JTcHJpdGUgIT0gbnVs",
    "bCkKICAgICAgICAgICAgICAgIGhvbWVCb2R5U3ByaXRlID0gYmluZGluZy5hbmNob3JTcHJpdGU7",
    "CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBUcnlCaW5kQ29tYmF0QW5pbXNGcm9tU3By",
    "aXRlKFNwcml0ZSBzcCkKICAgICAgICB7CiAgICAgICAgICAgIGJvdW5kQXR0YWNrQ2xpcCA9IG51",
    "bGw7CiAgICAgICAgICAgIGJvdW5kRGVmZW5kQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5k",
    "SWRsZUNsaXAgPSBudWxsOwogICAgICAgICAgICBpZiAoc3AgIT0gbnVsbCkgaG9tZUJvZHlTcHJp",
    "dGUgPSBzcDsKICAgICAgICAgICAgaWYgKHNwID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAg",
    "dHJ5CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBiaW5kaW5nID0gQmF0dGxlR29v",
    "ZEV2aWxTcHJpdGVQb29sQXBwbGllci5GaW5kQ29tYmF0QW5pbUJpbmRpbmcoc3ApOwogICAgICAg",
    "ICAgICAgICAgQmluZFNwcml0ZUNvbWJhdEFuaW1zKGJpbmRpbmcpOwogICAgICAgICAgICB9CiAg",
    "ICAgICAgICAgIGNhdGNoIHsgLyogc29mdC1mYWlsIOKGkiBsaWJyYXJ5IC8gcHJvY2VkdXJhbCAq",
    "LyB9CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+UmUtcmVhZCBsb2NhbFNjYWxlIGFm",
    "dGVyIFVuaXRWaXN1YWxBY3RvciByZS1hc3NlcnRzIGZhY2luZyAoYXJ0LWxlZnQgcnVsZSkuPC9z",
    "dW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIFJlY2FwdHVyZUJhc2VTY2FsZSgpCiAgICAgICAg",
    "ewogICAgICAgICAgICBDYXB0dXJlQmFzZSgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZv",
    "aWQgUGxheShBbmltU3RhdGUgbmV4dCkKICAgICAgICB7CiAgICAgICAgICAgIGlmIChuZXh0ID09",
    "IHN0YXRlICYmIG5leHQgPT0gQW5pbVN0YXRlLklkbGUpIHJldHVybjsKICAgICAgICAgICAgc3Rh",
    "dGUgPSBuZXh0OwogICAgICAgICAgICBzdGF0ZVRpbWUgPSAwZjsKICAgICAgICAgICAgaWYgKHBy",
    "b2NlZHVyYWxSb3V0aW5lICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIFN0",
    "b3BDb3JvdXRpbmUocHJvY2VkdXJhbFJvdXRpbmUpOwogICAgICAgICAgICAgICAgcHJvY2VkdXJh",
    "bFJvdXRpbmUgPSBudWxsOwogICAgICAgICAgICB9CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0",
    "ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIHJlc3RvcmUgaWRsZS9ib2R5IHNwcml0ZSB3aGVu",
    "IEF0dGFjay9EZWZlbmQgZW5kcy4KICAgICAgICAgICAgaWYgKG5leHQgPT0gQW5pbVN0YXRlLklk",
    "bGUgJiYgaG9tZUJvZHlTcHJpdGUgIT0gbnVsbCAmJiAhcG9zZU11bHRpKQogICAgICAgICAgICAg",
    "ICAgU2V0TGF5ZXJTcHJpdGUoMCwgaG9tZUJvZHlTcHJpdGUpOwogICAgICAgICAgICBpZiAoIUhh",
    "c011bHRpRnJhbWVGb3IobmV4dCkpCiAgICAgICAgICAgICAgICBwcm9jZWR1cmFsUm91dGluZSA9",
    "IFN0YXJ0Q29yb3V0aW5lKFByb2NlZHVyYWxSb3V0aW5lKG5leHQpKTsKICAgICAgICB9CgogICAg",
    "ICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gSGlyZSByZXZlYWwgVkZYIG9ubHkgKHRpbnQg",
    "4oaSIHdoaXRlLCAxLjA4w5cgcG9wLCBnb2xkIGNvaW4gYnVyc3QpLgogICAgICAgIC8vLyB0aXA6",
    "IHdhcmJhbmQtaW50ZWwtdGhpZWYg4oCUIG11c3QgTk9UIGZyZWUtdW5sb2NrIFNjb3V0IC8gaW50",
    "ZWwgdGllcnMgKGhpcmUg4omgIFNjb3V0IDEwZykuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAg",
    "ICAgICBwdWJsaWMgdm9pZCBQbGF5UmVjcnVpdFJldmVhbCgpCiAgICAgICAgewogICAgICAgICAg",
    "ICBpZiAoIWlzQWN0aXZlQW5kRW5hYmxlZCkgcmV0dXJuOwogICAgICAgICAgICAvLyB0aXA6IHdh",
    "cmJhbmQtaW50ZWwtdGhpZWYg4oCUIGhpcmUgcmV2ZWFsIGRvZXMgTk9UIGZyZWUtdW5sb2NrIFNj",
    "b3V0IC8gaW50ZWwgKGdhdGVzIG1hdGNoIGNodXJjaCkuCiAgICAgICAgICAgIGlmIChwcm9jZWR1",
    "cmFsUm91dGluZSAhPSBudWxsKSBTdG9wQ29yb3V0aW5lKHByb2NlZHVyYWxSb3V0aW5lKTsKICAg",
    "ICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBTdGFydENvcm91dGluZShSZWNydWl0UmV2ZWFs",
    "Um91dGluZSgpKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgVXBkYXRlKCkKICAgICAgICB7CiAg",
    "ICAgICAgICAgIGlmICghYmFzZUNhcHR1cmVkKSBDYXB0dXJlQmFzZSgpOwogICAgICAgICAgICBp",
    "ZiAocGxheWluZ1JldmVhbCkgcmV0dXJuOwogICAgICAgICAgICBzdGF0ZVRpbWUgKz0gVGltZS51",
    "bnNjYWxlZERlbHRhVGltZTsKICAgICAgICAgICAgaWYgKHN0YXRlID09IEFuaW1TdGF0ZS5JZGxl",
    "KQogICAgICAgICAgICAgICAgVGlja0lkbGUoc3RhdGVUaW1lICsgc3RhcnRPZmZzZXQpOwogICAg",
    "ICAgICAgICBlbHNlIGlmIChIYXNNdWx0aUZyYW1lRm9yKHN0YXRlKSkKICAgICAgICAgICAgICAg",
    "IFRpY2tDbGlwU3RhdGUoc3RhdGUsIHN0YXRlVGltZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lk",
    "IFRpY2tJZGxlKGZsb2F0IHQpCiAgICAgICAgewogICAgICAgICAgICBpZiAocG9zZU11bHRpKQog",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAvLyBTaW5nbGUgU3ByaXRlIGNhdGVnb3J5IGNs",
    "aXAgb24gYm9keSBvbmx5LgogICAgICAgICAgICAgICAgQXBwbHlDbGlwRnJhbWUocG9zZUNsaXAs",
    "IHBvc2VNdWx0aSwgMCwgdCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAg",
    "ICAgICB7CiAgICAgICAgICAgICAgICAvLyBQcm9jZWR1cmFsIGJyZWF0aCBib2IgMS4wIOKGlCAx",
    "LjAzCiAgICAgICAgICAgICAgICBmbG9hdCBib2IgPSAxZiArIDAuMDNmICogTWF0aGYuU2luKHQg",
    "KiAyLjJmKTsKICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gbmV3IFZlY3Rv",
    "cjMoYmFzZVNjYWxlLngsIGJhc2VTY2FsZS55ICogYm9iLCBiYXNlU2NhbGUueik7CiAgICAgICAg",
    "ICAgIH0KICAgICAgICB9CgogICAgICAgIHZvaWQgVGlja0NsaXBTdGF0ZShBbmltU3RhdGUgcywg",
    "ZmxvYXQgdCkKICAgICAgICB7CiAgICAgICAgICAgIHN0cmluZyBuYW1lID0gQ2xpcE5hbWUocyk7",
    "CiAgICAgICAgICAgIHZhciBwID0gRmluZFNwcml0ZUNsaXAobmFtZSkgPz8gcG9zZUNsaXA7CiAg",
    "ICAgICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIGFsbG93",
    "IDEtZnJhbWUgQXR0YWNrL0RlZmVuZCBob2xkcy4KICAgICAgICAgICAgQXBwbHlDbGlwRnJhbWUo",
    "cCwgcCAhPSBudWxsICYmIHAuRnJhbWVDb3VudCA+IDAsIDAsIHQpOwogICAgICAgICAgICBmbG9h",
    "dCBkdXIgPSBFc3RpbWF0ZUNsaXBEdXJhdGlvbihwKTsKICAgICAgICAgICAgaWYgKCFJc0xvb3Bp",
    "bmcocykgJiYgdCA+PSBkdXIpCiAgICAgICAgICAgICAgICBQbGF5KEFuaW1TdGF0ZS5JZGxlKTsK",
    "ICAgICAgICB9CgogICAgICAgIElFbnVtZXJhdG9yIFByb2NlZHVyYWxSb3V0aW5lKEFuaW1TdGF0",
    "ZSBzKQogICAgICAgIHsKICAgICAgICAgICAgc3dpdGNoIChzKQogICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICBjYXNlIEFuaW1TdGF0ZS5BdHRhY2s6CiAgICAgICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICAgICAgLy8gTHVuZ2UgdG93YXJkIG9wcG9uZW50OiBnb29kICgrc2NhbGUueCBl",
    "YXN0KSDihpIgK1g7IGV2aWwgKOKIknNjYWxlLngpIOKGkiDiiJJYLgogICAgICAgICAgICAgICAg",
    "ICAgIC8vIHRpcDogZml4LXNlcGFyYXRlLWdvb2QtZXZpbC1mYWNpbmcKICAgICAgICAgICAgICAg",
    "ICAgICBmbG9hdCBmYWNpbmcgPSBNYXRoZi5TaWduKGJhc2VTY2FsZS54KTsKICAgICAgICAgICAg",
    "ICAgICAgICBpZiAoTWF0aGYuQXBwcm94aW1hdGVseShmYWNpbmcsIDBmKSkgZmFjaW5nID0gMWY7",
    "CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgbHVuZ2VkID0gdWlNb2RlID8gMThmIDogMC4zNWY7",
    "CiAgICAgICAgICAgICAgICAgICAgVmVjdG9yMyBwZWFrID0gYmFzZUxvY2FsUG9zICsgbmV3IFZl",
    "Y3RvcjMoZmFjaW5nICogbHVuZ2VkLCAwZiwgMGYpOwogICAgICAgICAgICAgICAgICAgIGZsb2F0",
    "IHQgPSAwZjsKICAgICAgICAgICAgICAgICAgICB3aGlsZSAodCA8IDAuMWYpCiAgICAgICAgICAg",
    "ICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlv",
    "biA9IFZlY3RvcjMuTGVycChiYXNlTG9jYWxQb3MsIHBlYWssIHQgLyAwLjFmKTsKICAgICAgICAg",
    "ICAgICAgICAgICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAg",
    "ICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAg",
    "ICAgICAgIHQgPSAwZjsKICAgICAgICAgICAgICAgICAgICB3aGlsZSAodCA8IDAuMTJmKQogICAg",
    "ICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2Fs",
    "UG9zaXRpb24gPSBWZWN0b3IzLkxlcnAocGVhaywgYmFzZUxvY2FsUG9zLCB0IC8gMC4xMmYpOwog",
    "ICAgICAgICAgICAgICAgICAgICAgICB0ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAgICAg",
    "ICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgICAgICAgICB9CiAgICAg",
    "ICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBiYXNlTG9jYWxQb3M7CiAg",
    "ICAgICAgICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAgICAgICAgICAg",
    "ICAgYnJlYWs7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICBjYXNlIEFuaW1TdGF0",
    "ZS5IaXQ6CiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgRmxhc2hMYXllcnMo",
    "Q29sb3Iud2hpdGUpOwogICAgICAgICAgICAgICAgICAgIGZsb2F0IGZhY2luZ0hpdCA9IE1hdGhm",
    "LlNpZ24oYmFzZVNjYWxlLngpOwogICAgICAgICAgICAgICAgICAgIGlmIChNYXRoZi5BcHByb3hp",
    "bWF0ZWx5KGZhY2luZ0hpdCwgMGYpKSBmYWNpbmdIaXQgPSAxZjsKICAgICAgICAgICAgICAgICAg",
    "ICBWZWN0b3IzIGtub2NrID0gYmFzZUxvY2FsUG9zICsgbmV3IFZlY3RvcjMoZmFjaW5nSGl0ICog",
    "KHVpTW9kZSA/IC0xMGYgOiAtMC4yZiksIDBmLCAwZik7CiAgICAgICAgICAgICAgICAgICAgdHJh",
    "bnNmb3JtLmxvY2FsUG9zaXRpb24gPSBrbm9jazsKICAgICAgICAgICAgICAgICAgICB5aWVsZCBy",
    "ZXR1cm4gbmV3IFdhaXRGb3JTZWNvbmRzKDAuMDdmKTsKICAgICAgICAgICAgICAgICAgICBSZXN0",
    "b3JlTGF5ZXJDb2xvcnMoKTsKICAgICAgICAgICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAg",
    "ICAgICAgICAgICAgICAgd2hpbGUgKHQgPCAwLjEyZikKICAgICAgICAgICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gVmVjdG9yMy5M",
    "ZXJwKGtub2NrLCBiYXNlTG9jYWxQb3MsIHQgLyAwLjEyZik7CiAgICAgICAgICAgICAgICAgICAg",
    "ICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICAgICAgICAgIHlpZWxkIHJl",
    "dHVybiBudWxsOwogICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAgICB0cmFu",
    "c2Zvcm0ubG9jYWxQb3NpdGlvbiA9IGJhc2VMb2NhbFBvczsKICAgICAgICAgICAgICAgICAgICBQ",
    "bGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICAgICAgICAgICAgICBicmVhazsKICAgICAgICAg",
    "ICAgICAgIH0KICAgICAgICAgICAgICAgIGNhc2UgQW5pbVN0YXRlLkRlYXRoOgogICAgICAgICAg",
    "ICAgICAgewogICAgICAgICAgICAgICAgICAgIFNwYXduQnVyc3QobmV3IENvbG9yKDAuN2YsIDAu",
    "NzVmLCAwLjg1ZiwgMWYpLCAxMCk7CiAgICAgICAgICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwog",
    "ICAgICAgICAgICAgICAgICAgIFF1YXRlcm5pb24gc3RhcnQgPSB0cmFuc2Zvcm0ubG9jYWxSb3Rh",
    "dGlvbjsKICAgICAgICAgICAgICAgICAgICBRdWF0ZXJuaW9uIHRpbHQgPSBRdWF0ZXJuaW9uLkV1",
    "bGVyKDBmLCAwZiwgdWlNb2RlID8gLTI4ZiA6IC00MGYpOwogICAgICAgICAgICAgICAgICAgIHdo",
    "aWxlICh0IDwgMC4zNWYpCiAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAg",
    "ICAgICBmbG9hdCB1ID0gdCAvIDAuMzVmOwogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zv",
    "cm0ubG9jYWxSb3RhdGlvbiA9IFF1YXRlcm5pb24uU2xlcnAoc3RhcnQsIHRpbHQsIHUpOwogICAg",
    "ICAgICAgICAgICAgICAgICAgICBTZXRMYXllcnNBbHBoYSgxZiAtIHUpOwogICAgICAgICAgICAg",
    "ICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IFZlY3RvcjMuTGVycChiYXNlU2NhbGUs",
    "IGJhc2VTY2FsZSAqIDAuODVmLCB1KTsKICAgICAgICAgICAgICAgICAgICAgICAgdCArPSBUaW1l",
    "LmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAg",
    "ICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgIFNldExheWVyc0FscGhhKDBm",
    "KTsKICAgICAgICAgICAgICAgICAgICBicmVhazsKICAgICAgICAgICAgICAgIH0KICAgICAgICAg",
    "ICAgICAgIGRlZmF1bHQ6CiAgICAgICAgICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7",
    "CiAgICAgICAgICAgICAgICAgICAgYnJlYWs7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcHJv",
    "Y2VkdXJhbFJvdXRpbmUgPSBudWxsOwogICAgICAgIH0KCiAgICAgICAgSUVudW1lcmF0b3IgUmVj",
    "cnVpdFJldmVhbFJvdXRpbmUoKQogICAgICAgIHsKICAgICAgICAgICAgcGxheWluZ1JldmVhbCA9",
    "IHRydWU7CiAgICAgICAgICAgIFNwYXduR29sZENvaW5CdXJzdCgpOwogICAgICAgICAgICBmbG9h",
    "dCB0ID0gMGY7CiAgICAgICAgICAgIENvbG9yIGZyb20gPSBVbnNjb3V0ZWRUaW50OwogICAgICAg",
    "ICAgICBDb2xvciB0byA9IENvbG9yLndoaXRlOwogICAgICAgICAgICBWZWN0b3IzIHBvcCA9IGJh",
    "c2VTY2FsZSAqIDEuMDhmOwogICAgICAgICAgICB3aGlsZSAodCA8IDAuMjhmKQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBmbG9hdCB1ID0gdCAvIDAuMjhmOwogICAgICAgICAgICAgICAg",
    "TXVsdGlwbHlMYXllclRpbnRzKENvbG9yLkxlcnAoZnJvbSwgdG8sIHUpKTsKICAgICAgICAgICAg",
    "ICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gVmVjdG9yMy5MZXJwKGJhc2VTY2FsZSwgcG9wLCBN",
    "YXRoZi5TaW4odSAqIE1hdGhmLlBJKSk7CiAgICAgICAgICAgICAgICB0ICs9IFRpbWUudW5zY2Fs",
    "ZWREZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAg",
    "ICAgfQogICAgICAgICAgICBNdWx0aXBseUxheWVyVGludHMoQ29sb3Iud2hpdGUpOwogICAgICAg",
    "ICAgICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IGJhc2VTY2FsZTsKICAgICAgICAgICAgcGxheWlu",
    "Z1JldmVhbCA9IGZhbHNlOwogICAgICAgICAgICBwcm9jZWR1cmFsUm91dGluZSA9IG51bGw7CiAg",
    "ICAgICAgICAgIFBsYXkoQW5pbVN0YXRlLklkbGUpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBS",
    "ZXNvbHZlQ2xpcHMoKQogICAgICAgIHsKICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3By",
    "aXRlLWNvbWJhdC1hbmltcyDigJQgcHJlZmVyIHBlci1zcHJpdGUgaWRsZSB3aGVuIGJvdW5kOyBl",
    "bHNlIGxpYnJhcnkuCiAgICAgICAgICAgIC8vIHRpcDogdGFiNi1iYXR0bGUtdG9rZW4tbG9jayDi",
    "gJQgYmF0dGxlIGFjdG9ycyBzZXQgbGlicmFyeT1udWxsOyBwZXdzIG1heSBzdGlsbCB1c2UgbGli",
    "cmFyeSBJZGxlLgogICAgICAgICAgICBwb3NlQ2xpcCA9IGJvdW5kSWRsZUNsaXAgIT0gbnVsbCAm",
    "JiBib3VuZElkbGVDbGlwLkZyYW1lQ291bnQgPiAwCiAgICAgICAgICAgICAgICA/IGJvdW5kSWRs",
    "ZUNsaXAKICAgICAgICAgICAgICAgIDogRmluZFNwcml0ZUNsaXAoU3ByaXRlQW5pbUNsaXAuSWRs",
    "ZSk7CiAgICAgICAgICAgIHBvc2VNdWx0aSA9IHBvc2VDbGlwICE9IG51bGwgJiYgcG9zZUNsaXAu",
    "RnJhbWVDb3VudCA+IDE7CiAgICAgICAgfQoKICAgICAgICBTcHJpdGVBbmltQ2xpcCBGaW5kU3By",
    "aXRlQ2xpcChzdHJpbmcgY2xpcE5hbWUpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3RyaW5n",
    "LklzTnVsbE9yRW1wdHkoY2xpcE5hbWUpKSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgLy8gdGlw",
    "OiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgZXhhY3Qtc3ByaXRlIG92ZXJyaWRl",
    "cyBiZWF0IGdsb2JhbCBsaWJyYXJ5IGNsaXBzLgogICAgICAgICAgICBpZiAoc3RyaW5nLkVxdWFs",
    "cyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNsaXAuQXR0YWNrLCBTdHJpbmdDb21wYXJpc29uLk9yZGlu",
    "YWxJZ25vcmVDYXNlKQogICAgICAgICAgICAgICAgJiYgYm91bmRBdHRhY2tDbGlwICE9IG51bGwg",
    "JiYgYm91bmRBdHRhY2tDbGlwLkZyYW1lQ291bnQgPiAwKQogICAgICAgICAgICAgICAgcmV0dXJu",
    "IGJvdW5kQXR0YWNrQ2xpcDsKICAgICAgICAgICAgaWYgKChzdHJpbmcuRXF1YWxzKGNsaXBOYW1l",
    "LCBTcHJpdGVBbmltQ2xpcC5IaXQsIFN0cmluZ0NvbXBhcmlzb24uT3JkaW5hbElnbm9yZUNhc2Up",
    "CiAgICAgICAgICAgICAgICAgfHwgc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNs",
    "aXAuRGVmZW5kLCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKSkKICAgICAgICAg",
    "ICAgICAgICYmIGJvdW5kRGVmZW5kQ2xpcCAhPSBudWxsICYmIGJvdW5kRGVmZW5kQ2xpcC5GcmFt",
    "ZUNvdW50ID4gMCkKICAgICAgICAgICAgICAgIHJldHVybiBib3VuZERlZmVuZENsaXA7CiAgICAg",
    "ICAgICAgIGlmIChzdHJpbmcuRXF1YWxzKGNsaXBOYW1lLCBTcHJpdGVBbmltQ2xpcC5JZGxlLCBT",
    "dHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKQogICAgICAgICAgICAgICAgJiYgYm91",
    "bmRJZGxlQ2xpcCAhPSBudWxsICYmIGJvdW5kSWRsZUNsaXAuRnJhbWVDb3VudCA+IDApCiAgICAg",
    "ICAgICAgICAgICByZXR1cm4gYm91bmRJZGxlQ2xpcDsKICAgICAgICAgICAgaWYgKGxpYnJhcnkg",
    "PT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIHZhciBmcm9tTGliID0gbGlicmFyeS5G",
    "aW5kQW5pbUNsaXAoIlNwcml0ZSIsIGNsaXBOYW1lKQogICAgICAgICAgICAgICAgICAgICAgICAg",
    "ID8/IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJQb3NlIiwgY2xpcE5hbWUpOwogICAgICAgICAgICAv",
    "LyBEZWZlbmQgYmluZGluZ3MgYWxzbyBhbnN3ZXIgSGl0IGxvb2t1cHMgd2hlbiBsaWJyYXJ5IG9u",
    "bHkgaGFzIEhpdC4KICAgICAgICAgICAgaWYgKGZyb21MaWIgPT0gbnVsbAogICAgICAgICAgICAg",
    "ICAgJiYgc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNsaXAuSGl0LCBTdHJpbmdD",
    "b21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKSkKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgZnJvbUxpYiA9IGxpYnJhcnkuRmluZEFuaW1DbGlwKCJTcHJpdGUiLCBTcHJpdGVBbmltQ2xp",
    "cC5EZWZlbmQpCiAgICAgICAgICAgICAgICAgICAgICAgICAgPz8gbGlicmFyeS5GaW5kQW5pbUNs",
    "aXAoIlBvc2UiLCBTcHJpdGVBbmltQ2xpcC5EZWZlbmQpOwogICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgIHJldHVybiBmcm9tTGliOwogICAgICAgIH0KCiAgICAgICAgYm9vbCBIYXNNdWx0aUZyYW1l",
    "Rm9yKEFuaW1TdGF0ZSBzKQogICAgICAgIHsKICAgICAgICAgICAgdmFyIHAgPSBGaW5kU3ByaXRl",
    "Q2xpcChDbGlwTmFtZShzKSk7CiAgICAgICAgICAgIC8vIFNpbmdsZS1mcmFtZSBBdHRhY2svRGVm",
    "ZW5kIHN0aWxsIGNvdW50cyDigJQgcHJvY2VkdXJhbCBsdW5nZSBvbmx5IHdoZW4gdW5ib3VuZC4K",
    "ICAgICAgICAgICAgaWYgKHMgPT0gQW5pbVN0YXRlLkF0dGFjayB8fCBzID09IEFuaW1TdGF0ZS5I",
    "aXQpCiAgICAgICAgICAgICAgICByZXR1cm4gcCAhPSBudWxsICYmIHAuRnJhbWVDb3VudCA+IDA7",
    "CiAgICAgICAgICAgIHJldHVybiBwICE9IG51bGwgJiYgcC5GcmFtZUNvdW50ID4gMTsKICAgICAg",
    "ICB9CgogICAgICAgIHN0YXRpYyBzdHJpbmcgQ2xpcE5hbWUoQW5pbVN0YXRlIHMpID0+IHMgc3dp",
    "dGNoCiAgICAgICAgewogICAgICAgICAgICBBbmltU3RhdGUuQXR0YWNrID0+IFNwcml0ZUFuaW1D",
    "bGlwLkF0dGFjaywKICAgICAgICAgICAgQW5pbVN0YXRlLkhpdCA9PiBTcHJpdGVBbmltQ2xpcC5I",
    "aXQsCiAgICAgICAgICAgIEFuaW1TdGF0ZS5EZWF0aCA9PiBTcHJpdGVBbmltQ2xpcC5EZWF0aCwK",
    "ICAgICAgICAgICAgXyA9PiBTcHJpdGVBbmltQ2xpcC5JZGxlCiAgICAgICAgfTsKCiAgICAgICAg",
    "c3RhdGljIGJvb2wgSXNMb29waW5nKEFuaW1TdGF0ZSBzKSA9PiBzID09IEFuaW1TdGF0ZS5JZGxl",
    "OwoKICAgICAgICBzdGF0aWMgZmxvYXQgRXN0aW1hdGVDbGlwRHVyYXRpb24ocGFyYW1zIFNwcml0",
    "ZUFuaW1DbGlwW10gY2xpcHMpCiAgICAgICAgewogICAgICAgICAgICBmbG9hdCBiZXN0ID0gMC4y",
    "NWY7CiAgICAgICAgICAgIGZvcmVhY2ggKHZhciBjIGluIGNsaXBzKQogICAgICAgICAgICB7CiAg",
    "ICAgICAgICAgICAgICBpZiAoYyA9PSBudWxsIHx8IGMuRnJhbWVDb3VudCA8PSAwKSBjb250aW51",
    "ZTsKICAgICAgICAgICAgICAgIGZsb2F0IGQgPSBjLkZyYW1lQ291bnQgLyBNYXRoZi5NYXgoMC4x",
    "ZiwgYy5mcmFtZXNQZXJTZWNvbmQpOwogICAgICAgICAgICAgICAgaWYgKGQgPiBiZXN0KSBiZXN0",
    "ID0gZDsKICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1cm4gYmVzdDsKICAgICAgICB9Cgog",
    "ICAgICAgIHZvaWQgQXBwbHlDbGlwRnJhbWUoU3ByaXRlQW5pbUNsaXAgY2xpcCwgYm9vbCBtdWx0",
    "aSwgaW50IGxheWVyLCBmbG9hdCB0KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFtdWx0aSB8",
    "fCBjbGlwID09IG51bGwgfHwgY2xpcC5GcmFtZUNvdW50ID09IDApIHJldHVybjsKICAgICAgICAg",
    "ICAgaW50IGZyYW1lID0gTWF0aGYuRmxvb3JUb0ludCh0ICogTWF0aGYuTWF4KDAuMWYsIGNsaXAu",
    "ZnJhbWVzUGVyU2Vjb25kKSk7CiAgICAgICAgICAgIGlmIChjbGlwLmxvb3ApIGZyYW1lICU9IGNs",
    "aXAuRnJhbWVDb3VudDsKICAgICAgICAgICAgZWxzZSBmcmFtZSA9IE1hdGhmLk1pbihmcmFtZSwg",
    "Y2xpcC5GcmFtZUNvdW50IC0gMSk7CiAgICAgICAgICAgIFNwcml0ZSBzcCA9IGNsaXAuRnJhbWVB",
    "dChmcmFtZSk7CiAgICAgICAgICAgIFNldExheWVyU3ByaXRlKGxheWVyLCBzcCk7CiAgICAgICAg",
    "fQoKICAgICAgICB2b2lkIFNldExheWVyU3ByaXRlKGludCBsYXllciwgU3ByaXRlIHNwKQogICAg",
    "ICAgIHsKICAgICAgICAgICAgaWYgKHNwID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgLy8g",
    "U3RhZ2VMYXlvdXQgYXNzaWduLW9ubHkgcGV3czogbmV2ZXIgcmUtcGFpbnQgYm9keSBmcm9tIGxp",
    "YnJhcnkgY2xpcHMuCiAgICAgICAgICAgIGlmIChsb2NrQm9keVNwcml0ZSAmJiBsYXllciA9PSAw",
    "KSByZXR1cm47CiAgICAgICAgICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgIHsKICAgICAgICAg",
    "ICAgICAgIEltYWdlIGltZyA9IExheWVySW1hZ2UobGF5ZXIpOwogICAgICAgICAgICAgICAgaWYg",
    "KGltZyAhPSBudWxsKSB7IGltZy5zcHJpdGUgPSBzcDsgaW1nLmVuYWJsZWQgPSB0cnVlOyB9CiAg",
    "ICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICBTcHJpdGVSZW5kZXJlciBzciA9IExheWVyU3IobGF5ZXIpOwogICAgICAgICAgICAgICAgaWYg",
    "KHNyICE9IG51bGwpIHsgc3Iuc3ByaXRlID0gc3A7IHNyLmVuYWJsZWQgPSB0cnVlOyB9CiAgICAg",
    "ICAgICAgIH0KICAgICAgICB9CgogICAgICAgIEltYWdlIExheWVySW1hZ2UoaW50IGkpID0+IGkg",
    "c3dpdGNoIHsgMCA9PiBib2R5SW1nLCAxID0+IG91dGZpdEltZywgMiA9PiBoZWFkSW1nLCAzID0+",
    "IHByb3BJbWcsIF8gPT4gbnVsbCB9OwogICAgICAgIFNwcml0ZVJlbmRlcmVyIExheWVyU3IoaW50",
    "IGkpID0+IGkgc3dpdGNoIHsgMCA9PiBib2R5U3IsIDEgPT4gb3V0Zml0U3IsIDIgPT4gaGVhZFNy",
    "LCAzID0+IHByb3BTciwgXyA9PiBudWxsIH07CgogICAgICAgIHZvaWQgQ2FwdHVyZUJhc2UoKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgYmFzZVNjYWxlID0gdHJhbnNmb3JtLmxvY2FsU2NhbGU7CiAg",
    "ICAgICAgICAgIGlmIChiYXNlU2NhbGUgPT0gVmVjdG9yMy56ZXJvKSBiYXNlU2NhbGUgPSBWZWN0",
    "b3IzLm9uZTsKICAgICAgICAgICAgYmFzZUxvY2FsUG9zID0gdHJhbnNmb3JtLmxvY2FsUG9zaXRp",
    "b247CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKQogICAgICAgICAgICAg",
    "ICAgbGF5ZXJCYXNlQ29sb3JzW2ldID0gUmVhZExheWVyQ29sb3IoaSk7CiAgICAgICAgICAgIGJh",
    "c2VDYXB0dXJlZCA9IHRydWU7CiAgICAgICAgfQoKICAgICAgICBDb2xvciBSZWFkTGF5ZXJDb2xv",
    "cihpbnQgaSkKICAgICAgICB7CiAgICAgICAgICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgIHsK",
    "ICAgICAgICAgICAgICAgIHZhciBpbWcgPSBMYXllckltYWdlKGkpOwogICAgICAgICAgICAgICAg",
    "cmV0dXJuIGltZyAhPSBudWxsID8gaW1nLmNvbG9yIDogQ29sb3Iud2hpdGU7CiAgICAgICAgICAg",
    "IH0KICAgICAgICAgICAgdmFyIHNyID0gTGF5ZXJTcihpKTsKICAgICAgICAgICAgcmV0dXJuIHNy",
    "ICE9IG51bGwgPyBzci5jb2xvciA6IENvbG9yLndoaXRlOwogICAgICAgIH0KCiAgICAgICAgdm9p",
    "ZCBXcml0ZUxheWVyQ29sb3IoaW50IGksIENvbG9yIGMpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAodWlNb2RlKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgaW1nID0gTGF5ZXJJ",
    "bWFnZShpKTsKICAgICAgICAgICAgICAgIGlmIChpbWcgIT0gbnVsbCkgaW1nLmNvbG9yID0gYzsK",
    "ICAgICAgICAgICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIHZhciBzciA9IExheWVyU3IoaSk7CiAgICAgICAgICAgICAgICBpZiAoc3IgIT0gbnVsbCkg",
    "c3IuY29sb3IgPSBjOwogICAgICAgICAgICB9CiAgICAgICAgfQoKICAgICAgICB2b2lkIEFwcGx5",
    "VW5zY291dGVkVGludChib29sIGltbWVkaWF0ZSkKICAgICAgICB7CiAgICAgICAgICAgIGJvb2wg",
    "c2NvdXRlZCA9IGJvdW5kUmVjcnVpdCA9PSBudWxsCiAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "IHx8IGJvdW5kUmVjcnVpdC5pc1Njb3V0ZWQKICAgICAgICAgICAgICAgICAgICAgICAgICAgfHwg",
    "Ym91bmRSZWNydWl0LmludGVsVGllclVubG9ja2VkID49IDE7CiAgICAgICAgICAgIENvbG9yIHRp",
    "bnQgPSBzY291dGVkID8gQ29sb3Iud2hpdGUgOiBVbnNjb3V0ZWRUaW50OwogICAgICAgICAgICBp",
    "ZiAoaW1tZWRpYXRlKSBNdWx0aXBseUxheWVyVGludHModGludCk7CiAgICAgICAgfQoKICAgICAg",
    "ICB2b2lkIE11bHRpcGx5TGF5ZXJUaW50cyhDb2xvciB0aW50KQogICAgICAgIHsKICAgICAgICAg",
    "ICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0OyBpKyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIENvbG9yIGJhc2VDID0gbGF5ZXJCYXNlQ29sb3JzW2ldOwogICAgICAgICAgICAgICAgaWYg",
    "KGJhc2VDLmEgPD0gMC4wMWYgJiYgdWlNb2RlKQogICAgICAgICAgICAgICAgewogICAgICAgICAg",
    "ICAgICAgICAgIC8vIEtlZXAgZGlzYWJsZWQgbGF5ZXJzIHVudG91Y2hlZC4KICAgICAgICAgICAg",
    "ICAgICAgICB2YXIgaW1nID0gTGF5ZXJJbWFnZShpKTsKICAgICAgICAgICAgICAgICAgICBpZiAo",
    "aW1nID09IG51bGwgfHwgIWltZy5lbmFibGVkKSBjb250aW51ZTsKICAgICAgICAgICAgICAgIH0K",
    "ICAgICAgICAgICAgICAgIENvbG9yIGMgPSBiYXNlQzsKICAgICAgICAgICAgICAgIGMuciA9IGJh",
    "c2VDLnIgKiB0aW50LnI7CiAgICAgICAgICAgICAgICBjLmcgPSBiYXNlQy5nICogdGludC5nOwog",
    "ICAgICAgICAgICAgICAgYy5iID0gYmFzZUMuYiAqIHRpbnQuYjsKICAgICAgICAgICAgICAgIFdy",
    "aXRlTGF5ZXJDb2xvcihpLCBjKTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgdm9p",
    "ZCBGbGFzaExheWVycyhDb2xvciBmbGFzaCkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50",
    "IGkgPSAwOyBpIDwgNDsgaSsrKSBXcml0ZUxheWVyQ29sb3IoaSwgZmxhc2gpOwogICAgICAgIH0K",
    "CiAgICAgICAgdm9pZCBSZXN0b3JlTGF5ZXJDb2xvcnMoKQogICAgICAgIHsKICAgICAgICAgICAg",
    "Zm9yIChpbnQgaSA9IDA7IGkgPCA0OyBpKyspIFdyaXRlTGF5ZXJDb2xvcihpLCBsYXllckJhc2VD",
    "b2xvcnNbaV0pOwogICAgICAgICAgICBBcHBseVVuc2NvdXRlZFRpbnQoaW1tZWRpYXRlOiB0cnVl",
    "KTsKICAgICAgICB9CgogICAgICAgIHZvaWQgU2V0TGF5ZXJzQWxwaGEoZmxvYXQgYSkKICAgICAg",
    "ICB7CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKQogICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICBDb2xvciBjID0gUmVhZExheWVyQ29sb3IoaSk7CiAgICAgICAgICAg",
    "ICAgICBjLmEgPSBhICogbGF5ZXJCYXNlQ29sb3JzW2ldLmE7CiAgICAgICAgICAgICAgICBXcml0",
    "ZUxheWVyQ29sb3IoaSwgYyk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIHZvaWQg",
    "U3Bhd25Hb2xkQ29pbkJ1cnN0KCkKICAgICAgICB7CiAgICAgICAgICAgIFNwYXduQnVyc3QobmV3",
    "IENvbG9yKDFmLCAwLjg0ZiwgMC4yZiwgMWYpLCAxNCk7CiAgICAgICAgfQoKICAgICAgICB2b2lk",
    "IFNwYXduQnVyc3QoQ29sb3IgY29sb3IsIGludCBjb3VudCkKICAgICAgICB7CiAgICAgICAgICAg",
    "IHZhciByb290ID0gbmV3IEdhbWVPYmplY3QoIkRLX0ZYX0J1cnN0Iik7CiAgICAgICAgICAgIHJv",
    "b3QudHJhbnNmb3JtLlNldFBhcmVudCh0cmFuc2Zvcm0ucGFyZW50ICE9IG51bGwgPyB0cmFuc2Zv",
    "cm0ucGFyZW50IDogdHJhbnNmb3JtLCBmYWxzZSk7CiAgICAgICAgICAgIGlmICh1aU1vZGUpCiAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBydCA9IHJvb3QuQWRkQ29tcG9uZW50PFJl",
    "Y3RUcmFuc2Zvcm0+KCk7CiAgICAgICAgICAgICAgICB2YXIgc2VsZlJ0ID0gdHJhbnNmb3JtIGFz",
    "IFJlY3RUcmFuc2Zvcm07CiAgICAgICAgICAgICAgICBpZiAoc2VsZlJ0ICE9IG51bGwpCiAgICAg",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgcnQuYW5jaG9yTWluID0gc2VsZlJ0LmFu",
    "Y2hvck1pbjsKICAgICAgICAgICAgICAgICAgICBydC5hbmNob3JNYXggPSBzZWxmUnQuYW5jaG9y",
    "TWF4OwogICAgICAgICAgICAgICAgICAgIHJ0LnBpdm90ID0gc2VsZlJ0LnBpdm90OwogICAgICAg",
    "ICAgICAgICAgICAgIHJ0LmFuY2hvcmVkUG9zaXRpb24gPSBzZWxmUnQuYW5jaG9yZWRQb3NpdGlv",
    "bjsKICAgICAgICAgICAgICAgICAgICBydC5zaXplRGVsdGEgPSBzZWxmUnQuc2l6ZURlbHRhOwog",
    "ICAgICAgICAgICAgICAgfQogICAgICAgICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgcm9vdC50cmFuc2Zvcm0ucG9zaXRpb24gPSB0cmFuc2Zvcm0u",
    "cG9zaXRpb247CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwg",
    "Y291bnQ7IGkrKykKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgdmFyIGdvID0gbmV3IEdh",
    "bWVPYmplY3QoInAiLCB0eXBlb2YoUmVjdFRyYW5zZm9ybSkpOwogICAgICAgICAgICAgICAgZ28u",
    "dHJhbnNmb3JtLlNldFBhcmVudChyb290LnRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAgICAgICAg",
    "ICAgaWYgKHVpTW9kZSkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIg",
    "aW1nID0gZ28uQWRkQ29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICAgICAgICAgIGltZy5j",
    "b2xvciA9IGNvbG9yOwogICAgICAgICAgICAgICAgICAgIGltZy5yYXljYXN0VGFyZ2V0ID0gZmFs",
    "c2U7CiAgICAgICAgICAgICAgICAgICAgdmFyIHJ0ID0gZ28uR2V0Q29tcG9uZW50PFJlY3RUcmFu",
    "c2Zvcm0+KCk7CiAgICAgICAgICAgICAgICAgICAgcnQuc2l6ZURlbHRhID0gbmV3IFZlY3RvcjIo",
    "NmYsIDZmKTsKICAgICAgICAgICAgICAgICAgICBydC5hbmNob3JlZFBvc2l0aW9uID0gVmVjdG9y",
    "Mi56ZXJvOwogICAgICAgICAgICAgICAgICAgIFN0YXJ0Q29yb3V0aW5lKEJ1cnN0UGFydGljbGVV",
    "SShydCwgVW5pdHlFbmdpbmUuUmFuZG9tLmluc2lkZVVuaXRDaXJjbGUubm9ybWFsaXplZCAqIFVu",
    "aXR5RW5naW5lLlJhbmRvbS5SYW5nZSgyNGYsIDcwZikpKTsKICAgICAgICAgICAgICAgIH0KICAg",
    "ICAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2",
    "YXIgc3IgPSBnby5BZGRDb21wb25lbnQ8U3ByaXRlUmVuZGVyZXI+KCk7CiAgICAgICAgICAgICAg",
    "ICAgICAgc3IuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAgICAgICAgICBzci5zcHJpdGUgPSBT",
    "b2Z0UXVhZCgpOwogICAgICAgICAgICAgICAgICAgIHNyLnNvcnRpbmdPcmRlciA9IDIwMDsKICAg",
    "ICAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IFZlY3RvcjMub25lICog",
    "MC4xMmY7CiAgICAgICAgICAgICAgICAgICAgU3RhcnRDb3JvdXRpbmUoQnVyc3RQYXJ0aWNsZVdv",
    "cmxkKGdvLnRyYW5zZm9ybSwgVW5pdHlFbmdpbmUuUmFuZG9tLmluc2lkZVVuaXRDaXJjbGUubm9y",
    "bWFsaXplZCAqIFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwLjRmLCAxLjJmKSkpOwogICAgICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICB9CiAgICAgICAgICAgIERlc3Ryb3kocm9vdCwgMC44NWYp",
    "OwogICAgICAgIH0KCiAgICAgICAgSUVudW1lcmF0b3IgQnVyc3RQYXJ0aWNsZVVJKFJlY3RUcmFu",
    "c2Zvcm0gcnQsIFZlY3RvcjIgdmVsKQogICAgICAgIHsKICAgICAgICAgICAgZmxvYXQgdCA9IDBm",
    "OwogICAgICAgICAgICB2YXIgaW1nID0gcnQuR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAg",
    "ICAgICB3aGlsZSAodCA8IDAuNTVmICYmIHJ0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIHJ0LmFuY2hvcmVkUG9zaXRpb24gKz0gdmVsICogVGltZS51bnNjYWxlZERlbHRh",
    "VGltZTsKICAgICAgICAgICAgICAgIHZlbCAqPSAwLjkyZjsKICAgICAgICAgICAgICAgIGlmIChp",
    "bWcgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgYyA9",
    "IGltZy5jb2xvcjsKICAgICAgICAgICAgICAgICAgICBjLmEgPSAxZiAtIHQgLyAwLjU1ZjsKICAg",
    "ICAgICAgICAgICAgICAgICBpbWcuY29sb3IgPSBjOwogICAgICAgICAgICAgICAgfQogICAgICAg",
    "ICAgICAgICAgdCArPSBUaW1lLnVuc2NhbGVkRGVsdGFUaW1lOwogICAgICAgICAgICAgICAgeWll",
    "bGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAgIElFbnVtZXJh",
    "dG9yIEJ1cnN0UGFydGljbGVXb3JsZChUcmFuc2Zvcm0gdHIsIFZlY3RvcjIgdmVsKQogICAgICAg",
    "IHsKICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICB2YXIgc3IgPSB0ci5HZXRD",
    "b21wb25lbnQ8U3ByaXRlUmVuZGVyZXI+KCk7CiAgICAgICAgICAgIFZlY3RvcjMgdiA9IG5ldyBW",
    "ZWN0b3IzKHZlbC54LCB2ZWwueSwgMGYpOwogICAgICAgICAgICB3aGlsZSAodCA8IDAuNTVmICYm",
    "IHRyICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHRyLnBvc2l0aW9uICs9",
    "IHYgKiBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAgICAgIHYgKj0gMC45MmY7CiAgICAgICAg",
    "ICAgICAgICBpZiAoc3IgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICB2YXIgYyA9IHNyLmNvbG9yOwogICAgICAgICAgICAgICAgICAgIGMuYSA9IDFmIC0gdCAv",
    "IDAuNTVmOwogICAgICAgICAgICAgICAgICAgIHNyLmNvbG9yID0gYzsKICAgICAgICAgICAgICAg",
    "IH0KICAgICAgICAgICAgICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB5",
    "aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGlj",
    "IFNwcml0ZSBzX3F1YWQ7CiAgICAgICAgc3RhdGljIFNwcml0ZSBTb2Z0UXVhZCgpCiAgICAgICAg",
    "ewogICAgICAgICAgICBpZiAoc19xdWFkICE9IG51bGwpIHJldHVybiBzX3F1YWQ7CiAgICAgICAg",
    "ICAgIHZhciB0ZXggPSBuZXcgVGV4dHVyZTJEKDgsIDgsIFRleHR1cmVGb3JtYXQuUkdCQTMyLCBm",
    "YWxzZSk7CiAgICAgICAgICAgIHZhciBwaXhlbHMgPSBuZXcgQ29sb3JbNjRdOwogICAgICAgICAg",
    "ICBmb3IgKGludCBpID0gMDsgaSA8IDY0OyBpKyspIHBpeGVsc1tpXSA9IENvbG9yLndoaXRlOwog",
    "ICAgICAgICAgICB0ZXguU2V0UGl4ZWxzKHBpeGVscyk7CiAgICAgICAgICAgIHRleC5BcHBseSgp",
    "OwogICAgICAgICAgICBzX3F1YWQgPSBTcHJpdGUuQ3JlYXRlKHRleCwgbmV3IFJlY3QoMCwgMCwg",
    "OCwgOCksIG5ldyBWZWN0b3IyKDAuNWYsIDAuNWYpLCA4Zik7CiAgICAgICAgICAgIHJldHVybiBz",
    "X3F1YWQ7CiAgICAgICAgfQogICAgfQoKfQoKI2lmIFVOSVRZX0VESVRPUgovLy8gPHN1bW1hcnk+",
    "Ci8vLyB0aXA6IGZvcmNlLWNodXJjaC1lbnRlci1oYXJkd3JpdGUg4oCUIFRpcEVzY2FwZSBUaXBM",
    "YWRkZXIgLyBRdWlldCBSZW1hcCBzeW5jIGNvbXBhbmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCiAgICAgICAgLy8vIHRpcDogZm9yY2Utc3luYy10aXAtbGF0Y2gg4oCUIFRpcExh",
    "ZGRlciBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLy8gdGlwOiBm",
    "aXgtY2h1cmNoLWVudGVyLXJlbWFwLXJlbG9hZCDigJQgZG9tYWluLXJlbG9hZCBRdWlldCBSZW1h",
    "cCBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLy8gdGlwOiBmaXgt",
    "Y2h1cmNoLXN0YWdlbGF5b3V0LXJlbWFwIOKAlCBRdWlldCBSZW1hcCBXYWl0R2F0ZSBjb21wYW5p",
    "b247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLy8gdGlwOiBmb3JjZS1lbnN1cmUt",
    "d2FpdGdhdGUtcXVpZXQg4oCUIFBhcGVyRG9sbCBUaXBFc2NhcGUgT25Mb2FkIERJU0FCTEVEIChG",
    "b3JjZU92ZXJ3cml0ZSBGSVJTVCBvbiBTeW5jKS4KLy8vIFByaW9yIE9uTG9hZCBkZWxheUNhbGwg",
    "RXNjYXBlTm93IC8gcmF3QG1haW4gV3JpdGVBbGxUZXh0ICsgUmVmcmVzaCBjYXVzZWQgY29tcGls",
    "ZSB0aHJhc2gKLy8vIGFmdGVyICM5NCBlbXB0aWVkIEVkaXRvciBUaXBFc2NhcGUgT25Mb2FkLiBT",
    "b2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4gTWVudSBGb3JjZSBTeW5jIG9ubHkuCi8vLyA8",
    "L3N1bW1hcnk+CnN0YXRpYyBjbGFzcyBEZW1vbktuaWdodFBhcGVyRG9sbFRpcEVzY2FwZUhvb2sK",
    "ewogICAgW1VuaXR5RWRpdG9yLkluaXRpYWxpemVPbkxvYWRNZXRob2RdCiAgICBzdGF0aWMgdm9p",
    "ZCBIb29rKCkKICAgIHsKICAgICAgICAvLyBJbnRlbnRpb25hbGx5IGVtcHR5IOKAlCB0aXAgZml4",
    "LWVudGVyLWNodXJjaC1mdWxsLWhvc3RzLgogICAgICAgIC8vIEtlZXAgbWV0aG9kICsgYXR0cmli",
    "dXRlIHNvIHN0YWxlIGNvbXBpbGVkIGhvc3RzIHN0aWxsIGJpbmQ7IGJvZHkgbXVzdCBuZXZlciB3",
    "cml0ZSAuY3MvLm1ldGEvLmFzc2V0LgogICAgICAgIC8vIE5FVkVSIEVzY2FwZU5vdyAvIERvd25s",
    "b2FkU3RyaW5nIC8gV3JpdGVBbGxUZXh0IC8gQXNzZXREYXRhYmFzZS5SZWZyZXNoIGZyb20gT25M",
    "b2FkIC8gZGVsYXlDYWxsLgogICAgICAgIFVuaXR5RW5naW5lLkRlYnVnLkxvZygKICAgICAgICAg",
    "ICAgIltEZW1vbktuaWdodF0gUGFwZXJEb2xsIFRpcEVzY2FwZSBPbkxvYWQgRElTQUJMRUQgKHRp",
    "cCBmaXgtZW50ZXItY2h1cmNoLWZ1bGwtaG9zdHMpLiAiCiAgICAgICAgICAgICsgIlVzZSBGb3Jj",
    "ZSBTeW5jIC8gVGlwIEVzY2FwZSAvIERpYWdub3NlIG9ubHkuIik7CiAgICB9Cn0KI2VuZGlmCg=="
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
    if ($written.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $written.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $head.IndexOf("pew-change-exclamation", [StringComparison]::Ordinal) -lt 0) {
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
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read pew-change-exclamation."
exit 0
