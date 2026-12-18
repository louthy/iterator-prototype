using IteratorPrototype.Iterator3;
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
        /// Find the minimum value in the iterable structure
        /// </summary>
        /// <returns>The minimum value in the iterable structure, or `None` if the structure yields no values.</returns>
        public LE.Option<A> Min() =>
            T.Min<OrdA, A>(ta);

        /// <summary>
        /// Find the minimum value in the iterable structure
        /// </summary>
        /// <param name="defaultValue">Value to use if there is no value in the iterable</param>
        /// <returns>The minimum value in the iterable structure, or `defaultValue` if the structure yields no values.</returns>
        public A Min(A defaultValue) => 
            T.Min<OrdA, A>(ta).IfNone(defaultValue);
    }

    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Find the minimum value in the iterable structure
        /// </summary>
        /// <returns>The minimum value in the iterable structure, or `None` if the structure yields no values.</returns>
        public LE.Option<A> Min() =>
            T.Min<OrdDefault<A>, A>(ta);
    
        /// <summary>
        /// Find the minimum value in the iterable structure
        /// </summary>
        /// <param name="defaultValue">Value to use if there is no value in the iterable</param>
        /// <returns>The minimum value in the iterable structure, or `defaultValue` if the structure yields no values.</returns>
        public A Min(A defaultValue) => 
            T.Min<OrdDefault<A>, A>(defaultValue, ta);
        
        /// <summary>
        /// Find the minimum value in the iterable structure
        /// </summary>
        /// <param name="comparer">Compares the values in the structure</param>
        /// <returns>The minimum value in the iterable structure, or `None` if the structure yields no values.</returns>
        public LE.Option<A> Min(IComparer<A> comparer) =>
            T.Min(comparer, ta);
    
        /// <summary>
        /// Find the minimum value in the iterable structure
        /// </summary>
        /// <param name="defaultValue">Value to use if there is no value in the iterable</param>
        /// <param name="comparer">Compares the values in the structure</param>
        /// <returns>The minimum value in the iterable structure, or `defaultValue` if the structure yields no values.</returns>
        public A Min(A defaultValue, IComparer<A> comparer) => 
            T.Min(defaultValue, comparer, ta);
    }
}