using System;
using System.Threading.Tasks;

namespace Chapchap.Utils
{
    public static class Async
    {
        private const string TAG = "Async";
        private static Object myObject = new Object();

        public static void Execute(Action action)
        {
            lock (myObject)
            {
                if (Uti.IsNull(action))
                {
                    Uti.NotifyLog(TAG, "Execute",0,"Cannot perform Asyn Task cause Action is Null ....Uti.IsNull(action)");
                    return;
                }
                else
                {
                    Task.Run(action);
                }
                
            }
        }
            
    }
}