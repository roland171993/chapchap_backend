using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Chapchap.Presenters;
using Chapchap.Utils;

namespace Chapchap.Controllers
{
    public class SettingsController : RestManager
    {
        private const string TAG = "SettingsController";
        
        [HttpGet] 
        [Route(Constants.ROUTE_SETTING_GET_REFRESH_ENABLE_FULL_LOG)] 
        public HttpResponseMessage RefreshIfFullLogEnable()
        {
            string msgLog = "Dont take Parameter:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "RefreshIfFullLogEnable", msgLog);

            var app = new AppManager();
            app.StartRefreshSetting();
            return Succes();
        }
        
        [HttpGet] 
        [Route(Constants.ROUTE_SETTING_GET_LOCK_APP)] 
        public async Task<HttpResponseMessage> LockBackEndApp()
        {
            string msgLog = "Dont take Parameter:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "LockBackEndApp", msgLog);
            
            return await ResponseFromOneFreeCPU(() =>
            {
                SocketManager.GetInstance.OnAppLock();
                return SuccesSimple();
            });
        }


    }
}
