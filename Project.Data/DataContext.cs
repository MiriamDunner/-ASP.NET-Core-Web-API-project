using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using clothes_project.Core.model;
using System.Collections.Generic;
using System;
using clothes_project.Model;
using Microsoft.Extensions.Configuration;

namespace Project.Data
{
    public class DataContex : DbContext
    {
        private readonly IConfiguration _configuration;

        public DataContex(IConfiguration configuration)
        {
            _configuration = configuration;
            Console.WriteLine(_configuration["connectionString"]);
        }



            public DbSet<Coustomer> coustomer { get; set; }
        public DbSet<Turn> turn { get; set; }
        public DbSet<Clothes> clothes { get; set; }
        public DbSet<User> user { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration["DbConnectionString"]);
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coustomer>()
                .HasOne(c => c.user)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Turn>()
                .HasOne(d => d.user)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>(b=>

                b.Property(e => e.Role)
                .HasConversion(
                v => v.ToString(),
                v => Enum.Parse<eRole>(v))

                );

        }
}
}

 

 

           



       
      