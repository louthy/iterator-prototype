using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Implementation of LINQ `Where` operator for all `Iterables`. Instead of
        /// projecting to the same type (like `MonoidK.Filter`), this projects to `Iter`
        /// allowing continued lazy processing (like `IEnumerable` in dotnet, but without
        /// mutable enumerators). 
        /// </summary>
        /// <param name="f">Bind function</param>
        /// <returns>Lazy iterator</returns>
        public Iter<A> Where(Func<A, bool> f) =>
            T.Where(f, ta);
    }
}