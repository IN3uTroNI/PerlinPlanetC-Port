using System.Numerics;

namespace PerlinNoiseTset;

public sealed class PerlinConfig
{
    public int size = 256;
    public float scale = 50.0f;
    public int octave = 4;
    public float lacunarity = 2.0f;
    public float persistence = 0.5f;
    public float radius = 1.0f;
    public int seed = 0;
    public float offX = 0.0f;
    public float offY = 0.0f;
    public float offZ = 0.0f;
    public float waterLevel = 0.4f;
    public int colorScheme = 0;
    public float rotationSpeed = 0.0f;
}

public static class Perlin
{
    public static void CreatePerlin(PerlinConfig config, ref float[] heightMap)
    {
        int length = config.size * config.size;
        if (heightMap == null || heightMap.Length != length) heightMap = new float[length];

        float invScale = (10.0f / config.scale);

        // srand(config.seed) -- glibc compatible so the same seed gives the same planet
        var rng = new CRand((uint)config.seed);

        var octaveOffsets = new Vector2[config.octave];

        float minValue = float.MaxValue;
        float maxValue = float.MinValue; // std::numeric_limits<float>::lowest()

        for (int i = 0; i < config.octave; i++)
        {
            float offsetX = (float)(rng.Next() % 200000 - 100000);
            float offsety = (float)(rng.Next() % 200000 - 100000);
            octaveOffsets[i] = new Vector2(offsetX, offsety);
        }

        for (int row = 0; row < config.size; row++)
        {
            for (int col = 0; col < config.size; col++)
            {
                float theta = MathF.PI * row / (config.size - 1);
                float phi = 2.0f * MathF.PI * col / (config.size - 1);

                var dir = new Vector3(
                    (float)(Math.Sin(theta) * Math.Cos(phi)),
                    (float)Math.Cos(theta),
                    (float)(Math.Sin(theta) * Math.Sin(phi)));

                float sum = 0.0f;
                float freq = 1.0f;
                float amplitude = 1.0f;

                for (int oct = 0; oct < config.octave; oct++)
                {
                    Vector3 sample = dir * freq * invScale
                                     + new Vector3(octaveOffsets[oct].X, octaveOffsets[oct].Y, octaveOffsets[oct].X);

                    float p = GlmNoise.Perlin(sample) * amplitude;
                    sum += p;

                    freq *= config.lacunarity;
                    amplitude *= config.persistence;
                }
                heightMap[row * config.size + col] = sum;

                minValue = Math.Min(minValue, sum);
                maxValue = Math.Max(maxValue, sum);
            }
        }

        // Normalize the vector
        if (maxValue != minValue)
        {
            float range = maxValue - minValue;
            for (int i = 0; i < heightMap.Length; i++)
            {
                float normalizedHeight = (heightMap[i] - minValue) / range;
                heightMap[i] = normalizedHeight;
            }
        }
    }

    public static void BuildMesh(PerlinConfig config, float[] heightMap, ref float[] vertices, ref uint[] indices, int colorScheme)
    {
        int size = config.size;
        int vertCount = size * size;
        int quadCount = (size - 1) * (size - 1);

        // Only (re)allocate when the size changed, like vector::resize
        if (vertices == null || vertices.Length != vertCount * 7) vertices = new float[vertCount * 7];
        if (indices == null || indices.Length != quadCount * 6) indices = new uint[quadCount * 6];

        const float pi = MathF.PI;
        const float heightScale = 0.15f;

        // Avoid division by zero at the extremes at all costs
        float wl = Math.Clamp(config.waterLevel, 0.0f, 1.0f);

        float invWl = 1.0f / wl;
        float invLand = 1.0f / (1.0f - wl);

        float invSegments = 1.0f / (size - 1);
        float[] sinTheta = new float[size], cosTheta = new float[size];
        float[] sinPhi = new float[size], cosPhi = new float[size];
        for (int i = 0; i < size; i++)
        {
            float theta = pi * i * invSegments;
            float phi = 2.0f * pi * i * invSegments;
            sinTheta[i] = MathF.Sin(theta);
            cosTheta[i] = MathF.Cos(theta);
            sinPhi[i] = MathF.Sin(phi);
            cosPhi[i] = MathF.Cos(phi);
        }

        var colorSchemeNow = HeightColors.PerlinColorSchemes[colorScheme];

        int v = 0;

        for (int row = 0; row < config.size; row++)
        {
            float st = sinTheta[row];
            float ct = cosTheta[row];
            int hRow = row * size;

            for (int col = 0; col < config.size; col++)
            {
                float h = heightMap[hRow + col];

                float radius = config.radius + (MathF.Max(h, wl) - wl) * heightScale;

                // Remap so the water level always lands on 0.4
                float colorT = (h < wl) ? h * invWl * 0.4f : 0.4f + (h - wl) * invLand * 0.6f;

                Vector3 color = colorSchemeNow(colorT);
                float depth = Math.Clamp((wl - h) * invWl, 0.0f, 1.0f);

                vertices[v++] = st * cosPhi[col] * radius + config.offX;
                vertices[v++] = ct * radius + config.offY;
                vertices[v++] = st * sinPhi[col] * radius + config.offZ;
                vertices[v++] = color.X;
                vertices[v++] = color.Y;
                vertices[v++] = color.Z;
                vertices[v++] = depth;
            }
        }

        // Create the indices
        int idx = 0;
        for (int row = 0; row < size - 1; row++)
        {
            for (int col = 0; col < size - 1; col++)
            {
                uint tl = (uint)(row * size + col);
                uint tr = tl + 1;
                uint bl = tl + (uint)size;
                uint br = bl + 1;

                indices[idx++] = tl; indices[idx++] = bl; indices[idx++] = tr;
                indices[idx++] = tr; indices[idx++] = bl; indices[idx++] = br;
            }
        }
    }
}
