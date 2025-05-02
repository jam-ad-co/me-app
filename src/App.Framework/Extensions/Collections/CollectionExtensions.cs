namespace App.Framework.Extensions.Collections
{
    public static class CollectionExtensions
    {
        public static void RemoveWhere<T>(this IList<T> list, Func<T, bool> predicate)
        {
            if (list is List<T> concreteList)
            {
                concreteList.RemoveAll(new Predicate<T>(predicate));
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

        public static void RemoveDuplicatesBy<T, TKey>(this IList<T> list, Func<T, TKey> keySelector)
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
    }
}
