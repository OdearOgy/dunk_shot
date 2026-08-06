# Dunk Shot - Game Design Document

## Base Game Clone + Gameplay Extension

---

## 1. Game Overview

| Attribute           | Description                                                                                                                        |
| ------------------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| **Game Title**      | Dunk Shot                                                                                                                          |
| **Genre**           | Arcade / Sports (Basketball)                                                                                                       |
| **Platform**        | Mobile (Portrait), PC                                                                                                              |
| **Session Length**  | 30 seconds - 3 minutes                                                                                                             |
| **Target Audience** | Casual gamers, all ages                                                                                                            |
| **Core Experience** | Satisfying basketball shooting with escalating difficulty                                                                          |
| **Scope**           | **Base game ONLY** (no skins shop, no challenge modes, no daily rewards, no currency meta-systems) + wind mechanic as an extension |

---

## 2. Core Mechanics

### 2.1 Slingshot Aiming

- **Input**: Touch/Click on the ball and drag backward (like Angry Birds slingshot)
- **Visual Feedback**: A trajectory preview line shows the ball's predicted arc. While dragging, the **net visually stretches** from the rim toward the ball (rubber-band deformation, possibly spring joint, of the white net mesh).
- **Trajectory Preview Line**: The dashed trajectory line is **NOT full length**. It ends slightly before the apex of the arc, so the player only sees a small portion of the initial curve. They cannot see exactly where the ball will land - only the initial direction and power. This preserves some guesswork and skill requirement.
- **Power & Speed Scaling**:
  - **Distance dragged** directly translates to **launch power and ball speed**.
  - **Full drag** = maximum speed/strength. The ball travels fast and far, easily reaching distant hoops.
  - **Small drag** = low speed/strength. The ball moves slowly and covers less distance. If the drag is too small, the ball will **physically lack the strength to reach the next hoop** and will fall short.
  - There is no minimum power auto-correction - the player must drag sufficiently to generate enough momentum for the shot.
- **Angle**: Direction from ball to drag point determines launch angle
- **Release**: Finger lifted = ball launched with current power/angle. On release, a **gray circle fade effect** briefly appears at the launch point and fades out.
- **Reset**: Dragging finger back to ball cancels the shot (no penalty)

### 2.1a Ball Rotation

- The ball **rotates** when thrown. Rotation speed correlates with launch velocity.
- Ball rotation stops when the ball comes to rest or is caught by the net.

### 2.1b First Throw FTUE (Unmissable Tutorial)

- On the very first game session (or after a hard reset), the first throw is **guaranteed to succeed**.
- The player can drag and release as many times as needed; the ball will not trigger Game Over until it has scored at least once.
- A text prompt **"Drag the ball to start"** is visually highlighted near the ball.
- This ensures the player's first interaction is a success moment within 3 seconds of gameplay start.

### 2.2 Ball Physics

- **Gravity**: Standard downward acceleration
- **Bounce**: Ball bounces off rim, floor, and walls with energy decay
- **Rim Physics**: Ball can roll around the rim and either fall in (make) or out (miss)
- **Arc Predictability**: Physics are consistent so players can learn and master trajectories
- **Terminal Velocity**: None - ball always decelerates naturally via gravity and friction

### 2.3 Hoop Spawning & Movement

- After every successful basket, the previous hoop disappears
- the current hoop has it's rim color grayed out
- A new hoop spawns at a **randomly selected position** from a predefined set of spawn points
- Spawn points vary in:
  - **Horizontal distance** from player (close, mid, far)
  - **Vertical height** (low, mid, high)
  - **Direction** (left, right, or straight above)
- No two consecutive hoops spawn in the exact same position
- **Moving Hoops (Base Game)**: Some hoops spawn with horizontal or vertical movement, sliding back and forth across the screen at a constant speed.

### 2.4 Win/Lose Condition

- **Win**: There is no win condition - it's an infinite high-score chaser
- **Lose**: The ball misses the hoop AND comes to rest on the floor without going in
  - If the ball is still bouncing / moving, the game continues
  - If the ball goes out of bounds (off-screen sides), it's a miss

---

## 3. Scoring System

### 3.1 Base Scoring

| Event                                                          | Points Awarded                                          |
| -------------------------------------------------------------- | ------------------------------------------------------- |
| **Normal Make** (ball touches rim/backboard before going in)   | +1 Point                                                |
| **Bounce Score** (ball bounces off wall/floor before going in) | +1 Point base + **"BOUNCES"** text showing bounce count |
| **Perfect Throw** (ball goes through net without touching rim) | See Perfect Throw Streak table below                    |

