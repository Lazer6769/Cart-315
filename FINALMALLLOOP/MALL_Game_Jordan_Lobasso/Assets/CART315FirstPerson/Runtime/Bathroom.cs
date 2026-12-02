using System;
using UnityEngine;

namespace Cart315.FirstPerson
{
    public static class Bathroom
    {
        public static bool TryGetWorldBounds(
            Transform mallRoot,
            out Bounds bounds,
            out MeshCollider[] meshColliders)
        {
            Transform bathroom = FindChild(mallRoot, "bathroom");
            if (bathroom == null)
            {
                bounds = default;
                meshColliders = Array.Empty<MeshCollider>();
                return false;
            }

            meshColliders = bathroom.GetComponentsInChildren<MeshCollider>(true);
            Renderer[] renderers = bathroom.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                bounds = default;
                return false;
            }

            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
                bounds.Encapsulate(renderers[i].bounds);

            return bounds.size.x > 0f && bounds.size.z > 0f;
        }

        private static Transform FindChild(Transform parent, string childName)
        {
            if (parent == null)
                return null;

            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (string.Equals(child.name, childName, StringComparison.OrdinalIgnoreCase))
                    return child;

                Transform match = FindChild(child, childName);
                if (match != null)
                    return match;
            }

            return null;
        }
    }
}
