# DroneFactory

Application console C# simulant le système de gestion d'une usine d'assemblage de drones.

## Lancer le projet

```bash
dotnet run
```

Le programme tourne en boucle et attend des commandes saisies au clavier.

## Commandes disponibles

| Commande | Description |
|---|---|
| `STOCKS` | Affiche l'inventaire complet (pièces et drones assemblés) |
| `NEEDED_STOCKS A Drone1, B Drone2` | Affiche les pièces nécessaires pour produire la commande |
| `INSTRUCTIONS A Drone1, B Drone2` | Génère la liste d'instructions d'assemblage |
| `VERIFY A Drone1, B Drone2` | Vérifie si la commande est réalisable avec le stock actuel |
| `PRODUCE A Drone1, B Drone2` | Produit la commande et met à jour le stock |

## Drones disponibles

- `DXF-1`
- `RDL-1`
- `WDS-1`
- `DYM-1`

## Exemple

```
INSTRUCTIONS 1 DXF-1

PRODUCING DXF-1
GET_OUT_STOCK 1 Hull_HF1
GET_OUT_STOCK 1 Core_C3D1
GET_OUT_STOCK 1 Generator_GF1
GET_OUT_STOCK 1 Move_MF1
GET_OUT_STOCK 1 Processor_P3D1
INSTALL System_S3D1 Core_C3D1
ASSEMBLE TMP1 Hull_HF1 Generator_GF1
ASSEMBLE TMP2 TMP1 Move_MF1
ASSEMBLE TMP2 Core_C3D1{System_S3D1}
ASSEMBLE [TMP2, Core_C3D1{System_S3D1}] Processor_P3D1
FINISHED DXF-1
```

## Historique

### Phase 1 — Implémentation naïve `(tag: phase-1)`

Première version fonctionnelle du projet sans design patterns.  
L'objectif était de répondre à toutes les contraintes du sujet le plus directement possible, en se concentrant sur le comportement attendu plutôt que sur l'architecture.

Le code est organisé en 4 fichiers :
- `DroneData.cs` — catalogue statique des drones et des pièces disponibles
- `Inventory.cs` — gestion du stock en mémoire
- `OrderParser.cs` — parsing des commandes utilisateur
- `Program.cs` — boucle principale et traitement des instructions
