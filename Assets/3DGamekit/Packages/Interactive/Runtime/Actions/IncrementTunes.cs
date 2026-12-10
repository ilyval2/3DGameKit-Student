using Gamekit3D.GameCommands;
using UnityEngine;

public class IncrementTunes : GameCommandHandler
{
    [SerializeField] soundtrack masterTunes;

    public override void PerformInteraction()
    {
        masterTunes.increment();
    }
}
