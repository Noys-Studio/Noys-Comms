namespace Noys.Comms
{
    /// <summary>
    /// The lifecycle moments a CallOnRaiseFlag component can act on. More than one can be picked.
    /// The numbers are saved in scenes and prefabs, so never change them. The gaps (1 &lt;&lt; 4 to 1 &lt;&lt; 6)
    /// are former per-frame options (FixedUpdate, Update, LateUpdate) that were removed.
    /// </summary>
    [System.Flags]
    public enum RaiseFlag
    {
        Awake = 1 << 1,
        OnEnable = 1 << 2,
        Start = 1 << 3,
        OnDisable = 1 << 7,
        OnDestroy = 1 << 8,
    }
}
