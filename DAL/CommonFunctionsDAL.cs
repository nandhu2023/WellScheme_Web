using Microsoft.AspNetCore.Mvc.Rendering;
using Model;
using System.Data;

namespace DAL
{
    public static class CommonFunctionsDAL
    {
        public static List<SelectListItem> GenerateCategoryListItemFromTable(DataTable table, bool multiselect = false)
        {
            //Sample
            //SELECT cv.Id,CategoryId, Category,Category_Ta,Value,Value_Ta FROM master_configuration_values  CV
            //INNER JOIN master_configuration_category CC ON CC.ID = CV.CategoryId where ifnull(CV.Deletedby,0)= 0 and CC.CategoryCode = 'DOCS' and IsGeneral = 1;

            var list = new List<SelectListItem>();
            if (table != null && table.Rows.Count > 0)
            {
                if (!multiselect)
                {
                    list.Add(new SelectListItem { Text = "Select", Value = "" });
                }
                foreach (DataRow dr in table.Rows)
                {
                    SelectListItem item = new SelectListItem();

                    if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                    {
                        item.Text = (dr["Value"]?.ToString() ?? "");
                    }
                    if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                    {
                        item.Value = dr["Id"].ToString();
                    }
                    list.Add(item);
                }
            }
            else if (!multiselect)
            {
                list.Add(new SelectListItem { Text = "Select", Value = "" });
            }
            //if (list.Count > 0)
            //{
            //    list = list.OrderBy(x => x.Text).ToList();

            //    var selectItem = list?.FirstOrDefault(i => i.Text == "Select");
            //    if (selectItem != null && list != null)
            //    {
            //        list?.Remove(selectItem);
            //        list?.Insert(0, selectItem);
            //    }
            //}

            return list;
        }

        public static List<KeyValuePairs> GenerateKeyValuePairListItemFromTable(DataTable table)
        {
            var list = new List<KeyValuePairs>();
            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow dr in table.Rows)
                {
                    KeyValuePairs item = new KeyValuePairs();

                    if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                    {
                        item.String_Key = dr["Value"]?.ToString()?.Trim() ?? "";
                    }
                    if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                    {
                        item.Int_Value = Convert.ToInt32(dr["Id"].ToString());
                    }

                    list.Add(item);
                }
            }

            return list;
        }
        public static List<KeyValuePairs> GenerateKeyValuePairListItemFromTableWithParent(DataTable table)
        {
            var list = new List<KeyValuePairs>();
            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow dr in table.Rows)
                {
                    KeyValuePairs item = new KeyValuePairs();

                    if (!string.IsNullOrEmpty(dr["Value"].ToString()))
                    {
                        item.String_Key = dr["Value"]?.ToString()?.Trim() ?? "";
                    }
                    if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                    {
                        item.Int_Value = Convert.ToInt32(dr["Id"].ToString());
                    }
                    if (!string.IsNullOrEmpty(dr["ParentId"].ToString()))
                    {
                        item.Int_Parant = Convert.ToInt32(dr["ParentId"].ToString());
                    }

                    list.Add(item);
                }
            }

            return list;
        }

        public static List<SelectListItem> GenerateSchemeListItemFromTable(DataTable table, bool multiselect = false)
        {
            var list = new List<SelectListItem>();
            if (table != null && table.Rows.Count > 0)
            {
                if (!multiselect)
                {
                    list.Add(new SelectListItem { Text = "Select", Value = "" });
                }
                foreach (DataRow dr in table.Rows)
                {
                    SelectListItem item = new SelectListItem();

                    if (!string.IsNullOrEmpty(dr["SchemeName"].ToString()))
                    {
                        item.Text = (dr["SchemeName"]?.ToString() ?? "");
                    }
                    if (!string.IsNullOrEmpty(dr["Id"].ToString()))
                    {
                        item.Value = dr["Id"].ToString();
                    }
                    list.Add(item);
                }
            }
            else if (!multiselect)
            {
                list.Add(new SelectListItem { Text = "Select", Value = "" });
            }

            return list;
        }
    }
}
