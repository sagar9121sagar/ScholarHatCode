using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoProject.Domain
{
    /*Code FirstApproach
     * Create a seperate class library and name it as DbContext 
     * through DbContext any other user can understand that We are using Database operations
     * step 2:
     *      create a model and another class file as below and \
     *      Add all the properties which we want to create in Database table column.
     */
    public class TodoDbcontext : DbContext
    // to Include DbContext ainstall entirty Feamwwork core 
    //  By inheriting ther  Dbcontext it will understand that ->This will be the common place to interact with Database
    {
       /*
        *step4: Create a constructore 
        *this is the bare min piece of code with is requried to get an EntityFrameWork Instancet
        */
       
       public TodoDbcontext(DbContextOptions<TodoDbcontext> options) : base(options) 
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //This class is responsible to read Configurations folder and set the limits to control Database colums.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TodoDbcontext).Assembly);
        }
        

        // we also need to wrap the classes in Dbset 
        //3rd setp use models


        //below are call poco classes
        public DbSet<Todos> Todos { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
