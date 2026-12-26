# Ghost Seal

**[Play it in your browser](https://play.unity.com/en/games/05005f3b-1827-4905-ba9c-f6ecd895f5b5/ghost-seal)** (Microsoft Edge is recommended)

Ghost Seal is a 3D horror game made in Unity. You are trapped in a cursed place with five ghosts, and the only way out is to activate every sealing stone on the map. One touch from a ghost ends the game.

## How to play

Move with the arrow keys and walk up to a sealing stone to activate it. The stone lights up and gives off particles, so you can tell which ones are done. Activate all of them to win. If a ghost catches you, the game ends and you can restart with a button.

## Fixing the browser version

The ghosts chased the player in the Unity editor but stood still in the WebGL build. There were two separate problems.

The browser console showed that the ghosts were being created before the NavMesh had loaded. `EnemyController` now keeps retrying until each ghost is connected.

```csharp
for (int i = 0; i < 20 && !agent.isOnNavMesh; i++)
{
    agent.enabled = false;
    yield return new WaitForSecondsRealtime(0.25f);
    agent.enabled = true;
}
```

They still didn't move. Logging each ghost's state every two seconds showed a valid path and a speed of 8, but the distance to the player never changed. Their positions were being reset between frames. The script now applies the NavMesh position itself in `LateUpdate`, after everything else has run.

```csharp
private void LateUpdate()
{
    if (!agent.updatePosition && agent.isActiveAndEnabled && agent.isOnNavMesh)
    {
        transform.position = agent.nextPosition;
    }
}
```

## Scripts

The C# code is in the Scripts folder. `PlayerController` handles movement, `EnemyController` runs the ghosts, `ItemController` activates the sealing stones, and `GameController` keeps track of progress, winning and losing.

## Built with

Unity 2022.3.45f1, C#, Universal Render Pipeline and Unity AI Navigation.

## Credits

The player movement and on-screen GUI started from Harrison Ferrone's book and were adapted for this game.

The ghost, map objects and materials are from the Unity Asset Store, including Fantasy Monster (wizard), ADG_Textures and L_FG_Assets_Pack_Lite. The sealing stones and the background sound are from Magical Rock by OldTree Studio (www.OldTree.Studio). None of these files are included in this repository.
