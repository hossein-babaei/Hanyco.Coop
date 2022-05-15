using Hanyco.Coop.Data;
using MD.PersianDateTime.Standard;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using X.PagedList.Mvc.Core;

namespace Hanyco.Coop.Models
{
    public class AdminPageSearchModel
    {
        public string SearchBy { get; set; }
        public string Key { get; set; }
        public int Status { get; set; }
        public string DateLimit { get; set; }
    }

    public class WorkExperienceVM
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "نام سازمان")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string CompanyName { get; set; }

        [Display(Name = "آخرین پست سازمانی")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string OrganizationalPosition { get; set; }

        [Display(Name = "آخرین حقوق دریافتی (ریال)")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public string Salary { get; set; }

        [Display(Name = "مدت اشتغال به ماه")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        public int DurationOfEmployment { get; set; }

        [Display(Name = "دلایل قطع همکاری")]
        [Required(ErrorMessage = "پر کردن {0} الزامی است.")]
        [StringLength(50, ErrorMessage = "{0} حداکثر می تواند {1} باشد.")]
        public string TerminationReasons { get; set; }

        [Display(Name = "شماره تماس سازمان")]
        [StringLength(50, ErrorMessage = "{0}  به همراه کد شهر وارد شود، حداقل میبایست {1} رقم باشد.", MinimumLength = 11)]
        public string Tel { get; set; }

        [Required]

        public int FormId { get; set; }
        public ApplicantInfo ApplicantInfo { get; set; }
    }


    public class CreateApplicantStepOne
    {
        public string UserId { get; set; }

        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "شماره همراه وارد شده معتبر نیست.")]
        public string Username { get; set; }

        [Display(Name = "کلمه عبور")]
        [StringLength(100, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 6)]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "کلمه عبور باید حداقل 6 کاراکتر طول داشته باشد و ترکیبی از اعداد ('0'-'9') و حروف انگلیسی کوچک ('a'-'z') باشد.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "ایمیل شخصی")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده صحیح نمی باشد.")]
        public string Email { get; set; }

        [Display(Name = "نام")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string Firstname { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string Lastname { get; set; }

        [Display(Name = "نام پدر")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string FatherName { get; set; }

        [Display(Name = "تاریخ تولد")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string Birthday { get; set; }

        [Display(Name = "جنسیت")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string Gender { get; set; }

        [Display(Name = "استان محل تولد")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? BirthStateId { get; set; }

        [Display(Name = "محل تولد")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? BirthLocation { get; set; }

        [Display(Name = "کد ملی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "{0} باید {1} رقم باشد.")]
        public string NationalCode { get; set; }

        [Display(Name = "شماره شناسنامه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string IdentitySerialNumber { get; set; }

        [Display(Name = "ملیت")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Nationality { get; set; }

        [Display(Name = "مذهب")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Religion { get; set; }

        [Display(Name = "وضعیت تاهل")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string MaritalStatus { get; set; }

        [Display(Name = "تلفن منزل")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 11, ErrorMessage = "{0}  به همراه کد شهر وارد شود و میبایست {2} رقم باشد.")]
        public string TelNumber { get; set; }

        [Display(Name = "وضعیت نظام وظیفه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string MilitaryServiceStatus { get; set; }

        [Display(Name = "استان محل سکونت")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? StateId { get; set; }

        [Display(Name = "شهر")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? CityId { get; set; }

        [Display(Name = "محله")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string District { get; set; }

        [Display(Name = "خیابان")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Street { get; set; }

        [Display(Name = "پلاک")]
        [StringLength(16, ErrorMessage = "{0} حداکثر می تواند {1} رقم باشد.")]
        public string Number { get; set; }

        [Display(Name = "کد پستی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "کد پستی باید 10 رقم باشد.")]
        public string ZipCode { get; set; }

        [Display(Name = "تصویر")]
        public string PersonnelImage { get; set; }

        [Display(Name = "آدرس")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 8, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Address { get; set; }
    }

    public class ReviewVM
    {
        [Display(Name = "نام")]
        public string Firstname { get; set; }

        [Display(Name = "نام خانوادگی")]
        public string Lastname { get; set; }

        [Display(Name = "نام پدر")]
        public string FatherName { get; set; }

        [Display(Name = "تاریخ تولد")]
        public string Birthday { get; set; }

        [Display(Name = "جنسیت")]
        public string Gender { get; set; }

        [Display(Name = "محل تولد")]
        public string BirthLocation { get; set; }

        [Display(Name = "کد ملی")]
        public string NationalCode { get; set; }

        [Display(Name = "شماره شناسنامه")]
        public string IdentitySerialNumber { get; set; }

        [Display(Name = "ملیت")]
        public string Nationality { get; set; }

        [Display(Name = "مذهب")]
        public string Religion { get; set; }

        [Display(Name = "وضعیت تاهل")]
        public string MaritalStatus { get; set; }

        [Display(Name = "ایمیل شخصی")]
        public string Email { get; set; }

        [Display(Name = "تلفن همراه")]
        public string Phonenumber { get; set; }

        [Display(Name = "تلفن منزل")]
        public string TelNumber { get; set; }

        [Display(Name = "وضعیت نظام وظیفه")]
        public string MilitaryServiceStatus { get; set; }

        [Display(Name = "شهر")]
        public string City { get; set; }

        [Display(Name = "محله")]
        public string District { get; set; }

        [Display(Name = "خیابان")]
        public string Street { get; set; }

        [Display(Name = "پلاک")]
        public string Number { get; set; }

        [Display(Name = "کد پستی")]
        public string ZipCode { get; set; }

        [Display(Name = "تصویر")]
        public string PersonnelImage { get; set; }

        [Display(Name = "آدرس")]
        public string Address { get; set; }

        [Display(Name = "چه شناختی از سازمان دارید؟")]
        public string KnowledgeOfTheOrganization { get; set; }

        [Display(Name = "آیا بیماری خاصی دارید که بخواهید راجب آن توضیح دهید؟ در صورت پاسخ آری توضیحات لازم را مرقوم فرمائید:")]
        public string SpecialDisease { get; set; }

        [Display(Name = "آیا سابقه عضویت در انجمن ها و مراکز علمی و تحقیقاتی را دارید؟ در صورت پاسخ بلی مرقوم فرمائید:")]
        public string HistoryOfMembershipInScientificCenters { get; set; }

        [Display(Name = "آیا سابقه بازداشت یا زندان داشته اید؟ در صورت پاسخ بلی دلیل یا دلایل آن را بیاورید:")]
        public string DetentionHistory { get; set; }

        [Display(Name = "آیا سابقه عضویت موظف و یا داوطلب در سازمان های غیر دولتی مردم نهاد (NGO) را دارید؟ در صورت پاسخ مثبت لطفا نام ببرید:")]
        public string NgoMembershipHistory { get; set; }

        [Display(Name = "چنانچه سازمان برای شغل مورد تقاضای شما نیاز به ضمانت داشته باشد، کدام مورد برای شما امکان پذیر است:")]
        public string PossibilityOfGuarantee { get; set; }

        [Display(Name = "آیا امکان کار دائم در شهرستان کاشان را دارید؟")]
        public bool PossibilityOfPermanentWork { get; set; }

        [Display(Name = "آیا برای انجام ماموریت های داخلی و خارجی آمادگی دارید؟")]
        public bool MissionPreparation { get; set; }

        [Display(Name = "حقوق درخواستی (ریال):")]
        public double RequestedSalary { get; set; }

        [Display(Name = "آیا گواهینامه دارید:")]
        public string DrivingLicense { get; set; }

        public int RequestId;

        public PersianDateTime LastEdit { get; set; }

        public bool IsCompleted { get; set; }

        public int ApplicantStatus { get; set; }

        public ICollection<FamilyInformation> FamilyInformation { get; set; }
        public ICollection<EducationInfo> EducationInfos { get; set; }
        public ICollection<WorkExperience> WorkExperiences { get; set; }
        public ICollection<LanguageSkill> LanguageSkills { get; set; }
        public ICollection<Skills> Skills { get; set; }
        public ICollection<ApplicantAcquaintances> ApplicantAcquaintances { get; set; }
    }

    public class StepOneVM
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string Firstname { get; set; }

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string Lastname { get; set; }

        [Display(Name = "ایمیل شخصی")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده صحیح نمی باشد.")]
        public string Email { get; set; }

        [Display(Name = "نام پدر")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string FatherName { get; set; }

        [Display(Name = "تاریخ تولد")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string Birthday { get; set; }

        [Display(Name = "جنسیت")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string Gender { get; set; }

        [Display(Name = "استان محل تولد")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? BirthStateId { get; set; }

        [Display(Name = "محل تولد")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? BirthLocation { get; set; }

        [Display(Name = "کد ملی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "{0} باید {1} رقم باشد.")]
        public string NationalCode { get; set; }

        [Display(Name = "شماره شناسنامه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string IdentitySerialNumber { get; set; }

        [Display(Name = "ملیت")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Nationality { get; set; }

        [Display(Name = "مذهب")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Religion { get; set; }

        [Display(Name = "وضعیت تاهل")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string MaritalStatus { get; set; }

        [Display(Name = "تلفن همراه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "{0} باید {1} رقم باشد.")]
        public string Phonenumber { get; set; }

        [Display(Name = "تلفن منزل")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(50, MinimumLength = 11, ErrorMessage = "{0}  به همراه کد شهر وارد شود، حداقل میبایست {2} رقم باشد.")]
        public string TelNumber { get; set; }

        [Display(Name = "وضعیت نظام وظیفه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string MilitaryServiceStatus { get; set; }

        [Display(Name = "استان محل سکونت")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? StateId { get; set; }

        [Display(Name = "شهر")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public int? CityId { get; set; }

        [Display(Name = "محله")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string District { get; set; }

        [Display(Name = "خیابان")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Street { get; set; }

        [Display(Name = "پلاک")]
        [StringLength(16, ErrorMessage = "{0} حداکثر می تواند {1} رقم باشد.")]
        public string Number { get; set; }

        [Display(Name = "کد پستی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "کد پستی باید 10 رقم باشد.")]
        public string ZipCode { get; set; }

        [Display(Name = "تصویر")]
        public string PersonnelImage { get; set; }

        [Display(Name = "آدرس")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(256, MinimumLength = 8, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.")]
        public string Address { get; set; }
    }

    public class LastStepVM
    {
        [Required]
        public int Id { get; set; }

        [Display(Name = "چه شناختی از سازمان دارید؟")]
        [StringLength(512, ErrorMessage = "پاسخ باید متنی با حداکثر {1} کاراکتر باشد.")]
        public string KnowledgeOfTheOrganization { get; set; }

        [Display(Name = "آیا بیماری خاصی دارید که بخواهید راجب آن توضیح دهید؟ در صورت پاسخ آری توضیحات لازم را مرقوم فرمائید:")]
        [StringLength(512, ErrorMessage = "پاسخ باید متنی با حداکثر {1} کاراکتر باشد.")]
        public string SpecialDisease { get; set; }

        [Display(Name = "آیا سابقه عضویت در انجمن ها و مراکز علمی و تحقیقاتی را دارید؟ در صورت پاسخ بلی مرقوم فرمائید:")]
        [StringLength(512, ErrorMessage = "پاسخ باید متنی با حداکثر {1} کاراکتر باشد.")]
        public string HistoryOfMembershipInScientificCenters { get; set; }

        [Display(Name = "آیا سابقه بازداشت یا زندان داشته اید؟ در صورت پاسخ بلی دلیل یا دلایل آن را بیاورید:")]
        [StringLength(512, ErrorMessage = "پاسخ باید متنی با حداکثر {1} کاراکتر باشد.")]
        public string DetentionHistory { get; set; }

        [Display(Name = "آیا سابقه عضویت موظف و یا داوطلب در سازمان های غیر دولتی مردم نهاد (NGO) را دارید؟ در صورت پاسخ مثبت لطفا نام ببرید:")]
        [StringLength(256, ErrorMessage = "پاسخ باید متنی با حداکثر {1} کاراکتر باشد.")]
        public string NgoMembershipHistory { get; set; }

        [Display(Name = "چنانچه سازمان برای شغل مورد تقاضای شما نیاز به ضمانت داشته باشد، کدام مورد برای شما امکان پذیر است:")]
        public string[] PossibilityOfGuarantee { get; set; }

        [Display(Name = "آیا امکان کار دائم در شهرستان کاشان را دارید؟")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public bool PossibilityOfPermanentWork { get; set; }

        [Display(Name = "آیا برای انجام ماموریت های داخلی و خارجی آمادگی دارید؟")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public bool MissionPreparation { get; set; }

        [Display(Name = "حقوق درخواستی (ریال):")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string RequestedSalary { get; set; }

        [Display(Name = "آیا گواهینامه دارید:")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        public string[] DrivingLicense { get; set; }

        public List<ApplicantAcquaintanceListVM> ApplicantAcquaintanceList { get; set; }
    }

    public class ApplicantAcquaintanceListVM
    {
        public int Id { get; set; }

        [Display(Name = "نام و نام خانوادگی")]
        public string FullName { get; set; }

        [Display(Name = "نوع آشنایی")]
        public string Type { get; set; }

        [Display(Name = "مدت آشنایی")]
        public string Duration { get; set; }

        [Display(Name = "آدرس یا شماره تلفن")]
        public string AddressOrTel { get; set; }
    }

    public class CreateApplicantAcquaintanceVM
    {
        [Display(Name = "نام و نام خانوادگی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string FullName { get; set; }

        [Display(Name = "نوع آشنایی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        public string Type { get; set; }

        [Display(Name = "مدت آشنایی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        public string Duration { get; set; }

        [Display(Name = "آدرس یا شماره تلفن")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(512, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        public string AddressOrTel { get; set; }

        [Required]
        public int ApplicantId { get; set; }
    }

    public class EditApplicantAcquaintanceVM
    {
        [Required]
        public int Id { get; set; }

        [Display(Name = "نام و نام خانوادگی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        [RegularExpression(@"[^a-zA-Z0-9@#$%^&*():;<>,'!~`]+", ErrorMessage = "کاراکتر غیر مجاز وارد کرده اید.")]
        public string FullName { get; set; }

        [Display(Name = "نوع آشنایی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        public string Type { get; set; }

        [Display(Name = "مدت آشنایی")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(128, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        public string Duration { get; set; }

        [Display(Name = "آدرس یا شماره تلفن")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(512, ErrorMessage = "حداکثر تعداد حروف مجاز برای {0}, {1} حرف می باشد.")]
        public string AddressOrTel { get; set; }

        [Required]
        public int ApplicantId { get; set; }
    }

    public class LoginVM
    {
        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "شماره همراه وارد شده معتبر نیست.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "من را به خاطر بسپار")]
        public bool RememberMe { get; set; }
    }

    public class RegisterVM
    {
        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "شماره همراه وارد شده معتبر نیست.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 6)]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "کلمه عبور باید حداقل 6 کاراکتر طول داشته باشد و ترکیبی از اعداد ('0'-'9') و حروف انگلیسی کوچک ('a'-'z') باشد.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [Compare("Password", ErrorMessage = "تکرار کلمه عبور با کلمه عبور وارد شده یکسان نیست.")]
        public string ConfirmPassword { get; set; }
    }

    public class SendNewCodeVM
    {
        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "شماره همراه وارد شده معتبر نیست.")]
        public string PhoneNumber { get; set; }
    }

    public class ResetPasswordVM
    {
        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "شماره همراه وارد شده معتبر نیست.")]
        public string PhoneNumber { get; set; }

        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "وارد کردن {0} الزامی است.")]
        [StringLength(100, ErrorMessage = "{0} باید متنی بین {2} الی {1} کاراکتر باشد.", MinimumLength = 6)]
        [RegularExpression(@"((?=.*\d)(?=.*[a-z]).{6,100})", ErrorMessage = "کلمه عبور باید حداقل 6 کاراکتر طول داشته باشد و ترکیبی از اعداد ('0'-'9') و حروف انگلیسی کوچک ('a'-'z') باشد.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [Compare("Password", ErrorMessage = "تکرار کلمه عبور با کلمه عبور وارد شده یکسان نیست.")]
        public string ConfirmPassword { get; set; }
        public string Code { get; set; }
    }

    public class ConfirmPhoneNumberVM
    {
        [Display(Name = "کد فعالسازی")]
        [Required(ErrorMessage = "لطفا کد را وارد نمائید.")]
        [RegularExpression(@"^[0-9]{6}$", ErrorMessage = "کد وارد شده صحیح نیست.")]
        public string Code { get; set; }

        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "لطفا شماره تلفن همراه خود را وارد نمائید.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "شماره تلفن همراه باید 11 رقم باشد.")]
        [RegularExpression(@"09(0[0-9]|1[0-9]|3[1-9]|2[1-9]|9[0-9])-?[0-9]{3}-?[0-9]{4}", ErrorMessage = "شماره همراه وارد شده معتبر نیست.")]
        public string PhoneNumber { get; set; }
    }

    //public class ApplicantVM
    //{
    //    public string Id { get; set; }
    //    public int ApplicantId { get; set; }
    //    public string Firstname { get; set; }
    //    public string Lastname { get; set; }
    //    public DateTime RegisterDate { get; set; }
    //    public DateTime LastEdit { get; set; }
    //    public string PhoneNumber { get; set; }
    //    public string Education { get; set; }
    //    public string Skill { get; set; }
    //    public string WorkExprience { get; set; }
    //    public bool PhoneNumberConfirmed { get; set; }
    //    public bool HasApplicant { get; set; }
    //    public bool IsCompleted { get; set; }
        

    //}

}
