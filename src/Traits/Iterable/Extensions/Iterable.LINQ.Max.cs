using IteratorPrototype.Traits;
using LanguageExt.ClassInstances;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<OrdA, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where OrdA : LT.Ord<A> 
    {
        /// <summary>
        /// Find the maximum value in the iterable structure
        /// </summary>
        /// <returns>The maximum value in the iterable structure, or `None` if the structure yields no values.</returns>
        public LE.Option<A> Max() =>
            T.Max<OrdA, A>(ta);

        /// <summary>
        /// Find the maximum value in the iterable structure
        /// </summary>
        /// <param name="defaultValue">Value to use if there is no value in the iterable</param>
        /// <returns>The maximum value in the iterable structure, or `None` if the structure yields no values.</returns>
        public A Max(A defaultValue) => 
            T.Max<OrdA, A>(ta).IfNone(defaultValue);
    }

    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Find the maximum value in the iterable structure
        /// </summary>
        public LE.Option<A> Max() =>
            T.Max<OrdDefault<A>, A>(ta);
        
        /// <summary>
        /// Find the maximum value in the iterable structure
        /// </summary>
        public LE.Option<A> Max(IComparer<A> comparer) =>
            T.Max<OrdDefault<A>, A>(ta);
    
        /// <summary>
        /// Find the maximum value in the iterable structure
        /// </summary>
        /// <param name="defaultValue">Value to use if there is no value in the iterable</param>
        /// <returns>The maximum value in the iterable structure, or `None` if the structure yields no values.</returns>
        public A Max(A defaultValue) => 
            T.Max<OrdDefault<A>, A>(ta).IfNone(defaultValue);
    }
}