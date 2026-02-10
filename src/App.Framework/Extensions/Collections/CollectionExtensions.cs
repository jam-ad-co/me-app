namespace App.Framework.Extensions.Collections
{
    public static class CollectionExtensions
    {
        public static void RemoveWhere<TSource>(this IList<TSource> list, Func<TSource, bool> predicate)
        {
            if (list is List<TSource> concreteList)
            {
                concreteList.RemoveAll(new Predicate<TSource>(predicate));
            }
            else
            {
                var itemsToRemove = list.Where(predicate).ToList();
                foreach (var item in itemsToRemove)
                {
                    list.Remove(item);
                }
            }
        }

        public static void RemoveDuplicatesBy<TSource, TKey>(this IList<TSource> list, Func<TSource, TKey> keySelector)
        {
            var seenKeys = new HashSet<TKey>();
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (!seenKeys.Add(keySelector(list[i])))
                {
                    list.RemoveAt(i);
                }
            }
        }

        public static IReadOnlyCollection<TSource> FindMissingBy<TSource, TExisting, TKey>(this IEnumerable<TSource> source, 
            Func<TSource, TKey> sourceKeySelector,
            IEnumerable<TExisting> items, Func<TExisting, TKey> itemKeySelector)
        {
            if (source is null)
                throw new ArgumentNullException(nameof(source));

            if (items is null)
                throw new ArgumentNullException(nameof(items));

            if (sourceKeySelector is null)
                throw new ArgumentNullException(nameof(sourceKeySelector));

            if (itemKeySelector is null)
                throw new ArgumentNullException(nameof(itemKeySelector));

            var itemKeys = items
                .Select(itemKeySelector)
                .ToHashSet();

            return source
                .Where(s => !itemKeys.Contains(sourceKeySelector(s)))
                .ToList();
        }
    }
}
