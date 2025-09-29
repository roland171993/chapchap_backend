using System;
using System.Collections.Generic;
using System.Timers;
using Chapchap.Enumerations;
using Chapchap.Interfaces;
using Chapchap.Models;
using Chapchap.Tasks;
using Chapchap.Utils;
using Newtonsoft.Json;
using nsoftware.IPWorksWS;

namespace Chapchap.Presenters
{
    public sealed class  SocketManager:IMobileAction
    {
        private const string TAG = "SocketManager";
        private static SocketManager instance = null;
        private static Object myObject = new Object();
        private Websocketserver server = null;
        private Timer timer = null;
        SortedDictionary<int,string> connectedDevices = new  SortedDictionary<int, string>();
        List<int> notBusyDevices  = new List<int>();
        private static SocketManager Instance
        {
            get
            {
                lock (myObject)
                {
                    if (Uti.IsNull(instance))
                    {
                        instance = new SocketManager();
                        instance.server = new Websocketserver();
                        instance.timer = new Timer();
                        instance.NotBusyDevices.Clear();
                        // Use new Address in Memory
                        instance.NotBusyDevices = new List<int>();
                        instance.connectedDevices.Clear();
                        // Use new Address in Memory
                        instance.connectedDevices = new SortedDictionary<int, string>();
                    }
                    else
                    {
                        if (Uti.IsNull(instance.server))
                        {
                            instance = null;
                            instance = new SocketManager();
                            instance.server = new Websocketserver();
                            instance.timer = new Timer();
                            instance.NotBusyDevices.Clear();
                            // Use new Address in Memory
                            instance.NotBusyDevices = new List<int>();
                            instance.connectedDevices.Clear();
                            // Use new Address in Memory
                            instance.connectedDevices = new SortedDictionary<int, string>();
                        }
                    }
                    return instance;
                }
            }
            set { instance = value; }
        }

        public static SocketManager GetInstance
        {
            get
            {
                // Thread Synchronisation: Everybody en Rang
//                lock (Instance) Already done Once See get instance
//                {
//                    return Instance;
//                }
                return Instance;
                
            }
        }

        public SortedDictionary<int, string> ConnectedDevices
        {
            get
            {
                lock (this)
                {
                    if (Uti.IsNull(connectedDevices))
                    {
                        connectedDevices = new SortedDictionary<int, string>();
                    }
                    return connectedDevices;
                }
            }
            set { connectedDevices = value; }
        }

        public List<int> NotBusyDevices
        {
            get
            {
                lock (this)
                {
                    if (Uti.IsNull(notBusyDevices))
                    {
                        notBusyDevices = new List<int>();
                    }
                    return notBusyDevices;
                }
                
            }
            set { notBusyDevices = value; }
        }

        public string GetUrl()
        {
            lock (this)
            {
                if (Uti.IsNull(server))
                {
                    Uti.NotifyLog(TAG, "GetUrl",0,"Server is Null should not be ...Uti.IsNull(server)");
                    return "";
                }
                else
                {
                    string url = Uti.Clone(server.LocalHost);
                    if (Uti.IsNullOrEmpty(url))
                    {
                        return "";
                    }
                    else
                    {
                        return url;
                    }
                }
            }
        }
        public string GetPort()
        {
            lock (this)
            {
                if (Uti.IsNull(server))
                {
                    Uti.NotifyLog(TAG, "GetPort",0,"Server is Null should not be ...Uti.IsNull(server)");
                    return "";
                }
                else
                {
                    int port = server.LocalPort;
                    if (Uti.IsNullNegativeOrZero(port))
                    {
                        return null;
                    }
                    else
                    {
                        return port+"";
                    }
                }
            }
        }


        public void Ini()
        {
            lock (this)
            {
                if (Uti.IsNull(server))
                {
                    Uti.NotifyLog(TAG, "Ini",0,"Server is Null should not be ...Uti.IsNull(server)");
                    return;
                }
                else
                {
                    if (Uti.IsNull(timer))
                    {
                        Uti.NotifyLog(TAG, "Ini",0,"timer is Null should not be because we need to send SMS startSendSMS every 3 second ...Uti.IsNull(timer)");
                        return;
                    }
                    else
                    {
                        string ip = Uti.GetServerIP();
                        if (Uti.IsNull(ip))
                        {
                            Uti.NotifyLog(TAG, "Ini",0,"No Ip address found With GetServerIP ...Uti.IsNull(ip)");
                            return;
                        }
                        else
                        {
                            server.RuntimeLicense    = Constants.RUNTIME_LICENCE;
                            server.ConnectionBacklog = Constants.SOCKET_CONNECTION_BACKLOG_LENGTH;
                            server.DefaultTimeout    = Constants.TIME_OUT_SOCKET_INFINI;
                            server.LocalPort         = Constants.SOCKET_LISTEN_PORT;
                            server.LocalHost         = ip;
                            server.Listening         = true;
                            //  to buffer the message internally until the complete message is received 
                            server.Config("BufferMessage=True"); 
                        
                            // Add Listener
                            server.OnError += OnErrorOrExceptionHappen;
                            server.OnConnected += OnClientConnected;
                            server.OnConnectionRequest += OnClientRequestConnection;
                            server.OnDataIn += OnMessageReceived;
                            server.OnDisconnected += OnClientDisconnected;
                            server.OnReadyToSend += ClientReadToSendAfterFailed;
                            
                            // Send SMS Stored for Specific operator
                            timer.SynchronizingObject = null; // Stop after stop()or Dipose
                            timer.Interval = Constants.TIMER_DELAY_3_SECONDS;
                            timer.Elapsed += OnTimerSendSMSTime;
                            timer.AutoReset = true;
                            timer.Enabled = true;
                            timer.Start();
                        
                            Uti.NotifyLog(TAG, "Ini",0,"Socket Server Start Succeffully ip :"+server.LocalHost +"\n"+ " Port "+server.LocalPort);
                            return;
                        }
                    }
                }
            }
        }

        private void OnTimerSendSMSTime(object sender, ElapsedEventArgs e)
        {
            lock (this)
            {
                timer.Stop();
                AppManager.DedicatedToOneFreeCPU((() =>
                {
                    Uti.NotifyLogCaseSomethingWrong(TAG, " OnTimerSendSMSTime",0," Fired");
                    PerformStartSendSMS("OnTimerSendSMSTime",false,0);
                    // Fix Too many Waiting Call
                    timer.Start();
                }));
            }
        }

