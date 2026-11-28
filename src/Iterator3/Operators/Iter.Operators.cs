using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3;
using LanguageExt.Traits;

namespace IteratorPrototype;

public static partial class IterOperators
{
    extension<A>(K<Iter, A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static Iter<A> operator +(K<Iter, A> unary) =>
            (Iter<A>)unary;
    }

    /*
    extension<A>(Iter<A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static Iter<A> operator | (in Iter<A> lhs, IterPure _) =>
            lhs;
        
        [MethodImpl(Optimisations.InliningOnly)]
        public static Iter<A> operator | (in Iter<A> lhs, IterTake rhs) =>
            lhs.Take(rhs.amount);
        
        [MethodImpl(Optimisations.InliningOnly)]
        public static Iter<A> operator | (in Iter<A> lhs, IterSkip rhs) =>
            lhs.Skip(rhs.amount);
    }
    */
    
    extension<A, B>(Iter<A>)
    {
        /*[MethodImpl(Optimisations.InliningOnly)]
        public static Iter<B> operator |(in Iter<A> lhs, in IterMap<A, B> rhs) =>
            IterAction.map(rhs.f, in lhs);*/
    
        [MethodImpl(Optimisations.InliningOnly)]
        public static Iter<B> operator >>(in Iter<A> lhs, in IterBind<A, B> rhs) =>
            IterAction.bind(in lhs, rhs.f);
    }
}