using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;
using static LanguageExt.Prelude;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Returns the elements of the specified sequence or the default value for the element-type in a singleton
        /// collection if the sequence is empty.
        /// </summary>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>The elements of the specified sequence or the default value for the element-type in a singleton
        /// collection if the sequence is empty.</returns>
        public Iter<A?> DefaultIfEmpty() =>
            T.DefaultIfEmpty(ta);

        /// <summary>
        /// Returns the elements of the specified sequence or the specified value in a singleton
        /// collection if the sequence is empty.
        /// </summary>
        /// <param name="defaultValue">The value to return if the sequence is empty.</param>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>The elements of the specified sequence or the specified value in a singleton
        /// collection if the sequence is empty.</returns>
        public Iter<A> DefaultIfEmpty(A defaultValue) =>
            T.DefaultIfEmpty(defaultValue, ta);
    }
}