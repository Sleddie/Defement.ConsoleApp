using Defement.ConsoleApp.Command;
using Defement.ConsoleApp.Shell;
using System;
using System.Collections.Generic;

namespace Defement.ConsoleApp
{
    /// <summary>Represents a default implementation of a console application shell.</summary>
    public abstract partial class ConsoleAppShell : IConsoleAppShell
    {
        private ProcedureEditableDictionary _standardCommands;

        /// <summary>Initializes a new instance of the <see cref="ConsoleAppShell"/>.</summary>
        /// <param name="procedures">The procedures enumeration.</param>
        public ConsoleAppShell(IEnumerable<Procedure> procedures)
        {
            Procedures = new ProcedureDictionary(procedures);
            InitializeStandardCommands();
            _standardCommands.Add(InitializeHelpProcedure());
        }

        /// <inheritdoc/>
        public abstract string TypeName { get; }

        /// <inheritdoc/>
        public virtual ProcedureDictionary StandardCommands => _standardCommands?.AsReadOnly;

        /// <inheritdoc/>
        public virtual ProcedureDictionary Procedures { get; }

        /// <inheritdoc/>
        public virtual bool IsRunning { get; protected set; }

        /// <inheritdoc/>
        public virtual void Run(string[] args)
        {
            Console.WriteLine($"The '{TypeName}' is starting...");
            IsRunning = true;
        }

        /// <inheritdoc/>
        public virtual void Stop(string[] args)
        {
            IsRunning = false;
            Console.WriteLine($"The '{TypeName}' has finished.");
        }

        /// <inheritdoc/>
        public virtual void Help(string[] args) =>
            HelpProcedure.Help(StandardCommands, Procedures, args);

        /// <summary>Gets the command name and arguments from the input string.</summary>
        /// <param name="input">The input string.</param>
        /// <param name="args">The arguments.</param>
        /// <returns>The command name.</returns>
        protected virtual string GetCommandName(string input, out string[] args)
        {
            input = input
                .Replace("\t", "")
                .Replace("\r", "")
                .Replace("\n", "")
                .Replace("\u00A0", "")
                .Trim()
                .Replace("  ", " ");
            Console.WriteLine($"Cleaned input ->{input}<-"); // Debugging line to show the cleaned input
            var inputParts = input.Split(' ');
            args = new string[inputParts.Length - 1];
            Array.Copy(inputParts, 1, args, 0, args.Length);
            return inputParts[0];
        }

        //protected virtual Procedure GetProcedureByName(string name)
        //{
        //}
    }
}