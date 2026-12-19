# Database schema

```mermaid
erDiagram
    User ||--o{ BoardMember : has
    Board ||--o{ BoardMember : has
    Board ||--o{ BoardInvitation : has
    User ||--o{ BoardInvitation : "receives / sends"
    User ||--o{ Board : creates
    Board ||--o{ BoardList : contains
    BoardList ||--o{ ListCard : contains
    User ||--o{ ListCard : creates
    ListCard ||--o{ CardAssignee : has
    User ||--o{ CardAssignee : "assigned in"
    Board ||--o{ Label : defines
    ListCard ||--o{ CardLabel : has
    Label ||--o{ CardLabel : "used in"
    ListCard ||--o{ Checklist : has
    Checklist ||--o{ ChecklistItem : has
    ListCard ||--o{ CardComment : has
    User ||--o{ CardComment : writes
```

## Rules the application must enforce
- A card's assignees must be members of its board.
- A card's labels must belong to the same board as the card.
- A card can only move to a list the user has access to.
- Removing a member also removes their card assignments on that board.
- Creating a board also creates its Owner membership.
- Transferring ownership: demote the old owner, save, then promote the new one, in one transaction.
- Deleting a label: delete its CardLabel rows first.
- A user who created boards or cards, wrote comments or sent invitations cannot be hard-deleted.

## Ordering
`Position` is a double. Start at 1000, 2000, 3000. To drop between two items, use their midpoint. Renumber the list if gaps become very small.
