using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Kurumsal.Models;
namespace Kurumsal.Data
{
    public class KurumsalContext: IdentityDbContext
    {
        public KurumsalContext(DbContextOptions<KurumsalContext> options) : base(options)
        {

        }
        public DbSet<Kullanicilar> Kullanicilars { get; set; }
    }
}
