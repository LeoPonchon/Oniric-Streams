namespace OniricStreams.Core.Primitives;

public readonly struct Float2
{
    public readonly float X;
    public readonly float Y;

    public Float2(float x, float y)
    {
        X = x;
        Y = y;
    }

    public static Float2 Zero => new(0f, 0f);

    public float LengthSquared => (X * X) + (Y * Y);

    public Float2 NormalizedOrZero()
    {
        var lenSq = LengthSquared;
        if (lenSq <= 0f) return Zero;
        var invLen = 1f / (float)System.Math.Sqrt(lenSq);
        return new Float2(X * invLen, Y * invLen);
    }
}

