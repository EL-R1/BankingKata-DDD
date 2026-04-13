# BankingKata-DDD

API Bancaire en .NET 8 utilisant le pattern **DDD (Domain-Driven Design)**.

## Architecture

```
BankingKata-DDD/
├── BankingKata-DDD.Domain/        # Couche Domaine
│   ├── Entities/
│   │   └── Entities.cs           # BankAccount, SavingsAccount, Transaction
│   ├── ValueObjects/
│   │   └── ValueObjects.cs       # Money, AccountNumber
│   └── Ports/
│       └── IRepositories.cs      # Interfaces des repositories
│
├── BankingKata-DDD.Application/   # Couche Application
│   ├── DTOs/
│   │   └── DTOs.cs               # Data Transfer Objects
│   └── UseCases/
│       └── Services.cs           # BankAccountService, SavingsAccountService
│
├── BankingKata-DDD.Infrastructure/ # Couche Infrastructure
│   └── Persistence/
│       └── InMemoryRepositories.cs # Implémentations in-memory
│
└── BankingKata-DDD.Api/          # Couche Présentation
    ├── Controllers/
    │   ├── AccountsController.cs
    │   └── SavingsController.cs
    └── Program.cs
```

## Pattern DDD

### Domain (Core)
- **Entities** : `BankAccount`, `SavingsAccount`, `Transaction` - Objets avec identité
- **Value Objects** : `Money`, `AccountNumber` - Objets immuables sans identité
- **Ports** : Interfaces définissant les contracts (repository interfaces)

### Application
- **UseCases/Services** : `BankAccountService`, `SavingsAccountService` - Orchestrent la logique
- **DTOs** : Transfert de données entre couches

### Infrastructure
- **Repositories** : Implémentation des ports (InMemory)

### Presentation
- **Controllers** : Endpoints HTTP REST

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

## Dépendances entre projets

```
BankingKata-DDD.Api
    └── BankingKata-DDD.Application
        └── BankingKata-DDD.Domain

BankingKata-DDD.Infrastructure
    └── BankingKata-DDD.Domain
```