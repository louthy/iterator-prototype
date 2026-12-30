using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;
using LanguageExt.ClassInstances;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Returns a hash-set from the sequence.
        /// </summary>
        public LE.HashSet<A> ToHashSet(IEqualityComparer<A> comparer) =>
            T.ToHashSet(comparer, ta);
        
        /// <summary>
        /// Returns a hash-set from the sequence.
        /// </summary>
        public LE.HashSet<A> ToHashSet() =>
            T.ToHashSet(LE.Eq.Comparer<EqDefault<A>, A>(), ta);
    }
    
    extension<EqA, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where EqA : LT.Eq<A> 
    {
        /// <summary>
        /// Returns a hash-set from the sequence.
        /// </summary>
        public LE.HashSet<A> ToHashSet() =>
            T.ToHashSet(LE.Eq.Comparer<EqA, A>(), ta);
    }
}