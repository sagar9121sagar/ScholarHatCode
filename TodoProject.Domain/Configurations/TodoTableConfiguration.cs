using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoProject.Domain.Configurations
{
    /*Step:6
     *      Inherite with => IEntityTypeConfiguration<ModelName> and pass the Model name, Also Implemet Interface 
     *          
     *          we can also use =>DataAnnotations to define the limirts in Model by using ATributes
     *                                                          => [Key], [Stringlength(30)]
     *          
     *          
     */
    internal class TodoTableConfiguration : IEntityTypeConfiguration<Todos>
    {
        public void Configure(EntityTypeBuilder<Todos> builder)
        {
            builder.HasKey(x => x.TodoId);  // Primary Key
            builder.Property(x => x.TodoName).IsRequired().HasMaxLength(30); 
            builder.Property(x=>x.IsCompleted).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.CreatedDate).IsRequired().HasDefaultValue("02-02-2025");
            

            // go to Dbcontext file  create Override method 
        }
    }
}
/*
 * The Abocve code define below and it will give completer control for the table 
 *              This is called as fluentConfigurations
 *  Link for referance =>   https://www.entityframeworktutorial.net/efcore/fluent-api-in-entity-framework-core.aspx
 * 
 * Createtable Todo(
 *  TodoId   int primarykey,
 *  Todoname nvarchar(30) not nul,
 *  IsCompleted bit default false,
 *  CreateDate Datetime fefault gatdate()
 *              )
 */