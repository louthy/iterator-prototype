using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;
using LanguageExt.ClassInstances;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    /// <param name="ta">First sequence</param>
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Compare two iterable sequences for equality
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <typeparam name="A">Element type</typeparam>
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
        /// <typeparam name="A">Element type</typeparam>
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
        /// <typeparam name="A">Element type</typeparam>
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

    extension<EqA, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where EqA : LT.Eq<A>
    {
        /// <summary>
        /// Compare two iterable sequences for equality
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <typeparam name="EqA">Element type equality trait</typeparam>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>True if the sequences are equal</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool SequenceEqual(LT.K<T, A> tb) =>
            T.SequenceEqual(ta, tb, LE.Eq.Comparer<EqA, A>());
    }
}