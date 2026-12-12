# SmartWaves

## Simulation dans l'editeur

Ouvrir **Tools > CCLB Studio > SmartWaves > Wave Simulator**, puis choisir un
`WaveConfig`, une graine et un picker. Le menu contextuel d'un asset propose
egalement **CCLB Studio > SmartWaves > Simulate Waves**. La fenetre suit la
selection des assets `WaveConfig`.

**Simulate All Waves** utilise le vrai `WaveBuilder` pour les vagues 1 a
`WaveCount`, sans instancier d'ennemis. Le graphique compare le budget au cout
genere ; les lignes depliables affichent les profils, quantites, couts, reliquats
et conflits. Une vague vide est signalee. Relancer apres toute modification des
assets : les resultats sont un instantane, pas une previsualisation en continu.

La simulation clone la configuration et cree un `RngService` temporaire avec
une graine fixe. Elle ne modifie pas les services du jeu ni `UnityEngine.Random`.
La meme configuration, la meme graine et le meme picker produisent les memes
resultats si les regles sont deterministes et sans effet de bord. Les profils
references restent partages : les regles ne doivent modifier aucun asset.

## Generation

- Initialiser le `RngService` avant de le passer a `new WaveBuilder(service)`.
  Chaque builder commence a la vague 1 ; `CurrentWaveIndex` avance seulement
  apres une generation reussie. Une nouvelle instance recommence la sequence.
  Garder la meme configuration pour toute la sequence.
- Les indices valides sont **1 a WaveCount inclus**. Le budget conserve son
  interpolation `waveIndex / WaveCount` : la premiere vague n'evalue donc pas
  X = 0 et la derniere evalue X = 1. Pour une seule vague, X = 1.
- `First Wave` et `Last Wave` sont inclusifs ; `Last Wave = 0` signifie sans
  limite superieure. Avec une derniere vague finie, le poids evolue de X = 0
  a X = 1 sur la plage. Sans derniere vague, il reste evalue a X = 0.
  Les courbes non normalisees sont remappees sans modifier l'asset a la lecture.
- Les poids sont relatifs entre candidats disponibles, abordables et autorises.
  Un poids negatif ou nul exclut un candidat des tirages, pas des obligations.
  Un cout doit etre strictement positif ; les poids et budgets evalues doivent
  etre finis et le budget non negatif.
- Les obligations passent en premier et sont agregees par profil. Elles sont
  prioritaires sur le budget et les regles : chaque conflit emet un
  `Debug.LogError` et figure dans `ComputedWave.Errors`, sans supprimer l'ennemi
  obligatoire. Les tirages suivants respectent toutes les regles.
- `IWaveRule.IsEnemyAllowed` est appele **avant** chaque ajout, avec la vague en
  cours. Les regles doivent etre pures. `LimitedEnemy` limite uniquement son
  profil cible ; `maxCount = 0` interdit ses selections aleatoires.
- Le generateur s'arrete quand aucun candidat n'est abordable/autorise ou que
  le budget est epuise. Un reliquat ou une vague vide est possible.
  La generation ne gere ni positions, ni cadence, ni fin de combat.

## Validation

`Tests~` est ignore par Unity. Le script compile les sources runtime et editeur
avec leurs assemblies dans un projet Unity temporaire, puis execute les cas
de budget, obligations, regles, disponibilite, distribution et isolation :

```powershell
& '.\Assets\CCLBStudio\SmartWaves\Tests~\Validate.ps1' `
    -UnityEditorPath 'C:\Program Files\Unity\Hub\Editor\6000.6.4f1\Editor\Unity.exe'
```

Le projet de jeu n'est pas ouvert ni modifie par cette validation.
