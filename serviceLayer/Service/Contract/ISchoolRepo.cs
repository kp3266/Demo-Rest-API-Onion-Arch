using DemoLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serviceLayer.Service.Contract
{
    public interface ISchoolRepo
    {
        /// <summary>
        /// Get school name by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
       School GetSchoolName(int id);

        /// <summary>
        /// Get list of schools
        /// </summary>
        /// <returns></returns>
        List<School> getSchoolList();

        /// <summary>
        /// Add a new school
        /// </summary>
        /// <param name="school"></param>
        /// <returns></returns>
        string AddSchool(School school);

        /// <summary>
        /// Update an existing school
        /// </summary>
        /// <param name="school"></param>
        /// <returns></returns>
        string UpdateSchool(School school);

        /// <summary>
        /// Delete a school by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        string DeleteSchool(int id);
    }
}
