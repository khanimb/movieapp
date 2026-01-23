using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieApp.DAL.Models;

namespace MovieApp.DAL.Configurations
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.ToTable("Movies");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Title)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(m => m.Description)
                .IsRequired()
                .HasMaxLength(200);
            builder.Property(m => m.ReleaseYear)
                   .IsRequired();
            builder.Property(m => m.Duration)
                .IsRequired();
            builder.Property(m => m.Imdb)
                .IsRequired()
                .HasColumnType("decimal(18, 2)");
            builder.HasOne(m => m.Director)
                   .WithMany(d => d.Movies)
                   .HasForeignKey(m => m.DirectorId)
                   .OnDelete(DeleteBehavior.Cascade);

            //seed data
            builder.HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Inception",
                    Description = "A mind-bending thriller",
                    ReleaseYear = new DateTime(2010, 7, 16),
                    Duration = 148,
                    Imdb = 8.8m,
                    DirectorId = 1
                },
                new Movie
                {
                    Id = 2,
                    Title = "The Dark Knight",
                    Description = "Batman faces the Joker",
                    ReleaseYear = new DateTime(2008, 7, 18),
                    Duration = 152,
                    Imdb = 9.0m,
                    DirectorId = 1
                },
                new Movie
                {
                    Id = 3,
                    Title = "Pulp Fiction",
                    Description = "Crime stories interwoven",
                    ReleaseYear = new DateTime(1994, 10, 14),
                    Duration = 154,
                    Imdb = 8.9m,
                    DirectorId = 2
                },
                new Movie
                {
                    Id = 4,
                    Title = "Django Unchained",
                    Description = "A freed",
                    ReleaseYear = new DateTime(2012, 12, 25),
                    Duration = 165,
                    Imdb = 8.4m,
                    DirectorId = 2
                },
                new Movie {
                    Id = 5,
                    Title = "The Grand Budapest Hotel",
                    Description = "Adventures of a hotel concierge",
                    ReleaseYear = new DateTime(2014, 3, 28),
                    Duration = 99,
                    Imdb = 8.1m,
                    DirectorId = 3
                },
                new Movie
                {
                    Id = 6,
                    Title = "Moonrise Kingdom",
                    Description = "A young love story",
                    ReleaseYear = new DateTime(2012, 6, 29),
                    Duration = 94,
                    Imdb = 7.8m,
                    DirectorId = 3
                }
            );
        }
    }
}
