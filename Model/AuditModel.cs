namespace Model
{
    public class CreatableModel
    {
        public int Createdby { get; set; }
        public string CreatedbyUserName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }
    public class UpdatableModel : CreatableModel
    {
        public int Updatedby { get; set; }
        public string UpdatedbyUserName { get; set; } = string.Empty;
        public DateTime UpdatedDate { get; set; }
    }
    public class DeletableModel : UpdatableModel
    {
        public int Deletedby { get; set; }
        public string DeletedbyUserName { get; set; } = string.Empty;
        public DateTime DeletedDate { get; set; }
    }
}
