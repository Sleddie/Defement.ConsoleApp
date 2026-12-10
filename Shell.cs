using System.Collections.Generic;

namespace Defement.ConsoleApp
{
    /// <summary>Represents a default implementation of a console application shell.</summary>
    public abstract class ConsoleAppShell : IConsoleAppShell
    {
        public ConsoleAppShell(IEnumerable<Procedure> procedures)
        {
            StandardCommands = GetStandardCommands();
            Procedures = new ProcedureDictionary(procedures);
        }

        /// <inheritdoc/>
        public abstract string TypeName { get; }

        /// <inheritdoc/>
        public ProcedureDictionary StandardCommands { get; }

        /// <inheritdoc/>
        public virtual ProcedureDictionary Procedures { get; }

        /// <inheritdoc/>
        public bool IsRunning { get; protected set; }

        /// <inheritdoc/>
        public abstract void Run();

        /// <summary>Gets the standard commands dictionary.</summary>
        protected ProcedureDictionary GetStandardCommands()
        {
            var commands = new List<Procedure>();
            //commands.Add(new Procedure("help", "Displays the list of available commands.", HelpCommand));
            //commands.Add(new Procedure("exit", "Exits the console application shell.", ExitCommand));
            return new ProcedureDictionary(commands);
        }
    }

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
        void Run();
    }
}