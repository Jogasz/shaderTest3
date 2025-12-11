using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

/*
 * We have our shader source, but now we need to compile the shaders.
 * This is done at runtime; pre-compiling a shader and packaging it with
 * your program isn't possible, since the compiled shaders depend on many
 * factors, such as the graphics card model, manufacturer, and driver.
 * Instead, we include the shader source code and compile it when the
 * program begins.
 */

//This is a Shader class that compiles the shaders and wraps several functions when the program begins

public class Shader
{
    //Represents the final location of our shader program after it's finished being compiled
    public int Handle;

    public Shader(string vertexPath, string fragmentPath)
    {
        //The handlers for the induvidual shaders
        //Handler for Vertex Shader
        int VertexShader;

        //Handler for Fragment Shader
        int FragmentShader;

        //Loading the source code from the induvidual shader files
        string VertexShaderSource = File.ReadAllText(vertexPath);
        string FragmentShaderSource = File.ReadAllText(fragmentPath);

        //Generating the shaders and binding the source code to the shaders
        VertexShader = GL.CreateShader(ShaderType.VertexShader);
        GL.ShaderSource(VertexShader, VertexShaderSource);

        FragmentShader = GL.CreateShader(ShaderType.FragmentShader);
        GL.ShaderSource(FragmentShader, FragmentShaderSource);

        Console.WriteLine("Compiling shaders...");
        //Compiling the Vertex Shader and checking for errors
        GL.CompileShader(VertexShader);

        //Compiling the Fragment Shader and checking for errors
        GL.CompileShader(FragmentShader);

        int VertexCompileSucces;
        int FragmentCompileSucces;

        //Getting the status of the compiler
        GL.GetShader(VertexShader, ShaderParameter.CompileStatus, out VertexCompileSucces);
        
        //Writing out error if there is one
        if (VertexCompileSucces == 0)
        {
            string infoLog = GL.GetShaderInfoLog(VertexShader);
            Console.WriteLine("Compiling has failed!");
            Console.WriteLine(infoLog);
        }

        //Getting the status of the compiler
        GL.GetShader(FragmentShader, ShaderParameter.CompileStatus, out FragmentCompileSucces);

        //Writing out error if there is one
        if (FragmentCompileSucces == 0)
        {
            string infoLog = GL.GetShaderInfoLog(FragmentShader);
            Console.WriteLine("Compiling has failed!");
            Console.WriteLine(infoLog);
        }

        if (VertexCompileSucces + FragmentCompileSucces == 2)
        {
            Console.WriteLine("Vertex and Fragment shader is succesfully compiled!!");
        }

        /*
         * Shaders are compiled, but to use them, we have to link them together
         * into a program that can be run on the GPU
         */
        Handle = GL.CreateProgram();

        GL.AttachShader(Handle, VertexShader);
        GL.AttachShader(Handle, FragmentShader);

        GL.LinkProgram(Handle);

        //Writing out error if there is one
        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int success);
        if (success == 0)
        {
            string infoLog = GL.GetProgramInfoLog(Handle);
            Console.WriteLine("Linking has failed!");
            Console.WriteLine(infoLog);
        }
        else
        {
            Console.WriteLine("Linking was succesful!");
        }
        //Handle is now a usable shader program

        /*
            * Before we leave the constructor, we should do a little cleanup.
            * The individual vertex and fragment shaders are useless now that
            * they've been linked; the compiled data is copied to the shader
            * program when you link it. You also don't need to have those individual
            * shaders attached to the program; let's detach and then delete them.
            */
        GL.DetachShader(Handle, VertexShader);
        GL.DetachShader(Handle, FragmentShader);
        GL.DeleteShader(FragmentShader);
        GL.DeleteShader(VertexShader);
    }

    //We have a valid shader now, so let's add a way to use it
    public void Use()
    {
        GL.UseProgram(Handle);
    }

    //Cleaning up the handle after this class dies
    private bool disposedValue = false;

    protected virtual void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            GL.DeleteProgram(Handle);

            disposedValue = true;
        }
    }

    ~Shader()
    {
        if (disposedValue == false)
        {
            Console.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
        }
    }


    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}