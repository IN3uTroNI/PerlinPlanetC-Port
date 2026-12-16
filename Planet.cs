using System.Numerics;
using Silk.NET.OpenGL;

namespace PerlinNoiseTset;

public sealed unsafe class Planet
{
    private readonly GL _gl;

    // Main stuff
    private readonly PerlinConfig planetConfig = new();
    private float[] planetVertices = Array.Empty<float>();
    private uint[] planetIndices = Array.Empty<uint>();
    private float[] planetHeightMap = Array.Empty<float>();

    // the sun is a deadly lazer (read live, exactly like the C++ pointers did)
    private readonly GlobalConfig _globalConf;

    // Aspect ratio for the projection matrix (updated on window resize / screenshots)
    private float _aspectRatio = 1.0f;

    // Stuff that letss you seee the world
    private Shader planetShader = null!;
    private VAO planetVAO = null!;
    private VBO planetVBO = null!;
    private EBO planetEBO = null!;

    // Creates the mesh for the initial planet
    public Planet(GL gl, GlobalConfig globalConf)
    {
        _gl = gl;
        _globalConf = globalConf;
        Perlin.CreatePerlin(planetConfig, ref planetHeightMap);
        Perlin.BuildMesh(planetConfig, planetHeightMap, ref planetVertices, ref planetIndices, planetConfig.colorScheme);
    }

    public void SetAspectRatio(float aspect)
    {
        if (aspect > 0f && float.IsFinite(aspect))
            _aspectRatio = aspect;
    }

    // This binds the vertecies and indecies (the model and all)
    public void PlanetBind()
    {
        planetShader = new Shader(_gl,
            Path.Combine(AppContext.BaseDirectory, "src", "default.vert"),
            Path.Combine(AppContext.BaseDirectory, "src", "default.frag"));

        planetVAO = new VAO(_gl);
        planetVAO.Bind();

        planetVBO = new VBO(_gl, planetVertices);
        planetEBO = new EBO(_gl, planetIndices);
    }

    public void PlanetLink()
    {
        planetVAO.LinkAttrib(planetVBO, 0, 3, VertexAttribPointerType.Float, 7 * sizeof(float), (void*)0);
        planetVAO.LinkAttrib(planetVBO, 1, 3, VertexAttribPointerType.Float, 7 * sizeof(float), (void*)(3 * sizeof(float)));
        planetVAO.LinkAttrib(planetVBO, 2, 1, VertexAttribPointerType.Float, 7 * sizeof(float), (void*)(6 * sizeof(float)));
    }

    // Unbinds all of it
    public void PlanetUnbind()
    {
        planetVAO.Unbind();
        planetVBO.Unbind();
        planetEBO.Unbind();
    }

    public void PlanetDraw()
    {
        // Draws the Planet
        planetVAO.Bind();
        planetShader.Activate();

        float time = (float)AppTime.Now;
        _gl.Uniform1(_gl.GetUniformLocation(planetShader.ID, "time"), time);

        var center = new Vector3(planetConfig.offX, planetConfig.offY, planetConfig.offZ);

        Mat4 model = Mat4.Identity();
        model = Mat4.Translate(model, center); // move back
        model = Mat4.Rotate(model, time * planetConfig.rotationSpeed, new Vector3(0, 1, 0)); // rotate
        model = Mat4.Translate(model, -center);

        Mat4 view = Mat4.LookAt(new Vector3(0, 0, 3.5f), Vector3.Zero, new Vector3(0, 1, 0));
        Mat4 proj = Mat4.Perspective(Mat4.Radians(45.0f), _aspectRatio, 0.1f, 100.0f);
        Mat4 mvp = proj * view * model;

        fixed (float* pModel = model.M)
            _gl.UniformMatrix4(_gl.GetUniformLocation(planetShader.ID, "model"), 1, false, pModel);
        fixed (float* pMvp = mvp.M)
            _gl.UniformMatrix4(_gl.GetUniformLocation(planetShader.ID, "mvp"), 1, false, pMvp);

        Vector3 lp = _globalConf.LightPosition;
        _gl.Uniform3(_gl.GetUniformLocation(planetShader.ID, "lightPos"), lp.X, lp.Y, lp.Z);
        _gl.Uniform1(_gl.GetUniformLocation(planetShader.ID, "lightRadius"), _globalConf.lightRadius);

        _gl.DrawElements(PrimitiveType.Triangles, (uint)planetIndices.Length, DrawElementsType.UnsignedInt, (void*)0);
    }

    // Kill everybody
    public void PlanetDelete()
    {
        planetShader.Delete();
        planetVAO.Delete();
        planetVBO.Delete();
        planetEBO.Delete();
    }

    public void PlanetInit()
    {
        // Bind
        PlanetBind();
        // Link
        PlanetLink();
        // Unbind
        PlanetUnbind();
    }

    public void PlanetUpdate()
    {
        Perlin.CreatePerlin(planetConfig, ref planetHeightMap);
        Perlin.BuildMesh(planetConfig, planetHeightMap, ref planetVertices, ref planetIndices, planetConfig.colorScheme);


        planetVAO.Bind();

        planetVBO.Bind();
        fixed (float* p = planetVertices)
            _gl.BufferData(BufferTargetARB.ArrayBuffer, (nuint)(planetVertices.Length * sizeof(float)), p, BufferUsageARB.DynamicDraw);

        planetEBO.Bind();
        fixed (uint* p = planetIndices)
            _gl.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint)(planetIndices.Length * sizeof(uint)), p, BufferUsageARB.DynamicDraw);

        planetVAO.Unbind();
        planetVBO.Unbind();
    }

    public PerlinConfig PlanetGetConfig() => planetConfig;

    public VAO PlanetGetVAO() => planetVAO;
}