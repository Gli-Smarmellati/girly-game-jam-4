using UnityEngine;

namespace Runtime.AI
{
    public interface ITarget
    {
        public Vector3 Position { get; }

        public Transform Transform { get; }

        // public bool IsValid() => Transform;
    }

    public static class ITargetUtil
    {
        public static bool IsValid(this ITarget target) => target?.Transform;
    }
}