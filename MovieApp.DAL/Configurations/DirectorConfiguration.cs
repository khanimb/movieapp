using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieApp.DAL.Models;

namespace MovieApp.DAL.Configurations
{
    public class DirectorConfiguration : IEntityTypeConfiguration<Director>
    {
        public void Configure(EntityTypeBuilder<Director> builder)
        {
            builder.ToTable("Directors");
            builder.HasKey(d => d.Id);    
            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(d => d.Description)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(d => d.Address)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(d => d.City)
                .IsRequired(false);
            builder.Property(d => d.Age)
                .IsRequired();
        }
    }

}
