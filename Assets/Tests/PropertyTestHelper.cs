using System;

public static class PropertyTestHelper
{
    private static readonly System.Random rng = new System.Random();

    public static void ForAll<T>(Func<T> generator, Action<T> property, int iterations = 100)
    {
        for (int i = 0; i < iterations; i++)
            property(generator());
    }

    public static float RandomPositiveFloat() => (float)(rng.NextDouble() * 1000 + 0.001);
    public static float RandomNonPositiveFloat() => (float)(rng.NextDouble() * -1000);
    public static int RandomPositiveInt() => rng.Next(1, 1000);
}
