# Student Mastery Tracker

This tracker controls learning ownership. Keep theory and coding evidence separate so an explanation is not mistaken for independent implementation ability.

Use these levels:

```text
Not introduced
Practicing
Understands
Can work independently
```

Use this evidence shape when updating a concept:

```text
Concept:
Level:
Theory evidence:
Applied coding evidence:
Evidence source (student-authored file/diff or reconstruction):
Routine eligibility: Yes/No
Last demonstrated:
Needs practice:
```

Theory evidence means the student explains purpose, data flow, choices, or predicted behavior in their own words.

Applied coding evidence means the student independently authors or materially modifies a meaningful code block, then explains and verifies it. Agent-generated code, copied code, approval, or an explanation of agent-written code never count as applied coding evidence.

Only mark `Can work independently` and `Routine eligibility: Yes` after both evidence tracks are recorded for the same concept. Until then, related core code stays student-owned with scaffolding and review.

## Example

```text
Concept: Commands
Level: Understands
Theory evidence: Student explained why SaveCommand uses CanExecute and named the property change that refreshes it.
Applied coding evidence: Not yet demonstrated.
Evidence source: Concept checkpoint on the profile form.
Routine eligibility: No
Last demonstrated: 2026-09-24
Needs practice: Independently add and verify CanExecute on another form without a full implementation from the agent.
```

## Concepts

```text
Models: Understands
  - Theory evidence: Student explained in their own words that MemoryCard stores the specific card's data and whether it is currently face-up or face-down.
  - Applied coding evidence: Not yet demonstrated.
  - Evidence source: Concept checkpoint on MemoryGame Slice 1.
  - Routine eligibility: No
  - Last demonstrated: 2026-12-01
  - Needs practice: Independently author/complete MemoryCard and MemoryGameEngine logic and verify behavior.
Properties: Not introduced
INotifyPropertyChanged: Not introduced
ObservableCollection: Not introduced
XAML binding: Not introduced
Commands: Not introduced
CanExecute: Not introduced
async/await: Understands
  - Theory evidence: Student predicted that omitting await on RotateYTo causes the rotation and image swap to happen simultaneously instead of sequentially.
  - Applied coding evidence: Not yet demonstrated.
  - Evidence source: Concept checkpoint on MemoryGame Slice 1 flip animation.
  - Routine eligibility: No
  - Last demonstrated: 2026-12-01
  - Needs practice: Independently implement and verify the async FlipCardAsync sequence.
DI: Not introduced
Shell navigation: Not introduced
validation: Not introduced
testing: Not introduced
```
