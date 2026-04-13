# BankingKata-DDD

API Bancaire en .NET 8 utilisant le pattern **DDD (Domain-Driven Design)**.

## Architecture

```
BankingKata-DDD/
├── BankingKata-DDD.Domain/        # Couche Domaine (Core)
│   ├── Entities/
│   │   └── Entities.cs             # BankAccount, SavingsAccount, Transaction
│   ├── ValueObjects/
│   │   └── ValueObjects.cs         # Money, AccountNumber
│   ├── Ports/
│   │   └── IRepositories.cs        # Interfaces des repositories
│   └── Services/
│       └── AccountCreationService.cs # Services domain
│
├── BankingKata-DDD.Application/    # Couche Application
│   ├── DTOs/
│   │   └── DTOs.cs                 # Data Transfer Objects
│   └── UseCases/
│       └── Services.cs             # BankAccountService, SavingsAccountService
│
├── BankingKata-DDD.Infrastructure/ # Couche Infrastructure
│   └── Persistence/
│       └── InMemoryRepositories.cs # Implémentations in-memory
│
└── BankingKata-DDD.Api/           # Couche Présentation
    ├── Controllers/
    │   ├── AccountsController.cs
    │   └── SavingsController.cs
    └── Program.cs
```

## Pattern DDD

### Domain (Core) - Centre du système
- **Entities** : `BankAccount`, `SavingsAccount`, `Transaction` - Objets avec identité unique
- **Value Objects** : `Money`, `AccountNumber` - Objets immuables, sans identité, interchangeables
- **Ports** : Interfaces définissant les contrats (Repository interfaces)
- **Domain Services** : `AccountCreationService` - Logique de création encapsulée

### Application
- **UseCases/Services** : `BankAccountService`, `SavingsAccountService` - Orchestrent la logique métier
- **DTOs** : Transfert de données entre couches (pas de dépendances métier)

### Infrastructure
- **Repositories** : Implémentation des ports (InMemory)

### Presentation
- **Controllers** : Endpoints HTTP REST

## Schéma de l'Architecture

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

        subgraph Services
            ACS[AccountCreationService]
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

    ACS --> BA
    ACS --> SA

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
    style ACS fill:#d4e8f4,stroke:#333,color:#000000
    style IBRimpl fill:#f4e8e8,stroke:#333,color:#000000
    style ISRimpl fill:#f4e8e8,stroke:#333,color:#000000
    style ITRimpl fill:#f4e8e8,stroke:#333,color:#000000
```

## Flux de Données

```mermaid
sequenceDiagram
    participant Client
    participant Controller
    participant Service
    participant Port
    participant Entity
    participant Repository

    Client->>Controller: HTTP Request
    Controller->>Service: Appelle use case
    Service->>Port: Appelle interface (Port)
    Port->>Repository: Délègue implémentation
    Repository->>Entity: Persiste données
    Entity-->>Repository: Entité sauvegardée
    Repository-->>Port: Résultat
    Port-->>Service: Retourne données
    Service-->>Controller: DTO
    Controller-->>Client: JSON Response

    Note over Client,Repository: Dépendances vers Domain (inversion)
```

## Dépendances entre projets

```
BankingKata-DDD.Api
    └── BankingKata-DDD.Application
        └── BankingKata-DDD.Domain

BankingKata-DDD.Infrastructure
    └── BankingKata-DDD.Domain
```

Les dépendances vont toujours vers le domaine (règle du dependency inversion)

## Endpoints

### Comptes Courants
| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/accounts` | Liste tous les comptes |
| GET | `/api/accounts/{accountNumber}` | Détails d'un compte |
| POST | `/api/accounts` | Créer un compte |
| POST | `/api/accounts/{accountNumber}/deposit` | Déposer de l'argent |
| POST | `/api/accounts/{accountNumber}/withdraw` | Retirer de l'argent |
| POST | `/api/accounts/{accountNumber}/overdraft` | Modifier le découvert |
| GET | `/api/accounts/{accountNumber}/statement` | Relevé de compte |

### Livrets Épargne
| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/savings` | Liste tous les livrets |
| GET | `/api/savings/{accountNumber}` | Détails d'un livret |
| POST | `/api/savings` | Créer un livret |
| POST | `/api/savings/{accountNumber}/deposit` | Déposer |
| POST | `/api/savings/{accountNumber}/withdraw` | Retirer |

## Exemples de Requêtes

```bash
# Créer un compte
curl -X POST http://localhost:5000/api/accounts \
  -H "Content-Type: application/json" \
  -d '{"accountNumber": "ACC001", "initialBalance": 1000, "overdraftLimit": 500}'

# Déposer de l'argent
curl -X POST http://localhost:5000/api/accounts/ACC001/deposit \
  -H "Content-Type: application/json" \
  -d '{"amount": 500}'

# Obtenir le relevé
curl http://localhost:5000/api/accounts/ACC001/statement
```

## Lancer le Projet

```bash
cd BankingKata-DDD/BankingKata-DDD.Api
dotnet run
```

L'API sera disponible sur `http://localhost:5000`
Swagger disponible sur `http://localhost:5000/swagger`