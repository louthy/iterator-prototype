#pragma warning disable CS0693 // Type parameter has the same name as the type parameter from outer type
using System.Runtime.CompilerServices;

namespace IteratorPrototype.Iterator3;

[SkipLocalsInit]
public readonly record struct IterProduct<A, B>(in Iter<A> ta, in Iter<B> tb) 
    : IterSource<IterProduct<A, B>, (A, B)> 
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<(A First, B Second)>(IterProduct<A, B> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<(A First, B Second)> ToIterator() =>
        Iter.product(ta, tb);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<C> Map<C>(Func<A, B, C> f) =>
        Iter.map(f, ta, tb);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<(A, B)> IterSource<IterProduct<A, B>, (A, B)>.ToIterator(in IterProduct<A, B> action) =>
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterProduct<A, B, C>(in Iter<A> ta, in Iter<B> tb, in Iter<C> tc)
    : IterSource<IterProduct<A, B, C>, (A, B, C)> 
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<(A First, B Second, C Third)>(IterProduct<A, B, C> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<(A First, B Second, C Third)> ToIterator() =>
        Iter.product(ta, tb, tc);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<D> Map<D>(Func<A, B, C, D> f) =>
        Iter.map(f, ta, tb, tc);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<(A, B, C)> IterSource<IterProduct<A, B, C>, (A, B, C)>.ToIterator(in IterProduct<A, B, C> action) => 
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterProduct<A, B, C, D>(in Iter<A> ta, in Iter<B> tb, in Iter<C> tc, in Iter<D> td)
    : IterSource<IterProduct<A, B, C, D>, (A, B, C, D)> 
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<(A First, B Second, C Third, D Fourth)>(IterProduct<A, B, C, D> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<(A First, B Second, C Third, D Fourth)> ToIterator() =>
        Iter.product(ta, tb, tc, td);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<E> Map<E>(Func<A, B, C, D, E> f) =>
        Iter.map(f, ta, tb, tc, td);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<(A, B, C, D)> IterSource<IterProduct<A, B, C, D>, (A, B, C, D)>.ToIterator(
        in IterProduct<A, B, C, D> action) =>
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterProduct<A, B, C, D, E>(in Iter<A> ta, in Iter<B> tb, in Iter<C> tc, in Iter<D> td, in Iter<E> te)
    : IterSource<IterProduct<A, B, C, D, E>, (A, B, C, D, E)> 
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<(A First, B Second, C Third, D Fourth, E Fifth)>(IterProduct<A, B, C, D, E> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<(A First, B Second, C Third, D Fourth, E Fifth)> ToIterator() =>
        Iter.product(ta, tb, tc, td, te);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<F> Map<F>(Func<A, B, C, D, E, F> f) =>
        Iter.map(f, ta, tb, tc, td, te);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<(A, B, C, D, E)> IterSource<IterProduct<A, B, C, D, E>, (A, B, C, D, E)>.ToIterator(
        in IterProduct<A, B, C, D, E> action) => 
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterProduct<A, B, C, D, E, F>(in Iter<A> ta, in Iter<B> tb, in Iter<C> tc, in Iter<D> td, in Iter<E> te, in Iter<F> tf)
    : IterSource<IterProduct<A, B, C, D, E, F>, (A, B, C, D, E, F)> 
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<(A First, B Second, C Third, D Fourth, E Fifth, F Sixth)>(IterProduct<A, B, C, D, E, F> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<(A First, B Second, C Third, D Fourth, E Fifth, F Sixth)> ToIterator() =>
        Iter.product(ta, tb, tc, td, te, tf);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<G> Map<G>(Func<A, B, C, D, E, F, G> f) =>
        Iter.map(f, ta, tb, tc, td, te, tf);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<(A, B, C, D, E, F)> IterSource<IterProduct<A, B, C, D, E, F>, (A, B, C, D, E, F)>.ToIterator(
        in IterProduct<A, B, C, D, E, F> action) =>
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterProduct<A, B, C, D, E, F, G>(in Iter<A> ta, in Iter<B> tb, in Iter<C> tc, in Iter<D> td, in Iter<E> te, in Iter<F> tf, in Iter<G> tg)
    : IterSource<IterProduct<A, B, C, D, E, F, G>, (A, B, C, D, E, F, G)> 
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<(A First, B Second, C Third, D Fourth, E Fifth, F Sixth, G Seventh)>(IterProduct<A, B, C, D, E, F, G> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<(A First, B Second, C Third, D Fourth, E Fifth, F Sixth, G Seventh)> ToIterator() =>
        Iter.product(ta, tb, tc, td, te, tf, tg);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<H> Map<H>(Func<A, B, C, D, E, F, G, H> f) =>
        Iter.map(f, ta, tb, tc, td, te, tf, tg);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<(A, B, C, D, E, F, G)> IterSource<IterProduct<A, B, C, D, E, F, G>, (A, B, C, D, E, F, G)>.ToIterator(
        in IterProduct<A, B, C, D, E, F, G> action) =>
        action.ToIterator();
}
