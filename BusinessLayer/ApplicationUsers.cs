using LapshopPro.Migrations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LapshopPro.Models
{
    public class ApplicationUsers : IdentityUser
    {
        public string FirstName { get; set; } 
        public string LastName { get; set; }    
    }
}

