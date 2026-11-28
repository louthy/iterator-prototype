#pragma warning disable CS0693 // Type parameter has the same name as the type parameter from outer type
using System.Runtime.CompilerServices;
using LanguageExt.ClassInstances;

namespace IteratorPrototype.Iterator3;

[SkipLocalsInit]
public readonly struct IterEmpty : IterSource<IterEmpty>
{
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> ToIterator<A>()
    {
        Iter<A>.Default(out var self);
        return self;
    } 

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<IterEmpty>.ToIterator<A>(in IterEmpty action) =>
        action.ToIterator<A>();
}

[SkipLocalsInit]
public readonly struct IterPure : IterTransform<IterPure>
{
    public static Iter<A> Transform<SOURCE, A>(in SOURCE ta, IterPure transform)
        where SOURCE : struct, IterSource<SOURCE, A> =>
        SOURCE.ToIterator(in ta);
}

[SkipLocalsInit]
public readonly struct IterScope : IterTransform<IterScope>
{
    public static Iter<A> Transform<SOURCE, A>(in SOURCE ta, IterScope transform) 
        where SOURCE : struct, IterSource<SOURCE, A> =>
        IterAction.scope(SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterTake(int amount) : IterTransform<IterTake>
{
    public static Iter<A> Transform<SOURCE, A>(in SOURCE ta, IterTake transform) 
        where SOURCE : struct, IterSource<SOURCE, A> =>
        IterAction.take(transform.amount, SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterSkip(int amount) : IterTransform<IterSkip>
{
    public static Iter<A> Transform<SOURCE, A>(in SOURCE ta, IterSkip transform) 
        where SOURCE : struct, IterSource<SOURCE, A> =>
        IterAction.skip(transform.amount, SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterDistinct : IterTransform<IterDistinct>
{
    public static Iter<A> Transform<SOURCE, A>(in SOURCE ta, IterDistinct transform) 
        where SOURCE : struct, IterSource<SOURCE, A> =>
        IterAction.distinct<EqDefault<A>, A>([], SOURCE.ToIterator(in ta));
}

[SkipLocalsInit]
public readonly record struct IterIndex
{
    public static Iter<(int, A)> Transform<SOURCE, A>(in SOURCE ta)
        where SOURCE : struct, IterSource<SOURCE, A> =>
        IterAction.index(SOURCE.ToIterator(in ta));
}