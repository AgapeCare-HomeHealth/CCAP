# CCAP workflow, patient status, and milestone summary

## At a glance

| Workflow stage | Workflow-stage status | Patient status behavior | Milestone when no higher-priority rule applies |
|---|---|---|---|
| Referral | Pending, In Progress, Needs attention, or Completed | New patients start Pending. Creating a referral alone does not make the patient Active. | Referral |
| Insurance | Pending, In Progress, Needs attention, or Completed | Patient remains Pending until referral, insurance verification, and all Admission requirements are complete. | Insurance |
| Admission | Pending, In Progress, Needs attention, or Completed | Patient can become Active when the referral exists, insurance is verified, and all five Admission checklist items are complete. | Admission |
| SOC | Pending, In Progress, Needs attention, or Completed | SOC checklist completion does not itself change patient status. | SOC |
| On-Going Care | Pending, In Progress, Needs attention, or Completed | Usually Active; saving TIF/ROC/recertification dates can change Active to TIF or TIF back to Active. | On-Going Care |
| Recertification | Pending, In Progress, Needs attention, or Completed | Usually retains the current Active or TIF status. A recertification date can affect TIF status. | RECERT, unless the latest recertification record has a TIF or ROC date. |
| Discharge | Pending, In Progress, Needs attention, or Completed | Patient remains open until a final outcome is saved. The final outcome moves the patient to Archived. | DC CLOSEOUT; after final outcome, ARCHIVED |

**Workflow-stage status is separate from patient status and milestone.** Every stage is required in the current workflow. An unfinished stage is marked **Needs attention** when work has started in a later stage; otherwise the current stage is **In Progress** and later untouched stages are **Pending**.

## Milestone priority

The milestone is selected in this order:

1. **ARCHIVED** — final outcome is set or patient status is Archived.
2. **DC CLOSEOUT** — a discharge date exists, discharge checklist work has started, or Discharge is the current workflow stage.
3. **TIF, ROC, or RECERT from the latest recertification history record** — only the last record by entry order is used. Its later TIF/ROC date wins; a tie favors ROC. If that record has neither date, milestone is RECERT.
4. **Patient-level TIF, ROC, or Recert date** — used only when there are no recertification history records. The latest date wins; ties favor RECERT, then ROC, then TIF.
5. **Current workflow stage** — used when no higher-priority rule or applicable date supplies the milestone.

Milestone selection does not wait for a recertification checklist to be complete. For example, an incomplete latest record can still determine a TIF, ROC, or RECERT milestone. A discharge closeout or archived outcome takes priority over those date-based milestones.

## Recertification completion

A recertification history record keeps workflow at **Recertification**, not back at On-Going Care. Recertification is complete only when each saved record has a Received Date, PCP & PT Notified set to Yes or N/A, and all seven cycle checklist items set to Yes or N/A. At least one discharge checklist item must also be complete before the workflow advances to Discharge.
