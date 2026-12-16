using Silk.NET.OpenGL;

namespace PerlinNoiseTset;

public sealed class Shader
{
    private readonly GL _gl;
    public uint ID;

    public Shader(GL gl, string vertexFile, string fragmentFile)
    {
        _gl = gl;

        string vertexCode = GetFileContents(vertexFile);
        string fragmentCode = GetFileContents(fragmentFile);

        uint vertexShader = _gl.CreateShader(ShaderType.VertexShader);
        // Attach + compile the vertex shader
        _gl.ShaderSource(vertexShader, vertexCode);
        _gl.CompileShader(vertexShader);
        Report("vertex shader", _gl.GetShaderInfoLog(vertexShader));

        // Create, attach + compile the fragment shader
        uint fragmentShader = _gl.CreateShader(ShaderType.FragmentShader);
        _gl.ShaderSource(fragmentShader, fragmentCode);
        _gl.CompileShader(fragmentShader);
        Report("fragment shader", _gl.GetShaderInfoLog(fragmentShader));

        ID = _gl.CreateProgram();
        _gl.AttachShader(ID, vertexShader);
        _gl.AttachShader(ID, fragmentShader);
        _gl.LinkProgram(ID);
        Report("shader program", _gl.GetProgramInfoLog(ID));

        // Delete the shaders as they are loaded
        _gl.DeleteShader(vertexShader);
        _gl.DeleteShader(fragmentShader);
    }

    public static string GetFileContents(string filename)
    {
        if (File.Exists(filename)) return File.ReadAllText(filename);
        throw new FileNotFoundException("Failed to open shader file: " + filename);
    }

    private static void Report(string what, string log)
    {
        if (!string.IsNullOrWhiteSpace(log)) Console.WriteLine($"[{what}] {log}");
    }

    public void Activate() => _gl.UseProgram(ID);

    public void Delete() => _gl.DeleteProgram(ID);
}
