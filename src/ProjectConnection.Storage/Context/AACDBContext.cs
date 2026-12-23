using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjectConnection.Storage.Models;
// using ProjectConnection.Storage.Migrations;

namespace ProjectConnection.Storage.Context;

public partial class AACDBContext : DbContext
{
    public AACDBContext()
    {
    }

    public AACDBContext(DbContextOptions<AACDBContext> options)
        : base(options)
    {
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={ProjectConnectionFilePaths.DatabasePath}");
        }
    }
    
    public DbSet<Button> Buttons { get; set; }
    public DbSet<ButtonAction> ButtonActions { get; set; }
    public DbSet<ButtonAppearance> ButtonAppearances { get; set; }
    public DbSet<ButtonGeometry> ButtonGeometries { get; set; }
    public DbSet<ButtonPlacement> ButtonPlacements { get; set; }
    public DbSet<DraftRecoveryMetadata> DraftRecoveryMetadata { get; set; }
    public DbSet<EditDraft> EditDrafts { get; set; }
    public DbSet<Page> Pages { get; set; }
    public DbSet<Photo> PhotoReferences { get; set; }
    public DbSet<Settings> ProfileSettings { get; set; }
    public DbSet<Record> RecordReferences { get; set; }
    public DbSet<VersionedEdit> VersionedEdits { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AACDBContext).Assembly);
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
