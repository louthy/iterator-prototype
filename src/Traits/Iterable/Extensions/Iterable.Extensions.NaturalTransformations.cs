using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Traits;
using LanguageExt.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    /// <param name="ta">Iterable structure</param>
    /// <typeparam name="T">Type that implements the Iterable trait</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<T, A>(K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Bounce the iterable to a span
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public ReadOnlySpan<A> AsSpan() =>
            T.AsSpan(ta);

        /// <summary>
        /// Bounce the iterable to an array
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public A[] ToArray() =>
            T.ToArray(ta);

        /// <summary>
        /// Bounce the iterable to an array
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Arr<A> ToArr() =>
            T.ToArr(ta);

        /// <summary>
        /// Get an enumerable from the iterable 
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public IEnumerable<A> AsEnumerable() =>
            T.AsEnumerable(ta);

        /// <summary>
        /// Convert to a queryable 
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public IQueryable<A> AsQueryable() =>
            // NOTE TO FUTURE ME: Don't delete this thinking it isn't required!
            // NOTE FROM FUTURE ME: Next time you leave a message for your future self, explain your reasoning.
            T.AsEnumerable(ta).AsQueryable();    

        /// <summary>
        /// Get an enumerator for the iterable 
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public IterableEnumerator<T, A> GetEnumerator() =>
            T.GetEnumerator(ta);
    }
}