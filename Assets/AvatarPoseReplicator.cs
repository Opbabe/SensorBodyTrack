using UnityEngine;

public class AvatarPoseReplicator : MonoBehaviour
{
    public Transform sourceRoot; // Drag your main avatar's root here in Inspector
    public Transform targetRoot; // Drag your duplicate's root here in Inspector

    // This assumes both avatars have same hierarchy and bone names.
    void LateUpdate()
    {
        if (sourceRoot == null || targetRoot == null) return;

        CopyTransforms(sourceRoot, targetRoot);
    }

    void CopyTransforms(Transform source, Transform target)
    {
        target.position = source.position;
        target.rotation = source.rotation;

        for (int i = 0; i < source.childCount; i++)
        {
            if (i < target.childCount)
                CopyTransforms(source.GetChild(i), target.GetChild(i));
        }
    }
}

