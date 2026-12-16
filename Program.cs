
using System.Numerics;
using ImGuiNET;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.OpenGL.Extensions.ImGui;
using Silk.NET.Windowing;

namespace PerlinNoiseTset;

public static class Program
{
    private static IWindow window = null!;
    private static GL gl = null!;
    private static IInputContext input = null!;
    private static ImGuiController imgui = null!;

    private static GlobalConfig globalConf = null!;
    private static Planet planet1 = null!;
    private static ScreenshotTool screenshots = null!;

    private static bool dirty = true;

    // Screenshot requests (set by the buttons / hotkeys, handled once per frame)
    private enum ShotRequest { None, Normal, Transparent }
    private static ShotRequest pendingShot = ShotRequest.None;

    public static void Main()
    {
        var options = WindowOptions.Default;
        options.Size = new Vector2D<int>(SceneSettings.WindowSize, SceneSettings.WindowSize);
        options.Title = "ITWorks";
        options.API = new GraphicsAPI(ContextAPI.OpenGL, ContextProfile.Core, ContextFlags.ForwardCompatible, new APIVersion(3, 3));

        window = Window.Create(options);
        window.Load += OnLoad;
        window.Render += OnRender;
        window.FramebufferResize += OnFramebufferResize;
        window.Closing += OnClosing;

        window.Run();

        window.Dispose();
    }

    private static void OnLoad()
    {
        // Load the OpenGL functions (what glad did)
        gl = GL.GetApi(window);

        // Specify the viewport of OpenGL in the Window using the actual framebuffer size
        gl.Viewport(0, 0, (uint)window.FramebufferSize.X, (uint)window.FramebufferSize.Y);

        input = window.CreateInput();
        imgui = new ImGuiController(gl, window, input);

        // Create global configs
        globalConf = new GlobalConfig();

        planet1 = new Planet(gl, globalConf);
        planet1.PlanetInit();

        if (window.FramebufferSize.Y > 0)
            planet1.SetAspectRatio(window.FramebufferSize.X / (float)window.FramebufferSize.Y);

        screenshots = new ScreenshotTool(gl);

        // F12 = screenshot, Shift+F12 = screenshot with transparent background
        foreach (var keyboard in input.Keyboards)
            keyboard.KeyDown += OnKeyDown;

        dirty = true;

        gl.Enable(EnableCap.DepthTest);
    }

    private static void OnFramebufferResize(Vector2D<int> newSize)
    {
        gl.Viewport(0, 0, (uint)newSize.X, (uint)newSize.Y);

        if (newSize.Y > 0)
            planet1.SetAspectRatio(newSize.X / (float)newSize.Y);
    }

    private static void OnKeyDown(IKeyboard keyboard, Key key, int scancode)
    {
        if (key != Key.F12) return;

        bool shift = keyboard.IsKeyPressed(Key.ShiftLeft) || keyboard.IsKeyPressed(Key.ShiftRight);
        pendingShot = shift ? ShotRequest.Transparent : ShotRequest.Normal;
    }

    private static void OnRender(double delta)
    {
        // Specify the color of the background
        gl.ClearColor(SceneSettings.BackgroundR, SceneSettings.BackgroundG, SceneSettings.BackgroundB, 1.0f);

        imgui.Update((float)delta); // ImGui NewFrame

        if (DrawPerlinMenu(planet1.PlanetGetConfig(), globalConf)) dirty = true;
        if (dirty)
        {
            planet1.PlanetUpdate();
            dirty = false;
        }

        // Screenshots are rendered offscreen, after the mesh is up to date and before the normal frame
        if (pendingShot != ShotRequest.None)
        {
            screenshots.Take(planet1, transparent: pendingShot == ShotRequest.Transparent);
            pendingShot = ShotRequest.None;
        }

        // Clean the back buffer and assign the new color to it
        gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        // Draw the planet
        planet1.PlanetDraw();

        // draw ImGui on top
        imgui.Render();

        // (buffer swap + event polling are done by the window loop)
    }

