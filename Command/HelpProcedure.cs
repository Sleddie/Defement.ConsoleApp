using System;
using System.Diagnostics.CodeAnalysis;

namespace Defement.ConsoleApp.Command
{
    /// <summary>Represents a help system procedure.</summary>
    internal class HelpProcedure : SystemProcedure
    {
        /// <summary>Displays the help information for the app or the specified procedures.</summary>
        /// <param name="standardCommands">The standard commands dictionary.</param>
        /// <param name="procedures">The procedures dictionary.</param>
        /// <param name="args">The help procedure arguments.</param>
        public static void Help(
            ProcedureDictionary standardCommands,
            ProcedureDictionary procedures,
            params string[] args)
        {
            if (args is null || args.Length == 0)
            {
                Console.WriteLine($"{Environment.NewLine}\tPROCEDURES REFERENCE");

                if (!(standardCommands is null))
                {
                    Console.WriteLine($"{Environment.NewLine}System procedures:");
                    Console.WriteLine(standardCommands.ToString(true, showHidden: true));
                }

                if (!(procedures is null))
                {
                    Console.WriteLine($"{Environment.NewLine}App procedures:");
                    Console.WriteLine(procedures.ToString(true, showHidden: true));
                }
            }
            else if (args.Length == 1)
            {
                /// procedure.ToString(...);
                /// procedure.Description;
                /// procedure.Manual;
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
        [SetsRequiredMembers]
#endif
        public HelpProcedure(
            ProcedureDictionary standardCommands,
            ProcedureDictionary procedures)
            : base(
                  "Help",
                  0,
                  (a) => Help(standardCommands, procedures, a),
                  new[] { "?", "manual" },
                  "Displays the console app or a specified procedure reference.")
        { }
    }
}