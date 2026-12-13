using System;
using System.Collections.Generic;

namespace Defement.ConsoleApp.Command
{
    internal sealed class ProcedureEditableDictionary : ProcedureDictionary, IDictionary<string, Procedure>
    {
        public ProcedureEditableDictionary(IEnumerable<Procedure> source)
            : base(source)
        {
            AsReadOnly = new ProcedureReadOnlyDictionary(this);
        }

        public ProcedureDictionary AsReadOnly { get; }

        /// <inheritdoc/>
        Procedure IDictionary<string, Procedure>.this[string key]
        {
            get => base[key];
            set => ProcedureByAliasDictionary[key] = value;
        }

        /// <inheritdoc/>
        public override bool IsReadOnly => false;

        /// <summary>Adds a procedure to the dictionary.</summary>
        /// <param name="procedure">The procedure to add.</param>
        public void Add(Procedure procedure) => AddProcedure(procedure);

        /// <summary>Adds a procedure with the specified key.</summary>
        /// <param name="key">The key to associate with the procedure.</param>
        /// <param name="value">The procedure to add.</param>
        public override void Add(string key, Procedure value)
        {
            Add(value);
            ProcedureByAliasDictionary.Add(key, value);
        }

        /// <summary>Adds the specified key/value pair.</summary>
        /// <param name="item">The key/value pair to add.</param>
        void ICollection<KeyValuePair<string, Procedure>>.Add(KeyValuePair<string, Procedure> item) =>
            Add(item.Key, item.Value);

        /// <summary>Determines whether the dictionary contains the specified key/value pair.</summary>
        /// <param name="procedure">The procedure to locate.</param>
        /// <returns><c>true</c> if the dictionary contains the procedure; otherwise, <c>false</c>.</returns>
        public bool Remove(Procedure procedure) => RemoveProcedure(procedure);

        /// <summary>Removes the procedure with the specified key.</summary>
        /// <param name="key">The key of the procedure to remove.</param>
        /// <returns><c>true</c> if the procedure was removed; otherwise, <c>false</c>.</returns>
        public override bool Remove(string key) =>
            ProcedureByAliasDictionary.Remove(key);

        /// <summary>Removes the specified key/value pair.</summary>
        /// <param name="item">The key/value pair to remove.</param>
        /// <returns><c>true</c> if the key/value pair was removed; otherwise, <c>false</c>.</returns>
        bool ICollection<KeyValuePair<string, Procedure>>.Remove(KeyValuePair<string, Procedure> item)
        {
            if (!ProcedureByAliasDictionary.TryGetValue(item.Key, out Procedure targetProcedure))
            {
                return false;
            }

            if (!item.Value.Equals(targetProcedure))
            {
                return false;
            }

            return ProcedureByAliasDictionary.Remove(item.Key);
        }

        /// <summary>Clears the dictionary.</summary>
        public override void Clear()
        {
            DistinctProcedureDictionary.Clear();
            ProcedureByAliasDictionary.Clear();
        }
    }
}