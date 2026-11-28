using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

namespace IteratorPrototype.Iterator3;

public interface IterSource<SELF, A>
    where SELF : struct, IterSource<SELF, A>
{
    /// <summary>
    /// Get a concrete iterator from the abstract IterSource
    /// </summary>
    /// <param name="source">Iterator source</param>
    /// <returns>Iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static abstract Iter<A> ToIterator(in SELF source); 
        
    /// <summary>
    /// Get an enumerator for the source
    /// </summary>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Tr.IterableEnumerator<Iter, A> GetEnumerator(in SELF ta) =>
        new (SELF.ToIterator(in ta));
    
    /// <summary>
    /// Returns `true` if the iterable is empty, `false` otherwise. `Nil` is a unit-value that makes pattern-matching
    /// more declarative.
    /// </summary>
    /// <param name="nil">Nil</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>`true` if the iterable is empty, `false` otherwise</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual bool TryGetValue(out Nil nil, in SELF ta) =>
        SELF.ToIterator(in ta).TryGetValue(out nil);

    /// <summary>
    /// Returns the first element of the iterable and the rest of the iterable in a `Cons` structure.
    /// </summary>
    /// <param name="cons">Cons structure containing head and tail values</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>`true` if it was possible to extract a head value.</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual bool TryGetValue(out Cons<A> cons, in SELF ta) =>
        SELF.ToIterator(in ta).TryGetValue(out cons);
    
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual bool TryGetValue(out A head, out Iter<A> tail, in SELF ta) =>
        SELF.ToIterator(in ta).TryGetValue(out  head, out tail);

    /// <summary>
    /// Functor map
    /// </summary>
    /// <param name="f">Mapping function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Map<B>(Func<A, B> f, in SELF ta) =>
        SELF.ToIterator(in ta).Map(f);

    /// <summary>
    /// Functor map
    /// </summary>
    /// <param name="f">Mapping function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Select<B>(Func<A, B> f, in SELF ta) =>
        SELF.ToIterator(in ta).Map(f);

    /// <summary>
    /// Monad bind
    /// </summary>
    /// <param name="f">Bind function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Bind<B>(Func<A, Iter<B>> f, in SELF ta) =>
        SELF.ToIterator(in ta).Bind(f);

    /// <summary>
    /// Monad bind followed by a projection function
    /// </summary>
    /// <param name="bind">Bind function</param>
    /// <param name="project">Projection function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="B">Intermediate element type</typeparam>
    /// <typeparam name="C">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<C> SelectMany<B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project, in SELF ta) =>
        SELF.ToIterator(in ta).SelectMany(bind, project);

    /// <summary>
    /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
    /// </summary>
    /// <param name="f">Predicate function</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Filter(Func<A, bool> f, in SELF ta) =>
        SELF.ToIterator(in ta).Filter(f);

    /// <summary>
    /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
    /// </summary>
    /// <param name="f">Predicate function</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Where(Func<A, bool> f, in SELF ta) =>
        SELF.ToIterator(in ta).Where(f);

    /// <summary>
    /// Allow values through the iterator if they return `Some` when passed to the choice function provided.
    /// </summary>
    /// <param name="f">Choice function</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Choose<B>(Func<A, LE.Option<B>> f, in SELF ta) =>
        SELF.ToIterator(in ta).Choose(f);

    /// <summary>
    /// Cast the values in the iterator to another type. If the cast succeeds, the value will yield, otherwise
    /// the value will be dropped. 
    /// </summary>
    /// <typeparam name="B">Type to cast the values to</typeparam>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Cast<B>(in SELF ta) =>
        SELF.ToIterator(in ta).Cast<B>();

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Distinct(ReadOnlySpan<A> seen, in SELF ta) =>
        SELF.ToIterator(in ta).Distinct(seen);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Distinct<EqA>(ReadOnlySpan<A> seen, in SELF ta)
        where EqA : LT.Eq<A> =>
        SELF.ToIterator(in ta).Distinct<EqA>(seen);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> DistinctBy<Key>(Func<A, Key> key, ReadOnlySpan<Key> seen, in SELF ta) =>
        SELF.ToIterator(in ta).DistinctBy(key, seen);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> DistinctBy<EqKey, Key>(Func<A, Key> key, ReadOnlySpan<Key> seen, in SELF ta)
        where EqKey : LT.Eq<Key> =>
        SELF.ToIterator(in ta).DistinctBy<EqKey, Key>(key, seen);
}

