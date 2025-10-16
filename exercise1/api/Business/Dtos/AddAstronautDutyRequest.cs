namespace StargateAPI.Business.Dtos
{
    public class AddAstronautDutyRequest
    {
        public required string Rank { get; set; }
        public required string DutyTitle { get; set; }
        public required DateTime DutyStartDate { get; set; }
        public DateTime? DutyEndDate { get; set; }
    }
}
