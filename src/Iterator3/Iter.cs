using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3.Internal;
using IteratorPrototype.Iterator3.Internal.Collections;
using LanguageExt.ClassInstances;
using LanguageExt.Traits;

namespace IteratorPrototype.Iterator3;

[Union]
[SkipLocalsInit]
public readonly struct Iter<A> : IUnion, K<Iter, A>, IterSource<Iter<A>, A>
{
    readonly Fields fields;

    ref Fields fieldsRef
    {
        [MethodImpl(Optimisations.Default)]
        get => ref Unsafe.AsRef(in fields);
    }

    public object Value =>
        TryGetValue(out var x, out var xs)
            ? new Cons<Iter, A>(x, xs)
            : Nil.DefaultObj;

    // ReSharper disable once UnusedParameter.Local
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter(Nil _)
    {
        fields = default;
        var f = new StackFrame(in fields);
        
        // We need an initial scope
        f.Push();
        
        // We waste a bit of space for the first global, so that 0 is a valid index
        // for the input.  But awaiting it should be considered an error.
        f.globals.AddMutable(0xDeadBeef);
    }
    
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter(Cons<A> cons)
    {
        fields = Iter.cons(cons.Head, cons.Tail).fields;
    }

    [MethodImpl(Optimisations.InliningOnly)]
    internal Iter(in Fields fields) =>
        this.fields = fields;

    /// <summary>
    /// Returns `true` if the iterable is empty, `false` otherwise. `Nil` is a unit-value that makes pattern-matching
    /// more declarative.
    /// </summary>
    /// <param name="nil">Nil</param>
    /// <returns>`true` if the iterable is empty, `false` otherwise</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public bool TryGetValue(out Nil nil)
    {
        nil = default;
        return !TryGetValue(out _, out _);
    }

    /// <summary>
    /// Returns the first element of the iterable and the rest of the iterable in a `Cons` structure.
    /// </summary>
    /// <param name="cons">Cons structure containing head and tail values</param>
    /// <returns>`true` if it was possible to extract a head value.</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public bool TryGetValue(out Cons<A> cons)
    {
        if (TryGetValue(out var x, out var xs))
        {
            cons = new Cons<A>(in x, in xs);
            return true;
        }
        else
        {
            cons = default;
            return false;
        }
    }
    
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public bool TryGetValue(out A head, out Iter<A> tail)
    {
        tail = this;
        var frame = tail.Frame();
        //Log.scope();
        var r = OpsVM<A>.Run(in frame, out head);
        //Log.descope();
        return r;
    }

    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    internal static bool TryRef(ref Iter<A> tail, out A head)
    {
        var frame = tail.Frame();
        //Log.scope();
        return OpsVM<A>.Run(in frame, out head); 
        //Log.descope();
    }

    /// <summary>
    /// Functor map
    /// </summary>
    /// <param name="f">Mapping function</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> Map<B>(Func<A, B> f) =>
        IterAction.map(f, in this);

    /// <summary>
    /// Functor map
    /// </summary>
    /// <param name="f">Mapping function</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> Select<B>(Func<A, B> f) =>
        IterAction.map(f, in this);

    /// <summary>
    /// Monad bind
    /// </summary>
    /// <param name="f">Bind function</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> Bind<B>(Func<A, Iter<B>> f) =>
        IterAction.bind(in this, f);

    /// <summary>
    /// Monad bind
    /// </summary>
    /// <param name="f">Bind function</param>
    /// <typeparam name="B">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> SelectMany<B>(Func<A, Iter<B>> f) =>
        IterAction.bind(in this, f);

    /// <summary>
    /// Monad bind followed by a projection function
    /// </summary>
    /// <param name="bind">Bind function</param>
    /// <param name="project">Projection function</param>
    /// <typeparam name="B">Intermediate element type</typeparam>
    /// <typeparam name="C">Resulting element type</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<C> SelectMany<B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project) =>
        IterAction.selectMany(in this, bind, project);

    /// <summary>
    /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
    /// </summary>
    /// <param name="f">Predicate function</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> Filter(Func<A, bool> f) =>
        IterAction.filter(f, in this);

    /// <summary>
    /// Allow values through the iterator if they return `true` when passed to the predicate function provided.
    /// </summary>
    /// <param name="f">Predicate function</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> Where(Func<A, bool> f) =>
        Filter(f);

    /// <summary>
    /// Allow values through the iterator if they return `Some` when passed to the choice function provided.
    /// </summary>
    /// <param name="f">Choice function</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> Choose<B>(Func<A, LE.Option<B>> f) =>
        IterAction.choose(f, in this);

    /// <summary>
    /// Allow values through the iterator if they return `Some` when passed to the function provided. Otherwise,
    /// the iteration returns early with `None`.
    /// </summary>
    /// <param name="f">Choice function</param>
    /// <returns>Optional projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> ChooseWhile<B>(Func<A, LE.Option<B>> f) =>
        IterAction.chooseWhile(f, in this);

    /// <summary>
    /// Cast the values in the iterator to another type. If the cast succeeds, the value will yield, otherwise
    /// the sequence ends.
    /// </summary>
    /// <remarks>
    /// NOTE: Unlike the System.Linq version of `Cast`, this won't throw an exception, it simply ends the sequence
    /// if the casting of an element fails.
    /// </remarks>
    /// <typeparam name="B">Type to cast the values to</typeparam>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> Cast<B>() =>
        ChooseWhile<B>(x => x is B b ? b : default);

    /// <summary>
    /// Cast the values in the iterator to another type. If the cast succeeds, the value will yield, otherwise
    /// the value will be dropped. 
    /// </summary>
    /// <typeparam name="B">Type to cast the values to</typeparam>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<B> OfType<B>() =>
        Choose<B>(x => x is B b ? b : default);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> Distinct(params ReadOnlySpan<A> seen) =>
        IterAction.distinct<EqDefault<A>, A>(seen, in this);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> Distinct<EqA>(params ReadOnlySpan<A> seen)
        where EqA : Eq<A> =>
        IterAction.distinct<EqA, A>(seen, in this);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> DistinctBy<Key>(Func<A, Key> key, params ReadOnlySpan<Key> seen) =>
        IterAction.distinct<EqDefault<Key>, Key, A>(key, seen, in this);

    /// <summary>
    /// Return a range with duplicate elements removed.
    /// </summary>
    /// <param name="key">Function that maps from the element-type to a key for distinct testing.</param>
    /// <param name="seen">Allows pre-seeding of the distinct-set with elements that have already been seen.</param>
    /// <returns>Projected lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> DistinctBy<EqKey, Key>(Func<A, Key> key, params ReadOnlySpan<Key> seen)
        where EqKey : Eq<Key> =>
        IterAction.distinct<EqKey, Key, A>(key, seen, in this);

    /// <summary>
    /// Take up to the specified number of items. 
    /// </summary>
    /// <param name="amount">Amount to take</param>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> Take(int amount) =>
        IterAction.take(amount, in this);

    /// <summary>
    /// Take up to the specified number of items until the predicate returns `true`. 
    /// </summary>
    /// <param name="f">Predicate</param>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> TakeUntil(Func<A, bool> f) =>
        IterAction.takeUntil(f, in this);

    /// <summary>
    /// Take up to the specified number of items while the predicate returns `true`. 
    /// </summary>
    /// <param name="f">Predicate</param>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> TakeWhile(Func<A, bool> f) =>
        IterAction.takeWhile(f, in this);

    /// <summary>
    /// Skip the specified number of items. 
    /// </summary>
    /// <param name="amount">Amount to skip</param>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> Skip(int amount) =>
        IterAction.skip(amount, in this);

    /// <summary>
    /// Skip the specified number of items while the predicate returns `true`. 
    /// </summary>
    /// <param name="f">Predicate</param>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> SkipUntil(Func<A, bool> f) =>
        IterAction.skipUntil(f, in this);

    /// <summary>
    /// Skip the specified number of items while the predicate returns `true`. 
    /// </summary>
    /// <param name="f">Predicate</param>
    /// <returns>Lazy iterator</returns>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Iter<A> SkipWhile(Func<A, bool> f) =>
        IterAction.skipWhile(f, in this);

    public static implicit operator Iter<A>(IterEmpty _)
    {
        Default(out var self);
        return self;
    }

    public static implicit operator Iter<A>(Nil _)
    {
        Default(out var self);
        return self;
    }
    
    /// <summary>
    /// Get an enumerator for the iterable 
    /// </summary>
    [Pure]
    [MethodImpl(Optimisations.InliningOnly)]
    public Tr.IterableEnumerator<Iter, A> GetEnumerator() =>
        new (this);

    [MethodImpl(Optimisations.InliningOnly)]
    internal static StackFrame Default(out Iter<A> self)
    {
        self = default;
        var f = new StackFrame(in self.fieldsRef);
        
        // We need an initial scope
        f.Push();
        
        // We waste a bit of space for the first global, so that 0 is a valid index
        // for the input.  But awaiting it should be considered an error.
        f.globals.AddMutable(0xDeadBeef);
        
        return f;
    }

    [MethodImpl(Optimisations.InliningOnly)]
    internal static StackFrame Next(in Iter<A> current, out Iter<A> next)
    {
        next = current; // Copy
        return new StackFrame(in next.fieldsRef);
    }

    [MethodImpl(Optimisations.InliningOnly)]
    internal static StackFrame Next<B>(in Iter<A> current, out Iter<B> next)
    {
        current.CopyCast(out next); // Copy
        return new StackFrame(in next.fieldsRef);
    }

    [MethodImpl(Optimisations.InliningOnly)]
    internal StackFrame Frame() =>
        new(in fieldsRef);

    [MethodImpl(Optimisations.InliningOnly)]
    internal ref Iter<B> ForceCast<B>() =>
        ref Unsafe.As<Iter<A>, Iter<B>>(ref Unsafe.AsRef(in this));        

    [MethodImpl(Optimisations.InliningOnly)]
    void CopyCast<B>(out Iter<B> next) =>
        next = Unsafe.As<Iter<A>, Iter<B>>(ref Unsafe.AsRef(in this));

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.ToIterator(in Iter<A> action) =>
        action;

    public override string ToString() =>
        $"Iter<{Log.ty<A>()}>";
    
    [MethodImpl(Optimisations.InliningOnly)]
    static bool IterSource<Iter<A>, A>.TryGetValue(out Nil nil, in Iter<A> ta) =>
        ta.TryGetValue(out nil);

    [MethodImpl(Optimisations.InliningOnly)]
    static bool IterSource<Iter<A>, A>.TryGetValue(out Cons<A> cons, in Iter<A> ta) =>
        ta.TryGetValue(out cons);
    
    [MethodImpl(Optimisations.InliningOnly)]
    static bool IterSource<Iter<A>, A>.TryGetValue(out A head, out Iter<A> tail, in Iter<A> ta) =>
        ta.TryGetValue(out  head, out tail);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<B> IterSource<Iter<A>, A>.Map<B>(Func<A, B> f, in Iter<A> ta) =>
        ta.Map(f);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<B> IterSource<Iter<A>, A>.Select<B>(Func<A, B> f, in Iter<A> ta) =>
        ta.Map(f);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<B> IterSource<Iter<A>, A>.Bind<B>(Func<A, Iter<B>> f, in Iter<A> ta) =>
        ta.Bind(f);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<C> IterSource<Iter<A>, A>.SelectMany<B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project, in Iter<A> ta) =>
        ta.SelectMany(bind, project);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.Filter(Func<A, bool> f, in Iter<A> ta) =>
        ta.Filter(f);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.Where(Func<A, bool> f, in Iter<A> ta) =>
        ta.Where(f);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<B> IterSource<Iter<A>, A>.Choose<B>(Func<A, LE.Option<B>> f, in Iter<A> ta) =>
        ta.Choose(f);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<B> IterSource<Iter<A>, A>.Cast<B>(in Iter<A> ta) =>
        ta.Cast<B>();

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.Distinct(ReadOnlySpan<A> seen, in Iter<A> ta) =>
        ta.Distinct(seen);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.Distinct<EqA>(ReadOnlySpan<A> seen, in Iter<A> ta) =>
        ta.Distinct<EqA>(seen);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.DistinctBy<Key>(Func<A, Key> key, ReadOnlySpan<Key> seen, in Iter<A> ta) =>
        ta.DistinctBy(key, seen);

    [MethodImpl(Optimisations.InliningOnly)]
    static Iter<A> IterSource<Iter<A>, A>.DistinctBy<EqKey, Key>(Func<A, Key> key, ReadOnlySpan<Key> seen, in Iter<A> ta) =>
        ta.DistinctBy<EqKey, Key>(key, seen);
}
