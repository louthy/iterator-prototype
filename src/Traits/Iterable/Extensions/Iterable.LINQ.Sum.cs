using System.Numerics;
using IteratorPrototype.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    /// <param name="ta">Iterable structure</param>
    /// <typeparam name="T">Type that implements the Iterable trait</typeparam>
    /// <typeparam name="A">Element type</typeparam>
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where A : INumber<A>
    {
        /// <summary>
        /// Returns the sum of every number
        /// </summary>
        public A Sum() =>
            T.Sum(ta);
    }
}