### 3.2 Perfect Throw Streak Scoring

Consecutive perfect throws increase the score bonus with each step, capping at **+10 per perfect throw**:

| Streak Count        | Points Awarded               | Visual State                                                        |
| ------------------- | ---------------------------- | ------------------------------------------------------------------- |
| 1st Perfect         | +2 Points                    | "PERFECT" text fade in/out                                          |
| 2nd Perfect         | +3 Points                    | Gray **smoke effect** emits from the ball                           |
| 3rd+ Perfect        | +4 to +10 Points (scales up) | **Fire effect** + smoke combined. Score counter shows "Perfect xN". |
| Cap (10th+ Perfect) | +10 Points                   | Maximum bonus reached. Fire/smoke effects continue.                 |

- **Streak Break**: Any non-perfect make or miss resets the streak counter to 0. Smoke/fire effects immediately fade out when the ball touches the rim edges.
- **Streak Flash**: When scoring a new perfect throw while fire is active, a brief **white flash effect** occurs on the ball.
- **Best Score Celebration**: When the player beats their high score, a **particle burst + confetti/birthday effect** plays around the score text.

### 3.3 Score Display

- Score is displayed prominently at the top center of the screen
- High score is saved locally and displayed below current score
- Score persists across sessions

---

## 4. Star Collection System (Base Game)

- **Stars** spawn near hoops (typically floating between the ball spawn and the target hoop, or near the hoop itself).
- **Collection**: If the ball physically passes through or touches the star, it is collected.
- **Visual Feedback**: The collected star flies up toward a **total stars counter** in the top-left corner of the screen with a **scale pop animation**.
- **Purpose**: Stars are the sole persistent collectible. They are used to unlock **ball skins** (cosmetic only - no gameplay changes). This is the only meta-progression layer in the base game.
- **Star Spawn Rules**: Stars do not spawn on every hoop. Probability increases slightly with score to maintain engagement in longer runs.

---

## 5. Game Loop (Flow)

```
[MAIN MENU]
    |
    v
[START GAME] --- Ball drops from top, bounces inside hoop until stop. First hoop spawned.
    |
    v
[AIMING STATE] --- Player drags to aim, trajectory line visible, hoop stretches
    |
    v
[SHOOTING STATE] --- Ball in air, physics active, ball rotates
    |
    |--[MISS]--> [GAME OVER SCREEN] --> Shows score, high score, total stars, "Play Again" button
    |
    v
[MAKE STATE] --- Ball goes through net, celebration VFX, star collected (if touched)
    |
    v
[SCORE UPDATE] --- Points added, perfect streak updated, new hoop spawns, ball respawns
    |
    v
[AIMING STATE] (repeat)
```

---

## 6. Progression & Difficulty

### 6.1 Difficulty Scaling (Base Game)

The game gets harder as the player's score increases by altering hoop spawn logic and movement:

| Score Range | Difficulty Modifier                                                                |
| ----------- | ---------------------------------------------------------------------------------- |
| 0 - 5       | Hoops spawn at close/mid distance only, mostly centered. **No wind.**              |
| 6 - 15      | Hoops can spawn at far distance, more vertical variation. **Moving hoops appear.** |
| 16 - 30     | Faster spawn transitions, more extreme angles. Wind intensity increases.           |
| 31+         | Maximum distance/height variety, faster transitions. Stronger wind.                |

### 6.2 No Lives / No Continues

- One miss = game over immediately (except the very first FTUE throw)
- No second chances, no revive mechanics
- Pure arcade loop: die, retry, beat your high score

---

## 7. UI / UX

### 7.1 In-Game HUD

- **Current Score**: Top center, large bold font
- **High Score**: Top center below current score, smaller font, "BEST: X"
- **Total Stars**: Top left, small star icon + number
- **Perfect Streak**: Next to score when active (e.g., "Perfect x3")
- **Wind Indicator**: Top left (when active) - arrow icon with 1–3 chevrons for strength
- **Mute Button**: Top right corner (music/sfx toggle)

### 7.2 Game Over Screen

- **Score**: Large display of final score
- **Best Score**: Display of all-time high score (with confetti if new best)
- **Total Stars**: Display of lifetime collected stars
- **"Play Again" Button**: Centered, prominent
- **"Menu" Button**: Secondary, bottom of screen

### 7.3 Main Menu

- **Title Logo**: Center top. **Animates in on first launch** (e.g., bounces down). On restart/game over returns, it simply shifts back and forth subtly.
- **"Play" Button**: Center, large and prominent
- **High Score**: Displayed below Play button
- **Total Stars**: Displayed near high score
- **Mute Toggle**: Top right
- **Transition**: Smooth fade from menu screen to gameplay

