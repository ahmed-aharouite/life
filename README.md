# 🧬 Life - Plateforme Complète de Suivi Personnel et d'Optimisation du Bien-Être

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://opensource.org/licenses/MIT)
[![React](https://img.shields.io/badge/React-18.x-61DAFB?logo=react)](https://reactjs.org/)
[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![Docker](https://img.shields.io/badge/Docker-20.10+-2496ED?logo=docker)](https://www.docker.com/)
[![TypeScript](https://img.shields.io/badge/TypeScript-4.9+-3178C6?logo=typescript)](https://www.typescriptlang.org/)

Une solution tout-en-un pour suivre, analyser et optimiser votre bien-être physique et émotionnel grâce à des données précises et des analyses avancées.

## 🌟 Fonctionnalités Principales

### 📊 Tableau de Bord Personnalisé
- Vue d'ensemble de vos métriques clés
- Widgets personnalisables
- Tendances et analyses sur différentes périodes

### 😴 Analyse du Sommeil Approfondie
- Suivi des cycles de sommeil (léger, profond, REM)
- Analyse de la qualité du sommeil
- Recommandations personnalisées

### 🧠 Suivi Émotionnel Avancé
- Radar des émotions en temps réel
- Journal d'humeur
- Corrélations entre humeur et habitudes

### 🤖 Mentor IA Personnel
- Conseils basés sur vos données
- Objectifs personnalisés
- Rappels et notifications intelligents

### 🔒 Sécurité des Données
- Authentification sécurisée
- Chiffrement des données sensibles
- Contrôle d'accès granulaire

## 🛠️ Architecture Technique

### Frontend
- **Framework**: React 18 avec TypeScript
- **Build Tool**: Vite
- **UI/UX**: 
  - Tailwind CSS
  - Headless UI
  - Framer Motion pour les animations
- **Visualisation des Données**:
  - Recharts
  - D3.js (pour les visualisations avancées)
- **Gestion d'État**:
  - Zustand
  - React Query pour la gestion des données

### Backend
- **Framework**: .NET 9 Web API
- **Base de Données**: 
  - PostgreSQL 16
  - Entity Framework Core 9
- **Authentification**:
  - JWT
  - Refresh Tokens
- **Sécurité**:
  - Politiques CORS
  - Protection CSRF
  - Taux de limitation

### Infrastructure
- **Conteneurisation**: Docker & Docker Compose
- **Web Server**: Nginx
- **CI/CD**: GitHub Actions
- **Monitoring**: 
  - Health Checks
  - Logging structuré

## 🚀 Démarrage Rapide

### Prérequis
- Docker 20.10+
- Docker Compose 2.0+
- Node.js 18+ (pour le développement frontend)
- .NET 9 SDK (pour le développement backend)

### Installation avec Docker (Recommandé)

```bash
# 1. Cloner le dépôt
git clone [https://github.com/ahmed-aharouite/life.git](https://github.com/ahmed-aharouite/life.git)
cd life

# 2. Copier et configurer les variables d'environnement
cp .env.example .env
# Éditer le fichier .env selon vos besoins

# 3. Démarrer les services
docker compose up --build
