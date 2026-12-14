using Defement.ConsoleApp.Shell;
using System;

namespace Defement.ConsoleApp.Command
{
    /// <summary>Represents a help system procedure.</summary>
    internal class HelpProcedure : SystemProcedure
    {
        /// <summary>Displays the help information for the app or the specified procedures.</summary>
        /// <param name="shell">The instance of <see cref="IConsoleAppShell"/> type.</param>
        /// <param name="args">The help procedure arguments.</param>
        public static void Help(
            IConsoleAppShell shell,
            params string[] args)
        {
            if (shell is null)
            {
                Console.WriteLine("The shell instance is not provided or null.");
                return;
            }

            if (args is null || args.Length == 0)
            {
                Console.WriteLine($"{Environment.NewLine}\tPROCEDURES REFERENCE");

                if (!(shell.StandardCommands is null))
                {
                    Console.WriteLine($"{Environment.NewLine}System procedures:");
                    Console.WriteLine(shell.StandardCommands.ToString(true, showHidden: true));
                }

                if (!(shell.Procedures is null))
                {
                    Console.WriteLine($"{Environment.NewLine}App procedures:");
                    Console.WriteLine(shell.Procedures.ToString(true, showHidden: true));
                }
            }
            else if (args.Length == 1)
            {
                Procedure targetProcedure = shell.GetProcedureByInput(args[0]);

                if (targetProcedure is null)
                {
                    return;
                }

                Console.WriteLine($"{Environment.NewLine}\t{targetProcedure.Name.ToUpper()}");
                Console.WriteLine($"{Environment.NewLine}{targetProcedure.ToString(true)}");
                Console.WriteLine($"{Environment.NewLine}{targetProcedure.Description}");
                Console.WriteLine($"{Environment.NewLine}{targetProcedure.Manual}");
            }
            else
            {
                Console.WriteLine("Too much parameters. Help procedure can be called with one parameter or without parameters.");
            }

            Console.WriteLine();
        }

        /// <summary>Initializes a new instance of the <see cref="HelpProcedure"/>.</summary>
        /// <param name="standardCommands">The standard commands dictionary.</param>
        /// <param name="procedures">The procedures dictionary.</param>
#if NET7_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public HelpProcedure(
            IConsoleAppShell shell)
            : base(
                  "Help",
                  0,
                  (a) => Help(shell, a),
                  new[] { "?", "manual" },
                  "Displays the console app or a specified procedure reference.")
        { }
    }
}