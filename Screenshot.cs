using Silk.NET.OpenGL;

namespace PerlinNoiseTset;


public sealed unsafe class ScreenshotTool
{
    private readonly GL _gl;

    public int Size = SceneSettings.WindowSize;

    public volatile string Status = "";

    public ScreenshotTool(GL gl) => _gl = gl;

    public void Take(Planet planet, bool transparent)
    {
        int size = Math.Clamp(Size, 16, 8192);

        byte[]? bottomUp = null;
        try
        {
            bottomUp = RenderToPixels(planet, size, transparent);
        }
        catch (Exception e)
        {
            Status = "Screenshot failed: " + e.Message;
            return;
        }

        // OpenGL returns the rows bottom-to-top, PNG wants top-to-bottom
        byte[] pixels = new byte[bottomUp.Length];
        int rowBytes = size * 4;
        for (int y = 0; y < size; y++)
            System.Buffer.BlockCopy(bottomUp, (size - 1 - y) * rowBytes, pixels, y * rowBytes, rowBytes);

        string folder = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
        string name = $"planet_{DateTime.Now:yyyyMMdd_HHmmss_fff}{(transparent ? "_transparent" : "")}.png";
        string path = Path.Combine(folder, name);

        Status = "Saving " + name + " ...";

        // PNG compression of a big image can take a moment, so keep it off the render thread
        Task.Run(() =>
        {
            try
            {
                Directory.CreateDirectory(folder);
                PngWriter.Save(path, pixels, size, size, keepAlpha: transparent);
                Status = "Saved: " + path;
            }
            catch (Exception e)
            {
                Status = "Could not save screenshot: " + e.Message;
            }
        });
    }

    private byte[] RenderToPixels(Planet planet, int size, bool transparent)
    {
        bool blendWasOn = _gl.IsEnabled(EnableCap.Blend);
        int[] prevViewport = new int[4];
        _gl.GetInteger(GetPName.Viewport, prevViewport);
        float prevAspect = (float)prevViewport[2] / Math.Max(1, prevViewport[3]);

        uint fbo = _gl.GenFramebuffer();
        uint colorTex = _gl.GenTexture();
        uint depthRbo = _gl.GenRenderbuffer();

        try
        {
            _gl.BindFramebuffer(FramebufferTarget.Framebuffer, fbo);

            // colour attachment (RGBA so the alpha channel survives)
            _gl.BindTexture(TextureTarget.Texture2D, colorTex);
            _gl.TexImage2D(TextureTarget.Texture2D, 0, (int)InternalFormat.Rgba8, (uint)size, (uint)size, 0,
                PixelFormat.Rgba, PixelType.UnsignedByte, (void*)0);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)GLEnum.Linear);
            _gl.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)GLEnum.Linear);
            _gl.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0,
                TextureTarget.Texture2D, colorTex, 0);

            // depth attachment (the planet needs the depth test)
            _gl.BindRenderbuffer(RenderbufferTarget.Renderbuffer, depthRbo);
            _gl.RenderbufferStorage(RenderbufferTarget.Renderbuffer, InternalFormat.DepthComponent24, (uint)size, (uint)size);
            _gl.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthAttachment,
                RenderbufferTarget.Renderbuffer, depthRbo);

            if (_gl.CheckFramebufferStatus(FramebufferTarget.Framebuffer) != GLEnum.FramebufferComplete)
                throw new InvalidOperationException($"{size}x{size} is too large for this GPU");

            _gl.Viewport(0, 0, (uint)size, (uint)size);
            _gl.Disable(EnableCap.Blend);
            _gl.Enable(EnableCap.DepthTest);

            if (transparent)
                _gl.ClearColor(0f, 0f, 0f, 0f); // fully transparent background
            else
                _gl.ClearColor(SceneSettings.BackgroundR, SceneSettings.BackgroundG, SceneSettings.BackgroundB, 1f);
            _gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            planet.SetAspectRatio(1.0f);
            planet.PlanetDraw();

            byte[] pixels = new byte[size * size * 4];
            _gl.PixelStore(PixelStoreParameter.PackAlignment, 1);
            fixed (byte* p = pixels)
                _gl.ReadPixels(0, 0, (uint)size, (uint)size, PixelFormat.Rgba, PixelType.UnsignedByte, p);
            return pixels;
        }
        finally
        {
            // back to the window
            _gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
            _gl.Viewport(prevViewport[0], prevViewport[1], (uint)prevViewport[2], (uint)prevViewport[3]);
            planet.SetAspectRatio(prevAspect);
            _gl.ClearColor(SceneSettings.BackgroundR, SceneSettings.BackgroundG, SceneSettings.BackgroundB, 1f);
            if (blendWasOn) _gl.Enable(EnableCap.Blend);

            _gl.DeleteFramebuffer(fbo);
            _gl.DeleteTexture(colorTex);
            _gl.DeleteRenderbuffer(depthRbo);
        }
    }
}