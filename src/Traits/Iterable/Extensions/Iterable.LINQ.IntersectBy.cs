using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;
using static LanguageExt.Prelude;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    /// <param name="ta">First sequence</param>
    /// <typeparam name="Key">Key type</typeparam>
    /// <typeparam name="T">Iterable trait type</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<Key, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Intersect two sequences by mapping each value in the sequence to a key and only the elements
        /// that have a key in both sequences will be retained in the output.
        /// </summary>
        /// <param name="keySelector">Mapping from the element value to the key value</param>
        /// <param name="comparer">Bespoke comparer of keys</param>
        /// <param name="tb">Second sequence</param>
        /// <returns></returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> IntersectBy(LT.K<T, A> tb, Func<A, Key> keySelector, IEqualityComparer<Key> comparer) =>
            T.IntersectBy(keySelector, comparer, ta, tb);
        
    }

    /// <param name="ta">First sequence</param>
    /// <typeparam name="EqKey">Key equality trait type</typeparam>
    /// <typeparam name="Key">Key type</typeparam>
    /// <typeparam name="T">Iterable trait type</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<EqKey, Key, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where EqKey : LT.Eq<Key> 
    {
        /// <summary>
        /// Intersect two sequences by mapping each value in the sequence to a key and only the elements
        /// that have a key in both sequences will be retained in the output.
        /// </summary>
        /// <param name="keySelector">Mapping from the element value to the key value</param>
        /// <param name="tb">Second sequence</param>
        /// <returns></returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> IntersectBy(LT.K<T, A> tb, Func<A, Key> keySelector) =>
            T.IntersectBy(keySelector, LE.Eq.Comparer<EqKey, Key>(), ta, tb);
    }

    /// <param name="ta">First sequence</param>
    /// <typeparam name="Key">Key type</typeparam>
    /// <typeparam name="T">Iterable trait type</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<Key, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Intersect two sequences by mapping each value in the sequence to a key and only the elements
        /// that have a key in both sequences will be retained in the output.
        /// </summary>
        /// <param name="keySelector">Mapping from the element value to the key value</param>
        /// <param name="tb">Second sequence</param>
        /// <returns></returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> IntersectBy(LT.K<T, A> tb, Func<A, Key> keySelector) =>
            T.IntersectBy(keySelector, ta, tb);
    }
}