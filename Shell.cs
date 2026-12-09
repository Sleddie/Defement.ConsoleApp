namespace Defement.ConsoleApp
{
    /// <summary>Represents a console application shell interface.</summary>
    public interface IConsoleAppShell
    {
        /// <summary>Gets the shell type name.</summary>
        string TypeName { get; }

        /// <summary>Gets the procedures dictionary.</summary>
        ProcedureDictionary Procedures { get; }

        /// <summary>Gets a value indicating whether the shell is running.</summary>
        bool IsRunning { get; }

        /// <summary>Runs the console application shell.</summary>
        void Run();
    }
}