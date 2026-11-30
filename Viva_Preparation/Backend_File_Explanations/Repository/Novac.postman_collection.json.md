# Novac.postman_collection.json

[Open actual source](../../../Novac.postman_collection.json) · [Study index](../../00_START_HERE.md)

## Purpose

Bundle repeatable manual requests for login, seed setup and review workflow.

## Dependencies, types and declarations

Uses role tokens, collection variables and IDs. A forbidden Employee approval request exercises role policy. Values and scripts holding credentials are not reproduced.



## Connections and functions

Uses role tokens, collection variables and IDs. A forbidden Employee approval request exercises role policy. Values and scripts holding credentials are not reproduced.

## Code walkthrough

### Authentication

- Admin login — POST /
- Manager login — POST /
- Team Leader login — POST /
- Employee login — POST /

### Setup (Admin then Manager)

- Create Project Manager — POST /
- Create Employee — POST /
- Create Team Leader — POST /
- Create project — POST /
- Add employee to project — POST /
- Create team and assign lead — POST /

### Workflow (Team Leader, Employee, Team Leader)

- Team Leader dashboard — GET /
- Team Leader creates assigned task — POST /
- Employee starts task — PUT /
- Employee submits for review — PUT /
- Employee cannot approve task (expect 403) — PUT /
- Team Leader returns task for changes — PUT /
- Employee resubmits after corrections — PUT /
- Team Leader approves task — PUT /

This outline keeps setup values and credential-bearing excerpts private.

## Practical example

Follow the relevant stage of the [demo project walkthrough](../../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**What does a Postman collection prove?** It defines requests and assertions for when they are run.

## Revision

Uses role tokens, collection variables and IDs. A forbidden Employee approval request exercises role policy. Values and scripts holding credentials are not reproduced.

[API reference](../../08_API_Reference.md) · [Business rules](../../12_Business_Logic.md)
