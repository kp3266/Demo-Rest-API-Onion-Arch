using DemoLayer.Models;
using RepositoryLayer;
using serviceLayer.Service.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serviceLayer.Service.Implementation
{
    public class SchoolRepo : ISchoolRepo
    {
        /// <summary>
        /// Database context for accessing school data
        /// </summary>
        private readonly AppDbContext _appDbContext;

        /// <summary>
        /// Constructor to initialize the database context
        /// </summary>
        /// <param name="appDbContext"></param>
        public SchoolRepo(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        /// <summary>
        /// Add a new school
        /// </summary>
        /// <param name="school"></param>
        /// <returns></returns>
        public string AddSchool(School school)
        {
            var sch = _appDbContext.tblSchools.Add(school);
            _appDbContext.SaveChanges();
            return "School Added Successfully";
        }

        /// <summary>
        /// Delete a school by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string DeleteSchool(int id)
        {
            var sch = _appDbContext.tblSchools.Find(id);
            if (sch != null)
            {
                _appDbContext.tblSchools.Remove(sch);
                _appDbContext.SaveChanges();
                return "School Deleted Successfully";
            }
            return "School Not Found";
        }

        /// <summary>
        /// Get list of schools
        /// </summary>
        /// <returns></returns>
        public List<School> getSchoolList()
        {
            var sch = _appDbContext.tblSchools.ToList();
            return sch;
        }

        /// <summary>
        /// Get school name by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public School GetSchoolName(int id)
        {
           var sch = _appDbContext.tblSchools.Find(id);
           return sch;
        }

        /// <summary>
        /// Update an existing school
        /// </summary>
        /// <param name="school"></param>
        /// <returns></returns>
        public string UpdateSchool(School school)
        {
            var sch = _appDbContext.tblSchools.Find(school.Id);
            if (sch != null)
            {
                sch.Name = school.Name;
                sch.Address = school.Address;
                sch.City = school.City;
                sch.State = school.State;
                sch.ZipCode = school.ZipCode;
                sch.Established = school.Established;
                _appDbContext.SaveChanges();
                return "School Updated Successfully";
            }
            return "School Not Found";
        }
    }
}
