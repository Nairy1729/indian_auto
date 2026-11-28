using UnityEngine;

namespace AutoSim.Core.Navigation
{
    /// <summary>UI/minimap (M9) binds to whatever currently exposes a world navigation target.</summary>
    public interface INavigationArrowTarget
    {
        bool HasTarget { get; }
        Vector3 WorldPosition { get; }
        string Label { get; }
    }
}
