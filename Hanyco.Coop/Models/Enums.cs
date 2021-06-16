namespace Hanyco.Coop.Models
{
    public enum MilitaryServiceEnum
    {
        Completed,
        UnCompleted,
        ExemptionForSpecialCases,
        MedicalExemption,
        EducationalExemption,
        NoLiability
    }

    public enum SkillLevel
    {
        Low,
        Normal,
        High
    }

    public enum ApplicantStatus
    {
        All =-2,
        Archive = -1,
        IsNotEmployee = 0,
        IsEmployee = 1
    }
}
