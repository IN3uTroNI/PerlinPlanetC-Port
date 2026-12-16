using System.Numerics;

namespace PerlinNoiseTset;


public sealed class Mat4
{
    public readonly float[] M = new float[16];

    public static Mat4 Identity()
    {
        var r = new Mat4();
        r.M[0] = r.M[5] = r.M[10] = r.M[15] = 1f;
        return r;
    }

    public static Mat4 operator *(Mat4 a, Mat4 b)
    {
        var r = new Mat4();
        for (int col = 0; col < 4; col++)
            for (int row = 0; row < 4; row++)
            {
                float sum = 0f;
                for (int k = 0; k < 4; k++)
                    sum += a.M[k * 4 + row] * b.M[col * 4 + k];
                r.M[col * 4 + row] = sum;
            }
        return r;
    }

    public static Mat4 Translate(Mat4 m, Vector3 v)
    {
        var t = Identity();
        t.M[12] = v.X;
        t.M[13] = v.Y;
        t.M[14] = v.Z;
        return m * t;
    }

    public static Mat4 Rotate(Mat4 m, float angle, Vector3 v)
    {
        float c = MathF.Cos(angle);
        float s = MathF.Sin(angle);

        Vector3 axis = Vector3.Normalize(v);
        Vector3 temp = (1f - c) * axis;

        var r = Identity();
        r.M[0] = c + temp.X * axis.X;
        r.M[1] = temp.X * axis.Y + s * axis.Z;
        r.M[2] = temp.X * axis.Z - s * axis.Y;

        r.M[4] = temp.Y * axis.X - s * axis.Z;
        r.M[5] = c + temp.Y * axis.Y;
        r.M[6] = temp.Y * axis.Z + s * axis.X;

        r.M[8] = temp.Z * axis.X + s * axis.Y;
        r.M[9] = temp.Z * axis.Y - s * axis.X;
        r.M[10] = c + temp.Z * axis.Z;
        return m * r;
    }

    public static Mat4 LookAt(Vector3 eye, Vector3 center, Vector3 up)
    {
        Vector3 f = Vector3.Normalize(center - eye);
        Vector3 s = Vector3.Normalize(Vector3.Cross(f, up));
        Vector3 u = Vector3.Cross(s, f);

        var r = Identity();
        r.M[0] = s.X; r.M[4] = s.Y; r.M[8] = s.Z;
        r.M[1] = u.X; r.M[5] = u.Y; r.M[9] = u.Z;
        r.M[2] = -f.X; r.M[6] = -f.Y; r.M[10] = -f.Z;
        r.M[12] = -Vector3.Dot(s, eye);
        r.M[13] = -Vector3.Dot(u, eye);
        r.M[14] = Vector3.Dot(f, eye);
        return r;
    }

    public static Mat4 Perspective(float fovy, float aspect, float zNear, float zFar)
    {
        float tanHalfFovy = MathF.Tan(fovy / 2f);

        var r = new Mat4();
        r.M[0] = 1f / (aspect * tanHalfFovy);
        r.M[5] = 1f / tanHalfFovy;
        r.M[10] = -(zFar + zNear) / (zFar - zNear);
        r.M[11] = -1f;
        r.M[14] = -(2f * zFar * zNear) / (zFar - zNear);
        return r;
    }

    public static float Radians(float degrees) => degrees * 0.01745329251994329576923690768489f;
}
