using IteratorPrototype.Iterator3;
using IteratorPrototype.Traits;
using LanguageExt.ClassInstances;

namespace IteratorPrototype;

public static partial class IterableExtensions
{
    extension<Key, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where Key : notnull
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary(Func<A, Key> f, IEqualityComparer<Key> comparer) =>
            T.ToDictionary(f, x => x, comparer, ta);

        
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary(Func<A, Key> f) =>
            T.ToDictionary(f, x => x, LE.Eq.Comparer<EqDefault<Key>, Key>(), ta);
    }
    
    extension<K, V, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where K : notnull
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<K, V> ToDictionary(Func<A, K> f, Func<A, V> g, IEqualityComparer<K> comparer) =>
            T.ToDictionary(f, g, comparer, ta);

        
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<K, V> ToDictionary(Func<A, K> f, Func<A, V> g) =>
            T.ToDictionary(f, g, LE.Eq.Comparer<EqDefault<K>, K>(), ta);
    }
    
    extension<Key, T, A>(LT.K<T, (Key Key, A Value)> ta)
        where T : Iterable<T>
        where Key : notnull
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary(IEqualityComparer<Key> comparer) =>
            T.ToDictionary(e => e.Key, e => e.Value, comparer, ta);

        
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary() =>
            T.ToDictionary(e => e.Key, e => e.Value, LE.Eq.Comparer<EqDefault<Key>, Key>(), ta);
    }

    
    extension<Key, T, A>(LT.K<T, KeyValuePair<Key, A>> ta)
        where T : Iterable<T>
        where Key : notnull
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary(IEqualityComparer<Key> comparer) =>
            T.ToDictionary(e => e.Key, e => e.Value, comparer, ta);

        
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary() =>
            T.ToDictionary(e => e.Key, e => e.Value, LE.Eq.Comparer<EqDefault<Key>, Key>(), ta);
    }
    
    extension<EqKey, Key, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where Key : notnull
        where EqKey : LT.Eq<Key> 
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary(Func<A, Key> f) =>
            T.ToDictionary(f, x => x, LE.Eq.Comparer<EqKey, Key>(), ta);
    }
    
    extension<EqKey, K, V, T, A>(LT.K<T, A> ta)
        where T : Iterable<T>
        where K : notnull
        where EqKey : LT.Eq<K> 
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<K, V> ToDictionary(Func<A, K> f, Func<A, V> g) =>
            T.ToDictionary(f, g, LE.Eq.Comparer<EqKey, K>(), ta);
    }
        
    extension<EqKey, Key, T, A>(LT.K<T, (Key Key, A Value)> ta)
        where T : Iterable<T>
        where Key : notnull
        where EqKey : LT.Eq<Key> 
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary() =>
            T.ToDictionary(e => e.Key, e => e.Value, LE.Eq.Comparer<EqKey, Key>(), ta);
    }
            
    extension<EqKey, Key, T, A>(LT.K<T, KeyValuePair<Key, A>> ta)
        where T : Iterable<T>
        where Key : notnull
        where EqKey : LT.Eq<Key> 
    {
        /// <summary>
        /// Returns a dictionary from the sequence using the specified function.
        /// </summary>
        public Dictionary<Key, A> ToDictionary() =>
            T.ToDictionary(e => e.Key, e => e.Value, LE.Eq.Comparer<EqKey, Key>(), ta);
    }
}