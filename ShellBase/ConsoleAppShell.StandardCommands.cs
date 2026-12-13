using Defement.ConsoleApp.Command;
using System.Collections.Generic;

namespace Defement.ConsoleApp
{
    public abstract partial class ConsoleAppShell
    {
        /// <summary>Gets the standard commands dictionary.</summary>
        protected virtual ProcedureDictionary InitializeStandardCommands()
        {
            var commands = new List<Procedure>()
            {
                InitializeRunProcedure(),
                InitializeStopProcedure()
            };
            _standardCommands = new ProcedureEditableDictionary(commands);
            return _standardCommands.AsReadOnly;
        }

        /// <summary>Initializes the shell running procedure info instance.</summary>
        /// <returns>The running procedure info instance.</returns>
        protected virtual Procedure InitializeRunProcedure()
        {
            string name = "Run";
            int index = -99;
            string[] aliases = new[] { "start", "begin", "go", "execute", "do" };
            string description = "Starts the shell or executes a specified procedure.";
            string manualText =
@"Run - executing standard procedure.
Without arguments it starts the console app shell.
With arguments is intented to execute the procedure that is specified as the first argument. The rest of the arguments are the arguments of the executing procedure.
For example 'run help run' will execute the Help-procedure, which will provide a reference for the Run-procedure.";
            return
#if NET5_0_OR_GREATER
                new SystemProcedure()
                {
                    Name = name,
                    Index = index,
                    Action = Run,
                    Aliases = aliases,
                    Description = description,
                    Manual = manualText
                };
#else
                new SystemProcedure(name, index, Run, aliases);
#endif
        }

        /// <summary>Initializes the shell stopping procedure info instance.</summary>
        /// <returns>The stopping procedure info instance.</returns>
        protected virtual Procedure InitializeStopProcedure()
        {
            string name = "Exit";
            int index = -90;
            string[] aliases = new[] { "end", "quit", "stop" };
            string description = "Stop the shell or a specified procedure.";
            string manualText =
@"Exit - stopping standard procedure.
Without arguments it stops the console app shell.";
            return
#if NET5_0_OR_GREATER
                new SystemProcedure()
                {
                    Name = name,
                    Index = index,
                    Action = Stop,
                    Aliases = aliases,
                    Description = description,
                    Manual = manualText
                };
#else
                new SystemProcedure(name, index, Stop, aliases);
#endif
        }

        /// <summary>Initializes the shell help procedure info instance.</summary>
        /// <returns>The helping procedure info instance.</returns>
        protected virtual Procedure InitializeHelpProcedure() =>
            new HelpProcedure(StandardCommands, Procedures);
        //{
        //    string name = "Help";
        //int index = 0;
        //string[] aliases = new[] { "?", "manual" };
        //    return
//#if NET5_0_OR_GREATER
        //        new SystemProcedure()
        //        {
        //            Name = name,
        //            Index = index,
        //            Action = Help,
        //            Aliases = aliases
        //        };
//#else
        //        new SystemProcedure(name, index, Help, aliases);
//#endif
        //}
    }
}