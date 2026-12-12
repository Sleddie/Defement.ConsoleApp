using System;
using System.Collections.Generic;

namespace Defement.ConsoleApp.Shell
{
    /// <summary>Represents a console application menu.</summary>
    public class MenuShell : TerminalShell
    {
        /// <summary>Initializes a new instance of the <see cref="MenuShell"/> shell.</summary>
        /// <param name="procedures">The procedures enumeration.</param>
        public MenuShell(IEnumerable<Procedure> procedures)
            : base(procedures) { }

        /// <inheritdoc/>
        public override string TypeName => nameof(MenuShell).Replace("Shell", "");

        /// <summary>Gets or sets a value indicating whether to show the menu options.</summary>
        private bool ToShowMenu { get; set; } = true;

        /// <inheritdoc/>
        public override void Run(string[] args)
        {
            base.Run(args);

            if (args is null || args.Length == 0)
            {
                while (IsRunning)
                {
                    if (ToShowMenu)
                    {
                        Console.WriteLine("Options:");
                        Procedures?.ToString();
                        Console.WriteLine();
                        ToShowMenu = false;
                    }

                    Console.Write($"Enter the procedure to execute (index, name or alias){Environment.NewLine}>");
                    string input = Console.ReadLine();

                    if (StandardCommands.TryGetValue(input, out var systemCommand)
                        || int.TryParse(input, out int systemCmdIndex) && systemCmdIndex < 0
                        && StandardCommands.TryGetValue(systemCmdIndex, out systemCommand))
                    {
                        systemCommand.Execute();
                    }
                    else if (!(Procedures is null)
                        && (Procedures.TryGetValue(input, out var selectedProcedure)
                        || int.TryParse(input, out int index)
                        && Procedures.TryGetValue(index, out selectedProcedure)))
                    {
                        selectedProcedure.Execute();
                    }
                    else
                    {
                        ToShowMenu = true;
                        Console.WriteLine($"The procedure '{input}' is not found.{Environment.NewLine}");
                    }
                }
            }
        }
    }
}