### 7.4 Input Rules

- Game is entirely playable with **one finger / one mouse button**
- No on-screen buttons required during gameplay
- Menu buttons are large, with generous touch targets (min 80x80dp)
- **Settings/Restart icons** fade out during gameplay; **pause icon** fades in instead

---

## 8. Art Style

### 8.1 Visual Direction

- **Style**: Flat 2D vector art with bold outlines and vibrant colors
- **Palette**: Bright, saturated colors - orange ball, red/white hoop, blue gradient sky background
- **Perspective**: Side-view 2D platformer style (not isometric)
- **Animation Style**: Snappy, minimal tweening, satisfying physics-based motion

### 8.2 Key Assets

| Asset                             | Description                                                                                                                                                                                                                                                                                                 |
| --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Ball**                          | Orange sphere with black stripe lines (classic basketball look), slight shadow beneath. Can emit smoke/fire VFX.                                                                                                                                                                                            |
| **Hoop**                          | Orange rim, white net (animated mesh when ball passes through), rectangular backboard (white/transparent). Can have extra bounce walls or circle bouncer attachments.                                                                                                                                       |
| **Background**                    | Simple gradient sky (daytime), maybe subtle cloud shapes for depth                                                                                                                                                                                                                                          |
| **Floor**                         | Dark horizontal line or simple colored strip at bottom - ball can bounce off it                                                                                                                                                                                                                             |
| **Trajectory Line (No Wind)**     | Dashed white/yellow line showing predicted path. **NOT full length** - ends slightly before the apex, so only a small portion of the initial arc is visible. The player sees direction and power, but not the full landing point.                                                                           |
| **Trajectory Line (Wind Active)** | Dual-line system (both lines follow the same truncated length rule - not full length): **Solid bright line** = raw physics path without wind; **Ghost dashed line** (red/blue) = actual predicted path with wind force applied. Player sees initial arc direction for both, but not the full landing point. |
| **Particles**                     | Small star/sparkle burst on successful make; brief white flash on swish                                                                                                                                                                                                                                     |
| **Star Collectible**              | Small golden star that spawns near hoops. Flies to top-left counter when collected.                                                                                                                                                                                                                         |
| **Circle Bouncer**                | Special attachment that appears on some hoops. Amplifies bounce strength when the ball hits it.                                                                                                                                                                                                             |
| **Extra Bounce Walls**            | Temporary wall attachments on hoops that extend the bounce surface. Fade out when the hoop despawns.                                                                                                                                                                                                        |

### 8.3 Animation / VFX List

| Animation                      | Trigger                                                                                                         |
| ------------------------------ | --------------------------------------------------------------------------------------------------------------- |
| **Net Swish**                  | Ball passes through net - net vertices deform and ripple                                                        |
| **Ball Bounce Squash**         | Ball hits surface - brief squash/stretch deformation                                                            |
| **Score Pop**                  | Score increments - number briefly scales up and down                                                            |
| **Hoop Spawn**                 | New hoop appears - scales from 0 to 1 with a "pop"                                                              |
| **Net Stretch**                | Player drags to aim - the white net mesh deforms and stretches from the rim toward the ball, like a rubber band |
| **Gray Launch Circle**         | Ball released - gray circle fades in at launch point, then fades out                                            |
| **Hoop Gray-Out**              | Ball reaches hoop - hoop color desaturates, scales down slightly, then fades out                                |
| **Orange Wall Bounce Wave**    | Ball bounces off screen wall - orange ripple/wave effect at contact point                                       |
| **Perfect Text**               | Perfect throw scored - "PERFECT" text fades in/out. Counter updates next to it on streaks.                      |
| **Bounces Text**               | Ball bounces off wall/floor before scoring - "BOUNCES" text fades in/out with bounce count.                     |
| **Smoke Effect**               | 2nd consecutive perfect throw - gray smoke emits from the ball. Persists until streak breaks.                   |
| **Fire Effect**                | 3rd+ consecutive perfect throw - fire + smoke combined on the ball. Intensifies with streak.                    |
| **Streak Flash**               | New perfect throw while fire is active - brief white flash on the ball                                          |
| **Star Fly**                   | Star collected - star animates flying to top-left total counter with scale pop                                  |
| **Best Score Celebration**     | New high score achieved - confetti/birthday particle burst around score text                                    |
| **Bounce Wall / Bouncer Fade** | When hoop with attachments despawns - attachments fade out                                                      |
| **Ball Intro Drop**            | Game start - ball drops from top of screen, bounces inside starting hoop until full stop                        |

