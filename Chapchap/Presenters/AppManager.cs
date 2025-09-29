﻿using System;
 using System.Collections.Generic;
 using Chapchap.Interfaces;
 using Chapchap.Utils;
 using System.Threading.Tasks;

 namespace Chapchap.Presenters
{
    public class AppManager:IOnManageDB
    {
        private const string TAG = "AppManager";
        
        public void Ini()
        {
            var dbLog = new DBLogPresenter();
            var dbEncryption = new DBEncryptionPresenter();
            var dbChapChap = new DBChapChapPresenter();
            var managerEncryption = new NoSQLInjectionManager();
            dbLog.Ini();
            dbEncryption.Ini();
            dbChapChap.Ini();
            managerEncryption.Ini();
        }

        public void UpdateSetting(bool isFullLogEnable)
        {
            Constants.ENABLE_FULL_LOG = isFullLogEnable;
        }

        public void StartRefreshSetting()
        {
            DedicatedToOneFreeCPU(() =>
            {
                using (var db = new DBChapChapPresenter())
                {
                    db.GetIsFullDebugBackendEnable();
                    // Will Fired UpdateSetting Auto
                }
            });
            
        }

        public static void DedicatedToOneFreeCPU(Action action)
        {
            // Avoid Multi Async Cause Confuse Log When CPU Buy
            if (Uti.IsNull(action))
            {
                Uti.NotifyLog(TAG, "DedicatedToOneFreeCPU",0,"Cannot perform Asyn Task cause Action is Null ....Uti.IsNull(action)");
                return;
            }
            else
            {
                Task.Run(action);
            }
        }
        public static Task<object> DedicatedToOneFreeCPURest(Func<object> action)
        {
            // Avoid Multi Async Cause Confuse Log When CPU Buy
            if (Uti.IsNull(action))
            {
                Uti.NotifyLog(TAG, "DedicatedToOneFreeCPU",0,"Cannot perform Asyn Task cause Action is Null ....Uti.IsNull(action)");
                return null;
            }
            else
            {
                return Task.Run(action);
            }
        }
    }
}