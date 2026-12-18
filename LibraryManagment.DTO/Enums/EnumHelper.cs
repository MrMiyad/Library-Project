using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DTO.Enums
{
    public static class EnumHelper
    {
        public static Dictionary<int, string> GetAllFineStatus()
        {
            Dictionary<int, string> fineStatus = new Dictionary<int, string>();
            fineStatus.Add(1, "Unpaid");
            fineStatus.Add(2, "Paid");
            fineStatus.Add(3, "Waived");
            return fineStatus;
        }

        public static string GetFineStatusByID(int ID)
        {
            switch (ID)
            {
                case 1:
                    return "Unpaid";
                case 2:
                    return "Paid";
                case 3:
                    return "Waived";
                default:
                    return null;
            }

        }

        public static string GetBookCategory(Enums.BookCategory category)
        {
            switch (category)
            {
                case BookCategory.Programming:
                    return "Programming";
                case BookCategory.History:
                    return "History";
                case BookCategory.Literature:
                    return "Literature";
                case BookCategory.Religion:
                    return "Religion";
                case BookCategory.Medicine:
                    return "Medicine";
                case BookCategory.Engineering:
                    return "Engineering";
                case BookCategory.Arts:
                    return "Arts";
                case BookCategory.Business:
                    return "Business";
                default:
                    return "Other";
            }

        }


    }
}
