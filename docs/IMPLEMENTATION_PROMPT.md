# Ashfall implementation prompt

Use the following prompt in the repository root. It covers the first playable release and gives a follow-up agent a way to continue from an existing implementation.

---

Act as the Unity gameplay engineer and experience designer for NDung's 2D RPG. Implement and verify a playable Windows x64 release called **Ashfall — The Ninth Gate**. Use the existing Unity project, its supplied pixel art, animation sheets, music and sound effects. Keep the original campaign and its saves accessible. Take inspiration from seeded action-platformer runs and create original layouts, characters, encounters and presentation.

First inspect Git status, project version, build scenes, input settings, save lifecycle, player states and UI. Run existing checks. Identify what already works and preserve it. Avoid replacing completed systems. If the entire baseline passes, focus the next iteration on distinct room silhouettes, alternate routes and encounter balance. Use seed 135790 as a comparison point. Keep uncommitted user work separate. If the editor is open, use an isolated build copy.

## Player journey

From the first screen I can start immediately, enter a seed, read the controls or return to my campaign. I can learn the counter in the first room and tell why I took damage. At each gate I decide between recovery and a harder encounter with a stronger build. When I win or fall I can retry the same seed or reroll.

## Delivery plan

Work in small vertical slices. For each feature create a local feature branch, define an observable acceptance test, reproduce any failure, implement the smallest coherent change, rerun checks and review the diff. Commit only scoped files. Integrate verified branches into local main. Keep generated players and build caches out of Git.

1. Build seeded routes for three regions of three rooms each. Generate reachable platforms, safe starts, optional healing, raised gates, readable hazards and a boss at each region's end. Keep generation independent of frame rate and cosmetic randomness.
2. Implement responsive fixed-step movement, short and full jumps, input buffering, ledge grace, drop-through, dash counters, a three-hit chain and a charge burst. Give each of three common foes and three bosses a distinct pattern. Bosses change behavior below half health.
3. Offer six stackable run-only relics. Show both effects and stakes before equipping. Retry must clear all temporary state. Never replace a campaign save without an explicit in-game confirmation.
4. Use moonlit silhouettes, warm highlights, mint rewards and coral danger with readable shapes. Match contact frames to damage. Add layered scenery, a quiet idle pose, dash trails, impact sparks, brief hit pauses and a reduced-motion option. Check player visibility near lamps, crowds and platforms.
5. Keep menu focus visible. Provide keyboard and pointer navigation, pause, a field guide, a HUD driven by real timers, clear victory and defeat screens, and a safe campaign entry. Review startup event order and subscriptions.
6. Run the model checks and compile a Windows player. Replay at least 1,000 seeds for layout invariants and multiple complete mixed routes. Check death, retry, pause, campaign loading with isolated save data, boss phases and real input. Inspect screenshots at 1280×720 and a smaller window. Fix observed regressions. Verify the release has no test driver and the archive includes its runtime dependencies.

Update README with controls, architecture, exact build steps, test results and remaining risks. Deliver the executable path, ZIP, branch and commit summary, and evidence of what actually ran. Do not publish externally.

## Workflow references

- [Matt Pocock's skills](https://github.com/mattpocock/skills) for a clear player outcome and testable increments.
- [Superpowers writing plans](https://github.com/obra/superpowers/blob/main/skills/writing-plans/SKILL.md) for bounded tasks with explicit verification.
- [ECC verification loop](https://github.com/affaan-m/ECC/blob/main/skills/verification-loop/SKILL.md) for build, test and diff review.
- [Game development skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) for UI, visuals and feedback timing.
