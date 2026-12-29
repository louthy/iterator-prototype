using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3.Internal;
using IteratorPrototype.Iterator3;

namespace IteratorPrototype;

public static class IterExtensions
{
    extension<A>(LT.K<Iter, A> self)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        public Iter<A> As() =>
            (Iter<A>)self;
    }

    extension<A>(in Iter<A> self)
    {
        [MethodImpl(Optimisations.InliningOnly)]
        internal StackFrame Next(out Iter<A> next) =>
            Iter<A>.Next(in self, out next);

        [MethodImpl(Optimisations.InliningOnly)]
        internal StackFrame Next<B>(out Iter<B> next) =>
            Iter<A>.Next(in self, out next);
    }

    extension<A>(ref Iter<A> self)
    {
        /// <summary>
        /// This is a mutable version of `TryGetValue`, it will mutate `this` even though it's notionally
        /// an immutable type.
        /// </summary>
        /// <remarks>
        /// For internal use only.
        /// </remarks>
        [MethodImpl(Optimisations.InliningOnly)]
        internal bool TryRef(out A head) =>
            Iter<A>.TryRef(ref self, out head);
    }
}