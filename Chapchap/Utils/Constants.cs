﻿namespace Chapchap.Utils
{
    public static class  Constants
    {
        public const string LOG_SMS_INDICATIF                = "Use Id Job phone to find Him idJobPhone:";
        public const string CONNECTION_STRING_DB_CHAPCHAP    = "connectStringChapchap";
        public const string REQUIRED_PARAMETER_DECRYPT       = "DecryptBody second parameter to run function";
        public const string REQUIRED_PARAMETER_ENCRYPT       = "Encrypt second parameter to run function";
        public const string REQUIRED_PARAMETER_ENCRYPT_REST  = "Encrypt second parameter to run function REST It not SMS";
        public const string REQUIRED_PARAMS_LOCK_OR_DELETE   = "Person Send Him Self parameter to run function";
        public const string REQUIRED_PARAMS_LOCK_OR_DELETE_2 = "Lock or Delete using another Phone parameter to run function";
        public const string REQUIRED_PARAMS_FINISH_SEND_SMS  = "Use idJobPhone To find: ";
        
        // Resulte
        public const string RESULT_IS_NULL                   = "is null";
        // Paggination
        public const int MAX_ITEM_PER_PAGE                   = 25;
        public const int DEFAULT_PAGE_INDEX                  = 1;

        public static bool ENABLE_FULL_LOG                   = false;
        
        // Encryption
        public const int CHAR_CODE_EQUIVALENT_LENGTH         = 7;
        public const int IVOIRY_COAST_PHONE_LENGTH_3         = 3; // For Server MTN
        public const int IVOIRY_COAST_PHONE_LENGTH_4         = 4; // For Server ORANGE
        public const int IVOIRY_COAST_PHONE_LENGTH_NORMAL_10 = 10; // Old Not Supported any more
        public const string KEY_CODING_MESSAGE_CONTAIN_INJECTION        = "isInjection.";
        public const string ENCRYPTION_TO_DISABLE_INJECTTION_FAILED     =  "string encrypted = MobileTask.EncodeMessageContainSQLInjectionToDisable(content); Failed It Contain SQL inject that Encryption Not possible";
        public const string ENCRYPTION_LEFT_MESSAGE                     = "InjectionSQL Message Detected:";

        // Preference
        public const string PREFERENCE_IS_FULL_LOG_ENABLE               = "isLogLoopGetSMSToSendSizeBackEndEnable";
        public const string PREFERENCE_IS_FULL_LOG_MOBILE_ENABLE        = "isLogLoopGetSMSToSendSizeMobileEnable";
        
        // Settings
        public const string APP_LOCK_LOWER_CASE_START                   = "app";
        public const string APP_LOCK_LOWER_CASE_MIDDLE                  = "is";
        public const string APP_LOCK_LOWER_CASE_END                     = "lock";
        // Query variable
        public const int VARCHAR_MAX                                    = -1;
        // BUNDLE PARAMETER
        public const string BUNDLE_PARAMETER_ID_JOB_PHONE               = "@IdJobPhone";
        public const string BUNDLE_PARAMETER_PHONE_NUMBER               = "@PhoneNumber";
        public const string BUNDLE_PARAMETER_PHONE_CUSTOMER             = "@PhoneCustomer";
        public const string BUNDLE_PARAMETER_PHONE_SELLER               = "@PhoneSeller";
        public const string BUNDLE_PARAMETER_PHONE_MASTER               = "@PhoneNumberMaster";
        public const string BUNDLE_PARAMETER_PHONE_SLAVE                = "@PhoneNumberSlave";
        public const string BUNDLE_PARAMETER_MONEY_TRANSFERED           = "@MoneyTranfered";
        public const string BUNDLE_PARAMETER_WANT_SMS_MESSAGE           = "@WantSmsMessage";
        public const string BUNDLE_PARAMETER_PASSWORD                   = "@Password";
        public const string BUNDLE_PARAMETER_PASSWORD_MASTER            = "@PasswordMaster";
        public const string BUNDLE_PARAMETER_PASSWORD_SLAVE             = "@PasswordSlave";
        public const string BUNDLE_PARAMETER_SOLDE_SMS_MESSAGE          = "@SoldeSmsMessage";
        public const string BUNDLE_PARAMETER_MERGE_SMS_MESSAGE          = "@MergeSmsMessage";
        public const string BUNDLE_PARAMETER_BUY_100_SMS_MESSAGE        = "@Buy100SmsMessage";
        public const string BUNDLE_PARAMETER_CONFIRM_PASSWORD           = "@ConfirmPassword";
        public const string BUNDLE_PARAMETER_CODE_FROM_PHONE            = "@CodeFromPhone";
        public const string BUNDLE_PARAMETER_CONFIRM_SMS_MESSAGE        = "@ConfirmSmsMessage";
        public const string BUNDLE_PARAMETER_CREATE_SMS_MESSAGE         = "@CreateSmsMessage";
        public const string BUNDLE_PARAMETER_CREATED_ID_PHONE           = "@CreatedIdPhone";
        public const string BUNDLE_PARAMETER_CREATED_ID_PERSON          = "@CreatedIdPerson";
        public const string BUNDLE_PARAMETER_CREATED_ID_WALLET          = "@CreatedIdWallet";
        public const string BUNDLE_PARAMETER_DELETE_SMS_MESSAGE         = "@DeleteSmsMessage";
        public const string BUNDLE_PARAMETER_REASON                     = "@Reason";
        public const string BUNDLE_PARAMETER_ERROR_MESSAGE              = "@ErrorMessage";
        public const string BUNDLE_PARAMETER_IS_DONE                    = "@IsDone";
        public const string BUNDLE_PARAMETER_ERROR_MSG                  = "@ErrorMsg";
        public const string BUNDLE_PARAMETER_MESSAGE_CODE               = "@MessageCode";
        public const string BUNDLE_PARAMETER_MESSAGE_BODY               = "@MessageBody";
        public const string BUNDLE_PARAMETER_PHONE_RECEIVER             = "@PhoneReceiver";
        public const string BUNDLE_PARAMETER_IS_RETRAIT                 = "@IsRetrait";
        public const string BUNDLE_PARAMETER_RETRAIT_AMOUNT             = "@RetraitAmount";
        public const string BUNDLE_PARAMETER_ERROR_HAPPEN               = "@ErrorHappen";
        public const string BUNDLE_PARAMETER_DEPOT_SMS_MESSAGE          = "@DepotSmsMessage";
        public const string BUNDLE_PARAMETER_MONEY_GIVEN                = "@MoneyGiven";
        public const string BUNDLE_PARAMETER_OPERATOR_NUM_TRANSACTION   = "@OperatorNumTransaction";
        public const string BUNDLE_PARAMETER_SENDER_SERVER_PHONE        = "@SenderServerPhone";
        public const string BUNDLE_PARAMETER_MONEY_WANT                 = "@MoneyWant";
        public const string BUNDLE_PARAMETER_SMS_MESSAGE                = "@SmsMessage";
        public const string BUNDLE_PARAMETER_FIRST_NAME                 = "@FirstName";
        public const string BUNDLE_PARAMETER_NEW_PASSWORD               = "@NewPassword";
        public const string BUNDLE_PARAMETER_CONFIRM_NEW_PASSWORD       = "@ConfirmNewPassword";
        public const string BUNDLE_PARAMETER_LAST_NAME                  = "@LastName";
        public const string BUNDLE_PARAMETER_UPDATE_SMS_MESSAGE         = "@UpdateSmsMessage";
        public const string BUNDLE_PARAMETER_CASE_ONLY_PASSWORD         = "@CaseOnlyPassword";
        public const string BUNDLE_PARAMETER_CASE_ONLY_NAME             = "@CaseOnlyName";
        public const string BUNDLE_PARAMETER_ID_TO_SEND_JOB             = "@IdToSendJob";
        public const string BUNDLE_PARAMETER_OPERATOR_NAME              = "@OperatorName";
        public const string BUNDLE_PARAMETER_NUM_TRANSAC_RETRAIT        = "@NumTransacRetrait";
        public const string BUNDLE_PARAMETER_SMS_RETRAIT                = "@SmsRetrait";
        public const string BUNDLE_PARAMETER_IS_RETRAIT_SMS             = "@IsRetraitSms";
        public const string BUNDLE_PARAMETER_NUM_TRANSAC_DEPOT          = "@NumTransacDepot";
        public const string BUNDLE_PARAMETER_SMS_DEPOT                  = "@SmsDepot";
        public const string BUNDLE_PARAMETER_IS_DEPOT_SMS               = "@IsDepotSms";
        public const string BUNDLE_PARAMETER_IS_SIMPLE_SMS              = "@IsSimpleSms";
        public const string BUNDLE_PARAMETER_IS_OK                      = "@IsOK";
        public const string BUNDLE_PARAMETER_HELP_SMS_MESSAGE           = "@HelpSmsMessage";
        public const string BUNDLE_PARAMETER_KEY                        = "@Key";
        public const string BUNDLE_PARAMETER_VALUE_STRING               = "@ValueString";
        public const string BUNDLE_PARAMETER_VALUE_INT                  = "@ValueInt";
        public const string BUNDLE_PARAMETER_VALUE_DOUBLE               = "@ValueDouble";
        public const string BUNDLE_PARAMETER_VALUE_BINARY               = "@ValueBinary";
        public const string BUNDLE_PARAMETER_ID_OPERATOR                = "@IDOperator";
        public const string BUNDLE_PARAMETER_BUY_SMS_STEP               = "@BuySMSStep";
        public const string BUNDLE_PARAMETER_CHECK_SMS_STEP             = "@CheckSMSStep";
        public const string BUNDLE_PARAMETER_TRANSFERT_AS_RETRAIT_STEP  = "@TransfertAsRetraitStep";
        public const string BUNDLE_PARAMETER_CHECK_MONEY_LEFT_STEP      = "@CheckMoneyLeftStep";
        public const string BUNDLE_PARAMETER_DEPOT_SERVER_PHONE         = "@DepotServerPhone";
        public const string BUNDLE_PARAMETER_RETRAIT_SERVER_PHONE       = "@RetraitServerPhone";
        
        // Stored Produre name
        public const string PROCEDURE_NAME_WANT_SOLDE                  = "WantSolde";
        public const string PROCEDURE_NAME_WANT_MINI_RELEVE            = "WantMiniReleve";
        public const string PROCEDURE_NAME_PERFORM_BUY_SMS             = "PerformBuySMS";
        public const string PROCEDURE_NAME_WANT_DO_ACHAT               = "WantDoAchat";
        public const string PROCEDURE_NAME_CONFIRM_ACHAT               = "ConfirmAchat";
        public const string PROCEDURE_NAME_WANT_MERGE_WALLET           = "WantMergeWallet";
        public const string PROCEDURE_NAME_CONFIRM_MERGE_WALLET        = "ConfirmMergeWallet";
        public const string PROCEDURE_NAME_START_SEND_SMS              = "StartSendSMS";
        public const string PROCEDURE_NAME_PERFORM_DEPOT               = "PerformDepot";
        public const string PROCEDURE_NAME_PERFORM_RETRAIT             = "PerformRetrait";
        public const string PROCEDURE_NAME_ACCOUNT_CREATE              = "AccountCreate";
        public const string PROCEDURE_NAME_ACCOUNT_UPDATE              = "AccountUpdate";
        public const string PROCEDURE_NAME_ACCOUNT_DELETE_OR_LOCK      = "AccountDeleteOrLock";
        public const string PROCEDURE_NAME_FINISH_SEND_SMS             = "FinishSendSMS";
        public const string PROCEDURE_NAME_NEED_START_SEND_SMS         = "NeedStartSendSMS";
        public const string PROCEDURE_NAME_SEND_HELP_SMS               = "SendHelpSMS";
        public const string PROCEDURE_NAME_GET_PREFERENCE              = "GetPreference";
        public const string PROCEDURE_NAME_GET_MOBILE_STEP             = "GetMobileStep";
        
        // Time Out
        public const int TIME_OUT_QUERY_WITH_SQL_SERVER                = 259200;// 72h
        public const int TIME_OUT_QUERY_WITH_SQL_SERVER_INFINI         = 0;// give it as much time as it needs to complete mean Infini
        public const int TIME_OUT_SOCKET_INFINI                        = 259200;// 72h
        
        // Socket
        public const int SOCKET_CONNECTION_BACKLOG_LENGTH              = 70;
        public const string RUNTIME_LICENCE                            = "31574E424142315244455645313050455243304D000000000000000000000000000000000000000058544746534353450000485352553738314E555556580000";
        public const int SOCKET_LISTEN_PORT                            = 7777;
        public const bool SOCKET_ACCEPT_ALL_NEW_CONNECTION_IS_ENABLE   = true;
        public const int MAX_DEVICE_NEAR_LIMIT                         = 55;
        
        // REST
        
        public const string KEY_RESPONSE                               = "response";
        public const string ROUTE_LOG_BASE                             = "api/Logs/";
        public const string ROUTE_ENCRYPTION_BASE                      = "api/Encryptions/";
        public const string ROUTE_SETTINGS_BASE                        = "api/Settings/";
        public const string ROUTE_LOG_GET_MOBILE_PAGGING               = ROUTE_LOG_BASE+"GetLogMobile/{id}";
        public const string ROUTE_LOG_GET_BACK_END_PAGGING             = ROUTE_LOG_BASE+"GetLogBackEnd/{id}";
        public const string ROUTE_LOG_GET_DASHBOARD_PAGGING            = ROUTE_LOG_BASE+"GetLogDashboard/{id}";
        public const string ROUTE_LOG_GET_PC_BATTERY_STATE_PAGGING     = ROUTE_LOG_BASE+"GetPCBatteryState/{id}";
        public const string ROUTE_LOG_GET_DOMINO_STATE_PAGGING         = ROUTE_LOG_BASE+"GetDominoOffState/{id}";
        public const string ROUTE_LOG_GET_SMS_RECEIVE_PAGGING          = ROUTE_LOG_BASE+"GetSMSReceived/{id}";
        public const string ROUTE_LOG_GET_MOBILE_DATE                  = ROUTE_LOG_BASE+"GetLogMobile/{dateStart}/{dateEnd}";
        public const string ROUTE_LOG_GET_BACK_END_DATE                = ROUTE_LOG_BASE+"GetLogBackEnd/{dateStart}/{dateEnd}";
        public const string ROUTE_LOG_GET_DASHBOARD_DATE               = ROUTE_LOG_BASE+"GetLogDashboard/{dateStart}/{dateEnd}";
        public const string ROUTE_LOG_GET_PC_BATTERY_STATE_DATE        = ROUTE_LOG_BASE+"GetPCBatteryState/{dateStart}/{dateEnd}";
        public const string ROUTE_LOG_GET_DOMINO_STATE_DATE            = ROUTE_LOG_BASE+"GetDominoOffState/{dateStart}/{dateEnd}";
        public const string ROUTE_LOG_GET_SMS_RECEIVE_DATE             = ROUTE_LOG_BASE+"GetSMSReceived/{dateStart}/{dateEnd}";
        public const string ROUTE_LOG_GET_CUSTOMER                     = ROUTE_LOG_BASE+"GetCustomer/{pageNumber}";
        public const string ROUTE_ENCRYPTION_GET_BAD_SMS_PAGGING       = ROUTE_ENCRYPTION_BASE+"GetBadSMSAndForbidden/{id}";
        public const string ROUTE_ENCRYPTION_GET_BAD_SMS_DATE          = ROUTE_ENCRYPTION_BASE+"GetBadSMSAndForbidden/{dateStart}/{dateEnd}";
        public const string ROUTE_ENCRYPTION_POST_ENCRYPT              = ROUTE_ENCRYPTION_BASE+"EncryptStringCurio/";
        public const string ROUTE_ENCRYPTION_POST_DECRYPT              = ROUTE_ENCRYPTION_BASE+"DecryptStringCurio/";
        public const string ROUTE_ENCRYPTION_POST_INJECTION_ENCRYPT    = ROUTE_ENCRYPTION_BASE+"EncryptMessageContainSQLInjection/";
        public const string ROUTE_ENCRYPTION_POST_INJECTION_DECRYPT    = ROUTE_ENCRYPTION_BASE+"DecryptMessageContainSQLInjection/";
        public const string ROUTE_ENCRYPTION_POST_IS_CI_PHONE      = ROUTE_ENCRYPTION_BASE+"IsCIPhoneNumber/";
        public const string ROUTE_SETTING_GET_REFRESH_ENABLE_FULL_LOG  = ROUTE_SETTINGS_BASE+"RefreshIfFullLogEnable/";
        public const string ROUTE_SETTING_GET_LOCK_APP                 = ROUTE_SETTINGS_BASE+"LockBackEndApp/";

        
        // Timer 
        public const int TIMER_DELAY_3_SECONDS                           = 3000; // 3 sec
        public const string CODE_FOR_MOBILE_NEED_ID_JOB_PHONE            = "code_i_need_you_id_job_phone";
        public const string CODE_FOR_MOBILE_APP_LOCK_SHUTDOWN            = "code_app_is_lock_so_shutdown";
        public const string CODE_FOR_MOBILE_APP_UNLOCK                   = "code_app_unlock_so_give_me_msg";
        public const string CODE_FOR_MOBILE_PERFORM_RETRAIT              = "code_app_send_money_to_this_person";
        public const string CODE_IN_OR_OUT_MOBILE_ENABLE_FULL_LOG        = "code_config_is_full_debug_enable";
        public const string CODE_FOR_MOBILE_SEND_SMS                     = "code_app_send_sms_to_this_person";
        public const string CODE_RESPONSE_MOBILE_ID_JOB_PHONE            = "code_this_is_my_id_job_mobile_add_me";
        public const string CODE_RESPONSE_MOBILE_NOT_BUSY                = "code_i_not_busy_anymore";
        public const string CODE_RESPONSE_MOBILE_PERFORM_DEPOT           = "code_person_action_perform_depot";
        public const string CODE_IN_OR_OUT_MOBILE_OPERATOR_INFO          = "code_network_operator_info";
        
        // SMS processing
        public const string CODE_CASE_FINISH_SEND_SMS                    = "FinishSendSMS";
        
        // Message With Mobile
        public const string JSON_KEY_ID_PHONE_ON_SERVER                = "idPhoneOnServerDB";
        public const string JSON_KEY_UNIQUE_DEVICE_ID                  = "uniqueDeviceID";
        public const string JSON_KEY_DATE_ON_MOBILE                    = "dateOnMobile";
        public const string JSON_KEY_BATTERY_PERCENT                   = "batteryPercent";
        public const string JSON_KEY_TOTAL_SIM_CARD                    = "totalSimCard";
        public const string JSON_KEY_TOTAL_SMS_WAIT_ON_MOBILE          = "totalSMSWaitingOnMobile";
        public const string JSON_KEY_TOTAL_SMS_SEND_FAILED_DRAFT       = "totalSMSSendDraft";
        public const string JSON_KEY_FREE_SPACE_IN_MB                  = "freeSpaceInMB";
        public const string JSON_KEY_BODY                              = "body";
        public const string JSON_KEY_SMS                               = "sms";
        public const string JSON_KEY_PHONE_NUMBER                      = "phoneNumber";
        public const string JSON_KEY_MESSAGE                           = "message";
        public const string JSON_KEY_LOG                               = "log";
        public const string JSON_KEY_CODE                              = "code";
        public const string JSON_KEY_OTHER                             = "other";

    }
}