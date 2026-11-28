using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3;

namespace IteratorPrototype;

public static partial class IterOperators
{
    extension<SRC, A>(IterSource<SRC, A>)
        where SRC : struct, IterSource<SRC, A>
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine<A> operator +(IterSource<SRC, A> lhs, IterSource<SRC, A> rhs) =>
            new(SRC.ToIterator((SRC)lhs), SRC.ToIterator((SRC)rhs));

        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine2<A> operator +(in IterCombine<A> lhs, IterSource<SRC, A> rhs) =>
            new(lhs.ta, lhs.tb, SRC.ToIterator((SRC)rhs));

        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine3<A> operator +(in IterCombine2<A> lhs, IterSource<SRC, A> rhs) =>
            new(lhs.ta, lhs.tb, lhs.tc, SRC.ToIterator((SRC)rhs));

        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine4<A> operator +(in IterCombine3<A> lhs, IterSource<SRC, A> rhs) =>
            new(lhs.ta, lhs.tb, lhs.tc, lhs.td, SRC.ToIterator((SRC)rhs));

        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine4<A> operator +(in IterCombine4<A> lhs, IterSource<SRC, A> rhs) =>
            lhs with { te = lhs.te + SRC.ToIterator((SRC)rhs) };

        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine<A> operator +(IterSource<SRC, A> lhs, A rhs) =>
            new(SRC.ToIterator((SRC)lhs), Iter.singleton(rhs));

    }

    extension<A>(IterCombine<A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine2<A> operator +(in IterCombine<A> lhs, A rhs) =>
            new(lhs.ta, lhs.tb, Iter.singleton(rhs));
    }

    extension<A>(IterCombine2<A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine3<A> operator +(in IterCombine2<A> lhs, A rhs) =>
            new(lhs.ta, lhs.tb, lhs.tc, Iter.singleton(rhs));
    }

    extension<A>(IterCombine3<A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine4<A> operator +(in IterCombine3<A> lhs, A rhs) =>
            new(lhs.ta, lhs.tb, lhs.tc, lhs.td, Iter.singleton(rhs));
    }

    extension<A>(IterCombine4<A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static IterCombine4<A> operator +(in IterCombine4<A> lhs, A rhs) =>
            lhs with { te = lhs.te + Iter.singleton(rhs) };
    }
}