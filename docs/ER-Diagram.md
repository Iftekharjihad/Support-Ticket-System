# Entity Relationship Diagram

```mermaid
erDiagram
    USER ||--o{ ACCOUNT : "has login accounts"
    USER ||--o{ TICKET : "submits"
    USER |o--o{ TICKET : "is assigned to"
    TICKET_CATEGORY ||--o{ TICKET : "classifies"
    TICKET ||--o{ TICKET_ASSIGNMENT : "has assignments"
    USER ||--o{ TICKET_ASSIGNMENT : "works on"
    USER |o--o{ TICKET_ASSIGNMENT : "assigns"
    TICKET ||--o{ TICKET_REPLY : "has replies"
    USER ||--o{ TICKET_REPLY : "writes"
    TICKET ||--o{ TICKET_STORAGE : "has files"
    TICKET_REPLY ||--o{ TICKET_REPLY_STORAGE : "has files"
    TICKET ||--|{ TICKET_HISTORY : "has history"
    USER |o--o{ TICKET_HISTORY : "acts in"
    TICKET ||--o{ NOTIFICATION : "triggers"
    USER ||--o{ NOTIFICATION : "receives"
    TICKET |o--o| FEEDBACK : "is rated by"
    USER |o--o{ FEEDBACK : "gives"
    USER |o--o{ FEEDBACK : "is rated as agent"

    USER {
        uuid Id PK
        string FirstName
        string LastName
        string Handle UK
        string Email UK
        string Phone UK "nullable"
        bool EmailVerified
        bool PhoneVerified
        enum Role "Customer, Agent, Admin"
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    ACCOUNT {
        uuid Id PK
        uuid UserId FK
        enum Provider "Email, Phone"
        string ProviderAccountId UK
        string PasswordHash "nullable for phone login"
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    TICKET_CATEGORY {
        string Slug PK
        string CategoryTitle UK
        string Description "nullable"
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    TICKET {
        uuid Id PK
        uuid UserId FK "customer who submitted the ticket"
        uuid AssignedAgentId FK "nullable"
        string Title
        string Description "nullable"
        string CategorySlug FK
        enum Status "Open, InProgress, Resolved, Closed"
        enum Priority "Low, Medium, High"
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    TICKET_ASSIGNMENT {
        uuid Id PK
        uuid TicketId FK
        uuid AgentId FK
        uuid AssignedBy FK "nullable"
        datetime AssignedAt
        datetime AcceptedAt "nullable"
        datetime RejectedAt "nullable"
        datetime EndedAt "nullable"
    }

    TICKET_REPLY {
        uuid Id PK
        uuid TicketId FK
        uuid RepliedBy FK
        string ReplyText
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    TICKET_STORAGE {
        uuid Id PK
        uuid TicketId FK
        string Url UK
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    TICKET_REPLY_STORAGE {
        uuid Id PK
        uuid ReplyId FK
        string Url UK
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }

    TICKET_HISTORY {
        uuid Id PK
        uuid TicketId FK
        uuid ActorId FK "nullable"
        string Action
        json OldValue "nullable"
        json NewValue "nullable"
        datetime RecordedAt
    }

    NOTIFICATION {
        uuid Id PK
        uuid TicketId FK
        uuid UserId FK
        string Message
        enum Type "TicketStatusChanged, AgentReplied, TicketAssigned"
        bool IsRead
        datetime CreatedAt
        datetime ReadAt "nullable"
    }

    FEEDBACK {
        uuid Id PK
        uuid TicketId FK "unique, nullable"
        uuid UserId FK "nullable"
        uuid AssignedAgentId FK "nullable"
        int Star "1 to 5"
        string Message "nullable"
        datetime CreatedAt
        datetime UpdatedAt "nullable"
    }
```

## Relationships

- A **User** has one or more **Accounts** for login (email or phone provider).
  Login credentials stay separate from the user profile.
- A **User** (customer) submits many **Tickets**; a Ticket belongs to one customer.
- A **User** (agent) can be assigned to many **Tickets**. Assignment is optional,
  so a new Ticket can stay unassigned until an agent is assigned.
- A **TicketCategory** classifies many **Tickets**. Categories are identified by
  a slug (for example `billing` or `technical-support`).
- A **Ticket** has many **TicketAssignments**, keeping the full history of which
  agent worked on it, who assigned them, and whether they accepted or rejected.
- A **Ticket** has many **TicketReplies**; each reply is written by one User.
- **TicketStorage** and **TicketReplyStorage** hold attachment file URLs for a
  ticket and for individual replies.
- A **Ticket** has many **TicketHistory** entries recording every change with
  its old and new values — a full audit trail.
- A **Ticket** triggers many **Notifications**; each notification is received
  by one User.
- A **Ticket** can receive one **Feedback** rating (1–5 stars) from the customer,
  rating the assigned agent.

## Design Notes

- `Handle`, `Email`, and `Phone` are unique per user.
- One account per provider per user: `(UserId, Provider)` is unique, and
  `ProviderAccountId` is unique across accounts.
- `PasswordHash` is required for email accounts and stays null for phone login.
- `AssignedAgentId` on Ticket is the current agent; `TicketAssignment` keeps
  the assignment history behind it.
- Feedback foreign keys are nullable so feedback survives if a ticket or user
  is removed.
