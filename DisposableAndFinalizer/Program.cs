// See https://aka.ms/new-console-template for more information
using System.Net.Sockets;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");

using (var myclass = new MyClass("abcd"))
{

}


//MyClass using other managed resource(which implements Idisposable) so 
// Dispose is only needed, not finalize

public class MyClass : IDisposable
{
    private readonly FileStream _fileStream;

    public MyClass(string path)
    {
        _fileStream = new FileStream(path, FileMode.Create);
    }

    public void Dispose()
    {
        Console.WriteLine("Dispose triggered");
        _fileStream.Dispose();
    }
}

//MyClass using other managed resource(which implements Idisposable) so 
// Dispose is only needed, not finalize

public class MyClass1 : IDisposable
{
    private IntPtr _unmanagedMemory;// unmanaged resource owned by this class
    private readonly FileStream _fileStream;
    private bool _disposed;

    public MyClass1(string path)
    {
        _unmanagedMemory = Marshal.AllocHGlobal(100);
        _fileStream = new FileStream(path, FileMode.Create);
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected void Dispose(bool isDisposing)
    {
        if (_disposed) return; // if the instance is already disposed by Dispose or Finalize then no need to run

        Console.WriteLine("Dispose triggered");

        if (isDisposing) _fileStream.Dispose();// disposable managed resouce

        if (_unmanagedMemory != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(_unmanagedMemory);// unmanaged resouce
            _unmanagedMemory = IntPtr.Zero;
        }

        _disposed = true;
    }

    ~MyClass1()
    {
        Dispose(false);
    }
}

