namespace ThemisEngine.Extensions
{
    public static class MyExtensions
    {
        public static void ForEach<T>(this LinkedList<T> list, Action<T> function, bool backwards = false)
            where T : class
        {
            if(!backwards)
            {
                var node = list.First;
                while(node != null)
                {
                    function(node.Value);
                    node = node.Next;
                }
            }
            else
            {
                var node = list.Last;
                while(node != null)
                {
                    function(node.Value);
                    node = node.Previous;
                }
            }
        }

    }
}