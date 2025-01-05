namespace App.Framework.Srialization
{
    public interface ISerilizer
    {
        string Serialize<T>(T input);
        T Deserialize<T>(string input);
    }
}
