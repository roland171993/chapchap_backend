using System;
using Chapchap.Interfaces;
using Chapchap.Utils;
using Newtonsoft.Json;

namespace Chapchap.Models
{
    public class OperatorInfo:IDisposable,ISerializable
    {
        private const string TAG = "OperatorInfo";
        
        private decimal idOperator;
        private string name;
        private string buySMSStep;
        private string checkSMSStep;
        private string transfertAsRetraitStep;
        private string checkMoneyLeftStep;
        private string depotServerPhone;
        private string retraitServerPhone;

        public decimal IdOperator
        {
            get { return idOperator; }
            set { idOperator = value; }
        }

        public string Name
        {
            get
            {
                if (Uti.IsNullOrEmpty(name))
                {
                    name = "";
                }
                return name;
            }
            set { name = value; }
        }

        public string BuySmsStep
        {
            get
            {
                if (Uti.IsNullOrEmpty(buySMSStep))
                {
                    buySMSStep = "";
                }
                return buySMSStep;
            }
            set { buySMSStep = value; }
        }

        public string CheckSmsStep
        {
            get
            {
                if (Uti.IsNullOrEmpty(checkSMSStep))
                {
                    checkSMSStep = "";
                }
                return checkSMSStep;
            }
            set { checkSMSStep = value; }
        }

        public string TransfertAsRetraitStep
        {
            get
            {
                if (Uti.IsNullOrEmpty(transfertAsRetraitStep))
                {
                    transfertAsRetraitStep = "";
                }
                return transfertAsRetraitStep;
            }
            set { transfertAsRetraitStep = value; }
        }

        public string CheckMoneyLeftStep
        {
            get
            {
                if (Uti.IsNullOrEmpty(checkMoneyLeftStep))
                {
                    checkMoneyLeftStep = "";
                }
                return checkMoneyLeftStep;
            }
            set { checkMoneyLeftStep = value; }
        }

        public string DepotServerPhone
        {
            get
            {
                if (Uti.IsNullOrEmpty(depotServerPhone))
                {
                    depotServerPhone = "";
                }
                return depotServerPhone;
            }
            set { depotServerPhone = value; }
        }

        public string RetraitServerPhone
        {
            get
            {
                if (Uti.IsNullOrEmpty(retraitServerPhone))
                {
                    retraitServerPhone = "";
                }
                return retraitServerPhone;
            }
            set { retraitServerPhone = value; }
        }


        public void Dispose()
        {
            Name = null;
            BuySmsStep = null;
            CheckSmsStep = null;
            TransfertAsRetraitStep = null;
            CheckMoneyLeftStep = null;
            DepotServerPhone = null;
            RetraitServerPhone = null;
        }

        public bool IsValid()
        {
            if (Uti.IsNullNegativeOrZero(IdOperator))
            {
                return false;
            }
            else
            {
                if (Uti.IsNullOrEmpty(Name))
                {
                     return false;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(BuySmsStep))
                    {
                        return false;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(CheckSmsStep))
                        {
                            return false;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(TransfertAsRetraitStep))
                            {
                                return false;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(CheckMoneyLeftStep))
                                {
                                    return false;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(DepotServerPhone))
                                    {
                                        return false;
                                    }
                                    else
                                    {
                                        if (Uti.IsNullOrEmpty(RetraitServerPhone))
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

        public string ToStringJSON()
        {
            if (!IsValid())
            {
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