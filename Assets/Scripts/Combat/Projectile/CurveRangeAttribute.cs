using UnityEngine;

public class CurveRangeAttribute : PropertyAttribute
{
    public readonly Rect Range;

    public CurveRangeAttribute(float minX, float minY, float maxX, float maxY)
    {
        Range = new Rect(minX, minY, maxX - minX, maxY - minY);
    }
}