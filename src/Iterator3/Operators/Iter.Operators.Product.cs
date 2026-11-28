using IteratorPrototype.Iterator3;

namespace IteratorPrototype;

public static partial class IterOperators
{
    extension<SRCA, SRCB, A, B>(IterSource<SRCA, A>)
        where SRCA : struct, IterSource<SRCA, A>
        where SRCB : struct, IterSource<SRCB, B>
    {
        public static IterProduct<A, B> operator *(IterSource<SRCA, A> lhs, IterSource<SRCB, B> rhs) =>
            new (SRCA.ToIterator((SRCA)lhs), SRCB.ToIterator((SRCB)rhs));        
    }
    
    extension<SRC, A, B, C>(IterProduct<A, B>)
        where SRC : struct, IterSource<SRC, C>
    {
        public static IterProduct<A, B, C> operator *(in IterProduct<A, B> lhs, IterSource<SRC, C> rhs) =>
            new (lhs.ta, lhs.tb, SRC.ToIterator((SRC)rhs));
    }

    extension<SRC, A, B, C, D>(IterProduct<A, B, C>)
        where SRC : struct, IterSource<SRC, D>
    {
        public static IterProduct<A, B, C, D> operator *(in IterProduct<A, B, C> lhs, IterSource<SRC, D> rhs) =>
            new (lhs.ta, lhs.tb, lhs.tc, SRC.ToIterator((SRC)rhs));
    }

    extension<SRC, A, B, C, D, E>(IterProduct<A, B, C, D>)
        where SRC : struct, IterSource<SRC, E>
    {
        public static IterProduct<A, B, C, D, E> operator *(in IterProduct<A, B, C, D> lhs, IterSource<SRC, E> rhs) =>
            new (lhs.ta, lhs.tb, lhs.tc, lhs.td, SRC.ToIterator((SRC)rhs));
    }

    extension<SRC, A, B, C, D, E, F>(IterProduct<A, B, C, D, E>)
        where SRC : struct, IterSource<SRC, F>
    {
        public static IterProduct<A, B, C, D, E, F> operator *(in IterProduct<A, B, C, D, E> lhs, IterSource<SRC, F> rhs) =>
            new (lhs.ta, lhs.tb, lhs.tc, lhs.td, lhs.te, SRC.ToIterator((SRC)rhs));
    }

    extension<SRC, A, B, C, D, E, F, G>(IterProduct<A, B, C, D, E, F>)
        where SRC : struct, IterSource<SRC, G>
    {
        public static IterProduct<A, B, C, D, E, F, G> operator *(in IterProduct<A, B, C, D, E, F> lhs, IterSource<SRC, G> rhs) =>
            new (lhs.ta, lhs.tb, lhs.tc, lhs.td, lhs.te, lhs.tf, SRC.ToIterator((SRC)rhs));
    }

    extension<SRC, A, B, C, D, E, F, G, H>(IterProduct<A, B, C, D, E, F, G>)
        where SRC : struct, IterSource<SRC, H>
    {
        public static IterProduct<(A, B, C, D, E, F, G), H> operator *(in IterProduct<A, B, C, D, E, F, G> lhs, IterSource<SRC, H> rhs) =>
            lhs.ToIterator() * SRC.ToIterator((SRC)rhs);
    }
}