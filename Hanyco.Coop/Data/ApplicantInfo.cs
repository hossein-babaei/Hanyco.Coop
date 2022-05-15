using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Hanyco.Coop.Data
{
    public class ApplicantInfo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string NationalCode { get; set; }

        [Required]
        [StringLength(64)]
        public string Fathername { get; set; }

        [StringLength(5)]
        public string Gender { get; set; }
        public DateTime Birth { get; set; }

        public int BirthStateId { get; set; }

        [Required]
        [ForeignKey(nameof(BirthLocation))]
        public int BirthLocationId { get; set; }
        public City BirthLocation { get; set; }

        [Required]
        [StringLength(50)]
        public string IdentitySerialNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string Nationality { get; set; }

        [Required]
        [StringLength(50)]
        public string Religion { get; set; }

        [Required]
        [StringLength(7)]
        public string MaritalStatus { get; set; }

        [Required]
        [StringLength(11)]
        public string Phonenumber { get; set; }

        [Required]
        [StringLength(50)]
        public string TelNumber { get; set; }

        [Required]
        [StringLength(15)]
        public string MilitaryServiceStatus { get; set; }

        public int StateId { get; set; }

        [Required]
        public int CityId { get; set; }
        public City City { get; set; }

        [StringLength(64)]
        public string District { get; set; }

        [StringLength(64)]
        public string Street { get; set; }

        [StringLength(16)]
        public string Number { get; set; }

        [Required]
        public string Address { get; set; }

        [StringLength(10)]
        public string ZipCode { get; set; }

        public string KnowledgeOfTheOrganization { get; set; }
        public bool PossibilityOfPermanentWork { get; set; } = true;
        public bool MissionPreparation { get; set; } = true;
        public string SpecialDisease { get; set; }
        public string PossibilityOfGuarantee { get; set; }
        public string HistoryOfMembershipInScientificCenters { get; set; }
        public string DrivingLicense { get; set; }
        public string DetentionHistory { get; set; }
        public string NgoMembershipHistory { get; set; }
        public double RequestedSalary { get; set; }
        public bool InternalRegistration { get; set; } = false;
        public bool IsCompleted { get; set; } = false;
        public DateTime LastEdit { get; set; } = DateTime.Now;
        public DateTime LastSeen { get; set; } = DateTime.Now;

        public DateTime? LastEditByAdmin { get; set; }
        public string Note { get; set; }

        [Required]
        [ForeignKey(nameof(ApplicantStatusRelation))]
        public int ApplicantStatusId { get; set; }
        public ApplicantStatus ApplicantStatusRelation { get; set; }


        [Required]
        [StringLength(450)]
        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }

        public ICollection<EducationInfo> EducationInfos { get; set; }
        public ICollection<FamilyInformation> FamilyInformations { get; set; }
        public ICollection<LanguageSkill> LanguageSkills { get; set; }
        public ICollection<Skills> Skills { get; set; }
        public ICollection<WorkExperience> WorkExperiences { get; set; }
        public ICollection<ApplicantAcquaintances> ApplicantAcquaintances { get; set; }
    }
}
