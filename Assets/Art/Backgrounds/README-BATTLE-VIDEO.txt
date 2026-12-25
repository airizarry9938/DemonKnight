tip: fight-background-video — looping VideoPlayer fight BG (static fallback).

DemonKnight — fight-scene VIDEO background (drop path)

WHERE TO PUT THE CLIP (pick one; first match wins at runtime)

  1) Architect Tab 3 → Churchyard Battle → Video (mp4)
  2) Inspector
       Managers → BattlefieldVisualizer → Battle Background Video
       Assign your VideoClip asset.
  3) Project import + Resources auto-load
       Assets/Art/Backgrounds/BattlefieldLoop.mp4
       AND copy/duplicate to:
       Assets/Resources/Art/Backgrounds/BattlefieldLoop.mp4
       (Resources path used by code: Art/Backgrounds/BattlefieldLoop — no extension)

  4) StreamingAssets (builds / URL playback)
       Assets/StreamingAssets/BattlefieldLoop.mp4

STILL IMAGE FALLBACK (if no video yet)

  Assets/Art/Backgrounds/Battlefield.jpg  (or .png) → Sprite on BattleBackground
  Same paths documented in BATTLEFIELD-ART.txt / BattlefieldVisualizer XML.

HOW IT PLAYS

  March → PrepareBattlefield → ApplyVideoBackground
  VideoPlayer on BattlefieldVisualizer plays into a RenderTexture.
  Each frame copies onto BattlefieldArena/BattleVideoBackground, a SpriteRenderer.
  Unity 6000.0 2D URP draws that sprite the same way it draws the still.
  The sprite sorts above the still and behind units. Loops, no audio.
  Still sprite dims behind the video.
  Console logs "[DemonKnight] Battle video playing:" when a clip starts.
  Decode errors log "[DemonKnight] Battle video error:".

NO CLIP YET?

  Game still runs. Console logs this drop path. Brown/tint still background shows.
  Boss waves also show a bottom dialog bar (BattleBossDialogUI) on enter.

FORMAT TIPS

  .mp4 (H.264) recommended. Keep resolution ~1280×720 for the default RT.
  Loop-friendly clip (seamless end→start) looks best.
