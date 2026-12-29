using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
    {
        /// <summary>
        /// Filter out items that don't match the specified type.
        /// </summary>
        public LE.Option<Iter<B>> Cast<B>() =>
            T.Cast<A, B>(ta);

        /// <summary>
        /// Filter out items that don't match the specified type.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        public Iter<B> OfType<B>() =>
            T.OfType<A, B>(ta);

        /// <summary>
        /// Reverse the order of the elements in a range.
        /// </summary>
        public Arr<A> Reverse() =>
            T.Reverse(ta);

        /// <summary>
        /// Append a value to the sequence
        /// </summary>
        /// <param name="value">Value to append</param>
        /// <returns>Transformed lazy iterator</returns>
        public Iter<A> Append(in A value) =>
            T.Append(in value, ta);

        /// <summary>
        /// Prepend a value to the sequence
        /// </summary>
        /// <param name="value">Value to prepend</param>
        /// <returns>Transformed lazy iterator</returns>
        public Iter<A> Prepend(in A value) =>
            T.Prepend(in value, ta);

        /// <summary>
        /// Concatenate two iterable sequences
        /// </summary>
        /// <param name="tb">Second sequence</param>
        /// <typeparam name="A">Element type</typeparam>
        /// <returns>Concatenated sequence</returns>
        public Iter<A> Concat(LT.K<T, A> tb) =>
            T.Concat(ta, tb);
    }
}