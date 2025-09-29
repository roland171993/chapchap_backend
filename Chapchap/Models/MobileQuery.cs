using System;
using Chapchap.Utils;
using Newtonsoft.Json;

namespace Chapchap.Models
{
    public class MobileQuery:IDisposable
    {
        private const string TAG = "MobileQuery";

        private int idJobPhone;
        private string code;
        private decimal timeOnServer;
        private string phoneNumber;
        private string message;
        private decimal amount;
        private bool isFullLogEnable;
        private OperatorInfo operatorInfo;


        public OperatorInfo OperatorInfo
        {
            get { return operatorInfo; }
            set { operatorInfo = value; }
        }

        public int IdJobPhone
        {
            get { return idJobPhone; }
            set { idJobPhone = value; }
        }

        public bool IsFullLogEnable
        {
            get
            {
                return isFullLogEnable;
            }
            set
            {
                isFullLogEnable = value;
            }
        }
        
        public string PhoneNumber
        {
            get
            {
                if (Uti.IsNullOrEmpty(phoneNumber))
                {
                    phoneNumber = "";
                }
                return phoneNumber;
            }
            set { phoneNumber = value; }
        }

        public string Message
        {
            get
            {
                if (Uti.IsNullOrEmpty(message))
                {
                    message = "";
                }
                return message;
            }
            set { message = value; }
        }

        public string Code
        {
            get { return code; }
            set { code = value; }
        }

        public decimal TimeOnServer
        {
            get
            {
                if (Uti.IsNull(timeOnServer))
                {
                    timeOnServer = 0;
                }
                return timeOnServer;
            }
            set { timeOnServer = value; }
        }

        public decimal Amount
        {
            get
            {
                // null stay null c'est money not game
                return amount;
            }
            set
            {
                amount = value;
            }
        }

        public string ToStringJSON(bool isCode, bool isSMS, bool isRetrait)
        {

            if ((!isCode) && (!isSMS) && (!isRetrait))
            {
                // No cas selected
                return null;
            }
            else
            {
                try
                {
                    if (isCode && (!IsValid()))
                    {
                        // Body Not Valid
                        return null;
                    }
                    else
                    {
                        if (isSMS && (!IsValidSMS()))
                        {
                            // Body Not Valid SMS
                            return null;
                        }
                        else
                        {
                            if (isRetrait && (!IsValidForRetrait()))
                            {
                                // Body Not Valid Retrait
                                return null;
                            }
                            else
                            {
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
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.NotifyLog(TAG, "toStringJSON",0,"Exception happen Message:"+Uti.ToStringNonNull(e.Message));
                    return null;
                }
            }
            
        }

        public bool IsValid()
        {
            if (Uti.IsNullOrEmpty(Code))
            {
                return false;
            }
            else
            {
                if (Uti.IsNullNegativeOrZero(TimeOnServer))
                {
                    return false;
                }
                else
                {
                    // Dont Check if (Uti.IsNullNegativeOrZero(IdJobPhone))
                    // Cause Before We ne to Send 1 message to Phone to Get is IdJobphone: OnClientConnected SendQuery(connectionId,
                    return true;

                }
            }
        }

        public bool IsValidForRetrait()
        {
            if (!IsValid())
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
                    if (Uti.IsNullNegativeOrZero(Amount))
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

        public bool IsValidSMS()
        {
            if (!IsValid())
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
                    if (Uti.IsNullOrEmpty(Message))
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

        public void Dispose()
        {
            Code = null;
            //TimeOnServer = null;
            PhoneNumber = null;
            Message = null;
            //Amount = null;
            if (!Uti.IsNull(OperatorInfo))
            {
                OperatorInfo.Dispose();
            }
        }
    }
}