
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        [HttpPost]
        public IActionResult Insertdetails(int SID, string SNAME, string COURSE, int FEES, long PN)
        { 
            try
            {
                if (SID <= 0)
                {
                    return BadRequest("Enter a correct Student ID");
                }

                if (string.IsNullOrWhiteSpace(SNAME))
                {
                    return BadRequest("Enter a Student Name");
                }

                for (int i = 0; i < SNAME.Length; i++)
                {
                    if (!((SNAME[i] >= 'a' && SNAME[i] <= 'z') || (SNAME[i] >= 'A' && SNAME[i] <= 'Z') ||
                          (SNAME[i] == ' ')))
                    {
                        return BadRequest("Enter a correct Name");
                    }
                }
                if (string.IsNullOrWhiteSpace(COURSE))
                {
                    return BadRequest("Enter a Course Name");
                }

                for (int i = 0; i < COURSE.Length; i++)
                {
                    if (!((COURSE[i] >= 'a' && COURSE[i] <= 'z') || (COURSE[i] >= 'A' && COURSE[i] <= 'Z') ||
                          (COURSE[i] == ' ') ||(COURSE[i] == '.') || (COURSE[i] == '#') || (COURSE[i] == '+')))
                    {
                        return BadRequest("Enter a correct Course Name");
                    }
                }


                if (FEES <= 0)
                {
                    return BadRequest("Enter a correct Fees");
                }

                if (PN < 1000000000 || PN > 9999999999)
                {
                    return BadRequest("Enter a correct Mobile number");
                }

                using (SqlConnection cn = new SqlConnection("data source=SHYAM\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;TrustServerCertificate=TRUE;"))
                {
                    cn.Open();

                    string Qry = "insert into stud values(@Sid,@Sname,@Course,@Fees,@Mobile)";

                    using (SqlCommand cmd = new SqlCommand(Qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", SID);
                        cmd.Parameters.AddWithValue("@Sname", SNAME);
                        cmd.Parameters.AddWithValue("@Course", COURSE);
                        cmd.Parameters.AddWithValue("@Fees", FEES);
                        cmd.Parameters.AddWithValue("@Mobile", PN);

                        int c = cmd.ExecuteNonQuery();

                        if (c != 0)
                        {
                            return Ok("Insertion successfully");
                        }
                        else
                        {
                            return BadRequest("Not inserted");
                        }
                    }
                }
            }
            catch (Exception )
            {
                return StatusCode(500, "Error!!!!!!");
            }
        }


        [HttpGet("{SID}")]
        public IActionResult Details(int SID)
        {
            try
            {
                if (SID <= 0)
                {
                    return BadRequest("Enter a correct Student ID");
                }

                using (SqlConnection cn = new SqlConnection("data source=SHYAM\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;TrustServerCertificate=TRUE;"))
                {
                    cn.Open();

                    string Qry = "SELECT * FROM Stud WHERE Sid=@Sid";

                    using (SqlCommand cmd = new SqlCommand(Qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", SID);

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            List<StudentModel> x = new List<StudentModel>();

                            while(rdr.Read())
                            {
                                StudentModel s = new StudentModel();

                                s.Sid = Convert.ToInt32(rdr["Sid"]);
                                s.Sname = Convert.ToString(rdr["Sname"]);
                                s.Course = Convert.ToString(rdr["Course"]);
                                s.Fees = Convert.ToInt32(rdr["Fees"]);
                                s.Mobile = Convert.ToString(rdr["Mobile"]);

                                x.Add(s);

                              
                            }
                            if(x.Count>0)
                            {
                                return Ok(x);
                            }
                            else
                            {
                                return NotFound("Student ID not found");
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, "Error!!!!!!");
            }
        }


        [HttpGet]
        public IActionResult GetAllStudents()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection("data source=SHYAM\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;TrustServerCertificate=TRUE;"))
                {
                    cn.Open();

                    string Qry = "SELECT * FROM Stud";

                    using (SqlCommand cmd = new SqlCommand(Qry, cn))
                    {
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            List<StudentModel> x = new List<StudentModel>();

                            while (dr.Read())
                            {
                                StudentModel s = new StudentModel();

                                s.Sid = Convert.ToInt32(dr["Sid"]);
                                s.Sname = Convert.ToString(dr["Sname"]);
                                s.Course = Convert.ToString(dr["Course"]);
                                s.Fees = Convert.ToInt32(dr["Fees"]);
                                s.Mobile = Convert.ToString(dr["Mobile"]);

                                x.Add(s);
                            }

                            return Ok(x);
                        }
                    }
                }
            }
            catch (Exception )
            {
                return StatusCode(500,"Error!!!!!!");
            }
        }

        [HttpPut]
        public IActionResult UpdateStudent(int SID,string SNAME, string COURSE, int FEES, long PN)
        {
            try
            {
                if (SID <= 0)
                {
                    return BadRequest("Enter a correct Student ID");
                }

                if(string.IsNullOrWhiteSpace(SNAME))
                {
                    return BadRequest("Enter a Student Name");

                }

                for (int i = 0; i < SNAME.Length; i++)
                {
                    if (!((SNAME[i] >= 'a' && SNAME[i] <= 'z') || (SNAME[i] >= 'A' && SNAME[i] <= 'Z') ||
                          (SNAME[i] == ' ')))
                    {
                        return BadRequest("Enter a correct Name");
                    }
                }

                if(string.IsNullOrWhiteSpace(COURSE))
                {
                    return BadRequest("Enter a Course Name");    
                }

                for (int i = 0; i < COURSE.Length; i++)
                {
                    if (!((COURSE[i] >= 'a' && COURSE[i] <= 'z') || (COURSE[i] >= 'A' && COURSE[i] <= 'Z') ||
                          (COURSE[i] == ' ') || (COURSE[i] == '.') || (COURSE[i] == '#') || (COURSE[i] == '+')))
                    {
                        return BadRequest("Enter a correct Course Name");
                    }
                }

                if (FEES <= 0)
                {
                    return BadRequest("Enter a correct Fees");
                }

                if (PN < 1000000000 || PN > 9999999999)
                {
                    return BadRequest("Enter a correct Mobile number");
                }

                using (SqlConnection cn = new SqlConnection("data source=SHYAM\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;TrustServerCertificate=TRUE;"))
                {
                    cn.Open();

                    string Qry = "UPDATE Stud SET Sname=@Sname, Course=@Course, Fees=@Fees, Mobile=@Mobile WHERE Sid=@Sid";

                    using (SqlCommand cmd = new SqlCommand(Qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", SID);
                        cmd.Parameters.AddWithValue("@Sname", SNAME);
                        cmd.Parameters.AddWithValue("@Course", COURSE);
                        cmd.Parameters.AddWithValue("@Fees", FEES);
                        cmd.Parameters.AddWithValue("@Mobile", PN.ToString());

                        int c = cmd.ExecuteNonQuery();

                        if (c != 0)
                        {
                            return Ok("Student updated successfully");
                        }
                        else
                        {
                            return NotFound("Student ID not found");
                        }
                    }
                }
            }
            catch (Exception )
            {
                return StatusCode(500, "Error!!!!!!");
            }
        }


        [HttpPatch("{SID}")]
        public IActionResult UpdateStudent(int SID, string COURSE, int FEES)
        {
            try
            {
                if (SID <= 0)
                {
                    return BadRequest("Enter a correct ID");
                }

                if(string.IsNullOrEmpty(COURSE))
                {
                    return BadRequest("Enter a Course Name");    
                }

                for (int i = 0; i < COURSE.Length; i++)
                {
                    if (!((COURSE[i] >= 'a' && COURSE[i] <= 'z') || (COURSE[i] >= 'A' && COURSE[i] <= 'Z') ||
                           COURSE[i] == ' ' ||COURSE[i] == '.' ||COURSE[i] == '#' ||COURSE[i] == '+'))
                    {
                        return BadRequest("Enter a correct Course Name");
                    }
                }

                if (FEES <= 0)
                {
                    return BadRequest("Enter correct Fees");
                }

                using (SqlConnection cn = new SqlConnection("data source=SHYAM\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;TrustServerCertificate=TRUE;"))
                {
                    cn.Open();

                    string Qry = "UPDATE Stud SET Course=@Course, Fees=@Fees WHERE Sid=@Sid";

                    using (SqlCommand cmd = new SqlCommand(Qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", SID);
                        cmd.Parameters.AddWithValue("@Course", COURSE);
                        cmd.Parameters.AddWithValue("@Fees", FEES);

                        int c = cmd.ExecuteNonQuery();

                        if (c != 0)
                        {
                            return Ok("Student details updated successfully");
                        }
                        else
                        {
                            return NotFound("Student ID not found");
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, "Error!!!!!!");
            }
        }

        [HttpDelete("{SID}")]
        public IActionResult DeleteStudent(int SID)
        {
            try
            {
                if (SID <= 0)
                {
                    return BadRequest("Enter a correct  Student ID");
                }

                using (SqlConnection cn = new SqlConnection("data source=SHYAM\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;TrustServerCertificate=TRUE;"))
                {
                    cn.Open();

                    string Qry = "DELETE FROM Stud WHERE Sid=@Sid";

                    using (SqlCommand cmd = new SqlCommand(Qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", SID);

                        int c = cmd.ExecuteNonQuery();

                        if (c != 0)
                        {
                            return Ok("Student deleted successfully");
                        }
                        else
                        {
                            return NotFound("Student ID not found");
                        }
                    }
                }
            }
            catch (Exception)
            {
                return StatusCode(500, "Error!!!!!!");
            }
        }
    }
}
