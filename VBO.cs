using Silk.NET.OpenGL;

namespace PerlinNoiseTset;

public sealed unsafe class VBO
{
    private readonly GL _gl;
    public uint ID;

    public VBO(GL gl, float[] vertices)
    {
        _gl = gl;
        ID = _gl.GenBuffer();
        // Make the VBO specifing it is a GL_ARRAY_BUFFER
        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, ID);
        // Insert the vertices in the VBO
        fixed (float* p = vertices)
            _gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(vertices.Length * sizeof(float)), p, BufferUsageARB.StaticDraw);
    }

    public void Bind() => _gl.BindBuffer(BufferTargetARB.ArrayBuffer, ID);

    public void Unbind() => _gl.BindBuffer(BufferTargetARB.ArrayBuffer, 0);

    public void Delete() => _gl.DeleteBuffer(ID);
}
