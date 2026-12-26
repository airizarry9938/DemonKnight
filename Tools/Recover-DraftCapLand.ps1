# Recover DemonKnight tip architect-ui-playmode-apply with Unity closed or in Safe Mode.
# No Arthurian menu. Does not edit ArthurianArchitectBuildPersist.cs.
# Downloads path is not a git clone — this script writes tip files directly.
param(
    [string]$ProjectRoot = "",
    [string]$Ref = "2b1149f0884e4d7c8c49d1bbb956016ff2ef053c"
)

$ErrorActionPreference = "Stop"
Write-Host "Recover-DraftCapLand script 55"
$TipId = "architect-ui-playmode-apply"
$FallbackRef = "cursor/architect-ui-apply-6684"
$MainSha = "2b1149f0884e4d7c8c49d1bbb956016ff2ef053c"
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
    "Assets/Scripts/Data/UiPanelDesignProfile.cs",
    "Assets/Scripts/Data/UiButtonDesignProfile.cs",
    "Assets/Scripts/UI/SomersetUiDesignApplier.cs",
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
            "TryBlockPausedTownAction","draft-cap-land","draft-cap-seat","draft-cap-hire","church-hud-dock","church-select-dock","march-sprite-highlight","sprite-hug-highlight","hud-horizontal","hud-purse-legends","legends-panel","church-alliances-dice","bribe-plus-2g","CurrentBribeBaseFee","no-gold-on-wipe","ComputeLossGoldTotal","ReclaimEarlyStartBonusIfWaveLost","no-gold-bribe-plus-2g","no-gold-bribe-plus-2g-clean-orange","knights-valor","get-hit-slot","peasant-hit-victory","victory-two-cards","victory-battle-layout","panel-cutoff-slowdown","unity-slow-open","safe-mode-ignore","enemy-stun","fight-video-after-march","fight-layout-on-video","battle-unit-scale","thief-infection-cap","battle-world-bounds","battle-churchyard-scale","church-panels-fear-price","pew-change-exclamation","fight-video-start-order","StartBattleAfterVideoReady","EnsureBattlefieldArena","battle-visualizer-cs0136","fight-background-video","pew-bookmark","victory-card-text","battle-video-display","fast-force-delete",            "SettleExperiencedWaveRivalries","EnsureBattleEngineReady","ApplyHiddenThiefHighClassHire","pewUnrecruitedWaves","fearPriceSchema","wavesWonThisRun","architect-ui-playmode-apply")) {
            if ($Body.IndexOf($need) -lt 0) { throw "GameLoopManager.cs missing $need" }
        }
        if ($Body.Length -lt 50000) { throw "GameLoopManager.cs too short" }
    }
    if ($Rel.EndsWith("GameDataTypes.cs")) {
        if ($Body.IndexOf("partial class DraftCapRewards") -lt 0) {
            throw "GameDataTypes.cs missing DraftCapRewards embed"
        }
        if ($Body.IndexOf("ThiefStatusRemoval") -lt 0 -or $Body.IndexOf("Thief Status Removal") -lt 0) {
            throw "GameDataTypes.cs missing Thief Status Removal card"
        }
        if ($Body.IndexOf("isThiefInfector") -lt 0) {
            throw "GameDataTypes.cs missing isThiefInfector recruiter flag"
        }
        if ($Body.IndexOf("draft-cap-hire") -lt 0 -or $Body.IndexOf("IsWarbandFull") -lt 0) {
            throw "GameDataTypes.cs missing hire-only draft cap"
        }
        if ($Body.IndexOf("church-hud-dock") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("PaidBribeFee") -lt 0 -or $Body.IndexOf("BribeSurchargeGold") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("FindGetHitSlot") -lt 0 -or $Body.IndexOf("SettleExperiencedWaveRivalries") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("KNIGHT'S VALOR") -lt 0 -or $Body.IndexOf("class BookmarkPewBadge") -lt 0 -or $Body.IndexOf("isBookmarked") -lt 0 -or $Body.IndexOf("skipNextDiceRoll") -lt 0 -or $Body.IndexOf("class PewChangeExclamationBadge") -lt 0 -or $Body.IndexOf("pewChangeUnacked") -lt 0 -or $Body.IndexOf("FlagUnitChanged") -lt 0 -or $Body.IndexOf("class UnitInfoDock") -lt 0 -or $Body.IndexOf("class ChurchStarGlyphs") -lt 0 -or $Body.IndexOf("FaceIsInstalled") -lt 0 -or $Body.IndexOf("class PewHireCostBadge") -lt 0 -or $Body.IndexOf("pewUnrecruitedWaves") -lt 0 -or $Body.IndexOf("church-panels-fear-price") -lt 0) {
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
        if ($Body.IndexOf("ApplyHiddenThiefHighClassHire") -lt 0 -or $Body.IndexOf("class PewHireCostBadge") -lt 0 -or $Body.IndexOf("pewUnrecruitedWaves") -lt 0 -or $Body.IndexOf("architect-ui-playmode-apply") -lt 0) {
            throw "GameDataTypes.cs missing fear-price hire members"
        }
        if ($Body.IndexOf("class UiPanelDesignProfile") -lt 0 -or $Body.IndexOf("class UiButtonDesignProfile") -lt 0 -or $Body.IndexOf("partial class SomersetUiDesignApplier") -lt 0) {
            throw "GameDataTypes.cs missing Tab 9/10 UI design profiles"
        }
    }
    if ($Rel.EndsWith("GrudgeSaveManager.cs") -and ($Body.IndexOf("class GrudgeSaveManager") -lt 0 -or $Body.IndexOf("RememberIntel") -lt 0)) {
        throw "GrudgeSaveManager.cs missing class GrudgeSaveManager"
    }
    if ($Rel.EndsWith("LegendUnlockManager.cs") -and ($Body.IndexOf("class LegendUnlockManager") -lt 0 -or $Body.IndexOf("StarterLegendIds") -lt 0)) {
        throw "LegendUnlockManager.cs missing class LegendUnlockManager"
    }
    if ($Rel.EndsWith("DemonHordeGenerator.cs") -and $Body.IndexOf("class DemonHordeGenerator") -lt 0) {
        throw "DemonHordeGenerator.cs missing class DemonHordeGenerator"
    }
    if ($Rel.EndsWith("FloatingCombatText.cs") -and $Body.IndexOf("class FloatingCombatText") -lt 0) {
        throw "FloatingCombatText.cs missing class FloatingCombatText"
    }
    if ($Rel.EndsWith("TownsfolkAppearance.cs") -and $Body.IndexOf("class TownsfolkAppearance") -lt 0) {
        throw "TownsfolkAppearance.cs missing class TownsfolkAppearance"
    }
    if ($Rel.EndsWith("SomersetPewLayout.cs") -and $Body.IndexOf("class SomersetPewLayout") -lt 0) {
        throw "SomersetPewLayout.cs missing class SomersetPewLayout"
    }
    if ($Rel.EndsWith("TownsfolkPortraitView.cs") -and $Body.IndexOf("class TownsfolkPortraitView") -lt 0) {
        throw "TownsfolkPortraitView.cs missing class TownsfolkPortraitView"
    }
    if ($Rel.EndsWith("SomersetRunes.cs") -and $Body.IndexOf("class SomersetRunes") -lt 0) {
        throw "SomersetRunes.cs missing class SomersetRunes"
    }
    if ($Rel.EndsWith("PerkDraftManager.cs") -and ($Body.IndexOf("class PerkDraftManager") -lt 0 -or $Body.IndexOf("enum RunPerkID") -lt 0)) {
        throw "PerkDraftManager.cs missing class PerkDraftManager or enum RunPerkID"
    }
    if ($Rel.EndsWith("BattleBossDialogUI.cs") -and $Body.IndexOf("class BattleBossDialogUI") -lt 0) {
        throw "BattleBossDialogUI.cs missing class BattleBossDialogUI"
    }
    if ($Rel.EndsWith("ChurchStageUIController.cs") -and $Body.IndexOf("class ChurchStageUIController") -lt 0) {
        throw "ChurchStageUIController.cs missing class ChurchStageUIController"
    }
    if ($Rel.EndsWith("RelicManager.cs") -and $Body.IndexOf("class RelicManager") -lt 0) {
        throw "RelicManager.cs missing class RelicManager"
    }
    if ($Rel.EndsWith("SinRuneManager.cs") -and $Body.IndexOf("class SinRuneManager") -lt 0) {
        throw "SinRuneManager.cs missing class SinRuneManager"
    }
    if ($Rel.EndsWith("DemonicPactManager.cs") -and $Body.IndexOf("class DemonicPactManager") -lt 0) {
        throw "DemonicPactManager.cs missing class DemonicPactManager"
    }
    if ($Rel.EndsWith("ChurchPewLayout.cs") -and $Body.IndexOf("class ChurchPewLayout") -lt 0) {
        throw "ChurchPewLayout.cs missing class ChurchPewLayout"
    }
    if ($Rel.EndsWith("DemonKnightPackageVersion.cs") -and $Body.IndexOf('Id = "architect-ui-playmode-apply"') -lt 0) {
        throw "PackageVersion is not architect-ui-playmode-apply"
    }
    if ($Rel.EndsWith("ThiefTaxSystem.cs") -and ($Body.IndexOf("InfectAfterSteal") -lt 0 -or $Body.IndexOf("TryClearOneActiveThief") -lt 0 -or $Body.IndexOf("StartingHiddenThieves") -lt 0 -or $Body.IndexOf("EnsureRecruitersForWave") -lt 0 -or $Body.IndexOf("MaxRecruitersPerWave") -lt 0 -or $Body.IndexOf("thief-infection-cap") -lt 0)) {
        throw "ThiefTaxSystem.cs missing thief-infection-cap steal/clear markers"
    }
    if ($Rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs") -and ($Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("HasAssignedPackageId") -lt 0 -or $Body.IndexOf("SafeModeArthurianRestore OnLoad skip") -lt 0)) {
        throw "DemonKnightSafeModeCs0260Escape.cs missing unity-slow-open OnLoad skip"
    }
    if ($Rel.EndsWith("PaperDollSeatView.cs")) {
        $missing = @()
        if ($Body.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0) { $missing += "SpriteIdentityKey" }
        if ($Body.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0) { $missing += "GetEntityId" }
        if ($Body.IndexOf("safe-mode-ignore", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("fight-background-video", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("pew-bookmark", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("battle-video-display", [StringComparison]::Ordinal) -lt 0 -or $Body.IndexOf("victory-card-text", [StringComparison]::Ordinal) -lt 0) { $missing += "safe-mode-ignore" }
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
        if ($Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VALOR") -lt 0) { throw "PaperDollSeatView.cs missing get-hit-slot pew label" }
        if ($Body.IndexOf("PewHireCostBadge") -lt 0 -or $Body.IndexOf("architect-ui-playmode-apply") -lt 0) { throw "PaperDollSeatView.cs missing pew hire cost badge" }
    }
    if ($Rel.EndsWith("SomersetChurchUI.cs")) {
        if ($Body.IndexOf("EffectiveFrontlineSize") -lt 0) {
            throw "SomersetChurchUI.cs missing EffectiveFrontlineSize"
        }
        if ($Body.IndexOf("IsWarbandFull") -lt 0 -or $Body.IndexOf("IsRecruitLocked") -ge 0) {
            throw "SomersetChurchUI.cs still locks seats or lost the hire cap"
        }
        if ($Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("sprite-hug-highlight") -lt 0 -or $Body.IndexOf("hud-horizontal") -lt 0 -or $Body.IndexOf("hud-purse-legends") -lt 0 -or $Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("clean-orange-highlight") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("Knight's Valor") -lt 0 -or $Body.IndexOf("ToggleSelectedBookmark") -lt 0 -or $Body.IndexOf("PewChangeExclamationBadge.Acknowledge") -lt 0 -or $Body.IndexOf("ShowNegotiateOverlay") -lt 0 -or $Body.IndexOf("EnsureHudGoldLabel") -lt 0 -or $Body.IndexOf("EnsureLegendsHudButton") -lt 0 -or $Body.IndexOf("EnsureRuntimeLegendCodexPanel") -lt 0 -or $Body.IndexOf("ApplyReadableHudText") -lt 0 -or $Body.IndexOf("SelectChurchUnit") -lt 0 -or $Body.IndexOf("DeselectChurchUnit") -lt 0 -or $Body.IndexOf("RelayoutChurchSeatsAfterDock") -lt 0 -or $Body.IndexOf("EnsureRuntimeTavernDicePanel") -lt 0 -or $Body.IndexOf("ApplyUnitInfoDockLayout") -lt 0 -or $Body.IndexOf("Horde Arrives") -lt 0 -or $Body.IndexOf("AllianceColorKey") -lt 0 -or $Body.IndexOf("#C78547") -lt 0 -or $Body.IndexOf('"Legends"') -lt 0 -or $Body.IndexOf("church-panels-fear-price") -lt 0 -or $Body.IndexOf("CloseAwardsPanel") -lt 0 -or $Body.IndexOf("PewHireCostBadge") -lt 0 -or $Body.IndexOf("architect-ui-playmode-apply") -lt 0) {
            throw "SomersetChurchUI.cs missing PewHireCostBadge / architect-ui-playmode-apply"
        }
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("EnsureUnitInfoDockBuilt") -lt 0 -or $Body.IndexOf("church-select-dock") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("Unit Info: Left  [on]") -lt 0 -or $Body.IndexOf("UnitInfoDock.Bottom") -ge 0)) {
        throw "MainMenuUI.cs missing Left/Right unit info dock"
    }
    if ($Rel.EndsWith("MainMenuUI.cs") -and ($Body.IndexOf("HideDifficultyPanel") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("ShowDifficultyPicker();") -ge 0)) {
        throw "MainMenuUI.cs still opens the difficulty menu"
    }
    if ($Rel.EndsWith("AutoBattlerEngine.cs") -and ($Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("march-sprite-highlight") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("ComputeLossGoldTotal") -lt 0 -or $Body.IndexOf("ReclaimEarlyStartBonusIfWaveLost") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("OfferTwo") -lt 0 -or $Body.IndexOf("TriggerHitVisual") -lt 0 -or $Body.IndexOf("EnemyDiceTable") -lt 0 -or $Body.IndexOf("skipNextDiceRoll") -lt 0 -or $Body.IndexOf("ResolveEnemyStun") -lt 0 -or $Body.IndexOf("TriggerWaveVictoryScreen") -lt 0)) {
        throw "AutoBattlerEngine.cs missing EnsureExists / victory-two-cards"
    }
    if ($Rel.EndsWith("TownSplitUIController.cs") -and ($Body.IndexOf("BindRuntimeDicePanel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("FormatBribeFeeSplit") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0)) {
        throw "TownSplitUIController.cs missing BindRuntimeDicePanel / dice ante / no-gold-bribe-plus-2g markers"
    }
    if ($Rel.EndsWith("TavernDiceMinigame.cs") -and ($Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("lastAntePaid") -lt 0 -or $Body.IndexOf("CurrentAnteGold") -lt 0 -or $Body.IndexOf("FlagUnitChanged") -lt 0)) {
        throw "TavernDiceMinigame.cs missing church-alliances-dice ante markers"
    }
    if ($Rel.EndsWith("LegendCodexUI.cs") -and ($Body.IndexOf("legends-panel") -lt 0 -or $Body.IndexOf("church-alliances-dice") -lt 0 -or $Body.IndexOf("bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g-clean-orange") -lt 0 -or $Body.IndexOf("knights-valor") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("RewireLegendsToggleButton") -lt 0 -or $Body.IndexOf("class LegendCodexUI") -lt 0)) {
        throw "LegendCodexUI.cs missing legends-panel toggle markers"
    }
    if ($Rel.EndsWith("MerlinResurrectionManager.cs") -and ($Body.IndexOf("victoryRewardPicked") -lt 0 -or $Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("No gold this wave") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("VictoryOfferCount") -lt 0 -or $Body.IndexOf("KeepVictoryCanvasAlive") -lt 0 -or $Body.IndexOf("EnsureExists") -lt 0 -or $Body.IndexOf("FitCardHelpScroll") -lt 0 -or $Body.IndexOf("VictoryPromotionPanel") -lt 0 -or $Body.IndexOf("survivors-promotions-scroll") -lt 0)) {
        throw "MerlinResurrectionManager.cs missing victoryRewardPicked / victory-two-cards"
    }
    if ($Rel.EndsWith("DemonKnightCompatApi.cs") -and ($Body.IndexOf("no-gold-on-wipe") -lt 0 -or $Body.IndexOf("no-gold-bribe-plus-2g") -lt 0 -or $Body.IndexOf("WaveLossGold = 0") -lt 0)) {
        throw "DemonKnightCompatApi.cs missing no-gold-bribe-plus-2g WaveLossGold 0"
    }
    if ($Rel.EndsWith("WarbandAutosave.cs") -and ($Body.IndexOf("unlockedDraftCap") -lt 0 -or $Body.IndexOf("resolvedRivalUnitIds") -lt 0 -or $Body.IndexOf("earnedPartyRespect") -lt 0 -or $Body.IndexOf("fearPriceSchema") -lt 0 -or $Body.IndexOf("wavesWonThisRun") -lt 0 -or $Body.IndexOf("pewUnrecruitedWaves") -lt 0 -or $Body.IndexOf("architect-ui-playmode-apply") -lt 0)) {
        throw "WarbandAutosave.cs missing unlockedDraftCap / fearPriceSchema / wavesWonThisRun"
    }
    if ($Rel.EndsWith("BattlefieldVisualizer.cs") -and ($Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("PlayHitFlash") -lt 0 -or $Body.IndexOf("ResolveActor") -lt 0 -or $Body.IndexOf("videoNativeW") -lt 0 -or $Body.IndexOf("Battle video first frame") -lt 0 -or $Body.IndexOf("FindBattlefieldArenaIncludingInactive") -lt 0 -or $Body.IndexOf("EnsureBattlefieldArena") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-video-screen-fit") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("CenterBattlePlaneOnCamera") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("MapFormationLayoutToVideo") -lt 0 -or $Body.IndexOf("CenterBattlePlaneOnLayoutOrigin") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("ResolveBattleSpriteScale") -lt 0 -or $Body.IndexOf("thief-infection") -lt 0 -or $Body.IndexOf("battle-world-bounds") -lt 0 -or $Body.IndexOf("battle-churchyard-scale") -lt 0 -or $Body.IndexOf("church-panels-fear-price") -lt 0 -or $Body.IndexOf("BattleChurchyardUnitHeightFrac") -lt 0 -or $Body.IndexOf("TryGetFiniteRendererBounds") -lt 0)) {
        throw "BattlefieldVisualizer.cs missing peasant Get Hit actor resolve"
    }
    if ($Rel.EndsWith("UnitVisualActor.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("get-hit-slot") -lt 0 -or $Body.IndexOf("peasant-hit-victory") -lt 0 -or $Body.IndexOf("victory-two-cards") -lt 0 -or $Body.IndexOf("victory-battle-layout") -lt 0 -or $Body.IndexOf("panel-cutoff-slowdown") -lt 0 -or $Body.IndexOf("unity-slow-open") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0 -or $Body.IndexOf("CombatPresentationSlots.GetHit") -lt 0 -or $Body.IndexOf("SanitizeVisualScale") -lt 0 -or $Body.IndexOf("battle-churchyard-scale") -lt 0 -or $Body.IndexOf("ResolveDisplayedSpriteHeight") -lt 0)) {
        throw "UnitVisualActor.cs missing Get Hit playback"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("get_hit") -lt 0 -or $Body.IndexOf("Get Hit") -lt 0 -or $Body.IndexOf("battle Block") -lt 0 -or $Body.IndexOf("Combat Timeline") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Get Hit Tab 7 slot"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("9 · UI Panels") -lt 0 -or $Body.IndexOf("10 · HUD & Menu Buttons") -lt 0 -or $Body.IndexOf("DrawUiPanelsTab") -lt 0 -or $Body.IndexOf("DrawHudButtonsTab") -lt 0 -or $Body.IndexOf("corner left-bottom") -lt 0 -or $Body.IndexOf("SomersetUiPanelPreviewWindow") -lt 0 -or $Body.IndexOf("SlotsPanel") -lt 0 -or $Body.IndexOf("Suggested art") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing Tab 9 UI Panels or Tab 10 HUD buttons"
    }
    if ($Rel.EndsWith("UiPanelDesignProfile.cs") -and $Body.IndexOf("partial class UiPanelDesignProfile") -lt 0) {
        throw "UiPanelDesignProfile.cs missing thin partial"
    }
    if ($Rel.EndsWith("UiButtonDesignProfile.cs") -and $Body.IndexOf("partial class UiButtonDesignProfile") -lt 0) {
        throw "UiButtonDesignProfile.cs missing thin partial"
    }
    if ($Rel.EndsWith("SomersetUiDesignApplier.cs") -and $Body.IndexOf("partial class SomersetUiDesignApplier") -lt 0) {
        throw "SomersetUiDesignApplier.cs missing thin partial"
    }
    if ($Rel.EndsWith("ArthurianArtArchitectWindow.cs") -and ($Body.IndexOf("DeferredPromoteId") -lt 0 -or $Body.IndexOf("GetEntityId") -lt 0 -or $Body.IndexOf("safe-mode-ignore") -lt 0 -or $Body.IndexOf("enemy-stun") -lt 0 -or $Body.IndexOf("fight-video-after-march") -lt 0 -or $Body.IndexOf("fight-layout-on-video") -lt 0 -or $Body.IndexOf("battle-unit-scale") -lt 0 -or $Body.IndexOf("pew-change-exclamation") -lt 0 -or $Body.IndexOf("fight-video-start-order") -lt 0 -or $Body.IndexOf("battle-visualizer-cs0136") -lt 0 -or $Body.IndexOf("fight-background-video") -lt 0 -or $Body.IndexOf("pew-bookmark") -lt 0 -or $Body.IndexOf("battle-video-display") -lt 0 -or $Body.IndexOf("victory-card-text") -lt 0)) {
        throw "ArthurianArtArchitectWindow.cs missing GetEntityId CS0619 fix"
    }
}


function Get-EmbeddedPaperDoll {
    $b64 = @(
    "Ly8gdGlwOiBlbmVteS1zdHVuIOKAlCBlbmVteSBkNiBmYWNlIDYgaXMgU3R1bjsgYSBsYW5kZWQg",
    "c3R1biBza2lwcyB0aGUgdGFyZ2V0ZWQgcGxheWVyIHVuaXQncyBuZXh0IGRpY2Ugcm9sbCB0dXJu",
    "OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBwZXctY2hhbmdlLWV4Y2xh",
    "bWF0aW9uIOKAlCAhIGFib3ZlIGEgY2hhbmdlZCBwZXcgc3ByaXRlIHVudGlsIExNQiBzZWxlY3Q7",
    "IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGZpZ2h0LXZpZGVvLXN0YXJ0",
    "LW9yZGVyIOKAlCBNYXJjaCB3YWl0cyBmb3IgdGhlIGZpcnN0IGNvcGllZCBiYXR0bGUgdmlkZW8g",
    "ZnJhbWUgYmVmb3JlIGNvbWJhdDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRp",
    "cDogYmF0dGxlLXZpc3VhbGl6ZXItY3MwMTM2IOKAlCBCYXR0bGVmaWVsZFZpc3VhbGl6ZXIgRml0",
    "U3RpbGxCYWNrZ3JvdW5kVG9WaWRlb1BsYW5lIHVzZXMgZGlzdGluY3QgdmlkZW9OYXRpdmVXL0gg",
    "bG9jYWxzIHNvIENTMDEzNiBkb2VzIG5vdCBibG9jayBjb21waWxlOyBmaWdodCB2aWRlbyBzdGls",
    "bCBjb3BpZXMgb250byBhIFNwcml0ZVJlbmRlcmVyOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91",
    "Y2hlZC4KLy8gdGlwOiBmaWdodC1iYWNrZ3JvdW5kLXZpZGVvIOKAlCBiYXR0bGUgdmlkZW8gZHJh",
    "d3Mgb24gYSBTcHJpdGVSZW5kZXJlciBhYm92ZSB0aGUgc3RpbGwgYW5kIGJlaGluZCB1bml0czsg",
    "UGxheSBzdGFydHMgaW1tZWRpYXRlbHk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgov",
    "LyB0aXA6IHBldy1ib29rbWFyayDigJQgdW5pdCBwYW5lbCBOZWdvdGlhdGUgYmVjb21lcyBCb29r",
    "bWFyazsgZ3JlZW4gcGV3IGNpcmNsZSBtYXJrcyBpbXBvcnRhbnQgcmVjcnVpdHM7IFNvZnRQcm9t",
    "b3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJhdHRsZS12aWRlby1kaXNwbGF5IOKAlCBi",
    "YXR0bGUgUmVuZGVyVGV4dHVyZSBkcmF3cyBvbiBhIHdvcmxkIFJhd0ltYWdlIGFib3ZlIHRoZSBz",
    "dGlsbCBhbmQgYmVoaW5kIHVuaXRzOyBQcmVwYXJlIHRoZW4gUGxheTsgU29mdFByb21vdGUgUGVy",
    "c2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZmFzdC1mb3JjZS1kZWxldGUg4oCUIEZvcmNlIERlbGV0",
    "ZSBhbmQgRGlhZ25vc2UgZG93bmxvYWQgZWFjaCBzY3JpcHQgb25jZSBmcm9tIHRoZSBjdXJyZW50",
    "IG1haW4gU0hBLCB3aXRoIGEgc2hvcnQgdGltZW91dDsgRGlhZ25vc2UgcmVwb3J0cyBmaXJzdCBh",
    "bmQgZG93bmxvYWRzIG9ubHkgd2hlbiBkaXNrIGlzIHN0YWxlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0",
    "IHVudG91Y2hlZC4KLy8gdGlwOiB2aWN0b3J5LWNhcmQtdGV4dCDigJQgdmljdG9yeSByZXdhcmQg",
    "Y2FyZHMgdXNlIHJlYWRhYmxlIHdyYXBwZWQgY29weTsgbG9uZyB0ZXh0IHNjcm9sbHMgaW5zaWRl",
    "IHRoZSBjYXJkOyBFbmQgUnVuIGFuZCBOZXh0IE5pZ2h0IHN0YXkgY2xlYXI7IFNvZnRQcm9tb3Rl",
    "IFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNhZmUtbW9kZS1pZ25vcmUg4oCUIFVuaXR5IDYu",
    "NSBHZXRJbnN0YW5jZUlEIENTMDYxOSB1c2VzIEdldEVudGl0eUlkOyBwZXcgb3V0bGluZSBjYWNo",
    "ZSBhbmQgQXJjaGl0ZWN0IFNvZnRQcm9tb3RlIGtlZXAgdGhlIHNhbWUgaWRlbnRpdHk7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHVuaXR5LXNsb3ctb3BlbiDigJQgU2Fm",
    "ZU1vZGUgT25Mb2FkIG5vIGxvbmdlciByZS1kb3dubG9hZHMgRWRpdG9yIGhvc3RzIG9uIGEgaGVh",
    "bHRoeSBsYXRlciBwYWNrYWdlOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiBwYW5lbC1jdXRvZmYtc2xvd2Rvd24g4oCUIHVuaXQgcGFuZWxzIGFuZCBuZXdzIHNjcm9sbCBm",
    "dWxseTsgY2h1cmNoIGV4dHJhcyBsaXN0IGlzIG5vdCByZWJ1aWx0IGV2ZXJ5IGZyYW1lOyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2aWN0b3J5LWJhdHRsZS1sYXlvdXQg",
    "4oCUIHNtYWxsZXIgdmljdG9yeSBidXR0b25zIGFuZCBjYXJkcywgc2Nyb2xsaW5nIGluZm8gcGFu",
    "ZWxzLCBleHRyYSB3YXJiYW5kIHBldyBsaXN0LCBzbWFsbGVyIGJhdHRsZSBzY2VuZSBhbmQgdW5p",
    "dHMsIEhQIGJhcnMgYWJvdmUgaGVhZHMsIG5hbWVzIG9uIGhvdmVyOyBTb2Z0UHJvbW90ZSBQZXJz",
    "aXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2aWN0b3J5LXR3by1jYXJkcyDigJQgZWFjaCB3YXZlIHZp",
    "Y3Rvcnkgc2hvd3MgdHdvIGRpc3RpbmN0IGNhcmRzLCBSTkctc2h1ZmZsZWQgZnJvbSB0aGUgZnVs",
    "bCAxMi10eXBlIHJld2FyZCBwb29sOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8g",
    "dGlwOiBwZWFzYW50LWhpdC12aWN0b3J5IOKAlCBlbmVteSBoaXRzIG9uIHBlYXNhbnRzIHBsYXkg",
    "VGFiIDcgR2V0IEhpdDsgd29uIHdhdmVzIHNob3cgdGhlIHZpY3Rvcnkgc2NyZWVuOyBleHBlcmll",
    "bmNlZCBzdXJ2aXZvcnMgY2xlYXIgc2V0dGxlZCByaXZhbHJpZXM7IFNvZnRQcm9tb3RlIFBlcnNp",
    "c3QgdW50b3VjaGVkLgovLyB0aXA6IGdldC1oaXQtc2xvdCDigJQgaW5jb21pbmcgaGl0cyBwbGF5",
    "IFRhYiA3IEdldCBIaXQ7IGRpY2UgQmxvY2sgcGxheXMgRGVmZW5kOyBlbXB0eSBHZXQgSGl0IGZh",
    "bGxzIGJhY2sgdG8gRGVmZW5kOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlw",
    "OiBrbmlnaHRzLXZhbG9yIOKAlCBwbGF5ZXItZmFjaW5nIEZ1bGwgUmVwb3J0IGhpcmUgYm9udXMg",
    "aXMgS25pZ2h0J3MgVmFsb3I7IGVmZmVjdCB1bmNoYW5nZWQ7IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLyB0aXA6IG5vLWdvbGQtYnJpYmUtcGx1cy0yZy1jbGVhbi1vcmFuZ2Ug4oCU",
    "IG5vIGdvbGQgb24gd2lwZSwgUGF5IEJyaWJlICsyZywgYW5kIGEgY2xlYW5lciBkZWFyLWZyaWVu",
    "ZCBvcmFuZ2UgcmltOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBuby1n",
    "b2xkLWJyaWJlLXBsdXMtMmcg4oCUIGxvc3Qgb3Igd2lwZWQgd2F2ZXMgcGF5IG5vIGdvbGQ7IFBh",
    "eSBCcmliZSBzdGlsbCBjaGFyZ2VzIGRpc2NvdW50ZWQgQnJpYmVGZWUgcGx1cyAyZzsgU29mdFBy",
    "b21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogYnJpYmUtcGx1cy0yZyDigJQgUGF5IEJy",
    "aWJlIGNoYXJnZXMgZGlzY291bnRlZCBCcmliZUZlZSBwbHVzIDJnIGV4dHJhOyBTb2Z0UHJvbW90",
    "ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBuby1nb2xkLW9uLXdpcGUg4oCUIHBld3Mgc3Rh",
    "eSBwdXQ7IGxvc3Qgd2F2ZXMgcGF5IG5vIGdvbGQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3Vj",
    "aGVkLgovLyB0aXA6IGNsZWFuLW9yYW5nZS1oaWdobGlnaHQg4oCUIGRlYXItZnJpZW5kIG9yYW5n",
    "ZSBpcyBhIGNsZWFuZXIgc3ByaXRlIHJpbSwgbm90IGEgZmlsbGVkIGJveDsgU29mdFByb21vdGUg",
    "UGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogY2h1cmNoLWFsbGlhbmNlcy1kaWNlIOKAlCBzdWJ0",
    "bGVyIHB1cnBsZS9vcmFuZ2Ugc3ByaXRlIHJpbXM7IHF1aWNrZXIgb25lLXRoaWVmIHJlZCBmbGFz",
    "aDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogbGVnZW5kcy1wYW5lbCDi",
    "gJQgcGV3cyBzdGF5IHB1dCB3aGlsZSBIVUQgTGVnZW5kcyBvcGVucyB0aGUgcGFuZWw7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGh1ZC1wdXJzZS1sZWdlbmRzIOKAlCBw",
    "ZXdzIHN0YXkgcHV0IHdoaWxlIFJveWFsIEdvbGQgYW5kIExlZ2VuZHMgcmV0dXJuIHRvIHRoZSBI",
    "VUQ7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGh1ZC1ob3Jpem9udGFs",
    "IOKAlCBwZXdzIHN0YXkgcHV0IHdoaWxlIHRoZSBjaHVyY2ggSFVEIHN0cmV0Y2hlczsgU29mdFBy",
    "b21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCU",
    "IHB1cnBsZS9vcmFuZ2UgbWFya3MgZm9sbG93IGJvZHkgc3ByaXRlIGFscGhhLCBub3QgdGhlIHBl",
    "dyByZWN0YW5nbGU7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IG1hcmNo",
    "LXNwcml0ZS1oaWdobGlnaHQg4oCUIHB1cnBsZSByaXZhbHJ5IGFuZCBvcmFuZ2UgZnJpZW5kIG1h",
    "cmtzIGFyZSBzcHJpdGUgb3V0bGluZXMsIG5vdCBmaWxsZWQgYm94ZXM7IFNvZnRQcm9tb3RlIFBl",
    "cnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNodXJjaC1zZWxlY3QtZG9jayDigJQgTE1CIHNlbGVj",
    "dHMsIFJNQiBkZXNlbGVjdHM7IHNlYXQgaW5kZXggc3Vydml2ZXMgZG9jayByZWZsb3c7IFNvZnRQ",
    "cm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGNodXJjaC1odWQtZG9jayDigJQgc2tp",
    "cCBQZXdTZWF0SG92ZXJIaWdobGlnaHQgc2libGluZyBjaGFuZ2VzIHdoaWxlIHRoZSBzZWF0IGlz",
    "IGRpc2FibGluZzsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQt",
    "Y2FwLWhpcmUg4oCUIHBld3Mgc3RheSBhY2Nlc3NpYmxlOyB3YXJiYW5kIGhpcmUgY2FwIHN0YXJ0",
    "cyBhdCAxMDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogZHJhZnQtY2Fw",
    "LXNlYXQg4oCUIFBhcGVyRG9sbFNlYXRWaWV3IGRlY2xhcmVzIGJvdW5kUmVjcnVpdCBmb3IgbG9j",
    "ayBjaHJvbWU7IEJvdW5kIHN0YXlzOyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8g",
    "dGlwOiBkcmFmdC1jYXAtbGFuZCDigJQgRm9yY2UgU3luYyBIYXJkUmVzdG9yZXMgR2FtZUxvb3Ag",
    "ZHJhZnQtY2FwIGZpZWxkcyB3aXRoIGNhbGxlcnM7IFBhcGVyRG9sbCBsb2NrIHVzZXMgYm91bmRS",
    "ZWNydWl0OyBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBkcmFmdC1jYXAt",
    "cmV3YXJkcyDigJQgZHJhZnQgY2FwIDEwLzQ4LCBVbml0cyBuL2NhcCBIVUQsIHBvc3Qtd2F2ZSB2",
    "aWN0b3J5IHJld2FyZHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHZp",
    "Y3RvcnktZm91ci1wYW5lbHMg4oCUIGdvbGQgbGVkZ2VyIGlzIGEgZm91cnRoIHNjcm9sbCBwYW5l",
    "bCBiZXNpZGUgVE9QIFVOSVRTIC8gRGVhdGhzIC8gU3Vydml2b3JzOyBTb2Z0UHJvbW90ZSBQZXJz",
    "aXN0IHVudG91Y2hlZC4KLy8gdGlwOiBoZWFydHMtaW5saW5lLWxpc3RzIOKAlCB2aWN0b3J5IOKZ",
    "pSBpbiBlYWNoIG5hbWUgcm93IChvbmUgVW5pdFJvc3Rlckxpc3QpOyBTb2Z0UHJvbW90ZSBQZXJz",
    "aXN0IHVudG91Y2hlZC4KLy8gdGlwOiB2ZXRlcmFuLXN0YXJzIOKAlCBlYWNoIHN1cnZpdmVkIHdh",
    "dmUgYWRkcyBvbmUg4piFLCB1bmNhcHBlZDsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQu",
    "Ci8vIHRpcDogcml2YWxyeS1oaWdobGlnaHQg4oCUIFNldFJpdmFscnlDb3ZlciBwYWludHMgYSBw",
    "dXJwbGUgcGFydGx5IHRyYW5zcGFyZW50IHdhc2ggb24gbGl2ZSByaXZhbHM7IFNvZnRQcm9tb3Rl",
    "IFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHNlYXR2aWV3LXN5bmMtbGFuZCDigJQgRm9yY2Ug",
    "U3luYyBtdXN0IGtlZXAgRmxhc2hUaGllZkdsaW50IGluc2lkZSBQYXBlckRvbGxTZWF0Vmlldzsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc2VhdHZpZXctY29tcGlsZS1z",
    "Y29wZSDigJQgRmxhc2hUaGllZkdsaW50IGxpdmVzIGluc2lkZSBQYXBlckRvbGxTZWF0Vmlldywg",
    "YmVmb3JlIE1vZHVsYXJTcHJpdGVBbmltYXRvcjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNo",
    "ZWQuCi8vIHRpcDogc2VhdHZpZXctZmxhc2h0aGllZi1jczAxMDMg4oCUIEVuc3VyZU1vZHVsYXJM",
    "YXllcnMgKyBGbGFzaFRoaWVmR2xpbnQgc3RheSBvbiB0aGUgc2VhdCB2aWV3OyBTb2Z0UHJvbW90",
    "ZSBQZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBrZXlib2FyZC1zZWxlY3RvciDigJQgU2V0S2V5",
    "Ym9hcmRGb2N1c2VkIGZvciBXQVNEL2Fycm93IHBldyBmb2N1czsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuCi8vIHRpcDogd2FyYmFuZC1pbnRlbC10aGllZiDigJQgaGlyZSByZXZlYWwg",
    "VkZYIG9ubHkgKG5vIGZyZWUgU2NvdXQgdW5sb2NrKTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRv",
    "dWNoZWQuCi8vIHRpcDogZmF2b3JpdGUtaGVhcnQtbGFuZCDigJQgRmF2b3JpdGVIZWFydEJhZGdl",
    "IGNvbXBpbGVzIGZyb20gR2FtZURhdGFUeXBlcyArIEhhcmRSZXN0b3JlOyBTb2Z0UHJvbW90ZSBQ",
    "ZXJzaXN0IHVudG91Y2hlZC4KLy8gdGlwOiBmaXgtYmF0dGxlLWZhY2luZy1hcHBseSDigJQgQ2h1",
    "cmNoIGJvZHkgTVVTVCBrZWVwICgpID0+IENsb3NlRmxvYXRpbmdNb2RhbHMoKSB3cmFwcyAoQ1Mx",
    "NTAzKTsgVGlwTGFkZGVyIEhhcmRUaXAtcGluIENodXJjaCBGSVJTVDsgU29mdFByb21vdGUgUGVy",
    "c2lzdCBuZXZlciBlZGl0LiBUcnlCbG9jayByZXRhaW5lZC4KLy8gdGlwOiBmaXgtYmF0dGxlLWZh",
    "Y2luZy1hcHBseSDigJQgQXJjaGl0ZWN0IEZsaXAgR29vZC9FdmlsIGZhY2luZyBhcHBsaWVzIGlu",
    "IGJhdHRsZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93",
    "bkFjdGlvbiByZXRhaW5lZC4KLy8gdGlwOiB0aXBsYWRkZXItY2h1cmNoLWxhbWJkYS1waW4g4oCU",
    "IENodXJjaCBVbml0eUFjdGlvbiB3cmFwIENsb3NlRmxvYXRpbmdNb2RhbHMgKENTMTUwMyk7IFNv",
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IHRpcGVzY2FwZS1oYXJkdGlwLWZp",
    "cnN0IOKAlCBIYXJkVGlwLXBpbiBGSVJTVCB2aWEgVGlwRXNjYXBlIFRpcExhZGRlcjsgU29mdFBy",
    "b21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCi8vIHRpcDogc3luYy1waW4taGFyZHRpcC1hY3RvcnMg",
    "4oCUIFRpcExhZGRlciBNdXN0UmVzdG9yZSBIYXJkVGlwLXBpbiBVVkEvVlNCL0NodXJjaDsgU29m",
    "dFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93bkFjdGlvbiByZXRh",
    "aW5lZC4KLy8gdGlwOiBzeW5jLWFjY2VwdC10aXAtYWN0b3JzIOKAlCBjb21wYW5pb24gdGlwIGJ1",
    "bXA7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLyB0aXA6IGJhdHRsZS1iZy1mdWxs",
    "c2NyZWVuIOKAlCBiYXR0bGUgQkcgY292ZXIgZnVsbHNjcmVlbjsgU29mdFByb21vdGUgUGVyc2lz",
    "dCB1bnRvdWNoZWQuIFRyeUJsb2NrUGF1c2VkVG93bkFjdGlvbiByZXRhaW5lZC4KLy8gdGlwOiBm",
    "aXgtc3RhcnMtYmxlZWQtcGFuZWxzIOKAlCBwZXcg4piFIG5ldmVyIGJsZWVkIHRocm91Z2ggdG93",
    "biBtb2RhbHM7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLiBUcnlCbG9ja1BhdXNlZFRv",
    "d25BY3Rpb24gcmV0YWluZWQuCi8vIHRpcDogZm9yY2Utd3JpdGUtdGlwLWFjdG9ycy1tZW51IOKA",
    "lCBlbWJlZCBBcnRodXJpYW4vISEhIEZvcmNlIFdyaXRlIFRpcCBBY3RvcnMgT25seSAoSGFyZFRp",
    "cC1waW4gR2FtZUxvb3ArVVZBK1ZTQitDaHVyY2g7IG5vIFRpcExhZGRlciBGb3JjZSBTeW5jKTsg",
    "U29mdFByb21vdGUgUGVyc2lzdCBuZXZlciBlZGl0Lgp1c2luZyBTeXN0ZW07CnVzaW5nIFVuaXR5",
    "RW5naW5lOwp1c2luZyBVbml0eUVuZ2luZS5FdmVudFN5c3RlbXM7CnVzaW5nIFVuaXR5RW5naW5l",
    "LlVJOwp1c2luZyBUTVBybzsKdXNpbmcgU3lzdGVtLkNvbGxlY3Rpb25zOwp1c2luZyBTeXN0ZW0u",
    "Q29sbGVjdGlvbnMuR2VuZXJpYzsKCm5hbWVzcGFjZSBBcnRodXJpYW5BdXRvYmF0dGxlcgp7CiAg",
    "ICAvLy8gPHN1bW1hcnk+CiAgICAvLy8gUGV3IHNlYXQ6IHNpbmdsZSBTcHJpdGUgb24gQm9keSAo",
    "bm8gcGFwZXJkb2xsIE91dGZpdC9IZWFkL1Byb3Agc3RhY2spLgogICAgLy8vIERyaXZlbiBieSA8",
    "c2VlIGNyZWY9IlRvd25zZm9sa0FwcGVhcmFuY2UiLz4ucG9zZUluZGV4IOKGkiBNb2R1bGFyU3By",
    "aXRlTGlicmFyeS5iYXNlUG9zZXMuCiAgICAvLy8gPC9zdW1tYXJ5PgogICAgcHVibGljIGNsYXNz",
    "IFBhcGVyRG9sbFNlYXRWaWV3IDogTW9ub0JlaGF2aW91cgogICAgewogICAgICAgIHB1YmxpYyBJ",
    "bWFnZSBib2R5TGF5ZXI7CiAgICAgICAgcHVibGljIEltYWdlIG91dGZpdExheWVyOwogICAgICAg",
    "IHB1YmxpYyBJbWFnZSBoZWFkTGF5ZXI7CiAgICAgICAgcHVibGljIEltYWdlIHByb3BMYXllcjsK",
    "ICAgICAgICBwdWJsaWMgSW1hZ2UgbW9vZExheWVyOwogICAgICAgIHB1YmxpYyBCdXR0b24gc2Vh",
    "dEJ1dHRvbjsKICAgICAgICBwdWJsaWMgVGV4dE1lc2hQcm9VR1VJIHNlYXRMYWJlbDsKICAgICAg",
    "ICBwdWJsaWMgUmVjcnVpdEluc3RhbmNlIEJvdW5kIHsgZ2V0OyBwcml2YXRlIHNldDsgfQogICAg",
    "ICAgIC8vIHRpcDogZHJhZnQtY2FwLWhpcmUg4oCUIGJvdW5kUmVjcnVpdCBzdGF5cyBkZWNsYXJl",
    "ZCBvbiBQYXBlckRvbGxTZWF0Vmlldy4gUGV3U2VhdEhvdmVySGlnaGxpZ2h0LmJvdW5kUmVjcnVp",
    "dCBpcyBhIGRpZmZlcmVudCBjbGFzcy4gU2VhdHMgYXJlIG5ldmVyIGxvY2tlZCBieSBkcmFmdCBj",
    "YXAuCiAgICAgICAgUmVjcnVpdEluc3RhbmNlIGJvdW5kUmVjcnVpdDsKICAgICAgICAvLy8gPHN1",
    "bW1hcnk+dGlwOiBjaHVyY2gtc2VsZWN0LWRvY2sg4oCUIHBldyBpbmRleCBrZXB0IHNvIGRvY2sg",
    "cmVmbG93IG5ldmVyIHJlYnVpbGRzIHNlYXRzLjwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgaW50",
    "IFNlYXRJbmRleCB7IGdldDsgcHJpdmF0ZSBzZXQ7IH0gPSAtMTsKCiAgICAgICAgc3RhdGljIGJv",
    "b2wgX2xvZ2dlZEZpcnN0QmluZDsKCiAgICAgICAgcHVibGljIHZvaWQgUmVtZW1iZXJTZWF0SW5k",
    "ZXgoaW50IHNlYXRJbmRleCkKICAgICAgICB7CiAgICAgICAgICAgIFNlYXRJbmRleCA9IHNlYXRJ",
    "bmRleDsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT5MZWdhY3k6IGxlZnQtY2xpY2sg",
    "PSBzZWxlY3QuIFByZWZlciB0aGUgaG92ZXIvUk1CIG92ZXJsb2FkLjwvc3VtbWFyeT4KICAgICAg",
    "ICBwdWJsaWMgdm9pZCBCaW5kKFJlY3J1aXRJbnN0YW5jZSByZWNydWl0LCBTeXN0ZW0uQWN0aW9u",
    "PFJlY3J1aXRJbnN0YW5jZT4gb25DbGljaykgPT4KICAgICAgICAgICAgQmluZCgKICAgICAgICAg",
    "ICAgICAgIHJlY3J1aXQsCiAgICAgICAgICAgICAgICBvbkxlZnRDbGljazogKCkgPT4gb25DbGlj",
    "az8uSW52b2tlKHJlY3J1aXQpLAogICAgICAgICAgICAgICAgb25Ib3ZlcjogbnVsbCwKICAgICAg",
    "ICAgICAgICAgIG9uUmlnaHRDbGljazogKCkgPT4gb25DbGljaz8uSW52b2tlKHJlY3J1aXQpKTsK",
    "CiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyBIb3ZlciDihpIgdW5pdCBpbmZvIChu",
    "byBsb2NrKS4gTE1CIOKGkiBzZWxlY3QuIFJNQiDihpIgZGVzZWxlY3QuCiAgICAgICAgLy8vIDwv",
    "c3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5kKAogICAgICAgICAgICBSZWNydWl0SW5z",
    "dGFuY2UgcmVjcnVpdCwKICAgICAgICAgICAgQWN0aW9uIG9uTGVmdENsaWNrLAogICAgICAgICAg",
    "ICBBY3Rpb24gb25Ib3ZlciwKICAgICAgICAgICAgQWN0aW9uIG9uUmlnaHRDbGljaykKICAgICAg",
    "ICAgICAgPT4gQmluZChyZWNydWl0LCBvbkxlZnRDbGljaywgb25Ib3Zlciwgb25SaWdodENsaWNr",
    "LCB1c2VMaWJyYXJ5QXJ0OiB0cnVlKTsKCiAgICAgICAgLy8vIDxwYXJhbSBuYW1lPSJ1c2VMaWJy",
    "YXJ5QXJ0Ij4KICAgICAgICAvLy8gRmFsc2UgPSBjaHVyY2ggcGV3czogY2FsbGVyIHBhaW50cyBC",
    "T0RZIHZpYSBDbGFzc1Nwcml0ZVBvb2wgLyBTdGFnZUxheW91dCBhc3NpZ24tZ3VpZGUKICAgICAg",
    "ICAvLy8gdGhlbiBvcHRpb25hbCBGQUNFIG92ZXJsYXkgdmlhIEFwcGx5RmFjZU92ZXJsYXkgKFRh",
    "YiA1KS4gTmV2ZXIgZmFjZS1hcy1ib2R5LgogICAgICAgIC8vLyA8L3BhcmFtPgogICAgICAgIHB1",
    "YmxpYyB2b2lkIEJpbmQoCiAgICAgICAgICAgIFJlY3J1aXRJbnN0YW5jZSByZWNydWl0LAogICAg",
    "ICAgICAgICBBY3Rpb24gb25MZWZ0Q2xpY2ssCiAgICAgICAgICAgIEFjdGlvbiBvbkhvdmVyLAog",
    "ICAgICAgICAgICBBY3Rpb24gb25SaWdodENsaWNrLAogICAgICAgICAgICBib29sIHVzZUxpYnJh",
    "cnlBcnQpCiAgICAgICAgewogICAgICAgICAgICBCb3VuZCA9IHJlY3J1aXQ7CiAgICAgICAgICAg",
    "IGJvdW5kUmVjcnVpdCA9IHJlY3J1aXQ7CiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVN",
    "b2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVOb25Nb2R1bGFySW1hZ2VzKGxheWVycyk7",
    "CgogICAgICAgICAgICBpZiAocmVjcnVpdCAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICBpZiAocmVjcnVpdC5hcHBlYXJhbmNlID09IG51bGwgJiYgdXNlTGlicmFyeUFydCkK",
    "ICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgbGliID0gVG93bnNmb2xr",
    "VmlzdWFsQXBwbGllci5MaWJyYXJ5OwogICAgICAgICAgICAgICAgICAgIHJlY3J1aXQuYXBwZWFy",
    "YW5jZSA9IFRvd25zZm9sa0FwcGVhcmFuY2UuR2VuZXJhdGUoCiAgICAgICAgICAgICAgICAgICAg",
    "ICAgIHJlY3J1aXQudW5pdFR5cGUsIHJlY3J1aXQudW5pdElELCByZWNydWl0LnBld1NlYXRJbmRl",
    "eCwgbGliKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIHJlY3J1aXQuYXBwZWFy",
    "YW5jZT8uQmluZFNlYXRTYWx0KHJlY3J1aXQucGV3U2VhdEluZGV4KTsKICAgICAgICAgICAgfQoK",
    "ICAgICAgICAgICAgaWYgKHVzZUxpYnJhcnlBcnQpCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuQXBwbHkocmVjcnVpdD8uYXBwZWFyYW5jZSwgbGF5",
    "ZXJzLCByZWNydWl0KTsKICAgICAgICAgICAgfQogICAgICAgICAgICBlbHNlCiAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSAhPSBudWxsKQogICAgICAgICAgICAg",
    "ICAgewogICAgICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IG51bGw7CiAgICAg",
    "ICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuY29sb3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBm",
    "LCAwLjA5ZiwgMC40MGYpOwogICAgICAgICAgICAgICAgICAgIGxheWVycy5ib2R5LmVuYWJsZWQg",
    "PSB0cnVlOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgaWYgKGxheWVycy5vdXRm",
    "aXQgIT0gbnVsbCkgeyBsYXllcnMub3V0Zml0LnNwcml0ZSA9IG51bGw7IGxheWVycy5vdXRmaXQu",
    "ZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgICAgICBpZiAobGF5ZXJzLmhlYWQgIT0gbnVs",
    "bCkgeyBsYXllcnMuaGVhZC5zcHJpdGUgPSBudWxsOyBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFs",
    "c2U7IH0KICAgICAgICAgICAgICAgIGlmIChsYXllcnMucHJvcCAhPSBudWxsKSB7IGxheWVycy5w",
    "cm9wLnNwcml0ZSA9IG51bGw7IGxheWVycy5wcm9wLmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAg",
    "ICAgICB9CgogICAgICAgICAgICBpZiAoIV9sb2dnZWRGaXJzdEJpbmQgJiYgcmVjcnVpdCAhPSBu",
    "dWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBfbG9nZ2VkRmlyc3RCaW5kID0gdHJ1",
    "ZTsKICAgICAgICAgICAgICAgIHN0cmluZyBib2R5TmFtZSA9IGxheWVycy5ib2R5ICE9IG51bGwg",
    "JiYgbGF5ZXJzLmJvZHkuc3ByaXRlICE9IG51bGwKICAgICAgICAgICAgICAgICAgICA/IGxheWVy",
    "cy5ib2R5LnNwcml0ZS5uYW1lIDogIk5VTEwiOwogICAgICAgICAgICAgICAgRGVidWcuTG9nKAog",
    "ICAgICAgICAgICAgICAgICAgICQiW0RlbW9uS25pZ2h0XSBGaXJzdCBwZXcgQmluZCAne3JlY3J1",
    "aXQuY2hhcmFjdGVyTmFtZX0nIHVzZUxpYnJhcnlBcnQ9e3VzZUxpYnJhcnlBcnR9IGJvZHk9e2Jv",
    "ZHlOYW1lfSIpOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAobW9vZExheWVyICE9IG51",
    "bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIG1vb2RMYXllci5zcHJpdGUgPSByZWNy",
    "dWl0ICE9IG51bGwgPyByZWNydWl0Lm1vb2RPdmVybGF5U3ByaXRlIDogbnVsbDsKICAgICAgICAg",
    "ICAgICAgIG1vb2RMYXllci5lbmFibGVkID0gcmVjcnVpdCAhPSBudWxsICYmIHJlY3J1aXQubW9v",
    "ZE92ZXJsYXlTcHJpdGUgIT0gbnVsbDsKICAgICAgICAgICAgICAgIG1vb2RMYXllci50cmFuc2Zv",
    "cm0uU2V0QXNMYXN0U2libGluZygpOwogICAgICAgICAgICB9CgogICAgICAgICAgICBpZiAoc2Vh",
    "dExhYmVsICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGJvb2wgaGFzQXJ0",
    "ID0gbGF5ZXJzLmJvZHkgIT0gbnVsbCAmJiBsYXllcnMuYm9keS5zcHJpdGUgIT0gbnVsbDsKICAg",
    "ICAgICAgICAgICAgIGlmIChyZWNydWl0ICE9IG51bGwgJiYgcmVjcnVpdC5pc1NpcmVuRW5jaGFu",
    "dHJlc3MpIHNlYXRMYWJlbC50ZXh0ID0gIuKZqiI7CiAgICAgICAgICAgICAgICBlbHNlIGlmICgh",
    "aGFzQXJ0ICYmIHJlY3J1aXQgIT0gbnVsbCkgc2VhdExhYmVsLnRleHQgPSByZWNydWl0LnVuaXRU",
    "eXBlLlRvU3RyaW5nKClbLi4xXTsKICAgICAgICAgICAgICAgIGVsc2Ugc2VhdExhYmVsLnRleHQg",
    "PSAiIjsKICAgICAgICAgICAgICAgIGlmIChyZWNydWl0ICE9IG51bGwgJiYgcmVjcnVpdC5oYXNT",
    "cG9uc29yc0VkZ2UpCiAgICAgICAgICAgICAgICAgICAgc2VhdExhYmVsLnRleHQgPSBzdHJpbmcu",
    "SXNOdWxsT3JFbXB0eShzZWF0TGFiZWwudGV4dCkgPyAi4piFIFZBTE9SIiA6IHNlYXRMYWJlbC50",
    "ZXh0ICsgIiDimIUiOwogICAgICAgICAgICAgICAgaWYgKHJlY3J1aXQgIT0gbnVsbCAmJiBEcmFm",
    "dENhcFJld2FyZHMuSXNCb3VudHlTZWF0KHJlY3J1aXQpKQogICAgICAgICAgICAgICAgICAgIHNl",
    "YXRMYWJlbC50ZXh0ID0gc3RyaW5nLklzTnVsbE9yRW1wdHkoc2VhdExhYmVsLnRleHQpID8gIisx",
    "MDBnIiA6IHNlYXRMYWJlbC50ZXh0ICsgIiArMTAwZyI7CiAgICAgICAgICAgIH0KCiAgICAgICAg",
    "ICAgIGlmIChyZWNydWl0ICE9IG51bGwgJiYgcmVjcnVpdC5Jc01lbGVlU3R1Y2tJbkJhY2tSb3cg",
    "JiYgc2VhdExhYmVsICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHNlYXRM",
    "YWJlbC5jb2xvciA9IG5ldyBDb2xvcigxZiwgMC43MmYsIDAuMmYpOwogICAgICAgICAgICAgICAg",
    "aWYgKHN0cmluZy5Jc051bGxPckVtcHR5KHNlYXRMYWJlbC50ZXh0KSkgc2VhdExhYmVsLnRleHQg",
    "PSAiISI7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZWxzZSBpZiAoc2VhdExhYmVsICE9IG51",
    "bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGlmIChib3VuZFJlY3J1aXQgIT0gbnVs",
    "bCAmJiBEcmFmdENhcFJld2FyZHMuSXNCb3VudHlTZWF0KGJvdW5kUmVjcnVpdCkpCiAgICAgICAg",
    "ICAgICAgICAgICAgc2VhdExhYmVsLmNvbG9yID0gbmV3IENvbG9yKDFmLCAwLjg0ZiwgMC4yMmYp",
    "OwogICAgICAgICAgICAgICAgZWxzZQogICAgICAgICAgICAgICAgICAgIHNlYXRMYWJlbC5jb2xv",
    "ciA9IG5ldyBDb2xvcigwLjk1ZiwgMC45ZiwgMC44Zik7CiAgICAgICAgICAgIH0KCiAgICAgICAg",
    "ICAgIGlmIChzZWF0QnV0dG9uID09IG51bGwpIHNlYXRCdXR0b24gPSBHZXRDb21wb25lbnQ8QnV0",
    "dG9uPigpID8/IGdhbWVPYmplY3QuQWRkQ29tcG9uZW50PEJ1dHRvbj4oKTsKICAgICAgICAgICAg",
    "c2VhdEJ1dHRvbi5pbnRlcmFjdGFibGUgPSB0cnVlOwogICAgICAgICAgICBpZiAoc2VhdEJ1dHRv",
    "bi50YXJnZXRHcmFwaGljID09IG51bGwgJiYgbGF5ZXJzLmJvZHkgIT0gbnVsbCkKICAgICAgICAg",
    "ICAgICAgIHNlYXRCdXR0b24udGFyZ2V0R3JhcGhpYyA9IGxheWVycy5ib2R5OwogICAgICAgICAg",
    "ICAvLyBObyBDb2xvclRpbnQgd2FzaCDigJQgUGV3U2VhdEhvdmVySGlnaGxpZ2h0IGRyYXdzIGFu",
    "IG91dGxpbmUgc28gYXJ0IHN0YXlzIHJlYWRhYmxlLgogICAgICAgICAgICBzZWF0QnV0dG9uLnRy",
    "YW5zaXRpb24gPSBTZWxlY3RhYmxlLlRyYW5zaXRpb24uTm9uZTsKICAgICAgICAgICAgc2VhdEJ1",
    "dHRvbi5vbkNsaWNrLlJlbW92ZUFsbExpc3RlbmVycygpOwogICAgICAgICAgICBpZiAob25MZWZ0",
    "Q2xpY2sgIT0gbnVsbCkKICAgICAgICAgICAgICAgIHNlYXRCdXR0b24ub25DbGljay5BZGRMaXN0",
    "ZW5lcigoKSA9PiBvbkxlZnRDbGljaygpKTsKCiAgICAgICAgICAgIFBld1NlYXRIb3ZlckhpZ2hs",
    "aWdodC5FbnN1cmUoCiAgICAgICAgICAgICAgICBnYW1lT2JqZWN0LAogICAgICAgICAgICAgICAg",
    "cmVjcnVpdCAhPSBudWxsLAogICAgICAgICAgICAgICAgb25Ib3ZlckluZm86IG9uSG92ZXIsCiAg",
    "ICAgICAgICAgICAgICBvblJpZ2h0Q2xpY2s6IG9uUmlnaHRDbGljayk7CiAgICAgICAgICAgIEdl",
    "dENvbXBvbmVudDxQZXdTZWF0SG92ZXJIaWdobGlnaHQ+KCk/LkJpbmRSZWNydWl0KHJlY3J1aXQp",
    "OwogICAgICAgICAgICBWaWN0b3J5U3RhckJhZGdlLkFwcGx5KHRyYW5zZm9ybSwgcmVjcnVpdCk7",
    "CiAgICAgICAgICAgIEZhdm9yaXRlSGVhcnRCYWRnZS5BcHBseSh0cmFuc2Zvcm0sIHJlY3J1aXQp",
    "OwogICAgICAgICAgICBCb29rbWFya1Bld0JhZGdlLkFwcGx5KHRyYW5zZm9ybSwgcmVjcnVpdCk7",
    "CiAgICAgICAgICAgIFBld0NoYW5nZUV4Y2xhbWF0aW9uQmFkZ2UuQXBwbHkodHJhbnNmb3JtLCBy",
    "ZWNydWl0KTsKCiAgICAgICAgICAgIHZhciBhbmltID0gTW9kdWxhclNwcml0ZUFuaW1hdG9yLkVu",
    "c3VyZU9uKGdhbWVPYmplY3QpOwogICAgICAgICAgICBpZiAodXNlTGlicmFyeUFydCkKICAgICAg",
    "ICAgICAgICAgIGFuaW0/LkNvbmZpZ3VyZVBhcGVyRG9sbCh0aGlzLCByZWNydWl0KTsKICAgICAg",
    "ICAgICAgZWxzZQogICAgICAgICAgICAgICAgYW5pbT8uQ29uZmlndXJlQXNzaWduZWRPbmx5UGFw",
    "ZXJEb2xsKHRoaXMsIHJlY3J1aXQpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PkZv",
    "cmNlIGJvZHkgdG8gU3RhZ2UgUGxhY2VyIC8gVGFiIDQgY2xhc3MtcG9vbCBzcHJpdGUgKG5ldmVy",
    "IGEgVGFiIDUgZmFjZSkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEFwcGx5QXNzaWdu",
    "ZWRCb2R5U3ByaXRlKFNwcml0ZSBzcCkKICAgICAgICB7CiAgICAgICAgICAgIHZhciBsYXllcnMg",
    "PSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVOb25Nb2R1bGFySW1hZ2Vz",
    "KGxheWVycyk7CiAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSA9PSBudWxsKSByZXR1cm47CiAg",
    "ICAgICAgICAgIC8vIFNvZnQtZmFpbDogcmVmdXNlIGZhY2UtcG9vbCBzcHJpdGVzIGFzIGJvZHku",
    "CiAgICAgICAgICAgIGlmIChzcCAhPSBudWxsICYmIExlZ2VuZFBld1BvcnRyYWl0QXBwbGllci5J",
    "c0ZhY2VQb29sU3ByaXRlKHNwKSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgRGVidWcu",
    "TG9nV2FybmluZygiW0RlbW9uS25pZ2h0XSBTb2Z0LWZhaWwgQXBwbHlBc3NpZ25lZEJvZHlTcHJp",
    "dGU6IHJlZnVzaW5nIGZhY2UtcG9vbCBzcHJpdGUgIiArIHNwLm5hbWUpOwogICAgICAgICAgICAg",
    "ICAgc3AgPSBudWxsOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0",
    "ZSA9IHNwOwogICAgICAgICAgICBsYXllcnMuYm9keS5jb2xvciA9IENvbG9yLndoaXRlOwogICAg",
    "ICAgICAgICBsYXllcnMuYm9keS5lbmFibGVkID0gc3AgIT0gbnVsbDsKICAgICAgICAgICAgbGF5",
    "ZXJzLmJvZHkucHJlc2VydmVBc3BlY3QgPSB0cnVlOwogICAgICAgICAgICBpZiAobGF5ZXJzLm91",
    "dGZpdCAhPSBudWxsKSB7IGxheWVycy5vdXRmaXQuc3ByaXRlID0gbnVsbDsgbGF5ZXJzLm91dGZp",
    "dC5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwp",
    "IHsgbGF5ZXJzLnByb3Auc3ByaXRlID0gbnVsbDsgbGF5ZXJzLnByb3AuZW5hYmxlZCA9IGZhbHNl",
    "OyB9CiAgICAgICAgICAgIC8vIEtlZXAgZXhpc3RpbmcgZmFjZSBvdmVybGF5IGlmIGFueSDigJQg",
    "QXBwbHlGYWNlT3ZlcmxheSBzZXRzIEhlYWQgc2VwYXJhdGVseS4KICAgICAgICAgICAgdmFyIGFu",
    "aW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBp",
    "ZiAoYW5pbSAhPSBudWxsKSBhbmltLkxvY2tCb2R5U3ByaXRlKHRydWUpOwogICAgICAgICAgICBH",
    "ZXRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpPy5SZWZyZXNoTGlua0hpZ2hsaWdo",
    "dCgpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PgogICAgICAgIC8vLyBPcHRpb25h",
    "bCBUYWIgNSBmYWNlLW9ubHkgb3ZlcmxheSBvbiBIZWFkLiBOZXZlciB3cml0ZXMgYm9keVNwcml0",
    "ZS4KICAgICAgICAvLy8gU29mdC1mYWlscyBib2R5LXBvb2wgc3ByaXRlcyBhc3NpZ25lZCBhcyBm",
    "YWNlcy4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2b2lkIEFwcGx5RmFj",
    "ZU92ZXJsYXkoU3ByaXRlIGZhY2UpCiAgICAgICAgewogICAgICAgICAgICB2YXIgbGF5ZXJzID0g",
    "RW5zdXJlTW9kdWxhckxheWVycygpOwogICAgICAgICAgICBpZiAobGF5ZXJzLmhlYWQgPT0gbnVs",
    "bCkgcmV0dXJuOwogICAgICAgICAgICBpZiAoZmFjZSAhPSBudWxsICYmIExlZ2VuZFBld1BvcnRy",
    "YWl0QXBwbGllci5Jc0JvZHlQb29sU3ByaXRlKGZhY2UpKQogICAgICAgICAgICB7CiAgICAgICAg",
    "ICAgICAgICBEZWJ1Zy5Mb2dXYXJuaW5nKCJbRGVtb25LbmlnaHRdIFNvZnQtZmFpbCBBcHBseUZh",
    "Y2VPdmVybGF5OiByZWZ1c2luZyBib2R5LXBvb2wgc3ByaXRlICIgKyBmYWNlLm5hbWUpOwogICAg",
    "ICAgICAgICAgICAgZmFjZSA9IG51bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgbGF5ZXJz",
    "LmhlYWQuc3ByaXRlID0gZmFjZTsKICAgICAgICAgICAgbGF5ZXJzLmhlYWQuY29sb3IgPSBDb2xv",
    "ci53aGl0ZTsKICAgICAgICAgICAgbGF5ZXJzLmhlYWQucHJlc2VydmVBc3BlY3QgPSB0cnVlOwog",
    "ICAgICAgICAgICBsYXllcnMuaGVhZC5lbmFibGVkID0gZmFjZSAhPSBudWxsOwogICAgICAgICAg",
    "ICBpZiAoQm91bmQgIT0gbnVsbCkKICAgICAgICAgICAgICAgIEJvdW5kLmhlYWRTcHJpdGUgPSBm",
    "YWNlOwogICAgICAgICAgICBHZXRDb21wb25lbnQ8UGV3U2VhdEhvdmVySGlnaGxpZ2h0PigpPy5S",
    "ZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1tYXJ5PlNv",
    "bGlkIC8gZW1wdHkgc2VhdCDigJQgbm8gbGlicmFyeSBjb3B5Ljwvc3VtbWFyeT4KICAgICAgICBw",
    "dWJsaWMgdm9pZCBDbGVhckJvZHlUb1NvbGlkKCkKICAgICAgICB7CiAgICAgICAgICAgIHZhciBs",
    "YXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAgIEhpZGVOb25Nb2R1bGFy",
    "SW1hZ2VzKGxheWVycyk7CiAgICAgICAgICAgIGlmIChsYXllcnMuYm9keSA9PSBudWxsKSByZXR1",
    "cm47CiAgICAgICAgICAgIGxheWVycy5ib2R5LnNwcml0ZSA9IG51bGw7CiAgICAgICAgICAgIGxh",
    "eWVycy5ib2R5LmNvbG9yID0gbmV3IENvbG9yKDAuMTJmLCAwLjEwZiwgMC4wOWYsIDAuNDBmKTsK",
    "ICAgICAgICAgICAgbGF5ZXJzLmJvZHkuZW5hYmxlZCA9IHRydWU7CiAgICAgICAgICAgIGlmIChs",
    "YXllcnMub3V0Zml0ICE9IG51bGwpIHsgbGF5ZXJzLm91dGZpdC5zcHJpdGUgPSBudWxsOyBsYXll",
    "cnMub3V0Zml0LmVuYWJsZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAobGF5ZXJzLmhlYWQg",
    "IT0gbnVsbCkgeyBsYXllcnMuaGVhZC5zcHJpdGUgPSBudWxsOyBsYXllcnMuaGVhZC5lbmFibGVk",
    "ID0gZmFsc2U7IH0KICAgICAgICAgICAgaWYgKGxheWVycy5wcm9wICE9IG51bGwpIHsgbGF5ZXJz",
    "LnByb3Auc3ByaXRlID0gbnVsbDsgbGF5ZXJzLnByb3AuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAg",
    "ICAgICAgIHZhciBhbmltID0gR2V0Q29tcG9uZW50PE1vZHVsYXJTcHJpdGVBbmltYXRvcj4oKTsK",
    "ICAgICAgICAgICAgaWYgKGFuaW0gIT0gbnVsbCkgYW5pbS5Mb2NrQm9keVNwcml0ZSh0cnVlKTsK",
    "ICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIEJpbmRFbXB0eSgpCiAgICAgICAgewogICAg",
    "ICAgICAgICBCb3VuZCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IG51bGw7CiAg",
    "ICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7CiAgICAgICAgICAg",
    "IGlmIChsYXllcnMuYm9keSAhPSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBs",
    "YXllcnMuYm9keS5zcHJpdGUgPSBudWxsOwogICAgICAgICAgICAgICAgbGF5ZXJzLmJvZHkuY29s",
    "b3IgPSBuZXcgQ29sb3IoMC4xMmYsIDAuMTBmLCAwLjA5ZiwgMC40MGYpOwogICAgICAgICAgICAg",
    "ICAgbGF5ZXJzLmJvZHkuZW5hYmxlZCA9IHRydWU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAg",
    "aWYgKGxheWVycy5vdXRmaXQgIT0gbnVsbCkgbGF5ZXJzLm91dGZpdC5lbmFibGVkID0gZmFsc2U7",
    "CiAgICAgICAgICAgIGlmIChsYXllcnMuaGVhZCAhPSBudWxsKSBsYXllcnMuaGVhZC5lbmFibGVk",
    "ID0gZmFsc2U7CiAgICAgICAgICAgIGlmIChsYXllcnMucHJvcCAhPSBudWxsKSBsYXllcnMucHJv",
    "cC5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGlmIChtb29kTGF5ZXIgIT0gbnVsbCkgbW9v",
    "ZExheWVyLmVuYWJsZWQgPSBmYWxzZTsKICAgICAgICAgICAgaWYgKHNlYXRMYWJlbCAhPSBudWxs",
    "KSBzZWF0TGFiZWwudGV4dCA9ICIiOwogICAgICAgICAgICBWaWN0b3J5U3RhckJhZGdlLkNsZWFy",
    "KHRyYW5zZm9ybSk7CiAgICAgICAgICAgIEZhdm9yaXRlSGVhcnRCYWRnZS5DbGVhcih0cmFuc2Zv",
    "cm0pOwogICAgICAgICAgICBCb29rbWFya1Bld0JhZGdlLkNsZWFyKHRyYW5zZm9ybSk7CiAgICAg",
    "ICAgICAgIFBld0NoYW5nZUV4Y2xhbWF0aW9uQmFkZ2UuQ2xlYXIodHJhbnNmb3JtKTsKICAgICAg",
    "ICAgICAgdmFyIGFuaW0gPSBHZXRDb21wb25lbnQ8TW9kdWxhclNwcml0ZUFuaW1hdG9yPigpOwog",
    "ICAgICAgICAgICBpZiAoYW5pbSAhPSBudWxsKSBhbmltLmVuYWJsZWQgPSBmYWxzZTsKICAgICAg",
    "ICAgICAgaWYgKHNlYXRCdXR0b24gIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgc2VhdEJ1dHRvbi5vbkNsaWNrLlJlbW92ZUFsbExpc3RlbmVycygpOwogICAgICAgICAgICAg",
    "ICAgc2VhdEJ1dHRvbi5pbnRlcmFjdGFibGUgPSBmYWxzZTsKICAgICAgICAgICAgfQogICAgICAg",
    "ICAgICBQZXdTZWF0SG92ZXJIaWdobGlnaHQuRW5zdXJlKGdhbWVPYmplY3QsIGZhbHNlLCBudWxs",
    "LCBudWxsKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBUb3duc2ZvbGtWaXN1YWxBcHBsaWVy",
    "LkxheWVyU2V0IEVuc3VyZU1vZHVsYXJMYXllcnMoKQogICAgICAgIHsKICAgICAgICAgICAgLy8g",
    "TWlncmF0ZSBsZWdhY3kgc2luZ2xlIEltYWdlIG9uIHJvb3Qg4oaSIEJvZHkgY2hpbGQgd2hlbiBu",
    "ZWVkZWQuCiAgICAgICAgICAgIGlmIChib2R5TGF5ZXIgIT0gbnVsbCAmJiBib2R5TGF5ZXIudHJh",
    "bnNmb3JtID09IHRyYW5zZm9ybSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgLy8gS2Vl",
    "cCByZWZlcmVuY2U7IEVuc3VyZUNoaWxkTGF5ZXJzIHdpbGwgY3JlYXRlIG5hbWVkIGNoaWxkcmVu",
    "LgogICAgICAgICAgICAgICAgYm9keUxheWVyID0gbnVsbDsKICAgICAgICAgICAgfQoKICAgICAg",
    "ICAgICAgdmFyIHNldCA9IFRvd25zZm9sa1Zpc3VhbEFwcGxpZXIuRW5zdXJlQ2hpbGRMYXllcnMo",
    "dHJhbnNmb3JtLCBjcmVhdGVJZk1pc3Npbmc6IHRydWUpOwogICAgICAgICAgICBib2R5TGF5ZXIg",
    "PSBzZXQuYm9keTsKICAgICAgICAgICAgb3V0Zml0TGF5ZXIgPSBzZXQub3V0Zml0OwogICAgICAg",
    "ICAgICBoZWFkTGF5ZXIgPSBzZXQuaGVhZDsKICAgICAgICAgICAgcHJvcExheWVyID0gc2V0LnBy",
    "b3A7CgogICAgICAgICAgICAvLyBSb290IEltYWdlIChpZiBhbnkpIHNob3VsZCBub3QgZmlnaHQg",
    "d2l0aCBsYXllcmVkIGNoaWxkcmVuLgogICAgICAgICAgICB2YXIgcm9vdEltZyA9IEdldENvbXBv",
    "bmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgaWYgKHJvb3RJbWcgIT0gbnVsbCAmJiByb290SW1n",
    "ICE9IGJvZHlMYXllcikKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcm9vdEltZy5zcHJp",
    "dGUgPSBudWxsOwogICAgICAgICAgICAgICAgcm9vdEltZy5jb2xvciA9IG5ldyBDb2xvcigxZiwg",
    "MWYsIDFmLCAwZik7CiAgICAgICAgICAgICAgICByb290SW1nLnJheWNhc3RUYXJnZXQgPSBmYWxz",
    "ZTsKICAgICAgICAgICAgICAgIHJvb3RJbWcuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICB9",
    "CgogICAgICAgICAgICBpZiAoc2VhdEJ1dHRvbiA9PSBudWxsKSBzZWF0QnV0dG9uID0gR2V0Q29t",
    "cG9uZW50PEJ1dHRvbj4oKTsKICAgICAgICAgICAgcmV0dXJuIHNldDsKICAgICAgICB9CgogICAg",
    "ICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gUHJlZmFiIGF2YXRhciBidXR0b25zIG9mdGVu",
    "IGtlZXAgYSBzb2xpZC1jb2xvciBJbWFnZSB0aGF0IHJlYWRzIGFzIHRoZSBvbGQKICAgICAgICAv",
    "Ly8gImJveCIgZXZlbiBhZnRlciBtb2R1bGFyIEJvZHkvT3V0Zml0L0hlYWQgYXJlIGFwcGxpZWQg",
    "4oCUIGhpZGUgdGhvc2UuCiAgICAgICAgLy8vIE5ldmVyIHN0cmlwIHZpY3Rvcnktc3RhciAvIGhv",
    "dmVyLXJpbSBjaHJvbWUgKEJpbmQgY2FuIHJlZnJlc2ggdHdpY2UpLgogICAgICAgIC8vLyA8L3N1",
    "bW1hcnk+CiAgICAgICAgdm9pZCBIaWRlTm9uTW9kdWxhckltYWdlcyhUb3duc2ZvbGtWaXN1YWxB",
    "cHBsaWVyLkxheWVyU2V0IGxheWVycykKICAgICAgICB7CiAgICAgICAgICAgIGZvcmVhY2ggKHZh",
    "ciBpbWcgaW4gR2V0Q29tcG9uZW50c0luQ2hpbGRyZW48SW1hZ2U+KHRydWUpKQogICAgICAgICAg",
    "ICB7CiAgICAgICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIGNvbnRpbnVlOwogICAgICAgICAg",
    "ICAgICAgaWYgKGltZyA9PSBsYXllcnMuYm9keSB8fCBpbWcgPT0gbGF5ZXJzLm91dGZpdCB8fCBp",
    "bWcgPT0gbGF5ZXJzLmhlYWQKICAgICAgICAgICAgICAgICAgICB8fCBpbWcgPT0gbGF5ZXJzLnBy",
    "b3AgfHwgaW1nID09IG1vb2RMYXllcikKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICBpbWcudHlwZSA9IEltYWdlLlR5cGUuU2ltcGxlOwogICAgICAgICAgICAgICAgICAgIGlt",
    "Zy5wcmVzZXJ2ZUFzcGVjdCA9IHRydWU7CiAgICAgICAgICAgICAgICAgICAgY29udGludWU7CiAg",
    "ICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAvLyBWaWN0b3J5IOKYhSBiYWRnZSArIHBl",
    "dyBob3ZlciByaW0gbXVzdCBzdGF5IHZpc2libGUgYWNyb3NzIEJpbmQgcmVmcmVzaGVzLgogICAg",
    "ICAgICAgICAgICAgaWYgKElzUHJvdGVjdGVkU2VhdENocm9tZShpbWcpKQogICAgICAgICAgICAg",
    "ICAgICAgIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgaW1nLnNwcml0ZSA9IG51bGw7CiAgICAg",
    "ICAgICAgICAgICBpbWcuZW5hYmxlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAgaW1nLnJheWNh",
    "c3RUYXJnZXQgPSBmYWxzZTsKICAgICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGlj",
    "IGJvb2wgSXNQcm90ZWN0ZWRTZWF0Q2hyb21lKEltYWdlIGltZykKICAgICAgICB7CiAgICAgICAg",
    "ICAgIGlmIChpbWcgPT0gbnVsbCkgcmV0dXJuIGZhbHNlOwogICAgICAgICAgICBUcmFuc2Zvcm0g",
    "dCA9IGltZy50cmFuc2Zvcm07CiAgICAgICAgICAgIHdoaWxlICh0ICE9IG51bGwpCiAgICAgICAg",
    "ICAgIHsKICAgICAgICAgICAgICAgIHN0cmluZyBuID0gdC5uYW1lOwogICAgICAgICAgICAgICAg",
    "aWYgKG4gPT0gVmljdG9yeVN0YXJCYWRnZS5DaGlsZE5hbWUKICAgICAgICAgICAgICAgICAgICB8",
    "fCBuID09ICJTdGFySWNvbiIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJTdGFyQmciCiAg",
    "ICAgICAgICAgICAgICAgICAgfHwgbiA9PSBGYXZvcml0ZUhlYXJ0QmFkZ2UuQ2hpbGROYW1lCiAg",
    "ICAgICAgICAgICAgICAgICAgfHwgbiA9PSAiSGVhcnRJY29uIgogICAgICAgICAgICAgICAgICAg",
    "IHx8IG4gPT0gQm9va21hcmtQZXdCYWRnZS5DaGlsZE5hbWUKICAgICAgICAgICAgICAgICAgICB8",
    "fCBuID09ICJCb29rbWFya0ljb24iCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9PSBQZXdDaGFu",
    "Z2VFeGNsYW1hdGlvbkJhZGdlLkNoaWxkTmFtZQogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0g",
    "IkV4Y2xhbWF0aW9uSWNvbiIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJQZXdIb3ZlclJp",
    "bSIKICAgICAgICAgICAgICAgICAgICB8fCBuID09ICJSaXZhbHJ5Q292ZXIiCiAgICAgICAgICAg",
    "ICAgICAgICAgfHwgbiA9PSAiRnJpZW5kQ292ZXIiCiAgICAgICAgICAgICAgICAgICAgfHwgbiA9",
    "PSAiU3ByaXRlTGlua091dGxpbmUiKQogICAgICAgICAgICAgICAgICAgIHJldHVybiB0cnVlOwog",
    "ICAgICAgICAgICAgICAgdCA9IHQucGFyZW50OwogICAgICAgICAgICB9CiAgICAgICAgICAgIHJl",
    "dHVybiBmYWxzZTsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT50aXA6IHNvbWVyc2V0",
    "LWdhbWVwbGF5LW92ZXJoYXVsIOKAlCBicmllZiByZWQgcGV3IGdsaW50IHdoZW4gYSB0aGllZiBz",
    "dGVhbHMuPC9zdW1tYXJ5PgogICAgICAgIC8vLyA8c3VtbWFyeT50aXA6IHNlYXR2aWV3LWNvbXBp",
    "bGUtc2NvcGUg4oCUIEZsYXNoVGhpZWZHbGludCBtdXN0IHN0YXkgaW5zaWRlIFBhcGVyRG9sbFNl",
    "YXRWaWV3LCBub3QgTW9kdWxhclNwcml0ZUFuaW1hdG9yLjwvc3VtbWFyeT4KICAgICAgICAvLy8g",
    "PHN1bW1hcnk+dGlwOiBjaHVyY2gtYWxsaWFuY2VzLWRpY2Ug4oCUIHF1aWNrZXIgcmVkIHRoaWVm",
    "IGZsYXNoOyBjaHVyY2ggcGxheXMgb25lIHJhbmRvbSB0aGllZiBhdCBhIHRpbWUuPC9zdW1tYXJ5",
    "PgogICAgICAgIHB1YmxpYyBjb25zdCBmbG9hdCBUaGllZkdsaW50U2Vjb25kcyA9IDAuMTBmOwoK",
    "ICAgICAgICBwdWJsaWMgdm9pZCBGbGFzaFRoaWVmR2xpbnQoKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgU3RvcENvcm91dGluZShuYW1lb2YoVGhpZWZHbGludFJvdXRpbmUpKTsKICAgICAgICAgICAg",
    "U3RhcnRDb3JvdXRpbmUoVGhpZWZHbGludFJvdXRpbmUoKSk7CiAgICAgICAgfQoKICAgICAgICBT",
    "eXN0ZW0uQ29sbGVjdGlvbnMuSUVudW1lcmF0b3IgVGhpZWZHbGludFJvdXRpbmUoKQogICAgICAg",
    "IHsKICAgICAgICAgICAgLy8gTGF5ZXJTZXQgaXMgYSBzdHJ1Y3Q7IGRvIG5vdCBjb21wYXJlIGl0",
    "IHRvIG51bGwuCiAgICAgICAgICAgIHZhciBsYXllcnMgPSBFbnN1cmVNb2R1bGFyTGF5ZXJzKCk7",
    "CiAgICAgICAgICAgIEltYWdlIHRhcmdldCA9IGxheWVycy5ib2R5ICE9IG51bGwgPyBsYXllcnMu",
    "Ym9keSA6IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgaWYgKHRhcmdldCA9PSBu",
    "dWxsKSB5aWVsZCBicmVhazsKICAgICAgICAgICAgQ29sb3Igb3JpZyA9IHRhcmdldC5jb2xvcjsK",
    "ICAgICAgICAgICAgdGFyZ2V0LmNvbG9yID0gbmV3IENvbG9yKDFmLCAwLjE1ZiwgMC4xMmYsIDFm",
    "KTsKICAgICAgICAgICAgeWllbGQgcmV0dXJuIG5ldyBXYWl0Rm9yU2Vjb25kc1JlYWx0aW1lKFRo",
    "aWVmR2xpbnRTZWNvbmRzKTsKICAgICAgICAgICAgaWYgKHRhcmdldCAhPSBudWxsKSB0YXJnZXQu",
    "Y29sb3IgPSBvcmlnOwogICAgICAgIH0KICAgIH0KCiAgICAvLy8gPHN1bW1hcnk+CiAgICAvLy8g",
    "RW1iZWRkZWQgaW4gUGFwZXJEb2xsU2VhdFZpZXcuY3Mgc28gRm9yY2UgU3luYyBhbHdheXMgbGFu",
    "ZHMgdGhlIHR5cGUgd2l0aCBhbgogICAgLy8vIEF0b21pY0NyaXRpY2FsIFVJIGZpbGUuIE5hbWVk",
    "IHRoaW4gTW9ub1NjcmlwdCBhdCBQZXdTZWF0SG92ZXJIaWdobGlnaHQuY3MgYmluZHMgc2NlbmUv",
    "cHJlZmFiIG1fU2NyaXB0LgogICAgLy8vIHRpcDogZml4LWNodXJjaC1yZWNydWl0LWluc3BlY3Qg",
    "4oCUIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8gdGlwOiBmaXgtZ2FtZWxv",
    "b3AtZXhjZXB0aW9uLWNzMDI0NiDigJQgVGlwTGFkZGVyIGNvbXBhbmlvbiAoR2FtZUxvb3AgQ1Mw",
    "MjQ2KTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtY2h1",
    "cmNoLWJhY2tkcm9wLXNlYXRzIOKAlCBUaXBMYWRkZXIgUGFwZXJEb2xsU2VhdFZpZXcgaG9zdCBG",
    "b3JjZU92ZXJ3cml0ZTsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAvLy8gdGlw",
    "OiBmaXgtdGlwZXNjYXBlLXN5bmMtcGFpciDigJQgU3luYytUaXBFc2NhcGUgcGFpciBjb21wYW5p",
    "b247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LXRpcGVz",
    "Y2FwZS1jaGFyZGJwYXRoLWNzMDEyOCDigJQgVGlwRXNjYXBlIENTMDEyOCBjb21wYW5pb247IFNv",
    "ZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgLy8vIHRpcDogZml4LW1lbnVsZXNzLWNz",
    "MTUyNSDigJQgTWVudUxlc3MgQ1MxNTI1IGNvbXBhbmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1",
    "bnRvdWNoZWQuCiAgICAvLy8gdGlwOiBmaXgtY2h1cmNoLW1pc3Npbmctc2NyaXB0cyDigJQgZW1w",
    "dHkgc3R1YiBwcmV2aW91c2x5IOKGkiAicmVmZXJlbmNlZCBzY3JpcHQgKFVua25vd24pIG9uIHRo",
    "aXMgQmVoYXZpb3VyIGlzIG1pc3NpbmchIi4KICAgIC8vLyBIb3Zlci9zZWxlY3QgPSB0aGluIGdv",
    "bGQgb3V0bGluZSBmcmFtZSAobm90IGFuIG9wYXF1ZSBmaWxsKSBzbyB0aGUgYXZhdGFyIHN0YXlz",
    "IHZpc2libGUuCiAgICAvLy8gPC9zdW1tYXJ5PgogICAgW0Rpc2FsbG93TXVsdGlwbGVDb21wb25l",
    "bnRdCiAgICBwdWJsaWMgcGFydGlhbCBjbGFzcyBQZXdTZWF0SG92ZXJIaWdobGlnaHQgOiBNb25v",
    "QmVoYXZpb3VyLCBJUG9pbnRlckVudGVySGFuZGxlciwgSVBvaW50ZXJFeGl0SGFuZGxlciwgSVBv",
    "aW50ZXJDbGlja0hhbmRsZXIKICAgIHsKICAgICAgICBjb25zdCBzdHJpbmcgUmltTmFtZSA9ICJQ",
    "ZXdIb3ZlclJpbSI7CiAgICAgICAgY29uc3Qgc3RyaW5nIFJpdmFscnlDb3Zlck5hbWUgPSAiUml2",
    "YWxyeUNvdmVyIjsKICAgICAgICBjb25zdCBpbnQgT3V0bGluZVRleFNpemUgPSAzMjsKICAgICAg",
    "ICBjb25zdCBpbnQgT3V0bGluZVRoaWNrbmVzcyA9IDM7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5",
    "IFZlY3RvcjMgSG92ZXJTY2FsZSA9IG5ldyBWZWN0b3IzKDEuMDZmLCAxLjA2ZiwgMWYpOwogICAg",
    "ICAgIHN0YXRpYyByZWFkb25seSBDb2xvciBSaW1JZGxlID0gbmV3IENvbG9yKDFmLCAwLjkyZiwg",
    "MC40MGYsIDBmKTsKICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgUmltSG92ZXIgPSBuZXcg",
    "Q29sb3IoMWYsIDAuOTJmLCAwLjM1ZiwgMWYpOwogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xv",
    "ciBSaW1TZWxlY3RlZCA9IG5ldyBDb2xvcigxZiwgMC44MmYsIDAuMjBmLCAxZik7CiAgICAgICAg",
    "Ly8gdGlwOiBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgcHVycGxlIGFscGhhIG91dGxpbmUgdGhh",
    "dCBmb2xsb3dzIHRoZSBib2R5IHNwcml0ZS4KICAgICAgICAvLyB0aXA6IGNodXJjaC1hbGxpYW5j",
    "ZXMtZGljZSDigJQgc2FtZSBwdXJwbGUgcml2YWxyeSAvIG9yYW5nZSBmcmllbmQgcmltcywgcXVp",
    "ZXRlciBhbHBoYS4KICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgUml2YWxyeUNvdmVyQ29s",
    "b3IgPSBuZXcgQ29sb3IoMC41NWYsIDAuMTZmLCAwLjc4ZiwgMC40OGYpOwogICAgICAgIC8vIHRp",
    "cDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIG9yYW5nZSBhbHBoYSBvdXRsaW5lIHRoYXQgZm9s",
    "bG93cyB0aGUgYm9keSBzcHJpdGUuCiAgICAgICAgLy8gdGlwOiBjbGVhbi1vcmFuZ2UtaGlnaGxp",
    "Z2h0IOKAlCBjbGVhbmVyIGFtYmVyLW9yYW5nZSBmcmllbmQgcmltOyBsZXNzIG5lb24gdGhhbiB0",
    "aGUgcHJpb3IgbWFyay4KICAgICAgICBzdGF0aWMgcmVhZG9ubHkgQ29sb3IgRnJpZW5kQ292ZXJD",
    "b2xvciA9IG5ldyBDb2xvcigwLjc4ZiwgMC41MmYsIDAuMjhmLCAwLjQwZik7CiAgICAgICAgY29u",
    "c3Qgc3RyaW5nIEZyaWVuZENvdmVyTmFtZSA9ICJGcmllbmRDb3ZlciI7CiAgICAgICAgY29uc3Qg",
    "c3RyaW5nIFNwcml0ZUxpbmtPdXRsaW5lTmFtZSA9ICJTcHJpdGVMaW5rT3V0bGluZSI7CiAgICAg",
    "ICAgY29uc3QgaW50IEFscGhhT3V0bGluZVJhZGl1cyA9IDE7CiAgICAgICAgY29uc3QgZmxvYXQg",
    "QWxwaGFPcGFxdWUgPSAwLjEyZjsKCiAgICAgICAgc3RhdGljIFNwcml0ZSBzX291dGxpbmVTcHJp",
    "dGU7CiAgICAgICAgc3RhdGljIHJlYWRvbmx5IERpY3Rpb25hcnk8c3RyaW5nLCBTcHJpdGU+IHNf",
    "YWxwaGFPdXRsaW5lcyA9IG5ldyBEaWN0aW9uYXJ5PHN0cmluZywgU3ByaXRlPigpOwoKICAgICAg",
    "ICBJbWFnZSByaW07CiAgICAgICAgSW1hZ2Ugcml2YWxyeUNvdmVyOwogICAgICAgIEltYWdlIGZy",
    "aWVuZENvdmVyOwogICAgICAgIGludCBsYXN0TGlua1NvdXJjZUhhc2g7CiAgICAgICAgVmVjdG9y",
    "MyBiYXNlU2NhbGUgPSBWZWN0b3IzLm9uZTsKICAgICAgICBib29sIGhvdmVyaW5nOwogICAgICAg",
    "IGJvb2wgbWVudUxvY2tlZDsKICAgICAgICBib29sIGtleWJvYXJkRm9jdXNlZDsKICAgICAgICBi",
    "b29sIG9jY3VwaWVkID0gdHJ1ZTsKICAgICAgICBib29sIHJpdmFscnlDb3ZlcmVkOwogICAgICAg",
    "IGJvb2wgZnJpZW5kQ292ZXJlZDsKICAgICAgICBSZWNydWl0SW5zdGFuY2UgYm91bmRSZWNydWl0",
    "OwogICAgICAgIEFjdGlvbiBvbkhvdmVySW5mbzsKICAgICAgICBBY3Rpb24gb25SaWdodENsaWNr",
    "OwoKICAgICAgICBwdWJsaWMgc3RhdGljIFBld1NlYXRIb3ZlckhpZ2hsaWdodCBFbnN1cmUoCiAg",
    "ICAgICAgICAgIEdhbWVPYmplY3QgZ28sCiAgICAgICAgICAgIGJvb2wgaXNPY2N1cGllZCwKICAg",
    "ICAgICAgICAgQWN0aW9uIG9uSG92ZXJJbmZvID0gbnVsbCwKICAgICAgICAgICAgQWN0aW9uIG9u",
    "UmlnaHRDbGljayA9IG51bGwpCiAgICAgICAgewogICAgICAgICAgICBpZiAoZ28gPT0gbnVsbCkg",
    "cmV0dXJuIG51bGw7CiAgICAgICAgICAgIHZhciBoID0gZ28uR2V0Q29tcG9uZW50PFBld1NlYXRI",
    "b3ZlckhpZ2hsaWdodD4oKTsKICAgICAgICAgICAgaWYgKGggPT0gbnVsbCkgaCA9IGdvLkFkZENv",
    "bXBvbmVudDxQZXdTZWF0SG92ZXJIaWdobGlnaHQ+KCk7CiAgICAgICAgICAgIGguQ29uZmlndXJl",
    "KGlzT2NjdXBpZWQsIG9uSG92ZXJJbmZvLCBvblJpZ2h0Q2xpY2spOwogICAgICAgICAgICByZXR1",
    "cm4gaDsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyB2b2lkIENvbmZpZ3VyZShib29sIGlzT2Nj",
    "dXBpZWQsIEFjdGlvbiBvbkhvdmVySW5mbyA9IG51bGwsIEFjdGlvbiBvblJpZ2h0Q2xpY2sgPSBu",
    "dWxsKQogICAgICAgIHsKICAgICAgICAgICAgb2NjdXBpZWQgPSBpc09jY3VwaWVkOwogICAgICAg",
    "ICAgICB0aGlzLm9uSG92ZXJJbmZvID0gb25Ib3ZlckluZm87CiAgICAgICAgICAgIHRoaXMub25S",
    "aWdodENsaWNrID0gb25SaWdodENsaWNrOwogICAgICAgICAgICBpZiAoIWhvdmVyaW5nICYmICFt",
    "ZW51TG9ja2VkICYmICFrZXlib2FyZEZvY3VzZWQpIGJhc2VTY2FsZSA9IHRyYW5zZm9ybS5sb2Nh",
    "bFNjYWxlOwogICAgICAgICAgICBFbnN1cmVSaW0oKTsKICAgICAgICAgICAgQXBwbHlWaXN1YWwo",
    "KTsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCkKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgaG92ZXJpbmcgPSBmYWxzZTsKICAgICAgICAgICAgICAgIG1lbnVMb2NrZWQgPSBmYWxzZTsK",
    "ICAgICAgICAgICAgICAgIGtleWJvYXJkRm9jdXNlZCA9IGZhbHNlOwogICAgICAgICAgICAgICAg",
    "cml2YWxyeUNvdmVyZWQgPSBmYWxzZTsKICAgICAgICAgICAgICAgIGZyaWVuZENvdmVyZWQgPSBm",
    "YWxzZTsKICAgICAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IG51bGw7CiAgICAgICAgICAgICAg",
    "ICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IGJhc2VTY2FsZTsKICAgICAgICAgICAgICAgIEFwcGx5",
    "Uml2YWxyeUNvdmVyKCk7CiAgICAgICAgICAgICAgICBBcHBseUZyaWVuZENvdmVyKCk7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT50aXA6IHJpdmFscnktaGln",
    "aGxpZ2h0IOKAlCBjaHVyY2gvd2FyYmFuZCB2aWV3cyByZW1lbWJlciB3aG8gdGhpcyBjaHJvbWUg",
    "YmVsb25ncyB0by48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQmluZFJlY3J1aXQoUmVj",
    "cnVpdEluc3RhbmNlIHJlY3J1aXQpCiAgICAgICAgewogICAgICAgICAgICBib3VuZFJlY3J1aXQg",
    "PSByZWNydWl0OwogICAgICAgICAgICBSZWZyZXNoTGlua0hpZ2hsaWdodCgpOwogICAgICAgIH0K",
    "CiAgICAgICAgcHVibGljIFJlY3J1aXRJbnN0YW5jZSBCb3VuZFJlY3J1aXQgPT4gYm91bmRSZWNy",
    "dWl0OwoKICAgICAgICAvLy8gPHN1bW1hcnk+CiAgICAgICAgLy8vIHRpcDogc3ByaXRlLWh1Zy1o",
    "aWdobGlnaHQg4oCUIHB1cnBsZSBhbHBoYSBvdXRsaW5lIHRoYXQgaHVncyB0aGUgYm9keSBzcHJp",
    "dGUgd2hpbGUKICAgICAgICAvLy8gdGhpcyB1bml0IGlzIGEgbGl2ZSByaXZhbCBvZiB0aGUgc2Vs",
    "ZWN0ZWQgY2h1cmNoIG9yIHdhcmJhbmQgdW5pdC4gTm8gcGV3LXJlY3RhbmdsZSBib3guCiAgICAg",
    "ICAgLy8vIFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgIC8vLyA8L3N1bW1h",
    "cnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0Uml2YWxyeUNvdmVyKGJvb2wgY292ZXJlZCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIHJpdmFscnlDb3ZlcmVkID0gY292ZXJlZCAmJiBvY2N1cGllZDsK",
    "ICAgICAgICAgICAgaWYgKHJpdmFscnlDb3ZlcmVkKSBmcmllbmRDb3ZlcmVkID0gZmFsc2U7CiAg",
    "ICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292",
    "ZXIoKTsKICAgICAgICB9CgogICAgICAgIHB1YmxpYyBib29sIElzUml2YWxyeUNvdmVyZWQgPT4g",
    "cml2YWxyeUNvdmVyZWQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8gdGlwOiBu",
    "ZWdvdGlhdGUtYnJpYmUgLyBzcHJpdGUtaHVnLWhpZ2hsaWdodCDigJQgb3JhbmdlIGFscGhhIG91",
    "dGxpbmUgdGhhdCBodWdzIHRoZSBib2R5IHNwcml0ZS4KICAgICAgICAvLy8gdGlwOiBjbGVhbi1v",
    "cmFuZ2UtaGlnaGxpZ2h0IOKAlCBxdWlldGVyIGNsZWFuZXIgb3JhbmdlIHJpbSBhcm91bmQgdGhl",
    "IHNwcml0ZSwgbm90IGEgZmlsbGVkIGJveC4KICAgICAgICAvLy8gUml2YWwgcHVycGxlIHdpbnMg",
    "aWYgYm90aCB3b3VsZCBhcHBseS4gTm8gcGV3LXJlY3RhbmdsZSBib3guCiAgICAgICAgLy8vIDwv",
    "c3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBTZXRGcmllbmRDb3Zlcihib29sIGNvdmVyZWQp",
    "CiAgICAgICAgewogICAgICAgICAgICBmcmllbmRDb3ZlcmVkID0gY292ZXJlZCAmJiBvY2N1cGll",
    "ZCAmJiAhcml2YWxyeUNvdmVyZWQ7CiAgICAgICAgICAgIEFwcGx5RnJpZW5kQ292ZXIoKTsKICAg",
    "ICAgICB9CgogICAgICAgIHB1YmxpYyBib29sIElzRnJpZW5kQ292ZXJlZCA9PiBmcmllbmRDb3Zl",
    "cmVkOwoKICAgICAgICAvLy8gPHN1bW1hcnk+UmVidWlsZCByaXZhbHJ5L2ZyaWVuZCBhcnQgYWZ0",
    "ZXIgdGhlIGJvZHkgb3IgZmFjZSBzcHJpdGUgY2hhbmdlcy48L3N1bW1hcnk+CiAgICAgICAgcHVi",
    "bGljIHZvaWQgUmVmcmVzaExpbmtIaWdobGlnaHQoKQogICAgICAgIHsKICAgICAgICAgICAgbGFz",
    "dExpbmtTb3VyY2VIYXNoID0gMDsKICAgICAgICAgICAgQXBwbHlSaXZhbHJ5Q292ZXIoKTsKICAg",
    "ICAgICAgICAgQXBwbHlGcmllbmRDb3ZlcigpOwogICAgICAgIH0KCiAgICAgICAgLy8vIDxzdW1t",
    "YXJ5PktlZXAgcGV3L2F2YXRhciBoaWdobGlnaHQgd2hpbGUgdGhlIExNQiB1bml0IHN0YXRzIG1l",
    "bnUgaXMgb3Blbi48L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgU2V0TWVudUxvY2tlZChi",
    "b29sIGxvY2tlZCkKICAgICAgICB7CiAgICAgICAgICAgIG1lbnVMb2NrZWQgPSBsb2NrZWQgJiYg",
    "b2NjdXBpZWQ7CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgfQoKICAgICAgICBw",
    "dWJsaWMgYm9vbCBJc01lbnVMb2NrZWQgPT4gbWVudUxvY2tlZDsKCiAgICAgICAgLy8vIDxzdW1t",
    "YXJ5PgogICAgICAgIC8vLyB0aXA6IGtleWJvYXJkLXNlbGVjdG9yIOKAlCBXQVNEL2Fycm93cyBt",
    "b3ZlIHBldyBmb2N1cyAobW91c2UgaG92ZXIgc3RpbGwgd29ya3MpLgogICAgICAgIC8vLyBTb2Z0",
    "UHJvbW90ZSBQZXJzaXN0IHVudG91Y2hlZC4KICAgICAgICAvLy8gPC9zdW1tYXJ5PgogICAgICAg",
    "IHB1YmxpYyB2b2lkIFNldEtleWJvYXJkRm9jdXNlZChib29sIGZvY3VzZWQpCiAgICAgICAgewog",
    "ICAgICAgICAgICBrZXlib2FyZEZvY3VzZWQgPSBmb2N1c2VkICYmIG9jY3VwaWVkOwogICAgICAg",
    "ICAgICBBcHBseVZpc3VhbCgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIGJvb2wgSXNLZXli",
    "b2FyZEZvY3VzZWQgPT4ga2V5Ym9hcmRGb2N1c2VkOwoKICAgICAgICBwdWJsaWMgYm9vbCBJc0hv",
    "dmVyaW5nID0+IGhvdmVyaW5nOwoKICAgICAgICBib29sIENhblJlb3JkZXJTZWF0U2libGluZ3Mo",
    "KQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFpc0FjdGl2ZUFuZEVuYWJsZWQpIHJldHVybiBm",
    "YWxzZTsKICAgICAgICAgICAgaWYgKCFnYW1lT2JqZWN0LmFjdGl2ZUluSGllcmFyY2h5KSByZXR1",
    "cm4gZmFsc2U7CiAgICAgICAgICAgIFRyYW5zZm9ybSBwID0gdHJhbnNmb3JtLnBhcmVudDsKICAg",
    "ICAgICAgICAgaWYgKHAgIT0gbnVsbCAmJiAhcC5nYW1lT2JqZWN0LmFjdGl2ZUluSGllcmFyY2h5",
    "KSByZXR1cm4gZmFsc2U7CiAgICAgICAgICAgIHJldHVybiB0cnVlOwogICAgICAgIH0KCiAgICAg",
    "ICAgdm9pZCBFbnN1cmVSaW0oKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHJpbSA9PSBudWxs",
    "KQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgZXhpc3RpbmcgPSB0cmFuc2Zvcm0u",
    "RmluZChSaW1OYW1lKTsKICAgICAgICAgICAgICAgIGlmIChleGlzdGluZyAhPSBudWxsKQogICAg",
    "ICAgICAgICAgICAgICAgIHJpbSA9IGV4aXN0aW5nLkdldENvbXBvbmVudDxJbWFnZT4oKTsKICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICBpZiAocmltID09IG51bGwpCiAgICAgICAgICAgIHsKICAg",
    "ICAgICAgICAgICAgIHZhciBnbyA9IG5ldyBHYW1lT2JqZWN0KFJpbU5hbWUsIHR5cGVvZihSZWN0",
    "VHJhbnNmb3JtKSwgdHlwZW9mKEltYWdlKSk7CiAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0u",
    "U2V0UGFyZW50KHRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAgICAgICAgICAgLy8gQmVoaW5kIGJv",
    "ZHkgYXJ0OiBib3JkZXIgc2l0cyBpbiB0aGUgNnB4IGhhbG8gb3V0c2lkZSB0aGUgc3ByaXRlIHJl",
    "Y3QuCiAgICAgICAgICAgICAgICBnby50cmFuc2Zvcm0uU2V0QXNGaXJzdFNpYmxpbmcoKTsKICAg",
    "ICAgICAgICAgICAgIHZhciBydCA9IGdvLkdldENvbXBvbmVudDxSZWN0VHJhbnNmb3JtPigpOwog",
    "ICAgICAgICAgICAgICAgcnQuYW5jaG9yTWluID0gVmVjdG9yMi56ZXJvOwogICAgICAgICAgICAg",
    "ICAgcnQuYW5jaG9yTWF4ID0gVmVjdG9yMi5vbmU7CiAgICAgICAgICAgICAgICBydC5vZmZzZXRN",
    "aW4gPSBuZXcgVmVjdG9yMigtNmYsIC02Zik7CiAgICAgICAgICAgICAgICBydC5vZmZzZXRNYXgg",
    "PSBuZXcgVmVjdG9yMig2ZiwgNmYpOwogICAgICAgICAgICAgICAgcmltID0gZ28uR2V0Q29tcG9u",
    "ZW50PEltYWdlPigpOwogICAgICAgICAgICB9CgogICAgICAgICAgICAvLyBVcGdyYWRlIGxlZ2Fj",
    "eSBzb2xpZC1maWxsIHJpbXMg4oaSIHNsaWNlZCBvdXRsaW5lICh0cmFuc3BhcmVudCBjZW50ZXIp",
    "LgogICAgICAgICAgICBBcHBseU91dGxpbmVTdHlsZShyaW0pOwogICAgICAgICAgICByaW0uZW5h",
    "YmxlZCA9IG9jY3VwaWVkOwogICAgICAgICAgICByaW0ucmF5Y2FzdFRhcmdldCA9IGZhbHNlOwog",
    "ICAgICAgICAgICBpZiAocmltLmNvbG9yLmEgPiAwLjAxZiAmJiAhaG92ZXJpbmcgJiYgIW1lbnVM",
    "b2NrZWQgJiYgIWtleWJvYXJkRm9jdXNlZCkKICAgICAgICAgICAgICAgIHJpbS5jb2xvciA9IFJp",
    "bUlkbGU7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgdm9pZCBBcHBseU91dGxpbmVTdHlsZShJ",
    "bWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIHJldHVybjsK",
    "ICAgICAgICAgICAgaW1nLnNwcml0ZSA9IEdldE91dGxpbmVTcHJpdGUoKTsKICAgICAgICAgICAg",
    "aW1nLnR5cGUgPSBJbWFnZS5UeXBlLlNsaWNlZDsKICAgICAgICAgICAgaW1nLnByZXNlcnZlQXNw",
    "ZWN0ID0gZmFsc2U7CiAgICAgICAgICAgIGltZy5maWxsQ2VudGVyID0gZmFsc2U7IC8vIGJlbHQt",
    "YW5kLXN1c3BlbmRlcnM6IG5ldmVyIHBhaW50IG9wYXF1ZSBjZW50ZXIKICAgICAgICAgICAgaW1n",
    "LnBpeGVsc1BlclVuaXRNdWx0aXBsaWVyID0gMWY7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1",
    "bW1hcnk+UnVudGltZSA5LXNsaWNlIHdoaXRlIGJvcmRlcjsgdGludGVkIHZpYSBJbWFnZS5jb2xv",
    "ci4gQ2VudGVyIHN0YXlzIGNsZWFyLjwvc3VtbWFyeT4KICAgICAgICBzdGF0aWMgU3ByaXRlIEdl",
    "dE91dGxpbmVTcHJpdGUoKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNfb3V0bGluZVNwcml0",
    "ZSAhPSBudWxsKSByZXR1cm4gc19vdXRsaW5lU3ByaXRlOwoKICAgICAgICAgICAgdmFyIHRleCA9",
    "IG5ldyBUZXh0dXJlMkQoT3V0bGluZVRleFNpemUsIE91dGxpbmVUZXhTaXplLCBUZXh0dXJlRm9y",
    "bWF0LlJHQkEzMiwgZmFsc2UpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIG5hbWUgPSAi",
    "UGV3SG92ZXJPdXRsaW5lVGV4IiwKICAgICAgICAgICAgICAgIGZpbHRlck1vZGUgPSBGaWx0ZXJN",
    "b2RlLkJpbGluZWFyLAogICAgICAgICAgICAgICAgd3JhcE1vZGUgPSBUZXh0dXJlV3JhcE1vZGUu",
    "Q2xhbXAsCiAgICAgICAgICAgICAgICBoaWRlRmxhZ3MgPSBIaWRlRmxhZ3MuSGlkZUFuZERvbnRT",
    "YXZlCiAgICAgICAgICAgIH07CgogICAgICAgICAgICB2YXIgY2xlYXIgPSBuZXcgQ29sb3IoMWYs",
    "IDFmLCAxZiwgMGYpOwogICAgICAgICAgICB2YXIgc29saWQgPSBDb2xvci53aGl0ZTsKICAgICAg",
    "ICAgICAgaW50IHQgPSBPdXRsaW5lVGhpY2tuZXNzOwogICAgICAgICAgICBmb3IgKGludCB5ID0g",
    "MDsgeSA8IE91dGxpbmVUZXhTaXplOyB5KyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "IGZvciAoaW50IHggPSAwOyB4IDwgT3V0bGluZVRleFNpemU7IHgrKykKICAgICAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgICAgICBib29sIGVkZ2UgPSB4IDwgdCB8fCB5IDwgdCB8fCB4ID49",
    "IE91dGxpbmVUZXhTaXplIC0gdCB8fCB5ID49IE91dGxpbmVUZXhTaXplIC0gdDsKICAgICAgICAg",
    "ICAgICAgICAgICB0ZXguU2V0UGl4ZWwoeCwgeSwgZWRnZSA/IHNvbGlkIDogY2xlYXIpOwogICAg",
    "ICAgICAgICAgICAgfQogICAgICAgICAgICB9CiAgICAgICAgICAgIHRleC5BcHBseShmYWxzZSwg",
    "ZmFsc2UpOyAvLyBrZWVwIHJlYWRhYmxlIGZvciBTcHJpdGUuQ3JlYXRlCgogICAgICAgICAgICAv",
    "LyBib3JkZXIgPSBML0IvUi9UIGluIHBpeGVscyBmb3IgSW1hZ2UuVHlwZS5TbGljZWQKICAgICAg",
    "ICAgICAgc19vdXRsaW5lU3ByaXRlID0gU3ByaXRlLkNyZWF0ZSgKICAgICAgICAgICAgICAgIHRl",
    "eCwKICAgICAgICAgICAgICAgIG5ldyBSZWN0KDBmLCAwZiwgT3V0bGluZVRleFNpemUsIE91dGxp",
    "bmVUZXhTaXplKSwKICAgICAgICAgICAgICAgIG5ldyBWZWN0b3IyKDAuNWYsIDAuNWYpLAogICAg",
    "ICAgICAgICAgICAgMTAwZiwKICAgICAgICAgICAgICAgIDAsCiAgICAgICAgICAgICAgICBTcHJp",
    "dGVNZXNoVHlwZS5GdWxsUmVjdCwKICAgICAgICAgICAgICAgIG5ldyBWZWN0b3I0KHQsIHQsIHQs",
    "IHQpKTsKICAgICAgICAgICAgc19vdXRsaW5lU3ByaXRlLm5hbWUgPSAiUGV3SG92ZXJPdXRsaW5l",
    "IjsKICAgICAgICAgICAgcmV0dXJuIHNfb3V0bGluZVNwcml0ZTsKICAgICAgICB9CgogICAgICAg",
    "IHB1YmxpYyB2b2lkIE9uUG9pbnRlckVudGVyKFBvaW50ZXJFdmVudERhdGEgZXZlbnREYXRhKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCkgcmV0dXJuOwogICAgICAgICAgICBo",
    "b3ZlcmluZyA9IHRydWU7CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgICAgIC8v",
    "IEJvdHRvbSBkaWFsb2d1ZSBvbmx5IOKAlCBuZXZlciBvcGVucyBzZWxlY3Rpb24gbWVudSAvIG5l",
    "dmVyIGxvY2tzIGhpcmUgc2VsZWN0LgogICAgICAgICAgICBvbkhvdmVySW5mbz8uSW52b2tlKCk7",
    "CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBPblBvaW50ZXJFeGl0KFBvaW50ZXJFdmVu",
    "dERhdGEgZXZlbnREYXRhKQogICAgICAgIHsKICAgICAgICAgICAgaG92ZXJpbmcgPSBmYWxzZTsK",
    "ICAgICAgICAgICAgLy8gTWVudSBsb2NrIGtlZXBzIHJpbS9zY2FsZSB3aGlsZSBzdGF0cyBwYW5l",
    "bCBpcyBvcGVuIChMTUIgc2VsZWN0KS4KICAgICAgICAgICAgQXBwbHlWaXN1YWwoKTsKICAgICAg",
    "ICB9CgogICAgICAgIHB1YmxpYyB2b2lkIE9uUG9pbnRlckNsaWNrKFBvaW50ZXJFdmVudERhdGEg",
    "ZXZlbnREYXRhKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKCFvY2N1cGllZCkgcmV0dXJuOwog",
    "ICAgICAgICAgICBpZiAoZXZlbnREYXRhICE9IG51bGwgJiYgZXZlbnREYXRhLmJ1dHRvbiA9PSBQ",
    "b2ludGVyRXZlbnREYXRhLklucHV0QnV0dG9uLlJpZ2h0KQogICAgICAgICAgICAgICAgb25SaWdo",
    "dENsaWNrPy5JbnZva2UoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgT25EaXNhYmxlKCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIGhvdmVyaW5nID0gZmFsc2U7CiAgICAgICAgICAgIC8vIEtlZXAg",
    "bWVudUxvY2tlZCBzbyByZS1lbmFibGUgYWZ0ZXIgYnJpZWYgZGlzYWJsZSBzdGlsbCBzaG93cyBz",
    "ZWxlY3Rpb24uCiAgICAgICAgICAgIC8vIFNraXAgQXBwbHlWaXN1YWwgc2libGluZyBjaGFuZ2Vz",
    "IOKAlCBSaXZhbHJ5Q292ZXIgLyBQZXdIb3ZlclJpbSBTZXRBc0xhc3RTaWJsaW5nCiAgICAgICAg",
    "ICAgIC8vIHRocm93cyB3aGlsZSB0aGUgc2VhdCAob3IgcGFyZW50KSBpcyBkZWFjdGl2YXRpbmcg",
    "b24gcXVpdC4KICAgICAgICAgICAgaWYgKCFDYW5SZW9yZGVyU2VhdFNpYmxpbmdzKCkpCiAgICAg",
    "ICAgICAgICAgICByZXR1cm47CiAgICAgICAgICAgIEFwcGx5VmlzdWFsKCk7CiAgICAgICAgfQoK",
    "ICAgICAgICB2b2lkIEFwcGx5VmlzdWFsKCkKICAgICAgICB7CiAgICAgICAgICAgIEVuc3VyZVJp",
    "bSgpOwogICAgICAgICAgICBib29sIGxpdCA9IG9jY3VwaWVkICYmIChob3ZlcmluZyB8fCBtZW51",
    "TG9ja2VkIHx8IGtleWJvYXJkRm9jdXNlZCk7CiAgICAgICAgICAgIGlmIChyaW0gIT0gbnVsbCkK",
    "ICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmltLmVuYWJsZWQgPSBvY2N1cGllZDsKICAg",
    "ICAgICAgICAgICAgIGlmICghbGl0KSByaW0uY29sb3IgPSBSaW1JZGxlOwogICAgICAgICAgICAg",
    "ICAgZWxzZSByaW0uY29sb3IgPSBtZW51TG9ja2VkID8gUmltU2VsZWN0ZWQgOiBSaW1Ib3ZlcjsK",
    "ICAgICAgICAgICAgICAgIGlmIChib3VuZFJlY3J1aXQgIT0gbnVsbCAmJiBEcmFmdENhcFJld2Fy",
    "ZHMuSXNCb3VudHlTZWF0KGJvdW5kUmVjcnVpdCkpCiAgICAgICAgICAgICAgICAgICAgcmltLmNv",
    "bG9yID0gbmV3IENvbG9yKDFmLCAwLjgyZiwgMC4xOGYsIDAuOTVmKTsKICAgICAgICAgICAgfQog",
    "ICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxTY2FsZSA9IGxpdCA/IEhvdmVyU2NhbGUgOiBiYXNl",
    "U2NhbGU7CiAgICAgICAgICAgIEFwcGx5Uml2YWxyeUNvdmVyKCk7CiAgICAgICAgICAgIEFwcGx5",
    "RnJpZW5kQ292ZXIoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgSGlkZUxlZ2FjeVNlYXRCb3hl",
    "cygpCiAgICAgICAgewogICAgICAgICAgICBIaWRlTmFtZWRDb3ZlcihSaXZhbHJ5Q292ZXJOYW1l",
    "LCByZWYgcml2YWxyeUNvdmVyKTsKICAgICAgICAgICAgSGlkZU5hbWVkQ292ZXIoRnJpZW5kQ292",
    "ZXJOYW1lLCByZWYgZnJpZW5kQ292ZXIpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBIaWRlTmFt",
    "ZWRDb3ZlcihzdHJpbmcgY2hpbGROYW1lLCByZWYgSW1hZ2UgY292ZXIpCiAgICAgICAgewogICAg",
    "ICAgICAgICBpZiAoY292ZXIgPT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "dmFyIGV4aXN0aW5nID0gdHJhbnNmb3JtLkZpbmQoY2hpbGROYW1lKTsKICAgICAgICAgICAgICAg",
    "IGlmIChleGlzdGluZyAhPSBudWxsKSBjb3ZlciA9IGV4aXN0aW5nLkdldENvbXBvbmVudDxJbWFn",
    "ZT4oKTsKICAgICAgICAgICAgfQogICAgICAgICAgICBpZiAoY292ZXIgPT0gbnVsbCkgcmV0dXJu",
    "OwogICAgICAgICAgICBjb3Zlci5lbmFibGVkID0gZmFsc2U7CiAgICAgICAgICAgIGNvdmVyLmdh",
    "bWVPYmplY3QuU2V0QWN0aXZlKGZhbHNlKTsKICAgICAgICB9CgogICAgICAgIHZvaWQgQXBwbHlS",
    "aXZhbHJ5Q292ZXIoKQogICAgICAgIHsKICAgICAgICAgICAgSGlkZUxlZ2FjeVNlYXRCb3hlcygp",
    "OwogICAgICAgICAgICBBcHBseVNwcml0ZUh1Z0hpZ2hsaWdodCgpOwogICAgICAgIH0KCiAgICAg",
    "ICAgdm9pZCBBcHBseUZyaWVuZENvdmVyKCkKICAgICAgICB7CiAgICAgICAgICAgIEhpZGVMZWdh",
    "Y3lTZWF0Qm94ZXMoKTsKICAgICAgICAgICAgQXBwbHlTcHJpdGVIdWdIaWdobGlnaHQoKTsKICAg",
    "ICAgICB9CgogICAgICAgIHZvaWQgTGF0ZVVwZGF0ZSgpCiAgICAgICAgewogICAgICAgICAgICBp",
    "ZiAoIW9jY3VwaWVkIHx8ICghcml2YWxyeUNvdmVyZWQgJiYgIWZyaWVuZENvdmVyZWQpKSByZXR1",
    "cm47CiAgICAgICAgICAgIGludCBoYXNoID0gQ29tcHV0ZUxpbmtTb3VyY2VIYXNoKCk7CiAgICAg",
    "ICAgICAgIGlmIChoYXNoICE9IGxhc3RMaW5rU291cmNlSGFzaCkKICAgICAgICAgICAgICAgIEFw",
    "cGx5U3ByaXRlSHVnSGlnaGxpZ2h0KCk7CiAgICAgICAgfQoKICAgICAgICAvLy8gPHN1bW1hcnk+",
    "CiAgICAgICAgLy8vIHRpcDogc3ByaXRlLWh1Zy1oaWdobGlnaHQg4oCUIHBhaW50IHB1cnBsZS9v",
    "cmFuZ2UgZnJvbSBib2R5IChhbmQgdmlzaWJsZSBsYXllcikgYWxwaGEuCiAgICAgICAgLy8vIE1p",
    "c3Npbmcgc3ByaXRlIGZhbGxzIGJhY2sgdG8gYSB0aWdodCBvdXRsaW5lIG9mIHRoZSBkcmF3biBi",
    "b2R5IHJlY3QuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICB2b2lkIEFwcGx5U3ByaXRl",
    "SHVnSGlnaGxpZ2h0KCkKICAgICAgICB7CiAgICAgICAgICAgIEhpZGVMZWdhY3lTZWF0Qm94ZXMo",
    "KTsKICAgICAgICAgICAgYm9vbCBzaG93Uml2YWwgPSBvY2N1cGllZCAmJiByaXZhbHJ5Q292ZXJl",
    "ZDsKICAgICAgICAgICAgYm9vbCBzaG93RnJpZW5kID0gb2NjdXBpZWQgJiYgZnJpZW5kQ292ZXJl",
    "ZCAmJiAhcml2YWxyeUNvdmVyZWQ7CiAgICAgICAgICAgIENvbG9yIGNvbG9yID0gc2hvd1JpdmFs",
    "ID8gUml2YWxyeUNvdmVyQ29sb3IgOiBGcmllbmRDb3ZlckNvbG9yOwogICAgICAgICAgICB2YXIg",
    "c291cmNlcyA9IENvbGxlY3RWaXNpYmxlQm9keUltYWdlcygpOwogICAgICAgICAgICB2YXIgdXNl",
    "ZCA9IG5ldyBIYXNoU2V0PEltYWdlPigpOwoKICAgICAgICAgICAgaWYgKHNob3dSaXZhbCB8fCBz",
    "aG93RnJpZW5kKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBmb3IgKGludCBpID0gMDsg",
    "aSA8IHNvdXJjZXMuQ291bnQ7IGkrKykKICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAg",
    "ICAgICBJbWFnZSBzcmMgPSBzb3VyY2VzW2ldOwogICAgICAgICAgICAgICAgICAgIGlmIChzcmMg",
    "PT0gbnVsbCkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgSW1hZ2Ugb3V0bGluZSA9IEVu",
    "c3VyZVNwcml0ZUxpbmtPdXRsaW5lKHNyYyk7CiAgICAgICAgICAgICAgICAgICAgaWYgKG91dGxp",
    "bmUgPT0gbnVsbCkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgdXNlZC5BZGQob3V0bGlu",
    "ZSk7CiAgICAgICAgICAgICAgICAgICAgUGFpbnRTcHJpdGVIdWcoc3JjLCBvdXRsaW5lLCBjb2xv",
    "cik7CiAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIEhpZGVVbnVz",
    "ZWRTcHJpdGVMaW5rT3V0bGluZXModXNlZCk7CiAgICAgICAgICAgIGxhc3RMaW5rU291cmNlSGFz",
    "aCA9IENvbXB1dGVMaW5rU291cmNlSGFzaCgpOwogICAgICAgICAgICBpZiAoQ2FuUmVvcmRlclNl",
    "YXRTaWJsaW5ncygpKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICB2YXIgcmltVGYgPSB0",
    "cmFuc2Zvcm0uRmluZChSaW1OYW1lKTsKICAgICAgICAgICAgICAgIGlmIChyaW1UZiAhPSBudWxs",
    "KSByaW1UZi5TZXRBc0xhc3RTaWJsaW5nKCk7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAg",
    "ICAgIExpc3Q8SW1hZ2U+IENvbGxlY3RWaXNpYmxlQm9keUltYWdlcygpCiAgICAgICAgewogICAg",
    "ICAgICAgICB2YXIgbGlzdCA9IG5ldyBMaXN0PEltYWdlPig0KTsKICAgICAgICAgICAgdmFyIHNl",
    "YXQgPSBHZXRDb21wb25lbnQ8UGFwZXJEb2xsU2VhdFZpZXc+KCk7CiAgICAgICAgICAgIGlmIChz",
    "ZWF0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIEFkZFZpc2libGVCb2R5",
    "SW1hZ2UobGlzdCwgc2VhdC5ib2R5TGF5ZXIpOwogICAgICAgICAgICAgICAgQWRkVmlzaWJsZUJv",
    "ZHlJbWFnZShsaXN0LCBzZWF0Lm91dGZpdExheWVyKTsKICAgICAgICAgICAgICAgIEFkZFZpc2li",
    "bGVCb2R5SW1hZ2UobGlzdCwgc2VhdC5oZWFkTGF5ZXIpOwogICAgICAgICAgICAgICAgQWRkVmlz",
    "aWJsZUJvZHlJbWFnZShsaXN0LCBzZWF0LnByb3BMYXllcik7CiAgICAgICAgICAgICAgICBBZGRW",
    "aXNpYmxlQm9keUltYWdlKGxpc3QsIHNlYXQubW9vZExheWVyKTsKICAgICAgICAgICAgICAgIC8v",
    "IE1pc3Npbmcgc3ByaXRlIHN0aWxsIGh1Z3MgdGhlIGJvZHkgbGF5ZXIgcmVjdCwgbmV2ZXIgdGhl",
    "IHBldyByb290LgogICAgICAgICAgICAgICAgaWYgKGxpc3QuQ291bnQgPT0gMCAmJiBzZWF0LmJv",
    "ZHlMYXllciAhPSBudWxsICYmICFJc0xpbmtDaHJvbWVJbWFnZShzZWF0LmJvZHlMYXllcikpCiAg",
    "ICAgICAgICAgICAgICAgICAgbGlzdC5BZGQoc2VhdC5ib2R5TGF5ZXIpOwogICAgICAgICAgICAg",
    "ICAgcmV0dXJuIGxpc3Q7CiAgICAgICAgICAgIH0KCiAgICAgICAgICAgIEFkZFZpc2libGVCb2R5",
    "SW1hZ2UobGlzdCwgR2V0Q29tcG9uZW50PEltYWdlPigpKTsKICAgICAgICAgICAgdmFyIGNoaWxk",
    "cmVuID0gR2V0Q29tcG9uZW50c0luQ2hpbGRyZW48SW1hZ2U+KHRydWUpOwogICAgICAgICAgICBp",
    "ZiAoY2hpbGRyZW4gIT0gbnVsbCkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZm9yIChp",
    "bnQgaSA9IDA7IGkgPCBjaGlsZHJlbi5MZW5ndGg7IGkrKykKICAgICAgICAgICAgICAgICAgICBB",
    "ZGRWaXNpYmxlQm9keUltYWdlKGxpc3QsIGNoaWxkcmVuW2ldKTsKICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICBpZiAobGlzdC5Db3VudCA9PSAwKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICB2YXIgaG9zdCA9IEdldENvbXBvbmVudDxJbWFnZT4oKTsKICAgICAgICAgICAgICAgIGlmICho",
    "b3N0ICE9IG51bGwgJiYgIUlzTGlua0Nocm9tZUltYWdlKGhvc3QpKQogICAgICAgICAgICAgICAg",
    "ICAgIGxpc3QuQWRkKGhvc3QpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIHJldHVybiBsaXN0",
    "OwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIHZvaWQgQWRkVmlzaWJsZUJvZHlJbWFnZShMaXN0",
    "PEltYWdlPiBsaXN0LCBJbWFnZSBpbWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1nID09",
    "IG51bGwgfHwgIWltZy5lbmFibGVkIHx8IGltZy5zcHJpdGUgPT0gbnVsbCkgcmV0dXJuOwogICAg",
    "ICAgICAgICBpZiAoSXNMaW5rQ2hyb21lSW1hZ2UoaW1nKSkgcmV0dXJuOwogICAgICAgICAgICBp",
    "ZiAobGlzdC5Db250YWlucyhpbWcpKSByZXR1cm47CiAgICAgICAgICAgIGxpc3QuQWRkKGltZyk7",
    "CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgYm9vbCBJc0xpbmtDaHJvbWVJbWFnZShJbWFnZSBp",
    "bWcpCiAgICAgICAgewogICAgICAgICAgICBpZiAoaW1nID09IG51bGwpIHJldHVybiB0cnVlOwog",
    "ICAgICAgICAgICBUcmFuc2Zvcm0gdCA9IGltZy50cmFuc2Zvcm07CiAgICAgICAgICAgIHdoaWxl",
    "ICh0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHN0cmluZyBuID0gdC5u",
    "YW1lOwogICAgICAgICAgICAgICAgaWYgKG4gPT0gUmltTmFtZSB8fCBuID09IFJpdmFscnlDb3Zl",
    "ck5hbWUgfHwgbiA9PSBGcmllbmRDb3Zlck5hbWUKICAgICAgICAgICAgICAgICAgICB8fCBuID09",
    "IFNwcml0ZUxpbmtPdXRsaW5lTmFtZQogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gVmljdG9y",
    "eVN0YXJCYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiU3Rhckljb24iIHx8IG4gPT0gIlN0YXJCZyIK",
    "ICAgICAgICAgICAgICAgICAgICB8fCBuID09IEZhdm9yaXRlSGVhcnRCYWRnZS5DaGlsZE5hbWUg",
    "fHwgbiA9PSAiSGVhcnRJY29uIgogICAgICAgICAgICAgICAgICAgIHx8IG4gPT0gQm9va21hcmtQ",
    "ZXdCYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAiQm9va21hcmtJY29uIgogICAgICAgICAgICAgICAg",
    "ICAgIHx8IG4gPT0gUGV3Q2hhbmdlRXhjbGFtYXRpb25CYWRnZS5DaGlsZE5hbWUgfHwgbiA9PSAi",
    "RXhjbGFtYXRpb25JY29uIikKICAgICAgICAgICAgICAgICAgICByZXR1cm4gdHJ1ZTsKICAgICAg",
    "ICAgICAgICAgIHQgPSB0LnBhcmVudDsKICAgICAgICAgICAgfQogICAgICAgICAgICByZXR1cm4g",
    "ZmFsc2U7CiAgICAgICAgfQoKICAgICAgICBJbWFnZSBFbnN1cmVTcHJpdGVMaW5rT3V0bGluZShJ",
    "bWFnZSBzcmMpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3JjID09IG51bGwpIHJldHVybiBu",
    "dWxsOwogICAgICAgICAgICBUcmFuc2Zvcm0gZXhpc3RpbmcgPSBzcmMudHJhbnNmb3JtLkZpbmQo",
    "U3ByaXRlTGlua091dGxpbmVOYW1lKTsKICAgICAgICAgICAgSW1hZ2Ugb3V0bGluZSA9IGV4aXN0",
    "aW5nICE9IG51bGwgPyBleGlzdGluZy5HZXRDb21wb25lbnQ8SW1hZ2U+KCkgOiBudWxsOwogICAg",
    "ICAgICAgICBpZiAob3V0bGluZSA9PSBudWxsKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAg",
    "ICB2YXIgZ28gPSBuZXcgR2FtZU9iamVjdChTcHJpdGVMaW5rT3V0bGluZU5hbWUsIHR5cGVvZihS",
    "ZWN0VHJhbnNmb3JtKSwgdHlwZW9mKEltYWdlKSk7CiAgICAgICAgICAgICAgICBnby50cmFuc2Zv",
    "cm0uU2V0UGFyZW50KHNyYy50cmFuc2Zvcm0sIGZhbHNlKTsKICAgICAgICAgICAgICAgIG91dGxp",
    "bmUgPSBnby5HZXRDb21wb25lbnQ8SW1hZ2U+KCk7CiAgICAgICAgICAgIH0KICAgICAgICAgICAg",
    "b3V0bGluZS5yYXljYXN0VGFyZ2V0ID0gZmFsc2U7CiAgICAgICAgICAgIG91dGxpbmUudHJhbnNm",
    "b3JtLlNldEFzTGFzdFNpYmxpbmcoKTsKICAgICAgICAgICAgcmV0dXJuIG91dGxpbmU7CiAgICAg",
    "ICAgfQoKICAgICAgICB2b2lkIFBhaW50U3ByaXRlSHVnKEltYWdlIHNyYywgSW1hZ2Ugb3V0bGlu",
    "ZSwgQ29sb3IgY29sb3IpCiAgICAgICAgewogICAgICAgICAgICBTcHJpdGUgYWxwaGEgPSBzcmMu",
    "c3ByaXRlICE9IG51bGwgPyBHZXRBbHBoYU91dGxpbmVTcHJpdGUoc3JjLnNwcml0ZSwgY29sb3Ip",
    "IDogbnVsbDsKICAgICAgICAgICAgdmFyIHJ0ID0gb3V0bGluZS5yZWN0VHJhbnNmb3JtOwogICAg",
    "ICAgICAgICBSZWN0IGRyYXduID0gRHJhd25TcHJpdGVSZWN0KHNyYyk7CiAgICAgICAgICAgIFJl",
    "Y3QgbG9jYWwgPSBzcmMucmVjdFRyYW5zZm9ybS5yZWN0OwogICAgICAgICAgICBydC5hbmNob3JN",
    "aW4gPSBydC5hbmNob3JNYXggPSBuZXcgVmVjdG9yMigwLjVmLCAwLjVmKTsKICAgICAgICAgICAg",
    "cnQucGl2b3QgPSBuZXcgVmVjdG9yMigwLjVmLCAwLjVmKTsKICAgICAgICAgICAgcnQuYW5jaG9y",
    "ZWRQb3NpdGlvbiA9IGRyYXduLmNlbnRlciAtIGxvY2FsLmNlbnRlcjsKICAgICAgICAgICAgaWYg",
    "KGFscGhhICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGZsb2F0IHN3ID0g",
    "TWF0aGYuTWF4KDFmLCBzcmMuc3ByaXRlLnJlY3Qud2lkdGgpOwogICAgICAgICAgICAgICAgZmxv",
    "YXQgc2ggPSBNYXRoZi5NYXgoMWYsIHNyYy5zcHJpdGUucmVjdC5oZWlnaHQpOwogICAgICAgICAg",
    "ICAgICAgZmxvYXQgcGFkWCA9IGRyYXduLndpZHRoICogQWxwaGFPdXRsaW5lUmFkaXVzIC8gc3c7",
    "CiAgICAgICAgICAgICAgICBmbG9hdCBwYWRZID0gZHJhd24uaGVpZ2h0ICogQWxwaGFPdXRsaW5l",
    "UmFkaXVzIC8gc2g7CiAgICAgICAgICAgICAgICBydC5zaXplRGVsdGEgPSBuZXcgVmVjdG9yMihk",
    "cmF3bi53aWR0aCArIHBhZFggKiAyZiwgZHJhd24uaGVpZ2h0ICsgcGFkWSAqIDJmKTsKICAgICAg",
    "ICAgICAgICAgIG91dGxpbmUuc3ByaXRlID0gYWxwaGE7CiAgICAgICAgICAgICAgICBvdXRsaW5l",
    "LnR5cGUgPSBJbWFnZS5UeXBlLlNpbXBsZTsKICAgICAgICAgICAgICAgIG91dGxpbmUucHJlc2Vy",
    "dmVBc3BlY3QgPSBmYWxzZTsKICAgICAgICAgICAgICAgIG91dGxpbmUuZmlsbENlbnRlciA9IHRy",
    "dWU7CiAgICAgICAgICAgICAgICBvdXRsaW5lLmNvbG9yID0gQ29sb3Iud2hpdGU7CiAgICAgICAg",
    "ICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBydC5z",
    "aXplRGVsdGEgPSBuZXcgVmVjdG9yMihkcmF3bi53aWR0aCArIDRmLCBkcmF3bi5oZWlnaHQgKyA0",
    "Zik7CiAgICAgICAgICAgICAgICBBcHBseU91dGxpbmVTdHlsZShvdXRsaW5lKTsKICAgICAgICAg",
    "ICAgICAgIG91dGxpbmUucHJlc2VydmVBc3BlY3QgPSBmYWxzZTsKICAgICAgICAgICAgICAgIG91",
    "dGxpbmUuY29sb3IgPSBjb2xvcjsKICAgICAgICAgICAgfQogICAgICAgICAgICBvdXRsaW5lLmVu",
    "YWJsZWQgPSB0cnVlOwogICAgICAgICAgICBvdXRsaW5lLmdhbWVPYmplY3QuU2V0QWN0aXZlKHRy",
    "dWUpOwogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFJlY3QgRHJhd25TcHJpdGVSZWN0KEltYWdl",
    "IGltZykKICAgICAgICB7CiAgICAgICAgICAgIFJlY3QgciA9IGltZy5yZWN0VHJhbnNmb3JtLnJl",
    "Y3Q7CiAgICAgICAgICAgIGlmIChpbWcuc3ByaXRlID09IG51bGwgfHwgIWltZy5wcmVzZXJ2ZUFz",
    "cGVjdCkgcmV0dXJuIHI7CiAgICAgICAgICAgIGZsb2F0IHN3ID0gaW1nLnNwcml0ZS5yZWN0Lndp",
    "ZHRoOwogICAgICAgICAgICBmbG9hdCBzaCA9IGltZy5zcHJpdGUucmVjdC5oZWlnaHQ7CiAgICAg",
    "ICAgICAgIGlmIChzdyA8IDFmIHx8IHNoIDwgMWYgfHwgci53aWR0aCA8IDFmIHx8IHIuaGVpZ2h0",
    "IDwgMWYpIHJldHVybiByOwogICAgICAgICAgICBmbG9hdCBzcHJpdGVBc3BlY3QgPSBzdyAvIHNo",
    "OwogICAgICAgICAgICBmbG9hdCByZWN0QXNwZWN0ID0gci53aWR0aCAvIHIuaGVpZ2h0OwogICAg",
    "ICAgICAgICBpZiAocmVjdEFzcGVjdCA+IHNwcml0ZUFzcGVjdCkKICAgICAgICAgICAgewogICAg",
    "ICAgICAgICAgICAgZmxvYXQgdyA9IHIuaGVpZ2h0ICogc3ByaXRlQXNwZWN0OwogICAgICAgICAg",
    "ICAgICAgcmV0dXJuIG5ldyBSZWN0KHIueCArIChyLndpZHRoIC0gdykgKiAwLjVmLCByLnksIHcs",
    "IHIuaGVpZ2h0KTsKICAgICAgICAgICAgfQogICAgICAgICAgICBmbG9hdCBoID0gci53aWR0aCAv",
    "IHNwcml0ZUFzcGVjdDsKICAgICAgICAgICAgcmV0dXJuIG5ldyBSZWN0KHIueCwgci55ICsgKHIu",
    "aGVpZ2h0IC0gaCkgKiAwLjVmLCByLndpZHRoLCBoKTsKICAgICAgICB9CgogICAgICAgIHZvaWQg",
    "SGlkZVVudXNlZFNwcml0ZUxpbmtPdXRsaW5lcyhIYXNoU2V0PEltYWdlPiB1c2VkKQogICAgICAg",
    "IHsKICAgICAgICAgICAgdmFyIGltYWdlcyA9IEdldENvbXBvbmVudHNJbkNoaWxkcmVuPEltYWdl",
    "Pih0cnVlKTsKICAgICAgICAgICAgaWYgKGltYWdlcyA9PSBudWxsKSByZXR1cm47CiAgICAgICAg",
    "ICAgIGZvciAoaW50IGkgPSAwOyBpIDwgaW1hZ2VzLkxlbmd0aDsgaSsrKQogICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICB2YXIgaW1nID0gaW1hZ2VzW2ldOwogICAgICAgICAgICAgICAgaWYg",
    "KGltZyA9PSBudWxsIHx8IGltZy50cmFuc2Zvcm0ubmFtZSAhPSBTcHJpdGVMaW5rT3V0bGluZU5h",
    "bWUpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgaWYgKHVzZWQgIT0gbnVsbCAmJiB1c2VkLkNv",
    "bnRhaW5zKGltZykpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgaW1nLmVuYWJsZWQgPSBmYWxz",
    "ZTsKICAgICAgICAgICAgICAgIGltZy5nYW1lT2JqZWN0LlNldEFjdGl2ZShmYWxzZSk7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICB9CgogICAgICAgIGludCBDb21wdXRlTGlua1NvdXJjZUhhc2goKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgdW5jaGVja2VkCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIGludCBoYXNoID0gMTc7CiAgICAgICAgICAgICAgICBoYXNoID0gaGFzaCAqIDMxICsgKHJp",
    "dmFscnlDb3ZlcmVkID8gMSA6IDApOwogICAgICAgICAgICAgICAgaGFzaCA9IGhhc2ggKiAzMSAr",
    "IChmcmllbmRDb3ZlcmVkID8gMSA6IDApOwogICAgICAgICAgICAgICAgdmFyIHNvdXJjZXMgPSBD",
    "b2xsZWN0VmlzaWJsZUJvZHlJbWFnZXMoKTsKICAgICAgICAgICAgICAgIGZvciAoaW50IGkgPSAw",
    "OyBpIDwgc291cmNlcy5Db3VudDsgaSsrKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgICAgIHZhciBzcmMgPSBzb3VyY2VzW2ldOwogICAgICAgICAgICAgICAgICAgIGhhc2ggPSBo",
    "YXNoICogMzEgKyBTcHJpdGVJZGVudGl0eUhhc2goc3JjLnNwcml0ZSk7CiAgICAgICAgICAgICAg",
    "ICAgICAgUmVjdCByID0gc3JjLnJlY3RUcmFuc2Zvcm0ucmVjdDsKICAgICAgICAgICAgICAgICAg",
    "ICBoYXNoID0gaGFzaCAqIDMxICsgci53aWR0aC5HZXRIYXNoQ29kZSgpOwogICAgICAgICAgICAg",
    "ICAgICAgIGhhc2ggPSBoYXNoICogMzEgKyByLmhlaWdodC5HZXRIYXNoQ29kZSgpOwogICAgICAg",
    "ICAgICAgICAgfQogICAgICAgICAgICAgICAgcmV0dXJuIGhhc2g7CiAgICAgICAgICAgIH0KICAg",
    "ICAgICB9CgogICAgICAgIC8vIFVuaXR5IDYuNSBtYXJrcyBHZXRJbnN0YW5jZUlEIG9ic29sZXRl",
    "LWFzLWVycm9yIChDUzA2MTkpLiBFbnRpdHlJZCBpcyB0aGUgc2Vzc2lvbiBpZGVudGl0eS4KICAg",
    "ICAgICAvLyBUaGUgZGlydHkgaGFzaCBtaXhlcyBib3RoIDMyLWJpdCBoYWx2ZXMgc28gYSBzcHJp",
    "dGUgY2hhbmdlIHN0aWxsIGludmFsaWRhdGVzIHRoZSBvdXRsaW5lLgogICAgICAgIHN0YXRpYyBp",
    "bnQgU3ByaXRlSWRlbnRpdHlIYXNoKFNwcml0ZSBzcHJpdGUpCiAgICAgICAgewogICAgICAgICAg",
    "ICBpZiAoc3ByaXRlID09IG51bGwpIHJldHVybiAwOwojaWYgVU5JVFlfNjAwMF81X09SX05FV0VS",
    "CiAgICAgICAgICAgIHVsb25nIHJhdyA9IEVudGl0eUlkLlRvVUxvbmcoc3ByaXRlLkdldEVudGl0",
    "eUlkKCkpOwogICAgICAgICAgICB1bmNoZWNrZWQKICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgcmV0dXJuIChpbnQpKHJhdyBeIChyYXcgPj4gMzIpKTsKICAgICAgICAgICAgfQojZWxzZQog",
    "ICAgICAgICAgICByZXR1cm4gc3ByaXRlLkdldEluc3RhbmNlSUQoKTsKI2VuZGlmCiAgICAgICAg",
    "fQoKICAgICAgICBzdGF0aWMgc3RyaW5nIFNwcml0ZUlkZW50aXR5S2V5KFNwcml0ZSBzcHJpdGUp",
    "CiAgICAgICAgewogICAgICAgICAgICBpZiAoc3ByaXRlID09IG51bGwpIHJldHVybiAiMCI7CiNp",
    "ZiBVTklUWV82MDAwXzVfT1JfTkVXRVIKICAgICAgICAgICAgcmV0dXJuIEVudGl0eUlkLlRvVUxv",
    "bmcoc3ByaXRlLkdldEVudGl0eUlkKCkpLlRvU3RyaW5nKCk7CiNlbHNlCiAgICAgICAgICAgIHJl",
    "dHVybiBzcHJpdGUuR2V0SW5zdGFuY2VJRCgpLlRvU3RyaW5nKCk7CiNlbmRpZgogICAgICAgIH0K",
    "CiAgICAgICAgc3RhdGljIFNwcml0ZSBHZXRBbHBoYU91dGxpbmVTcHJpdGUoU3ByaXRlIHNyYywg",
    "Q29sb3IgY29sb3IpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc3JjID09IG51bGwgfHwgc3Jj",
    "LnRleHR1cmUgPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAgICAgICAgICAgIHN0cmluZyBrZXkgPSBT",
    "cHJpdGVJZGVudGl0eUtleShzcmMpICsgInwiICsgQ29sb3JVdGlsaXR5LlRvSHRtbFN0cmluZ1JH",
    "QkEoY29sb3IpOwogICAgICAgICAgICBpZiAoc19hbHBoYU91dGxpbmVzLlRyeUdldFZhbHVlKGtl",
    "eSwgb3V0IFNwcml0ZSBjYWNoZWQpICYmIGNhY2hlZCAhPSBudWxsKQogICAgICAgICAgICAgICAg",
    "cmV0dXJuIGNhY2hlZDsKCiAgICAgICAgICAgIFRleHR1cmUyRCByZWdpb24gPSBudWxsOwogICAg",
    "ICAgICAgICB0cnkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmVnaW9uID0gQ29weVNw",
    "cml0ZVJlZ2lvbihzcmMpOwogICAgICAgICAgICAgICAgaWYgKHJlZ2lvbiA9PSBudWxsKSByZXR1",
    "cm4gbnVsbDsKICAgICAgICAgICAgICAgIGludCB3ID0gcmVnaW9uLndpZHRoOwogICAgICAgICAg",
    "ICAgICAgaW50IGggPSByZWdpb24uaGVpZ2h0OwogICAgICAgICAgICAgICAgaW50IHJhZGl1cyA9",
    "IEFscGhhT3V0bGluZVJhZGl1czsKICAgICAgICAgICAgICAgIGludCBwdyA9IHcgKyByYWRpdXMg",
    "KiAyOwogICAgICAgICAgICAgICAgaW50IHBoID0gaCArIHJhZGl1cyAqIDI7CiAgICAgICAgICAg",
    "ICAgICBDb2xvcltdIHB4ID0gcmVnaW9uLkdldFBpeGVscygpOwogICAgICAgICAgICAgICAgdmFy",
    "IHBhZGRlZCA9IG5ldyBDb2xvcltwdyAqIHBoXTsKICAgICAgICAgICAgICAgIGZvciAoaW50IHkg",
    "PSAwOyB5IDwgaDsgeSsrKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIGZv",
    "ciAoaW50IHggPSAwOyB4IDwgdzsgeCsrKQogICAgICAgICAgICAgICAgICAgICAgICBwYWRkZWRb",
    "KHkgKyByYWRpdXMpICogcHcgKyAoeCArIHJhZGl1cyldID0gcHhbeSAqIHcgKyB4XTsKICAgICAg",
    "ICAgICAgICAgIH0KCiAgICAgICAgICAgICAgICB2YXIgb3V0bGluZWQgPSBuZXcgQ29sb3JbcGFk",
    "ZGVkLkxlbmd0aF07CiAgICAgICAgICAgICAgICBmb3IgKGludCB5ID0gMDsgeSA8IHBoOyB5Kysp",
    "CiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgZm9yIChpbnQgeCA9IDA7IHgg",
    "PCBwdzsgeCsrKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAg",
    "aW50IGkgPSB5ICogcHcgKyB4OwogICAgICAgICAgICAgICAgICAgICAgICBpZiAocGFkZGVkW2ld",
    "LmEgPiBBbHBoYU9wYXF1ZSkKICAgICAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgICAgICAgICAgICAgb3V0bGluZWRbaV0gPSBDb2xvci5jbGVhcjsKICAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAg",
    "ICAgICAgICAgICAgICAgIC8vIHRpcDogY2xlYW4tb3JhbmdlLWhpZ2hsaWdodCDigJQgb3J0aG9n",
    "b25hbCBuZWlnaGJvcnMga2VlcCBhIGNsZWFuIHN0cm9rZTsKICAgICAgICAgICAgICAgICAgICAg",
    "ICAgLy8gZGlhZ29uYWwtb25seSBjb3JuZXJzIHN0YXkgc29mdGVyIHNvIHRoZSByaW0gaXMgbm90",
    "IGEgY2h1bmt5IG5lb24gaGFsby4KICAgICAgICAgICAgICAgICAgICAgICAgYm9vbCBvcnRobyA9",
    "IGZhbHNlOwogICAgICAgICAgICAgICAgICAgICAgICBib29sIGRpYWcgPSBmYWxzZTsKICAgICAg",
    "ICAgICAgICAgICAgICAgICAgZm9yIChpbnQgZHkgPSAtcmFkaXVzOyBkeSA8PSByYWRpdXM7IGR5",
    "KyspCiAgICAgICAgICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICAgICAgICAg",
    "IGludCBueSA9IHkgKyBkeTsKICAgICAgICAgICAgICAgICAgICAgICAgICAgIGlmIChueSA8IDAg",
    "fHwgbnkgPj0gcGgpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICAgICAgZm9yIChp",
    "bnQgZHggPSAtcmFkaXVzOyBkeCA8PSByYWRpdXM7IGR4KyspCiAgICAgICAgICAgICAgICAgICAg",
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaWYgKGR4ID09IDAgJiYg",
    "ZHkgPT0gMCkgY29udGludWU7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgaW50IG54",
    "ID0geCArIGR4OwogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGlmIChueCA8IDAgfHwg",
    "bnggPj0gcHcpIGNvbnRpbnVlOwogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIGlmIChw",
    "YWRkZWRbbnkgKiBwdyArIG54XS5hIDw9IEFscGhhT3BhcXVlKSBjb250aW51ZTsKICAgICAgICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICBpZiAoZHggPT0gMCB8fCBkeSA9PSAwKSBvcnRobyA9IHRy",
    "dWU7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgZWxzZSBkaWFnID0gdHJ1ZTsKICAg",
    "ICAgICAgICAgICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICAgICAgICAgICAgICBpZiAoIW9ydGhvICYmICFkaWFnKQogICAgICAgICAgICAgICAg",
    "ICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgICAgICBvdXRsaW5lZFtpXSA9IENvbG9y",
    "LmNsZWFyOwogICAgICAgICAgICAgICAgICAgICAgICAgICAgY29udGludWU7CiAgICAgICAgICAg",
    "ICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgICAgICAgICAgQ29sb3Igc3Ryb2tlID0gY29s",
    "b3I7CiAgICAgICAgICAgICAgICAgICAgICAgIGlmICghb3J0aG8pIHN0cm9rZS5hICo9IDAuNTVm",
    "OwogICAgICAgICAgICAgICAgICAgICAgICBvdXRsaW5lZFtpXSA9IHN0cm9rZTsKICAgICAgICAg",
    "ICAgICAgICAgICB9CiAgICAgICAgICAgICAgICB9CgogICAgICAgICAgICAgICAgdmFyIHRleCA9",
    "IG5ldyBUZXh0dXJlMkQocHcsIHBoLCBUZXh0dXJlRm9ybWF0LlJHQkEzMiwgZmFsc2UpCiAgICAg",
    "ICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgbmFtZSA9ICJTcHJpdGVMaW5rT3V0bGlu",
    "ZVRleCIsCiAgICAgICAgICAgICAgICAgICAgZmlsdGVyTW9kZSA9IEZpbHRlck1vZGUuQmlsaW5l",
    "YXIsCiAgICAgICAgICAgICAgICAgICAgd3JhcE1vZGUgPSBUZXh0dXJlV3JhcE1vZGUuQ2xhbXAs",
    "CiAgICAgICAgICAgICAgICAgICAgaGlkZUZsYWdzID0gSGlkZUZsYWdzLkhpZGVBbmREb250U2F2",
    "ZQogICAgICAgICAgICAgICAgfTsKICAgICAgICAgICAgICAgIHRleC5TZXRQaXhlbHMob3V0bGlu",
    "ZWQpOwogICAgICAgICAgICAgICAgdGV4LkFwcGx5KGZhbHNlLCBmYWxzZSk7CiAgICAgICAgICAg",
    "ICAgICBmbG9hdCBydyA9IHNyYy5yZWN0LndpZHRoID4gMC4wMWYgPyBzcmMucmVjdC53aWR0aCA6",
    "IHc7CiAgICAgICAgICAgICAgICBmbG9hdCByaCA9IHNyYy5yZWN0LmhlaWdodCA+IDAuMDFmID8g",
    "c3JjLnJlY3QuaGVpZ2h0IDogaDsKICAgICAgICAgICAgICAgIGZsb2F0IHBhZFggPSByYWRpdXMg",
    "KiAocncgLyBNYXRoZi5NYXgoMSwgdykpOwogICAgICAgICAgICAgICAgZmxvYXQgcGFkWSA9IHJh",
    "ZGl1cyAqIChyaCAvIE1hdGhmLk1heCgxLCBoKSk7CiAgICAgICAgICAgICAgICBWZWN0b3IyIHBp",
    "dm90ID0gbmV3IFZlY3RvcjIoCiAgICAgICAgICAgICAgICAgICAgKHNyYy5waXZvdC54ICsgcGFk",
    "WCkgLyAocncgKyBwYWRYICogMmYpLAogICAgICAgICAgICAgICAgICAgIChzcmMucGl2b3QueSAr",
    "IHBhZFkpIC8gKHJoICsgcGFkWSAqIDJmKSk7CiAgICAgICAgICAgICAgICB2YXIgc3ByaXRlID0g",
    "U3ByaXRlLkNyZWF0ZSgKICAgICAgICAgICAgICAgICAgICB0ZXgsCiAgICAgICAgICAgICAgICAg",
    "ICAgbmV3IFJlY3QoMGYsIDBmLCBwdywgcGgpLAogICAgICAgICAgICAgICAgICAgIHBpdm90LAog",
    "ICAgICAgICAgICAgICAgICAgIHNyYy5waXhlbHNQZXJVbml0ID4gMC4wMWYgPyBzcmMucGl4ZWxz",
    "UGVyVW5pdCA6IDEwMGYsCiAgICAgICAgICAgICAgICAgICAgMCwKICAgICAgICAgICAgICAgICAg",
    "ICBTcHJpdGVNZXNoVHlwZS5GdWxsUmVjdCk7CiAgICAgICAgICAgICAgICBzcHJpdGUubmFtZSA9",
    "ICJTcHJpdGVMaW5rT3V0bGluZSI7CiAgICAgICAgICAgICAgICBzX2FscGhhT3V0bGluZXNba2V5",
    "XSA9IHNwcml0ZTsKICAgICAgICAgICAgICAgIHJldHVybiBzcHJpdGU7CiAgICAgICAgICAgIH0K",
    "ICAgICAgICAgICAgY2F0Y2gKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcmV0dXJuIG51",
    "bGw7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgZmluYWxseQogICAgICAgICAgICB7CiAgICAg",
    "ICAgICAgICAgICBEZXN0cm95VGVtcChyZWdpb24pOwogICAgICAgICAgICB9CiAgICAgICAgfQoK",
    "ICAgICAgICBzdGF0aWMgdm9pZCBEZXN0cm95VGVtcChVbml0eUVuZ2luZS5PYmplY3Qgb2JqKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKG9iaiA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAg",
    "IGlmIChBcHBsaWNhdGlvbi5pc1BsYXlpbmcpIERlc3Ryb3kob2JqKTsKICAgICAgICAgICAgZWxz",
    "ZSBEZXN0cm95SW1tZWRpYXRlKG9iaik7CiAgICAgICAgfQoKICAgICAgICBzdGF0aWMgVGV4dHVy",
    "ZTJEIENvcHlTcHJpdGVSZWdpb24oU3ByaXRlIHNyYykKICAgICAgICB7CiAgICAgICAgICAgIFRl",
    "eHR1cmUgdGV4ID0gc3JjLnRleHR1cmU7CiAgICAgICAgICAgIGlmICh0ZXggPT0gbnVsbCkgcmV0",
    "dXJuIG51bGw7CiAgICAgICAgICAgIFJlY3QgdHIgPSBzcmMudGV4dHVyZVJlY3Q7CiAgICAgICAg",
    "ICAgIGludCB0dyA9IE1hdGhmLk1heCgxLCB0ZXgud2lkdGgpOwogICAgICAgICAgICBpbnQgdGgg",
    "PSBNYXRoZi5NYXgoMSwgdGV4LmhlaWdodCk7CiAgICAgICAgICAgIGludCB3ID0gTWF0aGYuQ2xh",
    "bXAoTWF0aGYuUm91bmRUb0ludCh0ci53aWR0aCksIDEsIHR3KTsKICAgICAgICAgICAgaW50IGgg",
    "PSBNYXRoZi5DbGFtcChNYXRoZi5Sb3VuZFRvSW50KHRyLmhlaWdodCksIDEsIHRoKTsKICAgICAg",
    "ICAgICAgaW50IHggPSBNYXRoZi5DbGFtcChNYXRoZi5Sb3VuZFRvSW50KHRyLngpLCAwLCB0dyAt",
    "IDEpOwogICAgICAgICAgICBpbnQgeSA9IE1hdGhmLkNsYW1wKE1hdGhmLlJvdW5kVG9JbnQodHIu",
    "eSksIDAsIHRoIC0gMSk7CiAgICAgICAgICAgIGlmICh4ICsgdyA+IHR3KSB3ID0gdHcgLSB4Owog",
    "ICAgICAgICAgICBpZiAoeSArIGggPiB0aCkgaCA9IHRoIC0geTsKCiAgICAgICAgICAgIFJlbmRl",
    "clRleHR1cmUgcnQgPSBSZW5kZXJUZXh0dXJlLkdldFRlbXBvcmFyeSh0dywgdGgsIDAsIFJlbmRl",
    "clRleHR1cmVGb3JtYXQuQVJHQjMyKTsKICAgICAgICAgICAgR3JhcGhpY3MuQmxpdCh0ZXgsIHJ0",
    "KTsKICAgICAgICAgICAgUmVuZGVyVGV4dHVyZSBwcmV2ID0gUmVuZGVyVGV4dHVyZS5hY3RpdmU7",
    "CiAgICAgICAgICAgIFJlbmRlclRleHR1cmUuYWN0aXZlID0gcnQ7CiAgICAgICAgICAgIHZhciBm",
    "dWxsID0gbmV3IFRleHR1cmUyRCh0dywgdGgsIFRleHR1cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSk7",
    "CiAgICAgICAgICAgIGZ1bGwuUmVhZFBpeGVscyhuZXcgUmVjdCgwZiwgMGYsIHR3LCB0aCksIDAs",
    "IDApOwogICAgICAgICAgICBmdWxsLkFwcGx5KGZhbHNlLCBmYWxzZSk7CiAgICAgICAgICAgIFJl",
    "bmRlclRleHR1cmUuYWN0aXZlID0gcHJldjsKICAgICAgICAgICAgUmVuZGVyVGV4dHVyZS5SZWxl",
    "YXNlVGVtcG9yYXJ5KHJ0KTsKCiAgICAgICAgICAgIENvbG9yW10gcmVnaW9uUHggPSBmdWxsLkdl",
    "dFBpeGVscyh4LCB5LCB3LCBoKTsKICAgICAgICAgICAgRGVzdHJveVRlbXAoZnVsbCk7CiAgICAg",
    "ICAgICAgIHZhciBjcm9wcGVkID0gbmV3IFRleHR1cmUyRCh3LCBoLCBUZXh0dXJlRm9ybWF0LlJH",
    "QkEzMiwgZmFsc2UpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIGhpZGVGbGFncyA9IEhp",
    "ZGVGbGFncy5IaWRlQW5kRG9udFNhdmUKICAgICAgICAgICAgfTsKICAgICAgICAgICAgY3JvcHBl",
    "ZC5TZXRQaXhlbHMocmVnaW9uUHgpOwogICAgICAgICAgICBjcm9wcGVkLkFwcGx5KGZhbHNlLCBm",
    "YWxzZSk7CiAgICAgICAgICAgIHJldHVybiBjcm9wcGVkOwogICAgICAgIH0KICAgIH0KCiAgICAv",
    "LyA9PT09PSBEQS01OSBFTUJFRERFRCBNb2R1bGFyU3ByaXRlQW5pbWF0b3IgKEZvcmNlIFN5bmMg",
    "bnVjbGVhciDigJQgZG8gbm90IHJlbW92ZSkgPT09PT0KICAgIC8vLyA8c3VtbWFyeT4KICAgIC8v",
    "LyBNYXN0ZXIgU3BlYyBQaGFzZSA0IOKAlCBzeW5jaHJvbml6ZWQgbW9kdWxhciBjbGlwIHBsYXli",
    "YWNrICsgcHJvY2VkdXJhbCBmYWxsYmFja3MuCiAgICAvLy8gQXR0YWNoIHRvIDxzZWUgY3JlZj0i",
    "UGFwZXJEb2xsU2VhdFZpZXciLz4gKFVJIEltYWdlcykgYW5kIDxzZWUgY3JlZj0iVW5pdFZpc3Vh",
    "bEFjdG9yIi8+IChTcHJpdGVSZW5kZXJlcikuCiAgICAvLy8gPC9zdW1tYXJ5PgogICAgW0Rpc2Fs",
    "bG93TXVsdGlwbGVDb21wb25lbnRdCiAgICBwdWJsaWMgY2xhc3MgTW9kdWxhclNwcml0ZUFuaW1h",
    "dG9yIDogTW9ub0JlaGF2aW91cgogICAgewogICAgICAgIHB1YmxpYyBlbnVtIEFuaW1TdGF0ZSB7",
    "IElkbGUsIEF0dGFjaywgSGl0LCBEZWF0aCB9CgogICAgICAgIHN0YXRpYyByZWFkb25seSBDb2xv",
    "ciBVbnNjb3V0ZWRUaW50ID0gbmV3IENvbG9yKDB4QTggLyAyNTVmLCAweEIwIC8gMjU1ZiwgMHhD",
    "MCAvIDI1NWYsIDFmKTsKCiAgICAgICAgSW1hZ2UgYm9keUltZywgb3V0Zml0SW1nLCBoZWFkSW1n",
    "LCBwcm9wSW1nOwogICAgICAgIFNwcml0ZVJlbmRlcmVyIGJvZHlTciwgb3V0Zml0U3IsIGhlYWRT",
    "ciwgcHJvcFNyOwogICAgICAgIE1vZHVsYXJTcHJpdGVMaWJyYXJ5IGxpYnJhcnk7CiAgICAgICAg",
    "UmVjcnVpdEluc3RhbmNlIGJvdW5kUmVjcnVpdDsKICAgICAgICBib29sIHVpTW9kZTsKCiAgICAg",
    "ICAgQW5pbVN0YXRlIHN0YXRlID0gQW5pbVN0YXRlLklkbGU7CiAgICAgICAgZmxvYXQgc3RhdGVU",
    "aW1lOwogICAgICAgIGZsb2F0IHN0YXJ0T2Zmc2V0OwogICAgICAgIFZlY3RvcjMgYmFzZVNjYWxl",
    "ID0gVmVjdG9yMy5vbmU7CiAgICAgICAgVmVjdG9yMyBiYXNlTG9jYWxQb3M7CiAgICAgICAgYm9v",
    "bCBiYXNlQ2FwdHVyZWQ7CiAgICAgICAgQ29sb3JbXSBsYXllckJhc2VDb2xvcnMgPSBuZXcgQ29s",
    "b3JbNF07CiAgICAgICAgYm9vbCBwbGF5aW5nUmV2ZWFsOwogICAgICAgIENvcm91dGluZSBwcm9j",
    "ZWR1cmFsUm91dGluZTsKCiAgICAgICAgU3ByaXRlQW5pbUNsaXAgcG9zZUNsaXA7CiAgICAgICAg",
    "Ym9vbCBwb3NlTXVsdGk7CiAgICAgICAgLy8vIDxzdW1tYXJ5PldoZW4gdHJ1ZSwgbmV2ZXIgb3Zl",
    "cndyaXRlIGJvZHkgSW1hZ2UgZnJvbSBsaWJyYXJ5IGNsaXBzIChTdGFnZUxheW91dCBhc3NpZ24t",
    "b25seSkuPC9zdW1tYXJ5PgogICAgICAgIGJvb2wgbG9ja0JvZHlTcHJpdGU7CiAgICAgICAgLy8g",
    "dGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgcGVyLXNwcml0ZSBBdHRhY2sv",
    "RGVmZW5kIGZyb20gVGFiIDYgYmluZGluZ3MuCiAgICAgICAgU3ByaXRlQW5pbUNsaXAgYm91bmRB",
    "dHRhY2tDbGlwOwogICAgICAgIFNwcml0ZUFuaW1DbGlwIGJvdW5kRGVmZW5kQ2xpcDsKICAgICAg",
    "ICBTcHJpdGVBbmltQ2xpcCBib3VuZElkbGVDbGlwOwogICAgICAgIFNwcml0ZSBob21lQm9keVNw",
    "cml0ZTsKCiAgICAgICAgcHVibGljIHN0YXRpYyBNb2R1bGFyU3ByaXRlQW5pbWF0b3IgRW5zdXJl",
    "T24oR2FtZU9iamVjdCBnbykKICAgICAgICB7CiAgICAgICAgICAgIGlmIChnbyA9PSBudWxsKSBy",
    "ZXR1cm4gbnVsbDsKICAgICAgICAgICAgdmFyIGEgPSBnby5HZXRDb21wb25lbnQ8TW9kdWxhclNw",
    "cml0ZUFuaW1hdG9yPigpOwogICAgICAgICAgICBpZiAoYSA9PSBudWxsKSBhID0gZ28uQWRkQ29t",
    "cG9uZW50PE1vZHVsYXJTcHJpdGVBbmltYXRvcj4oKTsKICAgICAgICAgICAgcmV0dXJuIGE7CiAg",
    "ICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBMb2NrQm9keVNwcml0ZShib29sIGxvY2tlZCkg",
    "PT4gbG9ja0JvZHlTcHJpdGUgPSBsb2NrZWQ7CgogICAgICAgIC8vLyA8c3VtbWFyeT5QZXcgYXNz",
    "aWduLW9ubHk6IGJyZWF0aCBib2IgT0ssIG5vIGxpYnJhcnkgY2xpcCBmcmFtZXMgb24gYm9keS48",
    "L3N1bW1hcnk+CiAgICAgICAgcHVibGljIHZvaWQgQ29uZmlndXJlQXNzaWduZWRPbmx5UGFwZXJE",
    "b2xsKFBhcGVyRG9sbFNlYXRWaWV3IHNlYXQsIFJlY3J1aXRJbnN0YW5jZSByZWNydWl0KQogICAg",
    "ICAgIHsKICAgICAgICAgICAgaWYgKHNlYXQgPT0gbnVsbCkgcmV0dXJuOwogICAgICAgICAgICB1",
    "aU1vZGUgPSB0cnVlOwogICAgICAgICAgICBib3VuZFJlY3J1aXQgPSByZWNydWl0OwogICAgICAg",
    "ICAgICBsaWJyYXJ5ID0gbnVsbDsKICAgICAgICAgICAgbG9ja0JvZHlTcHJpdGUgPSB0cnVlOwog",
    "ICAgICAgICAgICBib2R5SW1nID0gc2VhdC5ib2R5TGF5ZXI7CiAgICAgICAgICAgIG91dGZpdElt",
    "ZyA9IG51bGw7CiAgICAgICAgICAgIGhlYWRJbWcgPSBudWxsOwogICAgICAgICAgICBwcm9wSW1n",
    "ID0gbnVsbDsKICAgICAgICAgICAgaWYgKHNlYXQub3V0Zml0TGF5ZXIgIT0gbnVsbCkgeyBzZWF0",
    "Lm91dGZpdExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQub3V0Zml0TGF5ZXIuZW5hYmxlZCA9IGZh",
    "bHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LmhlYWRMYXllciAhPSBudWxsKSB7IHNlYXQuaGVh",
    "ZExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQuaGVhZExheWVyLmVuYWJsZWQgPSBmYWxzZTsgfQog",
    "ICAgICAgICAgICBpZiAoc2VhdC5wcm9wTGF5ZXIgIT0gbnVsbCkgeyBzZWF0LnByb3BMYXllci5z",
    "cHJpdGUgPSBudWxsOyBzZWF0LnByb3BMYXllci5lbmFibGVkID0gZmFsc2U7IH0KICAgICAgICAg",
    "ICAgcG9zZUNsaXAgPSBudWxsOwogICAgICAgICAgICBwb3NlTXVsdGkgPSBmYWxzZTsKICAgICAg",
    "ICAgICAgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAgc3RhcnRPZmZzZXQgPSBVbml0eUVuZ2lu",
    "ZS5SYW5kb20uUmFuZ2UoMGYsIDEuNWYpOwogICAgICAgICAgICBzdGF0ZSA9IEFuaW1TdGF0ZS5J",
    "ZGxlOwogICAgICAgICAgICBzdGF0ZVRpbWUgPSAwZjsKICAgICAgICAgICAgZW5hYmxlZCA9IHRy",
    "dWU7CiAgICAgICAgfQoKICAgICAgICBwdWJsaWMgdm9pZCBDb25maWd1cmVQYXBlckRvbGwoUGFw",
    "ZXJEb2xsU2VhdFZpZXcgc2VhdCwgUmVjcnVpdEluc3RhbmNlIHJlY3J1aXQpCiAgICAgICAgewog",
    "ICAgICAgICAgICBpZiAoc2VhdCA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIHVpTW9kZSA9",
    "IHRydWU7CiAgICAgICAgICAgIGJvdW5kUmVjcnVpdCA9IHJlY3J1aXQ7CiAgICAgICAgICAgIGxv",
    "Y2tCb2R5U3ByaXRlID0gZmFsc2U7CiAgICAgICAgICAgIGxpYnJhcnkgPSBUb3duc2ZvbGtWaXN1",
    "YWxBcHBsaWVyLkxpYnJhcnkgPz8gTW9kdWxhclNwcml0ZUxpYnJhcnkuTG9hZCgpOwogICAgICAg",
    "ICAgICBib2R5SW1nID0gc2VhdC5ib2R5TGF5ZXI7CiAgICAgICAgICAgIC8vIFNpbmdsZS1zcHJp",
    "dGUgcnVudGltZSDigJQgbmV2ZXIgZHJpdmUgT3V0Zml0L0hlYWQvUHJvcCBsYXllcnMuCiAgICAg",
    "ICAgICAgIG91dGZpdEltZyA9IG51bGw7CiAgICAgICAgICAgIGhlYWRJbWcgPSBudWxsOwogICAg",
    "ICAgICAgICBwcm9wSW1nID0gbnVsbDsKICAgICAgICAgICAgaWYgKHNlYXQub3V0Zml0TGF5ZXIg",
    "IT0gbnVsbCkgeyBzZWF0Lm91dGZpdExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQub3V0Zml0TGF5",
    "ZXIuZW5hYmxlZCA9IGZhbHNlOyB9CiAgICAgICAgICAgIGlmIChzZWF0LmhlYWRMYXllciAhPSBu",
    "dWxsKSB7IHNlYXQuaGVhZExheWVyLnNwcml0ZSA9IG51bGw7IHNlYXQuaGVhZExheWVyLmVuYWJs",
    "ZWQgPSBmYWxzZTsgfQogICAgICAgICAgICBpZiAoc2VhdC5wcm9wTGF5ZXIgIT0gbnVsbCkgeyBz",
    "ZWF0LnByb3BMYXllci5zcHJpdGUgPSBudWxsOyBzZWF0LnByb3BMYXllci5lbmFibGVkID0gZmFs",
    "c2U7IH0KICAgICAgICAgICAgQ2FwdHVyZUJhc2UoKTsKICAgICAgICAgICAgUmVzb2x2ZUNsaXBz",
    "KCk7CiAgICAgICAgICAgIHN0YXJ0T2Zmc2V0ID0gVW5pdHlFbmdpbmUuUmFuZG9tLlJhbmdlKDBm",
    "LCAxLjVmKTsKICAgICAgICAgICAgc3RhdGUgPSBBbmltU3RhdGUuSWRsZTsKICAgICAgICAgICAg",
    "c3RhdGVUaW1lID0gMGY7CiAgICAgICAgICAgIEFwcGx5VW5zY291dGVkVGludChpbW1lZGlhdGU6",
    "IHRydWUpOwogICAgICAgICAgICBlbmFibGVkID0gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIHB1",
    "YmxpYyB2b2lkIENvbmZpZ3VyZUJhdHRsZUFjdG9yKFVuaXRWaXN1YWxBY3RvciBhY3RvcikKICAg",
    "ICAgICB7CiAgICAgICAgICAgIGlmIChhY3RvciA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAg",
    "IHVpTW9kZSA9IGZhbHNlOwogICAgICAgICAgICBib3VuZFJlY3J1aXQgPSBudWxsOwogICAgICAg",
    "ICAgICAvLyB0aXA6IHRhYjYtYmF0dGxlLXRva2VuLWxvY2sg4oCUIE5FVkVSIGxvYWQgTW9kdWxh",
    "clNwcml0ZUxpYnJhcnkgZm9yIGJhdHRsZSB0b2tlbnMuCiAgICAgICAgICAgIC8vIExpYnJhcnkg",
    "SWRsZS9Qb3NlIG11bHRpLWZyYW1lIGNsaXBzIG92ZXJ3cm90ZSBUYWIgNiBjbGFzcyBzbG90cyBl",
    "dmVyeSB0aWNrCiAgICAgICAgICAgIC8vIChsb29rZWQgbGlrZSBjaHVyY2gvc3BsaWNlZCBjaGFy",
    "YWN0ZXIgY3ljbGluZyBhZnRlciBSZXNvbHZlQmF0dGxlU3ByaXRlIHdhcyBzdGF0aWMpLgogICAg",
    "ICAgICAgICAvLyBBdHRhY2svRGVmZW5kIHN0aWxsIGJpbmQgZnJvbSBleGFjdC1zcHJpdGUgVGFi",
    "IDYgY29tYmF0IGFuaW1zIG9ubHkuCiAgICAgICAgICAgIGxpYnJhcnkgPSBudWxsOwogICAgICAg",
    "ICAgICBib2R5U3IgPSBhY3Rvci5zcHJpdGVSZW5kZXJlcjsKICAgICAgICAgICAgLy8gU2luZ2xl",
    "LXNwcml0ZSBiYXR0bGUg4oCUIGlnbm9yZSBPdXRmaXQvSGVhZC9Qcm9wIGNoaWxkcmVuLgogICAg",
    "ICAgICAgICBvdXRmaXRTciA9IG51bGw7CiAgICAgICAgICAgIGhlYWRTciA9IG51bGw7CiAgICAg",
    "ICAgICAgIHByb3BTciA9IG51bGw7CiAgICAgICAgICAgIGhvbWVCb2R5U3ByaXRlID0gYm9keVNy",
    "ICE9IG51bGwgPyBib2R5U3Iuc3ByaXRlIDogbnVsbDsKICAgICAgICAgICAgLy8gdGlwOiBhcmNo",
    "aXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgcmVzb2x2ZSBleGFjdC1zcHJpdGUgQXR0YWNr",
    "L0RlZmVuZCBhZnRlciBhcnR3b3JrIGFzc2lnbmVkLgogICAgICAgICAgICBUcnlCaW5kQ29tYmF0",
    "QW5pbXNGcm9tU3ByaXRlKGhvbWVCb2R5U3ByaXRlKTsKICAgICAgICAgICAgLy8gdGlwOiB0YWI2",
    "LWJhdHRsZS10b2tlbi1sb2NrIOKAlCBUYWIgNiBzdGF0aWMgY2xhc3Mgc3ByaXRlcyBzdGF5IG9u",
    "IGJvZHk7IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgICAgICAvLyB0aXA6",
    "IHN0YWJsZS10YWI2LWJhdHRsZS1zcHJpdGVzIOKAlCBUYWIgNiBzdGF0aWMgY2xhc3Mgc3ByaXRl",
    "cyBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3QgdW50b3VjaGVkLgogICAgICAgICAgICAv",
    "LyB0aXA6IGJhdHRsZS1jbGFzcy1zcHJpdGUtc2xvdHMg4oCUIGNvbXBhbmlvbiB0aXAgYnVtcDsg",
    "U29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAgICAgICAgIC8vIHRpcDogZml4LW1h",
    "bnVhbC1mYWNpbmctYnV0dG9ucyDigJQgY2FwdHVyZSBhZnRlciBVbml0VmlzdWFsQWN0b3IuQXBw",
    "bHlGYWNpbmdTY2FsZQogICAgICAgICAgICAvLyB0aXA6IGZpeC1zZXBhcmF0ZS1nb29kLWV2aWwt",
    "ZmFjaW5nIOKAlCBjYXB0dXJlIGFmdGVyIFVuaXRWaXN1YWxBY3Rvci5BcHBseUZhY2luZ1NjYWxl",
    "CiAgICAgICAgICAgIC8vIHNvIGJyZWF0aCBib2IgLyBkZWF0aCBsZXJwIGtlZXAgaW5kZXBlbmRl",
    "bnQgZmFjaW5nIChnb29kICt4IGVhc3QgLyBldmlsIOKIknggd2VzdCkuCiAgICAgICAgICAgIENh",
    "cHR1cmVCYXNlKCk7CiAgICAgICAgICAgIC8vIElkbGUgbXVsdGktZnJhbWUgT05MWSBmcm9tIGV4",
    "YWN0LXNwcml0ZSBUYWIgNiBiaW5kaW5nIOKAlCBuZXZlciBNb2R1bGFyU3ByaXRlTGlicmFyeS4K",
    "ICAgICAgICAgICAgcG9zZUNsaXAgPSBib3VuZElkbGVDbGlwICE9IG51bGwgJiYgYm91bmRJZGxl",
    "Q2xpcC5GcmFtZUNvdW50ID4gMSA/IGJvdW5kSWRsZUNsaXAgOiBudWxsOwogICAgICAgICAgICBw",
    "b3NlTXVsdGkgPSBwb3NlQ2xpcCAhPSBudWxsOwogICAgICAgICAgICBzdGFydE9mZnNldCA9IFVu",
    "aXR5RW5naW5lLlJhbmRvbS5SYW5nZSgwZiwgMS41Zik7CiAgICAgICAgICAgIHN0YXRlID0gQW5p",
    "bVN0YXRlLklkbGU7CiAgICAgICAgICAgIHN0YXRlVGltZSA9IDBmOwogICAgICAgICAgICAvLyBS",
    "ZS1hc3NlcnQgVGFiIDYgZGVzaWduYXRlZCBhcnR3b3JrIChsaWJyYXJ5IGN5Y2xlIHBhdGggcmVt",
    "b3ZlZCkuCiAgICAgICAgICAgIGlmIChob21lQm9keVNwcml0ZSAhPSBudWxsKQogICAgICAgICAg",
    "ICAgICAgU2V0TGF5ZXJTcHJpdGUoMCwgaG9tZUJvZHlTcHJpdGUpOwogICAgICAgICAgICBlbmFi",
    "bGVkID0gdHJ1ZTsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAgICAvLy8g",
    "QXR0YWNoIEFyY2hpdGVjdCBUYWIgNiBBdHRhY2svRGVmZW5kIGZsaXBib29rcyBmb3IgdGhpcyBl",
    "eGFjdCBiYXR0bGUgc3ByaXRlLgogICAgICAgIC8vLyB0aXA6IGFyY2hpdGVjdC1zcHJpdGUtY29t",
    "YmF0LWFuaW1zCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBCaW5k",
    "U3ByaXRlQ29tYmF0QW5pbXMoU3ByaXRlQ29tYmF0QW5pbUJpbmRpbmcgYmluZGluZykKICAgICAg",
    "ICB7CiAgICAgICAgICAgIGJvdW5kQXR0YWNrQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5k",
    "RGVmZW5kQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5kSWRsZUNsaXAgPSBudWxsOwogICAg",
    "ICAgICAgICBpZiAoYmluZGluZyA9PSBudWxsKSByZXR1cm47CiAgICAgICAgICAgIGJpbmRpbmcu",
    "RW5zdXJlTGlzdHMoKTsKICAgICAgICAgICAgaWYgKGJpbmRpbmcuSGFzQXR0YWNrKSBib3VuZEF0",
    "dGFja0NsaXAgPSBiaW5kaW5nLmF0dGFja0NsaXA7CiAgICAgICAgICAgIGlmIChiaW5kaW5nLkhh",
    "c0RlZmVuZCkgYm91bmREZWZlbmRDbGlwID0gYmluZGluZy5kZWZlbmRDbGlwOwogICAgICAgICAg",
    "ICBpZiAoYmluZGluZy5hbmNob3JTcHJpdGUgIT0gbnVsbCkKICAgICAgICAgICAgICAgIGhvbWVC",
    "b2R5U3ByaXRlID0gYmluZGluZy5hbmNob3JTcHJpdGU7CiAgICAgICAgfQoKICAgICAgICBwdWJs",
    "aWMgdm9pZCBUcnlCaW5kQ29tYmF0QW5pbXNGcm9tU3ByaXRlKFNwcml0ZSBzcCkKICAgICAgICB7",
    "CiAgICAgICAgICAgIGJvdW5kQXR0YWNrQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5kRGVm",
    "ZW5kQ2xpcCA9IG51bGw7CiAgICAgICAgICAgIGJvdW5kSWRsZUNsaXAgPSBudWxsOwogICAgICAg",
    "ICAgICBpZiAoc3AgIT0gbnVsbCkgaG9tZUJvZHlTcHJpdGUgPSBzcDsKICAgICAgICAgICAgaWYg",
    "KHNwID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgdHJ5CiAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgIHZhciBiaW5kaW5nID0gQmF0dGxlR29vZEV2aWxTcHJpdGVQb29sQXBwbGllci5G",
    "aW5kQ29tYmF0QW5pbUJpbmRpbmcoc3ApOwogICAgICAgICAgICAgICAgQmluZFNwcml0ZUNvbWJh",
    "dEFuaW1zKGJpbmRpbmcpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIGNhdGNoIHsgLyogc29m",
    "dC1mYWlsIOKGkiBsaWJyYXJ5IC8gcHJvY2VkdXJhbCAqLyB9CiAgICAgICAgfQoKICAgICAgICAv",
    "Ly8gPHN1bW1hcnk+UmUtcmVhZCBsb2NhbFNjYWxlIGFmdGVyIFVuaXRWaXN1YWxBY3RvciByZS1h",
    "c3NlcnRzIGZhY2luZyAoYXJ0LWxlZnQgcnVsZSkuPC9zdW1tYXJ5PgogICAgICAgIHB1YmxpYyB2",
    "b2lkIFJlY2FwdHVyZUJhc2VTY2FsZSgpCiAgICAgICAgewogICAgICAgICAgICBDYXB0dXJlQmFz",
    "ZSgpOwogICAgICAgIH0KCiAgICAgICAgcHVibGljIHZvaWQgUGxheShBbmltU3RhdGUgbmV4dCkK",
    "ICAgICAgICB7CiAgICAgICAgICAgIGlmIChuZXh0ID09IHN0YXRlICYmIG5leHQgPT0gQW5pbVN0",
    "YXRlLklkbGUpIHJldHVybjsKICAgICAgICAgICAgc3RhdGUgPSBuZXh0OwogICAgICAgICAgICBz",
    "dGF0ZVRpbWUgPSAwZjsKICAgICAgICAgICAgaWYgKHByb2NlZHVyYWxSb3V0aW5lICE9IG51bGwp",
    "CiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIFN0b3BDb3JvdXRpbmUocHJvY2VkdXJhbFJv",
    "dXRpbmUpOwogICAgICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBudWxsOwogICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg",
    "4oCUIHJlc3RvcmUgaWRsZS9ib2R5IHNwcml0ZSB3aGVuIEF0dGFjay9EZWZlbmQgZW5kcy4KICAg",
    "ICAgICAgICAgaWYgKG5leHQgPT0gQW5pbVN0YXRlLklkbGUgJiYgaG9tZUJvZHlTcHJpdGUgIT0g",
    "bnVsbCAmJiAhcG9zZU11bHRpKQogICAgICAgICAgICAgICAgU2V0TGF5ZXJTcHJpdGUoMCwgaG9t",
    "ZUJvZHlTcHJpdGUpOwogICAgICAgICAgICBpZiAoIUhhc011bHRpRnJhbWVGb3IobmV4dCkpCiAg",
    "ICAgICAgICAgICAgICBwcm9jZWR1cmFsUm91dGluZSA9IFN0YXJ0Q29yb3V0aW5lKFByb2NlZHVy",
    "YWxSb3V0aW5lKG5leHQpKTsKICAgICAgICB9CgogICAgICAgIC8vLyA8c3VtbWFyeT4KICAgICAg",
    "ICAvLy8gSGlyZSByZXZlYWwgVkZYIG9ubHkgKHRpbnQg4oaSIHdoaXRlLCAxLjA4w5cgcG9wLCBn",
    "b2xkIGNvaW4gYnVyc3QpLgogICAgICAgIC8vLyB0aXA6IHdhcmJhbmQtaW50ZWwtdGhpZWYg4oCU",
    "IG11c3QgTk9UIGZyZWUtdW5sb2NrIFNjb3V0IC8gaW50ZWwgdGllcnMgKGhpcmUg4omgIFNjb3V0",
    "IDEwZykuCiAgICAgICAgLy8vIDwvc3VtbWFyeT4KICAgICAgICBwdWJsaWMgdm9pZCBQbGF5UmVj",
    "cnVpdFJldmVhbCgpCiAgICAgICAgewogICAgICAgICAgICBpZiAoIWlzQWN0aXZlQW5kRW5hYmxl",
    "ZCkgcmV0dXJuOwogICAgICAgICAgICAvLyB0aXA6IHdhcmJhbmQtaW50ZWwtdGhpZWYg4oCUIGhp",
    "cmUgcmV2ZWFsIGRvZXMgTk9UIGZyZWUtdW5sb2NrIFNjb3V0IC8gaW50ZWwgKGdhdGVzIG1hdGNo",
    "IGNodXJjaCkuCiAgICAgICAgICAgIGlmIChwcm9jZWR1cmFsUm91dGluZSAhPSBudWxsKSBTdG9w",
    "Q29yb3V0aW5lKHByb2NlZHVyYWxSb3V0aW5lKTsKICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRp",
    "bmUgPSBTdGFydENvcm91dGluZShSZWNydWl0UmV2ZWFsUm91dGluZSgpKTsKICAgICAgICB9Cgog",
    "ICAgICAgIHZvaWQgVXBkYXRlKCkKICAgICAgICB7CiAgICAgICAgICAgIGlmICghYmFzZUNhcHR1",
    "cmVkKSBDYXB0dXJlQmFzZSgpOwogICAgICAgICAgICBpZiAocGxheWluZ1JldmVhbCkgcmV0dXJu",
    "OwogICAgICAgICAgICBzdGF0ZVRpbWUgKz0gVGltZS51bnNjYWxlZERlbHRhVGltZTsKICAgICAg",
    "ICAgICAgaWYgKHN0YXRlID09IEFuaW1TdGF0ZS5JZGxlKQogICAgICAgICAgICAgICAgVGlja0lk",
    "bGUoc3RhdGVUaW1lICsgc3RhcnRPZmZzZXQpOwogICAgICAgICAgICBlbHNlIGlmIChIYXNNdWx0",
    "aUZyYW1lRm9yKHN0YXRlKSkKICAgICAgICAgICAgICAgIFRpY2tDbGlwU3RhdGUoc3RhdGUsIHN0",
    "YXRlVGltZSk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFRpY2tJZGxlKGZsb2F0IHQpCiAgICAg",
    "ICAgewogICAgICAgICAgICBpZiAocG9zZU11bHRpKQogICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICAvLyBTaW5nbGUgU3ByaXRlIGNhdGVnb3J5IGNsaXAgb24gYm9keSBvbmx5LgogICAgICAg",
    "ICAgICAgICAgQXBwbHlDbGlwRnJhbWUocG9zZUNsaXAsIHBvc2VNdWx0aSwgMCwgdCk7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICAgICAgZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAv",
    "LyBQcm9jZWR1cmFsIGJyZWF0aCBib2IgMS4wIOKGlCAxLjAzCiAgICAgICAgICAgICAgICBmbG9h",
    "dCBib2IgPSAxZiArIDAuMDNmICogTWF0aGYuU2luKHQgKiAyLjJmKTsKICAgICAgICAgICAgICAg",
    "IHRyYW5zZm9ybS5sb2NhbFNjYWxlID0gbmV3IFZlY3RvcjMoYmFzZVNjYWxlLngsIGJhc2VTY2Fs",
    "ZS55ICogYm9iLCBiYXNlU2NhbGUueik7CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAgICAg",
    "IHZvaWQgVGlja0NsaXBTdGF0ZShBbmltU3RhdGUgcywgZmxvYXQgdCkKICAgICAgICB7CiAgICAg",
    "ICAgICAgIHN0cmluZyBuYW1lID0gQ2xpcE5hbWUocyk7CiAgICAgICAgICAgIHZhciBwID0gRmlu",
    "ZFNwcml0ZUNsaXAobmFtZSkgPz8gcG9zZUNsaXA7CiAgICAgICAgICAgIC8vIHRpcDogYXJjaGl0",
    "ZWN0LXNwcml0ZS1jb21iYXQtYW5pbXMg4oCUIGFsbG93IDEtZnJhbWUgQXR0YWNrL0RlZmVuZCBo",
    "b2xkcy4KICAgICAgICAgICAgQXBwbHlDbGlwRnJhbWUocCwgcCAhPSBudWxsICYmIHAuRnJhbWVD",
    "b3VudCA+IDAsIDAsIHQpOwogICAgICAgICAgICBmbG9hdCBkdXIgPSBFc3RpbWF0ZUNsaXBEdXJh",
    "dGlvbihwKTsKICAgICAgICAgICAgaWYgKCFJc0xvb3BpbmcocykgJiYgdCA+PSBkdXIpCiAgICAg",
    "ICAgICAgICAgICBQbGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAgICAgICB9CgogICAgICAgIElFbnVt",
    "ZXJhdG9yIFByb2NlZHVyYWxSb3V0aW5lKEFuaW1TdGF0ZSBzKQogICAgICAgIHsKICAgICAgICAg",
    "ICAgc3dpdGNoIChzKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBjYXNlIEFuaW1TdGF0",
    "ZS5BdHRhY2s6CiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgLy8gTHVuZ2Ug",
    "dG93YXJkIG9wcG9uZW50OiBnb29kICgrc2NhbGUueCBlYXN0KSDihpIgK1g7IGV2aWwgKOKIknNj",
    "YWxlLngpIOKGkiDiiJJYLgogICAgICAgICAgICAgICAgICAgIC8vIHRpcDogZml4LXNlcGFyYXRl",
    "LWdvb2QtZXZpbC1mYWNpbmcKICAgICAgICAgICAgICAgICAgICBmbG9hdCBmYWNpbmcgPSBNYXRo",
    "Zi5TaWduKGJhc2VTY2FsZS54KTsKICAgICAgICAgICAgICAgICAgICBpZiAoTWF0aGYuQXBwcm94",
    "aW1hdGVseShmYWNpbmcsIDBmKSkgZmFjaW5nID0gMWY7CiAgICAgICAgICAgICAgICAgICAgZmxv",
    "YXQgbHVuZ2VkID0gdWlNb2RlID8gMThmIDogMC4zNWY7CiAgICAgICAgICAgICAgICAgICAgVmVj",
    "dG9yMyBwZWFrID0gYmFzZUxvY2FsUG9zICsgbmV3IFZlY3RvcjMoZmFjaW5nICogbHVuZ2VkLCAw",
    "ZiwgMGYpOwogICAgICAgICAgICAgICAgICAgIGZsb2F0IHQgPSAwZjsKICAgICAgICAgICAgICAg",
    "ICAgICB3aGlsZSAodCA8IDAuMWYpCiAgICAgICAgICAgICAgICAgICAgewogICAgICAgICAgICAg",
    "ICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IFZlY3RvcjMuTGVycChiYXNlTG9j",
    "YWxQb3MsIHBlYWssIHQgLyAwLjFmKTsKICAgICAgICAgICAgICAgICAgICAgICAgdCArPSBUaW1l",
    "LmRlbHRhVGltZTsKICAgICAgICAgICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAg",
    "ICAgICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgICAgIHQgPSAwZjsKICAgICAgICAg",
    "ICAgICAgICAgICB3aGlsZSAodCA8IDAuMTJmKQogICAgICAgICAgICAgICAgICAgIHsKICAgICAg",
    "ICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBWZWN0b3IzLkxlcnAo",
    "cGVhaywgYmFzZUxvY2FsUG9zLCB0IC8gMC4xMmYpOwogICAgICAgICAgICAgICAgICAgICAgICB0",
    "ICs9IFRpbWUuZGVsdGFUaW1lOwogICAgICAgICAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4g",
    "bnVsbDsKICAgICAgICAgICAgICAgICAgICB9CiAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3Jt",
    "LmxvY2FsUG9zaXRpb24gPSBiYXNlTG9jYWxQb3M7CiAgICAgICAgICAgICAgICAgICAgUGxheShB",
    "bmltU3RhdGUuSWRsZSk7CiAgICAgICAgICAgICAgICAgICAgYnJlYWs7CiAgICAgICAgICAgICAg",
    "ICB9CiAgICAgICAgICAgICAgICBjYXNlIEFuaW1TdGF0ZS5IaXQ6CiAgICAgICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICAgICAgRmxhc2hMYXllcnMoQ29sb3Iud2hpdGUpOwogICAgICAgICAg",
    "ICAgICAgICAgIGZsb2F0IGZhY2luZ0hpdCA9IE1hdGhmLlNpZ24oYmFzZVNjYWxlLngpOwogICAg",
    "ICAgICAgICAgICAgICAgIGlmIChNYXRoZi5BcHByb3hpbWF0ZWx5KGZhY2luZ0hpdCwgMGYpKSBm",
    "YWNpbmdIaXQgPSAxZjsKICAgICAgICAgICAgICAgICAgICBWZWN0b3IzIGtub2NrID0gYmFzZUxv",
    "Y2FsUG9zICsgbmV3IFZlY3RvcjMoZmFjaW5nSGl0ICogKHVpTW9kZSA/IC0xMGYgOiAtMC4yZiks",
    "IDBmLCAwZik7CiAgICAgICAgICAgICAgICAgICAgdHJhbnNmb3JtLmxvY2FsUG9zaXRpb24gPSBr",
    "bm9jazsKICAgICAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbmV3IFdhaXRGb3JTZWNvbmRz",
    "KDAuMDdmKTsKICAgICAgICAgICAgICAgICAgICBSZXN0b3JlTGF5ZXJDb2xvcnMoKTsKICAgICAg",
    "ICAgICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAgICAgICAgICAgd2hpbGUgKHQg",
    "PCAwLjEyZikKICAgICAgICAgICAgICAgICAgICB7CiAgICAgICAgICAgICAgICAgICAgICAgIHRy",
    "YW5zZm9ybS5sb2NhbFBvc2l0aW9uID0gVmVjdG9yMy5MZXJwKGtub2NrLCBiYXNlTG9jYWxQb3Ms",
    "IHQgLyAwLjEyZik7CiAgICAgICAgICAgICAgICAgICAgICAgIHQgKz0gVGltZS5kZWx0YVRpbWU7",
    "CiAgICAgICAgICAgICAgICAgICAgICAgIHlpZWxkIHJldHVybiBudWxsOwogICAgICAgICAgICAg",
    "ICAgICAgIH0KICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxQb3NpdGlvbiA9IGJh",
    "c2VMb2NhbFBvczsKICAgICAgICAgICAgICAgICAgICBQbGF5KEFuaW1TdGF0ZS5JZGxlKTsKICAg",
    "ICAgICAgICAgICAgICAgICBicmVhazsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAg",
    "IGNhc2UgQW5pbVN0YXRlLkRlYXRoOgogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAg",
    "ICAgIFNwYXduQnVyc3QobmV3IENvbG9yKDAuN2YsIDAuNzVmLCAwLjg1ZiwgMWYpLCAxMCk7CiAg",
    "ICAgICAgICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICAgICAgICAgIFF1YXRl",
    "cm5pb24gc3RhcnQgPSB0cmFuc2Zvcm0ubG9jYWxSb3RhdGlvbjsKICAgICAgICAgICAgICAgICAg",
    "ICBRdWF0ZXJuaW9uIHRpbHQgPSBRdWF0ZXJuaW9uLkV1bGVyKDBmLCAwZiwgdWlNb2RlID8gLTI4",
    "ZiA6IC00MGYpOwogICAgICAgICAgICAgICAgICAgIHdoaWxlICh0IDwgMC4zNWYpCiAgICAgICAg",
    "ICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgICAgICBmbG9hdCB1ID0gdCAvIDAuMzVm",
    "OwogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxSb3RhdGlvbiA9IFF1YXRl",
    "cm5pb24uU2xlcnAoc3RhcnQsIHRpbHQsIHUpOwogICAgICAgICAgICAgICAgICAgICAgICBTZXRM",
    "YXllcnNBbHBoYSgxZiAtIHUpOwogICAgICAgICAgICAgICAgICAgICAgICB0cmFuc2Zvcm0ubG9j",
    "YWxTY2FsZSA9IFZlY3RvcjMuTGVycChiYXNlU2NhbGUsIGJhc2VTY2FsZSAqIDAuODVmLCB1KTsK",
    "ICAgICAgICAgICAgICAgICAgICAgICAgdCArPSBUaW1lLmRlbHRhVGltZTsKICAgICAgICAgICAg",
    "ICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAgICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICAgICAgICAgIFNldExheWVyc0FscGhhKDBmKTsKICAgICAgICAgICAgICAgICAgICBi",
    "cmVhazsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGRlZmF1bHQ6CiAgICAgICAg",
    "ICAgICAgICAgICAgUGxheShBbmltU3RhdGUuSWRsZSk7CiAgICAgICAgICAgICAgICAgICAgYnJl",
    "YWs7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgcHJvY2VkdXJhbFJvdXRpbmUgPSBudWxsOwog",
    "ICAgICAgIH0KCiAgICAgICAgSUVudW1lcmF0b3IgUmVjcnVpdFJldmVhbFJvdXRpbmUoKQogICAg",
    "ICAgIHsKICAgICAgICAgICAgcGxheWluZ1JldmVhbCA9IHRydWU7CiAgICAgICAgICAgIFNwYXdu",
    "R29sZENvaW5CdXJzdCgpOwogICAgICAgICAgICBmbG9hdCB0ID0gMGY7CiAgICAgICAgICAgIENv",
    "bG9yIGZyb20gPSBVbnNjb3V0ZWRUaW50OwogICAgICAgICAgICBDb2xvciB0byA9IENvbG9yLndo",
    "aXRlOwogICAgICAgICAgICBWZWN0b3IzIHBvcCA9IGJhc2VTY2FsZSAqIDEuMDhmOwogICAgICAg",
    "ICAgICB3aGlsZSAodCA8IDAuMjhmKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBmbG9h",
    "dCB1ID0gdCAvIDAuMjhmOwogICAgICAgICAgICAgICAgTXVsdGlwbHlMYXllclRpbnRzKENvbG9y",
    "LkxlcnAoZnJvbSwgdG8sIHUpKTsKICAgICAgICAgICAgICAgIHRyYW5zZm9ybS5sb2NhbFNjYWxl",
    "ID0gVmVjdG9yMy5MZXJwKGJhc2VTY2FsZSwgcG9wLCBNYXRoZi5TaW4odSAqIE1hdGhmLlBJKSk7",
    "CiAgICAgICAgICAgICAgICB0ICs9IFRpbWUudW5zY2FsZWREZWx0YVRpbWU7CiAgICAgICAgICAg",
    "ICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAgICAgICAgfQogICAgICAgICAgICBNdWx0aXBs",
    "eUxheWVyVGludHMoQ29sb3Iud2hpdGUpOwogICAgICAgICAgICB0cmFuc2Zvcm0ubG9jYWxTY2Fs",
    "ZSA9IGJhc2VTY2FsZTsKICAgICAgICAgICAgcGxheWluZ1JldmVhbCA9IGZhbHNlOwogICAgICAg",
    "ICAgICBwcm9jZWR1cmFsUm91dGluZSA9IG51bGw7CiAgICAgICAgICAgIFBsYXkoQW5pbVN0YXRl",
    "LklkbGUpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBSZXNvbHZlQ2xpcHMoKQogICAgICAgIHsK",
    "ICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJhdC1hbmltcyDigJQgcHJl",
    "ZmVyIHBlci1zcHJpdGUgaWRsZSB3aGVuIGJvdW5kOyBlbHNlIGxpYnJhcnkuCiAgICAgICAgICAg",
    "IC8vIHRpcDogdGFiNi1iYXR0bGUtdG9rZW4tbG9jayDigJQgYmF0dGxlIGFjdG9ycyBzZXQgbGli",
    "cmFyeT1udWxsOyBwZXdzIG1heSBzdGlsbCB1c2UgbGlicmFyeSBJZGxlLgogICAgICAgICAgICBw",
    "b3NlQ2xpcCA9IGJvdW5kSWRsZUNsaXAgIT0gbnVsbCAmJiBib3VuZElkbGVDbGlwLkZyYW1lQ291",
    "bnQgPiAwCiAgICAgICAgICAgICAgICA/IGJvdW5kSWRsZUNsaXAKICAgICAgICAgICAgICAgIDog",
    "RmluZFNwcml0ZUNsaXAoU3ByaXRlQW5pbUNsaXAuSWRsZSk7CiAgICAgICAgICAgIHBvc2VNdWx0",
    "aSA9IHBvc2VDbGlwICE9IG51bGwgJiYgcG9zZUNsaXAuRnJhbWVDb3VudCA+IDE7CiAgICAgICAg",
    "fQoKICAgICAgICBTcHJpdGVBbmltQ2xpcCBGaW5kU3ByaXRlQ2xpcChzdHJpbmcgY2xpcE5hbWUp",
    "CiAgICAgICAgewogICAgICAgICAgICBpZiAoc3RyaW5nLklzTnVsbE9yRW1wdHkoY2xpcE5hbWUp",
    "KSByZXR1cm4gbnVsbDsKICAgICAgICAgICAgLy8gdGlwOiBhcmNoaXRlY3Qtc3ByaXRlLWNvbWJh",
    "dC1hbmltcyDigJQgZXhhY3Qtc3ByaXRlIG92ZXJyaWRlcyBiZWF0IGdsb2JhbCBsaWJyYXJ5IGNs",
    "aXBzLgogICAgICAgICAgICBpZiAoc3RyaW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNs",
    "aXAuQXR0YWNrLCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVDYXNlKQogICAgICAgICAg",
    "ICAgICAgJiYgYm91bmRBdHRhY2tDbGlwICE9IG51bGwgJiYgYm91bmRBdHRhY2tDbGlwLkZyYW1l",
    "Q291bnQgPiAwKQogICAgICAgICAgICAgICAgcmV0dXJuIGJvdW5kQXR0YWNrQ2xpcDsKICAgICAg",
    "ICAgICAgaWYgKChzdHJpbmcuRXF1YWxzKGNsaXBOYW1lLCBTcHJpdGVBbmltQ2xpcC5IaXQsIFN0",
    "cmluZ0NvbXBhcmlzb24uT3JkaW5hbElnbm9yZUNhc2UpCiAgICAgICAgICAgICAgICAgfHwgc3Ry",
    "aW5nLkVxdWFscyhjbGlwTmFtZSwgU3ByaXRlQW5pbUNsaXAuRGVmZW5kLCBTdHJpbmdDb21wYXJp",
    "c29uLk9yZGluYWxJZ25vcmVDYXNlKSkKICAgICAgICAgICAgICAgICYmIGJvdW5kRGVmZW5kQ2xp",
    "cCAhPSBudWxsICYmIGJvdW5kRGVmZW5kQ2xpcC5GcmFtZUNvdW50ID4gMCkKICAgICAgICAgICAg",
    "ICAgIHJldHVybiBib3VuZERlZmVuZENsaXA7CiAgICAgICAgICAgIGlmIChzdHJpbmcuRXF1YWxz",
    "KGNsaXBOYW1lLCBTcHJpdGVBbmltQ2xpcC5JZGxlLCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJ",
    "Z25vcmVDYXNlKQogICAgICAgICAgICAgICAgJiYgYm91bmRJZGxlQ2xpcCAhPSBudWxsICYmIGJv",
    "dW5kSWRsZUNsaXAuRnJhbWVDb3VudCA+IDApCiAgICAgICAgICAgICAgICByZXR1cm4gYm91bmRJ",
    "ZGxlQ2xpcDsKICAgICAgICAgICAgaWYgKGxpYnJhcnkgPT0gbnVsbCkgcmV0dXJuIG51bGw7CiAg",
    "ICAgICAgICAgIHZhciBmcm9tTGliID0gbGlicmFyeS5GaW5kQW5pbUNsaXAoIlNwcml0ZSIsIGNs",
    "aXBOYW1lKQogICAgICAgICAgICAgICAgICAgICAgICAgID8/IGxpYnJhcnkuRmluZEFuaW1DbGlw",
    "KCJQb3NlIiwgY2xpcE5hbWUpOwogICAgICAgICAgICAvLyBEZWZlbmQgYmluZGluZ3MgYWxzbyBh",
    "bnN3ZXIgSGl0IGxvb2t1cHMgd2hlbiBsaWJyYXJ5IG9ubHkgaGFzIEhpdC4KICAgICAgICAgICAg",
    "aWYgKGZyb21MaWIgPT0gbnVsbAogICAgICAgICAgICAgICAgJiYgc3RyaW5nLkVxdWFscyhjbGlw",
    "TmFtZSwgU3ByaXRlQW5pbUNsaXAuSGl0LCBTdHJpbmdDb21wYXJpc29uLk9yZGluYWxJZ25vcmVD",
    "YXNlKSkKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgZnJvbUxpYiA9IGxpYnJhcnkuRmlu",
    "ZEFuaW1DbGlwKCJTcHJpdGUiLCBTcHJpdGVBbmltQ2xpcC5EZWZlbmQpCiAgICAgICAgICAgICAg",
    "ICAgICAgICAgICAgPz8gbGlicmFyeS5GaW5kQW5pbUNsaXAoIlBvc2UiLCBTcHJpdGVBbmltQ2xp",
    "cC5EZWZlbmQpOwogICAgICAgICAgICB9CiAgICAgICAgICAgIHJldHVybiBmcm9tTGliOwogICAg",
    "ICAgIH0KCiAgICAgICAgYm9vbCBIYXNNdWx0aUZyYW1lRm9yKEFuaW1TdGF0ZSBzKQogICAgICAg",
    "IHsKICAgICAgICAgICAgdmFyIHAgPSBGaW5kU3ByaXRlQ2xpcChDbGlwTmFtZShzKSk7CiAgICAg",
    "ICAgICAgIC8vIFNpbmdsZS1mcmFtZSBBdHRhY2svRGVmZW5kIHN0aWxsIGNvdW50cyDigJQgcHJv",
    "Y2VkdXJhbCBsdW5nZSBvbmx5IHdoZW4gdW5ib3VuZC4KICAgICAgICAgICAgaWYgKHMgPT0gQW5p",
    "bVN0YXRlLkF0dGFjayB8fCBzID09IEFuaW1TdGF0ZS5IaXQpCiAgICAgICAgICAgICAgICByZXR1",
    "cm4gcCAhPSBudWxsICYmIHAuRnJhbWVDb3VudCA+IDA7CiAgICAgICAgICAgIHJldHVybiBwICE9",
    "IG51bGwgJiYgcC5GcmFtZUNvdW50ID4gMTsKICAgICAgICB9CgogICAgICAgIHN0YXRpYyBzdHJp",
    "bmcgQ2xpcE5hbWUoQW5pbVN0YXRlIHMpID0+IHMgc3dpdGNoCiAgICAgICAgewogICAgICAgICAg",
    "ICBBbmltU3RhdGUuQXR0YWNrID0+IFNwcml0ZUFuaW1DbGlwLkF0dGFjaywKICAgICAgICAgICAg",
    "QW5pbVN0YXRlLkhpdCA9PiBTcHJpdGVBbmltQ2xpcC5IaXQsCiAgICAgICAgICAgIEFuaW1TdGF0",
    "ZS5EZWF0aCA9PiBTcHJpdGVBbmltQ2xpcC5EZWF0aCwKICAgICAgICAgICAgXyA9PiBTcHJpdGVB",
    "bmltQ2xpcC5JZGxlCiAgICAgICAgfTsKCiAgICAgICAgc3RhdGljIGJvb2wgSXNMb29waW5nKEFu",
    "aW1TdGF0ZSBzKSA9PiBzID09IEFuaW1TdGF0ZS5JZGxlOwoKICAgICAgICBzdGF0aWMgZmxvYXQg",
    "RXN0aW1hdGVDbGlwRHVyYXRpb24ocGFyYW1zIFNwcml0ZUFuaW1DbGlwW10gY2xpcHMpCiAgICAg",
    "ICAgewogICAgICAgICAgICBmbG9hdCBiZXN0ID0gMC4yNWY7CiAgICAgICAgICAgIGZvcmVhY2gg",
    "KHZhciBjIGluIGNsaXBzKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBpZiAoYyA9PSBu",
    "dWxsIHx8IGMuRnJhbWVDb3VudCA8PSAwKSBjb250aW51ZTsKICAgICAgICAgICAgICAgIGZsb2F0",
    "IGQgPSBjLkZyYW1lQ291bnQgLyBNYXRoZi5NYXgoMC4xZiwgYy5mcmFtZXNQZXJTZWNvbmQpOwog",
    "ICAgICAgICAgICAgICAgaWYgKGQgPiBiZXN0KSBiZXN0ID0gZDsKICAgICAgICAgICAgfQogICAg",
    "ICAgICAgICByZXR1cm4gYmVzdDsKICAgICAgICB9CgogICAgICAgIHZvaWQgQXBwbHlDbGlwRnJh",
    "bWUoU3ByaXRlQW5pbUNsaXAgY2xpcCwgYm9vbCBtdWx0aSwgaW50IGxheWVyLCBmbG9hdCB0KQog",
    "ICAgICAgIHsKICAgICAgICAgICAgaWYgKCFtdWx0aSB8fCBjbGlwID09IG51bGwgfHwgY2xpcC5G",
    "cmFtZUNvdW50ID09IDApIHJldHVybjsKICAgICAgICAgICAgaW50IGZyYW1lID0gTWF0aGYuRmxv",
    "b3JUb0ludCh0ICogTWF0aGYuTWF4KDAuMWYsIGNsaXAuZnJhbWVzUGVyU2Vjb25kKSk7CiAgICAg",
    "ICAgICAgIGlmIChjbGlwLmxvb3ApIGZyYW1lICU9IGNsaXAuRnJhbWVDb3VudDsKICAgICAgICAg",
    "ICAgZWxzZSBmcmFtZSA9IE1hdGhmLk1pbihmcmFtZSwgY2xpcC5GcmFtZUNvdW50IC0gMSk7CiAg",
    "ICAgICAgICAgIFNwcml0ZSBzcCA9IGNsaXAuRnJhbWVBdChmcmFtZSk7CiAgICAgICAgICAgIFNl",
    "dExheWVyU3ByaXRlKGxheWVyLCBzcCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFNldExheWVy",
    "U3ByaXRlKGludCBsYXllciwgU3ByaXRlIHNwKQogICAgICAgIHsKICAgICAgICAgICAgaWYgKHNw",
    "ID09IG51bGwpIHJldHVybjsKICAgICAgICAgICAgLy8gU3RhZ2VMYXlvdXQgYXNzaWduLW9ubHkg",
    "cGV3czogbmV2ZXIgcmUtcGFpbnQgYm9keSBmcm9tIGxpYnJhcnkgY2xpcHMuCiAgICAgICAgICAg",
    "IGlmIChsb2NrQm9keVNwcml0ZSAmJiBsYXllciA9PSAwKSByZXR1cm47CiAgICAgICAgICAgIGlm",
    "ICh1aU1vZGUpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIEltYWdlIGltZyA9IExheWVy",
    "SW1hZ2UobGF5ZXIpOwogICAgICAgICAgICAgICAgaWYgKGltZyAhPSBudWxsKSB7IGltZy5zcHJp",
    "dGUgPSBzcDsgaW1nLmVuYWJsZWQgPSB0cnVlOyB9CiAgICAgICAgICAgIH0KICAgICAgICAgICAg",
    "ZWxzZQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBTcHJpdGVSZW5kZXJlciBzciA9IExh",
    "eWVyU3IobGF5ZXIpOwogICAgICAgICAgICAgICAgaWYgKHNyICE9IG51bGwpIHsgc3Iuc3ByaXRl",
    "ID0gc3A7IHNyLmVuYWJsZWQgPSB0cnVlOyB9CiAgICAgICAgICAgIH0KICAgICAgICB9CgogICAg",
    "ICAgIEltYWdlIExheWVySW1hZ2UoaW50IGkpID0+IGkgc3dpdGNoIHsgMCA9PiBib2R5SW1nLCAx",
    "ID0+IG91dGZpdEltZywgMiA9PiBoZWFkSW1nLCAzID0+IHByb3BJbWcsIF8gPT4gbnVsbCB9Owog",
    "ICAgICAgIFNwcml0ZVJlbmRlcmVyIExheWVyU3IoaW50IGkpID0+IGkgc3dpdGNoIHsgMCA9PiBi",
    "b2R5U3IsIDEgPT4gb3V0Zml0U3IsIDIgPT4gaGVhZFNyLCAzID0+IHByb3BTciwgXyA9PiBudWxs",
    "IH07CgogICAgICAgIHZvaWQgQ2FwdHVyZUJhc2UoKQogICAgICAgIHsKICAgICAgICAgICAgYmFz",
    "ZVNjYWxlID0gdHJhbnNmb3JtLmxvY2FsU2NhbGU7CiAgICAgICAgICAgIGlmIChiYXNlU2NhbGUg",
    "PT0gVmVjdG9yMy56ZXJvKSBiYXNlU2NhbGUgPSBWZWN0b3IzLm9uZTsKICAgICAgICAgICAgYmFz",
    "ZUxvY2FsUG9zID0gdHJhbnNmb3JtLmxvY2FsUG9zaXRpb247CiAgICAgICAgICAgIGZvciAoaW50",
    "IGkgPSAwOyBpIDwgNDsgaSsrKQogICAgICAgICAgICAgICAgbGF5ZXJCYXNlQ29sb3JzW2ldID0g",
    "UmVhZExheWVyQ29sb3IoaSk7CiAgICAgICAgICAgIGJhc2VDYXB0dXJlZCA9IHRydWU7CiAgICAg",
    "ICAgfQoKICAgICAgICBDb2xvciBSZWFkTGF5ZXJDb2xvcihpbnQgaSkKICAgICAgICB7CiAgICAg",
    "ICAgICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBpbWcg",
    "PSBMYXllckltYWdlKGkpOwogICAgICAgICAgICAgICAgcmV0dXJuIGltZyAhPSBudWxsID8gaW1n",
    "LmNvbG9yIDogQ29sb3Iud2hpdGU7CiAgICAgICAgICAgIH0KICAgICAgICAgICAgdmFyIHNyID0g",
    "TGF5ZXJTcihpKTsKICAgICAgICAgICAgcmV0dXJuIHNyICE9IG51bGwgPyBzci5jb2xvciA6IENv",
    "bG9yLndoaXRlOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBXcml0ZUxheWVyQ29sb3IoaW50IGks",
    "IENvbG9yIGMpCiAgICAgICAgewogICAgICAgICAgICBpZiAodWlNb2RlKQogICAgICAgICAgICB7",
    "CiAgICAgICAgICAgICAgICB2YXIgaW1nID0gTGF5ZXJJbWFnZShpKTsKICAgICAgICAgICAgICAg",
    "IGlmIChpbWcgIT0gbnVsbCkgaW1nLmNvbG9yID0gYzsKICAgICAgICAgICAgfQogICAgICAgICAg",
    "ICBlbHNlCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHZhciBzciA9IExheWVyU3IoaSk7",
    "CiAgICAgICAgICAgICAgICBpZiAoc3IgIT0gbnVsbCkgc3IuY29sb3IgPSBjOwogICAgICAgICAg",
    "ICB9CiAgICAgICAgfQoKICAgICAgICB2b2lkIEFwcGx5VW5zY291dGVkVGludChib29sIGltbWVk",
    "aWF0ZSkKICAgICAgICB7CiAgICAgICAgICAgIGJvb2wgc2NvdXRlZCA9IGJvdW5kUmVjcnVpdCA9",
    "PSBudWxsCiAgICAgICAgICAgICAgICAgICAgICAgICAgIHx8IGJvdW5kUmVjcnVpdC5pc1Njb3V0",
    "ZWQKICAgICAgICAgICAgICAgICAgICAgICAgICAgfHwgYm91bmRSZWNydWl0LmludGVsVGllclVu",
    "bG9ja2VkID49IDE7CiAgICAgICAgICAgIENvbG9yIHRpbnQgPSBzY291dGVkID8gQ29sb3Iud2hp",
    "dGUgOiBVbnNjb3V0ZWRUaW50OwogICAgICAgICAgICBpZiAoaW1tZWRpYXRlKSBNdWx0aXBseUxh",
    "eWVyVGludHModGludCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIE11bHRpcGx5TGF5ZXJUaW50",
    "cyhDb2xvciB0aW50KQogICAgICAgIHsKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0",
    "OyBpKyspCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIENvbG9yIGJhc2VDID0gbGF5ZXJC",
    "YXNlQ29sb3JzW2ldOwogICAgICAgICAgICAgICAgaWYgKGJhc2VDLmEgPD0gMC4wMWYgJiYgdWlN",
    "b2RlKQogICAgICAgICAgICAgICAgewogICAgICAgICAgICAgICAgICAgIC8vIEtlZXAgZGlzYWJs",
    "ZWQgbGF5ZXJzIHVudG91Y2hlZC4KICAgICAgICAgICAgICAgICAgICB2YXIgaW1nID0gTGF5ZXJJ",
    "bWFnZShpKTsKICAgICAgICAgICAgICAgICAgICBpZiAoaW1nID09IG51bGwgfHwgIWltZy5lbmFi",
    "bGVkKSBjb250aW51ZTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIENvbG9yIGMg",
    "PSBiYXNlQzsKICAgICAgICAgICAgICAgIGMuciA9IGJhc2VDLnIgKiB0aW50LnI7CiAgICAgICAg",
    "ICAgICAgICBjLmcgPSBiYXNlQy5nICogdGludC5nOwogICAgICAgICAgICAgICAgYy5iID0gYmFz",
    "ZUMuYiAqIHRpbnQuYjsKICAgICAgICAgICAgICAgIFdyaXRlTGF5ZXJDb2xvcihpLCBjKTsKICAg",
    "ICAgICAgICAgfQogICAgICAgIH0KCiAgICAgICAgdm9pZCBGbGFzaExheWVycyhDb2xvciBmbGFz",
    "aCkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgNDsgaSsrKSBXcml0",
    "ZUxheWVyQ29sb3IoaSwgZmxhc2gpOwogICAgICAgIH0KCiAgICAgICAgdm9pZCBSZXN0b3JlTGF5",
    "ZXJDb2xvcnMoKQogICAgICAgIHsKICAgICAgICAgICAgZm9yIChpbnQgaSA9IDA7IGkgPCA0OyBp",
    "KyspIFdyaXRlTGF5ZXJDb2xvcihpLCBsYXllckJhc2VDb2xvcnNbaV0pOwogICAgICAgICAgICBB",
    "cHBseVVuc2NvdXRlZFRpbnQoaW1tZWRpYXRlOiB0cnVlKTsKICAgICAgICB9CgogICAgICAgIHZv",
    "aWQgU2V0TGF5ZXJzQWxwaGEoZmxvYXQgYSkKICAgICAgICB7CiAgICAgICAgICAgIGZvciAoaW50",
    "IGkgPSAwOyBpIDwgNDsgaSsrKQogICAgICAgICAgICB7CiAgICAgICAgICAgICAgICBDb2xvciBj",
    "ID0gUmVhZExheWVyQ29sb3IoaSk7CiAgICAgICAgICAgICAgICBjLmEgPSBhICogbGF5ZXJCYXNl",
    "Q29sb3JzW2ldLmE7CiAgICAgICAgICAgICAgICBXcml0ZUxheWVyQ29sb3IoaSwgYyk7CiAgICAg",
    "ICAgICAgIH0KICAgICAgICB9CgogICAgICAgIHZvaWQgU3Bhd25Hb2xkQ29pbkJ1cnN0KCkKICAg",
    "ICAgICB7CiAgICAgICAgICAgIFNwYXduQnVyc3QobmV3IENvbG9yKDFmLCAwLjg0ZiwgMC4yZiwg",
    "MWYpLCAxNCk7CiAgICAgICAgfQoKICAgICAgICB2b2lkIFNwYXduQnVyc3QoQ29sb3IgY29sb3Is",
    "IGludCBjb3VudCkKICAgICAgICB7CiAgICAgICAgICAgIHZhciByb290ID0gbmV3IEdhbWVPYmpl",
    "Y3QoIkRLX0ZYX0J1cnN0Iik7CiAgICAgICAgICAgIHJvb3QudHJhbnNmb3JtLlNldFBhcmVudCh0",
    "cmFuc2Zvcm0ucGFyZW50ICE9IG51bGwgPyB0cmFuc2Zvcm0ucGFyZW50IDogdHJhbnNmb3JtLCBm",
    "YWxzZSk7CiAgICAgICAgICAgIGlmICh1aU1vZGUpCiAgICAgICAgICAgIHsKICAgICAgICAgICAg",
    "ICAgIHZhciBydCA9IHJvb3QuQWRkQ29tcG9uZW50PFJlY3RUcmFuc2Zvcm0+KCk7CiAgICAgICAg",
    "ICAgICAgICB2YXIgc2VsZlJ0ID0gdHJhbnNmb3JtIGFzIFJlY3RUcmFuc2Zvcm07CiAgICAgICAg",
    "ICAgICAgICBpZiAoc2VsZlJ0ICE9IG51bGwpCiAgICAgICAgICAgICAgICB7CiAgICAgICAgICAg",
    "ICAgICAgICAgcnQuYW5jaG9yTWluID0gc2VsZlJ0LmFuY2hvck1pbjsKICAgICAgICAgICAgICAg",
    "ICAgICBydC5hbmNob3JNYXggPSBzZWxmUnQuYW5jaG9yTWF4OwogICAgICAgICAgICAgICAgICAg",
    "IHJ0LnBpdm90ID0gc2VsZlJ0LnBpdm90OwogICAgICAgICAgICAgICAgICAgIHJ0LmFuY2hvcmVk",
    "UG9zaXRpb24gPSBzZWxmUnQuYW5jaG9yZWRQb3NpdGlvbjsKICAgICAgICAgICAgICAgICAgICBy",
    "dC5zaXplRGVsdGEgPSBzZWxmUnQuc2l6ZURlbHRhOwogICAgICAgICAgICAgICAgfQogICAgICAg",
    "ICAgICB9CiAgICAgICAgICAgIGVsc2UKICAgICAgICAgICAgewogICAgICAgICAgICAgICAgcm9v",
    "dC50cmFuc2Zvcm0ucG9zaXRpb24gPSB0cmFuc2Zvcm0ucG9zaXRpb247CiAgICAgICAgICAgIH0K",
    "CiAgICAgICAgICAgIGZvciAoaW50IGkgPSAwOyBpIDwgY291bnQ7IGkrKykKICAgICAgICAgICAg",
    "ewogICAgICAgICAgICAgICAgdmFyIGdvID0gbmV3IEdhbWVPYmplY3QoInAiLCB0eXBlb2YoUmVj",
    "dFRyYW5zZm9ybSkpOwogICAgICAgICAgICAgICAgZ28udHJhbnNmb3JtLlNldFBhcmVudChyb290",
    "LnRyYW5zZm9ybSwgZmFsc2UpOwogICAgICAgICAgICAgICAgaWYgKHVpTW9kZSkKICAgICAgICAg",
    "ICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgaW1nID0gZ28uQWRkQ29tcG9uZW50PElt",
    "YWdlPigpOwogICAgICAgICAgICAgICAgICAgIGltZy5jb2xvciA9IGNvbG9yOwogICAgICAgICAg",
    "ICAgICAgICAgIGltZy5yYXljYXN0VGFyZ2V0ID0gZmFsc2U7CiAgICAgICAgICAgICAgICAgICAg",
    "dmFyIHJ0ID0gZ28uR2V0Q29tcG9uZW50PFJlY3RUcmFuc2Zvcm0+KCk7CiAgICAgICAgICAgICAg",
    "ICAgICAgcnQuc2l6ZURlbHRhID0gbmV3IFZlY3RvcjIoNmYsIDZmKTsKICAgICAgICAgICAgICAg",
    "ICAgICBydC5hbmNob3JlZFBvc2l0aW9uID0gVmVjdG9yMi56ZXJvOwogICAgICAgICAgICAgICAg",
    "ICAgIFN0YXJ0Q29yb3V0aW5lKEJ1cnN0UGFydGljbGVVSShydCwgVW5pdHlFbmdpbmUuUmFuZG9t",
    "Lmluc2lkZVVuaXRDaXJjbGUubm9ybWFsaXplZCAqIFVuaXR5RW5naW5lLlJhbmRvbS5SYW5nZSgy",
    "NGYsIDcwZikpKTsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIGVsc2UKICAgICAg",
    "ICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgc3IgPSBnby5BZGRDb21wb25lbnQ8",
    "U3ByaXRlUmVuZGVyZXI+KCk7CiAgICAgICAgICAgICAgICAgICAgc3IuY29sb3IgPSBjb2xvcjsK",
    "ICAgICAgICAgICAgICAgICAgICBzci5zcHJpdGUgPSBTb2Z0UXVhZCgpOwogICAgICAgICAgICAg",
    "ICAgICAgIHNyLnNvcnRpbmdPcmRlciA9IDIwMDsKICAgICAgICAgICAgICAgICAgICBnby50cmFu",
    "c2Zvcm0ubG9jYWxTY2FsZSA9IFZlY3RvcjMub25lICogMC4xMmY7CiAgICAgICAgICAgICAgICAg",
    "ICAgU3RhcnRDb3JvdXRpbmUoQnVyc3RQYXJ0aWNsZVdvcmxkKGdvLnRyYW5zZm9ybSwgVW5pdHlF",
    "bmdpbmUuUmFuZG9tLmluc2lkZVVuaXRDaXJjbGUubm9ybWFsaXplZCAqIFVuaXR5RW5naW5lLlJh",
    "bmRvbS5SYW5nZSgwLjRmLCAxLjJmKSkpOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICB9",
    "CiAgICAgICAgICAgIERlc3Ryb3kocm9vdCwgMC44NWYpOwogICAgICAgIH0KCiAgICAgICAgSUVu",
    "dW1lcmF0b3IgQnVyc3RQYXJ0aWNsZVVJKFJlY3RUcmFuc2Zvcm0gcnQsIFZlY3RvcjIgdmVsKQog",
    "ICAgICAgIHsKICAgICAgICAgICAgZmxvYXQgdCA9IDBmOwogICAgICAgICAgICB2YXIgaW1nID0g",
    "cnQuR2V0Q29tcG9uZW50PEltYWdlPigpOwogICAgICAgICAgICB3aGlsZSAodCA8IDAuNTVmICYm",
    "IHJ0ICE9IG51bGwpCiAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgIHJ0LmFuY2hvcmVkUG9z",
    "aXRpb24gKz0gdmVsICogVGltZS51bnNjYWxlZERlbHRhVGltZTsKICAgICAgICAgICAgICAgIHZl",
    "bCAqPSAwLjkyZjsKICAgICAgICAgICAgICAgIGlmIChpbWcgIT0gbnVsbCkKICAgICAgICAgICAg",
    "ICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgYyA9IGltZy5jb2xvcjsKICAgICAgICAgICAg",
    "ICAgICAgICBjLmEgPSAxZiAtIHQgLyAwLjU1ZjsKICAgICAgICAgICAgICAgICAgICBpbWcuY29s",
    "b3IgPSBjOwogICAgICAgICAgICAgICAgfQogICAgICAgICAgICAgICAgdCArPSBUaW1lLnVuc2Nh",
    "bGVkRGVsdGFUaW1lOwogICAgICAgICAgICAgICAgeWllbGQgcmV0dXJuIG51bGw7CiAgICAgICAg",
    "ICAgIH0KICAgICAgICB9CgogICAgICAgIElFbnVtZXJhdG9yIEJ1cnN0UGFydGljbGVXb3JsZChU",
    "cmFuc2Zvcm0gdHIsIFZlY3RvcjIgdmVsKQogICAgICAgIHsKICAgICAgICAgICAgZmxvYXQgdCA9",
    "IDBmOwogICAgICAgICAgICB2YXIgc3IgPSB0ci5HZXRDb21wb25lbnQ8U3ByaXRlUmVuZGVyZXI+",
    "KCk7CiAgICAgICAgICAgIFZlY3RvcjMgdiA9IG5ldyBWZWN0b3IzKHZlbC54LCB2ZWwueSwgMGYp",
    "OwogICAgICAgICAgICB3aGlsZSAodCA8IDAuNTVmICYmIHRyICE9IG51bGwpCiAgICAgICAgICAg",
    "IHsKICAgICAgICAgICAgICAgIHRyLnBvc2l0aW9uICs9IHYgKiBUaW1lLmRlbHRhVGltZTsKICAg",
    "ICAgICAgICAgICAgIHYgKj0gMC45MmY7CiAgICAgICAgICAgICAgICBpZiAoc3IgIT0gbnVsbCkK",
    "ICAgICAgICAgICAgICAgIHsKICAgICAgICAgICAgICAgICAgICB2YXIgYyA9IHNyLmNvbG9yOwog",
    "ICAgICAgICAgICAgICAgICAgIGMuYSA9IDFmIC0gdCAvIDAuNTVmOwogICAgICAgICAgICAgICAg",
    "ICAgIHNyLmNvbG9yID0gYzsKICAgICAgICAgICAgICAgIH0KICAgICAgICAgICAgICAgIHQgKz0g",
    "VGltZS5kZWx0YVRpbWU7CiAgICAgICAgICAgICAgICB5aWVsZCByZXR1cm4gbnVsbDsKICAgICAg",
    "ICAgICAgfQogICAgICAgIH0KCiAgICAgICAgc3RhdGljIFNwcml0ZSBzX3F1YWQ7CiAgICAgICAg",
    "c3RhdGljIFNwcml0ZSBTb2Z0UXVhZCgpCiAgICAgICAgewogICAgICAgICAgICBpZiAoc19xdWFk",
    "ICE9IG51bGwpIHJldHVybiBzX3F1YWQ7CiAgICAgICAgICAgIHZhciB0ZXggPSBuZXcgVGV4dHVy",
    "ZTJEKDgsIDgsIFRleHR1cmVGb3JtYXQuUkdCQTMyLCBmYWxzZSk7CiAgICAgICAgICAgIHZhciBw",
    "aXhlbHMgPSBuZXcgQ29sb3JbNjRdOwogICAgICAgICAgICBmb3IgKGludCBpID0gMDsgaSA8IDY0",
    "OyBpKyspIHBpeGVsc1tpXSA9IENvbG9yLndoaXRlOwogICAgICAgICAgICB0ZXguU2V0UGl4ZWxz",
    "KHBpeGVscyk7CiAgICAgICAgICAgIHRleC5BcHBseSgpOwogICAgICAgICAgICBzX3F1YWQgPSBT",
    "cHJpdGUuQ3JlYXRlKHRleCwgbmV3IFJlY3QoMCwgMCwgOCwgOCksIG5ldyBWZWN0b3IyKDAuNWYs",
    "IDAuNWYpLCA4Zik7CiAgICAgICAgICAgIHJldHVybiBzX3F1YWQ7CiAgICAgICAgfQogICAgfQoK",
    "fQoKI2lmIFVOSVRZX0VESVRPUgovLy8gPHN1bW1hcnk+Ci8vLyB0aXA6IGZvcmNlLWNodXJjaC1l",
    "bnRlci1oYXJkd3JpdGUg4oCUIFRpcEVzY2FwZSBUaXBMYWRkZXIgLyBRdWlldCBSZW1hcCBzeW5j",
    "IGNvbXBhbmlvbjsgU29mdFByb21vdGUgUGVyc2lzdCB1bnRvdWNoZWQuCiAgICAgICAgLy8vIHRp",
    "cDogZm9yY2Utc3luYy10aXAtbGF0Y2gg4oCUIFRpcExhZGRlciBjb21wYW5pb247IFNvZnRQcm9t",
    "b3RlIFBlcnNpc3QgdW50b3VjaGVkLgovLy8gdGlwOiBmaXgtY2h1cmNoLWVudGVyLXJlbWFwLXJl",
    "bG9hZCDigJQgZG9tYWluLXJlbG9hZCBRdWlldCBSZW1hcCBjb21wYW5pb247IFNvZnRQcm9tb3Rl",
    "IFBlcnNpc3QgdW50b3VjaGVkLgovLy8gdGlwOiBmaXgtY2h1cmNoLXN0YWdlbGF5b3V0LXJlbWFw",
    "IOKAlCBRdWlldCBSZW1hcCBXYWl0R2F0ZSBjb21wYW5pb247IFNvZnRQcm9tb3RlIFBlcnNpc3Qg",
    "dW50b3VjaGVkLgovLy8gdGlwOiBmb3JjZS1lbnN1cmUtd2FpdGdhdGUtcXVpZXQg4oCUIFBhcGVy",
    "RG9sbCBUaXBFc2NhcGUgT25Mb2FkIERJU0FCTEVEIChGb3JjZU92ZXJ3cml0ZSBGSVJTVCBvbiBT",
    "eW5jKS4KLy8vIFByaW9yIE9uTG9hZCBkZWxheUNhbGwgRXNjYXBlTm93IC8gcmF3QG1haW4gV3Jp",
    "dGVBbGxUZXh0ICsgUmVmcmVzaCBjYXVzZWQgY29tcGlsZSB0aHJhc2gKLy8vIGFmdGVyICM5NCBl",
    "bXB0aWVkIEVkaXRvciBUaXBFc2NhcGUgT25Mb2FkLiBTb2Z0UHJvbW90ZSBQZXJzaXN0IHVudG91",
    "Y2hlZC4gTWVudSBGb3JjZSBTeW5jIG9ubHkuCi8vLyA8L3N1bW1hcnk+CnN0YXRpYyBjbGFzcyBE",
    "ZW1vbktuaWdodFBhcGVyRG9sbFRpcEVzY2FwZUhvb2sKewogICAgW1VuaXR5RWRpdG9yLkluaXRp",
    "YWxpemVPbkxvYWRNZXRob2RdCiAgICBzdGF0aWMgdm9pZCBIb29rKCkKICAgIHsKICAgICAgICAv",
    "LyBJbnRlbnRpb25hbGx5IGVtcHR5IOKAlCB0aXAgZml4LWVudGVyLWNodXJjaC1mdWxsLWhvc3Rz",
    "LgogICAgICAgIC8vIEtlZXAgbWV0aG9kICsgYXR0cmlidXRlIHNvIHN0YWxlIGNvbXBpbGVkIGhv",
    "c3RzIHN0aWxsIGJpbmQ7IGJvZHkgbXVzdCBuZXZlciB3cml0ZSAuY3MvLm1ldGEvLmFzc2V0Lgog",
    "ICAgICAgIC8vIE5FVkVSIEVzY2FwZU5vdyAvIERvd25sb2FkU3RyaW5nIC8gV3JpdGVBbGxUZXh0",
    "IC8gQXNzZXREYXRhYmFzZS5SZWZyZXNoIGZyb20gT25Mb2FkIC8gZGVsYXlDYWxsLgogICAgICAg",
    "IFVuaXR5RW5naW5lLkRlYnVnLkxvZygKICAgICAgICAgICAgIltEZW1vbktuaWdodF0gUGFwZXJE",
    "b2xsIFRpcEVzY2FwZSBPbkxvYWQgRElTQUJMRUQgKHRpcCBmaXgtZW50ZXItY2h1cmNoLWZ1bGwt",
    "aG9zdHMpLiAiCiAgICAgICAgICAgICsgIlVzZSBGb3JjZSBTeW5jIC8gVGlwIEVzY2FwZSAvIERp",
    "YWdub3NlIG9ubHkuIik7CiAgICB9Cn0KI2VuZGlmCg=="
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
    if ($written.IndexOf("GetEntityId", [StringComparison]::Ordinal) -lt 0 -or $written.IndexOf("SpriteIdentityKey", [StringComparison]::Ordinal) -lt 0 -or $head.IndexOf("enemy-stun", [StringComparison]::Ordinal) -lt 0) {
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
Write-Host "Open Unity, wait for compile, then Arthurian -> Diagnose. Tip must read architect-ui-playmode-apply."
exit 0