        public void PerformStartSendSMS(string functName, bool caseSendImmediatly, int idJobPhoneToUse)
        {
            lock (this)
            {
                Action<DBChapChapPresenter,int> playSend = (db,idJobPhone) =>
                {
                    if (Uti.IsNull(db))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG, functName,0," db instance is Null from Action<DBChapChapPresenter,int> playSend...Uti.IsNull(db)");
                        return;
                    }
                    else
                    {
                        NotBusyDevicesRemove(idJobPhone);
                        db.StartSendSMS(idJobPhone);
                        Uti.NotifyLogCaseSomethingWrong(TAG, functName,0," StartSendSMS Fired For Mobile JobPhoneID:"+idJobPhone);
                        return;
                    }
                }; 
                if (Uti.IsNull(NotBusyDevices))
                {
                    Uti.NotifyLogCaseSomethingWrong(TAG, functName,0," Bad Devices ...Uti.IsNull(NotBusyDevices)");
                    return;
                }
                else
                {
                    // See in Log
                    Uti.NotifyLogCaseSomethingWrong(TAG, functName,0," NotBusyDevices Size:"+NotBusyDevices.Count);
                        
                    if (NotBusyDevices.Count == 0)
                    {
                        // No device Found
                        Uti.NotifyLogCaseSomethingWrong(TAG, functName,0," No Device Found In List  ...NotBusyDevices.Count == 0");
                        return;
                    }
                    else
                    {
                        // CountMissed :It already powerfull and async to add it
                        using (var db = new DBChapChapPresenter())
                        {
                            if (caseSendImmediatly)
                            {
                                playSend(db,idJobPhoneToUse);
                                return;
                            }
                            else
                            {
                                // 1 or More Devices
                                if (!db.NeedSendSMS())
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG, functName,0," No need to send SMS mean there is No SMS in tab to SendJob ...!db.NeedSendSMS()");
                                    return;
                                }
                                else
                                {
                                    if (NotBusyDevices.Count > 1)
                                    {
                                        /*
                                         * JobPhone 1 => CPU N°1 = Same as PerformStartSendSMS and Call timer.Start(); at End
                                         * JobPhone 2 => CPU N°2
                                         * JobPhone 3 => CPU N°3
                                         */
                                        for (int i = 1; i < NotBusyDevices.Count; i++)
                                        {
                                            // Use 2 other CPU  for 2 other Phone
                                            var idJobPhone = NotBusyDevices[i];
                                            if (Uti.IsNullNegativeOrZero(idJobPhone))
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG, functName,0,"bad IdJobPhone ...Uti.IsNullNegativeOrZero(idJobPhone)...IdJobPhone:"+Uti.ToStringNonNull(idJobPhone));
                                                return;
                                            }
                                            else
                                            {
                                                /*
                                                 * Dont Send Twice Example 2 X retrait 50 000 or Send 2 SMS avoided
                                                 * We will retore if faild Send or when Device send not busy anymore
                                                 */
                                                playSend(db,idJobPhone);
                                                // Go to Next
                                            }
                                        }
                                    }
                                    // Use same CPU for Last Phone If there is 2 or 3 Connected
                                    if (Uti.IsNullNegativeOrZero(NotBusyDevices[0]))
                                    {
                                        Uti.NotifyLogCaseSomethingWrong(TAG, functName,0,"bad IdJobPhone ...Uti.IsNullNegativeOrZero(NotBusyDevices[0])...NotBusyDevices[0]:"+Uti.ToStringNonNull(NotBusyDevices[0]));
                                        return;
                                    }
                                    else
                                    {
                                        /*
                                         * Dont Send Twice Example 2 X retrait 50 000 or Send 2 SMS avoided
                                         * We will retore if faild Send or when Device send not busy anymore
                                         */
                                        playSend(db,NotBusyDevices[0]);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            
        }

        private void ClientReadToSendAfterFailed(object sender, WebsocketserverReadyToSendEventArgs e)
        {
            lock (this)
            {
                if (Uti.IsNull(e))
                {
                    Uti.NotifyLog(TAG, "ClientReadToSendAfterFailed",0,"Client disconnected but WebsocketserverReadyToSendEventArgs IS NULL...Uti.IsNull(e)");
                    return;
                }
                else
                {
                    string connectionId = e.ConnectionId;
                    if (Uti.IsNullOrEmpty(connectionId))
                    {
                        Uti.NotifyLog(TAG, "ClientReadToSendAfterFailed",0," connectionId IS NULL OR EMPTY...Uti.IsNullOrEmpty(connectionId)");
                        return;
                    }
                    else
                    {
                        Uti.NotifyLog(TAG, "ClientReadToSendAfterFailed",0," Client is Now Ready to Send connectionId: "+connectionId);
                        return;
                    }
                }
            }
        }

        private void OnClientDisconnected(object sender, WebsocketserverDisconnectedEventArgs e)
        {
            lock (this)
            {
               if (Uti.IsNull(e))
               {
                   Uti.NotifyLog(TAG, "OnClientDisconnected",0,"Client disconnected but WebsocketserverDisconnectedEventArgs IS NULL...Uti.IsNull(e)");
                   return;
               }
               else
               {
                   string connectionId = e.ConnectionId;
                   string description = e.Description;
                   if (Uti.IsNullOrEmpty(connectionId))
                   {
                       Uti.NotifyLog(TAG, "OnClientDisconnected",0," connectionId IS NULL OR EMPTY...Uti.IsNullOrEmpty(connectionId)");
                       return;
                   }
                   else
                   {
                       if (Uti.IsNullOrEmpty(description))
                       {
                           Uti.NotifyLog(TAG, "OnClientDisconnected",0," description IS NULL OR EMPTY...Uti.IsNullOrEmpty(description)");
                           return;
                       }
                       else
                       {
                           if (Uti.IsNull(server))
                           {
                               Uti.NotifyLog(TAG, "OnClientDisconnected",0," server to get total connected count is null...Uti.IsNull(server)");
                               return;
                           }
                           else
                           {
                               DeviceRemove(connectionId);
                               int totalConnected = server.Connections.Count;
                               int statusCode = e.StatusCode;
                               if (Enum.IsDefined(typeof(SocketStatusCode), statusCode))
                               {
                                   SocketStatusCode found = (SocketStatusCode)statusCode;
                            
                                   Uti.NotifyLog(TAG, "OnClientDisconnected",0," CODE SocketStatusCode :"+found.ToString()
                                                                                                         +"\n"+ " Description: "+description
                                                                                                         +"\n"+ " ConnectiondID: "+connectionId
                                                                                                         +"\n"+ " totalConnected: "+totalConnected);
                                   return;
                               }
                               else
                               {
                                   // NOT In ENUM
                                   Uti.NotifyLog(TAG, "OnClientDisconnected",0," Disconnected CODE SocketStatusCode NOT FOUND ="+statusCode
                                                                                                                                +"\n"+ " Description: "+description
                                                                                                                                +"\n"+ " ConnectiondID:"+connectionId
                                                                                                                                +"\n"+ " totalConnected: "+totalConnected);
                                   return;
                               }
                           }
                       }
                   }
               } 
            }
            
        }

//        private void OnMessageReceived(object sender, WebsocketserverDataInEventArgs e)
//        {
//            lock (this)
//            {
//                // In Backend Log Only one Time
//                Uti.NotifyLog(TAG, "OnMessageReceived",0,"New Incomming message Arrive It suppose come from Mobile");
//                AppManager.DedicatedToOneFreeCPU(() =>
//                {
//                    if (Uti.IsNull(e))
//                    {
//                        Uti.NotifyLog(TAG, "OnMessageReceived",0,"New Incomming message but WebsocketserverDataInEventArgs IS NULL...Uti.IsNull(e)");
//                        return;
//                    }
//                    else
//                    {
//                        // Check if JSON & has Id Mobile & Save Mobile Log or SMS
//                        // Check if Connections List +1 when new Connection & Connections List -1 when new Disconnection
//                        string content = e.Text;
//                        string connectionID = e.ConnectionId;
//                        if (Uti.IsNullOrEmpty(connectionID))
//                        {
//                            Uti.NotifyLog(TAG, "OnMessageReceived",0,"New Incomming message but connectionID IS NULL or Empty...Uti.IsNullOrEmpty(connectionID)");
//                            return;
//                        }
//                        else
//                        {
//                            if (Uti.IsNullOrEmpty(content))
//                            {
//                                Uti.NotifyLog(TAG, "OnMessageReceived",0,"New Incomming message but Text IS NULL or Empty...Uti.IsNullOrEmpty(content)");
//                                return;
//                            }
//                            else
//                            {
//                                using (var logManager = new DBLogPresenter())
//                                {
//                                     using (var msgMobile = new MobileResponse())
//                                     {
//                                         // Check if Contain SQL Injection
//                                         if (!msgMobile.IsValidAfterFillFromString(content))
//                                         {
//                                             // Case Message May be SQLInjection ... Encrypt before Save
//                                             string encrypted = MobileTask.EncodeMessageContainSQLInjectionToDisable(content);
//                                             if (Uti.IsNullOrEmpty(encrypted))
//                                             {
//                                                 logManager.SaveBackEnd(Constants.ENCRYPTION_TO_DISABLE_INJECTTION_FAILED);
//                                             }
//                                             else
//                                             {
//                                                 string full = Constants.ENCRYPTION_LEFT_MESSAGE+ encrypted;
//                                                 logManager.SaveBackEnd(full);
//                                             }
//                                             Uti.NotifyLog(TAG, "OnMessageReceived",0,"Case Message May be SQLInjection : Not Mobile Message Received Watch SaveBackEnd"
//                                                                                                                                 +"\n"+" ConnectionId:"+connectionID);
//                                             return;
//                                         }
//                                         else
//                                         {
//                                            
//                                             // Case From Mobile
//                                             switch (msgMobile.Code)
//                                             {
//                                                 case Constants.CODE_RESPONSE_MOBILE_ID_JOB_PHONE:
//                                                     DeviceAdd(msgMobile.IdJobPhone,connectionID);
//                                                     break;
//                                                 case Constants.CODE_RESPONSE_MOBILE_NOT_BUSY:
//                                                     NotBusyDeviceAdd(msgMobile.IdJobPhone);
//                                                     break;
//                                             }
//                                             // Log Message
//                                             using (var task = new MobileTask())
//                                             {
//                                                 using (var cloneMobile = Uti.Clone(msgMobile))
//                                                 {
//                                                     if (Uti.IsNull(cloneMobile))
//                                                     {
//                                                         Uti.NotifyLog(TAG, "OnMessageReceived",0,"Clone IS NULL...Uti.IsNull(cloneMobile)");
//                                                         return;
//                                                     }
//                                                     else
//                                                     {
//                                                         // Remove All Injection like SQL Injection
//                                                         if (!task.EncodeToNoSQLInjectionOk(cloneMobile))
//                                                         {
//                                                             // OnBadSMS already Saved
//                                                             return;
//                                                         }
//                                                         else
//                                                         {
//                                                             string msg = task.BodyWithNoSqlInjection;
//                                                             if (Uti.IsNullOrEmpty(msg))
//                                                             {
//                                                                 Uti.NotifyLog(TAG, "OnMessageReceived",0,"msg IS NULL or EMPTY mean BodyWithNoSqlInjection IS null or empty...Uti.IsNullOrEmpty(msg))");
//                                                                 return;
//                                                             }
//                                                             else
//                                                             {
//                                                                 // May Be Log or SMS
//                                                                 logManager.SaveMobile(msg,cloneMobile.IdJobPhone);
//                                                                
//                                                                
//                                                                 if (!cloneMobile.isSMS())
//                                                                 {
//                                                                     // Log Already Saved with SaveMobile
//                                                                     return;
//                                                                 }
//                                                                 else
//                                                                 {
//                                                                     // Save SMS forever will not be delete later
//                                                                     logManager.SaveSMSReceived(cloneMobile.Sms, cloneMobile.UniqueDeviceId,cloneMobile.PhoneNumber, cloneMobile.IdJobPhone);
//                                                                    
//                                                                     task.ProcesseAndRunDBQuery(cloneMobile, msg);
//                                                                 }
//                                                             }
//                                                            
//                                                         }
//                                                     }
//                                                 };
//                                             }
//                                         }
//                                     };   
//                                }
//
//                            }
//                        }
//
//                    }
//                });
//                
//            }
//        }

        private void OnMessageReceived(object sender, WebsocketserverDataInEventArgs e)
        {
            lock (this)
            {
                // In Backend Log Only one Time
                Uti.NotifyLog(TAG, "OnMessageReceived",0,"New Incomming message Arrive It suppose come from Mobile");
                AppManager.DedicatedToOneFreeCPU(() =>
                {
                    var m = new MobileResponse();
                    m.Code = Constants.CODE_CASE_FINISH_SEND_SMS;
                    m.Log = "milou";
                    m.Sms = e.Text.Trim();
                    m.Other = "lilou other";
                    m.BatteryPercent = "77%";
                    m.FreeSpace = 276767;
                    m.PhoneNumber = "0554007371";
                    m.DateOnMobile = 124256262;
                    // m.MoneyGiven = int.Parse(e.Text.Trim());
                    m.IdJobPhone = 1;
                    m.TotalSimCard = 2;
                    m.UniqueDeviceId = "myUnique Id";
                    m.TotalSmsSendFaildDraft = 2;
                    m.TotalSmsWaitingOnMobile = 2;
                    m.NumTransac = "2ZAZSA";
                    m.ServerPhone = "445";
                    DeviceAdd(m.IdJobPhone,e.ConnectionId);
                    

                    // Log Message
                    /*
                     * var task = new MobileTask();
                       using (var cloneMobile = Uti.Clone(msgMobile))
                     */
                    using (var task = new MobileTask())
                    {
                        using (var cloneMobile = Uti.Clone(m))
                        {
                            if (Uti.IsNull(cloneMobile))
                            {
                                Uti.NotifyLog(TAG, "OnMessageReceived", 0, "Clone IS NULL...Uti.IsNull(cloneMobile)");
                                return;
                            }
                            else
                            {
                                // Remove All Injection like SQL Injection
                                if (!task.EncodeToNoSQLInjectionOk(cloneMobile))
                                {
                                    // OnBadSMS already Saved
                                    return;
                                }
                                else
                                {
                                    string msg = task.BodyWithNoSqlInjection;
                                    if (Uti.IsNullOrEmpty(msg))
                                    {
                                        Uti.NotifyLog(TAG, "OnMessageReceived", 0, "msg IS NULL or EMPTY mean BodyWithNoSqlInjection IS null or empty...Uti.IsNullOrEmpty(msg))");
                                        return;
                                    }
                                    else
                                    {
                                        // May Be Log or SMS
                                        var logManager = new DBLogPresenter();
                                        logManager.SaveMobile(msg, cloneMobile.IdJobPhone);

                                        if (!cloneMobile.isSMS())
                                        {
                                            // Log Already Saved with SaveMobile
                                            return;
                                        }
                                        else
                                        {
                                            // Save SMS forever will not be delete later
                                            logManager.SaveSMSReceived(cloneMobile.Sms, cloneMobile.UniqueDeviceId,
                                                cloneMobile.PhoneNumber, cloneMobile.IdJobPhone);

                                            task.ProcesseAndRunDBQuery(cloneMobile, msg);
                                        }
                                    }
                                }
                            }
                        }
                    }
                });
                
            }
        }


        private void PlayTests()
        {
            var m = new MobileResponse();
            m.Code = Constants.CODE_RESPONSE_MOBILE_ID_JOB_PHONE;
            m.Log = "milou";
            m.Sms = "sdm";
            m.Other = "lilou other";
            m.BatteryPercent = "77%";
            m.FreeSpace = 276767;
            m.PhoneNumber = "0554007358";
            m.DateOnMobile = 124256262;
            m.IdJobPhone = 1;
            m.TotalSimCard = 2;
            m.UniqueDeviceId = "myUnique Id";
            m.TotalSmsSendFaildDraft = 2;
            m.TotalSmsWaitingOnMobile = 2;
            
            string strJSON = JsonConvert.SerializeObject(m, Formatting.Indented);
            Uti.ToLog(TAG, "PlayTests"+"MobileResponse strJSON: "+strJSON);
        }

        private void OnClientRequestConnection(object sender, WebsocketserverConnectionRequestEventArgs e)
        {
            lock (this)
            {
                if (Uti.IsNull(e))
                {
                    Uti.NotifyLog(TAG, "OnClientRequestConnection",0,"New Client Request Connection but WebsocketserverConnectionRequestEventArgs IS NULL...Uti.IsNull(e)");
                    return;
                }
                else
                {
                    e.Accept = Constants.SOCKET_ACCEPT_ALL_NEW_CONNECTION_IS_ENABLE;
                    if (Uti.IsNullOrEmpty(e.Address))
                    {
                        Uti.NotifyLog(TAG, "OnClientRequestConnection",0,"New Client Request Connection but not ip address found ...Uti.IsNullOrEmpty(e.Address)");
                        return;
                    }
                    else
                    {
                        Uti.NotifyLog(TAG, "OnClientRequestConnection",0,"New Client Request Connection IP Address:"+e.Address + " Port:"+e.Port);
                        return;
                    }
                }
            }
        }

        private void OnClientConnected(object sender, WebsocketserverConnectedEventArgs e)
        {
            lock (this)
            {
                if (Uti.IsNull(e))
                {
                    Uti.NotifyLog(TAG, "OnClientConnected",0,"New Client Connected but WebsocketserverConnectedEventArgs IS NULL...Uti.IsNull(e)");
                    return;
                }
                else
                {
                    string connectionId = e.ConnectionId;
                    if (Uti.IsNullOrEmpty(connectionId))
                    {
                        Uti.NotifyLog(TAG, "OnClientConnected",0,"New Client Connected but ConnectionId Is Null or Empty...Uti.IsNullOrEmpty(connectionId)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNull(server))
                        {
                            Uti.NotifyLog(TAG, "OnClientDisconnected",0," server to get total connected count is null...Uti.IsNull(server)");
                            return;
                        }
                        else
                        {
                            int totalConnected = server.Connections.Count;
                            Uti.NotifyLog(TAG, "OnClientConnected",0,"New client Connected Succesfully ConnectionId: "+connectionId +" totalConnected:"+totalConnected);
                            
                            // Send Need idJOBPhone to paired with connection string
                            SendQuery(connectionId, Constants.CODE_FOR_MOBILE_NEED_ID_JOB_PHONE);
                        }
                    }
                }
            }
        }

        public void OnAppLock()
        {
            lock (this)
            {
                Uti.NotifyLog(TAG, "OnAppLock",0," Fired");
                if (Uti.IsNull(server))
                {
                    Uti.NotifyLog(TAG, "OnAppLock",0," Server instance Not found ...Uti.IsNull(server)");
                    return;
                }
                else
                {
                    if (ConnectedDevices.Count <= 0)
                    {
                        Uti.NotifyLog(TAG, "OnAppLock",0," Not device Connected Count = 0 so nothing so shutdown ...ConnectedDevices.Count <= 0");
                        return;
                    }
                    else
                    {
                        // 1 or More Devices
                        foreach (var item in ConnectedDevices)
                        {
                            decimal idJobPhone = item.Key;
                            string connectionID = item.Value;
                            if (Uti.IsNullNegativeOrZero(idJobPhone))
                            {
                                Uti.NotifyLog(TAG, "OnAppLock",0,"cannot shutdown device cause bad IdJobPhone ...Uti.IsNullNegativeOrZero(idJobPhone)...IdJobPhone:"+Uti.ToStringNonNull(idJobPhone));
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(connectionID))
                                {
                                    Uti.NotifyLog(TAG, "OnAppLock",0,"cannot shutdown device cause bad connectionID ...Uti.IsNullOrEmpty(connectionID)...connectionID:"+Uti.ToStringNonNull(connectionID));
                                    return;
                                }
                                else
                                {
                                    SendQuery(connectionID,Constants.CODE_FOR_MOBILE_APP_LOCK_SHUTDOWN);
                                    server.Disconnect(connectionID);
                                    Uti.NotifyLog(TAG, "OnAppLock",0, " Tell mobile To Shutdown cause App lock ....idJobPhone:"+idJobPhone+" connectionID:"+connectionID);
                                }
                            }
                        }
                        // Disable Receive Message
                        server.Listening = false;
                    }
                }
            }
        }
        
        public void OnAppUnlock()
        {
            lock (this)
            {
                Uti.NotifyLog(TAG, "OnAppUnlock",0," Fired");
                if (Uti.IsNull(server))
                {
                    Uti.NotifyLog(TAG, "OnAppUnlock",0," Server instance Not found ...Uti.IsNull(server)");
                    return;
                }
                else
                {
                    // Enable Receive Message
                    server.Listening = true;
                    if (ConnectedDevices.Count <= 0)
                    {
                        Uti.NotifyLog(TAG, "OnAppUnlock",0," Not device Connected Count = 0 so not one to say give me message to process ...ConnectedDevices.Count <= 0");
                        return;
                    }
                    else
                    {
                        // 1 or More Devices
                        foreach (var item in ConnectedDevices)
                        {
                            decimal idJobPhone = item.Key;
                            string connectionID = item.Value;
                            if (Uti.IsNullNegativeOrZero(idJobPhone))
                            {
                                Uti.NotifyLog(TAG, "OnAppUnlock",0,"cannot tell mobile give me message to process cause bad IdJobPhone ...Uti.IsNullNegativeOrZero(idJobPhone)...IdJobPhone:"+Uti.ToStringNonNull(idJobPhone));
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(connectionID))
                                {
                                    Uti.NotifyLog(TAG, "OnAppUnlock",0,"cannot tell mobile give me message to process cause bad connectionID ...Uti.IsNullOrEmpty(connectionID)...connectionID:"+Uti.ToStringNonNull(connectionID));
                                    return;
                                }
                                else
                                {
                                    SendQuery(connectionID,Constants.CODE_FOR_MOBILE_APP_UNLOCK);
                                    Uti.NotifyLog(TAG, "OnAppUnlock",0, " Tell mobile To Restart Sending cause App Unlock ....idJobPhone:"+idJobPhone+" connectionID:"+connectionID);
                                }
                            }
                        }
                    }
                }
                
            }
        }

