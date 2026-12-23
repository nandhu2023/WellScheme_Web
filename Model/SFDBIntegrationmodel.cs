using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Model
{
    public class ExtTolerantIntConverter : JsonConverter<int>
    {
        public override int Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Number:
                    return reader.GetInt32();

                case JsonTokenType.Null:
                    return 0;

                case JsonTokenType.String:
                    string? s = reader.GetString();

                    if (string.IsNullOrWhiteSpace(s))
                        return 0;

                    if (int.TryParse(
                            s.Trim(),
                            NumberStyles.Integer,
                            CultureInfo.InvariantCulture,
                            out int v))
                        return v;

                    throw new JsonException($"'{s}' is not a valid number.");

                default:
                    throw new JsonException("Expected a number.");
            }
        }

        public override void Write(
            Utf8JsonWriter writer,
            int value,
            JsonSerializerOptions options)
            => writer.WriteNumberValue(value);
    }
    public class ExtSFDBBeneficiaryRequest
    {
        [JsonConverter(typeof(ExtTolerantIntConverter))]
        public int FinancialYearFrom { get; set; } = 0;

        [JsonConverter(typeof(ExtTolerantIntConverter))]
        public int FinancialYearTo { get; set; } = 0;
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string DistrictIds { get; set; } = "";
        public string SchemeIds { get; set; } = "";

        public string SfdbSchemeId { get; set; } = "";

        public string SearchString { get; set; } = "";

        [JsonConverter(typeof(ExtTolerantIntConverter))]
        public int PageNumber { get; set; } = 1;

        [JsonConverter(typeof(ExtTolerantIntConverter))]
        public int PageSize { get; set; } = 500;

        public int Offset =>
            (PageNumber <= 1 ? 0 : (PageNumber - 1) * (PageSize <= 0 ? 500 : PageSize));

        public int Next =>
            (PageSize <= 0 ? 500 : (PageSize > 5000 ? 5000 : PageSize));
    }

    public class SFDBBeneficiaryModel
    {
        [JsonPropertyName("s_no")]
        public int SerialNo { get; set; } = 0;

        [JsonPropertyName("scheme_name")]
        public string SchemeName { get; set; } = "";

        [JsonPropertyName("scheme_code")]
        public string SchemeCode { get; set; } = "";

        [JsonPropertyName("sfdb_scheme_id")]
        public string SFDBSchemeId { get; set; } = "";

        [JsonPropertyName("application_number")]
        public string ApplicationNumber { get; set; } = "";

        [JsonPropertyName("application_submitted_date")]
        public string ApplicationSubmittedDate { get; set; } = "";

        [JsonPropertyName("application_approved_date")]
        public string ApplicationApprovedDate { get; set; } = "";

        [JsonPropertyName("first_name")]
        public string FirstName { get; set; } = "";

        [JsonPropertyName("last_name")]
        public string LastName { get; set; } = "";

        [JsonPropertyName("fathers_name")]
        public string FathersName { get; set; } = "";

        [JsonPropertyName("mobile")]
        public string Mobile { get; set; } = "";

        [JsonPropertyName("alternate_mobile")]
        public string AlternateMobile { get; set; } = "";

        [JsonPropertyName("email_id")]
        public string EmailId { get; set; } = "";

        [JsonPropertyName("religion")]
        public string Religion { get; set; } = "";

        [JsonPropertyName("community")]
        public string Community { get; set; } = "";

        [JsonPropertyName("caste")]
        public string Caste { get; set; } = "";

        [JsonPropertyName("gender")]
        public string Gender { get; set; } = "";

        [JsonPropertyName("date_of_birth")]
        public string DateOfBirth { get; set; } = "";

        [JsonPropertyName("age")]
        public string Age { get; set; } = "";

        [JsonPropertyName("educational_qualification")]
        public string EducationalQualification { get; set; } = "";

        [JsonPropertyName("educational_qualification_major")]
        public string EducationalQualificationMajor { get; set; } = "";

        [JsonPropertyName("iapplicant_member")]
        public string IApplicantMember { get; set; } = "";

        [JsonPropertyName("differently_abled")]
        public string DifferentlyAbled { get; set; } = "";

        [JsonPropertyName("past_assistance_from_tahdco")]
        public string PastAssistanceFromTahdco { get; set; } = "";

        [JsonPropertyName("refnumber")]
        public string RefNumber { get; set; } = "";

        [JsonPropertyName("address1")]
        public string Address1 { get; set; } = "";

        [JsonPropertyName("address2")]
        public string Address2 { get; set; } = "";

        [JsonPropertyName("village")]
        public string Village { get; set; } = "";

        [JsonPropertyName("district")]
        public string District { get; set; } = "";

        [JsonPropertyName("taluk")]
        public string Taluk { get; set; } = "";

        [JsonPropertyName("pincode")]
        public string Pincode { get; set; } = "";

        [JsonPropertyName("aadhar_number")]
        public string AadharNumber { get; set; } = "";

        [JsonPropertyName("family_cardnumber")]
        public string FamilyCardNumber { get; set; } = "";

        [JsonPropertyName("voterid")]
        public string VoterId { get; set; } = "";

        [JsonPropertyName("applicant_occupation")]
        public string ApplicantOccupation { get; set; } = "";

        [JsonPropertyName("family_income")]
        public string FamilyIncome { get; set; } = "";

        [JsonPropertyName("eb_registration_number")]
        public string EbRegistrationNumber { get; set; } = "";

        [JsonPropertyName("eb_load_applied")]
        public string EbLoadApplied { get; set; } = "";

        [JsonPropertyName("project_cost")]
        public string ProjectCost { get; set; } = "";

        [JsonPropertyName("tahdco_subsidy")]
        public string TahdcoSubsidy { get; set; } = "";

        [JsonPropertyName("company_name")]
        public string CompanyName { get; set; } = "";

        [JsonPropertyName("company_gst")]
        public string CompanyGST { get; set; } = "";

        [JsonPropertyName("quotation_tin_no")]
        public string QuotationTinNo { get; set; } = "";

        [JsonPropertyName("application_status")]
        public string ApplicationStatus { get; set; } = "";

        [JsonPropertyName("status_sort_order")]
        public int StatusSortOrder { get; set; } = 0;
    }
}