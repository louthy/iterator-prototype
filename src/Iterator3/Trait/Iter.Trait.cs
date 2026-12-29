using LanguageExt.Traits;

namespace IteratorPrototype.Iterator3;

public partial class Iter : Tr.Iterable<Iter>, LT.Monad<Iter>
{
    public static Iter<A> Forward<A>(K<Iter, A> ta) =>
        +ta;

    public static K<Iter, B> Map<A, B>(Func<A, B> f, K<Iter, A> ma) =>
        ma.As().Map(f);
    
    public static K<Iter, A> Pure<A>(A value) =>
        singleton(value);

    public static K<Iter, B> Apply<A, B>(K<Iter, Func<A, B>> mf, K<Iter, A> ma) =>
        ma.As().Bind(x => mf.As().Map(f => f(x)));

    public static K<Iter, B> Apply<A, B>(K<Iter, Func<A, B>> mf, LE.Memo<Iter, A> ma) =>
        ma.Value.As().Bind(x => mf.As().Map(f => f(x)));

    public static K<Iter, B> Bind<A, B>(K<Iter, A> ma, Func<A, K<Iter, B>> f) =>
        ma.As().Bind(x => +f(x));

    public static K<Iter, B> Recur<A, B>(A value, Func<A, K<Iter, LE.Next<A, B>>> f) =>
        IterAction.recur(in value, f);
}