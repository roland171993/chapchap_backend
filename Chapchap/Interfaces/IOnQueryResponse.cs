using System.Data.SqlClient;

namespace Chapchap.Interfaces
{
    public interface IOnQueryResponse
    {
        void OnError();
        void OnSucces(SqlParameterCollection parameters);
    }
}