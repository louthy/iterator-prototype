using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Determines whether any element of a range satisfies a condition.
        /// </summary>
        public bool Any(Func<A, bool> predicate) =>
            T.Any(predicate, ta);

        /// <summary>
        /// Determines whether all elements of a range satisfy a condition.
        /// </summary>
        public bool All(Func<A, bool> predicate) =>
            T.All(predicate, ta);
    }
}