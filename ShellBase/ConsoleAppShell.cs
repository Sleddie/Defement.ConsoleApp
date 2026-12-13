using Defement.ConsoleApp.Command;
using Defement.ConsoleApp.Shell;
using System;
using System.Collections.Generic;
using System.Linq;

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

        /// <summary>Reads a line from standard input and runs the command if the input is not empty or whitespace.</summary>
        public virtual void InputAndRun()
        {
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                return;
            }

            Run(GetInputParams(input));
        }

        /// <inheritdoc/>
        public virtual void Run(string[] args)
        {
            if (args is null || args.Length == 0)
            {
                if (IsRunning)
                {
                    Console.WriteLine($"The {TypeName} is already running.");
                    return;
                }

                Console.WriteLine($"The {TypeName} is starting...");
                IsRunning = true;
            }
            else
            {
                string procedureName = args[0];

                if (string.IsNullOrWhiteSpace(args[0]))
                {
                    Console.WriteLine($"The procedure name is empty.{Environment.NewLine}");
                    return;
                }

                    var procedure = GetProcedureByName(procedureName);

                if (procedure is null)
                {
                    Console.WriteLine($"The procedure '{procedureName}' is not found.{Environment.NewLine}");
                    return;
                }

                procedure.Execute(args.Skip(1).ToArray());
            }
        }

        /// <inheritdoc/>
        public virtual void Stop(string[] args)
        {
            IsRunning = false;
            Console.WriteLine($"The {TypeName} has finished.");
        }

        /// <inheritdoc/>
        public virtual void Help(string[] args) =>
            HelpProcedure.Help(StandardCommands, Procedures, args);

        /// <summary>Gets cleaned values from the input string.</summary>
        /// <param name="input">The input string.</param>
        /// <returns>The cleaned values.</returns>
        protected virtual string[] GetInputParams(string input)
        {
            input = input
                .Replace("\t", "")
                .Replace("\r", "")
                .Replace("\n", "")
                .Replace("\u00A0", "")
                .Trim();

            while (input.IndexOf("  ") > -1)
            {
                input = input.Replace("  ", " ");
            }

            Console.WriteLine($"Cleaned input ->{input}<-"); // Debugging line to show the cleaned input
            var inputParams = input.Split(' ');
            return inputParams;
        }

        /// <summary>Gets the command name and arguments from the input string.</summary>
        /// <param name="input">The input string.</param>
        /// <param name="args">The arguments.</param>
        /// <returns>The command name.</returns>
        protected virtual string GetCommandName(string input, out string[] args)
        {
            var inputParts = GetInputParams(input);
            args = new string[inputParts.Length - 1];
            Array.Copy(inputParts, 1, args, 0, args.Length);
            return inputParts[0];
        }

        /// <summary>Gets the procedure by name, alias or index.</summary>
        /// <param name="input">The name, alias or index of the procedure.</param>
        /// <returns>The procedure, or null if not found.</returns>
        protected virtual Procedure GetProcedureByName(string input)
        {
            if (StandardCommands.TryGetValue(input, out var systemCommand)
                || int.TryParse(input, out int systemCmdIndex) && systemCmdIndex < 0
                && StandardCommands.TryGetValue(systemCmdIndex, out systemCommand))
            {
                return systemCommand;
            }
            else if (!(Procedures is null)
                && (Procedures.TryGetValue(input, out var selectedProcedure)
                || int.TryParse(input, out int index)
                && Procedures.TryGetValue(index, out selectedProcedure)))
            {
                return selectedProcedure;
            }
            else
            {
                Console.WriteLine($"The procedure '{input}' is not found.{Environment.NewLine}");
                return null;
            }
        }
    }
}