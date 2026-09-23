namespace ERS.DTO.Report
{
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;

    public class AnnouncementDto
    {
        public string Type { get; set; }

        public string Subject { get; set; }

        public string Link { get; set; }
        public string Company { get; set; }

    }
}