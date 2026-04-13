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
        IBR Impl[InMemoryBankAccountRepository]
        ISR Impl[InMemorySavingsAccountRepository]
        ITR Impl[InMemoryTransactionRepository]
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

    IBR Impl --> BA
    ISR Impl --> SA
    ITR Impl --> T

    style HTTP fill:#f9f,stroke:#333
    style AC fill:#bbf,stroke:#333
    style BS fill:#bfb,stroke:#333
    style BA fill:#dfd,stroke:#333
    style IBR fill:#fdd,stroke:#333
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