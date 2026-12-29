using System.Runtime.CompilerServices;
using IteratorPrototype.Iterator3.Internal;
using IteratorPrototype.Iterator3.Internal.Collections;
using StackFrame = IteratorPrototype.Iterator3.Internal.StackFrame;

namespace IteratorPrototype.Iterator3;

static partial class Pull
{
    [MethodImpl(Optimisations.InliningOnly)]
    public static int iterator<A>(in StackFrame frame)
    {
        unsafe
        {
            return PullGen<A>.iterator(in frame);
        }
    }

    [MethodImpl(Optimisations.InliningOnly)]
    public static int iteratorIndexed<A>(in StackFrame frame)
    {
        unsafe
        {
            return PullGen<A>.iteratorIndexed(in frame);
        }
    }

    [MethodImpl(Optimisations.InliningOnly)]
    public static int iterable<T, IS, A>(in StackFrame frame)
        where T : Tr.IterableImmutable<T, IS>
        where IS : unmanaged
    {
        unsafe
        {
            return PullGen<A>.iterable<T, IS>()(in frame);            
        }
    }
    
    [MethodImpl(Optimisations.InliningOnly)]
    public static int recur<T, A, B>(in StackFrame frame)
        where T : Tr.Iterable<T>
    {
        ref var tnext    = ref PullStruct.arg1<Iter<LE.Next<A, B>>>(in frame);
        ref var f        = ref PullManaged.arg2<Func<A, LT.K<T, LE.Next<A, B>>>>(in frame);
        ref var acquired = ref PullStruct.arg3<bool>(in frame);
        
        start:
        
        if (acquired)
        {
            if (tnext.TryRef(out var next))
            {
                if (next.IsDone)
                {
                    push(in frame, next.Done);
                    frame.tops.IncrementYields();
                    return PullState.Continue;
                }
                else
                {
                    tnext = f(next.Loop).Forward();
                    goto start;
                }
            }
            else
            {
                acquired = false;
                tnext = default;
                return PullState.Void;
            }
        }
        else
        {
            peek<A>(in frame, out var next);
            pop<A>(in frame);
            tnext = f(next).Forward();
            acquired = true;
            goto start;
        }
    }
}
