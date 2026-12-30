using UnityEngine;

/// <summary>Movement sums shared by the projectiles that steer themselves.</summary>
public static class BulletMovement
{
    public static Vector3 MoveTowardsInPlane(Vector3 from, Vector2 target, float distance)
    {
        Vector2 position = Vector2.MoveTowards(from, target, distance);
        return new Vector3(position.x, position.y, from.z);
    }

    /// <summary>Consumes the remaining travel across lane edges and reports whether flight can continue.</summary>
    public static bool TryAdvanceInLane(float currentX, float travel, float left, float right,
        ref int heading, ref int remainingBounces, out float nextX)
    {
        nextX = currentX;
        if (!(left < right) || float.IsInfinity(left) || float.IsInfinity(right)
            || float.IsInfinity(currentX) || float.IsNaN(currentX)
            || !(travel >= 0f) || float.IsInfinity(travel))
            return false;

        nextX = Mathf.Clamp(currentX, left, right);
        heading = heading < 0 ? -1 : 1;
        while (travel > 0f)
        {
            float edge = heading < 0 ? left : right;
            float distanceToEdge = Mathf.Abs(edge - nextX);
            if (travel <= distanceToEdge)
            {
                nextX += heading * travel;
                return true;
            }

            nextX = edge;
            if (remainingBounces <= 0)
                return false;

            remainingBounces--;
            heading = -heading;
            travel -= distanceToEdge;
        }
        return true;
    }
}