public interface IterSource<SELF>
    where SELF : struct, IterSource<SELF>
{
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static abstract Iter<A> ToIterator<A>(in SELF action);
    
    /// <summary>
    /// Returns `true` if the iterable is empty, `false` otherwise. `Nil` is a unit-value that makes pattern-matching
    /// more declarative.
    /// </summary>
    /// <param name="nil">Nil</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>`true` if the iterable is empty, `false` otherwise</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual bool TryGetValue<A>(out Nil nil, in SELF ta) =>
        SELF.ToIterator<A>(in ta).TryGetValue(out nil);

    /// <summary>
    /// Returns the first element of the iterable and the rest of the iterable in a `Cons` structure.
    /// </summary>
    /// <param name="cons">Cons structure containing head and tail values</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>`true` if it was possible to extract a head value.</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual bool TryGetValue<A>(out Cons<A> cons, in SELF ta) =>
        SELF.ToIterator<A>(in ta).TryGetValue(out cons);
    
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual bool TryGetValue<A>(out A head, out Iter<A> tail, in SELF ta) =>
        SELF.ToIterator<A>(in ta).TryGetValue(out  head, out tail);

    /// <summary>
    /// Functor map
    /// </summary>
    /// <param name="f">Mapping function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="A">Source element type</typeparam>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Map<A, B>(Func<A, B> f, in SELF ta) =>
        SELF.ToIterator<A>(in ta).Map(f);

    /// <summary>
    /// Monad bind
    /// </summary>
    /// <param name="f">Bind function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="A">Source element type</typeparam>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Bind<A, B>(Func<A, Iter<B>> f, in SELF ta) =>
        SELF.ToIterator<A>(in ta).Bind(f);

    /// <summary>
    /// Monad bind followed by a projection function
    /// </summary>
    /// <param name="bind">Bind function</param>
    /// <param name="project">Projection function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="A">Source element type</typeparam>
    /// <typeparam name="B">Intermediate element type</typeparam>
    /// <typeparam name="C">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<C> SelectMany<A, B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project, in SELF ta) =>
        SELF.ToIterator<A>(in ta).SelectMany(bind, project);

    /// <summary>
    /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
    /// </summary>
    /// <param name="f">Predicate function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="A">Source element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Filter<A>(Func<A, bool> f, in SELF ta) =>
        SELF.ToIterator<A>(in ta).Filter(f);

    /// <summary>
    /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
    /// </summary>
    /// <param name="f">Predicate function</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="A">Source element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Where<A>(Func<A, bool> f, in SELF ta) =>
        SELF.ToIterator<A>(in ta).Where(f);

    /// <summary>
    /// Allow values through the iterator if they return `Some` when passed to the choice function provided.
    /// </summary>
    /// <param name="f">Choice function</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Choose<A, B>(Func<A, LE.Option<B>> f, in SELF ta) =>
        SELF.ToIterator<A>(in ta).Choose(f);

    /// <summary>
    /// Cast the values in the iterator to another type. If the cast succeeds, the value will yield, otherwise
    /// the value will be dropped. 
    /// </summary>
    /// <typeparam name="A">Source element type</typeparam>
    /// <typeparam name="B">Type to cast the values to</typeparam>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<B> Cast<A, B>(in SELF ta) =>
        SELF.ToIterator<A>(in ta).Cast<B>();

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <typeparam name="A">Source element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Distinct<A>(ReadOnlySpan<A> seen, in SELF ta) =>
        SELF.ToIterator<A>(in ta).Distinct(seen);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> Distinct<EqA, A>(ReadOnlySpan<A> seen, in SELF ta)
        where EqA : LT.Eq<A> =>
        SELF.ToIterator<A>(in ta).Distinct<EqA>(seen);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> DistinctBy<Key, A>(Func<A, Key> key, ReadOnlySpan<Key> seen, in SELF ta) =>
        SELF.ToIterator<A>(in ta).DistinctBy(key, seen);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <param name="ta">Iterator source</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    static virtual Iter<A> DistinctBy<EqKey, Key, A>(Func<A, Key> key, ReadOnlySpan<Key> seen, in SELF ta)
        where EqKey : LT.Eq<Key> =>
        SELF.ToIterator<A>(in ta).DistinctBy<EqKey, Key>(key, seen);    
}
