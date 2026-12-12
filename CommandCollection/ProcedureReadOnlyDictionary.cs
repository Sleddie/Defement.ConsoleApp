using System.Collections;
using System.Collections.Generic;

namespace Defement.ConsoleApp.Command
{
    /// <summary>A read-only wrapper for a <see cref="ProcedureDictionary"/>.</summary>
    internal sealed class ProcedureReadOnlyDictionary : ProcedureDictionary, IReadOnlyDictionary<string, Procedure>, IDictionary<string, Procedure>
    {
        private readonly ProcedureDictionary Source;

        /// <summary>Initializes a new instance of the <see cref="ProcedureReadOnlyDictionary"/> class.</summary>
        /// <param name="source">The source dictionary to wrap.</param>
        public ProcedureReadOnlyDictionary(ProcedureDictionary source)
            : base()
        {
            Source = source;
        }

        /// <inheritdoc/>
        public override Procedure this[string key] => Source[key];

        /// <inheritdoc/>
        Procedure IDictionary<string, Procedure>.this[string key]
        {
            get => Source[key];
            set => ((IDictionary<string, Procedure>)Source)[key] = value;
        }

        /// <inheritdoc/>
        public override bool IsReadOnly => true;

        /// <inheritdoc/>
        public override ICollection<string> Keys => Source.Keys;

        /// <inheritdoc/>
        IEnumerable<string> IReadOnlyDictionary<string, Procedure>.Keys =>
            ((IReadOnlyDictionary<string, Procedure>)Source).Keys;

        /// <inheritdoc/>
        public override ICollection<Procedure> Values => Source.Values;

        /// <inheritdoc/>
        IEnumerable<Procedure> IReadOnlyDictionary<string, Procedure>.Values =>
            ((IReadOnlyDictionary<string, Procedure>)Source).Values;

        /// <inheritdoc/>
        public override int Count => Source.Count;

        /// <inheritdoc/>
        public override string ToString() => Source.ToString();

        /// <inheritdoc/>
        public override string ToString(bool includeAliases, bool showHidden) =>
            Source.ToString(includeAliases, showHidden);

        /// <inheritdoc/>
        public override string ToString(bool includeAliases, bool showHidden, string separator) =>
            Source.ToString(includeAliases, showHidden, separator);

        /// <inheritdoc/>
        public override bool ContainsKey(string key) => Source.ContainsKey(key);

        /// <inheritdoc/>
        public override bool ContainsIndex(int index) => Source.ContainsIndex(index);

        /// <inheritdoc/>
        public override bool Contains(KeyValuePair<string, Procedure> item) =>
            Source.Contains(item);

        /// <inheritdoc/>
        public override bool TryGetValue(string key, out Procedure value) =>
            Source.TryGetValue(key, out value);

        /// <inheritdoc/>
        public override bool TryGetValue(int index, out Procedure value) =>
            Source.TryGetValue(index, out value);

        /// <inheritdoc/>
        public override IEnumerator<Procedure> GetEnumerator() =>
            Source.GetEnumerator();

        /// <inheritdoc/>
        IEnumerator<KeyValuePair<string, Procedure>> IEnumerable<KeyValuePair<string, Procedure>>.GetEnumerator() =>
            ((IEnumerable<KeyValuePair<string, Procedure>>)Source).GetEnumerator();

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)Source).GetEnumerator();

        /// <inheritdoc/>
        public override void Add(string key, Procedure value) =>
            Source.Add(key, value);

        /// <inheritdoc/>
        void ICollection<KeyValuePair<string, Procedure>>.Add(KeyValuePair<string, Procedure> item) =>
            ((ICollection<KeyValuePair<string, Procedure>>)Source).Add(item);

        /// <inheritdoc/>
        bool ICollection<KeyValuePair<string, Procedure>>.Remove(KeyValuePair<string, Procedure> item) =>
            ((ICollection<KeyValuePair<string, Procedure>>)Source).Remove(item);

        /// <inheritdoc/>
        public override void Clear() => Source.Clear();

        /// <inheritdoc/>
        void ICollection<KeyValuePair<string, Procedure>>.CopyTo(KeyValuePair<string, Procedure>[] array, int arrayIndex) =>
            ((ICollection<KeyValuePair<string, Procedure>>)Source).CopyTo(array, arrayIndex);
    }
}