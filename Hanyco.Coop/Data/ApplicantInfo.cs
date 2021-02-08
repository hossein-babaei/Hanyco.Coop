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
        public string Firstname { get; set; }

        [Required]
        [StringLength(64)]
        public string Lastname { get; set; }

        [Required]
        [StringLength(64)]
        public string Fathername { get; set; }
        public bool Gender { get; set; }
        public DateTime Birth { get; set; }

        [Required]
        [StringLength(50)]
        public string BirthLocation { get; set; }

        [Required]
        [StringLength(50)]
        public string IdentitySerialNumber { get; set; }

        [Required]
        [StringLength(50)]
        public string Nationality { get; set; }

        [Required]
        [StringLength(50)]
        public string Religion { get; set; }
        public bool MaritalStatus { get; set; }

        [Required]
        [StringLength(11)]
        public string Phonenumber { get; set; }

        [Required]
        [StringLength(11)]
        public string TelNumber { get; set; }
        public byte MilitaryServiceStatus { get; set; }

        [Required]
        public string Address { get; set; }

        public string KnowledgeOfTheOrganization { get; set; }
        public bool PossibilityOfPermanentWork { get; set; } = true;
        public bool MissionPreparation { get; set; } = true;
        public string SpecialDisease { get; set; }
        public string PossibilityOfGuarantee { get; set; }
        public string HistoryOfMembershipInScientificCenters { get; set; }
        public string DrivingLicense { get; set; }
        public string DetentionHistory { get; set; }
        public string NgoMembershipHistory { get; set; }
        public string RequestedSalary { get; set; }
        public string FamiliarPeopleNames { get; set; }

        public bool IsCompleted { get; set; } = false;
        public DateTime LastEdit { get; set; } = DateTime.Now;
        public DateTime LastSeen { get; set; } = DateTime.Now;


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
    }
}
