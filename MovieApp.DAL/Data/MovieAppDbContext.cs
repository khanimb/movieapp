using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MovieApp.DAL.Configurations;
using MovieApp.DAL.Models;

namespace MovieApp.DAL.Data
{
    public class MovieAppDbContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Director> Directors { get; set; }
        //public MovieAppDbContext(DbContextOptions options) : base(options)
        //{
        //}
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=MovieAppDb;Trusted_Connection=True;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MovieAppDbContext).Assembly);   
            //modelBuilderApplyConfigurations(new DirectorConfiguration);
            base.OnModelCreating(modelBuilder);
        }

        private void modelBuilderApplyConfigurations(DirectorConfiguration directorConfiguration)
        {
            throw new NotImplementedException();
        }
    }
}
