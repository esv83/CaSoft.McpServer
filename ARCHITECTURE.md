# CaSoft.StaffActivity - Serveur MCP Activite Ambulanciers

## Vue d'ensemble

Ce projet est un **serveur MCP (Model Context Protocol)** permettant a des intelligences artificielles d'interroger les donnees d'activite des ambulanciers en **lecture seule**.

Il expose 5 outils MCP metier correspondant a des cas d'usage precis : classements par heures, recherche d'horaires de debut, calcul de moyennes.

---

## Architecture

Le projet suit une architecture **Clean Architecture + Hexagonale** avec 4 couches strictement separees :

```
┌─────────────────────────────────────────────┐
│           McpServer (Adaptateur)            │
│  Outils MCP, Security, Program.cs           │
├─────────────────────────────────────────────┤
│          Application (Cas d'usage)          │
│  Use Cases, DTOs, McpResponse               │
├─────────────────────────────────────────────┤
│             Domain (Noyau)                  │
│  Entites, Value Objects, Ports (interfaces) │
├─────────────────────────────────────────────┤
│         Infrastructure (Adapters)           │
│  EF Core, Repository, Audit Logger          │
└─────────────────────────────────────────────┘
```

### Regles de dependance

- **Domain** ne depend de rien (couche pure)
- **Application** depend uniquement de Domain
- **Infrastructure** depend de Domain et Application (implemente les ports)
- **McpServer** depend de Application et Infrastructure (composition racine)

---

## Structure des projets

```
CaSoft.StaffActivity.sln
│
├── src/
│   ├── CaSoft.StaffActivity.Domain/          # Noyau metier
│   │   ├── Entities/
│   │   │   ├── Ambulancier.cs                # Entite ambulancier
│   │   │   └── ActiviteJour.cs               # Activite journaliere
│   │   ├── ValueObjects/
│   │   │   ├── Periode.cs                    # Periode avec validation
│   │   │   ├── GroupBy.cs                    # Enum day/week/month
│   │   │   └── SortDirection.cs              # Enum asc/desc
│   │   └── Ports/
│   │       └── IActiviteRepository.cs        # Port de lecture des donnees
│   │
│   ├── CaSoft.StaffActivity.Application/     # Cas d'usage
│   │   ├── DTOs/
│   │   │   ├── AmbulancierClassementDto.cs   # DTO classement general
│   │   │   ├── AmbulancierMoyenneDto.cs      # DTO moyenne individuelle
│   │   │   ├── AmbulancierDebutTotDto.cs     # DTO debut le plus tot
│   │   │   ├── AmbulancierDebutMoyenDto.cs   # DTO debut moyen
│   │   │   └── McpResponse.cs                # Enveloppe de reponse MCP
│   │   ├── Common/
│   │   │   └── McpCallContext.cs             # Contexte d'appel (securite)
│   │   └── UseCases/
│   │       ├── GetAmbulanciersByWeeklyHoursUseCase.cs
│   │       ├── GetAmbulanciersByEarliestStartUseCase.cs
│   │       ├── GetAmbulanciersByAverageStartTimeUseCase.cs
│   │       ├── GetAmbulancierAverageHoursUseCase.cs
│   │       └── GetAmbulanciersByAverageHoursUseCase.cs
│   │
│   ├── CaSoft.StaffActivity.Infrastructure/  # Implementation technique
│   │   ├── Persistence/
│   │   │   ├── StaffActivityDbContext.cs      # DbContext EF Core
│   │   │   └── Configuration/
│   │   │       └── ActiviteJourConfiguration.cs  # Mapping sur la vue SQL
│   │   ├── Repositories/
│   │   │   └── ActiviteRepository.cs         # Implementation du port
│   │   ├── Logging/
│   │   │   └── McpAuditLogger.cs             # Journalisation des appels
│   │   └── DependencyInjection.cs            # Extension d'enregistrement DI
│   │
│   └── CaSoft.StaffActivity.McpServer/       # Hote MCP (point d'entree)
│       ├── Tools/
│       │   ├── GetAmbulanciersByWeeklyHoursTool.cs
│       │   ├── GetAmbulanciersByEarliestStartTool.cs
│       │   ├── GetAmbulanciersByAverageStartTimeTool.cs
│       │   ├── GetAmbulancierAverageHoursTool.cs
│       │   └── GetAmbulanciersByAverageHoursTool.cs
│       ├── Security/
│       │   └── McpAuthenticationOptions.cs   # Configuration authentification
│       ├── Program.cs                        # Point d'entree
│       └── appsettings.json                  # Configuration
│
├── tests/
│   ├── CaSoft.StaffActivity.Application.Tests/
│   │   └── UseCases/
│   │       ├── GetAmbulanciersByWeeklyHoursUseCaseTests.cs
│   │       ├── GetAmbulancierAverageHoursUseCaseTests.cs
│   │       └── GetAmbulanciersByEarliestStartUseCaseTests.cs
│   └── CaSoft.StaffActivity.Infrastructure.Tests/
│       └── Repositories/
│           └── ActiviteRepositoryTests.cs
│
└── sql/
    └── vw_AmbulancierActiviteJour.sql        # Script de creation de la vue
```

