# Oniric Streams

Prototype de jeu Unity servant de base au projet **Oniric Streams**.

Le dépôt met en place une architecture C# modulaire, des données/configurations via ScriptableObjects, un système de mouvement et les premières briques d'interface et de gameplay.

> **Statut :** fondation/prototype en développement, pas une build finale du jeu.

## Stack

- Unity **6000.3.8f1**
- C#
- Assembly Definitions (`.asmdef`)
- ScriptableObjects pour la configuration

## Structure générale

```text
Assets/
├── Scripts/
│   ├── Core/   # systèmes et logique centrale
│   ├── Data/   # modèles/configurations
│   └── UI/     # interface
└── Scenes/     # scènes du projet
```

Le dépôt contient notamment un système de mouvement et des configurations partagées destinées à faire évoluer le prototype sans concentrer toute la logique dans une seule scène.

## Installation

1. Installez Unity Hub.
2. Installez Unity `6000.3.8f1`.
3. Clonez le dépôt :

```bash
git clone https://github.com/LeoPonchon/Oniric-Streams.git
```

4. Ajoutez le dossier dans Unity Hub.
5. Ouvrez le projet et laissez Unity restaurer les packages.
6. Ouvrez la scène d'exemple/projet puis lancez le mode Play.

## Projet associé

Le site de présentation et de distribution est versionné séparément dans le dépôt `oniric-streams-website`.
