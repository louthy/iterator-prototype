/*using IteratorPrototype.Iterator3;

namespace IteratorPrototype;

public static partial class IterOperators
{
    extension<A>(Iter<A>)
    {
        public static Iter<A> operator +(in Iter<A> lhs, in IterEmpty rhs) =>
            lhs;
        
        public static Iter<A> operator +(in IterEmpty lhs, in Iter<A> rhs) =>
            rhs;
    }
    
    extension<A>(IterEmpty)
    {
        public static Iter<A> operator +(in A lhs, in IterEmpty rhs) =>
            Iter.singleton(lhs);
        
        public static Iter<A> operator +(in IterEmpty lhs, in A rhs) =>
            Iter.singleton(rhs);
    }
}*/