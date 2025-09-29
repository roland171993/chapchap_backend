﻿using System;
 using System.Net;
 using System.Net.Sockets;
 using System.Text.RegularExpressions;
 using Chapchap.Presenters;
 using Newtonsoft.Json;

 namespace Chapchap.Utils
{
    public static class Uti
    {
        private const string TAG = "Utils";
        private static object myObject = new object();
        public static bool IsNull(object obj)
        {
            if (obj == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool IsNullOrEmpty(string obj)
        {
            if (IsNull(obj))
            {
                return true;
            }
            else
            {
                if (obj.Trim().Equals(""))
                {
                    return true;
                }
                else
                {
                    if (obj.Trim().Length == 0)
                    {
                        return true; 
                    }
                    else
                    {
                        return false;
                    }
                    
                }
            }

        }
        
        public static string ToStringNonNull(object obj)
        {
            if (IsNull(obj))
            {
                return String.Copy(Constants.RESULT_IS_NULL);
            }
            else
            {
                if (obj is string)
                {
                    return obj + " ";// fix same Address pointer
                }

                if (obj is int)
                {
                    return obj + " ";// fix same Address pointer
                }

                if (obj is decimal)
                {
                    return obj + " ";// fix same Address pointer
                }
                else
                {
                    return obj.ToString();
                }
            }
        }

        public static bool ContentEqual(string first, string second)
        {
            if (IsNullOrEmpty(first))
            {
                return false;
            }
            else
            {
                if (IsNullOrEmpty(second))
                {
                    return false;
                }
                else
                {
                    // Perfom case sensistive Comparison "A" != "a" allow Space :No trim
                    if (!(string.Equals(first, second)))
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

        public static bool ContentEqualTrim(string first, string second)
        {
            if (IsNullOrEmpty(first))
            {
                return false;
            }
            else
            {
                if (IsNullOrEmpty(second))
                {
                    return false;
                }
                else
                {
                    // Perfom case sensistive Comparison "A" != "a" allow Space :No trim
                    if (!(string.Equals(first.Trim(), second.Trim())))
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

        public static string GetServerIP()
        {
            IPHostEntry ipHostInfo = Dns.GetHostEntry(Dns.GetHostName());

            foreach (IPAddress address in ipHostInfo.AddressList)
            {
                if (address.AddressFamily == AddressFamily.InterNetwork)
                    return address.ToString();
            }

            return null;
            
        }

        public static void Wait(int sec)
        {
            if (sec < 0)
            {
                return;
            }
            else
            {
                int millis = sec * 1000;
                System.Threading.Thread.Sleep(millis);
            }
            
        }
        
        
        
        public static void NotifyParameter(string tag, string function, string value)
        {
            lock (myObject)
            {
                if (IsNullOrEmpty(tag) || Uti.IsNullOrEmpty(function)|| Uti.IsNullOrEmpty(value))
                {
                    return;
                }
                else
                {
                    string msg = tag + " " + function +" Quick fix Parameters"+ " " + value;
                    string small = " " + function +" Quick fix Parameters"+ " " + value;
                    ToLog(tag, small);

                    var dbLog = new DBLogPresenter();
                    dbLog.SaveBackEnd(msg);
                } 
            }
        }
        
        public static void NotifyParameterCaseSomethingWrong(string tag, string function, string value)
        {
            // Because There is To much Thread Acces.. Avoid Concurrence Exception Cause Update
            lock (myObject)
            {
                if (!Constants.ENABLE_FULL_LOG)
                {
                    return;
                }
                else
                {
                    if (IsNullOrEmpty(tag) || Uti.IsNullOrEmpty(function)|| Uti.IsNullOrEmpty(value))
                    {
                        return;
                    }
                    else
                    {
                        string msg = tag + " " + function +" Quick fix Parameters"+ " " + value;
                        string small = " " + function +" Quick fix Parameters"+ " " + value;
                        ToLog(tag, small);

                        var dbLog = new DBLogPresenter();
                        dbLog.SaveBackEnd(msg);
                    } 
                }
            }
        }

        public static bool IsNullOrEmpty(char obj)
        {
            if (IsNull(obj))
            {
                return true;
            }
            else
            {
                if (obj.ToString().Trim().Equals(""))
                {
                    return true;
                }
                else
                {
                    if (obj.ToString().Trim().Length == 0)
                    {
                        return true; 
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            
        }

        public static T Clone<T>(T source)
        {
            var serialized = JsonConvert.SerializeObject(source);
            return JsonConvert.DeserializeObject<T>(serialized);
        }
        
        public static string ToStringSerialized<T>(T source)
        {
            return ToStringNonNull(JsonConvert.SerializeObject(source));
        }

        public static string Clone(string body)
        {
            if (IsNull(body))
            {
                return null;
            }
            else
            {
//                var bytes = StringToByteArray(body);
//                // No need to Check null since return allow null
//                return ByteArrayToString(bytes);
                return string.Copy(body);


            }
        }
        public static decimal? Clone(decimal number)
        {
            if (IsNull(number))
            {
                return null;
            }
            else
            {
                string value = number + "";
                string newInst = string.Copy(value);
                return decimal.Parse(newInst);


            }
        }
        public static int? Clone(int number)
        {
            if (IsNull(number))
            {
                return null;
            }
            else
            {
                string value = number + "";
                string newInst = string.Copy(value);
                return int.Parse(newInst);
            }
        }
        
        public static string RemoveNonNumeric(this string phone)
        {
            return Regex.Replace(phone, @"[^0-9]", "");
        }

        public static bool isNumber(string number)
        {
            if (IsNullOrEmpty(number))
            {
                return false;
            }
            else
            {
                // Actually I think it is better than TryParse because a very long string could potentially overflow TryParse.
                // https://stackoverflow.com/questions/894263/identify-if-a-string-is-a-number
                return Regex.IsMatch(number, @"^\d+$");
            }
           
        }
        
        
        private static byte[] StringToByteArray(string str)
        {
            System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
            return enc.GetBytes(str);
        }
        
        private static string ByteArrayToString(byte[] arr)
        {
            System.Text.ASCIIEncoding enc = new System.Text.ASCIIEncoding();
            return enc.GetString(arr);
        }

        public static bool IsNullNegativeOrZero(int mNumber)
        {
            if (IsNull(mNumber))
            {
                return true;
            }
            else
            {
                if (mNumber <= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public static bool IsNullNegativeOrZero(decimal mNumber)
        {
            if (IsNull(mNumber))
            {
                return true;
            }
            else
            {
                if (mNumber <= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public static bool IsNullNegativeOrZero(decimal? mNumber)
        {
            if (IsNull(mNumber))
            {
                return true;
            }
            else
            {
                if (mNumber <= 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public static bool IsNullOrNegative(int mNumber)
        {
            if (IsNull(mNumber))
            {
                return true;
            }
            else
            {
                if (mNumber < 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        
        public static bool IsNullOrNegative(long mNumber)
        {
            if (IsNull(mNumber))
            {
                return true;
            }
            else
            {
                if (mNumber < 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        public static void ToLog(string TAGcompo,string value)
        {
            if (IsNull(value) || IsNull(TAGcompo))
            {
                Console.WriteLine(TAGcompo + " ToLog value is Null or TaGcompo Is Null");
                return;
            }
            else
            {
                string msg = TAG+ " "+TAGcompo + " " + value;
                Console.WriteLine(msg);
            }
        }

        public static decimal GetTimeNow()
        {
            var jan1st1970 = new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc);
            return (decimal)(DateTime.UtcNow - jan1st1970).TotalMilliseconds;
        }


        public static void LockAppCauseExceptionHappen()
        {
            lock (myObject)
            {
                SocketManager.GetInstance.OnAppLock();
            }
        }
        
        public static void OnErrorOrExceptionHappen(Exception e,string funcName, string mTag)
        {
            Uti.NotifyLog(ToStringNonNull(mTag), ToStringNonNull(funcName),0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+e.Message.ToString()+" \n Source: "+e.Source+" \n StackTrace: "+e.StackTrace);
            Uti.LockAppCauseExceptionHappen();
        }

        public static void NotifyLog(string tag, string function, int occurrence, string value)
        {
            if (IsNullOrEmpty(tag) || Uti.IsNullOrEmpty(function)|| Uti.IsNullOrEmpty(value))
            {
                return;
            }
            else
            {
                if (IsNullOrNegative(occurrence))
                {
                    return;
                }
                else
                {
                    string msg = "Class:"+ tag + " " + function + " " + occurrence + " " + value;
                    string small = " " + function + " " + occurrence + " " + value;
                    ToLog(tag, small);

                    var dbLog = new DBLogPresenter();
                    dbLog.SaveBackEnd(msg);
                }
            }
        }

        public static void NotifyLogCaseSomethingWrong(string tag, string function, int occurrence, string value)
        {
            if (!Constants.ENABLE_FULL_LOG)
            {
                return;
            }
            else
            {
                // Log 3 sec Timer StartSendSMS trace
                if (IsNullOrEmpty(tag) || Uti.IsNullOrEmpty(function)|| Uti.IsNullOrEmpty(value))
                {
                    return;
                }
                else
                {
                    if (IsNullOrNegative(occurrence))
                    {
                        return;
                    }
                    else
                    {
                        string msg = "Class:"+ tag + " " + function + " " + occurrence + " " + value;
                        string small = " " + function + " " + occurrence + " " + value;
                        ToLog(tag, small);

                        var dbLog = new DBLogPresenter();
                        dbLog.SaveBackEnd(msg);
                    }
                }
            }
            
        }
    }
}