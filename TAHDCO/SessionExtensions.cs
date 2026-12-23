using CsvHelper.Configuration.Attributes;
using Model;
using Newtonsoft.Json;
using System.Data;
using System.Reflection;

namespace TAHDCO.SessionExtensions
{
    public static class SessionExtensions
    {
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            string ObjectString = Utils.EncryptDecrypt.Encrypt(JsonConvert.SerializeObject(value));

            session.SetString(key, ObjectString);
        }

        public static T? GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            if (value != null)
            {
                return JsonConvert.DeserializeObject<T>(Utils.EncryptDecrypt.Decrypt(value));
            }
            else
            {
                return default;
            }
        }

        public static UserPrivillageInfoModel GetCurrentUser(this ISession session)
        {
            UserPrivillageInfoModel? model = GetObject<UserPrivillageInfoModel>(session, "CurrentUser");
            if (model != null)
            {
                return model;
            }
            else
            {
                return new UserPrivillageInfoModel();
            }
        }
        public static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance); if (Props != null && Props.Length > 0)
            {
                foreach (PropertyInfo prop in Props)
                {
                    var nameAttribute = prop.GetCustomAttribute<NameAttribute>();
                    var type = prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType;
                    dataTable.Columns.Add(string.IsNullOrEmpty(nameAttribute?.Names[0] ?? "") ? prop.Name : nameAttribute?.Names[0] ?? "", type);
                }
                foreach (T item in items)
                {
                    var values = new object[Props.Length]; for (int i = 0; i < Props.Length; i++)
                    {
                        values[i] = Props[i].GetValue(item, null);
                    }
                    dataTable.Rows.Add(values);
                }
            }
            return dataTable;
        }
        public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> enumerator, int size)
        {
            var length = enumerator.Count(); var pos = 0;
            do { yield return enumerator.Skip(pos).Take(size); pos = pos + size; }
            while (pos < length);
        }
    }
}
