using System;
using System.Collections;
using System.Collections.Generic;

namespace Defement.ConsoleApp
{
    /// <summary>Represents a console application menu.</summary>
    public class MenuShell : TerminalShell
    {
        /// <summary>Initializes a new instance of the <see cref="MenuShell"/> shell.</summary>
        /// <param name="procedures">The procedures dictionary.</param>
        public MenuShell(ProcedureDictionary procedures)
        {
            Procedures = procedures;
            ControlProcedures = GetControlProcedures();
            IsRunning = false;
        }

        /// <inheritdoc/>
        public string TypeName => nameof(MenuShell);

        /// <inheritdoc/>
        public ProcedureDictionary Procedures { get; }

        private ProcedureDictionary ControlProcedures { get; }

        /// <inheritdoc/>
        public bool IsRunning { get; private set; }

        /// <inheritdoc/>
        public void Run()
        {
            IsRunning = true;

            while (IsRunning)
            {
                Console.WriteLine("Procedures menu:");
                Procedures?.ToString();
                Console.WriteLine();
                Console.Write($"Enter the procedure to execute (index, name or alias){Environment.NewLine}>");
                string input = Console.ReadLine();

                if (ControlProcedures.TryGetValue(input, out var controlProcedure)
                    || int.TryParse(input, out int controlProcIndex) && controlProcIndex < 0
                    && uint.TryParse((-controlProcIndex).ToString(), out uint controlProcAbsIndex)
                    && ControlProcedures.TryGetValue(controlProcAbsIndex, out controlProcedure))
                {
                    controlProcedure.Execute();
                }
                else if (!(Procedures is null)
                    && (Procedures.TryGetValue(input, out var selectedProcedure)
                    || uint.TryParse(input, out uint index)
                    && Procedures.TryGetValue(index, out selectedProcedure)))
                {
                    selectedProcedure.Execute();
                }
                else
                {
                    Console.WriteLine($"Procedure '{input}' not found.");
                }
            }

            IsRunning = false;
        }

        private string GetCommandName(string input, out string[] args)
        {
            input = input.Trim();
            throw new NotImplementedException();
        }

        private ProcedureDictionary GetControlProcedures()
        {
            var procedures = new List<Procedure>
            {
                InitializeHelpProcedure(),
                InitializeExitProcedure()
            };
            return new ProcedureDictionary(procedures);
        }

        public Procedure InitializeHelpProcedure() =>
#if NET5_0_OR_GREATER
            new()
            {
                Name = "Help",
                Index = 1,
                Action = Help,
                Aliases = new[] { "?", "manual" }
            };
#else
            new Procedure("Help", 1, Help, new[] { "?", "manual" });
#endif

        public Procedure InitializeExitProcedure() =>
#if NET5_0_OR_GREATER
            new()
            {
                Name = "Exit",
                Index = 90,
                Action = Exit,
                Aliases = new[] { "end" }
            };
#else
            new Procedure("Exit", 90, Exit, new[] { "end" });
#endif

        private void Help(string[] args)
        {
            Console.WriteLine("\tPROCEDURES HANDBOOK");

            if (!(ControlProcedures is null))
            {
                Console.WriteLine("System procedures:");

                foreach (Procedure procedure in ControlProcedures)
                {
                    Console.WriteLine($"-{procedure.ToString(true)}");
                }
            }

            if (!(Procedures is null))
            {
                Console.WriteLine("Standard procedures:");

                foreach (Procedure procedure in Procedures)
                {
                    Console.WriteLine(procedure.ToString(true));
                }
            }
        }

        private void Exit(string[] args)
        {
            IsRunning = false;
            Console.WriteLine("Exiting the menu...");
        }
    }
}
