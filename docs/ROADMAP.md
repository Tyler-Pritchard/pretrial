# Pretrial — Production Roadmap

**Current phase:** M0 — Preproduction  
**Last reviewed:** 2026-12-21  
**Owner and approval authority:** Tyler Pritchard (solo developer)  
**Tracking:** [Preproduction milestone](https://github.com/Tyler-Pritchard/pretrial/milestone/1) · [#2 — Preproduction baseline](https://github.com/Tyler-Pritchard/pretrial/issues/2) · [#6 — Roadmap and vertical slice](https://github.com/Tyler-Pritchard/pretrial/issues/6)

This living document establishes production gates, dependencies, scope boundaries and verification expectations, not commitments to unvalidated features or release dates. The production structure was authorized on 2026-12-21. Candidate creative decisions, implementation experiments and later-phase work require their own approvals.

## 1. Project baseline

Pretrial is an original first-person dark comedy workplace simulator inspired by firsthand pretrial services experience, with psychological tension, narrative mystery, unreliable information, Kafkaesque institutional bureaucracy and a systems-driven backdrop. The precise gameplay loop, narrative structure, art style and architecture remain in discovery.

Technical feasibility is complete:

- The Unity migration from 2022.3 to 6.7 was merged in [PR #1](https://github.com/Tyler-Pritchard/pretrial/pull/1). The pinned editor version is `6000.7.1f1` (see [ProjectVersion.txt](../ProjectSettings/ProjectVersion.txt)).
- `Assets/MainOffice.unity` is the existing technical baseline, with first-person movement, camera and collision behavior described in the [README](../README.md) and previously playtested by the creator.
- The Unity MCP dependency is pinned in [Packages/manifest.json](../Packages/manifest.json). The creator's local Codex/Unity MCP workflow is established.
- The scene is **not** a representative gameplay prototype or vertical slice. The approved core gameplay loop remains to be established.
- Distribution builds, supported target platforms and performance budgets remain unverified. The inspected [EditorBuildSettings.asset](../ProjectSettings/EditorBuildSettings.asset) has an empty scene list. Repository and asset licensing require review.
- Repository inspection is not a new Unity compilation, automated test run or Play Mode verification.

The migration baseline must be preserved. Production implementation is on hold except for separately authorized, bounded experiments.

## 2. Milestones and approval gates

Milestones are outcome-based, not calendar-based. Only M0 is active; M1–M5 are forward planning boundaries, not authorization to implement. Later GitHub milestones need not be created until their scope is approved.

| Phase | Goal | Exit / approval gate | Status |
| --- | --- | --- | --- |
| Technical feasibility | Establish a working Unity baseline and development tooling. | Migration merged; creator's movement/camera/collision playtest completed. | Complete |
| M0 — Preproduction | Establish approved vision, gameplay, art/audio, narrative, technical direction and viable scope. Evaluate material uncertainties through only approved experiments. | Complete preproduction review, approve a bounded vertical slice brief and explicitly authorize implementation. | Active |
| M1 — Vertical slice | Deliver a representative playable experience demonstrating the approved core loop, narrative tone, visual/audio identity and technical approach. | Meet agreed slice acceptance criteria, verify builds and performance against agreed targets, gather playtest evidence and obtain approval for production. | Not authorized |
| M2 — Production | Implement approved systems and content within validated scope. | Meet approved feature and content targets, verify integration and agree on alpha baseline. | Not authorized |
| M3 — Alpha | Reach feature completeness and assess the end-to-end player experience. | Complete defined alpha coverage, address critical blockers and approve beta entry. | Not authorized |
| M4 — Beta | Stabilize the game and validate performance, accessibility and distribution builds. | Meet agreed quality, compatibility and release-readiness criteria. | Not authorized |
| M5 — Release | Prepare and deliver the approved release. | Complete distribution, licensing/provenance, quality checks and creator release sign-off. | Not authorized |

A gate may be reopened if new evidence invalidates its assumptions. A passed gate does not grant blanket authority for new work. Scope changes require explicit decisions and updates to affected documents/issues.

## 3. M0 backlog and dependencies

Use existing issues; do not duplicate planning tickets. Priorities are recommended execution order, not a schedule. Specialist discovery may overlap; final recommendations require cross-discipline coordination.

| Issue | Deliverable | Discipline | Priority / dependencies |
| --- | --- | --- | --- |
| [#2](https://github.com/Tyler-Pritchard/pretrial/issues/2) | Preproduction baseline and sign-off | Executive production | Umbrella; cross-discipline completion and creator gate |
| [#3](https://github.com/Tyler-Pritchard/pretrial/issues/3) | `docs/GAME_VISION.md` | Game design | P0; creative foundation for downstream decisions |
| [#4](https://github.com/Tyler-Pritchard/pretrial/issues/4) | `AGENTS.md` | Engineering | P0; development safeguards before implementation |
| [#5](https://github.com/Tyler-Pritchard/pretrial/issues/5) | `docs/GAME_DESIGN.md` | Game design | P1; vision, narrative input, feasibility and gameplay validation |
| [#6](https://github.com/Tyler-Pritchard/pretrial/issues/6) | `docs/ROADMAP.md` | Executive production | Active; baseline now; final slice brief depends on #3, #4, #5, #7, #8 and #9 |
| [#7](https://github.com/Tyler-Pritchard/pretrial/issues/7) | `docs/ART_DIRECTION.md` | Art direction | P1; vision, comparative studies and engineering constraints |
| [#8](https://github.com/Tyler-Pritchard/pretrial/issues/8) | `docs/NARRATIVE_DESIGN.md` | Narrative design | P1; vision and collaboration with game design |
| [#9](https://github.com/Tyler-Pritchard/pretrial/issues/9) | `docs/TECHNICAL_DESIGN.md` | Engineering | P1; baseline audit now, architecture follows approved gameplay/art requirements |
| [#10](https://github.com/Tyler-Pritchard/pretrial/issues/10) | `README.md` | Executive production | P3; existing README mostly complete; link approved documents later |
| [#11](https://github.com/Tyler-Pritchard/pretrial/issues/11) | Cover and title treatment | Art direction | P3; depends on approved art direction (#7) |

Game design and narrative should jointly evaluate how information gathering, contradictions, institutional rules and encounters might contribute to play. Art and engineering should jointly assess visual style, asset workload and hardware feasibility. Engineering must not impose premature abstractions or mechanics for technical convenience.

Branding should not block gameplay discovery or validation. #10 and #11 remain in M0 and the #2 umbrella; any change to their milestone or completion obligations requires creator approval.

## 4. Scope and change control

**Authorized now:** discovery, interviews, research, design exploration and comparative concept studies; drafting/reviewing existing preproduction deliverables; read-only repository and technical audits; verification of existing behavior where appropriate; individually approved experiments.

**Not authorized:**

- Full production implementation or broad architectural refactoring.
- Changes to production Unity scenes, scripts, assets, packages or project settings merely to anticipate possible features.
- Final art assets, cover replacement or publication of unapproved creative material.
- Assumptions that combat, supernatural elements, procedural generation, elaborate NPC simulation, a particular progression system or any other candidate feature is mandatory.
- Unsupported platform, performance, feature, budget or launch commitments.
- Publication of identifiable real-world case details or private source material. Public design artifacts must use appropriate fictionalization or composites.

### Operating model

| Discipline | Responsibility |
| --- | --- |
| Executive production | Roadmap, milestones, dependencies, trade-offs, risks and issue hygiene |
| Game design | Player experience, design pillars, mechanics, core loop and validation |
| Narrative design | Character/encounter concepts, story structures, authentic tone and privacy boundaries |
| Art direction | Visual/audio identity, environments, UI, references, character style and asset effort |
| Technical architecture | Unity audit, architecture, verification, tooling and development standards |

The creator retains final creative, technical and release approval authority. Specialist recommendations are hypotheses until evaluated and approved. The executive production conversation coordinates cross-discipline questions; reviewed repository documents, issues and PRs are the persistent record of approved work.

Decision lifecycle: **Proposed → Evaluated → Approved → Documented and tracked.** When an approved decision changes, record what changed, why, affected documents/issues, scope impact and approval. Surface conflicts and obtain resolution before dependent implementation.

## 5. Targeted preproduction experiments

An experiment tests a specific uncertainty, not permission to begin production. No experiment is authorized by this roadmap alone.

Before starting, use an existing relevant issue or create a dedicated `prototype` issue only after checking for duplicates and obtaining explicit creator approval. Define:

- Hypothesis and the decision it informs.
- Smallest testable artifact, allowed changes, dependencies and exclusions.
- An agreed time/effort limit.
- Test method, observable success/failure criteria and required evidence.
- Branch and preservation/rollback plan for the existing Unity baseline.
- Decision from results: adopt, revise, reject or gather more evidence.

Report actual results, verification performed, limitations and regressions. Experimental code/content does not become production work automatically. Acceptance, integration and cleanup require explicit approval. Follow approved repository guidelines in `AGENTS.md` once available.

## 6. Preproduction exit checklist

- [ ] **Vision (#3):** approved high concept, intended player experience, design pillars, anti-pillars, differentiators and unresolved questions.
- [ ] **Gameplay (#5):** approved core loop and feasible player actions, supported by appropriate validation; hypotheses distinguished from decisions.
- [ ] **Art/audio (#7):** approved direction informed by comparative studies, consistency, workload and performance.
- [ ] **Narrative (#8):** approved tone, narrative direction, content boundaries and unreliable information; private source material protected.
- [ ] **Engineering (#4, #9):** approved AI workflow, repository safeguards, design-informed architecture, verification and technical constraints.
- [ ] **Vertical slice (#6):** representative experience, bounded content/system requirements, measurable acceptance criteria, dependencies, estimated effort and risks.
- [ ] **Public presentation (#10, #11):** documentation links and cover/title treatment reviewed against existing criteria, or explicit deferral approved and recorded in the umbrella issue.
- [ ] **Sign-off (#2):** creator review of the evidence, trade-offs and remaining risks; explicit authorization to leave preproduction.

### Vertical slice brief — intentionally deferred

The final slice must follow validation of the core loop, narrative and art direction. Required decisions:

| Decision | Status |
| --- | --- |
| Representative player actions and core loop | Pending #3 and #5 |
| Narrative encounter/content scope and tone | Pending #8 and #5 |
| Environment, visual/audio identity and asset scope | Pending #7 and #9 |
| Necessary technical systems and viable performance targets | Pending #9 and design validation |
| Intended play duration, target platform and input/accessibility requirements | Undecided |
| Build, playtest, defect and performance acceptance criteria | Pending slice brief |
| Estimated effort, exclusions and dependencies | Pending approved scope |
| Creator approval to implement | Not granted |

The slice is not a commitment to a fully simulated jail, a particular story structure, any specific system or a release date. Determine the smallest representative experience that tests whether the approved vision is compelling and reproducible.

## 7. Initial risk register

Qualitative ratings are planning judgments, not measured probabilities. Reassess when discovery and experiments supply better evidence.

| Risk | Initial severity | Mitigation / response | Lead |
| --- | --- | --- | --- |
| Authentic administrative tasks may not be enjoyable gameplay. | High | Compare loops and validate engagement before committing to content. | Game design |
| NPC/simulation complexity may exceed the game's needs. | High | Define minimum behavior requirements and test representative interactions before choosing architecture. | Game design / engineering |
| Solo-developer workload and scope creep. | High | Establish anti-pillars, estimate content effort and require scope-change approval. | Executive production |
| Older development hardware may constrain rendering, scene complexity or iteration speed. | Medium–high | Benchmark representative environments on available hardware; agree on targets before asset production. | Engineering / art |
| Conflicting specialist recommendations. | Medium | Record trade-offs and obtain creator resolution before dependent work. | Executive production |
| AI-assisted edits may break Unity serialization, GUIDs or baseline behavior. | Medium | Inspect Unity state and diffs, preserve metadata, use reviewed branches, verify compilation/Play Mode as applicable and report gaps. | Engineering |
| Identifiable or sensitive source material may reach the public repository. | Medium | Keep private material out of GitHub and review fictionalized/composite public content. | Narrative / all |
| Asset provenance, dependency terms or repository licensing may be unclear. | Medium | Record sources and permissions, review obligations and settle licensing before distribution. | Engineering / art |

## 8. Decision log and open questions

| Date | Decision | Status |
| --- | --- | --- |
| 2026-12-21 | Treat the migrated Unity project as technical feasibility; enter preproduction and hold unapproved production implementation. | Approved |
| 2026-12-21 | Organize preproduction around the existing GitHub milestone and #2–#11 issues, with this roadmap and milestone exit gates. | Approved |
| 2026-12-21 | Prepare the initial roadmap as a documentation-only PR. | Authorized; review/merge pending |

Open questions to resolve through specialist workstreams:

- What player experience should guide the design pillars and anti-pillars?
- What core loop makes routine duties, uncertainty and interruptions engaging?
- How might scripted events, emergent behavior and narrative structure interact?
- What visual/audio identity balances authentic atmosphere, emotional impact, asset effort and capability?
- Which technical systems are necessary, and what can remain simple?
- Which platforms, controls, accessibility requirements, performance targets and scope are feasible?
- What constitutes the smallest representative, testable vertical slice?

## 9. Roadmap maintenance

- Begin each review by checking the current repository documents, issues, PRs and prior decisions.
- Update this roadmap when milestone status, approved scope, dependencies, risks or approval gates change.
- Create/update issues for distinct approved work after checking for duplicates. Link the decision, prerequisites, scope, acceptance criteria and verification expectations. Unapproved ideas remain proposals or open questions.
- Use reviewable branches and PRs; keep documentation-only changes separate from Unity implementation.
- Do not close #6 or the M0 umbrella merely because this initial roadmap exists. The representative slice definition and approval gate remain outstanding.
- Link approved documents in the README when available and revisit the repository description after vision approval.

No release date is set. No production gameplay implementation is authorized by this document.
