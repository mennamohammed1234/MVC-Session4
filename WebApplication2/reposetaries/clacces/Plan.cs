using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using WebApplication2.Dbcontext;
using WebApplication2.Entites;
using WebApplication2.reposetaries.interfaces;

namespace WebApplication2.reposetaries.clacces
{
    public class Plan : GenaricReposatory<Entites.Plane>, Iplan
    {
        private Gymcontxt _dbcontext;
        public Plan(Gymcontxt gymcontxt):base(gymcontxt) 
        {
            _dbcontext = gymcontxt;
        }

      

     
      
    }
}
