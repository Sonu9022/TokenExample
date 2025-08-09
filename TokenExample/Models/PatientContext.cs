using Microsoft.EntityFrameworkCore;
using TokenExample.Models;
public class PatientContext : DbContext
{
    public PatientContext(DbContextOptions<PatientContext> options) : base(options) { }
    public DbSet<Patient> Patients { get; set; }
}

public class Patient
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string ContactNumber { get; set; }
    public int TokenNumber { get; set; }
}