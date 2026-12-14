using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Defement.ConsoleApp
{
    public partial class Procedure
    {
        /// <summary>Returns the validated name or throws an exception.</summary>
        /// <param name="name">The name to validate.</param>
        /// <returns>The validated name.</returns>
        /// <exception cref="ArgumentException">Thrown when the name is null or whitespace or contains invalid characters.</exception>
        protected static string CheckedName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(Name), "The procedure name cannot be null or whitespace.");
            }
            else if (!Regex.IsMatch(name, @"\A[a-zA-Zа-яА-ЯёЁ0-9_?!*\-]+\z"))
            {
                throw new ArgumentException("Invalid character in the procedure name.", nameof(Name));
            }

            return name;
        }

        /// <summary>Returns the validated index (or null) or throws an exception.</summary>
        /// <param name="index">The index to check.</param>
        /// <returns>The valid index or null.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the index is not null and is less than or equal to 0.</exception>
        protected static int? CheckedIndex(int? index)
        {
            if (!(index is null) && index <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Index),
                    "Index must be a positive integer! Negative indices are reserved.");
            }

            return index;
        }

        /// <summary>Validates a procedure action and provides a no-operation action when it is null.</summary>
        /// <param name="action">The procedure action to validate.</param>
        /// <returns>The supplied action, or a no-operation action when action is null.</returns>
        protected static ProcedureAction CheckedAction(ProcedureAction action)
        {
            if (action is null)
            {
                //throw new ArgumentNullException(nameof(Action), "The procedure action cannot be null.");
                return (a) => { };
            }

            return action;
        }

        /// <summary>Returns the validated aliases or throws an exception.</summary>
        /// <param name="aliases">The aliases array to validate.</param>
        /// <returns>A copy of the array of the validated aliases, or an empty array if null.</returns>
        /// <exception cref="ArgumentException">Thrown when at least one alias is null or whitespace or contains invalid characters.</exception>
        protected static string[] CheckedAliases(IEnumerable<string> aliases)
        {
            if (aliases is null)
            {
                return new string[0];
            }

            foreach (string alias in aliases)
            {
                if (string.IsNullOrWhiteSpace(alias))
                {
                    throw new ArgumentNullException(nameof(Aliases), "The procedure alias cannot be null or whitespace.");
                }
                else if (!Regex.IsMatch(alias, @"\A[a-zA-Zа-яА-ЯёЁ0-9_?!*+@$%&\-\#]+\z"))
                {
                    throw new ArgumentException("Invalid character in one of the procedure aliases.", nameof(Aliases));
                }
            }

            return aliases.ToArray();
        }
    }
}