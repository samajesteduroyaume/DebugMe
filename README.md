# 🐞 DebugMe - Plateforme de Débogage Assistée par IA

DebugMe est une plateforme moderne de suivi de bugs et d'analyse de code, conçue pour aider les développeurs à identifier et résoudre les problèmes plus rapidement grâce à l'intelligence artificielle.

![DebugMe Dashboard](https://via.placeholder.com/800x400?text=DebugMe+Dashboard+Preview)

## 🚀 Fonctionnalités Clés

-   **🤖 Analyse de Code IA** : Explications instantanées et suggestions d'amélioration générées par **Mistral AI** (via `mistral-small-latest`).
-   **🔍 Analyse Statique** : Détection d'erreurs de compilation et calcul de métriques (complexité, lignes de code) via Roslyn.
-   **📝 Éditeur de Code Avancé** : Intégration de Monaco Editor (VS Code) pour une expérience de développement fluide.
-   **🗄️ Gestion des Bugs** : Création, suivi et mise à jour des rapports de bugs avec statuts et sévérités.
-   **🔎 Recherche Full-Text** : Moteur de recherche puissant basé sur Elasticsearch pour retrouver rapidement des tickets.
-   **⚡ Performance** : Cache Redis pour des résultats d'analyse instantanés et base de données PostgreSQL optimisée.
-   **🔒 Sécurité** : Authentification JWT et gestion des utilisateurs avec ASP.NET Core Identity.

## 🛠️ Stack Technique

### Backend (.NET 8)
-   **Architecture** : Clean Architecture (API, Core, Infrastructure, Shared)
-   **ORM** : Entity Framework Core avec PostgreSQL
-   **Analyse** : Microsoft.CodeAnalysis (Roslyn)
-   **IA** : Mistral AI API (via OpenAI SDK compatibility)
-   **Cache** : Redis (StackExchange.Redis)
-   **Recherche** : Elasticsearch (Elastic.Clients.Elasticsearch)

### Frontend (React)
-   **Framework** : React 18 + TypeScript + Vite
-   **UI** : Tailwind CSS + Lucide React
-   **Éditeur** : @monaco-editor/react
-   **État** : Axios pour les requêtes API

### Infrastructure
-   **Conteneurisation** : Docker & Docker Compose
-   **CI/CD** : GitHub Actions

## 📋 Prérequis

-   [Docker Desktop](https://www.docker.com/products/docker-desktop)
-   [Node.js 18+](https://nodejs.org/) (pour le développement frontend local)
-   [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (pour le développement backend local)
-   Clé API Mistral AI (pour les fonctionnalités IA)

## 🚀 Installation et Démarrage

### Méthode Rapide (Docker Compose)

C'est la méthode recommandée pour lancer toute la stack (Base de données, Redis, Elasticsearch, API).

1.  **Cloner le dépôt**
    ```bash
    git clone https://github.com/votre-repo/DebugMe.git
    cd DebugMe
    ```

2.  **Configurer les variables d'environnement**
    Modifiez `src/DebugMe.API/appsettings.json` pour ajouter votre clé Mistral :
    ```json
    "Mistral": {
      "ApiKey": "votre-clé-api-ici",
      "Model": "mistral-small-latest"
    }
    ```

3.  **Lancer l'application**
    ```bash
    docker-compose up --build
    ```

4.  **Accéder à l'application**
    -   Frontend : `http://localhost:5173` (si lancé via npm) ou port configuré
    -   API Swagger : `http://localhost:8080/swagger`

### Développement Local

#### Backend
```bash
cd src/DebugMe.API
dotnet restore
dotnet run
```
L'API sera accessible sur `http://localhost:5000` (ou port configuré).

#### Frontend
```bash
cd client
npm install
npm run dev
```
Le frontend sera accessible sur `http://localhost:5173`.

## 🏗️ Architecture du Projet

Le projet suit les principes de la **Clean Architecture** pour assurer la maintenabilité et la testabilité.

```
src/
├── DebugMe.API/           # Couche de Présentation (Contrôleurs, Config)
├── DebugMe.Core/          # Couche Domaine (Entités, Interfaces, Logique Métier)
├── DebugMe.Infrastructure/# Couche Infrastructure (EF Core, Services Externes, Repositories)
└── DebugMe.Shared/        # DTOs et Enums partagés
```

### Services Clés
-   **RoslynAnalysisService** : Analyse syntaxique du code C#.
-   **OpenAiAnalysisService** : Intégration avec l'API OpenAI.
-   **CachedCodeAnalysisService** : Décorateur pour la mise en cache Redis.
-   **ElasticsearchService** : Indexation et recherche de bugs.

## 🧪 Tests

Le projet inclut des tests unitaires pour valider la logique métier.

```bash
dotnet test
```

## 🤝 Contribution

Les contributions sont les bienvenues ! Veuillez suivre ces étapes :
1.  Forker le projet
2.  Créer une branche (`git checkout -b feature/AmazingFeature`)
3.  Commit vos changements (`git commit -m 'Add some AmazingFeature'`)
4.  Push sur la branche (`git push origin feature/AmazingFeature`)
5.  Ouvrir une Pull Request

## 📄 Licence

Distribué sous la licence MIT. Voir `LICENSE` pour plus d'informations.
# DebugMe
