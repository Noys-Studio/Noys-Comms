using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>
    /// A RuntimeSet of Transforms, for the Add/Remove component tests. The component test types live in this
    /// non-editor assembly because Unity only adds components from assemblies that aren't editor-only.
    /// </summary>
    public class TestTransformSet : RuntimeSet<Transform> {}
}
