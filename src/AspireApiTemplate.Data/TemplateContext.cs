using Microsoft.EntityFrameworkCore;

namespace AspireApiTemplate.Data;

public class TemplateContext(DbContextOptions<TemplateContext> options) : DbContext(options)
{
    #region Public Properties

    public DbSet<Entities.Example> Examples => Set<Entities.Example>();

    #endregion Public Properties
}