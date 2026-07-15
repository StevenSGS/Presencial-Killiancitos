using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Los_killiancitos_progra.AccesoADatos.Entidades
{

    public class Contexto : DbContext
    {
        public Contexto() { }

        public DbSet<PersonaEntidad> Personas { get; set; }
        public DbSet<ActividadFinancieraEntidad> actividadFinanciera { get; set; }
        public DbSet<ActividadesPersonaEntidad> ActividadesPersona { get; set; }
        public DbSet<ArchivosAnalisisEntidad> ArchivosAnalisis { get; set; }
        public DbSet<BitacoraEventosEntidad> BitacoraEventos { get; set; }

        public DbSet<AnalisisPersonaEntidad> AnalisisPersonas { get; set; }

        public DbSet<PalabraClaveEntidad> PalabrasClave { get; set; }
    }
}
