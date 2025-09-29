﻿using System;
 using System.Data.SqlClient;
 using Chapchap.Interfaces;
using Chapchap.Utils;
 using System.Linq;
using System.Collections.Generic;
 using System.Web;
 using Chapchap.Enumerations;
 using Newtonsoft.Json;

 namespace Chapchap.Presenters
{
    public class DBLogPresenter:IOnManageDB,IDisposable
    {
        private const string TAG = "DBLogPresenter";
        private SqlConnection connection = null;

        protected SqlConnection Connection
        {
            get { return connection; }
            set { connection = value; }
        }

        public void Ini()
        {
           

        }
        
//        [HttpGet]  
//        public IEnumerable<CustomerTB> GetCustomer([FromUri]PagingParameterModel pagingparametermodel)  
//        {  
//     
//            // Return List of Customer  
//            var source = (from customer in _context.CustomerTBs.  
//                    OrderBy(a => a.Country)  
//                select customer).AsQueryable();  
//  
//            // Get's No of Rows Count   
//            int count = source.Count();  
//  
//            // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
//            int CurrentPage = pagingparametermodel.pageNumber;  
//  
//            // Parameter is passed from Query string if it is null then it default Value will be pageSize:20  
//            int PageSize = pagingparametermodel.pageSize;  
//  
//            // Display TotalCount to Records to User  
//            int TotalCount = count;  
//  
//            // Calculating Totalpage by Dividing (No of Records / Pagesize)  
//            int TotalPages = (int)Math.Ceiling(count / (double)PageSize);  
//  
//            // Returns List of Customer after applying Paging   
//            var items = source.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();  
//  
//            // if CurrentPage is greater than 1 means it has previousPage  
//            var previousPage = CurrentPage > 1 ? "Yes" : "No";  
//  
//            // if TotalPages is greater than CurrentPage means it has nextPage  
//            var nextPage = CurrentPage < TotalPages ? "Yes" : "No";  
//  
//            // Object which we are going to send in header   
//            var paginationMetadata = new  
//            {  
//                totalCount = TotalCount,  
//                pageSize = PageSize,  
//                currentPage = CurrentPage,  
//                totalPages = TotalPages,  
//                previousPage,  
//                nextPage  
//            };  
//  
//            // Setting Header  
//            HttpContext.Current.Response.Headers.Add("Paging-Headers", JsonConvert.SerializeObject (paginationMetadata));  
//            // Returing List of Customers Collections  
//            return items;   
//      
//        }  

        public void SaveMobile(string message, int idJobPhone)
        {
            lock (this)
            {
                try
                {
                    string msgLog = " message:" + Uti.ToStringNonNull(message) + " idJobPhone:" + Uti.ToStringNonNull(idJobPhone);
                    Uti.NotifyParameterCaseSomethingWrong(TAG, "SaveMobile", msgLog);
                
                    if (Uti.IsNullOrEmpty(message) || Uti.IsNullNegativeOrZero(idJobPhone))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"SaveMobile",0,"message or idJobPhone is Not okay....Uti.IsNullOrEmpty(message) || Uti.IsNullNegativeOrZero(idJobPhone)" );
                        return;
                    }
                    else
                    {
                        using (LogsEntities context = new LogsEntities())
                        {
                            mobile_log log = new mobile_log();
                            log.id_job_phone = idJobPhone;
                            log.value = message;
                            log.date_created = Uti.GetTimeNow();
                            context.mobile_log.Add(log);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "SaveMobile",TAG);
                }
            }
        }
        
