using IteratorPrototype.Iterator3;

namespace IteratorPrototype;

public static partial class IterOperators
{
    extension<SOURCE, TRANSFORM, A, B>(IterSource<SOURCE, A>)
        where SOURCE : struct, IterSource<SOURCE, A>
        where TRANSFORM : struct, IterTransform<TRANSFORM, A, B>
    {
        public static Iter<B> operator |(IterSource<SOURCE, A> lhs, IterTransform<TRANSFORM, A, B> rhs) =>
            TRANSFORM.Transform((SOURCE)lhs, (TRANSFORM)rhs);
    }
    
    extension<SOURCE, TRANSFORM, A>(IterSource<SOURCE, A>)
        where SOURCE : struct, IterSource<SOURCE, A>
        where TRANSFORM : struct, IterTransform<TRANSFORM, A>
    {
        public static Iter<A> operator |(IterSource<SOURCE, A> lhs, IterTransform<TRANSFORM, A> rhs) =>
            TRANSFORM.Transform((SOURCE)lhs, (TRANSFORM)rhs);
    }
        
    extension<SOURCE, TRANSFORM, A>(IterSource<SOURCE, A>)
        where SOURCE : struct, IterSource<SOURCE, A>
        where TRANSFORM : struct, IterTransform<TRANSFORM>
    {
        public static Iter<A> operator |(IterSource<SOURCE, A> lhs, IterTransform<TRANSFORM> rhs) =>
            TRANSFORM.Transform<SOURCE, A>((SOURCE)lhs, (TRANSFORM)rhs);
    }
            
    extension<SOURCE, A>(IterSource<SOURCE, A>)
        where SOURCE : struct, IterSource<SOURCE, A>
    {
        public static Iter<(int Index, A Item)> operator |(IterSource<SOURCE, A> lhs, in IterIndex rhs) =>
            IterIndex.Transform<SOURCE, A>((SOURCE)lhs);
    }
}