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

            //seed data
            builder.HasData
                (
                new Director
                    {
                        Id = 1,
                        Name = "Steven Spielberg",
                        Description = "Famous director known for blockbuster films.",
                        Address = "123 Hollywood Blvd",
                        City = "Los Angeles",
                        Age = 74
                   }, 
                new Director
                    {
                        Id = 2,
                        Name = "Martin Scorsese",
                        Description = "Renowned for his work in the crime and drama genres.",
                        Address = "456 Cinema St",
                        City = "New York",
                        Age = 78
                },
                new Director
                    {
                        Id = 3,
                        Name = "Christopher Nolan",
                        Description = "Known for his complex storytelling and visual effects.",
                        Address = "789 Film Ave",
                        City = "London",
                        Age = 50
                },
                new Director
                    {
                        Id = 4,
                        Name = "Quentin Tarantino",
                        Description = "Famous for his unique style and dialogue-driven films.",
                        Address = "321 Indie Rd",
                        City = "Los Angeles",
                        Age = 57
                }
                );
        }
    }

}
