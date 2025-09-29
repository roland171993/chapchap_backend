using System;
using Chapchap.Enumerations;
using Chapchap.Models;
using Chapchap.Presenters;
using Chapchap.Utils;
using Newtonsoft.Json;

namespace Chapchap.Tasks
{
    public class MobileTask:IDisposable
    {
        private string bodyWithNoSQLInjection ="";
        private const string TAG = "MobileTask";

        public string BodyWithNoSqlInjection
        {
            get
            {
                lock (this)
                {
                    if (Uti.IsNullOrEmpty(bodyWithNoSQLInjection))
                    {
                        bodyWithNoSQLInjection = "";
                    }
                    return bodyWithNoSQLInjection;
                }
                
            }
            set { bodyWithNoSQLInjection = value; }
        }

        // Controlle and process Mobile MSG
        public void PerformSendSMS(int idJobPhone,string msg, string destinationPhone)
        {
            lock (this)
            {
                if (Uti.IsNullOrEmpty(msg))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "PerformSendSMS",1,"PerformSendSMS msg is Null or Empty... Detail: Uti.IsNullOrEmpty(msg)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(destinationPhone))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "PerformSendSMS",1,"PerformSendSMS destinationPhone is Null or Empty... Detail: Uti.IsNullOrEmpty(destinationPhone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(idJobPhone))
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "PerformSendSMS",1,"PerformSendSMS idJobPhone is Null or Negative or Zero... Detail: Uti.IsNullNegativeOrZero(idJobPhone)");
                            return;
                        }
                        else
                        {
                            SocketManager.GetInstance.PerformSendSMS(idJobPhone,msg,destinationPhone);
                            return;
                        }
                        
                    }
                }
            }
        }
        public void PerformMoneyRetrait(int idJobPhone,decimal retraitAmount, string destinationPhone)
        {
            lock (this)
            {
                if (Uti.IsNullNegativeOrZero(retraitAmount))
                {
                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                    SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                    Uti.NotifyLog(TAG, "PerformMoneyRetrait",1,"retraitAmount msg is Null or Negative or Zero... Detail: Uti.IsNullNegativeOrZero(retraitAmount)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(destinationPhone))
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                        Uti.NotifyLog(TAG, "PerformMoneyRetrait",1,"PerformMoneyRetrait destinationPhone is Null or Empty... Detail: Uti.IsNullOrEmpty(destinationPhone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(idJobPhone))
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "PerformMoneyRetrait",1,"PerformSendSMS idJobPhone is Null or Negative or Zero... Detail: Uti.IsNullNegativeOrZero(idJobPhone)");
                            return;
                        }
                        else
                        {
                            SocketManager.GetInstance.PerformMoneyRetrait(idJobPhone,retraitAmount,destinationPhone);
                            return;
                        }
                        
                    }
                }
            }
        }

        public bool EncodeToNoSQLInjectionOk(MobileResponse response)
        {
            // Clean old data
            BodyWithNoSqlInjection = "";
            string strJSON = JsonConvert.SerializeObject(response, Formatting.Indented);
            if (Uti.IsNullOrEmpty(strJSON))
            {
                return false;
            }
            else
            {
                var validator = new NoSQLInjectionManager();
                string res = validator.EncryptBody(strJSON, Constants.REQUIRED_PARAMETER_ENCRYPT);
                if (Uti.IsNullOrEmpty(res))
                {
                    return false;
                }
                else
                {
                    BodyWithNoSqlInjection = String.Copy(res);
                    return true;
                }
            }
        }

        public void ProcesseAndRunDBQuery(MobileResponse message, string smsEncrypted)
        {
            lock (this)
            {
                if (Uti.IsNull(message))
                {
                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0," msg is Null ... Detail: Uti.IsNull(message)");
                    return;
                }
                else
                {
                    Uti.ToLog(TAG, " message: "+message.Sms);
                    int idJobPhone             = message.IdJobPhone;
                    string phoneNumber         = message.PhoneNumber;
                    string smsNotEncrypted     = message.Sms;
                    string code                = message.Code;
                    if (Uti.IsNullNegativeOrZero(idJobPhone))
                    {
                        Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"idJobPhone is Null or negative or Zero... Detail: Uti.IsNullNegativeOrZero(idJobPhone)");
                        return;
                    }
                    else
                    {
                        if (!message.IsValid())
                        {
                            Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"message is not valid... Detail: !message.IsValid()");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(phoneNumber))
                            {
                                Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"phoneNumber msg is Null or empty... Detail: Uti.IsNullOrEmpty(phoneNumber)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(smsNotEncrypted))
                                {
                                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"smsNotEncrypted msg is Null or empty... Detail: Uti.IsNullOrEmpty(smsNotEncrypted)");
                                    return;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(smsEncrypted))
                                    {
                                        Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"smsEncrypted msg is Null or empty... Detail: Uti.IsNullOrEmpty(smsEncrypted)");
                                        return;
                                    }
                                    else
                                    {
                                        if (Uti.IsNullOrEmpty(code))
                                        {
                                            Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"code msg is Null or empty... Detail: Uti.IsNullOrEmpty(code)");
                                            return;
                                        }
                                        else
                                        {
                                            using (var db = new DBChapChapPresenter())
                                            {
                                                // Case Communication Internal
                                                switch (message.Code)
                                                {
                                                    case Constants.CODE_IN_OR_OUT_MOBILE_ENABLE_FULL_LOG:
                                                        // Mobile Want Check Should log All
                                                        db.GetIsFullDebugMobileEnable(idJobPhone);
                                                        return;
                                                    case Constants.CODE_IN_OR_OUT_MOBILE_OPERATOR_INFO:
                                                        // Mobile Want Operator USSD Code
                                                        db.GetMobileStep(idJobPhone);
                                                        return;
                                                    default:
                                                        string sms = smsNotEncrypted.Trim();
                                                        string[] array = sms.Split(' ');
                                                        string password = null;
                                                        string first = null;
                                                        string second = null;
                                                        string third = null;
                                                        string fourth = null;
                                                        string fifth = null;
                                                        long valueInt = 0;
                                                        bool isInt = false;
                                                        switch (array.Length)
                                                        {
                                                            case 0:
                                                                Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"BAD length So SMS is Not valid... Detail: array.Length == 0");
                                                                return;
                                                            case 1:
                                                                if (!message.isValidDepotSMS())
                                                                {
                                                                    
                                                                    isInt       = long.TryParse(Uti.Clone(array[0]), out valueInt); // Fix Same address issue
                                                                    if (isInt && (valueInt == (int) SMSCode.HELP_SMS))
                                                                    {
                                                                        // Person Want Help
                                                                        db.SendHelpSMS(idJobPhone,phoneNumber,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    else
                                                                    {
                                                                        // Person Want Buy SMS
                                                                        password = array[0];
                                                                        db.PerformBuySMS(idJobPhone,phoneNumber,password,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    // Person PerformDepot
                                                                    db.PerformDepot(idJobPhone,phoneNumber,smsNotEncrypted,message.MoneyGiven,message.NumTransac,message.ServerPhone);
                                                                    return;
                                                                }
                                                            
                                                            case 2:
                                                                first       = array[0];
                                                                second      = array[1];
                                                                password    = second;
                                                                isInt       = long.TryParse(first, out valueInt);
                                                                if (!isInt)
                                                                {
                                                                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 2 Parameters found but first not LONG... Detail: !isInt");
                                                                    return;
                                                                }
                                                                else
                                                                {
                                                                    if (valueInt == (int) SMSCode.ACCOUNT_DELETE_OR_LOCK)
                                                                    {
                                                                        // Person Want Lock or Delete
                                                                        db.AccountDeleteOrLock(idJobPhone,phoneNumber,password,Constants.REQUIRED_PARAMS_LOCK_OR_DELETE,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    if (valueInt == (int) SMSCode.WANT_MINI_RELEVE)
                                                                    {
                                                                        // Person Want mini Releve
                                                                        db.WantMiniReleve(idJobPhone,phoneNumber,password,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    if (valueInt == (int) SMSCode.WANT_SOLDE)
                                                                    {
                                                                        // Person Want Solde
                                                                        db.WantSolde(idJobPhone,phoneNumber,password,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    else
                                                                    {
                                                                        string phoneSeller = first;
                                                                        int moneyTransfered = 0;
                                                                        // Cause Money is Integer
                                                                        bool isTrueInt = int.TryParse(second, out moneyTransfered);
                                                                        if (!isTrueInt)
                                                                        {
                                                                            Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Case May be not WantDoAchat cause second is Not int or Number....!isTrueInt");
                                                                            return;
                                                                        }
                                                                        else
                                                                        {
                                                                            // Want do Achat
                                                                            db.WantDoAchat(idJobPhone,phoneNumber,phoneSeller,moneyTransfered,smsNotEncrypted);
                                                                            return;
                                                                        }
                                                                    }
                                                                }
                                                            case 3:
                                                                first       = array[0];
                                                                second      = array[1];
                                                                third       = array[2];
                                                                password    = third;
                                                                isInt       = long.TryParse(first, out valueInt);
                                                                if (!isInt)
                                                                {
                                                                    // Case Password is Not Number like: pipupp 54007357 54007357
                                                                    long phoneToMerge = 0;
                                                                    if (long.TryParse(second,out phoneToMerge))
                                                                    {
                                                                        // Person WantMergeWallet
                                                                        db.WantMergeWallet(idJobPhone,phoneNumber,second,first,third,smsNotEncrypted);
                                                                        return;   
                                                                    }
                                                                    else
                                                                    {
                                                                        Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 3 Parameters found but first not LONG... Detail: !isInt");
                                                                        return; 
                                                                    }
                                                                    
                                                                }
                                                                else
                                                                {
                                                                    if (valueInt == (int) SMSCode.CONFIRMATION_ACHAT)
                                                                    {
                                                                        // Person want Confirm Achat
                                                                        string validationCode = second;
                                                                        db.ConfirmAchat(idJobPhone,phoneNumber,validationCode,password,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    if (valueInt == (int) SMSCode.ACCOUNT_DELETE_OR_LOCK_2) 
                                                                    {
                                                                        // Lock or Delete using another Phone
                                                                        string phoneToLock = second;
                                                                        db.AccountDeleteOrLock(idJobPhone,phoneToLock,password,Constants.REQUIRED_PARAMS_LOCK_OR_DELETE_2,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    if (valueInt == (int) SMSCode.PERFORM_RETRAIT)
                                                                    {
                                                                        // Person want Retrait
                                                                        int moneyWant = 0;
                                                                        // Money isInteger
                                                                        bool isMoneyBool = int.TryParse(second, out moneyWant);
                                                                        if (!isMoneyBool)
                                                                        {
                                                                            Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Case May be not PerformRetrait cause second is Not int or Number....!isMoneyBool");
                                                                            return;
                                                                        }
                                                                        else
                                                                        {
                                                                            db.PerformRetrait(idJobPhone,phoneNumber,moneyWant,password,smsNotEncrypted);
                                                                            return;
                                                                        }
                                                                    }
                                                                    if (valueInt == (int) SMSCode.ACCOUNT_CREATE)
                                                                    {
                                                                        db.AccountCreate(idJobPhone,phoneNumber,second,third,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    // Case Password is Number like: 12345 54007357 54007357
                                                                    long phoneToMerge = 0;
                                                                    if (long.TryParse(second,out phoneToMerge))
                                                                    {
                                                                        // Person WantMergeWallet
                                                                        db.WantMergeWallet(idJobPhone,phoneNumber,second,first,third,smsNotEncrypted);
                                                                        return;   
                                                                    }
                                                                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 3 Parameters NOT Case Match For If statement");
                                                                    return;
                                                                }
                                                            case 4:
                                                                first       = array[0];
                                                                second      = array[1];
                                                                third       = array[2];
                                                                fourth      = array[3];
                                                                password    = fourth;
                                                                isInt = long.TryParse(first, out valueInt);
                                                                if (!isInt)
                                                                {
                                                                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 4 Parameters found but first not LONG... Detail: !isInt");
                                                                    return;
                                                                }
                                                                else
                                                                {
                                                                    if (valueInt == (int) SMSCode.ACCOUNT_UPDATE_PASSWORD)
                                                                    {
                                                                        // Person want update Password
                                                                        db.AccountUpdate(idJobPhone,phoneNumber,password,second,third,null,null,smsNotEncrypted,true,false);
                                                                        return;
                                                                    }
                                                                    if (valueInt == (int) SMSCode.ACCOUNT_UPDATE_NAME)
                                                                    {
                                                                        // Person want update Name
                                                                        db.AccountUpdate(idJobPhone,phoneNumber,password,null,null,third,second,smsNotEncrypted,false,true);
                                                                        return;
                                                                    }
                                                                    if (valueInt == (int) SMSCode.CONFIRM_MERGE_WALLET)
                                                                    {
                                                                        // ConfirmMerger Wallet With code
                                                                        db.ConfirmMergeWallet(idJobPhone,phoneNumber,second,fourth,third,smsNotEncrypted);
                                                                        return;
                                                                    }
                                                                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 4 Parameters NOT Case Match For If statement");
                                                                    return;
                                                                }
                                                            case 5:
                                                                first      = array[0];        
                                                                second     = array[1];
                                                                third      = array[2];
                                                                fourth     = array[3];
                                                                fifth      = array[4];
                                                                if (!(Uti.ContentEqualTrim(first,second)
                                                                      && Uti.ContentEqualTrim(second,third)
                                                                      && Uti.ContentEqualTrim(third,fourth) && Uti.ContentEqualTrim(fourth,third)
                                                                      && Uti.ContentEqualTrim(fifth,Constants.CODE_CASE_FINISH_SEND_SMS)))
                                                                {
                                                                    Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 5 Parameters found but first not finishSendSMS... Detail: !(Uti.ContentEqualTrim(first,second) && Uti.ContentEqualTrim(second,third)...");
                                                                    return;
                                                                }
                                                                else
                                                                {
                                                                    if (!message.isValidFinishSMS())
                                                                    {
                                                                        Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"Bad Query SMS : 5 Parameters found but message not valid FinishSendSMS... Detail: !message.isValidFinishSMS()");
                                                                        return;
                                                                    }
                                                                    else
                                                                    {
                                                                        string operatorName = Constants.REQUIRED_PARAMS_FINISH_SEND_SMS + idJobPhone; 
                                                                        db.FinishSendSMS(idJobPhone,message.IdToSendJob,operatorName,message.NumTransacRetrait,message.SmsRetrait
                                                                            ,message.IsRetraitSms,message.NumTransacDepot,message.SmsDepot,message.IsDepotSms,message.IsSimpleSms);
                                                                        return;
                                                                    }
                                                                }
                                                            default:
                                                                Uti.NotifyLog(TAG, "ProcesseAndRunDBQuery",0,"BAD length NOT match existing switch CASE... Detail: array.Length:"+array.Length);
                                                                return;
                                                        }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        
        public void SendConfig(bool isEnable, int idJobPhone)
        {
            lock (this)
            {
                if (Uti.IsNull(isEnable))
                {
                    Uti.NotifyLog(TAG, "SendConfig",0,"isEnable is Null ... Detail: Uti.IsNull(isEnable)");
                    return;
                }
                else
                {
                    if (Uti.IsNullNegativeOrZero(idJobPhone))
                    {
                        Uti.NotifyLog(TAG, "SendConfig",1," idJobPhone is Null or Negative or Zero... Detail: Uti.IsNullNegativeOrZero(idJobPhone)");
                        return;
                    }
                    else
                    {
                        var m = new MobileQuery();
                        m.IsFullLogEnable = isEnable;
                        m.IdJobPhone = idJobPhone;
                        m.Code = Constants.CODE_IN_OR_OUT_MOBILE_ENABLE_FULL_LOG;
                        m.TimeOnServer = Uti.GetTimeNow();
                        SocketManager.GetInstance.SendMessageWithoutAddToBusyArray(idJobPhone,m);
                        return;
                    }
                    
                }
            }
        }

        public void SendMessageWithoutAddToBusyArray(MobileQuery query, Action<string, string, string> playError)
        {
            lock (this)
            {
                if (Uti.IsNull(playError))
                {
                    Uti.NotifyLog(TAG, "SendMessageWithoutAddToBusyArray",0,"playError is Null ... Detail: Uti.IsNull(playError)");
                    return;
                }
                else
                {
                    if (Uti.IsNull(query))
                    {
                        playError(TAG, "SendMessageWithoutAddToBusyArray", "query Is Null...Uti.IsNull(query)");
                        return;
                    }
                    else
                    {
                        if (!query.IsValid())
                        {
                            playError(TAG, "SendMessageWithoutAddToBusyArray", "query Is not Valid ...!query.IsValid()");
                            return;
                        }
                        else
                        {
                            SocketManager.GetInstance.SendMessageWithoutAddToBusyArray(query.IdJobPhone,query);
                        }
                        
                    }
                }
                
            }
        }

        public string EncodeMessageContainSQLInjectionToDisable(MobileResponse msg)
        {
            lock (this)
            {
                if (Uti.IsNull(msg))
                {
                    return null;
                }
                else
                {
                    string value = msg.ToStringValue();
                    if (Uti.IsNullOrEmpty(value))
                    {
                        return null;
                    }
                    else
                    {
                        // Crypt to Disable injection Before save In DB
                        string encryptedstring  = StringCipher.Encrypt(value, Constants.KEY_CODING_MESSAGE_CONTAIN_INJECTION);
                        if (Uti.IsNullOrEmpty(encryptedstring))
                        {
                            return null;
                        }
                        else
                        {
                            return encryptedstring;
                        }
                    }
                }
            }
        }
        
        public static string EncodeMessageContainSQLInjectionToDisable(string msg)
        {
            if (Uti.IsNullOrEmpty(msg))
            {
                return null;
            }
            else
            {
                if (Uti.IsNullOrEmpty(msg))
                {
                    return null;
                }
                else
                {
                    // Crypt to Disable injection Before save In DB
                    string encryptedstring  = StringCipher.Encrypt(msg, Constants.KEY_CODING_MESSAGE_CONTAIN_INJECTION);
                    if (Uti.IsNullOrEmpty(encryptedstring))
                    {
                        return null;
                    }
                    else
                    {
                        return encryptedstring;
                    }
                }
            }
        }

        public void Dispose()
        {
            BodyWithNoSqlInjection = null;
        }
    }
}