using Silk.NET.OpenGL;

namespace PerlinNoiseTset;

public sealed unsafe class EBO
{
    private readonly GL _gl;
    public uint ID;

    public EBO(GL gl, uint[] indices)
    {
        _gl = gl;
        ID = _gl.GenBuffer();
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ID);
        fixed (uint* p = indices)
            _gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(indices.Length * sizeof(uint)), p, BufferUsageARB.StaticDraw);
    }

    public void Bind() => _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, ID);

    public void Unbind() => _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, 0);

    public void Delete() => _gl.DeleteBuffer(ID);
}
