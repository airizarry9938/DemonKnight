// tip: battle-flip-removal — battle Flip Good / Flip Evil HUD buttons are gone; automatic good/evil facing stays; SoftPromote Persist untouched.
// tip: battle-action-hud — unit battle actions sit far top-right at 17pt; combat legend sits top-left; SoftPromote Persist untouched.
// tip: victory-screen-layout — wave victory matches the five-panel sketch; larger titles and End Run / Next Night; SoftPromote Persist untouched.
// tip: church-caption-bar — parish captions sit on a compact bottom-left HUD bar; SoftPromote Persist untouched.
// tip: mainmenu-object-cs0104 — MainMenuUI qualifies UnityEngine.Object beside using System (CS0104); profile, banner, Options, and hotkeys stay; SoftPromote Persist untouched.
// tip: main-menu-options — Load/Create profile and Options live on the main menu; church actions use saved hotkeys; SoftPromote Persist untouched.
// tip: panel-pew-info-toggle — panel open/close/switch keeps church pew size; Warband Info toggles selected unit info; SoftPromote Persist untouched.
// tip: pew-exit-size — leaving the pew area keeps ChurchBackground and pew size; SoftPromote Persist untouched.
// tip: hub-menu-pew-size — hub menu hover and hub menu selection leave the church pew scene the same size; SoftPromote Persist untouched.
// tip: church-pew-hover-only — unit info hover works only on main church pews; open panels stay until X, Esc, or close; SoftPromote Persist untouched.
// tip: church-warband-info-split — church hover keeps its own pew info dock; warband info stays on the warband panel; SoftPromote Persist untouched.
// tip: warband-panel-freeze — warband Info sits beside the pew box; church pews and formation units stay readable; SoftPromote Persist untouched.
// tip: new-game-profile — New Game creates or loads a named profile before the church run; SoftPromote Persist untouched.
// tip: warband-details-info — warband list stays; selecting a unit opens details / FRONT / BACK / Info; SoftPromote Persist untouched.
// tip: battle-moves-after-wave1 — wave 2+ battle legend and unit moves keep playing after the first fight; SoftPromote Persist untouched.
// tip: drawstorymodetab-compile — Story Mode tab 11 DrawStoryModeTab compiles on ArthurianArtArchitectWindow; SoftPromote Persist untouched.
// tip: missing-profile-types — profile types compile from GameDataTypes so the thief-intel-stop Force Sync host can restore CS0103; SoftPromote Persist untouched.
// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
// tip: hardcore-profile-story — hardcore profile, conquest warband export, Story Mode tab; SoftPromote Persist untouched.
// tip: warband-hp-persist — recruited warband units keep remaining HP across waves; priest and victory-card heals carry forward; SoftPromote Persist untouched.
// tip: units-panel-close — units popup stays closed unless the middle HUD Units button opens it; X and Esc close it; SoftPromote Persist untouched.
// tip: thief-intel-stop — scouted units and wave-victory returnees cannot become thieves; infection-stopped notice once; Free Intel only on waves 1–3; SoftPromote Persist untouched.
// tip: architect-ui-playmode-apply — Force Sync HardRestores GameDataTypes hire members and WarbandAutosave fear-price fields with GameLoop and Church callers; SoftPromote Persist untouched.
// tip: survivors-promotions-scroll — later-wave Survivors lists stay inside the panel; WARBAND PROMOTIONS scrolls in its own panel; SoftPromote Persist untouched.
// tip: church-panels-fear-price — docked unit info stays off pews/HUD/marks; Awards X and Esc close; pew hire prices move with wait, rivalries, and friends; SoftPromote Persist untouched.
// tip: battle-churchyard-scale — fight units keep a readable churchyard fraction of the video; HP bars stay small above sprites; names on hover; SoftPromote Persist untouched.
// tip: battle-world-bounds — fight camera skips NaN/Inf/extreme renderer bounds; Tab 6 sprites keep a finite churchyard size; SoftPromote Persist untouched.
// tip: thief-infection-cap — only three recruiters per wave; later thieves steal unless a recruiter slot is passed; 0g stops steal and recruit; SoftPromote Persist untouched.
// tip: battle-unit-scale — fight sprites scale with the churchyard video plane so units stay readable like the Tab 2 layout; SoftPromote Persist untouched.
// tip: thief-infection — no difficulty pick; every run starts with 3 hidden thieves; flash only signals; scout or kill clears; steal recruits new thieves; victory card clears one active thief; SoftPromote Persist untouched.
// tip: fight-layout-on-video — formation slots land on the churchyard video; player ranks stay west and the front row stays east of the back rows; SoftPromote Persist untouched.
// tip: fight-video-screen-fit — battle video and still cover-scale and center on the battle camera so the churchyard fills the screen; SoftPromote Persist untouched.
// tip: fight-video-after-march — March binds or creates BattlefieldArena before the fight video; a missing arena no longer skips Play with no log; SoftPromote Persist untouched.
// tip: enemy-stun — enemy d6 face 6 is Stun; a landed stun skips the targeted player unit's next dice roll turn; SoftPromote Persist untouched.
// tip: pew-change-exclamation — ! above a changed pew sprite until LMB select; SoftPromote Persist untouched.
// tip: fight-video-start-order — March waits for the first copied battle video frame before combat; SoftPromote Persist untouched.
// tip: battle-visualizer-cs0136 — BattlefieldVisualizer FitStillBackgroundToVideoPlane uses distinct videoNativeW/H locals so CS0136 does not block compile; fight video still copies onto a SpriteRenderer; SoftPromote Persist untouched.
// tip: fight-background-video — battle video draws on a SpriteRenderer above the still and behind units; Play starts immediately; SoftPromote Persist untouched.
// tip: pew-bookmark — unit panel Negotiate becomes Bookmark; green pew circle marks important recruits; SoftPromote Persist untouched.
// tip: battle-video-display — battle RenderTexture draws on a world RawImage above the still and behind units; Prepare then Play; SoftPromote Persist untouched.
// tip: fast-force-delete — Force Delete and Diagnose download each script once from the current main SHA, with a short timeout; Diagnose reports first and downloads only when disk is stale; SoftPromote Persist untouched.
// tip: victory-card-text — victory reward cards use readable wrapped copy; long text scrolls inside the card; End Run and Next Night stay clear; SoftPromote Persist untouched.
// tip: safe-mode-ignore — Unity 6.5 GetInstanceID CS0619 uses GetEntityId; pew outline cache and Architect SoftPromote keep the same identity; SoftPromote Persist untouched.
// tip: unity-slow-open — SafeMode OnLoad no longer re-downloads Editor hosts on a healthy later package; SoftPromote Persist untouched.
// tip: panel-cutoff-slowdown — unit panels and news scroll fully; church extras list is not rebuilt every frame; SoftPromote Persist untouched.
// tip: victory-battle-layout — smaller victory buttons and cards, scrolling info panels, extra warband pew list, smaller battle scene and units, HP bars above heads, names on hover; SoftPromote Persist untouched.
// tip: victory-two-cards — each wave victory shows two distinct cards, RNG-shuffled from the full 12-type reward pool; SoftPromote Persist untouched.
// tip: peasant-hit-victory — enemy hits on peasants play Tab 7 Get Hit; won waves show the victory screen; experienced survivors clear settled rivalries; SoftPromote Persist untouched.
// tip: get-hit-slot — incoming hits play Tab 7 Get Hit; dice Block plays Defend; empty Get Hit falls back to Defend; SoftPromote Persist untouched.
// tip: knights-valor — player-facing Full Report hire bonus is Knight's Valor; effect unchanged; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g-clean-orange — no gold on wipe, Pay Bribe +2g, and a cleaner dear-friend orange rim; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g — lost or wiped waves pay no gold; Pay Bribe still charges discounted BribeFee plus 2g; SoftPromote Persist untouched.
// tip: bribe-plus-2g — Pay Bribe charges discounted BribeFee plus 2g extra; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — dice SFX follow the Sound toggle; SoftPromote Persist untouched.
// tip: upgrade-hud-stack — unused dice awards stack across waves; SoftPromote Persist untouched.
// tip: upgrade-hud — unused dice awards stack across waves; SoftPromote Persist untouched.
// tip: no-gold-on-wipe — dice antes stay; lost waves pay no gold; SoftPromote Persist untouched.
// tip: clean-orange-highlight — dice ante math unchanged; SoftPromote Persist untouched.
// tip: church-alliances-dice — 20g and 50g antes subtract that amount once; SoftPromote Persist untouched.
// tip: dice-three-strike-bets — 3 busts lock ante gambling per wave; bet steps 5/20/50g; SoftPromote Persist untouched.
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace ArthurianAutobattler
{
    public class TavernDiceMinigame : MonoBehaviour
    {
        /// <summary>Default ante ladder. Keep any smaller serialized entryFee; always include 5 / 20 / 50.</summary>
        public static readonly int[] RequiredBetSteps = { 5, 20, 50 };

        public int entryFee = 5;
        public int currentPot = 0;
        public int rollStreak = 0;
        public bool isPlaying = false;
        /// <summary>tip: church-alliances-dice — gold taken for the live ante hand. 0 when idle.</summary>
        public int lastAntePaid;

        /// <summary>Sorted unique ante steps for this session (includes RequiredBetSteps + any smaller existing fee).</summary>
        public List<int> betSteps = new List<int>();

        public UnityEvent<int, int> OnRollSuccess = new UnityEvent<int, int>();
        public UnityEvent OnBust = new UnityEvent();

        private void Awake()
        {
            RebuildBetSteps();
        }

        /// <summary>
        /// Build ante ladder: keep existing smaller bets if present, always add 5g / 20g / 50g.
        /// </summary>
        public void RebuildBetSteps()
        {
            var set = new SortedSet<int>();
            if (entryFee > 0 && entryFee < RequiredBetSteps[0])
                set.Add(entryFee);
            foreach (int step in RequiredBetSteps)
                if (step > 0) set.Add(step);
            // Preserve any inspector/runtime steps already collected that are positive.
            if (betSteps != null)
            {
                foreach (int s in betSteps)
                    if (s > 0) set.Add(s);
            }
            betSteps = new List<int>(set);
            if (betSteps.Count == 0)
                betSteps.Add(5);
            // Snap entryFee onto the ladder (prefer current if already on it).
            if (!betSteps.Contains(entryFee))
                entryFee = betSteps[0];
        }

        public void CycleBet(int direction)
        {
            if (isPlaying) return;
            RebuildBetSteps();
            if (betSteps.Count == 0) return;
            int idx = betSteps.IndexOf(entryFee);
            if (idx < 0) idx = 0;
            idx = (idx + direction) % betSteps.Count;
            if (idx < 0) idx += betSteps.Count;
            entryFee = betSteps[idx];
        }

        public void SetBet(int amount)
        {
            if (isPlaying) return;
            RebuildBetSteps();
            if (betSteps.Contains(amount))
                entryFee = amount;
        }

        /// <summary>
        /// Snap the live ante onto 5 / 20 / 50 (or a smaller kept fee) and return that gold amount.
        /// </summary>
        public int CurrentAnteGold()
        {
            RebuildBetSteps();
            if (entryFee <= 0)
                entryFee = betSteps.Count > 0 ? betSteps[0] : 5;
            return entryFee;
        }

        public void StartGame(ref int playerGold)
        {
            // tip: dice-three-strike-bets — three strikes lock ante gambling for this wave/night.
            if (DiceManager.Ensure().IsAnteGamblingLocked)
                return;
            // tip: church-alliances-dice — charge the shown 5 / 20 / 50 ante once per hand.
            if (isPlaying) return;
            int ante = CurrentAnteGold();
            if (playerGold < ante) return;
            playerGold -= ante;
            lastAntePaid = ante;
            currentPot = ante;
            rollStreak = 0;
            isPlaying = true;
        }

        public void RollDie()
        {
            if (!isPlaying) return;

            int roll = Random.Range(1, 7);
            int gamblerRank = MerlinResurrectionManager.Instance != null
                ? SomersetRunes.GetRank(BankRuneID.Gambler)
                : 0;

            bool firstRollSafe = (PerkDraftManager.Instance != null
                                  && PerkDraftManager.Instance.unlockedPerks.Contains(RunPerkID.TavernRiggedDice)
                                  && rollStreak == 0)
                                 || gamblerRank >= 1;

            bool cursedDice = SomersetRunes.HasRelic(RelicID.CursedDiceOfCaerleon);

            if (roll == 1 && !firstRollSafe)
            {
                currentPot = 0;
                rollStreak = 0;
                isPlaying = false;
                lastAntePaid = 0;
                if (cursedDice) ApplyCursedDiceGrudge();
                DiceManager.Ensure().RecordAnteBust();
                OnBust?.Invoke();
            }
            else
            {
                if (roll == 1) roll = 2; // Loaded / Gambler protection
                rollStreak++;
                int gain = roll * rollStreak;
                if (gamblerRank >= 2 && roll == 6) gain *= 2;
                if (cursedDice) gain *= 2;
                currentPot += gain;
                OnRollSuccess?.Invoke(roll, currentPot);
            }
        }

        public void CashOut(ref int playerGold)
        {
            if (!isPlaying) return;
            int cashed = currentPot;
            playerGold += currentPot;
            int netEarned = Mathf.Max(0, currentPot - lastAntePaid);
            GameLoopManager.Instance?.NoteGoldEarned(netEarned);
            currentPot = 0;
            lastAntePaid = 0;
            GameLoopManager.Instance?.NotifyDiceHandWon(cashed);
            rollStreak = 0;
            isPlaying = false;

            int gamblerRank = MerlinResurrectionManager.Instance != null
                ? SomersetRunes.GetRank(BankRuneID.Gambler)
                : 0;
            if (gamblerRank >= 3 && GameLoopManager.Instance != null)
                GameLoopManager.Instance.AddTownTimeBonus(15f);

            // Successful tavern cash-out counts as a dice win for The Green Knight.
            LegendUnlockManager.Ensure()?.NotifyDiceWin();
        }

        private void ApplyCursedDiceGrudge()
        {
            if (GameLoopManager.Instance == null || GameLoopManager.Instance.currentTownPool.Count == 0) return;
            var pool = GameLoopManager.Instance.currentTownPool;
            var victim = pool[Random.Range(0, pool.Count)];
            GrudgeSaveManager.Instance?.ModifyGrudgeStaging(victim.unitID, 10);
        }
    }

    // ===== DA-59 EMBEDDED DiceManager (Force Sync nuclear — do not remove) =====
    /// <summary>
    /// Master Spec Phase 5 — one free stakes roll granted each StartTownRecruitPhase.
    /// Unused free rolls stack across waves. Small Win 1.5× gold · Big Win +2 Training Voucher · Jackpot free hire.
    /// Cursed Dice relic: wager +1 staged grudge for guaranteed Jackpot.
    /// tip: dice-three-strike-bets — ante bust strikes lock gambling per wave; reset next night.
    /// tip: upgrade-hud — leftover free rolls, vouchers, jackpot hires, and 20g+ Mediate stay until spent.
    /// </summary>
    public class DiceManager : MonoBehaviour
    {
        public static DiceManager Instance;

        public const string LegendSparkId = RecruitInstance.LegendSparkId;

        /// <summary>Three strikes you're out — ante gambling locks after this many busts per wave.</summary>
        public const int MaxAnteBustsPerWave = 3;

        [Tooltip("Free stakes rolls held. Unused rolls stack across waves.")]
        public int freeRollsRemaining;

        /// <summary>
        /// tip: draft-cap-rewards — Gift jackpot spins share freeRollsRemaining for the no-gold gate.
        /// These spins use the jackpot table. Nightly free stakes stay Small/Big/Jackpot.
        /// </summary>
        public int giftJackpotSpinsRemaining;

        /// <summary>Night that already received its +1 free stakes grant. 0 = never.</summary>
        public int freeRollGrantedNight;

        [Tooltip("When true and Cursed Dice relic owned, next free roll wagers +1 staged grudge for Jackpot.")]
        public bool wagerCursedDiceForJackpot;

        [Tooltip("Ante busts (rolled a 1) counted this wave/night.")]
        public int anteBustsThisWave;

        public string lastResultMessage = "";

        public bool IsAnteGamblingLocked => anteBustsThisWave >= MaxAnteBustsPerWave;

        public int AnteStrikesRemaining => Mathf.Max(0, MaxAnteBustsPerWave - anteBustsThisWave);

        public static DiceManager Ensure()
        {
            if (Instance != null) return Instance;
            Instance = FindFirstObjectByType<DiceManager>();
            if (Instance != null) return Instance;
            var go = new GameObject("DiceManager");
            Instance = go.AddComponent<DiceManager>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(gameObject);
        }

        /// <summary>
        /// Call from StartTownRecruitPhase. Grants +1 free stakes roll once per night.
        /// Unused rolls stay and stack. Ante strikes still reset each town phase.
        /// </summary>
        public void GrantTownPhaseFreeRoll()
        {
            wagerCursedDiceForJackpot = false;
            ResetWaveAnteStrikes();
            int night = 1;
            var loop = GameLoopManager.Instance ?? GameLoopManager.Resolve();
            if (loop != null) night = Mathf.Max(1, loop.currentNight);
            if (freeRollGrantedNight == night)
            {
                lastResultMessage = freeRollsRemaining > 0
                    ? $"Free stakes rolls held: {freeRollsRemaining}."
                    : lastResultMessage;
                return;
            }

            freeRollGrantedNight = night;
            freeRollsRemaining = Mathf.Max(0, freeRollsRemaining) + 1;
            lastResultMessage = $"Free stakes roll ready ({freeRollsRemaining} held). Unused rolls stack across waves.";
            Debug.Log($"[DemonKnight] DiceManager: +1 free stakes roll (held {freeRollsRemaining}); ante strikes reset. tip upgrade-hud");
        }

        /// <summary>New Game wipe. Next GrantTownPhaseFreeRoll starts the stack at 1.</summary>
        public void ResetAwardsForNewGame()
        {
            freeRollsRemaining = 0;
            giftJackpotSpinsRemaining = 0;
            freeRollGrantedNight = 0;
            wagerCursedDiceForJackpot = false;
            ResetWaveAnteStrikes();
            lastResultMessage = "";
        }

        /// <summary>Reset three-strike bust counter for the new wave/night.</summary>
        public void ResetWaveAnteStrikes()
        {
            anteBustsThisWave = 0;
        }

        /// <summary>Record an ante gambling bust. Returns true when the wave lock engages.</summary>
        public bool RecordAnteBust()
        {
            anteBustsThisWave = Mathf.Min(MaxAnteBustsPerWave, anteBustsThisWave + 1);
            bool locked = IsAnteGamblingLocked;
            if (locked)
            {
                lastResultMessage = "Three strikes — dice gambling locked this wave.";
                Debug.Log("[DemonKnight] DiceManager: ante gambling LOCKED (3 busts this wave).");
            }
            else
            {
                lastResultMessage = $"Bust! Strikes {anteBustsThisWave}/{MaxAnteBustsPerWave} this wave.";
            }
            return locked;
        }

        public bool HasCursedDiceRelic => SomersetRunes.HasRelic(RelicID.CursedDiceOfCaerleon);

        /// <summary>
        /// Spend one free roll. When <paramref name="cursedWager"/> and relic held,
        /// stage +1 grudge on a random pew soul and force Jackpot.
        /// Free stakes are independent of ante three-strike lock.
        /// </summary>
        public bool TryFreeRoll(bool cursedWager, out string message)
        {
            message = "";
            if (freeRollsRemaining <= 0)
            {
                message = "No free stakes roll left.";
                lastResultMessage = message;
                return false;
            }

            freeRollsRemaining--;
            bool giftJackpot = giftJackpotSpinsRemaining > 0;
            if (giftJackpot)
            {
                giftJackpotSpinsRemaining--;
                DraftCapRewards.SyncGiftCounter(GameLoopManager.Instance);
            }
            if (cursedWager && HasCursedDiceRelic)
            {
                StageCursedWagerGrudge();
                ApplyJackpot(out message);
                message = "<color=#FF66AA>Cursed wager (+1 grudge)!</color> " + message;
                lastResultMessage = message;
                return true;
            }
            if (giftJackpot)
            {
                ApplyJackpot(out message);
                message = "<color=#FFD700>Free Jackpot Spin!</color> " + message;
                lastResultMessage = message;
                LegendUnlockManager.Ensure()?.NotifyDiceWin();
                return true;
            }

            float roll = Random.value;
            if (roll < 0.50f)
                ApplySmallWin(out message);
            else if (roll < 0.82f)
                ApplyBigWin(out message);
            else
                ApplyJackpot(out message);

            lastResultMessage = message;
            // Free stakes rolls always resolve as a win tier — count for Green Knight unlock.
            LegendUnlockManager.Ensure()?.NotifyDiceWin();
            Debug.Log($"[DemonKnight] DiceManager free roll → {message}");
            return true;
        }

        void StageCursedWagerGrudge()
        {
            var loop = GameLoopManager.Instance;
            var pool = loop?.currentTownPool;
            if (pool == null || pool.Count == 0) return;
            var victim = pool[Random.Range(0, pool.Count)];
            if (victim == null || string.IsNullOrEmpty(victim.unitID)) return;
            GrudgeSaveManager.Instance?.ModifyGrudgeStaging(victim.unitID, 1);
            Debug.Log($"[DemonKnight] Cursed Dice wager: +1 staged grudge on {victim.characterName}.");
        }

        void ApplySmallWin(out string message)
        {
            var town = ResolveTown();
            int before = town != null ? town.playerGold : 0;
            // 1.5× gold → add 50% of current purse (min +10g).
            int bonus = Mathf.Max(10, Mathf.RoundToInt(before * 0.5f));
            if (town != null) town.playerGold = before + bonus;
            GameLoopManager.Instance?.NotifyDiceHandWon(bonus);
            message = $"<color=#7CFF9A>Small Win!</color> Gold ×1.5 (+{bonus}g → {(town != null ? town.playerGold : before)}g).";
            SyncHud();
        }

        void ApplyBigWin(out string message)
        {
            var loop = GameLoopManager.Instance ?? GameLoopManager.Resolve();
            if (loop != null) loop.trainingVouchers += 2;
            int vouchers = loop != null ? loop.trainingVouchers : 2;
            message = $"<color=#FFE066>Big Win!</color> +2 Training Vouchers (now {vouchers}).";
            SyncHud();
        }

        void ApplyJackpot(out string message)
        {
            var loop = GameLoopManager.Instance ?? GameLoopManager.Resolve();
            var pool = loop?.currentTownPool;
            if (pool == null || pool.Count == 0)
            {
                message = "<color=#FFD700>Jackpot!</color> No unrecruited souls left to zero.";
                return;
            }

            var candidates = new List<RecruitInstance>();
            var rare = new List<RecruitInstance>();
            foreach (var r in pool)
            {
                if (r == null) continue;
                candidates.Add(r);
                if (r.secretArchetype == SecretArchetype.GoldenEgg
                    || r.secretArchetype == SecretArchetype.MythicVessel)
                    rare.Add(r);
            }
            if (candidates.Count == 0)
            {
                message = "<color=#FFD700>Jackpot!</color> Pew empty.";
                return;
            }

            // Prefer unrecruited GoldenEgg / MythicVessel when any remain in pews.
            var pickPool = rare.Count > 0 ? rare : candidates;
            var pick = pickPool[Random.Range(0, pickPool.Count)];
            pick.hireCostForcedZero = true;
            pick.baseHireCost = 0;
            pick.isScouted = true;
            pick.intelTierUnlocked = Mathf.Max(pick.intelTierUnlocked, 1);
            // tip: pew-change-exclamation — Jackpot changes this pew unit (free hire). Grant is party-wide.
            PewChangeExclamationBadge.FlagUnitChanged(pick);
            string rareTag = rare.Count > 0
                ? $" <color=#FFE066>({pick.secretArchetype})</color>"
                : "";
            message =
                $"<color=#FFD700>Jackpot!</color> {pick.characterName}'s hire is <b>FREE</b> until hired.{rareTag}";
            SyncHud();
        }

        static TownSplitUIController ResolveTown()
        {
            var loop = GameLoopManager.Instance;
            if (loop?.townUI != null) return loop.townUI;
            return Object.FindFirstObjectByType<TownSplitUIController>();
        }

        static void SyncHud()
        {
            var loop = GameLoopManager.Instance;
            loop?.townUI?.UpdateHUD();
            loop?.ResolveChurchUI()?.RefreshHUD();
        }
    }

}
