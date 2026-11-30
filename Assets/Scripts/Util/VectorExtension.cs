using UnityEngine;
using UnityEngine.Animations;

public enum Axis
{
    X, Y, Z,
}

public static class VectorExtension
{
    public static Vector3 WithAxis(this Vector3 vector, Axis axis, float value) //allows editing specific axis of a vector
    {
        return new Vector3(
            x:axis == Axis.X ? value : vector.x,
            y:axis == Axis.Y ? value : vector.y,
            z:axis == Axis.Z ? value : vector.z
        );
    }
}