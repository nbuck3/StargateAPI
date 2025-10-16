using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace StargateAPI.Business.Data
{
    [Table("Log")]
    public class Log
    {
        public int Id { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public string Level { get; set; } = "Info"; 

        public string Message { get; set; } = string.Empty;

        public string? Exception { get; set; }

        public string? Source { get; set; } 
    }

    public class LogConfiguration : IEntityTypeConfiguration<Log>
    {
        public void Configure(EntityTypeBuilder<Log> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).ValueGeneratedOnAdd();

            builder.Property(x => x.Timestamp).IsRequired();
            builder.Property(x => x.Level).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Message).HasMaxLength(2000).IsRequired();
            builder.Property(x => x.Exception).HasMaxLength(4000);
            builder.Property(x => x.Source).HasMaxLength(100);

            builder.HasIndex(x => x.Timestamp);
        }
    }
}