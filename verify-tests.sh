#!/usr/bin/env bash
# Script de vérification de la structure des tests

echo "=========================================="
echo "VÉRIFICATION DE LA MIGRATION DES TESTS"
echo "=========================================="
echo ""

# Vérifier les dossiers de tests
echo "?? Vérification des dossiers de tests..."
echo ""

declare -a test_dirs=(
    "tests/Life.API.Tests"
    "tests/Life.Application.Tests"
    "tests/Life.Infrastructure.Tests"
    "tests/Life.Architecture.Tests"
)

for dir in "${test_dirs[@]}"; do
    if [ -d "$dir" ]; then
        echo "? $dir existe"
    else
        echo "? $dir n'existe pas"
    fi
done

echo ""
echo "?? Vérification des fichiers .csproj..."
echo ""

declare -a csproj_files=(
    "tests/Life.API.Tests/Life.API.Tests.csproj"
    "tests/Life.Application.Tests/Life.Application.Tests.csproj"
    "tests/Life.Infrastructure.Tests/Life.Infrastructure.Tests.csproj"
    "tests/Life.Architecture.Tests/Life.Architecture.Tests.csproj"
)

for file in "${csproj_files[@]}"; do
    if [ -f "$file" ]; then
        echo "? $file existe"
    else
        echo "? $file n'existe pas"
    fi
done

echo ""
echo "???  Vérification qu'il n'y a plus de Tests dans src/..."
echo ""

if find src -name "*Tests.cs" -o -name "*Tests.csproj" 2>/dev/null | grep -q .; then
    echo "? Encore des fichiers de test dans src/"
    find src -name "*Tests*" 2>/dev/null
else
    echo "? Aucun fichier de test trouvé dans src/"
fi

echo ""
echo "?? Nombre de fichiers de test..."
echo ""

test_files=$(find tests -name "*Tests.cs" -type f 2>/dev/null | wc -l)
echo "? $test_files fichiers de test trouvés"

echo ""
echo "=========================================="
echo "? VÉRIFICATION TERMINÉE"
echo "=========================================="
echo ""
echo "Pour lancer les tests:"
echo "  dotnet test"
echo ""
