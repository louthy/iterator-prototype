#pragma warning disable CS0693 // Type parameter has the same name as the type parameter from outer type
using System.Runtime.CompilerServices;

namespace IteratorPrototype.Iterator3;

[SkipLocalsInit]
public readonly record struct IterMap<A, B>(Func<A, B> f) 
    : IterTransform<IterMap<A, B>, A, B>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<B> Transform<SOURCE>(in SOURCE ta, IterMap<A, B> transform)
        where SOURCE : struct, IterSource<SOURCE, A> =>
        Iter.map(transform.f, SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterMap<A, B, C>(Func<A, B, C> f) 
    : IterTransform<IterMap<A, B, C>, (A First, B Second), C>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<C> Transform<SOURCE>(in SOURCE ta, IterMap<A, B, C> transform) 
        where SOURCE : struct, IterSource<SOURCE, (A First, B Second)> =>
        ta is IterProduct<A, B> p
            ? p.Map(transform.f)
            : Iter.map(pa => transform.f(pa.First, pa.Second), SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterMap<A, B, C, D>(Func<A, B, C, D> f)
    : IterTransform<IterMap<A, B, C, D>, (A First, B Second, C Third), D>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<D> Transform<SOURCE>(in SOURCE ta, IterMap<A, B, C, D> transform)
        where SOURCE : struct, IterSource<SOURCE, (A First, B Second, C Third)> =>
        ta is IterProduct<A, B, C> p
            ? p.Map(transform.f)
            : Iter.map(pa => transform.f(pa.First, pa.Second, pa.Third), SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterMap<A, B, C, D, E>(Func<A, B, C, D, E> f)
    : IterTransform<IterMap<A, B, C, D, E>, (A First, B Second, C Third, D Fourth), E>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<E> Transform<SOURCE>(in SOURCE ta, IterMap<A, B, C, D, E> transform) 
        where SOURCE : struct, IterSource<SOURCE, (A First, B Second, C Third, D Fourth)> =>
        ta is IterProduct<A, B, C, D> p
            ? p.Map(transform.f)
            : Iter.map(pa => transform.f(pa.First, pa.Second, pa.Third, pa.Fourth), SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterMap<A, B, C, D, E, F>(Func<A, B, C, D, E, F> f)
    : IterTransform<IterMap<A, B, C, D, E, F>, (A First, B Second, C Third, D Fourth, E Fifth), F>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<F> Transform<SOURCE>(in SOURCE ta, IterMap<A, B, C, D, E, F> transform) 
        where SOURCE : struct, IterSource<SOURCE, (A First, B Second, C Third, D Fourth, E Fifth)> =>
        ta is IterProduct<A, B, C, D, E> p
            ? p.Map(transform.f)
            : Iter.map(pa => transform.f(pa.First, pa.Second, pa.Third, pa.Fourth, pa.Fifth), 
                       SOURCE.ToIterator(in ta));

}

[SkipLocalsInit]
public readonly record struct IterMap<A, B, C, D, E, F, G>(Func<A, B, C, D, E, F, G> f)
    : IterTransform<IterMap<A, B, C, D, E, F, G>, (A First, B Second, C Third, D Fourth, E Fifth, F Sixth), G>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<G> Transform<SOURCE>(in SOURCE ta, IterMap<A, B, C, D, E, F, G> transform) 
        where SOURCE : struct, IterSource<SOURCE, (A First, B Second, C Third, D Fourth, E Fifth, F Sixth)> =>
        ta is IterProduct<A, B, C, D, E, F> p
            ? p.Map(transform.f)
            : Iter.map(pa => transform.f(pa.First, pa.Second, pa.Third, pa.Fourth, pa.Fifth, pa.Sixth), 
                       SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterMap<A, B, C, D, E, F, G, H>(Func<A, B, C, D, E, F, G, H> f)
    : IterTransform<IterMap<A, B, C, D, E, F, G, H>, (A First, B Second, C Third, D Fourth, E Fifth, F Sixth, G Seventh), H>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static Iter<H> Transform<SOURCE>(
        in SOURCE ta, IterMap<A, B, C, D, E, F, G, H> transform) 
        where SOURCE : struct, IterSource<SOURCE, (A First, B Second, C Third, D Fourth, E Fifth, F Sixth, G Seventh)> =>
        ta is IterProduct<A, B, C, D, E, F, G> p
            ? p.Map(transform.f)
            : Iter.map(pa => transform.f(pa.First, pa.Second, pa.Third, pa.Fourth, pa.Fifth, pa.Sixth, pa.Seventh), 
                       SOURCE.ToIterator(in ta));
}
