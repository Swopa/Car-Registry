using CarRegistry.Domain.Enums;
using CarRegistry.Domain.Objects;
using Microsoft.EntityFrameworkCore;
using System.Xml;

namespace CarRegistry.Infrastructure.Persistance
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option)
        {
            
        }

        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<CarType> CarTypes { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<FuelType> FuelTypes { get; set; }
        public DbSet<DrivingWheelSide> DrivingWheelSides { get; set; }
        public DbSet<Operation> Operations { get; set; }
        public DbSet<OperationType> OperationTypes { get; set; }
        public DbSet<Mark> Marks { get; set; }
        public DbSet<Model> Models { get; set; }


        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditEntries = OnBeforeSaveChanges();
            var result = await base.SaveChangesAsync(cancellationToken);
            await OnAfterSaveChanges(auditEntries);
            return result;
        }

        private List<AuditEntry> OnBeforeSaveChanges()
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();
            foreach (var entry in ChangeTracker.Entries())
            {
                if (!(entry.Entity is Person || entry.Entity is Operation))
                    continue;

                if (entry.Entity is AuditLog || entry.State == EntityState.Detached || entry.State == EntityState.Unchanged || entry.State == EntityState.Added)
                {
                    continue;
                }

                var auditEntry = new AuditEntry(entry) 
                { 
                    EntityName = entry.Entity.GetType().Name,
                    Action = entry.State ==  EntityState.Deleted ? "Delete" : "Update",
                    ModifiedBy = "System"
                };
                auditEntries.Add(auditEntry);

                foreach (var property in entry.Properties) 
                { 
                    string propertyName = property.Metadata.Name;
                    if (property.Metadata.IsPrimaryKey()) 
                    {
                        auditEntry.KeyValues[propertyName] = property.CurrentValue;
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Deleted:
                            auditEntry.OldValues[propertyName] = property.OriginalValue; 
                            break;
                        case EntityState.Modified:
                            if (property.IsModified) 
                            { 
                                auditEntry.ChangedColumns.Add(propertyName);
                                auditEntry.OldValues[propertyName] = property.OriginalValue;
                                auditEntry.NewValues[propertyName] = property.CurrentValue;
                            }
                            break;
                    }
                }

               
            }
            return auditEntries;
        }

        private Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
        { 
            if(auditEntries == null || auditEntries.Count == 0)
                return Task.CompletedTask;

            foreach (var auditEntry in auditEntries)
            {
                AuditLogs.Add(auditEntry.ToAuditLog());
            }
            return base.SaveChangesAsync();
        }

        protected override void OnModelCreating (ModelBuilder modelBuilder) 
        {
            modelBuilder.Entity<Person>(entity =>
            {
                entity.ToTable("People");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(p => !p.IsDeleted);

                entity.HasMany(p => p.Operations).WithOne(o => o.Person).HasForeignKey(o => o.PersonId).OnDelete(DeleteBehavior.Restrict); 
            });

            modelBuilder.Entity<CarType>(entity =>
            {
                entity.ToTable("CarTypes");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(c => !c.IsDeleted);
            });

            modelBuilder.Entity<Color>(entity => 
            {
                entity.ToTable("Colors");
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(c => !c.IsDeleted);
            });

            modelBuilder.Entity<FuelType>(entity =>
            {
                entity.ToTable("FuelTypes");
                entity.HasKey(f => f.Id);
                entity.Property(f => f.Id).HasConversion<int>();
                entity.Property(f => f.Type).IsRequired();

                entity.HasData(
                    Enum.GetValues(typeof(FuelTypes))
                    .Cast<FuelTypes>()
                    .Select(f => new FuelType 
                    { 
                        Id = f,
                        Type = f.ToString()
                    })
                    .ToArray()
                );
            });

            modelBuilder.Entity<DrivingWheelSide>(entity =>
            {
                entity.ToTable("DrivingWheelSide");
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Id).HasConversion<int>();
                entity.Property(d => d.Type).IsRequired();

                entity.HasData(
                    Enum.GetValues(typeof(Side))
                    .Cast<Side>()
                    .Select(d => new DrivingWheelSide
                    {
                        Id = d,
                        Type = d.ToString()
                    })
                    .ToArray()
                );

                
            });


            modelBuilder.Entity<OperationType>(entity =>
            {
                entity.ToTable("OperationTypes");
                entity.HasKey(o => o.Id);
                entity.Property(o => o.Id).HasConversion<int>();
                entity.Property(o => o.OperationName).IsRequired();

                entity.HasData(
                    Enum.GetValues(typeof(OperationTypes))
                    .Cast<OperationTypes>()
                    .Select(o => new OperationType
                    {
                        Id = o,
                        OperationName = o.ToString()
                    })
                    .ToArray()
                );
            });

            modelBuilder.Entity<Operation>(entity => 
            {
                entity.ToTable("Operations");
                entity.HasKey(o => o.Id);
                entity.Property(o => o.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(o => !o.IsDeleted);

                entity.Property(o => o.VinCode).IsRequired();

                entity.Property(o => o.OperationTypeId).HasConversion<int>();

                //
                entity.HasOne(o => o.OperationType)
                .WithMany()
                .HasForeignKey(o => o.OperationTypeId)
                .OnDelete(DeleteBehavior.Restrict);

                //
                entity.HasOne(o => o.Mark)
                    .WithMany()
                    .HasForeignKey(o => o.MarkId)
                    .OnDelete(DeleteBehavior.Restrict);

                //
                entity.HasOne(o => o.Model)
                    .WithMany()
                    .HasForeignKey(o => o.ModelId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(o => o.SteeringWheelSideId).HasConversion<int>();

                entity.HasOne(o => o.SteeringWheelSide)
                    .WithMany()
                    .HasForeignKey(o => o.SteeringWheelSideId)
                    .OnDelete(DeleteBehavior.Restrict);

                //
                entity.Property(o => o.FuelTypeId).HasConversion<int>();

                entity.HasOne(o => o.FuelType)
                    .WithMany()
                    .HasForeignKey(o => o.FuelTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                //
                entity.HasOne(o => o.Color)
                    .WithMany()
                    .HasForeignKey(o => o.ColorId)
                    .OnDelete(DeleteBehavior.Restrict);

                //
                entity.HasOne(o => o.CarType)
                    .WithMany()
                    .HasForeignKey(o => o.CarTypeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Mark>(entity => 
            {
                entity.ToTable("Marks");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(m => !m.IsDeleted);
            });

            modelBuilder.Entity<Model>(entity =>
            {
                entity.ToTable("Models");
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Id).ValueGeneratedOnAdd();
                entity.HasQueryFilter(m => !m.IsDeleted);

                entity.HasOne(m => m.Mark).WithMany().HasForeignKey(m => m.MarkId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AuditLog>(entity => {
                entity.ToTable("Logs");
                entity.HasKey(l => l.Id);
                entity.Property(e => e.OldValues).HasColumnType("jsonb");
                entity.Property(e => e.NewValues).HasColumnType("jsonb");
            });
        }
    }
}
