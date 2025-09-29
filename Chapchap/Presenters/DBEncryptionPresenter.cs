using System;
using System.Collections.Generic;
using System.Linq;
using Chapchap.Interfaces;
using Chapchap.Utils;
using Newtonsoft.Json;

namespace Chapchap.Presenters
{
    public class DBEncryptionPresenter:IOnManageDB,IDisposable
    {
        private const string TAG = "DBEncryptionPresenter";
        public void Ini()
        {
            
        }

        public List<coding> GetAllCodings()
        {
            lock (this)
            {
                // Use +1 till Empty mean End
                var empty = new List<coding>();
                using (EncryptionEntities context = new EncryptionEntities())
                {
                    // Get's No of Rows Count   
                    int count = context.codings.Count();
                    if (Uti.IsNullNegativeOrZero(count))
                    {
                        Uti.NotifyLogCaseSomethingWrong(TAG,"GetAllCodings",0,"Count Is Null negative or Empty...Uti.IsNullNegativeOrZero(count)" );
                        return empty;
                    }
                    else
                    {
                        return context.codings.ToList();
                    }
                } 
            }
        }

        public void SaveForbiddenCharactere(string item, string fullMsg)
        {
            lock (this)
            {
                string msgLog = " item:" + Uti.ToStringNonNull(item) + " fullMsg:"+Uti.ToStringNonNull(fullMsg);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "SaveForbiddenCharactere", msgLog);

                // Allow Empty cause RC is Empty
                if (Uti.IsNull(item) || Uti.IsNull(fullMsg))
                {
                    Uti.NotifyLogCaseSomethingWrong(TAG,"SaveForbiddenCharactere",0,"Item or Full msg is Null or Negative or Empty.....Uti.IsNull(item) || Uti.IsNull(fullMsg)" );
                    return;
                }
                else
                {
                    using (EncryptionEntities context = new EncryptionEntities())
                    {
                        // Add If Not Exits
                        var found = context.forbiddens.FirstOrDefault(c => c.value == item);
                        if (!Uti.IsNull(found))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"SaveForbiddenCharactere",0,"Already Exist...!Uti.IsNull(found)" );
                            // Already Exist
                            return;
                        }
                        else
                        {
                            forbidden f  = new forbidden();
                            f.value = item;
                            f.full_message = fullMsg;
                            f.date_added = Uti.GetTimeNow();
                            context.forbiddens.Add(f);
                            context.SaveChanges();   
                        }
                    }
                }
            }
        }

        public object LoadForbidden(int page)
        {
            lock (this)
            {
                var empty = new List<forbidden>();
                long count = 0;
                int pageSize = 0;
                int totalPages = 1;
                int currentPage = page;
                List<forbidden> list= empty;
                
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
                string msgLog = " page:" + Uti.ToStringNonNull(page);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadForbidden", msgLog);

                // Use +1 till Empty mean End
                try
                {
                    using (EncryptionEntities context = new EncryptionEntities())
                    {
                        // Get's No of Rows Count   
                        count = context.forbiddens.Count();

                        if (Uti.IsNullNegativeOrZero(page))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadForbidden",0,"Page Is Null or Negative or Zero...Uti.IsNullNegativeOrZero(page)" );
                            return playResponse();
                        }
                        else
                        {
                            if (Uti.IsNullNegativeOrZero(count))
                            {
                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadForbidden",0,"Count Is Null or Negative or Zero...Uti.IsNullNegativeOrZero(count)" );
                                return playResponse();
                            }
                            else
                            {
                                if (count == 0)
                                {
                                    Uti.NotifyLogCaseSomethingWrong(TAG,"LoadForbidden",0,"Count Is Zero...count == 0" );
                                    return playResponse();
                                }
                                else
                                {
                                    pageSize = Constants.MAX_ITEM_PER_PAGE;
                                    if (count <= pageSize)
                                    {
                                        list = context.forbiddens.ToList();
                                        return playResponse();
                                    }
                                    else
                                    {
                                        // Calculating Totalpage by Dividing (No of Records / Pagesize)  
                                        totalPages = (int)Math.Ceiling(count / (double)pageSize);
                                        if (Uti.IsNullOrNegative(totalPages))
                                        {
                                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadForbidden",0,"Total Pages is Null or Negative ....Uti.IsNullOrNegative(totalPages)" );
                                            return playResponse();
                                        }
                                        else
                                        {
                                            if (page > totalPages)
                                            {
                                                Uti.NotifyLogCaseSomethingWrong(TAG,"LoadForbidden",0,"Case page > totalPages" );
                                                return playResponse();
                                            }
                                            else
                                            {
                                                // Parameter is passed from Query string if it is null then it default Value will be pageNumber:1 
                                                list = context.forbiddens
                                                    .OrderBy(c => c.date_added)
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
                    Uti.OnErrorOrExceptionHappen(e, "LoadForbidden(int page)",TAG);
                }
                return playResponse();
            }
        }
        
        public List<forbidden> LoadForbidden(decimal dateStart, decimal dateEnd)
        {
            lock (this)
            {
                string msgLog = " dateStart:" + Uti.ToStringNonNull(dateStart) + " dateEnd:" + Uti.ToStringNonNull(dateEnd);
                Uti.NotifyParameterCaseSomethingWrong(TAG, "LoadForbidden", msgLog);

                // Use +1 till Empty mean End
                var empty = new List<forbidden>();
                try
                {
                    using (EncryptionEntities context = new EncryptionEntities())
                    {
                        if (Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd))
                        {
                            Uti.NotifyLogCaseSomethingWrong(TAG,"LoadForbidden",0,"dateStart or dateEnd is Null or Negative or Zero....Uti.IsNullNegativeOrZero(dateStart) || Uti.IsNullNegativeOrZero(dateEnd)");
                            return empty;
                        }
                        else
                        {
                            // Limit to not have OutOfMemory 7 000 000 Items in Ram
                            return context.forbiddens // Or wherever you're getting data from
                                .Where(c => c.date_added >= dateStart 
                                            && c.date_added <= dateEnd)
                                .Take(Constants.MAX_ITEM_PER_PAGE)
                                .ToList();
                        }
                    }
                }
                catch (Exception e)
                {
                    Uti.OnErrorOrExceptionHappen(e, "LoadForbidden(decimal dateStart, decimal dateEnd)",TAG);
                }
                return empty;
            }
        }

        public void PlayTests()
        {
//            for (int i = 0; i < 20; i++)
//            {
//                SaveForbiddenCharactere("n "+i, "n "+i);
//            }
//            string str = JsonConvert.SerializeObject(GetAllCodings()); 
//            Uti.ToLog(TAG, "PlayTests GetAllCodings Date : "+str);
//            string str = JsonConvert.SerializeObject(LoadForbidden(10)); 
//            Uti.ToLog(TAG, "PlayTests LoadForbidden : "+str);

        }

        public void Dispose()
        {
            
        }
    }
}