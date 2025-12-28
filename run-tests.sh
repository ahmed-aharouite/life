#!/bin/bash
# Script de test pour le projet Life

echo "=========================================="
echo "LANCEMENT DES TESTS - Projet Life"
echo "=========================================="
echo ""

# Restaurer les dépendances
echo "1??  Restauration des dépendances..."
dotnet restore
echo ""

# Construire la solution
echo "2??  Construction de la solution..."
dotnet build --configuration Debug
if [ $? -ne 0 ]; then
    echo "? La construction a échoué"
    exit 1
fi
echo ""

# Lancer tous les tests
echo "3??  Lancement de tous les tests..."
dotnet test --configuration Debug --no-build --verbosity normal

echo ""
echo "=========================================="
echo "Tests terminés ?"
echo "=========================================="