---

## Les 5 outils MCP exposes

### 1. `get_ambulanciers_by_weekly_hours`

**Objectif** : Classement des ambulanciers par heures totales sur une semaine.

| Parametre        | Type     | Requis | Description                    |
|------------------|----------|--------|--------------------------------|
| weekStart        | string   | Oui    | Date debut semaine (yyyy-MM-dd)|
| weekEnd          | string   | Oui    | Date fin semaine (yyyy-MM-dd)  |
| agenceId         | int?     | Non    | Filtre par agence              |
| categorieId      | int?     | Non    | Filtre par categorie           |
| includeInactive  | bool     | Non    | Inclure les inactifs           |

**Tri** : heures totales decroissant, puis nom alphabetique.

---

### 2. `get_ambulanciers_by_earliest_observed_start`

**Objectif** : Ambulanciers avec le debut de journee le plus matinal observe.

| Parametre    | Type     | Requis | Description                    |
|--------------|----------|--------|--------------------------------|
| dateFrom     | string   | Oui    | Date debut (yyyy-MM-dd)        |
| dateTo       | string   | Oui    | Date fin (yyyy-MM-dd)          |
| top          | int?     | Non    | Limite le nombre de resultats  |
| agenceId     | int?     | Non    | Filtre par agence              |
| categorieId  | int?     | Non    | Filtre par categorie           |

**Tri** : heure de debut la plus tot croissant.

---

### 3. `get_ambulanciers_by_average_start_time`

**Objectif** : Classement par heure moyenne de debut de journee.

| Parametre    | Type     | Requis | Description                    |
|--------------|----------|--------|--------------------------------|
| dateFrom     | string   | Oui    | Date debut (yyyy-MM-dd)        |
| dateTo       | string   | Oui    | Date fin (yyyy-MM-dd)          |
| top          | int?     | Non    | Limite le nombre de resultats  |
| agenceId     | int?     | Non    | Filtre par agence              |
| categorieId  | int?     | Non    | Filtre par categorie           |

**Tri** : heure moyenne croissant (les plus matinaux en premier).

---

### 4. `get_ambulancier_average_hours`

**Objectif** : Moyenne d'heures d'un ambulancier specifique.

| Parametre      | Type     | Requis | Description                        |
|----------------|----------|--------|------------------------------------|
| ambulancierId  | int      | Oui    | Identifiant de l'ambulancier       |
| dateFrom       | string   | Oui    | Date debut (yyyy-MM-dd)            |
| dateTo         | string   | Oui    | Date fin (yyyy-MM-dd)              |
| groupBy        | string   | Oui    | Mode de calcul : day, week, month  |

**Retour** : total heures, moyenne, nombre d'unites retenues.

---

### 5. `get_ambulanciers_by_average_hours`

**Objectif** : Classement de tous les ambulanciers par moyenne d'heures.

| Parametre      | Type     | Requis | Description                        |
|----------------|----------|--------|------------------------------------|
| dateFrom       | string   | Oui    | Date debut (yyyy-MM-dd)            |
| dateTo         | string   | Oui    | Date fin (yyyy-MM-dd)              |
| groupBy        | string   | Oui    | Mode de calcul : day, week, month  |
| sortDirection  | string   | Non    | asc ou desc (defaut: desc)         |
| agenceId       | int?     | Non    | Filtre par agence                  |
| categorieId    | int?     | Non    | Filtre par categorie               |

**Tri** : moyenne d'heures selon sortDirection.

---

## Couche Domain

### Entites

- **`ActiviteJour`** : Represente une ligne d'activite journaliere issue de la vue SQL `vw_AmbulancierActiviteJour`. Contient les informations du salarie, de l'agence, la date, les heures de debut/fin, la duree, et les references temporelles (semaine, mois, annee).

- **`Ambulancier`** : Entite simplifiee representant un ambulancier avec ses informations d'identification.

### Value Objects

- **`Periode`** : Encapsule un intervalle de dates avec validation (dateFrom <= dateTo). Leve une `ArgumentException` si la periode est invalide.

- **`GroupBy`** : Enum definissant le mode de regroupement (`Day`, `Week`, `Month`).

- **`SortDirection`** : Enum definissant le sens du tri (`Asc`, `Desc`).

### Ports

- **`IActiviteRepository`** : Interface (port sortant) definissant le contrat d'acces aux donnees d'activite. Trois methodes : requete par periode, requete par salarie, et verification d'existence.

---