        public void SaveSMSReceived(string content, string mobileUniqueId, string senderPhone, int idJobPhone)
        {
            lock (this)
            {
                try
                {
                    string msgLog = " content:" + Uti.ToStringNonNull(content) + " mobileUniqueId:" + Uti.ToStringNonNull(mobileUniqueId)
                                    + " senderPhone:" + Uti.ToStringNonNull(senderPhone) + " idJobPhone:" + Uti.ToStringNonNull(idJobPhone);
                    Uti.NotifyParameterCaseSomethingWrong(TAG, "SaveSMSReceived", msgLog);

                    if (Uti.IsNullOrEmpty(content) ||Uti.IsNullOrEmpty(mobileUniqueId) ||Uti.IsNullOrEmpty(senderPhone) || Uti.IsNullNegativeOrZero(idJobPhone))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"SaveSMSReceived",0,"content or mobileUniqueId or senderPhone or idJobPhone is Not okay....Uti.IsNullOrEmpty(content) ||Uti.IsNullOrEmpty(mobileUniqueId) ||Uti.IsNullOrEmpty(senderPhone) || Uti.IsNullNegativeOrZero(idJobPhone)" );
                        return;
                    }
                    else
                    {
                        using (LogsEntities context = new LogsEntities())
                        {
                            sms_received sms = new sms_received();
                            //sms.@operator = Constants.LOG_SMS_INDICATIF+mIdJobPhone;
                            sms.content = content;
                            sms.date_created = Uti.GetTimeNow();
                            sms.id_job_phone = idJobPhone;
                            sms.job_phone_unique_id = mobileUniqueId;
                            sms.sender_phone = senderPhone;
                            context.sms_received.Add(sms);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "SaveSMSReceived",TAG);
                }
            }
        }
        
        public void SaveBackEnd(string message)
        {
            lock (this)
            {
                try
                {
                    // Cycle Reference SaveBackEnd => Call NotifyLogParameter=> Call SaveBackEnd .... n Times
                    // string msgLog = " message:" + Uti.ToStringNonNull(message);
                    // Uti.NotifyParameterCaseSomethingWrong(TAG, "SaveBackEnd", msgLog);

                    if (Uti.IsNullOrEmpty(message))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"SaveBackEnd",0,"message is null or empty....Uti.IsNullOrEmpty(message)" );
                        return;
                    }
                    else
                    {
                        using (LogsEntities context = new LogsEntities())
                        {
                            back_end_log log = new back_end_log();
                            log.value = message;
                            log.date_created = Uti.GetTimeNow();
                            context.back_end_log.Add(log);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "SaveBackEnd",TAG);
                }
            }
        }
        
        public void SaveDashboard(string message)
        {
            lock (this)
            {
                try
                {
                    string msgLog = " message:" + Uti.ToStringNonNull(message);
                    Uti.NotifyParameterCaseSomethingWrong(TAG, "SaveDashboard", msgLog);

                    if (Uti.IsNullOrEmpty(message))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"SaveDashboard",0,"message is null or empty....Uti.IsNullOrEmpty(message)" );
                        return;
                    }
                    else
                    {
                        using (LogsEntities context = new LogsEntities())
                        {
                            log_table log = new log_table();
                            log.Id_type_log = (int) LogType.Dashboard;
                            log.value = message;
                            log.date_created = Uti.GetTimeNow();
                            log.is_deleted = false;
                            context.log_table.Add(log);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "SaveDashboard",TAG);
                }
            }
        }
        
        public void SavePcBatteryState(string message)
        {
            lock (this)
            {
                try
                {
                    string msgLog = " message:" + Uti.ToStringNonNull(message);
                    Uti.NotifyParameterCaseSomethingWrong(TAG, "SavePcBatteryState", msgLog);

                    if (Uti.IsNullOrEmpty(message))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"SavePcBatteryState",0,"message is null or empty....Uti.IsNullOrEmpty(message)" );
                        return;
                    }
                    else
                    {
                        using (LogsEntities context = new LogsEntities())
                        {
                            log_table log = new log_table();
                            log.Id_type_log = (int) LogType.PcBattery;
                            log.value = message;
                            log.date_created = Uti.GetTimeNow();
                            log.is_deleted = false;
                            context.log_table.Add(log);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "SavePcBatteryState",TAG);
                }
            }
        }
        
        public void SaveDominoOffState(string message)
        {
            lock (this)
            {
                try
                {
                    string msgLog = " message:" + Uti.ToStringNonNull(message);
                    Uti.NotifyParameterCaseSomethingWrong(TAG, "SaveDominoOffState", msgLog);

                    if (Uti.IsNullOrEmpty(message))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"SaveDominoOffState",0,"message is null or empty....Uti.IsNullOrEmpty(message)" );
                        return;
                    }
                    else
                    {
                        using (LogsEntities context = new LogsEntities())
                        {
                            log_table log = new log_table();
                            log.Id_type_log = (int) LogType.DominoOffState;
                            log.value = message;
                            log.date_created = Uti.GetTimeNow();
                            log.is_deleted = false;
                            context.log_table.Add(log);
                            context.SaveChanges();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "SaveDominoOffState",TAG);
                }
            }
        }
        
        public object LoadMobile(int page)
        {
            lock (this)
            {
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadMobile", msgLog);

                // Use +1 till Empty mean End
                var empty = new List<mobile_log>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<mobile_log> list= empty;
                
                Func<object> playResponse = () =>
                {
                    var paginationMetadata = new  
                    {  
                        totalItems = count,  
                        pageSize = pageSize,  
                        currentPage = currentPage,  
                        totalPages = totalPages,
                        array = list
                    };
                    return paginationMetadata;
                };
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        // Get's No of Rows Count   
                        count = context.mobile_log.Count();

                        if (Uti.IsNullNegativeOrZero(page))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0,"page is null or zero or negative ...Uti.IsNullNegativeOrZero(page))" );
                            return playResponse();
                        }
                        else
                        {
                            if (Uti.IsNullNegativeOrZero(count))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0,"count is null or zero or negative ...Uti.IsNullNegativeOrZero(count))" );
                                return playResponse();
                            }
                            else
                            {
                                if (count == 0)
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0,"No item in DB....count == 0" );
                                    return playResponse();
                                }
                                else
                                {
                                    pageSize = Constants.MAX_ITEM_PER_PAGE;
                                    if (count <= pageSize)
                                    {
                                        Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0," Count Less than page size...count <= pageSize" );
                                        list = context.mobile_log.ToList();
                                        return playResponse();
                                    }
                                    else
                                    {
                                        // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                        totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                        if (Uti.IsNullOrNegative(totalPages))
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0,"total pages is negative or null...Uti.IsNullOrNegative(totalPages)" );
                                            return playResponse();
                                        }
                                        else
                                        {
                                            if (page > totalPages)
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0,"Page is over total...page > totalPages");
                                                return playResponse();
                                            }
                                            else
                                            {
                                                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                                                currentPage = page;
                                            
                                                list = context.mobile_log
                                                    .OrderBy(c => c.date_created)
                                                    .Skip((currentPage - 1) * pageSize)
                                                    .Take(pageSize).ToList(); 
                                                return playResponse();
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadMobile",TAG);
                }

                return playResponse();
            }
        }
       
        public object LoadSMSReceive(int page)
        {
            lock (this)
            {
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadSMSReceive", msgLog);

                var empty = new List<sms_received>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<sms_received> list= empty;
                
                Func<object> playResponse = () =>
                {
                    var paginationMetadata = new  
                    {  
                        totalItems = count,  
                        pageSize = pageSize,  
                        currentPage = currentPage,  
                        totalPages = totalPages,
                        array = list
                    };
                    return paginationMetadata;
                };
                // Use +1 till Empty mean End
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        // Get's No of Rows Count   
                        count = context.sms_received.Count();

                        if (Uti.IsNullNegativeOrZero(page))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"page is null or negative or zero ...Uti.IsNullNegativeOrZero(page)");
                            return playResponse();
                        }
                        else
                        {
                            if (Uti.IsNullNegativeOrZero(count))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"count is null or negative or zero ...Uti.IsNullNegativeOrZero(count)");
                                return playResponse();
                            }
                            else
                            {
                                if (count == 0)
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"No record found on DB ...count == 0");
                                    return playResponse();
                                }
                                else
                                {
                                    pageSize = Constants.MAX_ITEM_PER_PAGE;
                                    if (count <= pageSize)
                                    {
                                        Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"page Size more thant count ....count <= pageSize");
                                        list = context.sms_received.ToList();
                                        return playResponse();
                                    }
                                    else
                                    {
                                        // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                        totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                        if (Uti.IsNullOrNegative(totalPages))
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"total page is null or negative....Uti.IsNullOrNegative(totalPages)");
                                            return playResponse();
                                        }
                                        else
                                        {
                                            if (page > totalPages)
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"page more than total page  ....page > totalPages");
                                                return playResponse();
                                            }
                                            else
                                            {
                                                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                                                currentPage = page;
                                                list = context.sms_received
                                                    .OrderBy(c => c.date_created)
                                                    .Skip((currentPage - 1) * pageSize)
                                                    .Take(pageSize).ToList();
                                                return playResponse();
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadSMSReceive",TAG);
                }

                return playResponse();
            }
        }
        
        public object LoadBackEnd(int page)
        {
            lock (this)
            {
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadBackEnd", msgLog);

                // Use +1 till Empty mean End
                var empty = new List<back_end_log>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<back_end_log> list= empty;
                
                Func<object> playResponse = () =>
                {
                    var paginationMetadata = new  
                    {  
                        totalItems = count,  
                        pageSize = pageSize,  
                        currentPage = currentPage,  
                        totalPages = totalPages,
                        array = list
                    };
                    return paginationMetadata;
                };
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        // Get's No of Rows Count   
                        count = context.back_end_log.Count();

                        if (Uti.IsNullNegativeOrZero(page))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"page is null or zero or empty....Uti.IsNullNegativeOrZero(page)");
                            return playResponse();
                        }
                        else
                        {
                            if (Uti.IsNullNegativeOrZero(count))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"count is null or zero or empty....Uti.IsNullNegativeOrZero(count)");
                                return playResponse();
                            }
                            else
                            {
                                if (count == 0)
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"count zero....count == 0");
                                    return playResponse();
                                }
                                else
                                {
                                    pageSize = Constants.MAX_ITEM_PER_PAGE;
                                    if (count <= pageSize)
                                    {
                                        Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"page size is more than count....count <= pageSize");
                                        list = context.back_end_log.ToList();
                                        return playResponse();
                                    }
                                    else
                                    {
                                        // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                        totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                        if (Uti.IsNullOrNegative(totalPages))
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"total pages is null or negative...Uti.IsNullOrNegative(totalPages)");
                                            return playResponse();
                                        }
                                        else
                                        {
                                            if (page > totalPages)
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"page more than totalPages....page > totalPages");
                                                return playResponse();
                                            }
                                            else
                                            {
                                                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                                                currentPage = page;
                                            
                                                list = context.back_end_log
                                                    .OrderBy(c => c.date_created)
                                                    .Skip((currentPage - 1) * pageSize)
                                                    .Take(pageSize).ToList();
                                                return playResponse();
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadBackEnd",TAG);
                }

                return playResponse();
            }
        }
        
        public object LoadPcBatteryState(int page)
        {
            lock (this)
            { 
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadPcBatteryState", msgLog);

                // Use +1 till Empty mean End
                var empty = new List<log_table>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<log_table> list= empty;
                
                Func<object> playResponse = () =>
                {
                    var paginationMetadata = new  
                    {  
                        totalItems = count,  
                        pageSize = pageSize,  
                        currentPage = currentPage,  
                        totalPages = totalPages,
                        array = list
                    };
                    return paginationMetadata;
                };
                
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        // Get's No of Rows Count   
                        count = context.log_table.Count();

                        if (Uti.IsNullNegativeOrZero(page))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadPcBatteryState",0,"page is null or zero or empty....Uti.IsNullNegativeOrZero(page)");
                            return playResponse();
                        }
                        else
                        {
                            if (Uti.IsNullNegativeOrZero(count))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadPcBatteryState",0,"count is null or zero or empty....Uti.IsNullNegativeOrZero(count)");
                                return playResponse();
                            }
                            else
                            {
                                if (count == 0)
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"LoadPcBatteryState",0,"count zero....count == 0");
                                    return playResponse();
                                }
                                else
                                {
                                    pageSize = Constants.MAX_ITEM_PER_PAGE;
                                    if (count <= pageSize)
                                    {
                                        list = context.log_table
                                            .Where(c => c.Id_type_log == ((int) LogType.PcBattery))
                                            .ToList();
                                        return playResponse();
                                    }
                                    else
                                    {
                                        // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                        totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                        if (Uti.IsNullOrNegative(totalPages))
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadPcBatteryState",0,"total pages is null or negative....Uti.IsNullOrNegative(totalPages)");
                                            return playResponse();
                                        }
                                        else
                                        {
                                            if (page > totalPages)
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadPcBatteryState",0,"page more than total pages...page > totalPages");
                                                return playResponse();
                                            }
                                            else
                                            {
                                                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                                                currentPage = page;
                                            
                                                list = context.log_table
                                                    .OrderBy(c => c.Id_type_log)
                                                    .Where(c => c.Id_type_log == ((int) LogType.PcBattery))
                                                    .Skip((currentPage - 1) * pageSize)
                                                    .Take(pageSize).ToList();
                                                return playResponse();
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadPcBatteryState",TAG);
                }

                return playResponse(); 
            }
        }
        
        public object LoadDashboard(int page)
        {
            lock (this)
            {
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadDashboard", msgLog);

                // Use +1 till Empty mean End
                var empty = new List<log_table>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<log_table> list= empty;
                
                Func<object> playResponse = () =>
                {
                    var paginationMetadata = new  
                    {  
                        totalItems = count,  
                        pageSize = pageSize,  
                        currentPage = currentPage,  
                        totalPages = totalPages,
                        array = list
                    };
                    return paginationMetadata;
                };
                try
                {
                    LogsEntities context = new LogsEntities();
                    // Get's No of Rows Count   
                    count = context.log_table.Count();

                    if (Uti.IsNullNegativeOrZero(page))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDashboard",0,"page is null or zero or empty....Uti.IsNullNegativeOrZero(page)");
                        return playResponse();
                    }
                    else
                    {
                        if (Uti.IsNullNegativeOrZero(count))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDashboard",0,"count is null or zero or empty....Uti.IsNullNegativeOrZero(count)");
                            return playResponse();
                        }
                        else
                        {
                            if (count == 0)
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDashboard",0,"count zero....count == 0");
                                return playResponse();
                            }
                            else
                            {
                                pageSize = Constants.MAX_ITEM_PER_PAGE;
                                if (count <= pageSize)
                                {
                                    Uti.ToLog(TAG, "PlayTests MAX_ITEM_PER_PAGE BELOW OR EQUAL ");
                                    list = context.log_table
                                        .Where(c => c.Id_type_log == ((int) LogType.Dashboard))
                                        .ToList();
                                    return playResponse();
                                }
                                else
                                {
                                    // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                    totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                    if (Uti.IsNullOrNegative(totalPages))
                                    {
                                        Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDashboard",0,"total pages is null or negative .....Uti.IsNullOrNegative(totalPages)");
                                        return playResponse();
                                    }
                                    else
                                    {
                                        if (page > totalPages)
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDashboard",0,"page more than total page ....page > totalPages");
                                            return playResponse();
                                        }
                                        else
                                        {
                                            Uti.ToLog(TAG, "PlayTests MAX_ITEM_PER_PAGE ABOVE ");
                                            // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                                            currentPage = page;
                                            
                                            list =  context.log_table
                                                .OrderBy(c => c.Id_type_log)
                                                .Where(c => c.Id_type_log == ((int) LogType.Dashboard))
                                                .Skip((currentPage - 1) * pageSize)
                                                .Take(pageSize).ToList(); 
                                            return playResponse();
                                        }
                                    }
                                }
                            }
                        }
                    } 
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadDashboard",TAG);
                }

                return playResponse();
            }
        }
        
        public object LoadDominoOffState(int page)
        {
            lock (this)
            {
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadDominoOffState", msgLog);

                // Use +1 till Empty mean End
                var empty = new List<log_table>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<log_table> list= empty;
                
                Func<object> playResponse = () =>
                {
                    var paginationMetadata = new  
                    {  
                        totalItems = count,  
                        pageSize = pageSize,  
                        currentPage = currentPage,  
                        totalPages = totalPages,
                        array = list
                    };
                    return paginationMetadata;
                };
                
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        // Get's No of Rows Count   
                        count = context.log_table.Count();

                        if (Uti.IsNullNegativeOrZero(page))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDominoOffState",0,"page is null or zero or empty....Uti.IsNullNegativeOrZero(page)");
                            return playResponse();
                        }
                        else
                        {
                            if (Uti.IsNullNegativeOrZero(count))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDominoOffState",0,"count is null or zero or empty....Uti.IsNullNegativeOrZero(count)");
                                return playResponse();
                            }
                            else
                            {
                                if (count == 0)
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDominoOffState",0,"count zero....count == 0");
                                    return playResponse();
                                }
                                else
                                {
                                    pageSize = Constants.MAX_ITEM_PER_PAGE;
                                    if (count <= pageSize)
                                    {
                                        list = context.log_table
                                            .Where(c => c.Id_type_log == ((int) LogType.DominoOffState))
                                            .ToList();
                                        return playResponse();
                                    }
                                    else
                                    {
                                        // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                        totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                        if (Uti.IsNullOrNegative(totalPages))
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDominoOffState",0,"totalPages is null or negative....Uti.IsNullOrNegative(totalPages)");
                                            return playResponse();
                                        }
                                        else
                                        {
                                            if (page > totalPages)
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDominoOffState",0,"pages more than total pages.....page > totalPages");
                                                return playResponse();
                                            }
                                            else
                                            {
                                                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                                                currentPage = page;
                                            
                                                list = context.log_table
                                                    .OrderBy(c => c.Id_type_log)
                                                    .Where(c => c.Id_type_log == ((int) LogType.DominoOffState))
                                                    .Skip((currentPage - 1) * pageSize)
                                                    .Take(pageSize).ToList(); 
                                                return playResponse();
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadDominoOffState",TAG);
                }
                return playResponse();
            }
        }
        
        public List<mobile_log> LoadMobile(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadMobile", msgLog);

                // Use 25 items Once
                var empty = new List<mobile_log>();
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadMobile",0,"dateStart or dateEnd Is Null or Empty...Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.mobile_log // Or wherever you're getting data from
                                .Where(c => c.date_created >= dateStart && c.date_created <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadMobile",TAG);
                }

                return empty;
            }
        }

        public List<sms_received> LoadSMSReceive(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadSMSReceive", msgLog);

                // Use 25 items Once
                var empty = new List<sms_received>();
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadSMSReceive",0,"dateStart or dateEnd is Null or Negative or Zero....Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.sms_received // Or wherever you're getting data from
                                .Where(c => c.date_created >= dateStart && c.date_created <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadSMSReceive",TAG);
                }

                return empty;
            }
        }

        public List<back_end_log> LoadBackEnd(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadBackEnd", msgLog);

                // Use 25 items Once
                var empty = new List<back_end_log>();
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadBackEnd",0,"dateStart or dateEnd is Null or Negative or Zero....Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.back_end_log // Or wherever you're getting data from
                                .Where(c => c.date_created >= dateStart && c.date_created <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadBackEnd",TAG);
                }

                return empty;
            }
        }

        public List<log_table> LoadDashboard(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadDashboard", msgLog);

                // Use 25 items Once
                var empty = new List<log_table>();
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDashboard",0,"dateStart or dateEnd is Null or Negative or Zero....Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.log_table // Or wherever you're getting data from
                                .Where(c => c.Id_type_log == ((int) LogType.Dashboard) 
                                            && c.date_created >= dateStart 
                                            && c.date_created <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadDashboard",TAG);
                }

                return empty;
            }
        }
        
        public List<log_table> LoadPcBatteryState(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadPcBatteryState", msgLog);

                // Use 25 items Once
                var empty = new List<log_table>();
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadPcBatteryState",0,"dateStart or dateEnd is Null or Negative or Zero....Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.log_table // Or wherever you're getting data from
                                .Where(c => c.Id_type_log == ((int) LogType.PcBattery) 
                                            && c.date_created >= dateStart 
                                            && c.date_created <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadPcBatteryState",TAG);
                }

                return empty;
            }
        }

        public List<log_table> LoadDominoOffState(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadDominoOffState", msgLog);

                // Use 25 items Once
                var empty = new List<log_table>();
                try
                {
                    using (LogsEntities context = new LogsEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadDominoOffState",0,"dateStart or dateEnd is Null or Negative or Zero....Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.log_table // Or wherever you're getting data from
                                .Where(c => c.Id_type_log == ((int) LogType.DominoOffState) 
                                            && c.date_created >= dateStart 
                                            && c.date_created <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }

                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadDominoOffState",TAG);
                }

                return empty;
            }

        }

        public void PlayTests()
        {
//            for (int i = 0; i < 20; i++)
//            {
//                SaveMobile("message "+i, i);
//                SaveBackEnd("message "+i);
//                SaveDashboard("message "+i);
//                SavePcBatteryState("message "+i);
//                SaveDominoOffState("message "+i);
//            }
//            string strpage = JsonConvert.SerializeObject(LoadMobile(1));
//            Uti.ToLog(TAG, "PlayTests LoadMobile page : "+strpage);
//            
//            string str = JsonConvert.SerializeObject(LoadBackEnd(1,1615272535517));
//            Uti.ToLog(TAG, "PlayTests LoadMobile Date : "+str);
//            
//            string strpage = JsonConvert.SerializeObject(LoadBackEnd(1));
//            Uti.ToLog(TAG, "PlayTests LoadBackEnd page : "+strpage);
//            
//            string str = JsonConvert.SerializeObject(LoadBackEnd(1,1615272535517));
//            Uti.ToLog(TAG, "PlayTests LoadBackEnd Date : "+str);
//           
//            string strpage = JsonConvert.SerializeObject(LoadDashboard(1));
//            Uti.ToLog(TAG, "PlayTests LoadDashboard page : "+strpage);
//            
//            string str = JsonConvert.SerializeObject(LoadDashboard(1,1615477678760));
//            Uti.ToLog(TAG, "PlayTests LoadDashboard Date : "+str);
            
//            string strpage = JsonConvert.SerializeObject(LoadPcBatteryState(1));
//            Uti.ToLog(TAG, "PlayTests LoadPcBatteryState page : "+strpage);
//            
//            string str = JsonConvert.SerializeObject(LoadPcBatteryState(1,1615477678760));
//            Uti.ToLog(TAG, "PlayTests LoadPcBatteryState Date : "+str);
//            
//            string strpage = JsonConvert.SerializeObject(LoadDominoOffState(1));
//            Uti.ToLog(TAG, "PlayTests LoadDominoOffState page : "+strpage);
//            
//            string str = JsonConvert.SerializeObject(LoadDominoOffState(1,1615477678760));
//            Uti.ToLog(TAG, "PlayTests LoadDominoOffState Date : "+str);

//            string str = JsonConvert.SerializeObject(LoadSMSReceive(1));
//            Uti.ToLog(TAG, "PlayTests LoadSMSReceive : "+str);
            
//            string str = JsonConvert.SerializeObject(LoadSMSReceive(1,1625477678760));
//            Uti.ToLog(TAG, "PlayTests LoadSMSReceive : "+str);
        }

        public void Dispose()
        {
            connection = null;
        }
    }
}