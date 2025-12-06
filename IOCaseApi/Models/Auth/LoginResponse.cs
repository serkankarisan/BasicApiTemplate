namespace IOCaseApi.Models.Auth
{
    public partial class LoginResponse
    {
        public int UserID { get; set; }
        public Guid? UserLineID { get; set; }
        public int AccountID { get; set; }
        public string? Email { get; set; }
        public string? NameSurname { get; set; }
        public string? Password { get; set; }
        public bool? IsBlocked { get; set; }
        public string? Photo { get; set; }
        public string? Task { get; set; }
        public int? AccountTypeCodeID { get; set; }
        public string? AccountTitle { get; set; }
        public string? AccountName { get; set; }
        public string? Adress { get; set; }
        public int? CityCode { get; set; }
        public int? FollowerActionUserID { get; set; }
        public string? Takipci { get; set; }
        public bool? CaseAuthorization { get; set; }
        public int? PackageTypeID { get; set; }
        public bool? AccountBlocked { get; set; }
    }
}
