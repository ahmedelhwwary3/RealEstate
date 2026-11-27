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

        public static void FillWithUserTypes(this ComboBox cb)
        {
            cb.Items.Clear();
            cb.Items.AddRange(new string[3] { Messages.All, Messages.Admin, Messages.Employee });
            cb.SelectedIndex = 0;
        }

        public static void FillWithActivityStatuses(this ComboBox cb)
        {
            cb.Items.Clear();
            foreach (var e in Enum.GetValues<enActivityStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb);
        }

        private static void SetKeyValueSettings(ComboBox cb)
        {
            cb.Items.Insert(0, new KeyValuePair<int, string>(
                -1, Messages.All));
            cb.DisplayMember = "Value";
            cb.ValueMember = "Key";
            cb.SelectedIndex = 0;
        }

        public static void FillWithBuildingConstructionStatuses(this ComboBox cb)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enBuildingConstructionStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb);
        }

        public static void FillWithApartmentConstructionStatuses(this ComboBox cb)
        {
            cb.Items.Clear();

            foreach (var e in Enum.GetValues<enApartmentConstructionStatus>())
            {
                cb.Items.Add(new KeyValuePair<int, string>(
                    (int)e, e.GetDisplayName()));
            }
            SetKeyValueSettings(cb);
        }

        public static bool? MapActivityStatus(this ComboBox cb)
        {
            return ((KeyValuePair<int, string>)cb.SelectedItem).Key switch
            {
                (int)enActivityStatus.All => null,
                (int)enActivityStatus.Active => true,
                _ => false
            };
        }

        private static bool IsAllSelected(ComboBox cb) => ((KeyValuePair<int, string>)cb.SelectedItem).Key == _default;
        public static enBuildingConstructionStatus? MapBuildingConstructionStatus(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enBuildingConstructionStatus)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }

        public static enApartmentConstructionStatus? MapApartmentConstructionStatus(this ComboBox cb)
        {
            return IsAllSelected(cb) ? null : (enApartmentConstructionStatus)((KeyValuePair<int, string>)cb.SelectedItem).Key;
        }
    }
}