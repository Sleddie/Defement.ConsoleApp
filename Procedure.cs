using System;
using System.Collections.Generic;

namespace Defement.ConsoleApp
{
    /// <summary>Represents a procedure with a name, aliases, and an action to execute.</summary>
    public class Procedure
    {
#if NET5_0_OR_GREATER
        /// <summary>Initializes a new instance of the <see cref="Procedure"/>.</summary>
        public Procedure() { }
#endif

        /// <summary>Initializes a new instance of the <see cref="Procedure"/>.</summary>
        /// <param name="name">The name of the procedure.</param>
        /// <param name="index">The index of the procedure.</param>
        /// <param name="action">The action executed by the procedure.</param>
        /// <param name="isHidden">A value indicating whether the procedure is hidden.</param>
        /// <param name="aliases">The aliases for the procedure.</param>
#if NET5_0_OR_GREATER
        [Obsolete("This constructor is obsolete. Use the constructor without parameters instead.")]
#endif
        public Procedure(string name, uint index, Action action, bool isHidden = false, params string[] aliases)
#if NET5_0_OR_GREATER
            : this()
#endif
        {
            Name = name;
            Index = index;
            Aliases = aliases;
            Action = action;
            IsHidden = isHidden;
        }

        /// <summary>Gets the name of the procedure.</summary>
#if NET7_0_OR_GREATER
        public required
#else
        public
#endif
            string Name
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Gets the non-negative index of the procedure.</summary>
#if NET7_0_OR_GREATER
        public required
#else
        public
#endif
            uint Index
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Gets the aliases for the procedure.</summary>
#if NET7_0_OR_GREATER
        public required
#else
        public
#endif
            IEnumerable<string> Aliases
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Gets the action to execute.</summary>
#if NET7_0_OR_GREATER
        public required
#else
        public
#endif
            Action Action
        {
            get;
#if NET5_0_OR_GREATER
            init;
#endif
        }

        /// <summary>Gets a value indicating whether the procedure is hidden.</summary>
        public bool IsHidden { get; }

        /// <summary>Returns a string that represents the current procedure.</summary>
        /// <returns>The name of the current procedure.</returns>
        public override string ToString() => ToString(false);

        /// <summary>Returns a string that represents the current procedure.</summary>
        /// <returns>The name of the current procedure.</returns>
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
        public void Execute() => Action();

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