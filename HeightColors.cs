using System.Numerics;

namespace PerlinNoiseTset;

public static class HeightColors
{
    // Custom palette
    public static Vector4 Water = new(0f, 0f, 0f, 1f);
    public static Vector4 Sand  = new(0f, 0f, 0f, 1f);
    public static Vector4 Grass = new(0f, 0f, 0f, 1f);
    public static Vector4 Rock  = new(0f, 0f, 0f, 1f);
    public static Vector4 Snow  = new(0f, 0f, 0f, 1f);

    private static Vector3 Mix(Vector3 x, Vector3 y, float a) => x * (1f - a) + y * a;
    
    private static Vector3 Ramp(float t, Vector3 water, Vector3 sand, Vector3 grass, Vector3 rock, Vector3 snow)
    {
        if (t < 0.40f) return water;
        if (t < 0.48f) return Mix(water, sand,  (t - 0.40f) / 0.08f);
        if (t < 0.55f) return Mix(sand,  grass, (t - 0.48f) / 0.07f);
        if (t < 0.70f) return Mix(grass, rock,  (t - 0.55f) / 0.15f);
        if (t < 0.85f) return Mix(rock,  snow,  (t - 0.70f) / 0.15f);
        return snow;
    }

    private static Vector3 V(float r, float g, float b) => new(r, g, b);

    public static Vector3 HeightColorEarth(float t) => Ramp(t,
        V(0.10f, 0.35f, 0.80f),  // deep ocean blue
        V(0.85f, 0.80f, 0.55f),  // beaches
        V(0.20f, 0.60f, 0.20f),  // forests and grassland
        V(0.40f, 0.28f, 0.15f),  // mountain rock
        V(1.00f, 1.00f, 1.00f)); // snowcaps

    public static Vector3 HeightColorMercury(float t) => Ramp(t,
        V(0.25f, 0.23f, 0.22f),  // dark basalt basins
        V(0.45f, 0.42f, 0.40f),  // dusty gray plains
        V(0.58f, 0.55f, 0.52f),  // cratered terrain
        V(0.68f, 0.64f, 0.60f),  // light brownish-gray highlands
        V(0.82f, 0.80f, 0.78f)); // bright crater rims

    public static Vector3 HeightColorVenus(float t) => Ramp(t,
        V(0.55f, 0.30f, 0.10f),  // dark sulfurous lowlands
        V(0.80f, 0.55f, 0.20f),  // burnt orange plains
        V(0.90f, 0.75f, 0.40f),  // golden haze
        V(0.95f, 0.85f, 0.55f),  // pale yellow cloud tops
        V(1.00f, 0.95f, 0.75f)); // creamy bright peaks

    public static Vector3 HeightColorMars(float t) => Ramp(t,
        V(0.30f, 0.15f, 0.12f),  // dark dried-up seabed
        V(0.75f, 0.45f, 0.28f),  // rusty orange dust
        V(0.68f, 0.32f, 0.18f),  // iron-oxide red plains
        V(0.40f, 0.22f, 0.16f),  // brown-red highlands
        V(0.20f, 0.11f, 0.08f)); // thin frost on the summits

    public static Vector3 HeightColorJupiter(float t) => Ramp(t,
        V(0.55f, 0.35f, 0.22f),  // dark brown belts
        V(0.85f, 0.65f, 0.45f),  // tan bands
        V(0.93f, 0.88f, 0.78f),  // cream zones
        V(0.75f, 0.42f, 0.25f),  // Great Red Spot rust
        V(0.98f, 0.95f, 0.90f)); // white ammonia clouds

    public static Vector3 HeightColorSaturn(float t) => Ramp(t,
        V(0.55f, 0.45f, 0.28f),  // dark golden-brown depths
        V(0.75f, 0.65f, 0.42f),  // butterscotch bands
        V(0.88f, 0.80f, 0.58f),  // pale gold
        V(0.80f, 0.68f, 0.45f),  // ochre ring shadows
        V(0.95f, 0.92f, 0.80f)); // creamy highlights

    public static Vector3 HeightColorUranus(float t) => Ramp(t,
        V(0.20f, 0.55f, 0.62f),  // deep teal methane haze
        V(0.45f, 0.78f, 0.82f),  // aquamarine
        V(0.65f, 0.90f, 0.92f),  // pale cyan
        V(0.55f, 0.82f, 0.88f),  // icy blue-green
        V(0.88f, 0.97f, 0.98f)); // near-white ice clouds

