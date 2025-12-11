using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.Diagnostics;

namespace Screen;

public class Game : GameWindow
{
    //Storing the handle
    int VertexBufferObject;
    //The VAO contains information about the vertex format and what buffers to read from
    int VertexArrayObject;

    int ElementBufferObject;

    Shader shader;

    // Timer used for animations / time-based uniforms
    //Stopwatch _timer;

    //Lehetséges a Z koordináta kihagyása, így memóriát szabadítunk fel, mert csak XYRGB kell Raycasting esetén
    private readonly float[] vertices =
    {
        // X      Y     Z      R     G     B
          0.5f, -0.5f, 0.0f,  1.0f, 0.0f, 0.0f,   // bottom right
         -0.5f, -0.5f, 0.0f,  0.0f, 1.0f, 0.0f,   // bottom left
          0.0f,  0.5f, 0.0f,  0.0f, 0.0f, 1.0f    // top 
    };

    //If position and color buffers are binded together:
    //    X      Y     R     G     B
    //   0.5f,  0.5f, 1.0f, 0.2f, 0.7f,
    //   0.5f, -0.5f, 1.0f, 0.2f, 0.7f,
    //  -0.5f, -0.5f, 1.0f, 0.2f, 0.7f,
    //  -0.5f,  0.5f, 1.0f, 0.2f, 0.7f,

    //uint[] indices = {  // note that we start from 0!
    //    0, 1, 3,   // first triangle
    //    1, 2, 3    // second triangle
    //};

    // 3 _______ 0
    //   |\    |
    //   | \   |
    //   |  \  |
    //   |   \ |
    //   |    \|
    // 2 ------- 1

    public Game(int width, int height, string title) : base(GameWindowSettings.Default, new NativeWindowSettings()
    {
        ClientSize = (width, height),
        Title = title
    })
    { }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);

        if (KeyboardState.IsKeyDown(Keys.Escape))
        {
            Close();
        }
    }

    //Gets called when the program loads
    protected override void OnLoad()
    {
        base.OnLoad();

        Console.WriteLine("Starting program...");

        GL.ClearColor(0.2f, 0.2f, 0.2f, 1.0f);

        GL.Viewport(0, 0, Size.X, Size.Y);

        shader = new Shader("shader.vert", "shader.frag");

        // Start the timer for animations / shader time uniforms
        //_timer = Stopwatch.StartNew();

        //======================================================
        //VAO
        VertexArrayObject = GL.GenVertexArray();
        GL.BindVertexArray(VertexArrayObject);

        //======================================================
        //VBO
        //Generating a VBO in the GPU to store the verticies
        VertexBufferObject = GL.GenBuffer();

        //Binding two buffers
        GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

        //BufferData copies user-defined data to the currently bound buffer
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        //======================================================
        //EBO
        //ElementBufferObject = GL.GenBuffer();
        //GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
        //GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices, BufferUsageHint.StaticDraw);

        //Specifying the vertex format and data buffers
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);

        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    //Gets called on every frame
    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);

        //Clearing window on the start of every frame
        GL.Clear(ClearBufferMask.ColorBufferBit);

        shader.Use();

        // update the uniform color
        //double timeValue = _timer.Elapsed.TotalSeconds;
        //float greenValue = (float)Math.Sin(timeValue) / 2.0f + 0.5f;
        //int vertexColorLocation = GL.GetUniformLocation(shader.Handle, "ourColor");
        //GL.Uniform4(vertexColorLocation, 0.0f, greenValue, 0.0f, 1.0f);

        GL.BindVertexArray(VertexArrayObject);

        //Drawing the object
        GL.DrawArrays(PrimitiveType.Triangles, 0, 3);

        //When using EBO
        //GL.DrawElements(PrimitiveType.Triangles, indices.Length, DrawElementsType.UnsignedInt, 0);

        //Swapping back and front buffers to avoid screen tearing and flashing
        SwapBuffers();
    }

    //Gets called every time the frame is resized
    protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
    {
        base.OnFramebufferResize(e);

        //On every resize the coordinates should be equal to the size of the screen
        GL.Viewport(0, 0, e.Width, e.Height);
    }

    protected override void OnUnload()
    {
        base.OnUnload();

        shader.Dispose();

        Console.WriteLine("Ending program...");
    }
}