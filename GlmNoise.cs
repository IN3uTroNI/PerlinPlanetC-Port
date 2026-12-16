using System.Numerics;

namespace PerlinNoiseTset;


public static class GlmNoise
{
    // ---------- tiny GLSL-style helpers ----------
    private static Vector3 Floor(Vector3 v) => new(MathF.Floor(v.X), MathF.Floor(v.Y), MathF.Floor(v.Z));
    private static Vector4 Floor(Vector4 v) => new(MathF.Floor(v.X), MathF.Floor(v.Y), MathF.Floor(v.Z), MathF.Floor(v.W));
    private static Vector3 Fract(Vector3 v) => v - Floor(v);
    private static Vector4 Fract(Vector4 v) => v - Floor(v);

    private static float Step(float edge, float x) => x < edge ? 0f : 1f;
    private static Vector4 Step(Vector4 edge, Vector4 x) =>
        new(Step(edge.X, x.X), Step(edge.Y, x.Y), Step(edge.Z, x.Z), Step(edge.W, x.W));
    private static Vector4 Step(float edge, Vector4 x) =>
        new(Step(edge, x.X), Step(edge, x.Y), Step(edge, x.Z), Step(edge, x.W));

    private static float Mix(float x, float y, float a) => x * (1f - a) + y * a;
    private static Vector2 Mix(Vector2 x, Vector2 y, float a) => x * (1f - a) + y * a;
    private static Vector4 Mix(Vector4 x, Vector4 y, float a) => x * (1f - a) + y * a;

    // ---------- glm::detail ----------
    private static Vector3 Mod289(Vector3 x) => x - Floor(x * (1f / 289f)) * 289f;
    private static Vector4 Mod289(Vector4 x) => x - Floor(x * (1f / 289f)) * 289f;
    private static Vector4 Permute(Vector4 x) => Mod289((x * 34f + Vector4.One) * x);
    private static Vector4 TaylorInvSqrt(Vector4 r) => new Vector4(1.79284291400159f) - 0.85373472095314f * r;
    private static Vector3 Fade(Vector3 t) =>
        (t * t * t) * (t * (t * 6f - new Vector3(15f)) + new Vector3(10f));

    public static float Perlin(Vector3 position)
    {
        Vector3 Pi0 = Floor(position);          // Integer part for indexing
        Vector3 Pi1 = Pi0 + Vector3.One;        // Integer part + 1
        Pi0 = Mod289(Pi0);
        Pi1 = Mod289(Pi1);
        Vector3 Pf0 = Fract(position);          // Fractional part for interpolation
        Vector3 Pf1 = Pf0 - Vector3.One;        // Fractional part - 1.0

        Vector4 ix = new(Pi0.X, Pi1.X, Pi0.X, Pi1.X);
        Vector4 iy = new(Pi0.Y, Pi0.Y, Pi1.Y, Pi1.Y);
        Vector4 iz0 = new(Pi0.Z);
        Vector4 iz1 = new(Pi1.Z);

        Vector4 ixy = Permute(Permute(ix) + iy);
        Vector4 ixy0 = Permute(ixy + iz0);
        Vector4 ixy1 = Permute(ixy + iz1);

        Vector4 half = new(0.5f);

        Vector4 gx0 = ixy0 * (1f / 7f);
        Vector4 gy0 = Fract(Floor(gx0) * (1f / 7f)) - half;
        gx0 = Fract(gx0);
        Vector4 gz0 = half - Vector4.Abs(gx0) - Vector4.Abs(gy0);
        Vector4 sz0 = Step(gz0, Vector4.Zero);
        gx0 -= sz0 * (Step(0f, gx0) - half);
        gy0 -= sz0 * (Step(0f, gy0) - half);

        Vector4 gx1 = ixy1 * (1f / 7f);
        Vector4 gy1 = Fract(Floor(gx1) * (1f / 7f)) - half;
        gx1 = Fract(gx1);
        Vector4 gz1 = half - Vector4.Abs(gx1) - Vector4.Abs(gy1);
        Vector4 sz1 = Step(gz1, Vector4.Zero);
        gx1 -= sz1 * (Step(0f, gx1) - half);
        gy1 -= sz1 * (Step(0f, gy1) - half);

        Vector3 g000 = new(gx0.X, gy0.X, gz0.X);
        Vector3 g100 = new(gx0.Y, gy0.Y, gz0.Y);
        Vector3 g010 = new(gx0.Z, gy0.Z, gz0.Z);
        Vector3 g110 = new(gx0.W, gy0.W, gz0.W);
        Vector3 g001 = new(gx1.X, gy1.X, gz1.X);
        Vector3 g101 = new(gx1.Y, gy1.Y, gz1.Y);
        Vector3 g011 = new(gx1.Z, gy1.Z, gz1.Z);
        Vector3 g111 = new(gx1.W, gy1.W, gz1.W);

        Vector4 norm0 = TaylorInvSqrt(new Vector4(
            Vector3.Dot(g000, g000), Vector3.Dot(g010, g010), Vector3.Dot(g100, g100), Vector3.Dot(g110, g110)));
        g000 *= norm0.X;
        g010 *= norm0.Y;
        g100 *= norm0.Z;
        g110 *= norm0.W;
        Vector4 norm1 = TaylorInvSqrt(new Vector4(
            Vector3.Dot(g001, g001), Vector3.Dot(g011, g011), Vector3.Dot(g101, g101), Vector3.Dot(g111, g111)));
        g001 *= norm1.X;
        g011 *= norm1.Y;
        g101 *= norm1.Z;
        g111 *= norm1.W;

        float n000 = Vector3.Dot(g000, Pf0);
        float n100 = Vector3.Dot(g100, new Vector3(Pf1.X, Pf0.Y, Pf0.Z));
        float n010 = Vector3.Dot(g010, new Vector3(Pf0.X, Pf1.Y, Pf0.Z));
        float n110 = Vector3.Dot(g110, new Vector3(Pf1.X, Pf1.Y, Pf0.Z));
        float n001 = Vector3.Dot(g001, new Vector3(Pf0.X, Pf0.Y, Pf1.Z));
        float n101 = Vector3.Dot(g101, new Vector3(Pf1.X, Pf0.Y, Pf1.Z));
        float n011 = Vector3.Dot(g011, new Vector3(Pf0.X, Pf1.Y, Pf1.Z));
        float n111 = Vector3.Dot(g111, Pf1);

        Vector3 fade_xyz = Fade(Pf0);
        Vector4 n_z = Mix(new Vector4(n000, n100, n010, n110), new Vector4(n001, n101, n011, n111), fade_xyz.Z);
        Vector2 n_yz = Mix(new Vector2(n_z.X, n_z.Y), new Vector2(n_z.Z, n_z.W), fade_xyz.Y);
        float n_xyz = Mix(n_yz.X, n_yz.Y, fade_xyz.X);
        return 2.2f * n_xyz;
    }
}
