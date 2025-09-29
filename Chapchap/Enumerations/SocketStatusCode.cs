namespace Chapchap.Enumerations
{
    public enum SocketStatusCode
    {
        UNKNOW = 1,
        NORMAL = 1000,
        RESOURCE_GOING_AWAY = 1001,
        PROTOCOL_ERROR = 1002,
        BAD_DATA_RECEIVE_FORMAT = 1003,
        BAD_BODY_TO_SEND = 1007 ,
        VIOLAYES_POLICIES = 1008,
        TOO_LARGE_DATA_RECEIVED = 1009,
        COULD_NOT_BE_NEGOCIATE = 1010,
        UNEXPECT_ERROR = 1011
    }
}