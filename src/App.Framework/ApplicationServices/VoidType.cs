namespace App.Framework.ApplicationServices
{
    public class VoidType
    {
        public static Task<VoidType> Task => System.Threading.Tasks.Task.FromResult(new VoidType());
    }
}