        private void SendQuery(string connectionID, string code)
        {
            lock (this)
            {
                if (Uti.IsNullOrEmpty(connectionID))
                {
                    Uti.NotifyLog(TAG, "SendQuery",0,"connectionID is Null or Empty ...Uti.IsNullOrEmpty(connectionID)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(code))
                    {
                        Uti.NotifyLog(TAG, "SendQuery",0,"code is Null or Empty ...Uti.IsNullOrEmpty(code)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNull(server))
                        {
                            Uti.NotifyLog(TAG, "SendQuery",0,"server is Null ...Uti.IsNull(server)");
                            return;
                        }
                        else
                        {
                            using (var msg = new MobileQuery())
                            {
                                msg.Code = code;
                                msg.TimeOnServer = Uti.GetTimeNow();
                                string jsonMsg = msg.ToStringJSON(true,false,false);
                                if (Uti.IsNullOrEmpty(jsonMsg))
                                {
                                    Uti.NotifyLog(TAG, "SendQuery",0,"Cannot Send cause jsonMsg is Null or Empty Mean Content is Invalid SomeWhere By VALIDATOR...Uti.IsNullOrEmpty(jsonMsg)");
                                    return;
                                }
                                else
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG, "SendQuery", 0, " Message Sended server.SendText " + Uti.Clone(msg));
                                    server.SendText(connectionID,jsonMsg);
                                    return;
                                }
                                
                            }
                        }
                    }
                }
                
            }
        }