## Couche Application

### Use Cases

Chaque cas d'usage recoit le repository via injection de dependance et orchestre la logique applicative :

1. **`GetAmbulanciersByWeeklyHoursUseCase`** : Recupere les activites de la semaine, groupe par salarie, calcule les totaux, trie par heures decroissant puis nom.

2. **`GetAmbulanciersByEarliestStartUseCase`** : Identifie pour chaque ambulancier l'heure de debut la plus matinale observee au moins une fois.

3. **`GetAmbulanciersByAverageStartTimeUseCase`** : Calcule la moyenne des heures de debut pour chaque ambulancier (conversion en ticks pour le calcul).

4. **`GetAmbulancierAverageHoursUseCase`** : Calcule la moyenne d'heures d'un ambulancier specifique selon le mode groupBy (jour, semaine, mois).

5. **`GetAmbulanciersByAverageHoursUseCase`** : Classe tous les ambulanciers par moyenne d'heures sur une periode avec tri configurable.

### DTOs

- **`McpResponse<T>`** : Enveloppe generique contenant `calculationMode`, `dateFrom`, `dateTo`, `itemCount` et `items`.
- **`AmbulancierClassementDto`** : DTO pour les classements generaux.
- **`AmbulancierMoyenneDto`** : DTO pour les moyennes individuelles.
- **`AmbulancierDebutTotDto`** : DTO pour le debut le plus tot.
- **`AmbulancierDebutMoyenDto`** : DTO pour la moyenne des debuts.

---

## Couche Infrastructure

### Persistence

- **`StaffActivityDbContext`** : DbContext EF Core configure pour lire la vue SQL `vw_AmbulancierActiviteJour` (entite sans cle avec `HasNoKey()`).

- **`ActiviteJourConfiguration`** : Configuration Fluent API mappant l'entite `ActiviteJour` sur la vue.

### Repository

- **`ActiviteRepository`** : Implementation du port `IActiviteRepository`. Utilise des requetes LINQ filtrables par periode, agence, categorie. Toutes les requetes sont en `AsNoTracking()` pour la performance.

### Audit

- **`McpAuditLogger`** : Journalise chaque appel MCP avec : identite de l'appelant, outil invoque, parametres, duree, statut, nombre d'elements ou detail d'erreur.

---

## Couche McpServer

### Tools

Chaque outil MCP est une classe statique decoree avec `[McpServerToolType]` et `[McpServerTool]`. Les outils :
- Parsent les parametres d'entree
- Delegent au cas d'usage applicatif
- Serialisent la reponse en JSON
- Journalisent l'appel via `IMcpAuditLogger`
- Gerent les erreurs avec journalisation

### Security

- **`McpAuthenticationOptions`** : Configuration des clients autorises (ApiKey, role, perimetre agence/salarie).

### Program.cs

Point d'entree configurant :
- Serilog (console + fichier rotatif)
- Connection string SQL Server
- Injection de dependance (Infrastructure + Use Cases)
- Serveur MCP avec transport stdio

---

## Regles metier cles

| Regle                     | Definition MVP                                             |
|---------------------------|------------------------------------------------------------|
| Semaine                   | Lundi 00:00:00 a dimanche 23:59:59                        |
| Traversee de minuit       | Rattachee au jour de prise de poste                        |
| GroupBy day               | Moyenne par jour travaille                                 |
| GroupBy week              | Moyenne par semaine (reference ISO)                        |
| GroupBy month             | Moyenne par mois                                           |
| Tri egalite heures        | Departage par nom alphabetique                             |
| Perimetre                 | Lecture seule, ambulanciers uniquement                     |

---

## Technologies

| Composant         | Technologie                     |
|-------------------|---------------------------------|
| Runtime           | .NET 8                          |
| Base de donnees   | SQL Server                      |
| ORM               | Entity Framework Core 8         |
| Protocole MCP     | ModelContextProtocol SDK         |
| Logging           | Serilog                         |
| Tests             | xUnit + Moq + FluentAssertions  |

---

## Deploiement

1. Creer la vue SQL `vw_AmbulancierActiviteJour` en adaptant le script `sql/vw_AmbulancierActiviteJour.sql` a votre schema
2. Configurer la connection string dans `appsettings.json`
3. Configurer les clients autorises dans la section `McpAuthentication`
4. Compiler : `dotnet build`
5. Lancer : `dotnet run --project src/CaSoft.StaffActivity.McpServer`

---

## Tests

```bash
dotnet test
```

Les tests couvrent :
- Tri decroissant par heures hebdomadaires
- Departage alphabetique en cas d'egalite
- Retour vide quand aucune donnee
- Periode invalide (dateFrom > dateTo)
- Moyenne par jour, semaine
- Ambulancier introuvable
- Tri par debut le plus tot
- Limitation par top
- Contrat du repository
