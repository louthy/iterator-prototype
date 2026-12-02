using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Implementation of LINQ `Select` operator for all `Iterables`. Instead of
        /// projecting to the same type (like `Functor.Map`), this projects to `Iter`
        /// allowing continued lazy processing (like `IEnumerable` in dotnet, but without
        /// mutable enumerators). 
        /// </summary>
        /// <param name="f">Mapping function</param>
        /// <returns>Lazy iterator</returns>
        public Iter<B> Select<B>(Func<A, B> f) =>
            T.Select(f, ta);
        
        /// <summary>
        /// Implementation of LINQ `SelectMany` operator for all `Iterables`. Instead of
        /// projecting to the same type (like `Monad.Bind`), this projects to `Iter`
        /// allowing continued lazy processing (like `IEnumerable` in dotnet, but without
        /// mutable enumerators). 
        /// </summary>
        /// <param name="f">Bind function</param>
        /// <returns>Lazy iterator</returns>
        public Iter<B> SelectMany<B>(Func<A, Iter<B>> f) =>
            T.SelectMany(f, ta);
        
        /// <summary>
        /// Implementation of LINQ `SelectMany` operator for all `Iterables`. Instead of
        /// projecting to the same type (like `Monad.Bind`), this projects to `Iter`
        /// allowing continued lazy processing (like `IEnumerable` in dotnet, but without
        /// mutable enumerators). 
        /// </summary>
        /// <param name="bind">Bind function</param>
        /// <param name="project">Project function</param>
        /// <returns>Lazy iterator</returns>
        public Iter<C> SelectMany<B, C>(Func<A, Iter<B>> bind, Func<A, B, C> project) =>
            T.SelectMany(bind, project, ta);
    }
}