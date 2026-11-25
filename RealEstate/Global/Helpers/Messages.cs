using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Helpers
{
    public class Messages
    {
        public const string InvalidDateRangeText = "تاريخ البداية يجب أن يكون أصغر من أو يساوي تاريخ النهاية.";
        public const string InvalidDateRangeCaption = "نطاق تواريخ غير صحيح";

        public const string NotAvailable = "غير متاح";
        public const string AllBuildings = "كل المباني";

        public const string ConfirmDeactivateUserText = "هل أنت متأكد من تعطيل هذا المستخدم؟";
        public const string ConfirmDeactivateCaption = "تأكيد تعطيل المستخدم";

        public const string ConfirmActivateUserText = "هل أنت متأكد من تفعيل هذا المستخدم؟";
        public const string ConfirmActivateCaption = "تأكيد تفعيل المستخدم";
        public const string Deactivate = "تعطيل";
        public const string Activate = "تنشيط";
        public const string UpdateUser = "تعديل مستخدم";
        public const string AddUser = "إضافة مستخدم";
        public const string ConfirmDeleteUserText = "هل أنت متأكد من حذف هذا المستخدم من النظام؟";
        public const string PasswordPattern = "كلمة السر يجب أن تكون على الأقل 6 أحرف إلى 20 حرف";
        public const string PasswordsNotMatching = "كلمتا السر غير متطابقتان";
        public const string UserNotFoundText = "هذا المستخدم غير موجود";
        public const string ConfirmExitAppText = "هل أنت متأكد من رغبتك في إغلاق البرنامج؟";
        public const string ConfirmExitAppCaption = "تأكيد إغلاق البرنامج";
        public const string NotPermittedText = "هذا الحساب ليس لديه صلاحية";
        public const string NotPermittedCaption = "غير مسموح";
        public const string ConfirmDeleteCaption = "تأكيد حذف";
        public const string Login = "تسجيل دخول";
        public const string NotFoundCaption = "غير موجود"; 
        public const string RequiredField = "هذا الحقل مطلوب";  
        public const string SuccessCaption = "نجح";
        public const string FailCaption = "فشل";
    }
}
