using System;
using Chapchap.Interfaces;
using Chapchap.Utils;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Chapchap.Models;
using Chapchap.Tasks;


namespace Chapchap.Presenters
{
    public class DBChapChapPresenter:IOnManageDB,IDisposable
    {
        private const string TAG = "DBChapChapPresenter";
        private SqlConnection connection = null;

        protected SqlConnection Connection
        {
            get { return connection; }
            set { connection = value; }
        }

        public void Ini()
        {

//            Connection = new SqlConnection(
//                WebConfigurationManager.ConnectionStrings[Constants.CONNECTION_STRING_DB_CHAPCHAP].ConnectionString);
//            
//            Connection.Open();
//            string retVal = new SqlCommand("Exec dbo.MakeDouble " + inpVal + ";", 
//                Connection).ExecuteScalar().ToString();
//            Connection.Close();
//            
//            Debug.Print( " RESULT CC " + retVal); 

        }

        public void WantSolde(int idJobPhone, string phone, string password, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                                + " password:" + Uti.ToStringNonNull(password) + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "WantSolde", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG,"WantSolde",0,"idJobPhone is Null Detail ...Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG,"WantSolde",0,"phone is Null or Empty Detail ...Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(password))
                        {
                            Uti.NotifyLog(TAG,"WantSolde",0,"password is Null or Empty Detail ...Uti.IsNullOrEmpty(password)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(msg))
                            {
                                Uti.NotifyLog(TAG,"WantSolde",0,"msg is Null or Empty Detail ...Uti.IsNullOrEmpty(phone)");
                                return;
                            }
                            else
                            {

                                SqlCommand cmd = GetCommand();
                                SqlConnection connec = GetConnection();

                                cmd.CommandText = Constants.PROCEDURE_NAME_WANT_SOLDE;

                                //cmd.Parameters.Add("@IdJobPhone",SqlDbType.BigInt).Value =  1;
                                // cmd.Parameters.Add("@IsDone", SqlDbType.Bit).Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(GetIdJobPhone(idJobPhone));

                                cmd.Parameters.Add(GetPhoneNumber(phone));

                                cmd.Parameters.Add(GetPassword(password));

                                cmd.Parameters.Add(GetSoldeSmsMessage(msg));

                                cmd.Parameters.Add(GetOutputErrorMessage());
                                cmd.Parameters.Add(GetOutputIsDone());
            
                                cmd.Connection = connec;
                                try

                                {
                                    connec.Open();

                                    cmd.ExecuteNonQuery();

                                    string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                    bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                    if (Uti.IsNull(isDone))
                                    {
                                        isDone = false;
                                    }

                                    if (!isDone)
                                    {
                                        // Something happen
                                        Uti.NotifyLog(TAG, "WantSolde",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                        // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                        SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                        return;
                                    }
                                    else
                                    {
                                        Uti.ToLog(TAG, "WantSolde Execution SP Succes errorMessage "+errorMessage);
                                        Uti.ToLog(TAG, "WantSolde Execution SP Succes isDone "+isDone);
                                        PerformSendResponseImmediatly(idJobPhone);
                                        return;
                                    }

                                }

                                catch (Exception ex)

                                {

                                    Uti.NotifyLog(TAG, "WantSolde",0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+ex.Message.ToString());
                                    Uti.LockAppCauseExceptionHappen();

                                }

                                finally

                                {

                                    connec.Close();
                                    connec.Dispose();

                                }
                            }
                        }
                    }
                }
            }
        }
        
        public void WantMiniReleve(int idJobPhone, string phone, string password, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " password:" + Uti.ToStringNonNull(password) + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "WantMiniReleve", msgLog);

                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "WantMiniReleve",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "WantMiniReleve",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(password))
                        {
                            Uti.NotifyLog(TAG, "WantMiniReleve",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(msg))
                            {
                                Uti.NotifyLog(TAG, "WantMiniReleve",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                return;
                            }
                            else
                            {
                                SqlCommand cmd = GetCommand();
                                SqlConnection connec = GetConnection();

                                cmd.CommandText = Constants.PROCEDURE_NAME_WANT_MINI_RELEVE;
                                
                                cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                cmd.Parameters.Add(GetPhoneNumber(phone));
                                cmd.Parameters.Add(GetPassword(password));
                                cmd.Parameters.Add(GetSoldeSmsMessage(msg));
                                
                                cmd.Parameters.Add(GetOutputErrorMessage());
                                cmd.Parameters.Add(GetOutputIsDone());
                
                                cmd.Connection = connec;
                                try
                                {
                                    connec.Open();

                                    cmd.ExecuteNonQuery();
                                    
                                    string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                    bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                    if (Uti.IsNull(isDone))
                                    {
                                        isDone = false;
                                    }

                                    if (!isDone)
                                    {
                                        // Something happen
                                        Uti.NotifyLog(TAG, "WantMiniReleve",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                        // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                        SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                        return;
                                    }
                                    else
                                    {
                                        Uti.ToLog(TAG, "WantMiniReleve Execution SP Succes errorMessage "+errorMessage);
                                        Uti.ToLog(TAG, "WantMiniReleve Execution SP Succes isDone "+isDone);
                                        PerformSendResponseImmediatly(idJobPhone);
                                        return;
                                    }

                                }
                                catch (Exception e)
                                {
                                    Uti.NotifyLog(TAG, "WantMiniReleve",0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+e.Message.ToString());
                                    Uti.LockAppCauseExceptionHappen();
                                }
                                finally
                                {
                                    connec.Close();
                                    connec.Dispose();
                                }
                            }
                        } 
                    }
                }
            }
                
        }

        public void PerformBuySMS(int idJobPhone, string phone, string password, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " password:" + Uti.ToStringNonNull(password) + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "PerformBuySMS", msgLog);

                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "PerformBuySMS",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "PerformBuySMS",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(password))
                        {
                            Uti.NotifyLog(TAG, "PerformBuySMS",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(msg))
                            {
                                Uti.NotifyLog(TAG, "PerformBuySMS",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                return;
                            }
                            else
                            {
                                SqlCommand cmd = GetCommand();
                                SqlConnection connec = GetConnection();

                                cmd.CommandText = Constants.PROCEDURE_NAME_PERFORM_BUY_SMS;
                                
                                cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                cmd.Parameters.Add(GetPhoneNumber(phone));
                                cmd.Parameters.Add(GetPassword(password));
                                cmd.Parameters.Add(GetBuy100SmsMessage(msg));
                                
                                cmd.Parameters.Add(GetOutputErrorMessage());
                                cmd.Parameters.Add(GetOutputIsDone());
                
                                cmd.Connection = connec;
                                
                                try
                                {
                                    connec.Open();
                                    cmd.ExecuteNonQuery();
                                    
                                    string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                    bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                    
                                    if (Uti.IsNull(isDone))
                                    {
                                        isDone = false;
                                    }
                                    if (!isDone)
                                    {
                                        // Something happen
                                        Uti.NotifyLog(TAG, "PerformBuySMS",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                        // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                        SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                        return;
                                    }
                                    else
                                    {
                                        Uti.ToLog(TAG, "PerformBuySMS Execution SP Succes errorMessage "+errorMessage);
                                        Uti.ToLog(TAG, "PerformBuySMS Execution SP Succes isDone "+isDone);
                                        PerformSendResponseImmediatly(idJobPhone);
                                        return;
                                    }
                                }
                                catch (Exception e)
                                {
                                    Uti.NotifyLog(TAG, "PerformBuySMS",0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+e.Message.ToString());
                                    Uti.LockAppCauseExceptionHappen();
                                }
                                finally
                                {
                                    connec.Close();
                                    connec.Dispose();
                                }
                            }
                        }
                    }
                }
            }
        }

        public void WantDoAchat(int idJobPhone, string phoneCustomer, string phoneSeller, int moneyTranfered, string msg)
        {

            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phoneCustomer:" + Uti.ToStringNonNull(phoneCustomer)
                            + " phoneSeller:" + Uti.ToStringNonNull(phoneSeller) + " moneyTranfered:" + Uti.ToStringNonNull(moneyTranfered)
                            + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "WantDoAchat", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "WantDoAchat",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phoneCustomer))
                    {
                        Uti.NotifyLog(TAG, "WantDoAchat",0,"phoneCustomer Null Is or Empty ...Detail: Uti.IsNullOrEmpty(phoneCustomer)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(phoneSeller))
                        {
                           Uti.NotifyLog(TAG, "WantDoAchat",0,"phoneSeller Is Null or Empty  ...Detail: Uti.IsNullOrEmpty(phoneSeller)");
                           return; 
                        }
                        else
                        {
                            if (Uti.IsNullOrNegative(moneyTranfered))
                            {
                                Uti.NotifyLog(TAG, "WantDoAchat",0,"moneyTranfered Is Null or Negative  ...Detail: Uti.IsNullOrNegative(moneyTranfered)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(msg))
                                {
                                    Uti.NotifyLog(TAG, "WantDoAchat",0,"msg Is Null or Empty...Detail: Uti.IsNullOrEmpty(msg)");
                                    return;
                                }
                                else
                                {
                                    SqlCommand cmd = GetCommand();
                                    SqlConnection connec = GetConnection();

                                    cmd.CommandText = Constants.PROCEDURE_NAME_WANT_DO_ACHAT;
                                    
                                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                    cmd.Parameters.Add(GetPhoneCustomer(phoneCustomer));
                                    cmd.Parameters.Add(GetPhoneSeller(phoneSeller));
                                    cmd.Parameters.Add(GetMoneyTranfered(moneyTranfered));
                                    cmd.Parameters.Add(GetWantSmsMessage(msg));
                                    
                                    cmd.Parameters.Add(GetOutputErrorMessage());
                                    cmd.Parameters.Add(GetOutputIsDone());
                
                                    cmd.Connection = connec;
                                    try
                                    {
                                        connec.Open();
                                        cmd.ExecuteNonQuery();
                                    
                                        string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                        bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                        
                                        if (Uti.IsNull(isDone))
                                        {
                                            isDone = false;
                                        }
                                        if (!isDone)
                                        {
                                            // Something happen
                                            Uti.NotifyLog(TAG, "WantDoAchat",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                            // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                            SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                            return;
                                        }
                                        else
                                        {
                                            Uti.ToLog(TAG, "WantDoAchat Execution SP Succes errorMessage "+errorMessage);
                                            Uti.ToLog(TAG, "WantDoAchat Execution SP Succes isDone "+isDone);
                                            PerformSendResponseImmediatly(idJobPhone);
                                            return;
                                        }

                                    }
                                    catch (Exception e)
                                    {
                                        Uti.NotifyLog(TAG, "WantDoAchat",0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+e.Message.ToString());
                                        Uti.LockAppCauseExceptionHappen();
                                    }
                                    finally
                                    {
                                        connec.Close();
                                        connec.Dispose();
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void ConfirmAchat(int idJobPhone, string phone,string code, string password, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " code:" + Uti.ToStringNonNull(code) + " password:" + Uti.ToStringNonNull(password)
                            + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "ConfirmAchat", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "ConfirmAchat",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "ConfirmAchat",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(code))
                        {
                            Uti.NotifyLog(TAG, "ConfirmAchat",0,"code Is Null or Empty ...Detail: Uti.IsNullOrEmpty(code)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(password))
                            {
                                Uti.NotifyLog(TAG, "ConfirmAchat",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(msg))
                                {
                                    Uti.NotifyLog(TAG, "ConfirmAchat",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                                    return;
                                }
                                else
                                {
                                    SqlCommand cmd = GetCommand();
                                    SqlConnection connec = GetConnection();

                                    cmd.CommandText = Constants.PROCEDURE_NAME_CONFIRM_ACHAT;
                                    
                                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                    cmd.Parameters.Add(GetPhoneNumber(phone));
                                    cmd.Parameters.Add(GetCodeFromPhone(code));
                                    cmd.Parameters.Add(GetPassword(password));
                                    cmd.Parameters.Add(GetConfirmSmsMessage(msg));
                                    
                                    cmd.Parameters.Add(GetOutputErrorMessage());
                                    cmd.Parameters.Add(GetOutputIsDone());
                
                                    cmd.Connection = connec;
                                    try
                                    {
                                        connec.Open();
                                        cmd.ExecuteNonQuery();
                                    
                                        string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                        bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                        
                                        if (Uti.IsNull(isDone))
                                        {
                                            isDone = false;
                                        }
                                        if (!isDone)
                                        {
                                            // Something happen
                                            Uti.NotifyLog(TAG, "ConfirmAchat",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                            // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                            SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                            return;
                                        }
                                        else
                                        {
                                            Uti.ToLog(TAG, "ConfirmAchat Execution SP Succes errorMessage "+errorMessage);
                                            Uti.ToLog(TAG, "ConfirmAchat Execution SP Succes isDone "+isDone);
                                            PerformSendResponseImmediatly(idJobPhone);
                                            return;
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        OnErrorOrExceptionHappen(e, "ConfirmAchat");
                                    }
                                    finally
                                    {
                                        CloseAndDispose(connec);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        
        public void WantMergeWallet(int idJobPhone, string phoneMaster,string phoneSlave, string passwordMaster,string passwordSlave, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phoneMaster:" + Uti.ToStringNonNull(phoneMaster)
                            + " phoneSlave:" + Uti.ToStringNonNull(phoneSlave) + " passwordMaster:" + Uti.ToStringNonNull(passwordMaster)
                            + " passwordSlave" + Uti.ToStringNonNull(passwordSlave)+" msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "WantMergeWallet", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "WantMergeWallet",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phoneMaster))
                    {
                        Uti.NotifyLog(TAG, "WantMergeWallet",0,"phoneMaster Is Null or Empty...Detail: Uti.IsNullOrEmpty(phoneMaster)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(phoneSlave))
                        {
                            Uti.NotifyLog(TAG, "WantMergeWallet",0,"phoneSlave Is Null or Empty...Detail: Uti.IsNullOrEmpty(phoneSlave)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(passwordMaster))
                            {
                                Uti.NotifyLog(TAG, "WantMergeWallet",0,"passwordMaster Is Null or Empty...Detail: Uti.IsNullOrEmpty(passwordMaster)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(passwordSlave))
                                {
                                    Uti.NotifyLog(TAG, "WantMergeWallet",0,"passwordSlave Is Null or Empty...Detail: Uti.IsNullOrEmpty(passwordSlave)");
                                    return;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(msg))
                                    {
                                        Uti.NotifyLog(TAG, "WantMergeWallet",0,"msg Is Null or Empty...Detail: Uti.IsNullOrEmpty(msg)");
                                        return;
                                    }
                                    else
                                    {
                                        SqlCommand cmd = GetCommand();
                                        SqlConnection connec = GetConnection();

                                        cmd.CommandText = Constants.PROCEDURE_NAME_WANT_MERGE_WALLET;
                                        
                                        cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                        cmd.Parameters.Add(GetPhoneNumberMaster(phoneMaster));
                                        cmd.Parameters.Add(GetPhoneNumberSlave(phoneSlave));
                                        cmd.Parameters.Add(GetPasswordMaster(passwordMaster));
                                        cmd.Parameters.Add(GetPasswordSlave(passwordSlave));
                                        cmd.Parameters.Add(GetMergeSmsMessage(msg));
                                        
                                        cmd.Parameters.Add(GetOutputErrorMessage());
                                        cmd.Parameters.Add(GetOutputIsDone());
                
                                        cmd.Connection = connec;
                                        try
                                        {
                                            connec.Open();
                                            cmd.ExecuteNonQuery();
                                    
                                            string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                            bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                            
                                            if (Uti.IsNull(isDone))
                                            {
                                                isDone = false;
                                            }
                                            if (!isDone)
                                            {
                                                // Something happen
                                                Uti.NotifyLog(TAG, "WantMergeWallet",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                                // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                                SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                                return;
                                            }
                                            else
                                            {
                                                Uti.ToLog(TAG, "WantMergeWallet Execution SP Succes errorMessage "+errorMessage);
                                                Uti.ToLog(TAG, "WantMergeWallet Execution SP Succes isDone "+isDone);
                                                PerformSendResponseImmediatly(idJobPhone);
                                                return;
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            OnErrorOrExceptionHappen(e, "WantMergeWallet");
                                        }
                                        finally
                                        {
                                            CloseAndDispose(connec);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        
        public void ConfirmMergeWallet(int idJobPhone, string phoneSlave, string code, string passwordMaster, string passwordSlave, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phoneSlave:" + Uti.ToStringNonNull(phoneSlave)
                            + " code:" + Uti.ToStringNonNull(code) + " passwordMaster:" + Uti.ToStringNonNull(passwordMaster)
                            + " passwordSlave" + Uti.ToStringNonNull(passwordSlave)+" msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "ConfirmMergeWallet", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "ConfirmMergeWallet",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phoneSlave))
                    {
                       Uti.NotifyLog(TAG, "ConfirmMergeWallet",0,"phoneSlave Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phoneSlave)");
                       return; 
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(code))
                        {
                            Uti.NotifyLog(TAG, "ConfirmMergeWallet",0,"code Is Null or Empty ...Detail: Uti.IsNullOrEmpty(code)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(passwordMaster))
                            {
                                Uti.NotifyLog(TAG, "ConfirmMergeWallet",0,"passwordMaster Is Null or Empty ...Detail: Uti.IsNullOrEmpty(passwordMaster)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(passwordSlave))
                                {
                                    Uti.NotifyLog(TAG, "ConfirmMergeWallet",0,"passwordSlave Is Null or Empty ...Detail: Uti.IsNullOrEmpty(passwordSlave)");
                                    return;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(msg))
                                    {
                                        Uti.NotifyLog(TAG, "ConfirmMergeWallet",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                        return;
                                    }
                                    else
                                    {
                                        SqlCommand cmd = GetCommand();
                                        SqlConnection connec = GetConnection();

                                        cmd.CommandText = Constants.PROCEDURE_NAME_CONFIRM_MERGE_WALLET;
                                        
                                        cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                        cmd.Parameters.Add(GetPhoneNumberSlave(phoneSlave));
                                        cmd.Parameters.Add(GetCodeFromPhone(code));
                                        cmd.Parameters.Add(GetPasswordMaster(passwordMaster));
                                        cmd.Parameters.Add(GetPasswordSlave(passwordSlave));
                                        cmd.Parameters.Add(GetConfirmSmsMessage(msg));
                                        
                                        cmd.Parameters.Add(GetOutputErrorMessage());
                                        cmd.Parameters.Add(GetOutputIsDone());
                
                                        cmd.Connection = connec;
                                        try
                                        {
                                            connec.Open();
                                            cmd.ExecuteNonQuery();
                                    
                                            string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                            bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                            
                                            if (Uti.IsNull(isDone))
                                            {
                                                isDone = false;
                                            }
                                            if (!isDone)
                                            {
                                                // Something happen
                                                Uti.NotifyLog(TAG, "ConfirmMergeWallet",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                                // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                                SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                                return;
                                            }
                                            else
                                            {
                                                Uti.ToLog(TAG, "ConfirmMergeWallet Execution SP Succes errorMessage "+errorMessage);
                                                Uti.ToLog(TAG, "ConfirmMergeWallet Execution SP Succes isDone "+isDone);
                                                PerformSendResponseImmediatly(idJobPhone);
                                                return;
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            OnErrorOrExceptionHappen(e, "ConfirmMergeWallet");
                                        }
                                        finally
                                        {
                                            CloseAndDispose(connec);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void PerformDepot(int idJobPhone, string phone, string msg, int moneyGiven, string numTransac, string serverPhone)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " moneyGiven:" + Uti.ToStringNonNull(moneyGiven) + " numTransac:" + Uti.ToStringNonNull(numTransac)
                            + " serverPhone" + Uti.ToStringNonNull(serverPhone)+" msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "PerformDepot", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "PerformDepot",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "PerformDepot",0,"phone Is Null or Empty...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(moneyGiven))
                        {
                            Uti.NotifyLog(TAG, "PerformDepot",0,"moneyGiven Is Null or Negative or Zero...Detail: Uti.IsNullNegativeOrZero(moneyGiven)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(numTransac))
                            {
                                Uti.NotifyLog(TAG, "PerformDepot",0,"numTransac Is Null or Empty...Detail: Uti.IsNullOrEmpty(numTransac)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(serverPhone))
                                {
                                    Uti.NotifyLog(TAG, "PerformDepot",0,"serverPhone Is Null or Empty...Detail: Uti.IsNullOrEmpty(serverPhone)");
                                    return;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(msg))
                                    {
                                        Uti.NotifyLog(TAG, "PerformDepot",0,"msg Is Null or Empty...Detail: Uti.IsNullOrEmpty(msg)");
                                        return;
                                    }
                                    else
                                    {
                                        SqlCommand cmd = GetCommand();
                                        SqlConnection connec = GetConnection();

                                        cmd.CommandText = Constants.PROCEDURE_NAME_PERFORM_DEPOT;
                                        
                                        cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                        cmd.Parameters.Add(GetPhoneNumber(phone));
                                        cmd.Parameters.Add(GetDepotSmsMessage(msg));
                                        cmd.Parameters.Add(GetMoneyGiven(moneyGiven));
                                        cmd.Parameters.Add(GetOperatorNumTransaction(numTransac));
                                        cmd.Parameters.Add(GetSenderServerPhone(serverPhone));
                                        
                                        cmd.Parameters.Add(GetOutputErrorMessage());
                                        cmd.Parameters.Add(GetOutputIsDone());

                                        cmd.Connection = connec;
                                        try
                                        {
                                            connec.Open();
                                            cmd.ExecuteNonQuery();
                                            
                                            string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                            bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                            
                                            if (Uti.IsNull(isDone))
                                            {
                                                isDone = false;
                                            }
                                            if (!isDone)
                                            {
                                                // Something happen
                                                Uti.NotifyLog(TAG, "PerformDepot",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                                // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                                SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                                return;
                                            }
                                            else
                                            {
                                                Uti.ToLog(TAG, "PerformDepot Execution SP Succes errorMessage "+errorMessage);
                                                Uti.ToLog(TAG, "PerformDepot Execution SP Succes isDone "+isDone);
                                                PerformSendResponseImmediatly(idJobPhone);
                                                return;
                                            }
                                        }
                                        catch (Exception e)
                                        {
                                            OnErrorOrExceptionHappen(e, "PerformDepot");
                                        }
                                        finally
                                        {
                                            CloseAndDispose(connec);
                                        }
                                    } 
                                }
                            }
                        }
                    }
                }
            }
        }

        public void PerformRetrait(int idJobPhone, string phone, int moneyWant,string password, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " moneyWant:" + Uti.ToStringNonNull(moneyWant) + " password:" + Uti.ToStringNonNull(password)
                            + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "PerformRetrait", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "PerformRetrait",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "PerformRetrait",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(moneyWant))
                        {
                            Uti.NotifyLog(TAG, "PerformRetrait",0,"moneyWant Is Null or Zero or Negative ...Detail: Uti.IsNullNegativeOrZero(moneyWant)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(password))
                            {
                                Uti.NotifyLog(TAG, "PerformRetrait",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(msg))
                                {
                                    Uti.NotifyLog(TAG, "PerformRetrait",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                    return;
                                }
                                else
                                {
                                    SqlCommand cmd = GetCommand();
                                    SqlConnection connec = GetConnection();

                                    cmd.CommandText = Constants.PROCEDURE_NAME_PERFORM_RETRAIT;
                                    
                                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                    cmd.Parameters.Add(GetPhoneNumber(phone));
                                    cmd.Parameters.Add(GetMoneyWant(moneyWant));
                                    cmd.Parameters.Add(GetPassword(password));
                                    cmd.Parameters.Add(GetSmsMessage(msg));
                                    
                                    cmd.Parameters.Add(GetOutputIsDone());
                                    cmd.Parameters.Add(GetOutputErrorMsg());
                                    
                                    cmd.Connection = connec;
                                    try
                                    {
                                        connec.Open();
                                        cmd.ExecuteNonQuery();
                                            
                                        string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MSG,cmd);
                                        bool isDone = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                        
                                        if (Uti.IsNull(isDone))
                                        {
                                            isDone = false;
                                        }
                                        if (!isDone)
                                        {
                                            // Something happen
                                            Uti.NotifyLog(TAG, "PerformRetrait",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                            // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                            SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                            return;
                                        }
                                        else
                                        {
                                            Uti.ToLog(TAG, "PerformRetrait Execution SP Succes errorMessage "+errorMessage);
                                            Uti.ToLog(TAG, "PerformRetrait Execution SP Succes isDone "+isDone);
                                            PerformSendResponseImmediatly(idJobPhone);
                                            return;
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        OnErrorOrExceptionHappen(e, "PerformRetrait");
                                    }
                                    finally
                                    {
                                        CloseAndDispose(connec);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void AccountCreate(int idJobPhone, string phone, string password, string confirmPassword, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " password:" + Uti.ToStringNonNull(password) + " confirmPassword:" + Uti.ToStringNonNull(confirmPassword)
                            + " msg:" + Uti.ToStringNonNull(msg);
                Uti.NotifyParameter(TAG, "AccountCreate", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "AccountCreate",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "AccountCreate",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(password))
                        {
                           Uti.NotifyLog(TAG, "AccountCreate",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                           return; 
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(confirmPassword))
                            {
                                Uti.NotifyLog(TAG, "AccountCreate",0,"confirmPassword Is Null or Empty ...Detail: Uti.IsNullOrEmpty(confirmPassword)");
                                return; 
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(msg))
                                {
                                    Uti.NotifyLog(TAG, "AccountCreate",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                    return;
                                }
                                else
                                {
                                    SqlCommand cmd = GetCommand();
                                    SqlConnection connec = GetConnection();

                                    cmd.CommandText = Constants.PROCEDURE_NAME_ACCOUNT_CREATE;
                                    
                                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                    cmd.Parameters.Add(GetPhoneNumber(phone));
                                    cmd.Parameters.Add(GetPassword(password));
                                    cmd.Parameters.Add(GetConfirmPassword(confirmPassword));
                                    cmd.Parameters.Add(GetCreateSmsMessage(msg));
                                    
                                    cmd.Parameters.Add(GetOutputCreatedIdPhone());
                                    cmd.Parameters.Add(GetOutputCreatedIdPerson());
                                    cmd.Parameters.Add(GetOutputCreatedIdWallet());
                                    cmd.Parameters.Add(GetOutputErrorMessage());
                                    cmd.Parameters.Add(GetOutputIsDone());

                                    cmd.Connection = connec;
                                    try
                                    {
                                        connec.Open();
                                        cmd.ExecuteNonQuery();
                                            
                                        string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                        bool isDone         = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                        
                                        if (Uti.IsNull(isDone))
                                        {
                                            isDone = false;
                                        }
                                        if (!isDone)
                                        {
                                            // Something happen
                                            Uti.NotifyLog(TAG, "AccountCreate",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                            // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                            SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                            return;
                                        }
                                        else
                                        {
                                            Uti.ToLog(TAG, "AccountCreate Execution SP Succes errorMessage "+errorMessage);
                                            Uti.ToLog(TAG, "AccountCreate Execution SP Succes isDone "+isDone);
                                            PerformSendResponseImmediatly(idJobPhone);
                                            return;
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        OnErrorOrExceptionHappen(e, "AccountCreate");
                                    }
                                    finally
                                    {
                                        CloseAndDispose(connec);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void AccountUpdate(int idJobPhone, string phone,string password, string newPassword, string confirmNewPassword, string firstName, string lastName, string msg, bool caseOnlyPassword, bool caseOnlyName)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                            + " password: "+ Uti.ToStringNonNull(password)+" newPassword:" + Uti.ToStringNonNull(newPassword) + " confirmNewPassword:" + Uti.ToStringNonNull(confirmNewPassword)
                            + " firstName:" + Uti.ToStringNonNull(firstName) + " firstName "+Uti.ToStringNonNull(firstName) 
                            + " lastName: "+ Uti.ToStringNonNull(lastName) + " caseOnlyPassword: "+Uti.ToStringNonNull(caseOnlyPassword)
                            + " caseOnlyName: "+Uti.ToStringNonNull(caseOnlyName)+ " msg: "+Uti.ToStringNonNull(msg);
            
                Uti.NotifyParameter(TAG, "AccountUpdate", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "AccountUpdate",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "AccountUpdate",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(password))
                        {
                            Uti.NotifyLog(TAG, "AccountUpdate",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(msg))
                            {
                                Uti.NotifyLog(TAG, "AccountUpdate",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(newPassword))
                                {
                                    newPassword = "";
                                }
                                if (Uti.IsNullOrEmpty(confirmNewPassword))
                                {
                                    confirmNewPassword = "";
                                }
                                if (Uti.IsNullOrEmpty(firstName))
                                {
                                    firstName = "";
                                }
                                if (Uti.IsNullOrEmpty(lastName))
                                {
                                    lastName = "";
                                }
                                if (Uti.IsNull(caseOnlyName))
                                {
                                    caseOnlyName = false;
                                }
                                if (Uti.IsNull(caseOnlyPassword))
                                {
                                    caseOnlyPassword = false;
                                }
                                
                                SqlCommand cmd = GetCommand();
                                SqlConnection connec = GetConnection();

                                cmd.CommandText = Constants.PROCEDURE_NAME_ACCOUNT_UPDATE;
                                
                                cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                cmd.Parameters.Add(GetPhoneNumber(phone));
                                cmd.Parameters.Add(GetPassword(password));
                                cmd.Parameters.Add(GetNewPassword(newPassword));
                                cmd.Parameters.Add(GetConfirmNewPassword(confirmNewPassword));
                                cmd.Parameters.Add(GetFirstName(firstName));
                                cmd.Parameters.Add(GetLastName(lastName));
                                cmd.Parameters.Add(GetUpdateSmsMessage(msg));
                                cmd.Parameters.Add(GetCaseOnlyPassword(caseOnlyPassword));
                                cmd.Parameters.Add(GetCaseOnlyName(caseOnlyName));
                                
                                cmd.Parameters.Add(GetOutputErrorMessage());
                                cmd.Parameters.Add(GetOutputIsDone());

                                cmd.Connection = connec;
                                try
                                {
                                    connec.Open();
                                    cmd.ExecuteNonQuery();
                                                
                                    string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                    bool isDone         = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                            
                                    if (Uti.IsNull(isDone))
                                    {
                                        isDone = false;
                                    }
                                    if (!isDone)
                                    {
                                        // Something happen
                                        Uti.NotifyLog(TAG, "AccountUpdate",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                        // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                        SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                        return;
                                    }
                                    else
                                    {
                                        Uti.ToLog(TAG, "AccountUpdate Execution SP Succes errorMessage "+errorMessage);
                                        Uti.ToLog(TAG, "AccountUpdate Execution SP Succes isDone "+isDone);
                                        PerformSendResponseImmediatly(idJobPhone);
                                        return;
                                    }
                                }
                                catch (Exception e)
                                {
                                    OnErrorOrExceptionHappen(e, "AccountUpdate");
                                }
                                finally
                                {
                                    CloseAndDispose(connec);
                                }

                            }
                        }
                    }
                }
            }
        }

        public void AccountDeleteOrLock(int idJobPhone, string phone, string password, string reason, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                        + " password: "+ Uti.ToStringNonNull(password)+" reason:" + Uti.ToStringNonNull(reason) 
                        +" msg: "+Uti.ToStringNonNull(msg);
        
                Uti.NotifyParameter(TAG, "AccountDeleteOrLock", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "AccountDeleteOrLock",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "AccountDeleteOrLock",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(password))
                        {
                            Uti.NotifyLog(TAG, "AccountDeleteOrLock",0,"password Is Null or Empty ...Detail: Uti.IsNullOrEmpty(password)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(reason))
                            {
                                Uti.NotifyLog(TAG, "AccountDeleteOrLock",0,"reason Is Null or Empty ...Detail: Uti.IsNullOrEmpty(reason)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(msg))
                                {
                                    Uti.NotifyLog(TAG, "AccountDeleteOrLock",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                                    return;
                                }
                                else
                                {
                                    SqlCommand cmd = GetCommand();
                                    SqlConnection connec = GetConnection();

                                    cmd.CommandText = Constants.PROCEDURE_NAME_ACCOUNT_DELETE_OR_LOCK;
                                    
                                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                                    cmd.Parameters.Add(GetPhoneNumber(phone));
                                    cmd.Parameters.Add(GetPassword(password));
                                    cmd.Parameters.Add(GetDeleteSmsMessage(msg));
                                    cmd.Parameters.Add(GetReason(reason));
                                    
                                    cmd.Parameters.Add(GetOutputErrorMessage());
                                    cmd.Parameters.Add(GetOutputIsDone());

                                    cmd.Connection = connec;
                                    try
                                    {
                                        connec.Open();
                                        cmd.ExecuteNonQuery();
                                                
                                        string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                        bool isDone         = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                            
                                        if (Uti.IsNull(isDone))
                                        {
                                            isDone = false;
                                        }
                                        if (!isDone)
                                        {
                                            // Something happen
                                            Uti.NotifyLog(TAG, "AccountDeleteOrLock",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                            // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                            SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                            return;
                                        }
                                        else
                                        {
                                            Uti.ToLog(TAG, "AccountDeleteOrLock Execution SP Succes errorMessage "+errorMessage);
                                            Uti.ToLog(TAG, "AccountDeleteOrLock Execution SP Succes isDone "+isDone);
                                            PerformSendResponseImmediatly(idJobPhone);
                                            return;
                                        }
                                    }
                                    catch (Exception e)
                                    {
                                        OnErrorOrExceptionHappen(e, "AccountDeleteOrLock");
                                    }
                                    finally
                                    {
                                        CloseAndDispose(connec);
                                    }
                                    
                                }
                            }
                        }
                    }
                }
            }
        }

        public void FinishSendSMS(int idJobPhone, decimal idToSendJob, string operatorName, string numTransacRetrait, string smsRetrait, bool isRetraitSMS, string numTransacDepot, string smsDepot, bool isDepotSms, bool isSimpleSms)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " idToSendJob:" + Uti.ToStringNonNull(idToSendJob)
                            + " operatorName:"+ Uti.ToStringNonNull(operatorName)+" numTransacRetrait:" + Uti.ToStringNonNull(numTransacRetrait) 
                            + " smsRetrait:"+ Uti.ToStringNonNull(smsRetrait) + " smsRetrait:"+ Uti.ToStringNonNull(smsRetrait)
                            + " isRetraitSMS:"+ Uti.ToStringNonNull(isRetraitSMS) + " numTransacDepot:"+ Uti.ToStringNonNull(numTransacDepot)
                            + " smsDepot:"+ Uti.ToStringNonNull(smsDepot) + " isDepotSms:"+Uti.ToStringNonNull(isDepotSms)
                            + " isSimpleSms:"+ Uti.ToStringNonNull(isSimpleSms);
        
                Uti.NotifyParameter(TAG, "FinishSendSMS", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "FinishSendSMS",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullNegativeOrZero(idToSendJob))
                    {
                        Uti.NotifyLog(TAG, "FinishSendSMS",0,"idJobPhone Is Null or Negative or Zero ...Detail: Uti.IsNullNegativeOrZero(idToSendJob)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(operatorName))
                        {
                            Uti.NotifyLog(TAG, "FinishSendSMS",0,"operatorName Is Null or Empty...Detail: Uti.IsNullOrEmpty(operatorName)");
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(numTransacRetrait))
                            {
                                numTransacRetrait = "";
                            }
                            if (Uti.IsNullOrEmpty(smsRetrait))
                            {
                                smsRetrait = "";
                            }
                            if (Uti.IsNull(isRetraitSMS))
                            {
                                isRetraitSMS = false;
                            }
                            if (Uti.IsNullOrEmpty(numTransacDepot))
                            {
                                numTransacDepot = "";
                            }
                            if (Uti.IsNullOrEmpty(smsDepot))
                            {
                                smsDepot = "";
                            }
                            if (Uti.IsNull(isDepotSms))
                            {
                                isDepotSms = false;
                            }
                            if (Uti.IsNull(isSimpleSms))
                            {
                                isSimpleSms = false;
                            }
                            
                            SqlCommand cmd = GetCommand();
                            SqlConnection connec = GetConnection();

                            cmd.CommandText = Constants.PROCEDURE_NAME_FINISH_SEND_SMS;
                            
                            cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                            cmd.Parameters.Add(GetOperatorName(operatorName));
                            cmd.Parameters.Add(GetNumTransacRetrait(numTransacRetrait));
                            cmd.Parameters.Add(GetSmsRetrait(smsRetrait));
                            cmd.Parameters.Add(GetIsRetraitSms(isRetraitSMS));
                            cmd.Parameters.Add(GetNumTransacDepot(numTransacDepot));
                            cmd.Parameters.Add(GetSmsDepot(smsDepot));
                            cmd.Parameters.Add(GetIsDepotSms(isDepotSms));
                            cmd.Parameters.Add(GetIsSimpleSms(isDepotSms));
                            
                            cmd.Parameters.Add(GetOutputIsDone());
                            cmd.Parameters.Add(GetOutputErrorMsg());

                            cmd.Connection = connec;
                            try
                            {
                                connec.Open();
                                cmd.ExecuteNonQuery();
                                                
                                
                                bool isDone         = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MSG,cmd);
                                            
                                if (Uti.IsNull(isDone))
                                {
                                    isDone = false;
                                }
                                if (!isDone)
                                {
                                    // Something happen
                                    Uti.NotifyLog(TAG, "FinishSendSMS",1," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                    // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                    SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                    return;
                                }
                                Uti.ToLog(TAG, "FinishSendSMS Execution SP Succes errorMessage "+errorMessage);
                                Uti.ToLog(TAG, "FinishSendSMS Execution SP Succes isDone "+isDone);
                            }
                            catch (Exception e)
                            {
                                OnErrorOrExceptionHappen(e, "FinishSendSMS");
                            }
                            finally
                            {
                                CloseAndDispose(connec);
                            }
                        }
                    }
                }
            }
        }

        public void SendHelpSMS(int idJobPhone, string phone, string msg)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone) + " phone:" + Uti.ToStringNonNull(phone)
                                +" msg: "+Uti.ToStringNonNull(msg);
        
                Uti.NotifyParameter(TAG, "SendHelpSMS", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "SendHelpSMS",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    if (Uti.IsNullOrEmpty(phone))
                    {
                        Uti.NotifyLog(TAG, "SendHelpSMS",0,"phone Is Null or Empty ...Detail: Uti.IsNullOrEmpty(phone)");
                        return;
                    }
                    else
                    {
                        if (Uti.IsNullOrEmpty(msg))
                        {
                            Uti.NotifyLog(TAG, "SendHelpSMS",0,"msg Is Null or Empty ...Detail: Uti.IsNullOrEmpty(msg)");
                            return;
                        }
                        else
                        {
                            SqlCommand cmd = GetCommand();
                            SqlConnection connec = GetConnection();

                            cmd.CommandText = Constants.PROCEDURE_NAME_SEND_HELP_SMS;
                            
                            cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                            cmd.Parameters.Add(GetPhoneNumber(phone));
                            cmd.Parameters.Add(GetHelpSmsMessage(msg));
                            
                            cmd.Parameters.Add(GetOutputErrorMessage());
                            cmd.Parameters.Add(GetOutputIsDone());

                            cmd.Connection = connec;
                            try
                            {
                                connec.Open();
                                cmd.ExecuteNonQuery();
                                                
                                
                                bool isDone         = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_DONE, cmd);
                                string errorMessage = GetResponseString(Constants.BUNDLE_PARAMETER_ERROR_MESSAGE,cmd);
                                            
                                if (Uti.IsNull(isDone))
                                {
                                    isDone = false;
                                }
                                if (!isDone)
                                {
                                    // Something happen
                                    Uti.NotifyLog(TAG, "SendHelpSMS",0," Response SP is not done Mean Something happen errorMessage: "+errorMessage);
                                    // Uti.LockAppCauseExceptionHappen(); Maybe Wrong Password or No more SMS or Money
                                    SocketManager.GetInstance.LockAppIfDbIsLock(errorMessage);
                                    return;
                                }
                                else
                                {
                                    Uti.ToLog(TAG, "SendHelpSMS Execution SP Succes errorMessage "+errorMessage);
                                    Uti.ToLog(TAG, "SendHelpSMS Execution SP Succes isDone "+isDone);
                                    PerformSendResponseImmediatly(idJobPhone);
                                    return;
                                }
                            }
                            catch (Exception e)
                            {
                                OnErrorOrExceptionHappen(e, "SendHelpSMS");
                            }
                            finally
                            {
                                CloseAndDispose(connec);
                            }

                        }
                    }
                }

            }
        }
        
        
        public void StartSendSMS(int idJobPhone)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone);
                Uti.NotifyParameter(TAG, "StartSendSMS", msgLog);
                
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "StartSendSMS",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    SqlCommand cmd = GetCommand();
                    SqlConnection connec = GetConnection();

                    cmd.CommandText = Constants.PROCEDURE_NAME_START_SEND_SMS;
                    
                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                    
                    cmd.Parameters.Add(GetOutputMessageCode());
                    cmd.Parameters.Add(GetOutputMessageBody());
                    cmd.Parameters.Add(GetOutputPhoneReceiver());
                    cmd.Parameters.Add(GetOutputIsRetrait());
                    cmd.Parameters.Add(GetOutputRetraitAmount());
                    cmd.Parameters.Add(GetOutputErrorHappen());
                    
                    cmd.Connection = connec;
                    try
                    {
                        connec.Open();
                        cmd.ExecuteNonQuery();
                        
                        string msgCode          = GetResponseString(Constants.BUNDLE_PARAMETER_MESSAGE_CODE,cmd);
                        string msgBody          = GetResponseString(Constants.BUNDLE_PARAMETER_MESSAGE_BODY,cmd);
                        string phoneReceiver    = GetResponseString(Constants.BUNDLE_PARAMETER_PHONE_RECEIVER,cmd);
                        bool isRetrait          = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_RETRAIT,cmd);
                        decimal retraitAmount   = GetResponseBigInt(Constants.BUNDLE_PARAMETER_RETRAIT_AMOUNT,cmd);
                        bool isError            = GetResponseBool(Constants.BUNDLE_PARAMETER_ERROR_HAPPEN, cmd);
                        
                        Uti.NotifyLog(TAG, "StartSendSMS",1,"Request Response SUCCES");

                        if (Uti.IsNullOrEmpty(msgCode))
                        {
                            msgCode = "";
                        }
                        if (Uti.IsNullOrEmpty(msgBody))
                        {
                            msgBody = "";
                        }
                        if (Uti.IsNullOrEmpty(phoneReceiver))
                        {
                            phoneReceiver = "";
                        }
                        if (Uti.IsNull(isRetrait))
                        {
                            isRetrait = false;
                        }
                        if (Uti.IsNull(retraitAmount))
                        {
                            // retraitAmount = 0;
                        }
                        if (Uti.IsNull(isError))
                        {
                            isError = true;
                        }
                        if (isError == true)
                        {
                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                            SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                            Uti.NotifyLog(TAG, "StartSendSMS",1," Response SP is not done Mean Something happen ...JobPhone Added to NotBusyDevice Array to Retry Again.. msgBody: "+msgBody);
                            return;
                        }
                        else
                        {
                            if (Uti.IsNullOrEmpty(msgCode))
                            {
                                // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                                Uti.NotifyLog(TAG, "StartSendSMS",1,"Not error happen but msgCode Is null or Empty so We can't send SMS... Detail: Uti.IsNullOrEmpty(msgCode)");
                                return;
                            }
                            else
                            {
                                if (Uti.IsNullOrEmpty(msgBody))
                                {
                                    // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                    SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                                    Uti.NotifyLog(TAG, "StartSendSMS",1,"Not error happen but msgBody Is null or Empty so We can't send SMS... Detail: Uti.IsNullOrEmpty(msgBody)");
                                    return;
                                }
                                else
                                {
                                    if (Uti.IsNullOrEmpty(phoneReceiver))
                                    {
                                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                        SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                                        Uti.NotifyLog(TAG, "StartSendSMS",1,"Not error happen but phoneReceiver Is null or Empty so We can't send SMS... Detail: Uti.IsNullOrEmpty(phoneReceiver)");
                                        return;
                                    }
                                    else
                                    {
                                        var task = new MobileTask();
                                        if (isRetrait && Uti.IsNullNegativeOrZero(retraitAmount))
                                        {
                                            // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                                            SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                                            Uti.NotifyLog(TAG, "StartSendSMS",1,"Not error happen but Case Retrait but bad amount Null or Negative or ZERO Empty so We can't do Retrait... Detail: Uti.IsNullNegativeOrZero(retraitAmount)");
                                            return;
                                        }
                                        else
                                        {
                                            if (isRetrait)
                                            {
                                                task.PerformMoneyRetrait(idJobPhone,retraitAmount,phoneReceiver);
                                                return;
                                            }
                                            else
                                            {
                                                task.PerformSendSMS(idJobPhone,msgBody,phoneReceiver);
                                            }
                                            
                                        }
                                    }
                                }
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        // Restore Retry next time with Timer 3 Seconds StartSendSMS 
                        SocketManager.GetInstance.NotBusyDeviceAdd(idJobPhone);
                        OnErrorOrExceptionHappen(e, "StartSendSMS");
                    }
                    finally
                    {
                        CloseAndDispose(connec);
                    }
                }
            } 
        }

        public void GetIsFullDebugBackendEnable()
        {
            lock (this)
            {
                const string key = Constants.PREFERENCE_IS_FULL_LOG_ENABLE;
                string msgLog = " key:" + Uti.ToStringNonNull(key);
                
                Uti.NotifyParameter(TAG, "GetIsFullDebugBackendEnable", msgLog);
                
                SqlCommand cmd = GetCommand();
                SqlConnection connec = GetConnection();
                
                cmd.CommandText = Constants.PROCEDURE_NAME_GET_PREFERENCE;
                            
                cmd.Parameters.Add(GetKey(key));
                
                cmd.Parameters.Add(GetOutputValueString());
                cmd.Parameters.Add(GetOutputValueInt());
                cmd.Parameters.Add(GetOutputValueDouble());
                cmd.Parameters.Add(GetOutputValueBinary());
                
                cmd.Connection = connec;
                try
                {
                    connec.Open();
                    cmd.ExecuteNonQuery();
                    
                    // string valueString = GetResponseString(Constants.BUNDLE_PARAMETER_VALUE_STRING,cmd);
                    decimal valueInt = GetResponseBigInt(Constants.BUNDLE_PARAMETER_VALUE_INT, cmd);
                    // double valueDouble = GetResponseFloat(Constants.BUNDLE_PARAMETER_VALUE_DOUBLE, cmd);
                    // string valueBinaryAsString = GetResponseString(Constants.BUNDLE_PARAMETER_VALUE_BINARY,cmd);
                    if (Uti.IsNull(valueInt))
                    {
                        valueInt = 0;
                    }
                    bool isEnable = valueInt == 1;
                    
                    var app = new AppManager();
                    app.UpdateSetting(isEnable);


                }
                catch (Exception e)
                {
                    OnErrorOrExceptionHappen(e, "GetIsFullDebugEnable");
                }
                finally
                {
                    CloseAndDispose(connec);
                }
            }
        }

        public void GetIsFullDebugMobileEnable(int idJobPhone)
        {
            lock (this)
            {
                const string keyMobile = Constants.PREFERENCE_IS_FULL_LOG_MOBILE_ENABLE;
                string msgLog = " keyMobile:" + Uti.ToStringNonNull(keyMobile) + " idJobPhone:" +Uti.ToStringNonNull(idJobPhone);
                
                Uti.NotifyParameter(TAG, "GetIsFullDebugMobileEnable", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "GetIsFullDebugMobileEnable",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    SqlCommand cmd = GetCommand();
                    SqlConnection connec = GetConnection();

                    cmd.CommandText = Constants.PROCEDURE_NAME_GET_PREFERENCE;
                
                    cmd.Parameters.Add(GetKey(keyMobile));
                
                    cmd.Parameters.Add(GetOutputValueString());
                    cmd.Parameters.Add(GetOutputValueInt());
                    cmd.Parameters.Add(GetOutputValueDouble());
                    cmd.Parameters.Add(GetOutputValueBinary());
                
                    cmd.Connection = connec;
                    try
                    {
                        connec.Open();
                        cmd.ExecuteNonQuery();
                    
                        decimal valueInt = GetResponseBigInt(Constants.BUNDLE_PARAMETER_VALUE_INT, cmd);
                        if (Uti.IsNull(valueInt))
                        {
                            valueInt = 0;
                        }
                        bool isEnable = valueInt == 1;

                        using (var task = new MobileTask())
                        {
                            task.SendConfig(isEnable,idJobPhone);
                        }


                    }
                    catch (Exception e)
                    {
                        OnErrorOrExceptionHappen(e, "GetIsFullDebugMobileEnable");
                    }
                    finally
                    {
                        CloseAndDispose(connec);
                    }
                }
            }
        }

        public void GetMobileStep(int idJobPhone)
        {
            lock (this)
            {
                string msgLog = " idJobPhone:" + Uti.ToStringNonNull(idJobPhone);
                
                Uti.NotifyParameter(TAG, "GetMobileStep", msgLog);
                if (Uti.IsNull(idJobPhone))
                {
                    Uti.NotifyLog(TAG, "GetMobileStep",0,"idJobPhone Is Null ...Detail: Uti.IsNull(idJobPhone)");
                    return;
                }
                else
                {
                    Action<string, string, string> playError = (mTag,mFunct, mMsg) =>
                    {
                        Uti.NotifyLog(Uti.ToStringNonNull(mTag), Uti.ToStringNonNull(mFunct),0,Uti.ToStringNonNull(mMsg));
                        return;
                    };
                    
                    SqlCommand cmd = GetCommand();
                    SqlConnection connec = GetConnection();

                    cmd.CommandText = Constants.PROCEDURE_NAME_GET_MOBILE_STEP;
                    
                    cmd.Parameters.Add(GetIdJobPhone(idJobPhone));
                    
                    cmd.Parameters.Add(GetOutputIdOperator());
                    cmd.Parameters.Add(GetOutputOperatorName());
                    cmd.Parameters.Add(GetOutputBuySMSStep());
                    cmd.Parameters.Add(GetOutputCheckSMSStep());
                    cmd.Parameters.Add(GetOutputTransfertAsRetraitStep());
                    cmd.Parameters.Add(GetOutputCheckMoneyLeftStep());
                    cmd.Parameters.Add(GetOutputDepotServerPhone());
                    cmd.Parameters.Add(GetOutputRetraitServerPhone());
                    
                    cmd.Connection = connec;
                    try
                    {
                        connec.Open();
                        cmd.ExecuteNonQuery();

                        using (OperatorInfo oInfo = new OperatorInfo())
                        {
                            oInfo.IdOperator             = GetResponseBigInt(Constants.BUNDLE_PARAMETER_ID_OPERATOR,cmd);
                            oInfo.Name                   = GetResponseString(Constants.BUNDLE_PARAMETER_OPERATOR_NAME,cmd);
                            oInfo.BuySmsStep             = GetResponseString(Constants.BUNDLE_PARAMETER_BUY_SMS_STEP,cmd);
                            oInfo.CheckSmsStep           = GetResponseString(Constants.BUNDLE_PARAMETER_CHECK_SMS_STEP,cmd);
                            oInfo.TransfertAsRetraitStep = GetResponseString(Constants.BUNDLE_PARAMETER_TRANSFERT_AS_RETRAIT_STEP,cmd);
                            oInfo.CheckMoneyLeftStep     = GetResponseString(Constants.BUNDLE_PARAMETER_CHECK_MONEY_LEFT_STEP,cmd);
                            oInfo.DepotServerPhone       = GetResponseString(Constants.BUNDLE_PARAMETER_DEPOT_SERVER_PHONE,cmd);
                            oInfo.RetraitServerPhone     = GetResponseString(Constants.BUNDLE_PARAMETER_RETRAIT_SERVER_PHONE,cmd);

                            if (!oInfo.IsValid())
                            {
                                playError(TAG, "GetMobileStep", "Operator Info is Not Valid...!oInfo.IsValid() Content: "+Uti.ToStringSerialized(oInfo));
                                return;
                            }
                            else
                            {
                                using (var task = new MobileTask())
                                {
                                    MobileQuery m = new MobileQuery();
                                    m.Code = Constants.CODE_IN_OR_OUT_MOBILE_OPERATOR_INFO;
                                    m.TimeOnServer = Uti.GetTimeNow();
                                    m.OperatorInfo = oInfo;
                                    m.IdJobPhone = idJobPhone;
                                    task.SendMessageWithoutAddToBusyArray(m,playError);
                                }
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        OnErrorOrExceptionHappen(e, "GetMobileStep");
                    }
                    finally
                    {
                        CloseAndDispose(connec);
                    }
                }
            }
        }

        public bool NeedSendSMS()
        {
            lock (this)
            {
                if (Constants.ENABLE_FULL_LOG)
                {
                    Uti.NotifyLogCaseSomethingWrong(TAG, "NeedSendSMS",0," fired ");
                }
                SqlCommand cmd = GetCommand();
                SqlConnection connec = GetConnection();

                cmd.CommandText = Constants.PROCEDURE_NAME_NEED_START_SEND_SMS;
                
                cmd.Parameters.Add(GetOutputIsOk());
                cmd.Connection = connec;

                bool isOk = false;
                try
                {
                    connec.Open();
                    cmd.ExecuteNonQuery();
                    
                    isOk = GetResponseBool(Constants.BUNDLE_PARAMETER_IS_OK, cmd);

                    if (Uti.IsNull(isOk))
                    {
                        isOk = false;
                    }
                }
                catch (Exception e)
                {
                    isOk = false;
                    if (Constants.ENABLE_FULL_LOG)
                    {
                        OnErrorOrExceptionHappenCaseSomethingWrong(e, "NeedSendSMS");
                    }
                }
                finally
                {
                    CloseAndDispose(connec);
                }

                return isOk;
            }
        }

        public void PerformSendResponseImmediatly(int idJobPhone)
        {
            SocketManager.GetInstance.PerformStartSendSMS("PerformSendResponseImmediatly", true, idJobPhone);
        }
        private void OnErrorOrExceptionHappen(Exception e,string funcName)
        {
            Uti.NotifyLog(TAG, Uti.ToStringNonNull(funcName),0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+e.Message.ToString()+" \n Source: "+e.Source+" \n StackTrace: "+e.StackTrace);
            Uti.LockAppCauseExceptionHappen();
        }
        private void OnErrorOrExceptionHappenCaseSomethingWrong(Exception e,string funcName)
        {
            Uti.NotifyLogCaseSomethingWrong(TAG, Uti.ToStringNonNull(funcName),0," EXCEPTION OR ERROR HAPPEN When running STORED PROCEDURE QUERY detail:"+e.Message.ToString()+" \n Source: "+e.Source+" \n StackTrace: "+e.StackTrace);
        }

        private void CloseAndDispose(SqlConnection connection)
        {
            if (Uti.IsNull(connection))
            {
                return;
            }
            else
            {
                connection.Close();
                connection.Dispose();
            }
            
        }

        private string GetResponseString(string key, SqlCommand cmd)
        {
            // No need check null is Search
            // return cmd.Parameters[key].Value.ToString(); Exception Case Null
            string res = cmd.Parameters[key].Value == DBNull.Value? null :Convert.ToString(cmd.Parameters[key].Value);
            return res;
        }

        private bool GetResponseBool(string key, SqlCommand cmd)
        {
            // No need check null is Search
            // Default return (bool) cmd.Parameters[key].Value; Exception Case Null
            bool res = cmd.Parameters[key].Value == DBNull.Value? false :Convert.ToBoolean(cmd.Parameters[key].Value);
            return res;
        }
        
        private decimal GetResponseBigInt(string key, SqlCommand cmd)
        {
            // No need check null is Search
            decimal mDecimal = cmd.Parameters[key].Value == DBNull.Value? 0 :Convert.ToDecimal(cmd.Parameters[key].Value);
            return mDecimal;
        }

        private double GetResponseFloat(string key, SqlCommand cmd)
        {
            // No need check null is Search
            double mDouble = cmd.Parameters[key].Value == DBNull.Value? 0 :Convert.ToDouble(cmd.Parameters[key].Value);
            return mDouble;
        }

        private SqlParameter GetIdJobPhone(int idJobPhone)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_ID_JOB_PHONE;
            param.SqlDbType = SqlDbType.BigInt;
            param.Value = idJobPhone;
            return param;
        }

        private SqlParameter GetMoneyTranfered(int moneyTranfered)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_MONEY_TRANSFERED;
            param.SqlDbType = SqlDbType.BigInt;
            param.Value = moneyTranfered;
            return param;
        }
        
        private SqlParameter GetMoneyGiven(int moneyGiven)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_MONEY_GIVEN;
            param.SqlDbType = SqlDbType.BigInt;
            param.Value = moneyGiven;
            return param;
        }

        private SqlParameter GetIdToSendJob(decimal idJobPhone)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_ID_JOB_PHONE;
            param.SqlDbType = SqlDbType.BigInt;
            param.Value = idJobPhone;
            return param;
        }

        private SqlParameter GetMoneyWant(int moneyWant)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_MONEY_WANT;
            param.SqlDbType = SqlDbType.Int;
            param.Value = moneyWant;
            return param;
        }

        private SqlParameter GetPhoneNumber(string phone)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PHONE_NUMBER;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = phone;
            return param;
        }

        private SqlParameter GetKey(string key)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_KEY;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = key;
            return param;
        }

        private SqlParameter GetCodeFromPhone(string code)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CODE_FROM_PHONE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = code;
            return param;
        }

        private SqlParameter GetPhoneCustomer(string phoneCustomer)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PHONE_CUSTOMER;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = phoneCustomer;
            return param;
        }

        private SqlParameter GetPhoneSeller(string phoneSeller)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PHONE_SELLER;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = phoneSeller;
            return param;
        }
        
        private SqlParameter GetPhoneNumberMaster(string phone)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PHONE_MASTER;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = phone;
            return param;
        }

        private SqlParameter GetPhoneNumberSlave(string phone)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PHONE_SLAVE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = phone;
            return param;
        }

        private SqlParameter GetPassword(string password)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PASSWORD;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = password;
            return param;
        }

        private SqlParameter GetPasswordMaster(string password)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PASSWORD_MASTER;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = password;
            return param;
        }

        private SqlParameter GetPasswordSlave(string password)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PASSWORD_SLAVE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = password;
            return param;
        }

        private SqlParameter GetConfirmPassword(string password)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CONFIRM_PASSWORD;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = password;
            return param;
        }

        private SqlParameter GetSoldeSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_SOLDE_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetMergeSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_MERGE_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetConfirmSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CONFIRM_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetBuy100SmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_BUY_100_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetWantSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_WANT_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetDepotSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_DEPOT_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetCreateSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CREATE_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetDeleteSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_DELETE_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetOperatorNumTransaction(string numTransc)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_OPERATOR_NUM_TRANSACTION;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = numTransc;
            return param;
        }

        private SqlParameter GetSenderServerPhone(string serverPhone)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_SENDER_SERVER_PHONE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = serverPhone;
            return param;
        }

        private SqlParameter GetNewPassword(string password)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_NEW_PASSWORD;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = password;
            return param;
        }

        private SqlParameter GetConfirmNewPassword(string confirmNewPassword)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CONFIRM_NEW_PASSWORD;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = confirmNewPassword;
            return param;
        }
        private SqlParameter GetUpdateSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_UPDATE_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }

        private SqlParameter GetHelpSmsMessage(string msg)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_HELP_SMS_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = msg;
            return param;
        }
        
        
        private SqlParameter GetFirstName(string firstName)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_FIRST_NAME;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = firstName;
            return param;
        }

        private SqlParameter GetLastName(string lastName)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_LAST_NAME;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = lastName;
            return param;
        }

        private SqlParameter GetReason(string reason)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_REASON;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = reason;
            return param;
        }

        private SqlParameter GetOperatorName(string operatorName)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_OPERATOR_NAME;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = operatorName;
            return param;
        }

        private SqlParameter GetNumTransacRetrait(string numTransacRetrait)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_NUM_TRANSAC_RETRAIT;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = numTransacRetrait;
            return param;
        }

        private SqlParameter GetSmsRetrait(string smsRetrait)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_SMS_RETRAIT;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = smsRetrait;
            return param;
        }

        private SqlParameter GetNumTransacDepot(string numTransacDepot)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_NUM_TRANSAC_DEPOT;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = numTransacDepot;
            return param;
        }

        private SqlParameter GetSmsDepot(string smsDepot)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_SMS_DEPOT;
            param.SqlDbType = SqlDbType.VarChar;
            param.Value = smsDepot;
            return param;
        }

        private SqlParameter GetCaseOnlyPassword(bool isTrue)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CASE_ONLY_PASSWORD;
            param.SqlDbType = SqlDbType.Bit;
            param.Value = isTrue == true? 1:0;
            return param;
        }

        private SqlParameter GetIsRetraitSms(bool isRetraitSMS)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_IS_RETRAIT_SMS;
            param.SqlDbType = SqlDbType.Bit;
            param.Value = isRetraitSMS == true? 1:0;
            return param;
        }

        private SqlParameter GetIsDepotSms(bool isDepotSMS)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_IS_DEPOT_SMS;
            param.SqlDbType = SqlDbType.Bit;
            param.Value = isDepotSMS == true? 1:0;
            return param;
        }

        private SqlParameter GetIsSimpleSms(bool isSimpleSMS)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_IS_SIMPLE_SMS;
            param.SqlDbType = SqlDbType.Bit;
            param.Value = isSimpleSMS == true? 1:0;
            return param;
        }

        private SqlParameter GetCaseOnlyName(bool isTrue)
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CASE_ONLY_NAME;
            param.SqlDbType = SqlDbType.Bit;
            param.Value = isTrue == true? 1:0;
            return param;
        }
        

        private SqlParameter GetOutputErrorMessage()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_ERROR_MESSAGE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputValueString()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_VALUE_STRING;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputOperatorName()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_OPERATOR_NAME;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputBuySMSStep()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_BUY_SMS_STEP;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputCheckSMSStep()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CHECK_SMS_STEP;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputTransfertAsRetraitStep()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_TRANSFERT_AS_RETRAIT_STEP;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputCheckMoneyLeftStep()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CHECK_MONEY_LEFT_STEP;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputDepotServerPhone()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_DEPOT_SERVER_PHONE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputRetraitServerPhone()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_RETRAIT_SERVER_PHONE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputValueBinary()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_VALUE_BINARY;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputErrorMsg()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_ERROR_MSG;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputMessageCode()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_MESSAGE_CODE;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputMessageBody()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_MESSAGE_BODY;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputPhoneReceiver()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_PHONE_RECEIVER;
            param.SqlDbType = SqlDbType.VarChar;
            param.Size = Constants.VARCHAR_MAX;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputIsDone()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_IS_DONE;
            param.SqlDbType = SqlDbType.Bit;
            param.Direction = ParameterDirection.Output;
            return param;
        }
        
        private SqlParameter GetOutputIsRetrait()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_IS_RETRAIT;
            param.SqlDbType = SqlDbType.Bit;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputErrorHappen()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_ERROR_HAPPEN;
            param.SqlDbType = SqlDbType.Bit;
            param.Direction = ParameterDirection.Output;
            return param;
        }
        
        private SqlParameter GetOutputIsOk()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_IS_OK;
            param.SqlDbType = SqlDbType.Bit;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputRetraitAmount()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_RETRAIT_AMOUNT;
            param.SqlDbType = SqlDbType.BigInt;
            param.Precision = 19;
            param.Scale = 0;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputIdOperator()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_ID_OPERATOR;
            param.SqlDbType = SqlDbType.BigInt;
            param.Precision = 19;
            param.Scale = 0;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputValueInt()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_VALUE_INT;
            param.SqlDbType = SqlDbType.BigInt;
            param.Precision = 19;
            param.Scale = 0;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputCreatedIdPhone()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CREATED_ID_PHONE;
            param.SqlDbType = SqlDbType.BigInt;
            param.Precision = 19;
            param.Scale = 0;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputCreatedIdPerson()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CREATED_ID_PERSON;
            param.SqlDbType = SqlDbType.BigInt;
            param.Precision = 19;
            param.Scale = 0;
            param.Direction = ParameterDirection.Output;
            return param;
        }

        private SqlParameter GetOutputCreatedIdWallet()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_CREATED_ID_WALLET;
            param.SqlDbType = SqlDbType.BigInt;
            param.Precision = 19;
            param.Scale = 0;
            param.Direction = ParameterDirection.Output;
            return param;
        }
        
        private SqlParameter GetOutputValueDouble()
        {
            SqlParameter param = new SqlParameter();
            param.ParameterName = Constants.BUNDLE_PARAMETER_VALUE_DOUBLE;
            param.SqlDbType = SqlDbType.Float;
            param.Direction = ParameterDirection.Output;
            return param;
        }
        
        private SqlCommand GetCommand()
        {
            // Thread Synchronisation
            lock (this)
            {
                SqlCommand cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = Constants.TIME_OUT_QUERY_WITH_SQL_SERVER_INFINI;
                return cmd;
            }
        }

        private SqlConnection GetConnection()
        {
            lock (this)
            {
                String strConnString = ConfigurationManager.ConnectionStrings[Constants.CONNECTION_STRING_DB_CHAPCHAP].ConnectionString;
                SqlConnection con = new SqlConnection(strConnString);
                return con;
            }
           
        }
        
        public void Dispose()
        {
            CloseAndDispose(Connection);
        }

        public void PlayTests()
        {
            // WantSolde(1,"54007358", "pipoupp","zezee");
            // WantMiniReleve(1,"54007358", "pipoupp","lilou");
            // PerformBuySMS(1,"54007358", "pipoupp","lilou sms");
            // WantDoAchat(1, "54007372", "88305433", 300, "lilou");
            // ConfirmAchat(1, "54007358","234149","pipoupp","sdsddsd");
            // WantMergeWallet(1,"54007358", "88305433","pipoupp","88305433","lilou merge");
            // ConfirmMergeWallet(1,"88305433","8423553","pipoupp","88305433","lilou confirm");
            // StartSendSMS(1); To Slow to Fix till 40 SEC with Log Asyn+ Remove all verification or reduce
            // PerformDepot(1, "54007358","liloulana",1000, "blablo","445");
            // PerformRetrait(1,"54007358",300,"pipoupp","message body");
            // AccountCreate(1,"05058980","lilou","lilou","lana");
            // AccountUpdate(1, "54007358", "pipoupp", "sdsdsd","sdsdsd", "lilou","lana","ddfdwf",false,true);
            // AccountDeleteOrLock(1, "54007358","pipoupp","Sms sdsdsdsd","reasonsdsdsd");
            // FinishSendSMS(1, 116,"ORANGE","", "lilou SMS ",false,"","",false,true);
            // Uti.ToLog(TAG, " NeedSendSMSResult isOk:"+NeedSendSMS());
            //SendHelpSMS(1,"54007358","lilou");
        }
    }
}