using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    /// <param name="ta">First sequence</param>
    /// <typeparam name="T">Iterable trait type</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Intersect two sequences comparing each value in the sequence and only the elements
        /// that match will be retained in the output.
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <param name="comparer">Bespoke comparer of keys</param>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>Lazy iterable sequence</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Intersect(LT.K<T, A> tb, IEqualityComparer<A> comparer) =>
            T.Intersect(comparer, ta, tb);
        
        /// <summary>
        /// Intersect two sequences comparing each value in the sequence and only the elements
        /// that match will be retained in the output.
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>Lazy iterable sequence</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Intersect(LT.K<T, A> tb) =>
            T.Intersect(ta, tb);
    }
 
    /// <param name="ta">First sequence</param>
    /// <typeparam name="EqA">Element equality trait</typeparam>
    /// <typeparam name="T">Iterable trait type</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<EqA, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where EqA : LT.Eq<A>
    {
        /// <summary>
        /// Intersect two sequences comparing each value in the sequence and only the elements
        /// that match will be retained in the output.
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>Lazy iterable sequence</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Intersect(LT.K<T, A> tb) =>
            T.Intersect<EqA, A>(ta, tb);
    }
}