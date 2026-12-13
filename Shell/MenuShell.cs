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
            if (args is null || args.Length == 0)
            {
                base.Run(args);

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
                    InputAndRun();
                }
            }
            else
            {
                base.Run(args);
            }
        }
    }
}