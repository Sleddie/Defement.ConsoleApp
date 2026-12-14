using Defement.ConsoleApp.Command;

namespace Defement.ConsoleApp.Shell
{
    /// <summary>Represents a console application shell interface.</summary>
    public interface IConsoleAppShell
    {
        /// <summary>Gets the shell type name.</summary>
        string TypeName { get; }

        /// <summary>Gets the standard commands dictionary.</summary>
        ProcedureDictionary StandardCommands { get; }

        /// <summary>Gets the procedures dictionary.</summary>
        ProcedureDictionary Procedures { get; }

        /// <summary>Gets a value indicating whether the shell is running.</summary>
        bool IsRunning { get; }

        /// <summary>Runs the console application shell.</summary>
        /// <param name="args">The command execution arguments.</param>
        void Run(string[] args);

        /// <summary>Stops the console application shell.</summary>
        /// <param name="args">The command execution arguments.</param>
        void Stop(string[] args);

        /// <summary>Displays the help information.</summary>
        /// <param name="args">The command execution arguments.</param>
        void Help(string[] args);

        /// <summary>Gets the procedure by name, alias or index.</summary>
        /// <param name="inputParameter">The name, alias or index of the procedure.</param>
        /// <returns>The procedure, or null if not found.</returns>
        Procedure GetProcedureByInput(string inputParameter);
    }
}