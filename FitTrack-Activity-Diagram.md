# FitTrack Gym Management System — Activity Diagram

Based on **Week 10: Activity Diagram and Entity Relationship Diagram** (initial node, activities, decisions, guards, merge, swimlanes, final node).

---

## 1. Overall system workflow (Admin + FitTrack)

```mermaid
flowchart TB
    start((●))
    endnode(((◉)))

    subgraph Admin["Swimlane: Admin"]
        A1([Open FitTrack application])
        A2([Use sidebar navigation])
        A3([Use header tools:<br/>Check In · Crystal Report · Backup · Restore])
        A4([Enter / edit data in forms])
        A5([Confirm backup or restore])
        A6([View or export report])
        A7([Log out])
    end

    subgraph System["Swimlane: FitTrack System"]
        S1([Load data from Data/FitTrackData.xml])
        S2{Data file exists?}
        S3([Seed sample members, plans,<br/>payments, sessions, check-ins])
        S4([Read and validate XML backup])
        S5([Show Dashboard])
        S6{Chosen action?}
        S7([Open Members module])
        S8([Open Plans and Payments module])
        S9([Open Trainer Sessions module])
        S10([Record check-in])
        S11([Generate Crystal Report])
        S12([Backup data to .xml file])
        S13{Restore confirmed?}
        S14([Replace local data from backup])
        S15([Refresh member status Active/Expired])
        S16([Save data to XML])
        S17{Input valid?}
    end

    start --> A1
    A1 --> S1
    S1 --> S2
    S2 -->|"[no]"| S3
    S3 --> S16
    S2 -->|"[yes]"| S4
    S4 --> S15
    S3 --> S15
    S15 --> S16
    S16 --> S5
    S5 --> A2
    A2 --> S6
    S6 -->|"[Dashboard]"| S5
    S6 -->|"[Members]"| S7
    S6 -->|"[Plans & Payments]"| S8
    S6 -->|"[Trainer Sessions]"| S9
    S6 -->|"[Header tools]"| A3
    A3 --> S6
    S7 --> A4
    S8 --> A4
    S9 --> A4
    A4 --> S17
    S17 -->|"[invalid]"| A4
    S17 -->|"[valid]"| S16
    S16 --> S5
    A3 -->|"[Check In]"| S10
    S10 --> S17
    S10 --> S16
    A3 -->|"[Crystal Report]"| S11
    S11 --> A6
    A6 --> S5
    A3 -->|"[Backup]"| S12
    S12 --> S5
    A3 -->|"[Restore]"| A5
    A5 --> S13
    S13 -->|"[no]"| S5
    S13 -->|"[yes]"| S14
    S14 --> S15
    A2 --> A7
    A7 --> endnode
```

---

## 2. Manage member — detailed flow

```mermaid
flowchart TB
    start((●))
    endnode(((◉)))

    subgraph Admin["Swimlane: Admin"]
        M1([Go to Members screen])
        M2{Action?}
        M3([Click ADD])
        M4([Search by name])
        M5([Edit or delete member])
        M6([Fill member form])
        M7([Save or cancel])
    end

    subgraph System["Swimlane: FitTrack System"]
        N1([Display member list and stats])
        N2{Plans available?}
        N3([Show validation message])
        N4([Filter grid by name/status])
        N5([Update Members table])
        N6([Recompute totals:<br/>Total / Active / Expired])
        N7([Persist FitTrackData.xml])
    end

    start --> M1
    M1 --> N1
    N1 --> M2
    M2 -->|"[ADD]"| M3
    M3 --> N2
    N2 -->|"[no]"| N3
    N3 --> M2
    N2 -->|"[yes]"| M6
    M2 -->|"[Search]"| M4
    M4 --> N4
    N4 --> N1
    M2 -->|"[Edit / Delete]"| M5
    M5 --> M6
    M6 --> M7
    M7 -->|"[cancel]"| N1
    M7 -->|"[save]"| N5
    N5 --> N6
    N6 --> N7
    N7 --> N1
    M2 -->|"[Back to Dashboard]"| endnode
```

---

## 3. Backup and restore — detailed flow

```mermaid
flowchart TB
    start((●))
    endnode(((◉)))

    subgraph Admin["Swimlane: Admin"]
        B1([Click Backup or Restore<br/>on header bar])
        B2([Choose file location or backup file])
        B3([Confirm replace data])
    end

    subgraph System["Swimlane: FitTrack System"]
        R1{Backup or Restore?}
        R2([Save current dataset to .xml])
        R3([Show backup saved message])
        R4{Valid FitTrack backup?}
        R5([Show error message])
        R6{Admin confirms restore?}
        R7([Copy backup over FitTrackData.xml])
        R8([Reload all tables])
        R9([Refresh open screens])
    end

    start --> B1
    B1 --> R1
    R1 -->|"[Backup]"| B2
    B2 --> R2
    R2 --> R3
    R3 --> endnode
    R1 -->|"[Restore]"| B2
    B2 --> R4
    R4 -->|"[no]"| R5
    R5 --> endnode
    R4 -->|"[yes]"| B3
    B3 --> R6
    R6 -->|"[no]"| endnode
    R6 -->|"[yes]"| R7
    R7 --> R8
    R8 --> R9
    R9 --> endnode
```

---

## Notation checklist (from Week 10 PDF)

| Symbol | Used in diagram |
|--------|------------------|
| **Initial state** | Filled circle `((●))` at start |
| **Activity state** | Rounded rectangle `([...])` |
| **Control flow** | Arrows between activities |
| **Decision node** | Diamond `{...}` |
| **Guard** | Labels on arrows e.g. `[yes]`, `[no]`, `[ADD]` |
| **Merge** | Multiple paths returning to same activity (e.g. back to Dashboard) |
| **Swimlanes** | `subgraph Admin` / `subgraph System` |
| **Final state** | Double circle `(((◉)))` at log out / end of sub-process |

---

## FitTrack processes covered

| Module | Activities |
|--------|------------|
| **Startup** | Load XML, seed if missing, refresh membership status |
| **Dashboard** | Recent check-ins, upcoming sessions, stats |
| **Members** | Add, edit, delete, search, status filters |
| **Plans & Payments** | Edit plans, record/edit payments, search |
| **Trainer Sessions** | Schedule on calendar, add/edit/delete sessions |
| **Check-in** | Select active member and access type |
| **Crystal Report** | Preview, print, export text report |
| **Backup / Restore** | Save or replace `FitTrackData.xml` |

*Diagram aligns with FitTrackTPS (Forms 1–4, `DataStore`, header tools).*