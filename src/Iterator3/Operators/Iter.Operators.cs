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
    
    extension<A, B>(Iter<A>)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public static Iter<B> operator >>(in Iter<A> lhs, in IterBind<A, B> rhs) =>
            IterAction.bind(in lhs, rhs.f);
    }
}