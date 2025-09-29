using System;
using Chapchap.Utils;
using Newtonsoft.Json;

namespace Chapchap.Models
{
    public class MobileResponse:IDisposable
    {
        private const string TAG = "MobileMessage";

        
        private string uniqueDeviceID;
        private string batteryPercent;
        private string log;
        private string code;
        private string other;
        private string sms;
        private string phoneNumber;
        private int totalSimCard;
        private int totalSMSWaitingOnMobile;
        private int totalSMSSendFaildDraft;
        private decimal dateOnMobile;
        private decimal freeSpace;
        private int idJobPhone;
        // PerformDepot
        private decimal idToSendJob;
        private int moneyGiven;
        private string numTransac;
        private string serverPhone;
        // FinishSendSMS operator Return SMS
        private string numTransacRetrait;
        private string smsRetrait;
        private bool isRetraitSMS;
        private string numTransacDepot;
        private string smsDepot;
        private bool isDepotSms;
        private bool isSimpleSms;
        // Add isValidFinishSMS
        // isValidDepotSMS
        
        

        public int IdJobPhone
        {
            get { return idJobPhone; }
            set { idJobPhone = value; }
        }

        public string UniqueDeviceId
        {
            get
            {
                if (Uti.IsNull(uniqueDeviceID))
                {
                    uniqueDeviceID = "";
                }
                return uniqueDeviceID;
            }
            set { uniqueDeviceID = value; }
        }

        public decimal DateOnMobile
        {
            get { return dateOnMobile; }
            set { dateOnMobile = value; }
        }

        public string BatteryPercent
        {
            get
            {
                if (Uti.IsNull(batteryPercent))
                {
                    batteryPercent = "";
                }
                return batteryPercent;
            }
            set { batteryPercent = value; }
        }

        public int TotalSimCard
        {
            get { return totalSimCard; }
            set { totalSimCard = value; }
        }

        public int TotalSmsWaitingOnMobile
        {
            get { return totalSMSWaitingOnMobile; }
            set { totalSMSWaitingOnMobile = value; }
        }

        public int TotalSmsSendFaildDraft
        {
            get
            {
                return totalSMSSendFaildDraft;
            }
            set { totalSMSSendFaildDraft = value; }
        }

        public decimal FreeSpace
        {
            get { return freeSpace; }
            set { freeSpace = value; }
        }

        public string Log
        {
            get
            {
                if (Uti.IsNull(log))
                {
                    log = "";
                }
                return log;
            }
            set { log = value; }
        }

        public string Code
        {
            get
            {
                if (Uti.IsNull(code))
                {
                    code = "";
                }
                return code;
            }
            set { code = value; }
        }

        public string Other
        {
            get
            {
                if (Uti.IsNull(other))
                {
                    other = "";
                }
                return other;
            }
            set { other = value; }
        }

        public string Sms
        {
            get
            {
                if (Uti.IsNull(sms))
                {
                    sms = "";
                }
                return sms;
            }
            set { sms = value; }
        }

        public string PhoneNumber
        {
            get
            {
                if (Uti.IsNull(phoneNumber))
                {
                    phoneNumber = "";
                }
                return phoneNumber;
            }
            set { phoneNumber = value; }
        }

        public decimal IdToSendJob
        {
            get { return idToSendJob; }
            set { idToSendJob = value; }
        }

        public int MoneyGiven
        {
            get { return moneyGiven; }
            set { moneyGiven = value; }
        }

        public string NumTransac
        {
            get
            {
                if (Uti.IsNullOrEmpty(numTransac))
                {
                    numTransac = "";
                }
                return numTransac;
            }
            set { numTransac = value; }
        }

        public string ServerPhone
        {
            get
            {
                if (Uti.IsNullOrEmpty(serverPhone))
                {
                    serverPhone = "";
                }
                return serverPhone;
            }
            set { serverPhone = value; }
        }

        public string NumTransacRetrait
        {
            get
            {
                if (Uti.IsNullOrEmpty(numTransacRetrait))
                {
                    numTransacRetrait = "";
                }
                return numTransacRetrait;
            }
            set { numTransacRetrait = value; }
        }

        public string SmsRetrait
        {
            get
            {
                if (Uti.IsNullOrEmpty(smsRetrait))
                {
                    smsRetrait = "";
                }
                return smsRetrait;
            }
            set { smsRetrait = value; }
        }

        public bool IsRetraitSms
        {
            get { return isRetraitSMS; }
            set { isRetraitSMS = value; }
        }

        public string NumTransacDepot
        {
            get
            {
                if (Uti.IsNullOrEmpty(numTransacDepot))
                {
                    numTransacDepot = "";
                }
                return numTransacDepot;
            }
            set { numTransacDepot = value; }
        }

        public string SmsDepot
        {
            get
            {
                if (Uti.IsNullOrEmpty(smsDepot))
                {
                    smsDepot = "";
                }
                return smsDepot;
            }
            set { smsDepot = value; }
        }

        public bool IsDepotSms
        {
            get { return isDepotSms; }
            set { isDepotSms = value; }
        }

        public bool IsSimpleSms
        {
            get { return isSimpleSms; }
            set { isSimpleSms = value; }
        }

