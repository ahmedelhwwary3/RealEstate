using BusinessLayer.Helpers;
using DataAccessLayer.DTOs;
using DataAccessLayer.Enums;
using DataAccessLayer.Enums.Filters;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Spreadsheet;
using RealEstate.Global.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Global.Extensions
{
    public static class ComboBoxExtensions 
    {
        private const int _default = -1;
        public static void FillLookUpItems(this ComboBox cb, List<LookupDTO> items, string? FirstNullText = null)
        {
            if (!string.IsNullOrEmpty(FirstNullText))
            {
                items.Insert(0, new LookupDTO
                {
                    Id = null,
                    Name = FirstNullText
                });
            }

            cb.DataSource = items;
            cb.DisplayMember = nameof(LookupDTO.Name);
            cb.ValueMember = nameof(LookupDTO.Id);
            cb.SelectedIndex = 0;
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
        } 

        public static void FillWithSaleContractPaymentTypes(this ComboBox cb, string? FirstNullText = null)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enSalePaymentType>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }

        public static void FillWithBuildingConstructionStatuses(this ComboBox cb, string? FirstNullText = null)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enBuildingConstructionStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }

        public static void FillWithBlockStatuses(this ComboBox cb, string? FirstNullText = null)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enBlockStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }
        
        public static void FillWithApartmentConstructionStatuses(this ComboBox cb, string? FirstNullText = null)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enApartmentConstructionStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }

        public static void FillWithFinishingTypes(this ComboBox cb, string? FirstNullText = null)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enFinishingType>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }

        public static void FillWithUserTypes(this ComboBox cb,string? FirstNullText = null)
        {
            cb.Items.Clear();
            foreach (var e in Enum.GetValues<enUserType>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }

        public static void FillWithPersonTypes( this ComboBox cb,string? FirstNullText = null)
        {
            cb.Items.Clear();
            foreach (var e in Enum.GetValues<enPersonType>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb, FirstNullText);
        }

        public static void FillWithActivityStatuses(this ComboBox cb ,string? FirstNullText = null)
        {
            cb.Items.Clear();
            foreach (var e in Enum.GetValues<enActivityStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb ,FirstNullText);
        }

        private static void SetKeyValueSettings(ComboBox cb,string? FirstNullText=null)
        {
            if (!string.IsNullOrEmpty(FirstNullText))
            {
                cb.Items.Insert(0, new KeyValuePair<int, string>(
                _default, FirstNullText));
            }
            cb.DisplayMember = "Value";
            cb.ValueMember = "Key";
            cb.SelectedIndex = 0;
        }
         
        public static enBlockStatus? MapBlockStatus(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enBlockStatus)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }

        public static enExpenseCategory? MapExpenseCategory(this ComboBox cb)
        {
            return ((LookupDTO)cb.SelectedItem).Id==null ? null : (enExpenseCategory)((LookupDTO )cb.SelectedItem).Id;
        }
        
        public static bool? MapActivityStatus(this ComboBox cb)
        {
            return ((KeyValuePair<int, string>)cb.SelectedItem).Key switch
            {
                (int)enActivityStatus.Inactive => false,
                (int)enActivityStatus.Active => true,
                _ => null
            };
        }
     
        public static enSalePaymentType? MapSaleContractPaymentType(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enSalePaymentType)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }

        public static enPersonType? MapPersonType(this ComboBox cb)
        {
           return IsAllSelected(cb) ? null : (enPersonType)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }
          
        public static enUserType? MapUserType(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enUserType)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }

        private static bool IsAllSelected(ComboBox cb) => ((KeyValuePair<int, string>)cb.SelectedItem).Key == _default;
        public static enBuildingConstructionStatus? MapBuildingConstructionStatus(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enBuildingConstructionStatus)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }

        public static enFinishingType? MapFinishingType(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enFinishingType)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }

        public static enApartmentConstructionStatus? MapApartmentConstructionStatus(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enApartmentConstructionStatus)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }
    }
}