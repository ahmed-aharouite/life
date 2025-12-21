# Guide de Test - Life V1 Expert System

## 1. Sanity Check

Vérifiez que tous les services sont accessibles :

- **Frontend** (React) : http://localhost:3000
- **API** (Swagger) : http://localhost:5000/swagger
- **Health Check** : http://localhost:5000/health
- **Base de données** : PostgreSQL sur localhost:5432

## 2. Données de Seed

Le système contient des données de démonstration :

### Données de Sommeil
- 3 jours de données de sommeil (17-19 Décembre 2025)
- Chaque enregistrement contient :
  - Sommeil profond : 1h30 à 2h
  - Sommeil paradoxal : 1h15 à 1h45
  - Sommeil léger : ~4h30
  - Temps d'éveil : 20-30 minutes

### Données Émotionnelles
- 3 points de données émotionnelles
- Mesures de valence (-1 à 1) et d'éveil (0 à 1)
- Visualisées dans le graphique radar

## 3. Vérification de la Sécurité

Pour vérifier que le chiffrement fonctionne correctement :

```sql
-- Connectez-vous à la base de données
psql -U postgres -d LifeDb

-- Vérifiez les entrées du journal
SELECT "Id", "Trigger", "AutomaticThought" FROM "CbtJournalEntries" LIMIT 1;
```

**Résultat attendu** :
- Les champs sensibles comme `AutomaticThought` doivent être chiffrés (chaîne de caractères illisible)
- Les champs non sensibles comme `Trigger` doivent être en clair

## 4. Scénario de Démo

### Test du Tableau de Bord
1. Ouvrez http://localhost:3000
2. Vérifiez que le graphique de sommeil affiche 3 jours de données
3. Vérifiez que le radar émotionnel montre des points dans le quadrant supérieur droit

### Test du Chat Mentor
1. Cliquez sur la liste déroulante en haut à droite du chat
2. Sélectionnez "Stoic Mentor"
3. Envoyez le message : "Je me sens dépassé par mon travail"
4. Attendez la réponse du mentor stoïcien

### Test d'ajout de données
1. Utilisez l'API Swagger (http://localhost:5000/swagger) pour :
   - Ajouter une nouvelle entrée de sommeil (POST `/api/sync/sleep`)
   - Ajouter une entrée de journal (POST `/api/sync/journal`)

### Vérification des logs
1. Consultez les logs de l'API dans `./logs/` pour voir les opérations effectuées

## Dépannage

Si vous rencontrez des problèmes :
1. Vérifiez que tous les conteneurs sont en cours d'exécution : `docker ps`
2. Consultez les logs : `docker compose logs`
3. Vérifiez la connexion à la base de données : `docker exec -it life-db-1 psql -U postgres -d LifeDb -c "SELECT 1"`

## Données de Test

### Ajout via l'API

**Nouvelle entrée de sommeil** :
```http
POST http://localhost:5000/api/sync/sleep
Content-Type: application/json

{
  "bedTime": "2025-12-20T22:00:00Z",
  "wakeTime": "2025-12-21T06:30:00Z",
  "deepSleepDuration": "01:50:00",
  "remSleepDuration": "01:40:00",
  "lightSleepDuration": "04:20:00",
  "awakeDuration": "00:20:00",
  "hrv": 75,
  "restingHeartRate": 55
}
```

**Nouvelle entrée de journal** :
```http
POST http://localhost:5000/api/sync/journal
Content-Type: application/json

{
  "trigger": "Présentation au travail",
  "automaticThought": "Je vais échouer et tout le monde va me juger",
  "distortion": "Catastrophisation",
  "rationalResponse": "Je me suis bien préparé et je peux gérer cette situation",
  "moodBeforeValence": -0.7,
  "moodBeforeArousal": 0.8,
  "moodAfterValence": 0.3,
  "moodAfterArousal": 0.5
}
```
---

Ce guide couvre les principaux points de test pour vérifier que l'application fonctionne comme prévu. N'hésitez pas à explorer davantage les fonctionnalités !
