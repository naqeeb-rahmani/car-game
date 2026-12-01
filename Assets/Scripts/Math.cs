using System;
using UnityEngine;

namespace VectorMath
{
    public class VecMath
    {

        public static Vector2 RotateVector2(Vector2 vector2, float degrees)
        {
            float radians = (degrees * 3.14f) / 180.0f;

            Vector2 rotatedVector = new Vector2(0, 0);

            rotatedVector.x = (vector2.x * MathF.Cos(radians)) - (vector2.y * MathF.Sin(radians));
            rotatedVector.y = (vector2.x * MathF.Sin(radians)) - (vector2.y * MathF.Cos(radians));

            return rotatedVector;
        }

    }



}
