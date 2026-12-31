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
// tip: thief-infection-cap — only three recruiters per wave; later thieves steal but do not recruit unless a recruiter slot is passed; 0g stops steal and recruit; SoftPromote Persist untouched.
// tip: thief-infection — no difficulty pick; every run starts with 3 hidden thieves; the red flash only signals; scout or a kill clears; each surviving thief recruits one new thief after a gold steal; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: row-attack-defense — Force Sync companion; SoftPromote Persist untouched.
// tip: somerset-gameplay-overhaul — tick steal 20s + Scout arrest; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax gold at March; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// tip: thief-intel-stop — every run starts with 3 hidden infectors.
    /// Only those recruiters can convert a new hidden thief after a gold steal.
    /// Recruited thieves steal until dead or Thief Status Removal, but they do not recruit.
    /// Scout, Investigate, or Full Report blocks a unit from taking on the thief trait.
    /// A scouted unit that has not been recruited cannot be scouted again.
    /// Wave-victory returnees cannot become thieves.
    /// Scout or a kill still clears that thief. A scouted pew thief cannot recruit.
    /// A hired unscouted thief keeps stealing until killed. A dead thief stops stealing.
    /// At 0g, thieves stop recruiting and stop pickpocketing.
    /// If a recruiter is caught or killed and an eligible recruit is still available, a new hidden unit becomes the infector.
    /// Recruiter count stays at three if possible.
    /// When no remaining thief can multiply, the player is notified once that the infection has stopped.
    /// The red flash only shows where a thief is.
    /// Tavern Round freezes steal ticks for 60s. Caps are per thief per night.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static class ThiefTaxSystem
    {
        public const float StealIntervalSeconds = 20f;
        public const int ScoutArrestBountyGold = 15;
        public const float TavernFreezeSeconds = 60f;
        public const int StartingHiddenThieves = 3;
        public const int MaxRecruitersPerWave = 3;
        // Former 3-thief steal, now the only run rate.
        public const int StealGoldPerTick = 6;
        public const int NightCapGoldPerThief = 40;

        public static GameDifficulty NormalizeDifficulty(GameDifficulty d)
        {
            // Saves keep the old field. Every run now uses the same thief rules.
            if ((int)d < 0) return GameDifficulty.Nightmare;
            return GameDifficulty.Nightmare;
        }

        public static int ThiefCountFor(GameDifficulty d)
        {
            _ = d;
            return StartingHiddenThieves;
        }

        public static int StealPerTickFor(GameDifficulty d)
        {
            _ = d;
            return StealGoldPerTick;
        }

        public static int NightCapPerThiefFor(GameDifficulty d)
        {
            _ = d;
            return NightCapGoldPerThief;
        }

        /// <summary>Force Sync token — previously March tax per taxable unit. Now steal-per-tick.</summary>
        public static int GoldPerTaxableUnitFor(GameDifficulty d) => StealPerTickFor(d);

        public static string Describe(GameDifficulty d)
        {
            _ = d;
            return $"{StartingHiddenThieves} hidden thieves · {StealGoldPerTick}g every 20s · cap {NightCapGoldPerThief}g/night each · {MaxRecruitersPerWave} recruiters";
        }

        /// <summary>
        /// Mark up to <paramref name="count"/> random non-legend pew recruits as hidden infectors.
        /// Idempotent: only seeds the shortfall if some thieves already exist.
        /// </summary>
        public static int SeedHiddenThieves(List<RecruitInstance> townPool, int count)
        {
            if (townPool == null || count <= 0) return 0;
            int have = CountLivingThieves(townPool, party: null);
            int need = Mathf.Max(0, count - have);
            if (need <= 0) return 0;

            var candidates = CollectInfectCandidates(townPool, party: null);
            int seeded = 0;
            while (seeded < need && candidates.Count > 0)
            {
                int pick = Random.Range(0, candidates.Count);
                MarkAsThief(candidates[pick], infector: true);
                candidates.RemoveAt(pick);
                seeded++;
            }

            Debug.Log(
                $"[DemonKnight] ThiefTax seeded {seeded} hidden infectors (want {count}, had {have}) tip thief-infection-cap");
            return seeded;
        }

        public static int CountLivingThieves(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var seen = new HashSet<string>();
            int n = 0;
            void Consider(RecruitInstance r)
            {
                if (r == null || !r.isHiddenThief) return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                n++;
            }

            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                    Consider(party[i]);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++)
                    Consider(townPool[i]);
            }
            return n;
        }

        public static int CountLivingRecruiters(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            int n = 0;
            var thieves = CollectLivingThieves(townPool, party);
            for (int i = 0; i < thieves.Count; i++)
            {
                if (CanRecruit(thieves[i], townPool, party)) n++;
            }
            return n;
        }

        /// <summary>Kept for Force Sync ValidateCritical. Tick steal no longer taxes per bought unit.</summary>
        public static int CountTaxableUnits(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            return CountLivingThieves(townPool, party);
        }

        public static void ResetNightStealCounters(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            void Reset(RecruitInstance r)
            {
                if (r != null) r.thiefGoldStolenThisNight = 0;
            }
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++) Reset(party[i]);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++) Reset(townPool[i]);
            }
        }

        /// <summary>
        /// Keep at most three recruiters this wave.
        /// Old saves with thieves but no infector flag promote up to three living thieves.
        /// Empty slots convert a new hidden unit into the infector when a recruit is available.
        /// </summary>
        public static int EnsureRecruitersForWave(GameLoopManager loop)
        {
            if (loop == null) return 0;
            return EnsureRecruitersForWave(loop.currentTownPool, loop.recruitedParty);
        }

        public static int EnsureRecruitersForWave(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var thieves = CollectLivingThieves(townPool, party);
            for (int i = 0; i < thieves.Count; i++)
            {
                var t = thieves[i];
                if (t == null) continue;
                // A scouted pew thief cannot recruit. Recruited thieves steal but do not recruit.
                if (IsPewThief(t, townPool, party) && HasIntelReport(t))
                    t.isThiefInfector = false;
                if (!IsPewThief(t, townPool, party))
                    t.isThiefInfector = false;
                if (!t.isHiddenThief)
                    t.isThiefInfector = false;
            }

            var recruiters = CollectLivingRecruiters(townPool, party);
            if (recruiters.Count > MaxRecruitersPerWave)
            {
                for (int i = MaxRecruitersPerWave; i < recruiters.Count; i++)
                    recruiters[i].isThiefInfector = false;
                recruiters = CollectLivingRecruiters(townPool, party);
            }

            int filled = 0;
            // Do not restart infection from zero living thieves.
            while (CountLivingThieves(townPool, party) > 0
                   && recruiters.Count + filled < MaxRecruitersPerWave)
            {
                var candidates = CollectInfectCandidates(townPool, party);
                if (candidates.Count == 0) break;
                int pick = Random.Range(0, candidates.Count);
                var chosen = candidates[pick];
                // A new hidden unit becomes the infector when a recruiter slot is open.
                MarkAsThief(chosen, infector: true);
                if (chosen != null && chosen.isHiddenThief)
                    filled++;
                else
                    break;
            }

            recruiters = CollectLivingRecruiters(townPool, party);
            // Old saves may have thieves and no infector flag, and no spare recruit left.
            if (recruiters.Count == 0)
            {
                thieves = CollectLivingThieves(townPool, party);
                int promote = Mathf.Min(MaxRecruitersPerWave, thieves.Count);
                for (int i = 0; i < promote; i++)
                {
                    if (thieves[i] == null) continue;
                    if (!IsPewThief(thieves[i], townPool, party)) continue;
                    if (HasIntelReport(thieves[i])) continue;
                    thieves[i].isThiefInfector = true;
                }
            }

            int now = CountLivingRecruiters(townPool, party);
            if (filled > 0)
            {
                Debug.Log(
                    $"[DemonKnight] Recruiter slots filled +{filled} → {now}/{MaxRecruitersPerWave} tip thief-intel-stop");
            }
            return now;
        }

        public static int EnsureRecruitersForWaveAndNotify(GameLoopManager loop)
        {
            int now = EnsureRecruitersForWave(loop);
            NotifyIfInfectionStopped(loop);
            return now;
        }

        /// <summary>
        /// One 20s steal tick. Returns gold stolen this tick (0 if frozen / 0g / capped / no thieves).
        /// The flash does not clear thief status. Only infectors recruit after a gold steal.
        /// </summary>
        public static int TickSteal(GameLoopManager loop)
        {
            if (loop == null) return 0;
            if (loop.thiefStealFrozenUntilUnscaled > Time.unscaledTime) return 0;

            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town == null) return 0;
            // 0g: thieves stop recruiting and stop pickpocketing.
            if (town.playerGold <= 0) return 0;

            EnsureRecruitersForWave(loop);

            int per = StealPerTickFor(loop.runDifficulty);
            int cap = NightCapPerThiefFor(loop.runDifficulty);
            var stolenSeats = new List<RecruitInstance>();
            int total = 0;

            void Consider(RecruitInstance r)
            {
                if (r == null || !r.isHiddenThief) return;
                int room = Mathf.Max(0, cap - Mathf.Max(0, r.thiefGoldStolenThisNight));
                if (room <= 0) return;
                int take = Mathf.Min(per, room);
                r.thiefGoldStolenThisNight += take;
                total += take;
                stolenSeats.Add(r);
            }

            var seen = new HashSet<string>();
            if (loop.recruitedParty != null)
            {
                for (int i = 0; i < loop.recruitedParty.Count; i++)
                {
                    var r = loop.recruitedParty[i];
                    if (r == null) continue;
                    if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) continue;
                    Consider(r);
                }
            }
            if (loop.currentTownPool != null)
            {
                for (int i = 0; i < loop.currentTownPool.Count; i++)
                {
                    var r = loop.currentTownPool[i];
                    if (r == null) continue;
                    if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) continue;
                    Consider(r);
                }
            }

            if (total <= 0) return 0;

            int before = town.playerGold;
            town.playerGold = Mathf.Max(0, before - total);
            int stolen = before - town.playerGold;
            if (stolen > 0) loop.runThiefGoldStolen += stolen;
            try { town.UpdateHUD(); } catch { /* soft */ }

            var church = loop.ResolveChurchUI() ?? Object.FindFirstObjectByType<SomersetChurchUI>();
            // Flash only signals. It does not clear isHiddenThief.
            church?.PlayThiefStealTell(stolenSeats, stolen);

            if (stolen > 0 && town.playerGold > 0)
            {
                int recruiters = CountLivingRecruiters(loop.currentTownPool, loop.recruitedParty);
                int infected = InfectAfterSteal(loop, recruiters);
                Debug.Log(
                    $"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves); infection +{infected} recruiters={CountLivingRecruiters(loop.currentTownPool, loop.recruitedParty)} thieves={CountLivingThieves(loop.currentTownPool, loop.recruitedParty)} tip thief-intel-stop");
            }
            else
            {
                Debug.Log($"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves) tip thief-intel-stop");
            }
            NotifyIfInfectionStopped(loop);
            return stolen;
        }

        /// <summary>
        /// After a gold steal, each living recruiter recruits one new hidden thief.
        /// Recruited thieves steal but do not recruit. Killed and scouted units are already gone.
        /// </summary>
        public static int InfectAfterSteal(GameLoopManager loop, int livingRecruiters)
        {
            if (loop == null || livingRecruiters <= 0) return 0;
            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town != null && town.playerGold <= 0) return 0;

            var candidates = CollectInfectCandidates(loop.currentTownPool, loop.recruitedParty);
            int infected = 0;
            int want = Mathf.Min(livingRecruiters, MaxRecruitersPerWave);
            while (infected < want && candidates.Count > 0)
            {
                int pick = Random.Range(0, candidates.Count);
                MarkAsThief(candidates[pick], infector: false);
                candidates.RemoveAt(pick);
                infected++;
            }
            return infected;
        }

        /// <summary>
        /// Victory card: clear thief status on one active thief.
        /// Returns false and clears nobody when no thief is active.
        /// If that thief was a recruiter, a new hidden unit takes the slot when a recruit is available.
        /// </summary>
        public static bool TryClearOneActiveThief(GameLoopManager loop, out string clearedName)
        {
            clearedName = "";
            if (loop == null) return false;
            var thieves = CollectLivingThieves(loop.currentTownPool, loop.recruitedParty);
            if (thieves.Count == 0) return false;
            var pick = thieves[Random.Range(0, thieves.Count)];
            bool wasInfector = pick.isThiefInfector;
            pick.isHiddenThief = false;
            pick.isThiefInfector = false;
            pick.thiefGoldStolenThisNight = 0;
            clearedName = string.IsNullOrEmpty(pick.characterName) ? "a thief" : pick.characterName;
            Debug.Log($"[DemonKnight] Victory card cleared thief status on {clearedName}. tip thief-infection-cap");
            if (wasInfector)
                EnsureRecruitersForWave(loop);
            NotifyIfInfectionStopped(loop);
            return true;
        }

        /// <summary>
        /// Scout arrest: remove thief from church/warband and award +15g bounty.
        /// A scouted pew thief cannot recruit. If they held a recruiter slot, a new hidden unit takes it when a recruit is available.
        /// Returns true when a thief was arrested.
        /// </summary>
        public static bool TryArrestScoutedThief(GameLoopManager loop, RecruitInstance target)
        {
            if (loop == null || target == null || !target.isHiddenThief) return false;

            bool wasInfector = target.isThiefInfector;
            target.isThiefInfector = false;

            if (loop.recruitedParty != null)
            {
                loop.recruitedParty.Remove(target);
                if (!string.IsNullOrEmpty(target.unitID))
                    loop.recruitedParty.RemoveAll(m => m != null && m.unitID == target.unitID);
            }
            if (loop.currentTownPool != null)
            {
                loop.currentTownPool.Remove(target);
                if (!string.IsNullOrEmpty(target.unitID))
                    loop.currentTownPool.RemoveAll(m => m != null && m.unitID == target.unitID);
            }

            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town != null)
            {
                town.playerGold += ScoutArrestBountyGold;
                GameLoopManager.Instance?.NoteGoldEarned(ScoutArrestBountyGold);
                try { town.UpdateHUD(); } catch { /* soft */ }
            }

            target.isHiddenThief = false;
            Debug.Log($"[DemonKnight] Scout arrested {target.characterName} +{ScoutArrestBountyGold}g bounty.");
            if (wasInfector)
                EnsureRecruitersForWave(loop);
            NotifyIfInfectionStopped(loop);
            return true;
        }

        /// <summary>
        /// Once-per-wave tax at March confirm. Tick steal replaced March tax — snapshot parish only.
        /// Returns 0 gold (Force Sync token ApplyMarchTax retained).
        /// </summary>
        public static int ApplyMarchTax(GameLoopManager loop, GameDifficulty difficulty)
        {
            if (loop == null) return 0;
            loop.parishSafeAtBattleStart = CountLivingThieves(loop.currentTownPool, loop.recruitedParty) <= 0;
            Debug.Log(
                $"[DemonKnight] Parish snapshot safe={loop.parishSafeAtBattleStart} diff={NormalizeDifficulty(difficulty)} tip thief-infection-cap");
            return 0;
        }

        static bool CanRecruit(RecruitInstance r, List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            if (r == null || !r.isHiddenThief || !r.isThiefInfector) return false;
            // Any intel report or a kill clears recruiting. Recruited thieves steal but do not recruit.
            if (HasIntelReport(r)) return false;
            if (townPool != null || party != null)
            {
                if (!IsPewThief(r, townPool, party)) return false;
            }
            return true;
        }

        public static bool HasIntelReport(RecruitInstance r)
        {
            return r != null && (r.HasAnyIntelReport || r.isScouted || r.intelTierUnlocked >= 1);
        }

        /// <summary>
        /// tip: thief-intel-stop — scouted / reported units and wave-victory returnees cannot take on the thief trait.
        /// </summary>
        public static bool CannotBecomeThief(RecruitInstance r)
        {
            if (r == null) return true;
            if (HasIntelReport(r)) return true;
            if (r.joinedFromWaveVictory) return true;
            return false;
        }

        /// <summary>Unrecruited scouted units cannot be scouted again.</summary>
        public static bool BlocksRepeatPewScout(RecruitInstance r, List<RecruitInstance> party)
        {
            if (r == null || !HasIntelReport(r)) return false;
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                {
                    var m = party[i];
                    if (m == null) continue;
                    if (ReferenceEquals(m, r)) return false;
                    if (!string.IsNullOrEmpty(r.unitID) && m.unitID == r.unitID) return false;
                }
            }
            return true;
        }

        static bool IsPewThief(RecruitInstance r, List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            if (r == null) return false;
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                {
                    var m = party[i];
                    if (m == null) continue;
                    if (ReferenceEquals(m, r)) return false;
                    if (!string.IsNullOrEmpty(r.unitID) && m.unitID == r.unitID) return false;
                }
            }
            if (townPool == null) return true;
            for (int i = 0; i < townPool.Count; i++)
            {
                var m = townPool[i];
                if (m == null) continue;
                if (ReferenceEquals(m, r)) return true;
                if (!string.IsNullOrEmpty(r.unitID) && m.unitID == r.unitID) return true;
            }
            return true;
        }

        static List<RecruitInstance> CollectLivingRecruiters(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var list = new List<RecruitInstance>();
            var thieves = CollectLivingThieves(townPool, party);
            for (int i = 0; i < thieves.Count; i++)
            {
                if (CanRecruit(thieves[i], townPool, party))
                    list.Add(thieves[i]);
            }
            return list;
        }

        static List<RecruitInstance> CollectLivingThieves(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var list = new List<RecruitInstance>();
            var seen = new HashSet<string>();
            void Consider(RecruitInstance r)
            {
                if (r == null || !r.isHiddenThief) return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                list.Add(r);
            }
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++) Consider(party[i]);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++) Consider(townPool[i]);
            }
            return list;
        }

        static List<RecruitInstance> CollectInfectCandidates(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var candidates = new List<RecruitInstance>();
            var seen = new HashSet<string>();
            void Consider(RecruitInstance r)
            {
                if (r == null || r.isHiddenThief) return;
                if (CannotBecomeThief(r)) return;
                if (RecruitInstance.IsLegendUnit(r.unitType)) return;
                if (r.unitType != UnitType.Peasant
                    && r.unitType != UnitType.Warrior
                    && r.unitType != UnitType.Knight)
                    return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                candidates.Add(r);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++) Consider(townPool[i]);
            }
            // Recruited units are not infection targets. Pew units only.
            _ = party;
            return candidates;
        }

        static void MarkAsThief(RecruitInstance r, bool infector)
        {
            if (r == null || CannotBecomeThief(r)) return;
            r.isHiddenThief = true;
            r.isThiefInfector = infector;
            r.thiefGoldStolenThisNight = 0;
            // tip: church-panels-fear-price — hidden thieves can land at the high class hire.
            r.ApplyHiddenThiefHighClassHire();
        }

        /// <summary>
        /// After a won wave, living returnees sit on pews. Those units cannot become thieves.
        /// </summary>
        public static void MarkWaveVictoryReturnees(GameLoopManager loop)
        {
            if (loop == null) return;
            void Mark(RecruitInstance r)
            {
                if (r == null) return;
                r.joinedFromWaveVictory = true;
            }
            if (loop.currentTownPool != null)
            {
                for (int i = 0; i < loop.currentTownPool.Count; i++)
                {
                    var r = loop.currentTownPool[i];
                    if (r == null) continue;
                    // Units added back from a wave victory cannot become thieves.
                    if (r.joinedFromWaveVictory || r.wavesSurvived > 0 || r.EffectiveVeteranRank > 0)
                        Mark(r);
                }
            }
            if (loop.recruitedParty != null)
            {
                for (int i = 0; i < loop.recruitedParty.Count; i++)
                {
                    var r = loop.recruitedParty[i];
                    if (r == null) continue;
                    if (r.joinedFromWaveVictory || r.wavesSurvived > 0 || r.EffectiveVeteranRank > 0)
                        Mark(r);
                }
            }
        }

        /// <summary>
        /// True when a remaining thief can still infect or a recruiter slot can still convert a new thief.
        /// </summary>
        public static bool CanInfectionMultiply(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var candidates = CollectInfectCandidates(townPool, party);
            if (candidates.Count <= 0) return false;
            int living = CountLivingThieves(townPool, party);
            if (living <= 0) return false;
            int recruiters = CountLivingRecruiters(townPool, party);
            if (recruiters > 0) return true;
            // Empty recruiter slots can still convert an eligible hidden unit while a thief remains.
            return recruiters < MaxRecruitersPerWave;
        }

        public const string InfectionStoppedNotice = "You have stopped the thief infection.";

        /// <summary>
        /// Notify once, the first time no remaining thief can multiply.
        /// Remaining pew or recruited thieves still steal until they die.
        /// </summary>
        public static void NotifyIfInfectionStopped(GameLoopManager loop)
        {
            if (loop == null || loop.thiefInfectionStoppedNotified) return;
            if (CanInfectionMultiply(loop.currentTownPool, loop.recruitedParty)) return;
            loop.thiefInfectionStoppedNotified = true;
            Debug.Log("[DemonKnight] " + InfectionStoppedNotice + " tip thief-intel-stop");
            var church = loop.ResolveChurchUI() ?? Object.FindFirstObjectByType<SomersetChurchUI>();
            try
            {
                church?.WriteStatusFeedback("<color=#7CFF9A>" + InfectionStoppedNotice + "</color>");
            }
            catch { /* church may be closed during battle */ }
        }

        /// <summary>
        /// Hire: recruited thieves keep stealing until killed, but they do not recruit.
        /// </summary>
        public static void OnHired(GameLoopManager loop, RecruitInstance hired)
        {
            if (hired != null && hired.isHiddenThief)
                hired.isThiefInfector = false;
            if (loop == null) return;
            EnsureRecruitersForWave(loop);
            NotifyIfInfectionStopped(loop);
        }

        /// <summary>
        /// After Scout / Investigate / Full Report: that unit cannot become a thief.
        /// A scouted pew thief cannot recruit.
        /// </summary>
        public static void OnIntelReport(GameLoopManager loop, RecruitInstance target)
        {
            if (target != null && HasIntelReport(target))
            {
                if (target.isHiddenThief)
                    target.isThiefInfector = false;
            }
            if (loop == null) return;
            EnsureRecruitersForWave(loop);
            NotifyIfInfectionStopped(loop);
        }
    }
}
