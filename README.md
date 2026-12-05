# jellyfin-plugin-studios

Jellyfin extension to add a section with a card for all big company like Disney, Universal, Paramount, ...

Extension Jellyfin **12.x** (serveur .NET 10, `targetAbi 12.0.0.0`) qui ajoute une section « Studios » sur la page d'accueil, avec une carte par grand studio/diffuseur (Disney, Netflix, Universal, Paramount, Warner Bros, Sony Pictures, ...).

## Fonctionnement

- **Section d'accueil** : une carte par studio configuré, affichée dans la page d'accueil du client web. Le script est injecté dans `index.html` au démarrage du serveur : via le plugin **File Transformation** de IAmParadox27 s'il est installé (transformation non destructive, appliquée à la volée), sinon par modification directe et idempotente du fichier `index.html`. Aucun des deux plugins n'est requis : l'extension fonctionne seule, et ne entre pas en conflit avec **Home Screen Sections** ou **File Transformation** lorsqu'ils sont présents.
- **Lien studio ↔ médias** : les médiathèques sont analysées (films et séries) et chaque média est relié à un studio en comparant ses métadonnées `Studios` aux patterns configurés. Un pattern peut contenir plusieurs variations d'un nom de studio séparées par `;` (ex. `Disney;Walt Disney Pictures`). La comparaison est insensible à la casse, aux espaces et à la ponctuation (`+` conservé, donc `Disney+` ≠ `Disney`).
- **Page studio** : un clic sur une carte ouvre une page dédiée (`/Studios/page/{id}`) avec les films et les séries du studio **séparés en deux sections**.
- **Paramètres** : page de configuration dans le dashboard (basée sur le template officiel Jellyfin, `IHasWebPages` + `configPage.html`) avec une sélection de studios **pré-remplie par défaut**, qu'il est possible d'ajouter, modifier ou retirer. Sauvegarde via l'API de configuration standard de Jellyfin.

## API

| Route | Description |
| --- | --- |
| `GET /Studios` | Liste des studios configurés avec compteurs de films/séries |
| `GET /Studios/{id}` | Films et séries du studio, séparés (`movies` / `series`) |
| `GET /Studios/page/{id}` | Page web de détail d'un studio |
| `GET /Studios/web/studios.js` | Script injecté dans le client web |

## Développement

```bash
dotnet build Jellyfin.Plugin.Studios.slnx
dotnet test Jellyfin.Plugin.Studios.slnx
```

Les tests unitaires (xUnit) couvrent la normalisation et le matching des noms de studios (séparateur `;`, insensibilité à la casse, `Disney+` vs `Disney`), la configuration par défaut, la séparation films/séries et l'injection idempotente du script dans `index.html`.

## Licence

GPL-3.0 — voir [LICENSE](LICENSE).