    public static Vector3 HeightColorNeptune(float t) => Ramp(t,
        V(0.05f, 0.10f, 0.45f),  // deep midnight blue
        V(0.15f, 0.30f, 0.75f),  // rich azure
        V(0.25f, 0.45f, 0.90f),  // vivid cobalt
        V(0.40f, 0.60f, 0.95f),  // bright sky blue
        V(0.85f, 0.92f, 1.00f)); // white cirrus streaks

    public static Vector3 HeightColorPluto(float t) => Ramp(t,
        V(0.35f, 0.20f, 0.15f),  // dark tholin brown
        V(0.65f, 0.45f, 0.35f),  // reddish-tan plains
        V(0.80f, 0.65f, 0.55f),  // pinkish-beige
        V(0.88f, 0.80f, 0.72f),  // pale cream
        V(0.97f, 0.93f, 0.90f)); // nitrogen-ice "heart"

    public static Vector3 HeightColorMoon(float t) => Ramp(t,
        V(0.20f, 0.20f, 0.21f),  // dark maria basalt
        V(0.40f, 0.40f, 0.41f),  // regolith
        V(0.55f, 0.55f, 0.55f),  // mid-gray plains
        V(0.70f, 0.70f, 0.70f),  // light highlands
        V(0.90f, 0.90f, 0.90f)); // bright crater rays

    public static Vector3 HeightColorIo(float t) => Ramp(t,
        V(0.30f, 0.25f, 0.10f),  // dark volcanic calderas
        V(0.80f, 0.70f, 0.15f),  // sulfur yellow
        V(0.95f, 0.90f, 0.35f),  // bright yellow plains
        V(0.85f, 0.45f, 0.15f),  // orange sulfur flows
        V(0.95f, 0.95f, 0.90f)); // sulfur dioxide frost

    public static Vector3 HeightColorEuropa(float t) => Ramp(t,
        V(0.45f, 0.25f, 0.15f),  // reddish-brown cracks (lineae)
        V(0.70f, 0.55f, 0.45f),  // stained ice
        V(0.85f, 0.80f, 0.75f),  // dirty ice
        V(0.90f, 0.90f, 0.88f),  // pale ice crust
        V(0.98f, 0.98f, 1.00f)); // pure white ice

    public static Vector3 HeightColorTitan(float t) => Ramp(t,
        V(0.45f, 0.30f, 0.05f),  // dark hydrocarbon lakes
        V(0.75f, 0.50f, 0.15f),  // orange-brown dunes
        V(0.90f, 0.65f, 0.20f),  // amber haze
        V(0.95f, 0.75f, 0.35f),  // golden-orange smog
        V(0.98f, 0.88f, 0.55f)); // pale yellow upper haze

    public static Vector3 HeightColorCustom(float t) => Ramp(t,
        V(Water.X, Water.Y, Water.Z),
        V(Sand.X,  Sand.Y,  Sand.Z),
        V(Grass.X, Grass.Y, Grass.Z),
        V(Rock.X,  Rock.Y,  Rock.Z),
        V(Snow.X,  Snow.Y,  Snow.Z));

    private static long _randomSecond = long.MinValue;
    private static readonly Vector3[] _randomPalette = new Vector3[5];

    private static float RandChannel(CRand r) => (float)(r.Next() % 100) / 100;

    // Always last -- KEEP IN MIND -- OR i will kill you
    public static Vector3 HeightColorRandom(float t)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (now != _randomSecond)
        {
            var rng = new CRand((uint)now);
            for (int i = 0; i < _randomPalette.Length; i++)
                _randomPalette[i] = new Vector3(RandChannel(rng), RandChannel(rng), RandChannel(rng));
            _randomSecond = now;
        }

        return Ramp(t, _randomPalette[0], _randomPalette[1], _randomPalette[2], _randomPalette[3], _randomPalette[4]);
    }

    // Make sure random is allways last or we die
    public static readonly Func<float, Vector3>[] PerlinColorSchemes =
    {
        HeightColorEarth,    // Earth
        HeightColorMercury,  // Mercury
        HeightColorVenus,    // Venus
        HeightColorMars,     // Mars
        HeightColorJupiter,  // Jupiter
        HeightColorSaturn,   // Saturn
        HeightColorUranus,   // Uranus
        HeightColorNeptune,  // Neptun
        HeightColorPluto,    // Pluto
        HeightColorMoon,     // Moon
        HeightColorIo,       // Io
        HeightColorEuropa,   // Europa
        HeightColorTitan,    // Titan
        HeightColorCustom,   // Custom
        HeightColorRandom,   // Random
    };

    public static readonly string[] SchemeNames =
    {
        "Earth", "Mercury", "Venus", "Mars", "Jupiter", "Saturn", "Uranus",
        "Neptune", "Pluto", "Moon", "Io", "Europa", "Titan", "Custom", "Random",
    };
}
