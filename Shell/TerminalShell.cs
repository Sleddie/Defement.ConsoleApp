using System.Collections.Generic;

namespace Defement.ConsoleApp.Shell
{
    /// <summary>Represents a terminal (command-line) shell for console applications.</summary>
    public class TerminalShell : ConsoleAppShell
    {
        /// <summary>Initializes a new instance of the <see cref="TerminalShell"/> shell.</summary>
        /// <param name="procedures">The procedures enumeration.</param>
        public TerminalShell(IEnumerable<Procedure> procedures)
            : base(procedures) { }

        /// <inheritdoc/>
        public override string TypeName => nameof(TerminalShell).Replace("Shell", "");
    }
}