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
    public class EncryptionsController : RestManager
    {
        private const string TAG = "EncryptionsController";

        [HttpGet] 
        [Route(Constants.ROUTE_ENCRYPTION_GET_BAD_SMS_PAGGING)] 
        public async Task<HttpResponseMessage> GetBadSMSAndForbidden(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetBadSMSAndForbidden", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBEncryptionPresenter())
                {
                    var list = db.LoadForbidden(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_ENCRYPTION_GET_BAD_SMS_DATE)]
        public async Task<HttpResponseMessage> GetBadSMSAndForbidden(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetBadSMSAndForbidden", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBEncryptionPresenter())
                {
                    var list = db.LoadForbidden(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }


        [HttpPost]
        [Route(Constants.ROUTE_ENCRYPTION_POST_ENCRYPT)]
        public async Task<HttpResponseMessage> EncryptStringCurio([FromUri] string content)
        {
            string msgLog = " content:" + Uti.ToStringNonNull(content) + " dateEnd:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "EncryptStringCurio", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                var manager = new NoSQLInjectionManager();
                if (Uti.IsNullOrEmpty(content))
                {
                    return null;
                }
                else
                {
                   string valueCrypted = manager.EncryptBody(content, Constants.REQUIRED_PARAMETER_ENCRYPT_REST);
                   if (Uti.IsNullOrEmpty(valueCrypted))
                   {
                       return null;
                   }
                   else
                   {
                       return new
                       {
                           response = valueCrypted
                       };
                   }
                }
                
            });
        }

        [HttpPost]
        [Route(Constants.ROUTE_ENCRYPTION_POST_DECRYPT)]
        public async Task<HttpResponseMessage> DecryptStringCurio([FromUri] string content)
        {
            string msgLog = " content:" + Uti.ToStringNonNull(content) + " dateEnd:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "DecryptStringCurio", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                var manager = new NoSQLInjectionManager();
                if (Uti.IsNullOrEmpty(content))
                {
                    return null;
                }
                else
                {
                    string valueDecrypted = manager.DecryptBody(content);
                    if (Uti.IsNullOrEmpty(valueDecrypted))
                    {
                        return null;
                    }
                    else
                    {
                        return new
                        {
                            response = valueDecrypted
                        };
                    }
                }
                
            });
        }

        [HttpPost]
        [Route(Constants.ROUTE_ENCRYPTION_POST_INJECTION_ENCRYPT)]
        public async Task<HttpResponseMessage> EncryptMessageContainSQLInjection([FromUri] string content)
        {
            string msgLog = " content:" + Uti.ToStringNonNull(content) + " dateEnd:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "EncryptMessageContainSQLInjection", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                if (Uti.IsNullOrEmpty(content))
                {
                    return null;
                }
                else
                {
                    string valueCrypted = StringCipher.Encrypt(content,Constants.KEY_CODING_MESSAGE_CONTAIN_INJECTION);
                    if (Uti.IsNullOrEmpty(valueCrypted))
                    {
                        return null;
                    }
                    else
                    {
                        return new
                        {
                            response = valueCrypted
                        };
                    }
                }
                
            });
        }

        //"http://localhost:1181/api/Encryptions/DecryptMessageContainSQLInjection?content=gIqqma9%2F5HFHssak
        [HttpPost]
        [Route(Constants.ROUTE_ENCRYPTION_POST_INJECTION_DECRYPT)]
        public async Task<HttpResponseMessage> DecryptMessageContainSQLInjection([FromUri] string content)
        {
            string msgLog = " content:" + Uti.ToStringNonNull(content) + " dateEnd:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "DecryptMessageContainSQLInjection", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                if (Uti.IsNullOrEmpty(content))
                {
                    return null;
                }
                else
                {
                    string valueDecrypted = StringCipher.DecryptWithRemoveTag(content,Constants.KEY_CODING_MESSAGE_CONTAIN_INJECTION);
                    if (Uti.IsNullOrEmpty(valueDecrypted))
                    {
                        return null;
                    }
                    else
                    {
                        return new
                        {
                            response = valueDecrypted
                        };
                    }
                }
            });
        }

        [HttpPost]
        [Route(Constants.ROUTE_ENCRYPTION_POST_IS_CI_PHONE)]
        public async Task<HttpResponseMessage> IsCIPhoneNumber([FromUri] string content)
        {
            string msgLog = " content:" + Uti.ToStringNonNull(content) + " dateEnd:";
            Uti.NotifyParameterCaseSomethingWrong(TAG, "IsCIPhoneNumber", msgLog);
            
            return await ResponseFromOneFreeCPU(() =>
                {
                    var manager = new NoSQLInjectionManager();
                    if (Uti.IsNullOrEmpty(content))
                    {
                        return null;
                    }
                    else
                    {
                       bool isCiPhoneNumber = manager.isIvoryCoastPhoneNumber(content);
                       Uti.ToLog(TAG, " isCiPhoneNumber "+isCiPhoneNumber);
                       if (Uti.IsNull(isCiPhoneNumber))
                       {
                           return new
                           {
                               response = false
                           };
                       }
                       else
                       {
                           return new
                           {
                               response = isCiPhoneNumber
                           };
                       }
                    }
                    
                });
        }
    }
}