        public void FillFromString(string msg)
        {
            if (Uti.IsNullOrEmpty(msg))
            {
                Uti.NotifyLog(TAG, "FillFromString",0," msg is Null or empty ");
                return;
            }
            else
            {
                MobileResponse decodedObj = JsonConvert.DeserializeObject<MobileResponse>(msg);
                if (Uti.IsNull(decodedObj))
                {
                    Uti.NotifyLog(TAG, "FillFromString",0," decodedObj is Null that Mean Decode failed  Uti.IsNull(decodedObj) ");
                    return;
                }
                else
                {
                    UniqueDeviceId               = decodedObj.UniqueDeviceId;
                    BatteryPercent               = decodedObj.BatteryPercent;
                    Log                          = decodedObj.Log;
                    Code                         = decodedObj.Code;
                    Other                        = decodedObj.Other;
                    Sms                          = decodedObj.Sms;
                    PhoneNumber                  = decodedObj.PhoneNumber;
                    TotalSimCard                 = decodedObj.TotalSimCard;
                    TotalSmsWaitingOnMobile      = decodedObj.TotalSmsWaitingOnMobile;
                    TotalSmsSendFaildDraft       = decodedObj.TotalSmsSendFaildDraft;
                    DateOnMobile                 = decodedObj.DateOnMobile;
                    FreeSpace                    = decodedObj.FreeSpace;
                    IdJobPhone                   = decodedObj.IdJobPhone;
                    IdToSendJob                  = decodedObj.IdToSendJob;
                    MoneyGiven                   = decodedObj.MoneyGiven;
                    NumTransac                   = decodedObj.NumTransac;
                    ServerPhone                  = decodedObj.ServerPhone;
                    NumTransacRetrait            = decodedObj.NumTransacRetrait;
                    SmsRetrait                   = decodedObj.SmsRetrait;
                    IsRetraitSms                 = decodedObj.IsRetraitSms;
                    NumTransacDepot              = decodedObj.NumTransacDepot;
                    SmsDepot                     = decodedObj.SmsDepot;
                    IsDepotSms                   = decodedObj.IsDepotSms;
                    IsSimpleSms                  = decodedObj.IsSimpleSms;
                    
                    
                    try
                    {

                    }
                    catch (Exception e)
                    {
                        Uti.NotifyLog(TAG, "FillFromString",0,"Decode  Failed EXCEPTION in try catch ...e.Message: "+e.Message);
                        return;
                    }
                }
            }
        }
        public bool IsValid()
        {
            try
            {

            }
            catch (Exception)
            {
                return false;
            }
            if (IdJobPhone <= 0)
            {
                return false;
            }
            else
            {
                if (DateOnMobile <= 0)
                {
                    return false;
                }
                else
                {
                    if (TotalSimCard <= 0)
                    {
                        return false;
                    }
                    else
                    {
                        if (TotalSmsWaitingOnMobile <= 0)
                        {
                            return false;
                        }
                        else
                        {
                            if (TotalSmsSendFaildDraft <= 0)
                            {
                                return false;
                            }
                            else
                            {
                                if (FreeSpace <= 0)
                                {
                                    return false;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(UniqueDeviceId))
                                    {
                                        return false;
                                    }
                                    else
                                    {
                                        if (Uti.IsNullOrEmpty(BatteryPercent))
                                        {
                                            return false;
                                        }
                                        else
                                        {
                                            if (Uti.IsNullOrEmpty(Code))
                                            {
                                                return false;
                                            }
                                            else
                                            {
                                                 if (Uti.IsNullOrEmpty(Log))
                                                 {
                                                     return false;
                                                 }
                                                 else
                                                 {
                                                     if (Uti.IsNullOrEmpty(Other))
                                                     {
                                                         return false;
                                                     }
                                                     else
                                                     {
                                                         if (Uti.IsNullOrEmpty(Sms))
                                                         {
                                                             return false;
                                                         }
                                                         else
                                                         {
                                                             if (Uti.IsNullOrEmpty(PhoneNumber))
                                                             {
                                                                 return false;
                                                             }
                                                             else
                                                             {
                                                                 return true;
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
            }
        }
        public bool IsValidAfterFillFromString(string msg)
        {
            FillFromString(msg);
            return IsValid();
        }

        public bool isSMS()
        {
            if (Uti.IsNullOrEmpty(Sms))
            {
                return false;
            }
            else
            {
                if (Uti.IsNullOrEmpty(phoneNumber))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        public bool isValidFinishSMS()
        {
            /* Other & log Check Will be inside SQL because information crucial
             * Like isDepot but SmsDepot EMpty => Log must be in chapchap Db not in log
             */
            if (!IsValid())
            {
                return false;
            }
            else
            {
                if (Uti.IsNullNegativeOrZero(IdToSendJob))
                {
                    return false;
                }
                else
                {
                    if ((!IsRetraitSms) && (!IsDepotSms) && (!IsSimpleSms))
                    {
                        // SMS must be Simple or Depot or Retrait
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                }
            }
        }
        public bool isValidDepotSMS()
        {
            if (!IsValid())
            {
                return false;
            }
            else
            {
                if (Uti.IsNullNegativeOrZero(MoneyGiven))
                {
                    return false;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(NumTransac))
                    {
                        return false;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(ServerPhone))
                        {
                            return false;
                        }
                        else
                        {
                            if (!(Uti.ContentEqualTrim(Code,Constants.CODE_RESPONSE_MOBILE_PERFORM_DEPOT)))
                            {
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                    }
                }
            }
        }

        public string ToStringValue()
        {
            //return base.ToString();
            string strJSON = JsonConvert.SerializeObject(this, Formatting.Indented);
            if (Uti.IsNullOrEmpty(strJSON))
            {
                return null;
            }
            else
            {
                return strJSON;
            }
        }

        public void Dispose()
        {
            UniqueDeviceId = null;
            Log = null;
            Code = null;
            Other = null;
            Sms = null;
            PhoneNumber = null;

        }
    }
}