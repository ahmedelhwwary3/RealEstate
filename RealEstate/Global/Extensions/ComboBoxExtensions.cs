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
        public static void FillLookUpItems(
     this ComboBox cb,
     List<LookupDTO> items,
     string? FirstNullText = null)
        {
            // Prevent selection events during binding
            cb.BeginUpdate();

            try
            {
                cb.DataSource = null;
                cb.Items.Clear();

                cb.DisplayMember = nameof(LookupDTO.Name);
                cb.ValueMember = nameof(LookupDTO.Id);
                cb.DropDownStyle = ComboBoxStyle.DropDownList;

                if (items == null)
                {
                    cb.SelectedIndex = -1;
                    return;
                }

                // Work on a copy to avoid modifying the original list
                var lookupItems = new List<LookupDTO>(items);

                if (!string.IsNullOrWhiteSpace(FirstNullText))
                {
                    lookupItems.Insert(0, new LookupDTO
                    {
                        Id = null,
                        Name = FirstNullText
                    });
                }

                if (lookupItems.Count == 0)
                {
                    cb.SelectedIndex = -1;
                    return;
                }

                cb.DataSource = lookupItems;

                // Select first item only if binding succeeded
                if (cb.Items.Count > 0)
                    cb.SelectedIndex = 0;
                else
                    cb.SelectedIndex = -1;
            }
            finally
            {
                cb.EndUpdate();
            }
        }

        public static void FillComboBox<T>(
         this ComboBox cb,
         string? FirstNullText = null) where T : Enum
        {
            cb.Items.Clear();

            foreach (T item in Enum.GetValues(typeof(T)))
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    Convert.ToInt32(item),
                    item.GetDisplayName()));
            }

            SetKeyValueSettings(cb, FirstNullText);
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
          
        public static bool? MapActivityStatus(this ComboBox cb)
        {
            return ((KeyValuePair<int, string>)cb.SelectedItem).Key switch
            {
                (int)enActivityStatus.Inactive => false,
                (int)enActivityStatus.Active => true,
                _ => null
            };
        }
      
        private static bool IsAllSelected(ComboBox cb) => ((KeyValuePair<int, string>)cb.SelectedItem).Key == _default; 

        public static T? MapEnumValue<T>(this ComboBox cb)
        where T : struct, Enum
        {
            return IsAllSelected(cb) ? null : (T)Enum.ToObject(
                    typeof(T), ((KeyValuePair<int, string>)cb.SelectedItem).Key);
        }

        public static long? MapLookUpValue(this ComboBox cb)
        {
            if (cb.SelectedItem is not LookupDTO selectedItem)
                return null;

            return selectedItem.Id;
        }
    }
}