# Guide de Lancement des Tests - Projet Life

## ?? Prérequis

- **.NET 9.0+** installé
- **Visual Studio 2022** (optionnel, mais recommandé)
- **dotnet CLI** disponible en ligne de commande

## ?? Lancer les Tests

### Option 1: Avec Visual Studio

1. Ouvrir la solution `Life.sln` dans Visual Studio
2. Menu: **Test** ? **Run All Tests** (Ctrl+R, A)
3. La fenêtre **Test Explorer** s'ouvrira avec tous les résultats

### Option 2: Avec dotnet CLI (Recommandé)

#### Windows (PowerShell ou CMD)
```bash
# Restaurer les dépendances
dotnet restore

# Construire la solution
dotnet build

# Lancer tous les tests
dotnet test
```

Ou utiliser le script fourni:
```bash
.\run-tests.bat
```

#### Linux / macOS
```bash
# Restaurer les dépendances
dotnet restore

# Construire la solution
dotnet build

# Lancer tous les tests
dotnet test
```

Ou utiliser le script fourni:
```bash
chmod +x run-tests.sh
./run-tests.sh
```

## ?? Lancer des Tests Spécifiques

### Lancer un seul projet de tests
```bash
# Lancer les tests d'API
dotnet test tests/Life.API.Tests/Life.API.Tests.csproj

# Lancer les tests d'Application
dotnet test tests/Life.Application.Tests/Life.Application.Tests.csproj

# Lancer les tests d'Infrastructure
dotnet test tests/Life.Infrastructure.Tests/Life.Infrastructure.Tests.csproj

# Lancer les tests d'Architecture
dotnet test tests/Life.Architecture.Tests/Life.Architecture.Tests.csproj

# Lancer les tests de Domain
dotnet test tests/Life.Domain.Tests/Life.Domain.Tests.csproj
```

### Lancer une classe de tests spécifique
```bash
dotnet test --filter "FullyQualifiedName~BiometricControllerTests"
```

### Lancer avec verbosité détaillée
```bash
dotnet test --verbosity detailed
```

### Lancer avec couverture de code
```bash
dotnet test /p:CollectCoverageMetrics=true
```

## ?? Structure des Tests

```
tests/
??? Life.API.Tests/
?   ??? Integration/
?   ?   ??? Controllers/
?   ?   ?   ??? BiometricControllerTests.cs
?   ?   ?   ??? CbtJournalControllerTests.cs
?   ?   ??? ProgramTests.cs
?   ??? Unit/
?       ??? Controllers/
?
??? Life.Application.Tests/
?   ??? Unit/
?       ??? Services/
?       ?   ??? BiometricServiceTests.cs
?       ?   ??? CbtJournalServiceTests.cs
?       ??? Application/
?       ?   ??? Class1Tests.cs
?       ??? Validators/
?           ??? CreateCbtJournalEntryDtoValidatorTests.cs
?
??? Life.Infrastructure.Tests/
?   ??? Integration/
?   ?   ??? Repositories/
?   ?       ??? BiometricRepositoryTests.cs
?   ?       ??? BiometricRepositoryIntegrationTests.cs
?   ?       ??? CbtJournalEntryRepositoryTests.cs
?   ?       ??? DeepWorkSessionRepositoryTests.cs
?   ?       ??? SleepArchitectureRepositoryTests.cs
?   ??? Unit/
?       ??? Repositories/
?       ??? Data/
?       ?   ??? LifeDbContextTests.cs
?       ??? Infrastructure/
?           ??? Class1Tests.cs
?
??? Life.Architecture.Tests/
?   ??? ArchitectureTests.cs
?
??? Life.Domain.Tests/
    ??? Unit/
        ??? Common/
        ??? Physiology/
        ??? Professional/
        ??? Psychology/
        ??? Interfaces/
```

## ? Bonnes Pratiques

1. **Lancer les tests avant chaque commit**
   ```bash
   dotnet test
   ```

2. **Vérifier la compilation**
   ```bash
   dotnet build
   ```

3. **Utiliser Visual Studio Test Explorer** pour:
   - Déboguer les tests (F5)
   - Voir la couverture de code
   - Filtrer par catégorie

4. **Nommer les tests clairement**
   - Format: `MethodName_Condition_ExpectedResult`
   - Exemple: `CreateEntry_WithValidData_ReturnsCreated`

## ?? Dépannage

### Erreur: "dotnet: command not found"
- **Solution**: Installer .NET SDK depuis https://dotnet.microsoft.com/download

### Erreur: "Project file not found"
- **Solution**: S'assurer que vous êtes à la racine du projet avec `Life.sln`

### Tests qui échouent
1. Vérifier les logs de build
2. Nettoyer et rebâtir:
   ```bash
   dotnet clean
   dotnet build
   dotnet test
   ```

3. Vérifier les dépendances:
   ```bash
   dotnet restore
   ```

## ?? Notes

- Tous les tests utilisent **xUnit** comme framework
- Les assertions utilisent **FluentAssertions**
- Les mocks utilisent **Moq**
- Les tests d'architecture utilisent **NetArchTest.Rules**

---

**Besoin d'aide?** Consultez le fichier `TESTING_GUIDE.md` pour plus de détails sur la stratégie de test du projet.
