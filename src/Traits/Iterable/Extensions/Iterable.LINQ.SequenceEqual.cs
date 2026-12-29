using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Traits;
using LanguageExt.ClassInstances;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    /// <param name="ta">Iterable structure</param>
    /// <typeparam name="T">Type that implements the Iterable trait</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Compare two iterable sequences for equality
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <returns>True if the sequences are equal</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool SequenceEqual(LT.K<T, A> tb) =>
            T.SequenceEqual<EqDefault<A>, A>(ta, tb);

        /// <summary>
        /// Compare two iterable sequences for equality
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <param name="comparer">Bespoke element equality comparer</param>
        /// <returns>True if the sequences are equal</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool SequenceEqual(LT.K<T, A> tb, IEqualityComparer<A> comparer) =>
            T.SequenceEqual(ta, tb, comparer.Equals);

        /// <summary>
        /// Compare two iterable sequences for equality
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <param name="comparer">Bespoke element equality comparer</param>
        /// <returns>True if the sequences are equal</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool SequenceEqual(LT.K<T, A> tb, Func<A, A, bool> comparer)
        {
            var ia = T.Forward(ta);
            var ib = T.Forward(tb);
            while (true)
            {
                var fa = ia.TryRef(out var x);
                var fb = ib.TryRef(out var y);
                if (!fa && !fb) return true;
                if (!fa || !fb || !comparer(x, y)) return false;
            }
        }
    }

    /// <param name="ta">Iterable structure</param>
    /// <typeparam name="EqA">Type that implements the Eq trait</typeparam>
    /// <typeparam name="T">Type that implements the Iterable trait</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<EqA, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where EqA : LT.Eq<A>
    {
        /// <summary>
        /// Compare two iterable sequences for equality
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <returns>True if the sequences are equal</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool SequenceEqual(LT.K<T, A> tb) =>
            T.SequenceEqual(ta, tb, LE.Eq.Comparer<EqA, A>());
    }
}