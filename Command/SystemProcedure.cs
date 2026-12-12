using System;

namespace Defement.ConsoleApp.Command
{
    /// <summary>Represents a standard command.</summary>
    internal class SystemProcedure : Procedure
    {
#if NET5_0_OR_GREATER
        /// <summary>Initializes a new instance of the <see cref="Procedure"/>.</summary>
        public SystemProcedure() : base() { }
#endif

        /// <summary>Initializes a new instance of the <see cref="Procedure"/>.</summary>
        /// <param name="name">The name of the procedure.</param>
        /// <param name="index">The index of the procedure.</param>
        /// <param name="action">The action executed by the procedure.</param>
        /// <param name="aliases">The aliases for the procedure.</param>
        /// <param name="description">The short description of the procedure.</param>
        /// <param name="manual">The full text of the procedure's manual.</param>
        /// <param name="isHidden">A value indicating whether the procedure is hidden.</param>
#if NET5_0_OR_GREATER
        [Obsolete("This constructor is obsolete. Use the constructor without parameters instead.")]
#endif
        public SystemProcedure(
            string name,
            int index,
            ProcedureAction action,
            string[] aliases = null,
            string description = "",
            string manual = "",
            bool isHidden = false)
#if NET5_0_OR_GREATER
            : this()
#else
            : base(
                  name,
                  action,
                  aliases: aliases,
                  description: description,
                  manual: manual,
                  isHidden: isHidden)
#endif
        {
            _index = index;
        }
    }
}