    private static void OnClosing()
    {
        // Delete all, kill everyone
        planet1.PlanetDelete();
        imgui.Dispose();
        input.Dispose();
        gl.Dispose();
    }

    private static bool DrawPerlinMenu(PerlinConfig config, GlobalConfig globalConf)
    {
        bool changed = false;

        ImGui.Begin("Perlin Settings");

        // Main control menu
        changed |= ImGui.SliderFloat("Scale", ref config.scale, 1.0f, 100.0f);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderInt("Size", ref config.size, 32, 512);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderInt("Octaves", ref config.octave, 2, 8);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderFloat("Smoothness", ref config.lacunarity, 1.5f, 3.5f);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderFloat("Noise", ref config.persistence, 0.0f, 1.0f);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderFloat("Water Level", ref config.waterLevel, 0.0f, 1.0f);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderInt("Seed", ref config.seed, 0, 100);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderFloat("Radius of the Shpere", ref config.radius, 0.001f, 1.0f);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;

        // Position
        var confPosition = new Vector3(config.offX, config.offY, config.offZ);

        ImGui.Text("PLanet Offset (x - left / right, y - up / down, z - close / far)");
        changed |= ImGui.SliderFloat3("Offsets X - Y - Z", ref confPosition, -10, 10);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;

        config.offX = confPosition.X;
        config.offY = confPosition.Y;
        config.offZ = confPosition.Z;

        // Speed of rotation
        changed |= ImGui.SliderFloat("speed", ref config.rotationSpeed, 0, 1);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;

        // Color scheme - || - Always the last is random
        if (ImGui.BeginCombo("Color Scheme", HeightColors.SchemeNames[config.colorScheme]))
        {
            for (int i = 0; i < HeightColors.SchemeNames.Length; i++)
            {
                bool selected = (config.colorScheme == i);

                if (ImGui.Selectable(HeightColors.SchemeNames[i], selected))
                {
                    config.colorScheme = i;
                    changed = true;
                }
                if (selected) ImGui.SetItemDefaultFocus();
            }
            ImGui.EndCombo();
        }

        // Second to last scheme = Custom
        if (config.colorScheme == HeightColors.SchemeNames.Length - 2)
        {
            const ImGuiColorEditFlags flags = ImGuiColorEditFlags.DisplayRGB | ImGuiColorEditFlags.NoAlpha;
            changed |= ImGui.ColorPicker4("Custom Water", ref HeightColors.Water, flags);
            changed |= ImGui.ColorPicker4("Custom Sand", ref HeightColors.Sand, flags);
            changed |= ImGui.ColorPicker4("Custom Grass", ref HeightColors.Grass, flags);
            changed |= ImGui.ColorPicker4("Custom Rock", ref HeightColors.Rock, flags);
            changed |= ImGui.ColorPicker4("Custom Snow", ref HeightColors.Snow, flags);
        }

        // Light control
        changed |= ImGui.SliderFloat3("Light Position", ref globalConf.LightPosition, -10, 10);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;
        changed |= ImGui.SliderFloat("Light Radius", ref globalConf.lightRadius, 0, 1000);
        if (ImGui.IsItemDeactivatedAfterEdit()) changed = true;

        DrawScreenshotSection();

        ImGui.End();
        return changed;
    }

    private static void DrawScreenshotSection()
    {
        ImGui.Separator();
        ImGui.Text("Screenshots");

        ImGui.SliderInt("Screenshot size (px)", ref screenshots.Size, 256, 4096);

        if (ImGui.Button("Screenshot"))
            pendingShot = ShotRequest.Normal;
        ImGui.SameLine();
        if (ImGui.Button("Screenshot (transparent background)"))
            pendingShot = ShotRequest.Transparent;

        ImGui.TextDisabled("F12 = screenshot, Shift+F12 = transparent. Saved to ./screenshots");

        string status = screenshots.Status;
        if (status.Length > 0) ImGui.TextWrapped(status);
    }
}