---

## 9. Audio

### 9.1 Sound Effects (SFX)

| Sound                   | Trigger                                                                                                             |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------- |
| **Shoot Whoosh**        | Ball launched - air whoosh, amplitude increases with drag strength/power                                            |
| **Bounce**              | Ball hits floor/backboard - rubber bounce sound (pitch varies by velocity)                                          |
| **Rim Hit / Knock**     | Ball hits rim or wall edges - metallic "clank" or knock sound                                                       |
| **Make**                | Ball goes in - satisfying "swish" net sound + subtle celebration chime                                              |
| **Perfect Throw Sound** | Clean perfect throw - higher-pitched chime. **Pitch shifts upward** with each consecutive perfect throw in a streak |
| **Bounced Score Sound** | Ball scores after wall/floor bounce - distinct bounce-score sound                                                   |
| **Star Collection**     | Star collected by ball - star pickup chime                                                                          |
| **Circle Bouncer Hit**  | Ball hits the circle bouncer attachment - unique bouncer hit sound                                                  |
| **Fire Sound**          | 3rd+ consecutive perfect throw - subtle fire crackle/whoosh layered on ball flight                                  |
| **Game Over**           | Ball comes to rest after miss - low tone / deflate sound                                                            |
| **Button Tap**          | Any UI button pressed - short tap/click sound                                                                       |

### 9.2 Music

- **Menu**: only sound of a title text's ball appearing and hitting the text, and then the popup sound of the hoop and the ball
- **Gameplay**: No music during gameplay to keep focus on physics timing and SFX (or VERY subtle ambient loop)
- **Game Over**: Brief musical sting

---

## 10. Haptic Feedback (Mobile)

| Trigger                  | Haptic                                                           |
| ------------------------ | ---------------------------------------------------------------- |
| **3rd+ Perfect Throw**   | Short haptic pulse on 3rd and every consecutive perfect throw    |
| **Ball Bounce (Strong)** | Light tap on hard wall/floor bounce (optional, device-dependent) |
| **Star Collection**      | Subtle pop haptic                                                |
| **Game Over**            | Short double-tap or failure buzz                                 |

_Note: Haptics are optional on PC builds and should gracefully degrade if the device does not support them._

---

## 11. Camera System

### 11.1 Base Game Camera Rules

- **Orthographic Camera**: Camera always shows a side-view of the screen (2D platformer perspective).
- **Two Hoops Visible**: The camera always frames **two hoops** - the current hoop (where the ball is) and the next target hoop. This helps the player focus only on the upcoming target.
- **Hoop Normalization**: After each successful throw, the camera **slides/pans** so that the ball's current hoop is always normalized to the **same bottom-level position** on screen. The next hoop appears above it.
- **Perfect Throw Shake**: On the **3rd and consecutive perfect throws**, a very small, barely-visible **camera shake** occurs to add juice.
- **Smooth Transitions**: All camera movement uses smooth interpolation (e.g., lerp over 0.2–0.4s). No hard cuts.
- **Menu → Gameplay**: Smooth fade/transition from main menu into the gameplay scene.

---

## 12. Technical Requirements

- **Engine/Framework**: Unity
- **Physics**: Realistic 2D ball bouncing, gravity, and collision detection. Wind force applied as continuous horizontal acceleration while ball is airborne.
- **Resolution**: Portrait aspect ratio (9:16 or 9:19), scales to any mobile resolution
- **Save System**: Local JSON file or PlayerPrefs storing:
  - High Score
  - Total Stars Collected
  - Mute toggle state
- **Framerate**: Target 60fps on all target devices
- **Input**: Touch (mobile) + Mouse (PC)

---

# 13. GAMEPLAY EXTENSION: Wind System with Dual Trajectory Visualization

> **Design Goal**: Add environmental challenge and a layer of visual-spatial skill to the base game without adding new controls or meta-systems. Wind forces the player to compensate their aim, but the dual-trajectory UI makes the compensation readable and satisfying rather than guesswork.

---

### 13.1 Wind Behavior

- **Activation**: Wind begins appearing after the player reaches a score of **5**.
- **Wind Force**: A horizontal force (left or right) is applied to the ball while it is airborne.
- **Intensity Levels**:
  - **Breeze**: Light push, barely noticeable (Score 10–20)
  - **Wind**: Moderate deflection, clearly visible on trajectory (Score 21–36)
  - **Gale**: Strong drift, requires significant aim correction (Score 37+)
