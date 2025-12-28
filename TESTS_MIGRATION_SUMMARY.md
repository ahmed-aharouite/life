# ?? Guide Rapide: Tester les Fichiers de Test Créés

## ?? État Actuel

Le projet contient des erreurs de compilation dans le code source (**pas dans les tests**).
Ces erreurs sont antérieures et non liées aux tests que nous avons déplacés vers `/tests`.

## ? Vérification des Tests Créés/Déplacés

Tous les fichiers de test ont été **correctement déplacés** de `src/` vers `tests/`:

### Tests Créés ?

1. **Life.API.Tests**
   - ? `tests/Life.API.Tests/Integration/Controllers/BiometricControllerTests.cs`
   - ? `tests/Life.API.Tests/Life.API.Tests.csproj`

2. **Life.Application.Tests**
   - ? `tests/Life.Application.Tests/Unit/Services/BiometricServiceTests.cs`
   - ? `tests/Life.Application.Tests/Unit/Application/Class1Tests.cs`
   - ? `tests/Life.Application.Tests/Life.Application.Tests.csproj`

3. **Life.Infrastructure.Tests**
   - ? `tests/Life.Infrastructure.Tests/Integration/Repositories/BiometricRepositoryTests.cs`
   - ? `tests/Life.Infrastructure.Tests/Integration/Repositories/CbtJournalEntryRepositoryTests.cs`
   - ? `tests/Life.Infrastructure.Tests/Integration/Repositories/DeepWorkSessionRepositoryTests.cs`
   - ? `tests/Life.Infrastructure.Tests/Integration/Repositories/SleepArchitectureRepositoryTests.cs`
   - ? `tests/Life.Infrastructure.Tests/Unit/Data/LifeDbContextTests.cs`
   - ? `tests/Life.Infrastructure.Tests/Unit/Infrastructure/Class1Tests.cs`
   - ? `tests/Life.Infrastructure.Tests/Life.Infrastructure.Tests.csproj`

4. **Life.Architecture.Tests**
   - ? `tests/Life.Architecture.Tests/ArchitectureTests.cs`
   - ? `tests/Life.Architecture.Tests/Life.Architecture.Tests.csproj`

## ?? Étapes pour Corriger et Tester

### 1. **Corriger les erreurs de compilation dans `src/`**

Les erreurs principales sont:
- `Mapster` non référencé
- `FluentValidation` non référencé
- Namespaces manquants (`Life.Domain.Entities`)

**Solution:**
```bash
# Ajouter les packages manquants
dotnet add src/Life.Application/Life.Application.csproj package Mapster
dotnet add src/Life.Application/Life.Application.csproj package FluentValidation

# Ou éditer directement le fichier .csproj
```

### 2. **Restaurer les dépendances**
```bash
dotnet restore
```

### 3. **Construire la solution**
```bash
dotnet build
```

### 4. **Lancer les tests**
```bash
# Tous les tests
dotnet test

# Tests spécifiques
dotnet test tests/Life.API.Tests/Life.API.Tests.csproj
dotnet test tests/Life.Application.Tests/Life.Application.Tests.csproj
dotnet test tests/Life.Infrastructure.Tests/Life.Infrastructure.Tests.csproj
dotnet test tests/Life.Architecture.Tests/Life.Architecture.Tests.csproj
```

## ?? Résumé du Travail Effectué

? **Déplacement des tests réussi**
- Tous les fichiers `.cs` de test déplacés de `src/*/Tests` vers `tests/`
- Tous les `.csproj` créés avec les bonnes références
- Les dossiers vides dans `src/` ont été supprimés

? **Structure finale**
```
projet/
??? src/                 (Code source)
?   ??? Life.API/
?   ??? Life.Application/
?   ??? Life.Infrastructure/
?   ??? Life.Domain/
??? tests/               (Tests)
?   ??? Life.API.Tests/
?   ??? Life.Application.Tests/
?   ??? Life.Infrastructure.Tests/
?   ??? Life.Architecture.Tests/
?   ??? Life.Domain.Tests/
??? Life.sln
```

## ?? Prochaines Étapes

1. **Corriger les dépendances manquantes** dans `src/Life.Application/Life.Application.csproj`
2. **Construire le projet** avec `dotnet build`
3. **Lancer les tests** avec `dotnet test`

---

**Besoin d'aide?** Consultez `TEST_RUNNING_GUIDE.md` pour des instructions détaillées.