        private void SendQuerySMS(int idJobPhone, string phoneNumber, string message)
        {
            lock (this)
            {
                if (Uti.IsNullOrEmpty(phoneNumber))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "SendQuerySMS",1,"phoneNumber is Null or Empty ...Uti.IsNullOrEmpty(phoneNumber)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(message))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "SendQuerySMS",1,"message is Null or Empty ...Uti.IsNullOrEmpty(message)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(idJobPhone))
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "SendQuerySMS",0,"idJobPhone is Null or Negative or Zero ...Uti.IsNullNegativeOrZero(idJobPhone)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNull(server))
                            {
                                // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                NotBusyDeviceAdd(idJobPhone);
                                Uti.NotifyLog(TAG, "SendQuerySMS",1,"server is Null ...Uti.IsNull(server)");
                                return;
                            }
                            else
                            {
                                using (var msg = new MobileQuery())
                                {
                                    msg.Code = Constants.CODE_FOR_MOBILE_SEND_SMS;
                                    msg.TimeOnServer = Uti.GetTimeNow();
                                    msg.PhoneNumber = phoneNumber;
                                    msg.Message = message;
                                    string jsonMsg = msg.ToStringJSON(false,true,false);
                                    if (Uti.IsNullOrEmpty(jsonMsg))
                                    {
                                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                        NotBusyDeviceAdd(idJobPhone);
                                        Uti.NotifyLog(TAG, "SendQuerySMS",1,"Cannot Send cause jsonMsg is Null or Empty Mean Content is Invalid SomeWhere By VALIDATOR...Uti.IsNullOrEmpty(jsonMsg)");
                                        return;
                                    }
                                    else
                                    {
                                        SendString(jsonMsg,idJobPhone);
                                        return;
                                    }
                                
                                }
                            }
                        }
                    }
                }
            }
        }

        public void SendMessage(int idJobPhone, MobileQuery msg)
        {
            lock (this)
            {
                if (Uti.IsNullNegativeOrZero(idJobPhone))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "SendMessage",0,"phoneNumber is Null or Empty ...Uti.IsNullOrEmpty(phoneNumber)");
                    return;
                }
                else
                {
                    if (Uti.IsNull(server))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "SendMessage",0,"server is Null ...Uti.IsNull(server)");
                        return;
                    }
                    else
                    {
                        using (msg)
                        {
                            string jsonMsg = msg.ToStringJSON(true,false,false);
                            if (Uti.IsNullOrEmpty(jsonMsg))
                            {
                                // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                NotBusyDeviceAdd(idJobPhone);
                                Uti.NotifyLog(TAG, "SendMessage", 0,
                                    "Cannot Send cause jsonMsg is Null or Empty  Mean Content is Invalid SomeWhere By VALIDATOR...Uti.IsNullOrEmpty(jsonMsg)");
                                return;
                            }
                            else
                            {
                                SendString(jsonMsg, idJobPhone);
                                return;
                            }
                        }
                    }
                }
            }
        }
        
        public void SendMessageWithoutAddToBusyArray(int idJobPhone, MobileQuery msg)
        {
            lock (this)
            {
                if (Uti.IsNullNegativeOrZero(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "SendMessageWithoutAddToBusyArray",0,"idJobPhone is Null or Empty ...Uti.IsNullNegativeOrZero(idJobPhone))");
                    return;
                }
                else
                {
                    if (Uti.IsNull(server))
                    {
                        Uti.NotifyLog(TAG, "SendMessageWithoutAddToBusyArray",0,"server is Null ...Uti.IsNull(server)");
                        return;
                    }
                    else
                    {
                        using (msg)
                        {
                            string jsonMsg = msg.ToStringJSON(true,false,false);
                            if (Uti.IsNullOrEmpty(jsonMsg))
                            {
                                Uti.NotifyLog(TAG, "SendMessageWithoutAddToBusyArray", 0,"Cannot Send cause jsonMsg is Null or Empty  Mean Content is Invalid SomeWhere By VALIDATOR...Uti.IsNullOrEmpty(jsonMsg)");
                                return;
                            }
                            else
                            {
                                SendStringWithoutAddToBusyArray(jsonMsg, idJobPhone);
                                return;
                            }
                        }
                    }
                }
            }
        }

        
        private void SendQueryRetrait(int idJobPhone, string phoneNumber, decimal amount)
        {
            lock (this)
            {
                if (Uti.IsNullOrEmpty(phoneNumber))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "SendQueryRetrait",0,"phoneNumber is Null or Empty ...Uti.IsNullOrEmpty(phoneNumber)");
                    return;
                }
                else
                {
                    if (amount <= 0)
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "SendQueryRetrait",0,"Retrait Bad money detected o stop query ...amount <= 0");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(idJobPhone))
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "SendQueryRetrait",0,"idJobPhone is Null or Negative or Zero ...Uti.IsNullNegativeOrZero(idJobPhone)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNull(server))
                            {
                                // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                NotBusyDeviceAdd(idJobPhone);
                                Uti.NotifyLog(TAG, "SendQueryRetrait",0,"server is Null ...Uti.IsNull(server)");
                                return;
                            }
                            else
                            {
                                using (var msg = new MobileQuery())
                                {
                                    msg.Code = Constants.CODE_FOR_MOBILE_PERFORM_RETRAIT;
                                    msg.TimeOnServer = Uti.GetTimeNow();
                                    msg.PhoneNumber = phoneNumber;
                                    msg.Amount = amount;
                                    string jsonMsg = msg.ToStringJSON(false,false,true);
                                    if (Uti.IsNullOrEmpty(jsonMsg))
                                    {
                                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                        NotBusyDeviceAdd(idJobPhone);
                                        Uti.NotifyLog(TAG, "SendQueryRetrait",0,"Cannot Send cause jsonMsg is Null or Empty  Mean Content is Invalid SomeWhere By VALIDATOR...Uti.IsNullOrEmpty(jsonMsg)");
                                        return;
                                    }
                                    else
                                    {
                                        SendString(jsonMsg,idJobPhone);
                                        return;
                                    }
                                
                                }
                            }
                        }
                    }
                }
            }
        }

        private void OnErrorOrExceptionHappen(object sender, WebsocketserverErrorEventArgs e)
        {
            lock (this)
            {
                if (Uti.IsNull(e))
                {
                    Uti.NotifyLog(TAG, "OnErrorOrExceptionHappen",0,"Error Happen but object is Null ...Uti.IsNull(e)");
                    return;
                }
                else
                {
                    string connectionId = e.ConnectionId;
                    string description = e.Description;
                    if (Uti.IsNullOrEmpty(connectionId))
                    {
                        Uti.NotifyLog(TAG, "OnErrorOrExceptionHappen",0," connectionId IS NULL OR EMPTY...Uti.IsNullOrEmpty(connectionId)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(description))
                        {
                            Uti.NotifyLog(TAG, "OnErrorOrExceptionHappen",0," description IS NULL OR EMPTY...Uti.IsNullOrEmpty(description)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNull(server))
                            {
                                Uti.NotifyLog(TAG, "OnErrorOrExceptionHappen",0," server to get total connected count is null...Uti.IsNull(server)");
                                return;
                            }
                            else
                            {
                                int totalConnected = server.Connections.Count;
                                int i = e.ErrorCode;
                                if (Enum.IsDefined(typeof(SocketError), i))
                                {
                                    SocketError found = (SocketError)i;
                                
                                    Uti.NotifyLog(TAG, "OnErrorOrExceptionHappen",0,"Error Happen CODE SocketError :"+found.ToString()
                                                                                                                     +"\n"+ " Description: "+description
                                                                                                                     +"\n"+ " ConnectiondID: "+connectionId
                                                                                                                     +"\n"+ " totalConnected: "+totalConnected);
                                    return;
                                }
                                else
                                {
                                    // NOT In ENUM
                                    Uti.NotifyLog(TAG, "OnErrorOrExceptionHappen",0,"Error Happen CODE SocketError NOT FOUND ="+i
                                                                                                                               +"\n"+ " Description: "+description
                                                                                                                               +"\n"+ " ConnectiondID: "+connectionId
                                                                                                                               +"\n"+ " totalConnected: "+totalConnected);
                                    return;
                                }
                            }
                        }
                    }
                }
            }
        }

        public void NotBusyDeviceAdd(int idJobPhone)
        {
            lock (this)
            {
                if (Uti.IsNullNegativeOrZero(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "NotBusyDeviceAdd",1,"idJobPhone is NULL... Uti.IsNullNegativeOrZero(idJobPhone)");
                    return;
                }
                else
                {
                    if (NotBusyDevices.Count >= Constants.MAX_DEVICE_NEAR_LIMIT)
                    {
                        Uti.NotifyLog(TAG, "NotBusyDeviceAdd",2,"WARNING: There is too much device Connected for foreacheLoop will Cost more time.Constants.MAX_DEVICE_NEAR_LIMIT");
                    }

                    if (NotBusyDevices.Contains(idJobPhone))
                    {
                        NotBusyDevices.Remove(idJobPhone);
                    }
                    NotBusyDevices.Add(idJobPhone);
                    Uti.NotifyLogCaseSomethingWrong(TAG, "NotBusyDeviceAdd",2,"New Device Added List is "+Uti.ToStringSerialized(NotBusyDevices));
                }
            }
        }

        private void DeviceAdd(int idJobPhone, string connectionID)
        {
            lock (this)
            {
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "DeviceAdd",0,"idJobPhone is NULL... Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(connectionID))
                    {
                        Uti.NotifyLog(TAG, "DeviceAdd",0,"connectionID is NULL or EMPTY... Uti.IsNullOrEmpty(connectionID)");
                        return;
                    }
                    else
                    {
                        if (ConnectedDevices.Count >= Constants.MAX_DEVICE_NEAR_LIMIT )
                        {
                            Uti.NotifyLog(TAG, "DeviceAdd",1,"WARNING: There is too much device Connected for foreacheLoop will Cost more time.Constants.MAX_DEVICE_NEAR_LIMIT");
                        }
                        // Add If Not Exist
                        if (ConnectedDevices.ContainsKey(idJobPhone))
                        {
                            ConnectedDevices.Remove(idJobPhone);
                        }
                        ConnectedDevices.Add(idJobPhone, connectionID);
                        Uti.NotifyLogCaseSomethingWrong(TAG, "DeviceAdd",1,"New Device Added ConnectedDevices List is: "+Uti.ToStringSerialized(ConnectedDevices));
                    }
                }
            }
        }

        public void NotBusyDevicesRemove(int idJobPhone)
        {
            lock (this)
            {
                // Not in async cause startSendSMS can be fired Twice cause 2 Retraits
                // Witch is very bad 
                if (Uti.IsNullNegativeOrZero(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "NotBusyDevicesRemove",1,"idJobPhone is NULL or NEGATIVE OR ZERO... Uti.IsNullNegativeOrZero(idJobPhone)");
                    return;
                }
                else
                {
                    if (NotBusyDevices.Count >= Constants.MAX_DEVICE_NEAR_LIMIT)
                    {
                        Uti.NotifyLog(TAG, "NotBusyDevicesRemove",3,"WARNING: There is too much device Connected for foreacheLoop will Cost more time.Constants.MAX_DEVICE_NEAR_LIMIT");
                    }

                    if (NotBusyDevices.Count == 0)
                    {
                        Uti.NotifyLog(TAG, "NotBusyDevicesRemove",0,"Array is Empty....NotBusyDevices.Count == 0");
                        return;
                    }
                    else
                    {
                        if (NotBusyDevices.Contains(idJobPhone))
                        {
                            NotBusyDevices.Remove(idJobPhone);
                            Uti.NotifyLogCaseSomethingWrong(TAG, "NotBusyDevicesRemove",2,"New Device Removed List is "+Uti.ToStringSerialized(NotBusyDevices));
                        }
                    }
                }
            }
        }
       
        private void DeviceRemove(string connectionID)
        {
            lock (this)
            {
                if (Uti.IsNullOrEmpty(connectionID))
                {
                    Uti.NotifyLog(TAG, "DeviceRemove",0,"connectionID is NULL or EMPTY... Uti.IsNullOrEmpty(connectionID)");
                    return;
                }
                else
                {
                    if (ConnectedDevices.Count >= Constants.MAX_DEVICE_NEAR_LIMIT )
                    {
                        Uti.NotifyLog(TAG, "DeviceRemove",2,"WARNING: There is too much device Connected for foreacheLoop will Cost more time.Constants.MAX_DEVICE_NEAR_LIMIT");
                    }
                    if (ConnectedDevices.Count == 0)
                    {
                        return;
                    }
                    else
                    {
                        foreach (var item in ConnectedDevices)
                        {
                            if (item.Value == connectionID)
                            {
                                ConnectedDevices.Remove(item.Key);
                                Uti.NotifyLogCaseSomethingWrong(TAG, "DeviceRemove",1,"New Device Removed ConnectedDevices List is: "+Uti.ToStringSerialized(ConnectedDevices));
                                return;
                            }
                        
                        }
                    }
                }
                
            }
        }
        
        private string GetConnectionIDFromIdJobPhone(decimal idJobPhone)
        {
            lock (this)
            {
                if (Uti.IsNull(ConnectedDevices))
                {
                    Uti.NotifyLog(TAG, "GetConnectionIDFromIdJobPhone",0,"connectedDevices IS NULL...Uti.IsNull(connectedDevices)");
                    return null; // it search
                }
                else
                {
                    if (ConnectedDevices.Count >= Constants.MAX_DEVICE_NEAR_LIMIT)
                    {
                        Uti.NotifyLog(TAG, "GetConnectionIDFromIdJobPhone",0,"WARNING: There is too much device Connected for foreacheLoop will Cost more time.Constants.MAX_DEVICE_NEAR_LIMIT");
                    }
                    foreach (var item in ConnectedDevices)
                    {
                        if (item.Key == idJobPhone)
                        {
                            string value = item.Value;
                            if (Uti.IsNullOrEmpty(value))
                            {
                                return null;
                            }
                            else
                            {
                                return value;
                            }
                            
                        }
                        
                    }

                    try
                    {

                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e);
                        throw;
                    }
                    // not found
                    return null;
                }
                
            }
        }

        private void SendString(string msg, int idJobPhone)
        {
            lock (this)
            {
                if (Uti.IsNull(msg))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "SendString",0,"Cannot Send message bytes cause msg IS NULL...Uti.IsNull(msg)");
                    return;
                }
                else
                {
                    if (Uti.IsNull(idJobPhone))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "SendString",0,"Cannot Send message bytes cause idJobPhone IS NULL...Uti.IsNull(idJobPhone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNull(server))
                        {
                            Uti.NotifyLog(TAG, "SendString",0,"Server is null ...Uti.IsNull(server)");
                            return;
                        }
                        else
                        {
                            var connectionID = GetConnectionIDFromIdJobPhone(idJobPhone);
                            if (Uti.IsNullOrEmpty(connectionID))
                            {
                                // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                NotBusyDeviceAdd(idJobPhone);
                                Uti.NotifyLog(TAG, "SendString",0,"Cannot Send message bytes cause connectionID not found...Uti.IsNullOrEmpty(connectionID)..idJobPhone:"+idJobPhone);
                                return;
                            }
                            else
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG, "SendString", 0, " Message Sended server.SendText " + Uti.Clone(msg));
                                server.SendText(connectionID,msg);
                                return;
                            }
                        }
                    }
                }
            }
        }
        private void SendStringWithoutAddToBusyArray(string msg, int idJobPhone)
        {
            lock (this)
            {
                if (Uti.IsNull(msg))
                {
                    Uti.NotifyLog(TAG, "SendStringWithoutAddToBusyArray",0,"Cannot Send message bytes cause msg IS NULL...Uti.IsNull(msg)");
                    return;
                }
                else
                {
                    if (Uti.IsNullNegativeOrZero(idJobPhone))
                    {
                        Uti.NotifyLog(TAG, "SendStringWithoutAddToBusyArray",0,"Cannot Send message bytes cause idJobPhone IS NULL...Uti.IsNull(idJobPhone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNull(server))
                        {
                            Uti.NotifyLog(TAG, "SendStringWithoutAddToBusyArray",0,"Server is null ...Uti.IsNull(server)");
                            return;
                        }
                        else
                        {
                            var connectionID = GetConnectionIDFromIdJobPhone(idJobPhone);
                            if (Uti.IsNullOrEmpty(connectionID))
                            {
                                Uti.NotifyLog(TAG, "SendStringWithoutAddToBusyArray", 0,
                                    "Cannot Send message bytes cause connectionID not found...Uti.IsNullOrEmpty(connectionID)..idJobPhone:" +
                                    idJobPhone);
                                return;
                            }
                            else
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG, "SendStringWithoutAddToBusyArray", 0, " Message Sended server.SendText " + Uti.Clone(msg));
                                server.SendText(connectionID, msg);
                                return;
                            }
                        }
                    }
                }
            }
        }
        
        public void PerformSendSMS(int idJobPhone, string msg, string destinationPhone)
        {
            lock (this)
            {
                if (Uti.IsNullNegativeOrZero(idJobPhone))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "PerformSendSMS",0,"idJobPhone Is Null or Negative or Zero...Uti.IsNullNegativeOrZero(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(msg))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "PerformSendSMS",0,"msg Is Null or Empty...Uti.IsNullOrEmpty(msg)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(destinationPhone))
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "PerformSendSMS",0,"destinationPhone Is Null or Empty...Uti.IsNullOrEmpty(destinationPhone)");
                            return;
                        }
                        else
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            NotBusyDeviceAdd(idJobPhone);
                            SendQuerySMS(idJobPhone,destinationPhone,msg);
                            return;
                        }
                    }
                }
            }
        }

        public void PerformMoneyRetrait(int idJobPhone, decimal retraitAmount, string destinationPhone)
        {
            lock (this)
            {
                if (Uti.IsNullNegativeOrZero(idJobPhone))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "PerformMoneyRetrait",0,"idJobPhone Is Null or Negative or Zero...Uti.IsNullNegativeOrZero(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullNegativeOrZero(retraitAmount))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "PerformMoneyRetrait",0,"retraitAmount Is Null or Negative or Zero...Uti.IsNullNegativeOrZero(retraitAmount)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(destinationPhone))
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "PerformMoneyRetrait",0,"destinationPhone Is Null or Empty...Uti.IsNullOrEmpty(destinationPhone)");
                            return;
                        }
                        else
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            NotBusyDeviceAdd(idJobPhone);
                            SendQueryRetrait(idJobPhone,destinationPhone,retraitAmount);
                            return;
                        }
                    }
                }
            }
        }

        public void OnDestroyOrUnMount()
        {
            lock (this)
            {
                if (Uti.IsNull(server))
                {
                    return;
                }
                else
                {
                    if (Uti.IsNull(timer))
                    {
                        return;
                    }
                    else
                    {
                        server.Shutdown();
                        server.Dispose();
                        timer.Stop();
                        timer.Close();
                        timer.Dispose();
                        NotBusyDevices = null;
                        ConnectedDevices = null;
                        instance = null;
                    }
                }
            }
        }

        public void LockAppIfDbIsLock(string errorMessage)
        {
            lock (this)
            {
                string msgLog = " errorMessage:" + Uti.ToStringNonNull(errorMessage);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LockAppIfDbIsLock", msgLog);

                if (Uti.IsNullOrEmpty(errorMessage))
                {
                    Uti.NotifyLogCaseSomethingWrong(TAG,"LockAppIfDbIsLock",0, "errorMessage is null or empty ....Uti.IsNullOrEmpty(errorMessage) :"+Uti.ToStringNonNull(errorMessage));
                    return;
                }
                else
                {
                    if (errorMessage.ToLower().Contains(Constants.APP_LOCK_LOWER_CASE_START)
                        && errorMessage.ToLower().Contains(Constants.APP_LOCK_LOWER_CASE_MIDDLE)
                        && errorMessage.ToLower().Contains(Constants.APP_LOCK_LOWER_CASE_END)
                    )
                    {
                        // Case DB Lock So Need  App Lock Too
                        OnAppLock();
                    }
                    return;
                }
            }
        }
    }
}