@echo off
REM Script de test pour le projet Life (Windows)

echo.
echo ==========================================
echo LANCEMENT DES TESTS - Projet Life
echo ==========================================
echo.

REM Restaurer les dépendances
echo 1. Restauration des dépendances...
call dotnet restore
echo.

REM Construire la solution
echo 2. Construction de la solution...
call dotnet build --configuration Debug
if %ERRORLEVEL% neq 0 (
    echo La construction a echoue
    exit /b 1
)
echo.

REM Lancer tous les tests
echo 3. Lancement de tous les tests...
call dotnet test --configuration Debug --no-build --verbosity normal

echo.
echo ==========================================
echo Tests termines
echo ==========================================
pause
