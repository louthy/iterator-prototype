#pragma warning disable CS0693 // Type parameter has the same name as the type parameter from outer type
using System.Runtime.CompilerServices;

namespace IteratorPrototype.Iterator3;

[SkipLocalsInit]
public readonly record struct IterCombine<A>(in Iter<A> ta, in Iter<A> tb) 
    : IterSource<IterCombine<A>, A>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<A>(IterCombine<A> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> ToIterator() =>
        Iter.flatten(ta, tb);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<B> Map<B>(Func<A, B> f) =>
        IterAction.map(f, ToIterator());

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<IterCombine<A>, A>.ToIterator(in IterCombine<A> action) =>
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterCombine2<A>(in Iter<A> ta, in Iter<A> tb, in Iter<A> tc)
    : IterSource<IterCombine2<A>, A>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<A>(IterCombine2<A> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> ToIterator() =>
        Iter.flatten(ta, tb, tc);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<B> Map<B>(Func<A, B> f) =>
        IterAction.map(f, ToIterator());

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<IterCombine2<A>, A>.ToIterator(in IterCombine2<A> action) =>
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterCombine3<A>(in Iter<A> ta, in Iter<A> tb, in Iter<A> tc, in Iter<A> td)
    : IterSource<IterCombine3<A>, A>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<A>(IterCombine3<A> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> ToIterator() =>
        Iter.flatten(ta, tb, tc, td);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<B> Map<B>(Func<A, B> f) =>
        IterAction.map(f, ToIterator());

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<IterCombine3<A>, A>.ToIterator(in IterCombine3<A> action) =>
        action.ToIterator();
}

[SkipLocalsInit]
public readonly record struct IterCombine4<A>(in Iter<A> ta, in Iter<A> tb, in Iter<A> tc, in Iter<A> td, in Iter<A> te)
    : IterSource<IterCombine4<A>, A>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static implicit operator Iter<A>(IterCombine4<A> p) =>
        p.ToIterator();

    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> ToIterator() =>
        Iter.flatten(ta, tb, tc, td, te);

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter<B> Map<B>(Func<A, B> f) =>
        IterAction.map(f, ToIterator());

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<IterCombine4<A>, A>.ToIterator(in IterCombine4<A> action) =>
        action.ToIterator();
}
