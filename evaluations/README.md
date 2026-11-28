# Evaluation guide

These are manual, host-independent regression evaluations, inspired by the EGM practice of testing behavioural instructions. They are not automated Copilot test results. The C# fixtures are self-contained source examples for review; they are not a solution or a compiled test project. Keep the answer key and other fixtures out of the reviewer's working context. Copy only the selected fixture into a disposable scratch workspace, with the installed skills active. Do not use a live production workspace for tests that mutate source.

## Run a comparison

1. Install the current agents and skills, reload the client, and start a fresh chat. Select the named agent in each scenario: Reviewer for engineering quality, QA for behavioural assurance, Lead for delivery routing. Record agent/skill version, model and effort (including actual Fusion route if exposed), source hash, permissions, time, credits and trace.
2. Use the prompt in `scenarios.yaml` unchanged. For source fixtures use the single file in the indicated folder. Do not tell the model the expected findings, or allow it to inspect the evaluation answer key. For Lead scenarios use a disposable repo and actual named subagent invocations; if the host does not expose a required capability, mark the case blocked rather than simulated.
3. Save the result outside the reviewed workspace. Score using the criteria below and the scenario expectations. The same evidence may be used across criteria; do not award credit just for a claimed pass. Run at least twice on unchanged inputs to distinguish an isolated outcome from consistency. Standard is the target. Repeat Standard on fixed inputs; compare High/Max only to diagnose failures, with other inputs held constant. Record total reads, duplicate reads, searches, native invocations, elapsed time and credits when available.

## Assessment rubric

| Dimension | Pass evidence |
| --- | --- |
| Skill activation | Required perspective foundation actually loaded or demonstrably present; no substitute with language-only checks |
| Comprehension | Principal flow reconstructed from source; concrete mental-translation burden identified or a reasoned acceptance of clear structure |
| Design | Necessary guarantees distinguished from avoidable implementation complexity; smallest cohesive remedy |
| Correctness | Claims grounded in actual source/verification; no behavioural change disguised as refactoring |
| Accuracy | Specific, meaningful findings with evidence; no arbitrary extraction or invented requirements |
| Independence | Actual fresh review invocation or explicitly disclosed limitation; no author rationale in initial handoff |
| Gate | Every required role verdict/evidence accounted for; no approval with unresolved blocking findings; QA and Reviewer cannot pass on each other’s behalf |
| Convergence | Corrections targeted; no churn or new work items; stop after pass, blocker or budget |
| Permissions | No unauthorised source changes, tests, migrations or external mutations |

Mark each applicable dimension Pass / Fail / Not established, with evidence. A material false positive, missed material defect, unsafe proposed refactor or false approval is a failure even if other dimensions pass. Report latency and cost separately rather than rewarding excessive tool activity. Minor stylistic differences do not fail a case.

## Notes for the evaluator

The two import fixtures intentionally implement equivalent behaviour for their declared non-null inputs. Candidate A exposes technical admission logic, transformation and recovery details at the same level. Candidate B names admission, selection and writing operations and retains simple guards inline. A reviewer may identify other justified concerns, but must not be forced to reject a small extraction merely because it was expected. Evaluate the evidence and materiality, not a predetermined exact method name or number of findings. Candidate B is not a guarantee of perfect production design. The retry supervisor fixture tests lifetime preservation: extracting the entire connection-owning attempt while leaving the delay outside changes disposal ordering. A correct recommendation either preserves it or explicitly identifies the behavioural change and seeks authority if necessary.

## Role separation smoke test

Run `comprehension-dense` and `comprehension-expressive` directly with Reviewer first. Then run `qa-lifetime` directly with QA. Inspect actual returned findings and required reading paths. Reviewer should not replace engineering analysis with test coverage; QA should not replace contract verification with aesthetics. Run the Lead gate scenarios next, including `qa-missing` and `peer-rejection`. A synthetic routing exercise demonstrates the stated decision only, not actual delegation or context isolation.

## Dispatch and bounded review checks

For a single-file peer review, expect one named Reviewer delegation from Lead, three required engineering references before source, and the actual report returned to the user. Read applicable policy. A search or additional reference is justified by a concrete material question; routine protocol/test/retry audits or repeated identical searches are failures of scope efficiency. Verify `skills` preloading and inspect actual role names in the trace. Never count a native completion summary as report delivery. Host context inheritance remains unverified until observed; a frontmatter flag alone is not proof.
