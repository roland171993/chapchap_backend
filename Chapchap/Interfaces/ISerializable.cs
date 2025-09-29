namespace Chapchap.Interfaces
{
    public interface ISerializable
    {
        bool IsValid();
        string ToStringJSON();
    }
}