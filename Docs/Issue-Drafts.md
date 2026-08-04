# Issue and Milestone Drafts

Open these issues yourself, replace placeholders, and keep each implementation on the suggested one-word branch. A PR should include `Closes #<issue>` only when its acceptance criteria are complete.

## Milestones

| Milestone | Purpose | Issues |
|---|---|---|
| Workshop Core | Replace the prototype with a tested PC/VR teaching slice | 1 |
| Online Play | Add verified host-authoritative internet sessions | 2 |
| Audio Integrations | Add compliant external music selection | 3 |
| Release Candidate | Produce device-tested signed builds | 4–5 |

The original `22d41c6` prototype maps to Workshop Core: it established spawn, move, trigger, and count scripts. Issue 1 records the follow-up that removes random/tag coupling and adds the workshop system.

---

## 1. Workshop-ready deterministic PC/VR boxing

**Suggested branch:** `workshop`  
**Milestone:** Workshop Core  
**Labels:** `feature`, `documentation`, `tests`

### Problem

The prototype has random spawning, tag-based hit detection, hit-only scoring, no keyboard mode, no repeatable multiplayer round, and tutorials that duplicate solution code.

### Acceptance criteria

- [ ] One seeded rules core serves PC and VR.
- [ ] Ten combinations use left/right jab, hook, and uppercut cues.
- [ ] First VR contact validates explicit glove hand and block-local face.
- [ ] VR glove contact validates hand + face; Editor can still verify spawn/charts.
- [ ] Hits, misses, combo, and capped multiplier are tested.
- [ ] Solo and same-seed local two-player rounds complete.
- [ ] Local music selection works with bundled or instructor-supplied clips.
- [ ] Workshop, instructor, templates, solution, and root setup docs agree with code.
- [ ] CI compiles and runs EditMode tests.

### Exclusions

Online matchmaking, raw hand-pose networking, automatic beat-map generation, and external music credentials.

### Verification

Record Unity version, EditMode result, PC keyboard result, VR device/result, and any unverified platform.

---

## 2. Add host-authoritative online challenge sessions

**Suggested branch:** `netplay`  
**Milestone:** Online Play  
**Labels:** `feature`, `multiplayer`, `security`

### Problem

Local Challenge shares a seed on one machine. Internet play needs session discovery, relay transport, authentication, authority rules, disconnect recovery, and multi-device testing.

### Proposed path

Use current Unity-supported `com.unity.netcode.gameobjects` with `com.unity.services.multiplayer` Sessions/Relay. Resolve and lock versions through Package Manager for the repository's exact Unity version. Do not synchronize raw VR physics; the host owns seed, start tick, block IDs, accepted hits, and scores.

### Acceptance criteria

- [ ] Linked development Unity Cloud project and documented environments.
- [ ] Host/join flow works with anonymous authentication and Relay.
- [ ] Both clients reconstruct the same `SessionDescriptor` and cue order.
- [ ] Host rejects duplicate, unknown, early, late, and impossible hit submissions.
- [ ] Disconnect, host exit, timeout, and reconnect states have visible outcomes.
- [ ] Multiplayer Play Mode test plus two physical devices pass.
- [ ] No service credentials appear in assets, logs, builds, or command arguments.

### Sources

- [Unity Multiplayer Services package](https://docs.unity3d.com/6000.0/Manual/com.unity.services.multiplayer.html)
- [Netcode for GameObjects package](https://docs.unity3d.com/6000.0/Manual/com.unity.netcode.gameobjects.html)
- [Unity multiplayer quickstart](https://docs.unity.com/en-us/multiplayer/quickstarts/casual-co-op-quickstart)

---

## 3. Harden CDN music hosting

**Suggested branch:** `cdn-audio`  
**Milestone:** Audio Integrations  
**Labels:** `feature`, `infra`, `legal-review`

### Problem

Solo streams cleared tracks from a public R2 bucket (`Resources/Solo/music_cdn.json`). Production needs confirmed rights, cache/CDN headers, and a documented upload naming convention.

### Acceptance criteria

- [ ] Only cleared / licensed tracks are hosted.
- [ ] Object keys match snake_case track titles (`eye_of_the_tiger.mp3`).
- [ ] Public read works from Unity Editor and device builds.
- [ ] Missing object falls back to the generated groove without crashing.
- [ ] Cache headers and bucket access notes are documented for instructors.

---

## 4. Replace the runtime demo with prefab-backed release scene

**Suggested branch:** `playscene`  
**Milestone:** Release Candidate  
**Labels:** `task`, `unity`, `qa`

### Acceptance criteria

- [ ] Replace runtime-created objects with saved prefab and scene references without changing behaviour.
- [ ] Scene includes configured block prefab, spawner, score, session, keyboard input, music, and left/right gloves.
- [ ] PC camera path works without XR hardware.
- [ ] XR path works on the named target headset.
- [ ] Missing-device, loading, empty-playlist, and end-of-round states are visible.
- [ ] Scene is the only intentional build entry or build profiles are documented.
- [ ] Before/after screenshots and short capture are attached to the PR.

---

## 5. Sign and hardware-test release artifacts

**Suggested branch:** `releaseqa`  
**Milestone:** Release Candidate  
**Labels:** `release`, `qa`, `security`

### Acceptance criteria

- [ ] Replace `com.DefaultCompany.VRTemplate` with an owned Android identifier.
- [ ] Configure keystore handling through protected secrets; never commit it.
- [ ] Tag build produces Windows and Android artifacts.
- [ ] Windows build launches and completes a keyboard round.
- [ ] APK installs and completes a round on the named headset.
- [ ] Version, checksums, known limitations, rollback, and test devices are in release notes.
