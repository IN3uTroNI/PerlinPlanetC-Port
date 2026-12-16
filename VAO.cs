using Silk.NET.OpenGL;

namespace PerlinNoiseTset;

public sealed unsafe class VAO
{
    private readonly GL _gl;
    public uint ID;

    public VAO(GL gl)
    {
        _gl = gl;
        // Generate VAO
        ID = _gl.GenVertexArray();
    }

    public void LinkAttrib(VBO vbo, uint layout, int numComponents, VertexAttribPointerType type, uint stride, void* offset)
    {
        vbo.Bind();
        // Configure the Vertex Atribute so opengl knows how to read the VBO
        _gl.VertexAttribPointer(layout, numComponents, type, false, stride, offset);
        // Enable vertex attribute so opengl knows to use it
        _gl.EnableVertexAttribArray(layout);
        vbo.Unbind();
    }

    // Make the VAO the current vertext array object by binding it
    public void Bind() => _gl.BindVertexArray(ID);

    // bind VAO to 0 so we don't accidentaly modify it
    public void Unbind() => _gl.BindVertexArray(0);

    public void Delete() => _gl.DeleteVertexArray(ID);
}
