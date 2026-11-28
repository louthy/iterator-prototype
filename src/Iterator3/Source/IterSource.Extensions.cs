using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3;

namespace IteratorPrototype;

public static class IterSourceExtensions
{
    extension<SELF, A>(IterSource<SELF, A> ta)
        where SELF : struct, IterSource<SELF, A>
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> ToIterator() =>
            SELF.ToIterator((SELF)ta);

        /// <summary>
        /// Get an enumerator for the source
        /// </summary>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Tr.IterableEnumerator<Iter, A> GetEnumerator() =>
            SELF.GetEnumerator((SELF)ta);

        /// <summary>
        /// Returns `true` if the iterable is empty, `false` otherwise. `Nil` is a unit-value that makes pattern-matching
        /// more declarative.
        /// </summary>
        /// <param name="nil">Nil</param>
        /// <returns>`true` if the iterable is empty, `false` otherwise</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool TryGetValue(out Nil nil) =>
            SELF.TryGetValue(out nil, (SELF)ta);

        /// <summary>
        /// Returns the first element of the iterable and the rest of the iterable in a `Cons` structure.
        /// </summary>
        /// <param name="cons">Cons structure containing head and tail values</param>
        /// <returns>`true` if it was possible to extract a head value.</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool TryGetValue(out Cons<A> cons) =>
            SELF.TryGetValue(out cons, (SELF)ta);

        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool TryGetValue(out A head, out Iter<A> tail) =>
            SELF.TryGetValue(out head, out tail, (SELF)ta);

        /// <summary>
        /// Functor map
        /// </summary>
        /// <param name="f">Mapping function</param>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Map<B>(Func<A, B> f) =>
            SELF.Map(f, (SELF)ta);

        /// <summary>
        /// Functor map
        /// </summary>
        /// <param name="f">Mapping function</param>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Select<B>(Func<A, B> f) =>
            SELF.Map(f, (SELF)ta);

        /// <summary>
        /// Monad bind
        /// </summary>
        /// <param name="f">Bind function</param>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Bind<B>(Func<A, Iter<B>> f) =>
            SELF.Bind(f, (SELF)ta);

        /// <summary>
        /// Monad bind followed by a projection function
        /// </summary>
        /// <param name="bind">Bind function</param>
        /// <param name="project">Projection function</param>
        /// <typeparam name="B">Intermediate element type</typeparam>
        /// <typeparam name="C">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<C> SelectMany<B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project) =>
            SELF.SelectMany(bind, project, (SELF)ta);

        /// <summary>
        /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
        /// </summary>
        /// <param name="f">Predicate function</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Filter(Func<A, bool> f) =>
            SELF.Filter(f, (SELF)ta);

        /// <summary>
        /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
        /// </summary>
        /// <param name="f">Predicate function</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Where(Func<A, bool> f) =>
            SELF.Where(f, (SELF)ta);

        /// <summary>
        /// Allow values through the iterator if they return `Some` when passed to the choice function provided.
        /// </summary>
        /// <param name="f">Choice function</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Choose<B>(Func<A, LE.Option<B>> f) =>
            SELF.Choose(f, (SELF)ta);