- **Duration**: Wind direction and strength persist for **1–3 consecutive shots**, then re-roll. This gives the player time to adapt before a new wind state appears.
- **Visual Indicator**: A small wind arrow icon appears in the top-left corner showing direction and approximate strength (e.g., 1–3 chevrons).

### 13.2 Dual Trajectory Visualization

While wind is active, the aiming preview shows **two** trajectory lines simultaneously. Both lines follow the same **truncated length rule** as the base game (not full length - they end slightly before the apex):

| Line                 | Style                                                                               | Physics                                                 | Purpose                                                                                                                    |
| -------------------- | ----------------------------------------------------------------------------------- | ------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------- |
| **Main Trajectory**  | Solid, bright (White or Yellow)                                                     | **No wind** - pure gravity/velocity arc                 | Reference line showing initial direction "this is where the ball would start on a calm day"                                |
| **Ghost Trajectory** | Dashed, faded, different color (Red if wind pushes left, Blue if wind pushes right) | **With wind** - full physics including horizontal drift | **Target line** - shows the initial arc with wind drift applied. The player aligns this with the hoop's general direction. |

**How the player uses it:**

1. The player drags to aim.
2. They see the **Main Trajectory** heading in one direction (ignoring wind).
3. They see the **Ghost Trajectory** diverging from the Main line due to wind.
4. The player adjusts their drag until the **Ghost Trajectory** points toward the hoop.
5. Release - the ball follows the Ghost path and goes in.

**Note on Truncated Lines:** Because both lines are short (not showing the full arc), the player must use **intuition and experience** to judge the final landing point, not just read a full-length preview. The Ghost line shows the _initial wind deflection_, but the player must mentally extrapolate the rest.

**Design Intent:**

- The Main line preserves the player's learned intuition from no-wind shots.
- The Ghost line makes the wind effect concrete and readable instead of hidden math.
- Truncated lines maintain the base game's skill ceiling - the player must learn to "feel" the physics, not just read a complete preview.
- It turns wind compensation into a **visual alignment puzzle** rather than blind trial-and-error.

### 13.3 Wind's Effect on Shot Difficulty

- **High Arc Shots**: Ball spends more time in the air = more time for wind to push it. Ghost line diverges farther from Main line.
- **Low/Fast Shots**: Ball reaches the hoop quickly = less wind drift. Ghost and Main lines stay closer together.
- This creates a natural risk/reward tradeoff: high arc shots are easier to aim in still air, but harder to correct in wind.

### 13.4 Design Rationale for Extension

| Concern                           | Solution                                                                                                             |
| --------------------------------- | -------------------------------------------------------------------------------------------------------------------- |
| **Does it add complexity?**       | One new visual element (Ghost line), but it makes the complexity feasable by making wind readable instead of opaque. |
| **Does it extend replayability?** | Yes. Wind randomization means no two runs feel identical. Players develop a new skill: reading wind compensation.    |
| **Is it fair?**                   | Yes. Wind only activates after score 10, giving the player time to learn base physics. Intensity scales gradually.   |

---

## 14. Open Questions / Future Considerations

- Should wind ever blow vertically (updraft/downdraft), or strictly horizontal? - yes, in the future that should be possible to implement.
- How should wind interact with moving hoops? (Does wind affect the hoop itself? No - only the ball.)
- Should there be a brief sound cue when wind changes direction/strength between shots? - in the future yes
- What is the maximum wind strength cap to keep the game fair but challenging? - will determine this after initial implementation.

---

## 15. Summary

This GDD describes a **tight, focused clone** of Dunk Shot's core arcade experience: basketball shooting, physics-based satisfaction, and an infinite high-score loop.

The base game includes:

- **Slingshot aiming** with trajectory preview, hoop stretch, and ball rotation
- **FTUE**: First throw is guaranteed success with "Drag the ball to start" prompt
- **Moving hoops** that slide both horizontally and vertically
- **Perfect Throws** that award escalating bonus points (+2 up to +10) with smoke/fire VFX progression
- **Bounce scoring** with "BOUNCES" text feedback
- **Star collection** system with fly-to-counter animation
- **Two-hoop camera** with bottom-level normalization
- **Rich VFX**: Gray launch circles, orange wall bounce waves, hoop gray-out, confetti on best score
- **Pitch-shifting SFX** on consecutive perfect throws
- **Haptics** on 3rd+ perfect throws

The **Wind System** extension adds natural depth:

- **Environmental challenge** that scales with player skill (score-based activation)
- **Dual Trajectory Visualization** that makes wind compensation readable and satisfying
- **Strategic depth** - high arc vs. fast shot tradeoffs become meaningful in wind

All while maintaining the original's simplicity: **one input, one goal, endless mastery.**
