using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Defement.ConsoleApp.Command
{
    /// <summary>Represents a read-only dictionary of procedures.</summary>
    public class ProcedureDictionary
        : IReadOnlyDictionary<string, Procedure>, IDictionary<string, Procedure>, IEnumerable<Procedure>
    {
        /// <summary>Initializes a new instance of the <see cref="ProcedureDictionary"/>.</summary>
        /// <param name="source">The source collection of procedures represented with a enumerable of <see cref="Procedure"/> instances.</param>
        public ProcedureDictionary(IEnumerable<Procedure> source)
        {
            DistinctProcedureDictionary = new Dictionary<int, Procedure>();
            ProcedureByAliasDictionary =
                new Dictionary<string, Procedure>(StringComparer.OrdinalIgnoreCase);

            if (source is null || !source.Any())
            {
                return;
            }

            foreach (var procedure in source)
            {
                AddProcedure(procedure);
            }
        }

        /// <summary>Initializes a default (empty) instance of the <see cref="ProcedureDictionary"/>.</summary>
        private protected ProcedureDictionary()
        {
            DistinctProcedureDictionary = new Dictionary<int, Procedure>();
            ProcedureByAliasDictionary =
                new Dictionary<string, Procedure>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>The distinct procedures dictionary.</summary>
        private protected Dictionary<int, Procedure> DistinctProcedureDictionary { get; }

        /// <summary>The procedures dictionary for each name or alias.</summary>
        private protected Dictionary<string, Procedure> ProcedureByAliasDictionary { get; }

        /// <summary>Gets the procedure associated with the specified name or alias.</summary>
        public virtual Procedure this[string key] => ProcedureByAliasDictionary[key];

        /// <summary>Gets the procedure associated with the specified index.</summary>
        /// <param name="key">The name or alias of the procedure to get.</param>
        /// <returns>The <see cref="Procedure"/> instance associated with the specified name or alias.</returns>
        Procedure IDictionary<string, Procedure>.this[string key]
        {
            get => this[key];
            set => throw new NotSupportedException("The procedure dictionary is read-only.");
        }

        /// <summary>Gets a value indicating whether the dictionary is read-only.</summary>
        public virtual bool IsReadOnly => true;

        /// <summary>Gets the collection of the procedures names and aliases in the dictionary.</summary>
        public virtual ICollection<string> Keys => ProcedureByAliasDictionary.Keys;

        /// <summary>Gets the collection of the procedures names and aliases in the dictionary.</summary>
        IEnumerable<string> IReadOnlyDictionary<string, Procedure>.Keys => Keys;

        /// <summary>Gets the collection of distinct procedures in the dictionary.</summary>
        public virtual ICollection<Procedure> Values => DistinctProcedureDictionary.Values;

        /// <summary>Gets the collection of distinct procedures in the dictionary.</summary>
        IEnumerable<Procedure> IReadOnlyDictionary<string, Procedure>.Values => Values;

        /// <summary>Gets the number of distinct procedures in the dictionary.</summary>
        public virtual int Count => DistinctProcedureDictionary.Count;

        /// <summary>Returns a string that represents the procedures dictionary.</summary>
        /// <returns>A string that represents the procedures dictionary.</returns>
        public override string ToString() => ToString(false);

        /// <summary>Returns a string that represents the procedures dictionary.</summary>
        /// <param name="includeAliases">A value indicating whether to include aliases in the string representation.</param>
        /// <param name="showHidden">A value indicating whether to include hidden procedures in the string representation.</param>
        /// <returns>A string that represents the procedures dictionary.</returns>
        public virtual string ToString(bool includeAliases, bool showHidden = false) =>
            ToString(includeAliases, showHidden, Environment.NewLine);

        /// <summary>Returns a string that represents the procedures dictionary.</summary>
        /// <param name="includeAliases">A value indicating whether to include aliases in the string representation.</param>
        /// <param name="showHidden">A value indicating whether to include hidden procedures in the string representation.</param>
        /// <param name="separator">A string to use as a separator between procedure representations.</param>
        /// <returns>A string that represents the procedures dictionary.</returns>
        public virtual string ToString(bool includeAliases, bool showHidden, string separator) =>
            string.Join(
                separator,
                DistinctProcedureDictionary.Values
                    .Where(p => showHidden || !p.IsHidden)
                    .Select(p => p.ToString(includeAliases)));

        /// <summary>Determines whether the dictionary contains a procedure with the specified name or alias.</summary>
        /// <param name="key">The name or alias of the procedure to check.</param>
        /// <returns><c>true</c> if the dictionary contains a procedure with the specified name or alias; otherwise, <c>false</c>.</returns>
        public virtual bool ContainsKey(string key) =>
            ProcedureByAliasDictionary.ContainsKey(key);

        /// <summary>Determines whether the dictionary contains a procedure with the specified index.</summary>
        /// <param name="index">The index of the procedure to check.</param>
        /// <returns><c>true</c> if the dictionary contains a procedure with the specified index; otherwise, <c>false</c>.</returns>
        public virtual bool ContainsIndex(int index) =>
            DistinctProcedureDictionary.ContainsKey(index);

        /// <summary>Determines whether the dictionary contains the specified key/value pair.</summary>
        /// <param name="item">The key/value pair to check.</param>
        /// <returns><c>true</c> if the dictionary contains the specified key/value pair; otherwise, <c>false</c>.</returns>
        public virtual bool Contains(KeyValuePair<string, Procedure> item) =>
            ProcedureByAliasDictionary.Any(kvp => kvp.Key.Equals(item.Key) && kvp.Value.Equals(item.Value));

        /// <summary>Attempts to get the procedure associated with the specified name or alias.</summary>
        /// <param name="key">The name or alias of the procedure to get.</param>
        /// <param name="value">The target procedure, if the name or alias is found; otherwise, <c>null</c>.</param>
        /// <returns><c>true</c> if the dictionary contains a procedure with the specified name or alias; otherwise, <c>false</c>.</returns>
        public virtual bool TryGetValue(string key, out Procedure value) =>
            ProcedureByAliasDictionary.TryGetValue(key, out value);

        /// <summary>Attempts to get the procedure associated with the specified index.</summary>
        /// <param name="index">The index of the procedure to get.</param>
        /// <param name="value">The target procedure, if the index is found; otherwise, <c>null</c>.</param>
        /// <returns><c>true</c> if the dictionary contains a procedure with the specified index; otherwise, <c>false</c>.</returns>
        public virtual bool TryGetValue(int index, out Procedure value) =>
            DistinctProcedureDictionary.TryGetValue(index, out value);

        /// <summary>Returns an enumerator that iterates through the collection of distinct procedures.</summary>
        /// <returns>An enumerator that can be used to iterate through the collection.</returns>
        public virtual IEnumerator<Procedure> GetEnumerator() =>
            DistinctProcedureDictionary.Values.GetEnumerator();

        /// <summary>Returns an enumerator that iterates through the collection of pairs of names (or aliases) and procedures.</summary>
        /// <returns>An enumerator that can be used to iterate through the collection.</returns>
        IEnumerator<KeyValuePair<string, Procedure>> IEnumerable<KeyValuePair<string, Procedure>>.GetEnumerator() =>
            ProcedureByAliasDictionary.GetEnumerator();

        /// <summary>Returns an enumerator that iterates through the collection of pairs of names and procedures.</summary>
        /// <returns>An enumerator that can be used to iterate through the collection.</returns>
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>Adds a procedure to the dictionary.</summary>
        /// <param name="procedure">The procedure to add.</param>
        private protected void AddProcedure(Procedure procedure)
        {
            if (!(procedure.Index is null))
            {
                DistinctProcedureDictionary[procedure.Index.Value] = procedure;
            }

            ProcedureByAliasDictionary[procedure.Name] = procedure;

            foreach (var alias in procedure.Aliases)
            {
                ProcedureByAliasDictionary[alias] = procedure;
            }
        }

        /// <summary>Adding procedures is NOT SUPPORTED.</summary>
        public virtual void Add(string key, Procedure value) =>
            throw new NotSupportedException("Adding procedures is not supported. The procedure dictionary is read-only.");

        /// <summary>Adding procedures is NOT SUPPORTED.</summary>
        void ICollection<KeyValuePair<string, Procedure>>.Add(KeyValuePair<string, Procedure> item) =>
            throw new NotSupportedException("Adding procedures is not supported. The procedure dictionary is read-only.");

        private protected bool RemoveProcedure(Procedure procedure)
        {
            if (!(procedure.Index is null))
            {
                DistinctProcedureDictionary.Remove(procedure.Index.Value);
            }

            bool isRemoved = ProcedureByAliasDictionary.Remove(procedure.Name);

            foreach (var alias in procedure.Aliases)
            {
                ProcedureByAliasDictionary.Remove(alias);
            }

            return isRemoved;
        }

        /// <summary>Removing procedures is NOT SUPPORTED.</summary>
        public virtual bool Remove(string key) =>
            throw new NotSupportedException("Removing procedures is not supported. The procedure dictionary is read-only.");

        /// <summary>Removing procedures is NOT SUPPORTED.</summary>
        bool ICollection<KeyValuePair<string, Procedure>>.Remove(KeyValuePair<string, Procedure> item) =>
            throw new NotSupportedException("Removing procedures is not supported. The procedure dictionary is read-only.");

        /// <summary>Clearing the dictionary is NOT SUPPORTED.</summary>
        public virtual void Clear() =>
            throw new NotSupportedException("Clearing the procedure dictionary is not supported. The procedure dictionary is read-only.");

        /// <summary>Copies the key/value pairs to a compatible one-dimensional array, starting at the specified index.</summary>
        /// <param name="array">The one-dimensional array that receives the copied key/value pairs.</param>
        /// <param name="arrayIndex">The zero-based index in <paramref name="array"/> at which copying begins.</param>
        void ICollection<KeyValuePair<string, Procedure>>.CopyTo(KeyValuePair<string, Procedure>[] array, int arrayIndex) =>
            ((ICollection<KeyValuePair<string, Procedure>>)ProcedureByAliasDictionary).CopyTo(array, arrayIndex);
    }
}