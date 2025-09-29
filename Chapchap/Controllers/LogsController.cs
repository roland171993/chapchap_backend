using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;  
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Chapchap.Presenters;
using Chapchap.Utils;
using Newtonsoft.Json;

namespace Chapchap.Controllers
{
    public class LogsController : RestManager
    {
        private const string TAG = "LogsController";
        // Example: api/Logs/GetLogMobile/2
        
        [HttpGet]  
        [Route(Constants.ROUTE_LOG_GET_MOBILE_PAGGING)]
        public async Task<HttpResponseMessage> GetLogMobile(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetLogMobile", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadMobile(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_BACK_END_PAGGING)]
        public async Task<HttpResponseMessage> GetLogBackEnd(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetLogBackEnd", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadBackEnd(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;

                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_DASHBOARD_PAGGING)]
        public async Task<HttpResponseMessage> GetLogDashboard(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetLogDashboard", msgLog);
            
            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadDashboard(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_PC_BATTERY_STATE_PAGGING)]
        public async Task<HttpResponseMessage> GetPCBatteryState(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetPCBatteryState", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadPcBatteryState(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_DOMINO_STATE_PAGGING)]
        public async Task<HttpResponseMessage> GetDominoOffState(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetDominoOffState", msgLog);
            
            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadDominoOffState(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_SMS_RECEIVE_PAGGING)]
        public async Task<HttpResponseMessage> GetSMSReceived(int id)
        {
            string msgLog = " id:" + Uti.ToStringNonNull(id);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetSMSReceived", msgLog);
            
            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadSMSReceive(id);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }
        
        
        // Example: api/Logs/GetLogMobile/1/1619203380098
        [HttpGet]  
        [Route(Constants.ROUTE_LOG_GET_MOBILE_DATE)]
        public async Task<HttpResponseMessage> GetLogMobile(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetLogMobile", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadMobile(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_BACK_END_DATE)]
        public async Task<HttpResponseMessage> GetLogBackEnd(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetLogBackEnd", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadBackEnd(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_DASHBOARD_DATE)]
        public async Task<HttpResponseMessage> GetLogDashboard(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetLogDashboard", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadDashboard(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_PC_BATTERY_STATE_DATE)]
        public async Task<HttpResponseMessage> GetPCBatteryState(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetPCBatteryState", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadPcBatteryState(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_DOMINO_STATE_DATE)]
        public async Task<HttpResponseMessage> GetDominoOffState(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetDominoOffState", msgLog);
            
            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadDominoOffState(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }

        [HttpGet]
        [Route(Constants.ROUTE_LOG_GET_SMS_RECEIVE_DATE)]
        public async Task<HttpResponseMessage> GetSMSReceived(decimal dateStart, decimal dateEnd)
        {
            string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
            Uti.NotifyParameterCaseSomethingWrong(TAG, "GetSMSReceived", msgLog);

            return await ResponseFromOneFreeCPU(() =>
            {
                using (var db = new DBLogPresenter())
                {
                    var list = db.LoadSMSReceive(dateStart,dateEnd);
                    if (list != null)
                    {
                        return list;
                    }
                    return null;
                }
            });
        }
        
        // Template
        [HttpGet] 
        [Route(Constants.ROUTE_LOG_GET_CUSTOMER)]
        public IEnumerable<mobile_log> GetCustomer(int pageNumber )  
        {
            using (LogsEntities _context = new LogsEntities())
            {
                // Get's No of Rows Count
                // Return List of Customer  
                var source = (from customer in _context.mobile_log.  
                        OrderBy(a => a.id_mobile_log)  
                    select customer).AsQueryable();  
  
                // Get's No of Rows Count   
                int count = source.Count();  
  
                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1  
                int CurrentPage = pageNumber;  
  
                // Parameter is passed from Query string if it is null then it default Value will be pageSize:20  
                int PageSize = 25;  
  
                // Display TotalCount to Records to User  
                int TotalCount = count;  
  
                // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                int TotalPages = (int)Math.Ceiling(count / (double)PageSize);  
  
                // Returns List of Customer after applying Paging   
                var items = source.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();  
  
                // if CurrentPage is greater than 1 means it has previousPage  
                var previousPage = CurrentPage > 1 ? "Yes" : "No";  
  
                // if TotalPages is greater than CurrentPage means it has nextPage  
                var nextPage = CurrentPage < TotalPages ? "Yes" : "No";  
  
                // Object which we are going to send in header   
                var paginationMetadata = new  
                {  
                    totalCount = TotalCount,  
                    pageSize = PageSize,  
                    currentPage = CurrentPage,  
                    totalPages = TotalPages,  
                    previousPage,  
                    nextPage  
                };  
  
                // Setting Header  
                HttpContext.Current.Response.Headers.Add("Paging-Headers", JsonConvert.SerializeObject (paginationMetadata));  
                // Returing List of Customers Collections  
                return items;   

                
            }
        }
    }
}
