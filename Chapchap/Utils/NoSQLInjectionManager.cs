using System;
using System.Collections.Generic;
using System.Linq;
using Chapchap.Interfaces;
using Chapchap.Presenters;
using Newtonsoft.Json;

namespace Chapchap.Utils
{
    public class NoSQLInjectionManager:IOnManageRAM
    {
        private const string TAG = "NoSQLInjectionManager";
        private static List<coding> codings;
        protected static List<coding> Codings{
            get
            {
                lock (codings)
                {
                    if (Uti.IsNull(codings))
                    {
                        codings = new List<coding>();
                    }
                    return codings;   
                }
            }
            set
            {
                codings = value;
            }
        }
        
        public void Ini()
        {
            // Load Coding In RAM load Encryption String from DB
            var dbEncryption = new DBEncryptionPresenter();
            Codings = dbEncryption.GetAllCodings();
        }

        void IOnManageRAM.OnDestroy()
        {
            OnDestroy();
        }

        public bool isIvoryCoastPhoneNumber(string phone)
        {
            lock (this)
            {
                string msgLog = " phone:" + Uti.ToStringNonNull(phone);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "isIvoryCoastPhoneNumber", msgLog);

                try
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"isIvoryCoastPhoneNumber",0,"phone is Null or Empty...Uti.IsNullOrEmpty(phone)" );
                        return false;
                    }
                    else
                    {
                        // Detect IF space or - or + or () inside
                        bool isNumber = Uti.isNumber(phone);
                        if (!isNumber)
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"isIvoryCoastPhoneNumber",0,"phone is Not a number...!isNumber" );
                            return false;
                        }
                        else
                        {
                            // Ci phone Number : 10 or 8
                            // Ci server phone : 4 or 3
                            if (phone.Length != Constants.IVOIRY_COAST_PHONE_LENGTH_3 && 
                                phone.Length != Constants.IVOIRY_COAST_PHONE_LENGTH_4 &&
                                phone.Length != Constants.IVOIRY_COAST_PHONE_LENGTH_NORMAL_10)
                            {
                                Uti.NotifyLog(TAG,"isIvoryCoastPhoneNumber",0, "May be minute phone or hacker phone number catched.. phone: "+phone );
                                return false;
                            }
                            else
                            {
                                return true;
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, " isIvoryCoastPhoneNumber ",TAG);
                    return false;
                }
            }
        }
        
        public static void OnDestroy()
        {
            // Free Memory .. Remove Data from Ram
            Codings = null;
        }
        
        

        public string EncryptBody(string body, string sms)
        {
            // Fix 
            /* -isSMSSQLInjection hexadecimal sql injection
             * -isShellInjection or isInputInjection (String contain system start process or cmd.exe, netstat, 				ipconfig, ping, cat)
			   -isJavaOrDonetInjection CMDi (String contain "dotnet" or ");"
			   -isPythonInjection(String contain "= []"
             */
            // It Search So Return Null Allow
            lock (this)
            {
                string msgLog = " body:" + Uti.ToStringNonNull(body) +" sms:"+Uti.ToStringNonNull(sms);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "EncryptBody", msgLog);

                try
                {
                    if (Uti.IsNullOrEmpty(body) || Uti.IsNullOrEmpty(sms))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"EncryptBody",0,"body or SMS is null or Empty....Uti.IsNullOrEmpty(body) || Uti.IsNullOrEmpty(sms)" );
                        return null;
                    }
                    else
                    {
                        if (!isValidCodingList())
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"EncryptBody",0,"Coding List is Not valid ....!isValidCodingList()" );
                            return null;
                        }
                        else
                        {
                            // Dont Allow Bad Body
                            if (!IsValidString(body,sms))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"EncryptBody",0,"Body or SMS is Not valid String ..CHECK Forbidden Char tab...!IsValidString(body,sms)");
                                return null;
                            }
                            else
                            {
                                // Dont Allow Bad SMS
                                if (!IsValidString(sms,sms))
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"EncryptBody",0," SMS is Not valid String Case Dont Allow Bad SMS..CHECK Forbidden Char tab...!IsValidString(sms,sms)");
                                    return null;
                                }
                                else
                                {
                                    // Convert k to N@I139S
                                    string safeString = "";
                                    foreach (char c in body)
                                    {
                                        foreach (var code in Codings)
                                        {
                                            if (Uti.IsNull(code))
                                            {
                                                Uti.NotifyLog(TAG,"EncryptBody",1, " Coding To Avoid SQL injection IsNull ");
                                                return null;
                                            }
                                            else
                                            {
                                                var encodeValue = code.encrypt_id;
                                                var charInDB = code.value;
                                                if (Uti.IsNullOrEmpty(encodeValue))
                                                {
                                                    Uti.NotifyLog(TAG,"EncryptBody",2, " Coding To Avoid SQL injection IsNullOrEmpty ..Detail if (Uti.IsNullOrEmpty(encodeValue))" );
                                                    return null;
                                                }
                                                else
                                                {
                                                    // Allow Empty "Morning Sir"
                                                    if (Uti.IsNull(charInDB))
                                                    {
                                                        Uti.NotifyLog(TAG,"EncryptBody",3, " Coding To Avoid SQL injection IsNull ..Detail if  if (Uti.IsNull(charInDB))" );
                                                        return null;
                                                    }
                                                    else
                                                    {
                                                        // Perfom case sensistive Comparison "A" != "a" allow Space :No trim
                                                        if ((string.Equals(c.ToString(), charInDB)))
                                                        {
                                                            // Convert k to N@I139S
                                                            // Case Found
                                                            safeString = safeString+string.Copy(encodeValue);
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    return safeString;
                                }
                            }
                        }
                        
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, " EncryptBody ",TAG);
                    return null;
                }
            }
        }
        
        public string DecryptBody(string body)
        {
            // It Search So Return Null Allow
            // Thread Synchronisation 
            lock (this)
            {
                string msgLog = " body:" + Uti.ToStringNonNull(body) ;
                Uti.NotifyParameterCaseSomethingWrong(TAG, "DecryptBody", msgLog);
                
                try
                {
                    if (Uti.IsNullOrEmpty(body))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"DecryptBody",0,"body is null or Empty....Uti.IsNullOrEmpty(body)" );
                        return null;
                    }
                    else
                    {
                        if (!isValidCodingList())
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"DecryptBody",0,"Coding list is Null or Empty....!isValidCodingList()" );
                            return null;
                        }
                        else
                        {
                            // Dont Allow Bad Body
                            if (!IsValidString(body,Constants.REQUIRED_PARAMETER_DECRYPT))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"DecryptBody",0,"body is Not valid CASE Dont Allow Bad Body...!IsValidString(body,Constants.REQUIRED_PARAMETER_DECRYPT)" );
                                return null;
                            }
                            else
                            {
                                 // Convert  N@I139S to k
                                    string decodedString = "";
                                    var split = body.Select((c, index) => new {c, index})
                                        .GroupBy(x => x.index/Constants.CHAR_CODE_EQUIVALENT_LENGTH)
                                        .Select(group => group.Select(elem => elem.c))
                                        .Select(chars => new string(chars.ToArray()));
                                    foreach (var str in split)
                                    {
                                        foreach (var code in Codings)
                                        {
                                            if (Uti.IsNull(code))
                                            {
                                                Uti.NotifyLog(TAG,"DecryptBody",1, " Coding To Avoid SQL injection IsNull ");
                                                return null;
                                            }
                                            else
                                            {
                                                var encodeValue = code.encrypt_id;
                                                var charInDB = code.value;
                                                if (Uti.IsNullOrEmpty(encodeValue))
                                                {
                                                    Uti.NotifyLog(TAG,"DecryptBody",2, " Coding To Avoid SQL injection IsNullOrEmpty ..Detail if (Uti.IsNullOrEmpty(encodeValue))" );
                                                    return null;
                                                }
                                                else
                                                {
                                                    // Allow Empty "Morning Sir"
                                                    if (Uti.IsNull(charInDB))
                                                    {
                                                        Uti.NotifyLog(TAG,"DecryptBody",3, " Coding To Avoid SQL injection IsNull ..Detail if  if (Uti.IsNull(charInDB))" );
                                                        return null;
                                                    }
                                                    else
                                                    {
                                                        // Perfom case sensistive Comparison "A" != "a" allow Space :No trim
                                                        if ((string.Equals(str, encodeValue)))
                                                        {
                                                            // Convert k to N@I139S
                                                            // Case Found
                                                            decodedString += charInDB;
                                                            break;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    return decodedString;
                            }
                        }
                        
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, " DecryptBody ",TAG);
                    return null;
                }
            }
        }

        protected bool IsValidString(string body, string sms)
        {
            // isTextContainFordiddenCaractere(emoji, vides , sticker) NOt ALLOW
            lock (this)
            {
                string msgLog = " body:" + Uti.ToStringNonNull(body) + " sms:" + Uti.ToStringNonNull(sms);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "IsValidString", msgLog);

                try
                {
                    if (Uti.IsNullOrEmpty(body) || Uti.IsNullOrEmpty(sms))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"IsValidString",0,"Body or SMS is not Valid or Empty...Uti.IsNullOrEmpty(body) || Uti.IsNullOrEmpty(sms)" );
                        return false;
                    }
                    else
                    {
                        // Coding List Already Valid
                        foreach (char c in body)
                        {
                            bool isFound = false;
                            for (int i = 0; i < Codings.Count; i++)
                            {
                                coding item = Codings[i];
                                if (Uti.IsNull(item))
                                {
                                    Uti.NotifyLog(TAG,"isValidString",0, " Coding To Avoid SQL injection Not valid N°"+i+" " );
                                    return false;
                                }
                                else
                                {
                                    string codeItem = item.value;
                                    // Allow Empty Bonjour Madame :the Space
                                    if (Uti.IsNull(codeItem))
                                    {
                                        Uti.NotifyLog(TAG,"isValidString",1, " Coding To Avoid SQL injection IsNull N°"+i+" " );
                                        return false;
                                    }
                                    else
                                    {
                                        // Perfom case sensistive Comparison "A" != "a" allow Space :No trim
                                        if ((string.Equals(c.ToString(), codeItem)))
                                        {
                                            isFound = true;
                                            break;
                                        }
                                    }
                                }
                            }

                            if (!isFound)
                            {
                                // Not Allow Character found
                                onBadSMS(c, sms);
                                Uti.NotifyLog(TAG,"isValidString",2, " Not Allow Character found Value:=>"+c+"<=" );
                                Uti.NotifyLog(TAG,"isValidString",2, " Not Allow Character found Value JSON : "+JsonConvert.SerializeObject(c)+" " );
                                return false;
                            }
                        }

                        return true;
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, " IsValidString ",TAG);
                    return false;
                }
            }

        }
        
        private bool isValidCodingList()
        {
            lock (this)
            {
                // return Codings.Count > 0; Normal Mode
                return Codings.Count > 100; // Strict Mode on Ne plaisant PAS encoding Mini
            }
        }
        
        protected void onBadSMS(char item, string sms)
        {
            lock (this)
            {
                string msgLog = " item:" + Uti.ToStringNonNull(item) + " sms:" + Uti.ToStringNonNull(sms);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "onBadSMS", msgLog);

                try
                {
                    // Allow Empty cause RC is Empty
                    if (Uti.IsNull(item) || Uti.IsNull(sms))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"onBadSMS",0,"item or sms is Null" );
                        return;
                    }
                    else
                    {
                        var dbEncryption = new DBEncryptionPresenter();
                        dbEncryption.SaveForbiddenCharactere(item.ToString(),sms);
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, " onBadSMS ",TAG);
                    return;
                }
            }
        }

        public void PlayTests()
        {
//            string str = JsonConvert.SerializeObject(Codings);
//            Uti.ToLog(TAG, "PlayTests Codings : "+str);
//            Uti.ToLog(TAG, "PlayTests isIvoryCoastPhoneNumber : "+isIvoryCoastPhoneNumber("7777"));
            /*string str = EncryptBody("Héllo miss monde @.", "lilou");
            if (Uti.IsNull(str))
            {
                str = "null";
            }
            Uti.ToLog(TAG, "PlayTests EncryptBody : "+str);
            string strDec = DecryptBody(String.Copy(str));
            if (Uti.IsNull(strDec))
            {
                strDec = "null";
            }
            Uti.ToLog(TAG, "PlayTests DecryptBody : "+strDec);*/
            // Uti.ToLog(TAG, "PlayTests IsValidString : "+IsValidString(null,null));
            // Uti.ToLog(TAG, "PlayTests IsValidString : "+isValidCodingList());
            
//            var dbEncryption = new DBEncryptionPresenter();
//            for (int i = 0; i < 5; i++)
//            {
//                dbEncryption.SaveForbiddenCharactere("k","milou");
//            }

        }
    }
}