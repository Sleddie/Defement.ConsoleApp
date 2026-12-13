using System;
using System.Collections.Generic;

namespace Defement.ConsoleApp
{
    /// <summary>Represents a procedure that processes command-line arguments.</summary>
    /// <param name="args">The arguments for the procedure.</param>
    public delegate void ProcedureAction(string[] args);

    /// <summary>Represents a procedure information with a name, aliases, and an action to execute.</summary>
    public partial class Procedure
    {
        /// <summary>The name of the procedure.</summary>
        private protected string _name;
        /// <summary>The optional index of the procedure.</summary>
        private protected int? _index;
        /// <summary>The procedure action.</summary>
        private protected ProcedureAction _action;
        /// <summary>The aliases for the procedure.</summary>
        private protected string[] _aliases;

#if NET5_0_OR_GREATER
        /// <summary>Initializes a new instance of the <see cref="Procedure"/>.</summary>
        public Procedure() { }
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
        public Procedure(
            string name,
            ProcedureAction action,
            int? index = null,
            string[] aliases = null,
            string description = "",
            string manual = "",
            bool isHidden = false)
#if NET5_0_OR_GREATER
            : this()
#endif
        {
#if NET5_0_OR_GREATER
            Name = name;
            Index = index;
            Action = action;
            Aliases = aliases;
#else
            _name = CheckedName(name);
            _index = CheckedIndex(index);
            _action = CheckedAction(action);
            _aliases = CheckedAliases(aliases);
#endif
            Description = description ?? "";
            Manual = manual ?? "";
            IsHidden = isHidden;
        }

        /// <summary>Gets the name of the procedure.</summary>
        public
#if NET7_0_OR_GREATER
            required
#endif
            string Name
        {
            get => _name;
#if NET5_0_OR_GREATER
            init => _name = CheckedName(value);
#endif
        }

        /// <summary>Gets the optional index of the procedure.</summary>
        public
#if NET7_0_OR_GREATER
            required
#endif
            int? Index
        {
            get => _index;
#if NET5_0_OR_GREATER
            init => _index = CheckedIndex(value);
#endif
        }

        /// <summary>Gets the action to execute.</summary>
        public
#if NET7_0_OR_GREATER
            required
#endif
            ProcedureAction Action
        {
            get => _action;
#if NET5_0_OR_GREATER
            init => _action = CheckedAction(value);
#endif
        }

        /// <summary>Gets the aliases for the procedure.</summary>
        public
#if NET7_0_OR_GREATER
            required
#endif
            IEnumerable<string> Aliases
        {
            get => _aliases;
#if NET5_0_OR_GREATER
            init => _aliases = CheckedAliases(value);
#endif
        }

        /// <summary>Gets the short description of the procedure.</summary>
        public string Description
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Gets the full text of the procedure's manual.</summary>
        public string Manual
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Gets a value indicating whether the procedure is hidden.</summary>
        public bool IsHidden
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Returns a string that represents the current procedure.</summary>
        /// <returns>The string that represents the current procedure.</returns>
        public override string ToString() => ToString(false);

        /// <summary>Returns a string that represents the current procedure.</summary>
        /// <returns>The string that represents the current procedure.</returns>
        public string ToString(bool includeAliases)
        {
            string displayString = $"{Index}. {Name}";

            if (includeAliases)
            {
                displayString += $" ({string.Join(", ", Aliases)})";
            }

            return displayString;
        }

        /// <summary>Executes the action associated with the procedure.</summary>
        public void Execute(params string[] args) => Action(args);

        /// <summary>Checks if the provided key matches the procedure's name or any of its aliases.</summary>
        /// <param name="key">The key to check.</param>
        /// <returns><c>true</c> if the key matches the procedure's name or any of its aliases; otherwise, <c>false</c>.</returns>
        public bool CheckKey(string key)
        {
            if (string.Equals(key, Name, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            foreach (var alias in Aliases)
            {
                if (string.Equals(key, alias, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}