        /// <summary>
        /// Cast the values in the iterator to another type. If the cast succeeds, the value will yield, otherwise
        /// the value will be dropped. 
        /// </summary>
        /// <typeparam name="B">Type to cast the values to</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Cast<B>() =>
            SELF.Cast<B>((SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Distinct(ReadOnlySpan<A> seen) =>
            SELF.Distinct(seen, (SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Distinct<EqA>(ReadOnlySpan<A> seen)
            where EqA : LT.Eq<A> =>
            SELF.Distinct<EqA>(seen, (SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> DistinctBy<Key>(Func<A, Key> key, ReadOnlySpan<Key> seen) =>
            SELF.DistinctBy(key, seen, (SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> DistinctBy<EqKey, Key>(Func<A, Key> key, ReadOnlySpan<Key> seen)
            where EqKey : LT.Eq<Key> =>
            SELF.DistinctBy<EqKey, Key>(key, seen, (SELF)ta);
    }

    extension<SELF>(IterSource<SELF> ta)
        where SELF : struct, IterSource<SELF>
    {
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> ToIterator<A>() =>
            SELF.ToIterator<A>((SELF)ta);

        /// <summary>
        /// Returns `true` if the iterable is empty, `false` otherwise. `Nil` is a unit-value that makes pattern-matching
        /// more declarative.
        /// </summary>
        /// <param name="nil">Nil</param>
        /// <returns>`true` if the iterable is empty, `false` otherwise</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool TryGetValue<A>(out Nil nil) =>
            SELF.TryGetValue<A>(out nil, (SELF)ta);

        /// <summary>
        /// Returns the first element of the iterable and the rest of the iterable in a `Cons` structure.
        /// </summary>
        /// <param name="cons">Cons structure containing head and tail values</param>
        /// <returns>`true` if it was possible to extract a head value.</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool TryGetValue<A>(out Cons<A> cons) =>
            SELF.TryGetValue(out cons, (SELF)ta);

        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public bool TryGetValue<A>(out A head, out Iter<A> tail) =>
            SELF.TryGetValue(out head, out tail, (SELF)ta);

        /// <summary>
        /// Functor map
        /// </summary>
        /// <param name="f">Mapping function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Map<A, B>(Func<A, B> f) =>
            SELF.Map(f, (SELF)ta);

        /// <summary>
        /// Functor map
        /// </summary>
        /// <param name="f">Mapping function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Select<A, B>(Func<A, B> f) =>
            SELF.Map(f, (SELF)ta);

        /// <summary>
        /// Monad bind
        /// </summary>
        /// <param name="f">Bind function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Bind<A, B>(Func<A, Iter<B>> f) =>
            SELF.Bind(f, (SELF)ta);

        /// <summary>
        /// Monad bind
        /// </summary>
        /// <param name="f">Bind function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <typeparam name="B">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> SelectMany<A, B>(Func<A, Iter<B>> f) =>
            SELF.Bind(f, (SELF)ta);

        /// <summary>
        /// Monad bind followed by a projection function
        /// </summary>
        /// <param name="bind">Bind function</param>
        /// <param name="project">Projection function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <typeparam name="B">Intermediate element type</typeparam>
        /// <typeparam name="C">Resulting element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<C> SelectMany<A, B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project) =>
            SELF.SelectMany(bind, project, (SELF)ta);

        /// <summary>
        /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
        /// </summary>
        /// <param name="f">Predicate function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Filter<A>(Func<A, bool> f) =>
            SELF.Filter(f, (SELF)ta);

        /// <summary>
        /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
        /// </summary>
        /// <param name="f">Predicate function</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Where<A>(Func<A, bool> f) =>
            SELF.Where(f, (SELF)ta);

        /// <summary>
        /// Allow values through the iterator if they return `Some` when passed to the choice function provided.
        /// </summary>
        /// <param name="f">Choice function</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Choose<A, B>(Func<A, LE.Option<B>> f) =>
            SELF.Choose(f, (SELF)ta);

        /// <summary>
        /// Cast the values in the iterator to another type. If the cast succeeds, the value will yield, otherwise
        /// the value will be dropped. 
        /// </summary>
        /// <typeparam name="A">Source element type</typeparam>
        /// <typeparam name="B">Type to cast the values to</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<B> Cast<A, B>() =>
            SELF.Cast<A, B>((SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <typeparam name="A">Source element type</typeparam>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Distinct<A>(ReadOnlySpan<A> seen) =>
            SELF.Distinct(seen, (SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> Distinct<EqA, A>(ReadOnlySpan<A> seen)
            where EqA : LT.Eq<A> =>
            SELF.Distinct<EqA, A>(seen, (SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> DistinctBy<Key, A>(Func<A, Key> key, ReadOnlySpan<Key> seen) =>
            SELF.DistinctBy(key, seen, (SELF)ta);

        /// <summary>
        /// Return a range with duplicate elements removed.
        /// </summary>
        /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
        /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
        /// <returns>Projected lazy iterator</returns>
        [Pure]
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> DistinctBy<EqKey, Key, A>(Func<A, Key> key, ReadOnlySpan<Key> seen)
            where EqKey : LT.Eq<Key> =>
            SELF.DistinctBy<EqKey, Key, A>(key, seen, (SELF)ta);
    }
}