# Architecture DDD - BankingKata-DDD

```mermaid
graph TD
    subgraph Presentation
        HTTP[HTTP Requests]
        AC[AccountsController<br/>api/accounts]
        SC[SavingsController<br/>api/savings]
    end

    subgraph Application
        BS[BankAccountService]
        SS[SavingsAccountService]
        DTO[DTOs<br/>BankAccountDto<br/>TransactionDto<br/>StatementDto]
    end

    subgraph Domain
        subgraph Entities
            BA[BankAccount]
            SA[SavingsAccount]
            T[Transaction]
        end

        subgraph ValueObjects
            M[Money]
            AN[AccountNumber]
        end

        subgraph Ports
            IBR[IBankAccountRepository]
            ISR[ISavingsAccountRepository]
            ITR[ITransactionRepository]
        end
    end

    subgraph Infrastructure
        IBRimpl["InMemoryBankAccountRepository"]
        ISRimpl["InMemorySavingsAccountRepository"]
        ITRimpl["InMemoryTransactionRepository"]
    end

    HTTP --> AC
    HTTP --> SC

    AC --> BS
    SC --> SS

    BS --> DTO
    SS --> DTO

    BS --> IBR
    BS --> ITR
    SS --> ISR

    IBR --> BA
    ISR --> SA
    ITR --> T

    IBRimpl --> BA
    ISRimpl --> SA
    ITRimpl --> T

    style HTTP fill:#e8f4f8,stroke:#333,color:#000000
    style AC fill:#d4e8f4,stroke:#333,color:#000000
    style SC fill:#d4e8f4,stroke:#333,color:#000000
    style BS fill:#d4f4e8,stroke:#333,color:#000000
    style SS fill:#d4f4e8,stroke:#333,color:#000000
    style DTO fill:#e8e4f4,stroke:#333,color:#000000
    style BA fill:#e8f4d4,stroke:#333,color:#000000
    style SA fill:#e8f4d4,stroke:#333,color:#000000
    style T fill:#e8f4d4,stroke:#333,color:#000000
    style M fill:#f4e8d4,stroke:#333,color:#000000
    style AN fill:#f4e8d4,stroke:#333,color:#000000
    style IBR fill:#f4d4e8,stroke:#333,color:#000000
    style ISR fill:#f4d4e8,stroke:#333,color:#000000
    style ITR fill:#f4d4e8,stroke:#333,color:#000000
    style IBRimpl fill:#f4e8e8,stroke:#333,color:#000000
    style ISRimpl fill:#f4e8e8,stroke:#333,color:#000000
    style ITRimpl fill:#f4e8e8,stroke:#333,color:#000000
```

### Architecture DDD en couches

| Couche | Composants | Responsabilité |
|--------|------------|----------------|
| **Presentation** | Controllers | Endpoints HTTP |
| **Application** | Services, DTOs | Use cases, orchestration |
| **Domain** | Entities, ValueObjects, Ports | Logique métier, interfaces |
| **Infrastructure** | Repositories | Implémentation persistence |

### Composants Domain

- **Entities** : Objets avec identité (BankAccount, SavingsAccount, Transaction)
- **Value Objects** : Objets immuables (Money, AccountNumber)
- **Ports** : Interfaces définissant les contrats (IRepositories)

### Dépendances

```
Presentation → Application → Domain
Infrastructure → Domain
```

Les dépendances vont toujours vers le domaine (règle du dependency inversion)