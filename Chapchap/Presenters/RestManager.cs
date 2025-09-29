using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Chapchap.Utils;

namespace Chapchap.Presenters
{
    public class RestManager : ApiController
    {
        private const string TAG = "EncryptionsController";
        public async Task<HttpResponseMessage> ResponseFromOneFreeCPU(Func<object> action)
        {
            try
            {
                var t1 = AppManager.DedicatedToOneFreeCPURest(action);
                var res = await t1;
                if (res != null)
                {
                    Uti.NotifyLogCaseSomethingWrong(TAG, "ResponseFromOneFreeCPU",0," Response to Deliver:"+Uti.ToStringSerialized(res));
                    return Request.CreateResponse(HttpStatusCode.OK, res);
                }
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
            catch (Exception e)
            {
                Uti.OnErrorOrExceptionHappen(e, " ResponseFromOneFreeCPU ",TAG);
                return Request.CreateResponse(HttpStatusCode.NotFound);
            }
        }
        
        public HttpResponseMessage Succes()
        {
            return Request.CreateResponse(HttpStatusCode.OK, new
            {
                response = "ok"
            });
        }
        
        public object SuccesSimple()
        {
            return new
            {
                response = "ok"
            };
        }
        
        
    }
}