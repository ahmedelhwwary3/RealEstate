using DataAccessLayer.DTOs;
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
        public static void FillLookUpItems (this ComboBox cb,List<LookupDTO>items,string? FirstNullText=null)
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
    }
}
