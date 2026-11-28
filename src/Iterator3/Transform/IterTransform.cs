using System.Runtime.CompilerServices;

namespace IteratorPrototype.Iterator3;

public interface IterTransform<TRANSFORM>
    where TRANSFORM : struct, IterTransform<TRANSFORM>
{
    [MethodImpl(Optimisations.InliningOnly)]
    static abstract Iter<A> Transform<SOURCE, A>(in SOURCE ta, TRANSFORM transform)
        where SOURCE : struct, IterSource<SOURCE, A>;
}

public interface IterTransform<TRANSFORM, A>
    where TRANSFORM : struct, IterTransform<TRANSFORM, A>
{
    [MethodImpl(Optimisations.InliningOnly)]
    static abstract Iter<A> Transform<SOURCE>(in SOURCE ta, TRANSFORM transform)
        where SOURCE : struct, IterSource<SOURCE, A>;
}

public interface IterTransform<TRANSFORM, A, B>
    where TRANSFORM : struct, IterTransform<TRANSFORM, A, B>
{
    [MethodImpl(Optimisations.InliningOnly)]
    static abstract Iter<B> Transform<SOURCE>(in SOURCE ta, TRANSFORM transform)
        where SOURCE : struct, IterSource<SOURCE, A>;

}
